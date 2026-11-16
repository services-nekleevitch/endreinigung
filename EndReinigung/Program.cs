using EndReinigung.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.Rewrite;
using System.Globalization;
using System.IO.Compression;

namespace EndReinigung
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Persistent file log (App_Data/logs/app-YYYY-MM-DD.log). IIS on the host discards console
            // output, so without this the booking/email diagnostics are never seen. See FileLogger.cs.
            var fileLogging = builder.Configuration.GetSection("FileLogging").Get<FileLoggerOptions>() ?? new FileLoggerOptions();
            var logDirectory = Path.IsPathRooted(fileLogging.Path)
                ? fileLogging.Path
                : Path.Combine(builder.Environment.ContentRootPath, fileLogging.Path);
            builder.Logging.AddProvider(new FileLoggerProvider(logDirectory, fileLogging.MinLevel, fileLogging.RetainDays));

            // Add localization services
            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
            builder.Services.AddControllersWithViews()
                .AddViewLocalization(Microsoft.AspNetCore.Mvc.Razor.LanguageViewLocationExpanderFormat.Suffix)
                .AddDataAnnotationsLocalization();

            // Contact form email
            builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));
            builder.Services.AddScoped<IEmailService, EmailService>();

            // Inlines tailwind.css into <head> (see _Layout.cshtml) to remove the render-blocking request.
            builder.Services.AddSingleton<InlineCss>();

            // Response compression: brotli + gzip for HTML/CSS/JS/SVG. Mobile users
            // see ~85% smaller payloads on text assets. HTTPS opt-in required.
            builder.Services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<BrotliCompressionProvider>();
                options.Providers.Add<GzipCompressionProvider>();
                options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[]
                {
                    "image/svg+xml",
                    "application/manifest+json",
                    "application/xml"
                });
            });
            builder.Services.Configure<BrotliCompressionProviderOptions>(o => o.Level = CompressionLevel.Optimal);
            builder.Services.Configure<GzipCompressionProviderOptions>(o => o.Level = CompressionLevel.Optimal);

            // DB wiring is disabled for now.
            // End goal: share the same MySQL database with the legacy EndreinigungZurich project.
            // To re-enable, do NOT un-comment the previous EndReinigung/DataAccess/ context — instead:
            //   1. Move EndReinigung/DataAccess/Entities/Booking.cs into the existing DbAccess project
            //      (..\DbAccess\Entities\Booking.cs) and add DbSet<Booking> to DbAccess/AppDbContext.cs.
            //   2. Add a ProjectReference to ..\DbAccess\DbAccess.csproj in EndReinigung.csproj.
            //   3. Swap Microsoft.EntityFrameworkCore.Sqlite for Pomelo.EntityFrameworkCore.MySql.
            //   4. Register the shared AppDbContext here using UseMySql + the same connection string
            //      format as EndreinigungZurich/appsettings.json.
            //   5. Add EF migrations (dotnet ef migrations add AddBookings -p ..\DbAccess) so schema
            //      changes are tracked across both projects.
            //   6. Restore the AppDbContext dependency in CalculatorController and the save logic.
            //   7. Delete EndReinigung/DataAccess/ once everything has moved.

            var app = builder.Build();

            // Diagnostics for the two form endpoints. Runs outside MVC so it also records failures that
            // never reach the action: antiforgery rejections (400 from [ValidateAntiForgeryToken]),
            // request-size limits (413), unhandled exceptions (500) and aborted connections.
            app.Use(async (context, next) =>
            {
                var path = context.Request.Path;
                var isFormPost = HttpMethods.IsPost(context.Request.Method) &&
                                 (path.StartsWithSegments("/calculator") || path.StartsWithSegments("/contact"));
                if (!isFormPost)
                {
                    await next();
                    return;
                }

                var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("FormRequest");
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var hasAntiforgeryCookie = context.Request.Cookies.Keys.Any(k => k.StartsWith(".AspNetCore.Antiforgery", StringComparison.Ordinal));
                logger.LogInformation(
                    "POST {Path} from {Ip} ua=\"{UserAgent}\" referer={Referer} contentType={ContentType} contentLength={ContentLength} antiforgeryCookie={HasAfCookie} traceId={TraceId}",
                    path, context.Connection.RemoteIpAddress, context.Request.Headers.UserAgent.ToString(),
                    context.Request.Headers.Referer.ToString(), context.Request.ContentType,
                    context.Request.ContentLength, hasAntiforgeryCookie, context.TraceIdentifier);
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "POST {Path} threw after {ElapsedMs} ms traceId={TraceId}", path, sw.ElapsedMilliseconds, context.TraceIdentifier);
                    throw;
                }

                var status = context.Response.StatusCode;
                if (status >= 400)
                {
                    logger.LogWarning("POST {Path} -> {StatusCode} after {ElapsedMs} ms traceId={TraceId}{Hint}",
                        path, status, sw.ElapsedMilliseconds, context.TraceIdentifier,
                        // UseStatusCodePagesWithReExecute re-executes the antiforgery 400 into the NotFound
                        // page, so the status observed here can be 404 — check both.
                        (status == 400 || status == 404) && !hasAntiforgeryCookie ? " (no antiforgery cookie — token validation likely failed: cookies blocked, stale page, or cross-site post)" : "");
                }
                else
                {
                    logger.LogInformation("POST {Path} -> {StatusCode} after {ElapsedMs} ms traceId={TraceId}", path, status, sw.ElapsedMilliseconds, context.TraceIdentifier);
                }
            });

            // Compression must run before static files so static assets get compressed too.
            app.UseResponseCompression();

            // Override Cache-Control on HTML 200 responses to allow bfcache (back/forward cache).
            // Form Tag Helpers + antiforgery cookie injection cause ASP.NET to default to
            // `Cache-Control: no-store` on pages with forms (e.g. the homepage contact form),
            // which prevents browsers from restoring the page on back navigation.
            // `must-revalidate` keeps content fresh while letting bfcache work.
            app.Use(async (context, next) =>
            {
                context.Response.OnStarting(() =>
                {
                    var ct = context.Response.ContentType;
                    if (context.Response.StatusCode == StatusCodes.Status200OK
                        && ct != null
                        && ct.StartsWith("text/html", StringComparison.OrdinalIgnoreCase))
                    {
                        context.Response.Headers["Cache-Control"] = "private, max-age=0, must-revalidate";
                    }
                    return Task.CompletedTask;
                });
                await next();
            });

            // Configure supported cultures
            var supportedCultures = new[] { new CultureInfo("de"), new CultureInfo("en") };
            var locOptions = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("de"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures
            };
            // The URL alone decides the language: /en/... is English, everything else German.
            // No cookie / Accept-Language providers — otherwise a German URL could render English,
            // which breaks hreflang/canonical and shows crawlers something different than users.
            locOptions.RequestCultureProviders = new List<IRequestCultureProvider>
            {
                new CustomRequestCultureProvider(context =>
                    Task.FromResult<ProviderCultureResult?>(
                        EndReinigung.Models.LocalizedRoutes.IsEnglishPath(context.Request.Path.Value)
                            ? new ProviderCultureResult("en", "en")
                            : null))
            };
            app.UseRequestLocalization(locOptions);

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/Home/NotFound", "?code={0}");

            // Canonicalize host: 301 redirect www.zurich-endreinigung.ch -> zurich-endreinigung.ch.
            // Keeps sitemap/canonical tags (non-www) aligned with what Google indexes.
            app.UseRewriter(new RewriteOptions().Add(ctx =>
            {
                var req = ctx.HttpContext.Request;
                if (req.Host.Host.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
                {
                    var newHost = req.Host.Host.Substring(4);
                    var newHostString = req.Host.Port.HasValue
                        ? new HostString(newHost, req.Host.Port.Value)
                        : new HostString(newHost);
                    var newUrl = $"{req.Scheme}://{newHostString}{req.PathBase}{req.Path}{req.QueryString}";
                    ctx.HttpContext.Response.StatusCode = StatusCodes.Status301MovedPermanently;
                    ctx.HttpContext.Response.Headers.Location = newUrl;
                    ctx.Result = RuleResult.EndResponse;
                }
            }));

            // Canonicalize home: 301 redirect /Home, /Home/Index -> /.
            // The default MVC route exposes both as duplicates of "/" in Google's index.
            app.UseRewriter(new RewriteOptions().Add(ctx =>
            {
                var req = ctx.HttpContext.Request;
                var path = req.Path.Value ?? string.Empty;
                var isHomeIndex =
                    path.Equals("/Home", StringComparison.OrdinalIgnoreCase) ||
                    path.Equals("/Home/", StringComparison.OrdinalIgnoreCase) ||
                    path.Equals("/Home/Index", StringComparison.OrdinalIgnoreCase) ||
                    path.Equals("/Home/Index/", StringComparison.OrdinalIgnoreCase);
                if (isHomeIndex)
                {
                    var newUrl = $"{req.PathBase}/{req.QueryString}";
                    ctx.HttpContext.Response.StatusCode = StatusCodes.Status301MovedPermanently;
                    ctx.HttpContext.Response.Headers.Location = newUrl;
                    ctx.Result = RuleResult.EndResponse;
                }
            }));

            // Strip ?culture=... query strings with 301 redirect.
            // The site's views are German-only — ?culture=en just flips CurrentUICulture but
            // doesn't translate page content, so these URLs are duplicates of the clean path.
            // The DE/EN switcher in _Navigation.cshtml uses cookies, not the query string,
            // so removing this param does not break language switching.
            app.UseRewriter(new RewriteOptions().Add(ctx =>
            {
                var req = ctx.HttpContext.Request;
                if (!req.Query.ContainsKey("culture")) return;

                var kept = req.Query
                    .Where(q => !string.Equals(q.Key, "culture", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                var query = kept.Count == 0
                    ? string.Empty
                    : QueryString.Create(kept.Select(q =>
                        new KeyValuePair<string, string?>(q.Key, q.Value.ToString()))).ToString();
                var newUrl = $"{req.PathBase}{req.Path}{query}";
                ctx.HttpContext.Response.StatusCode = StatusCodes.Status301MovedPermanently;
                ctx.HttpContext.Response.Headers.Location = newUrl;
                ctx.Result = RuleResult.EndResponse;
            }));

            app.UseHttpsRedirection();

            // Add AVIF MIME type support and aggressive cache headers for hashed assets.
            // asp-append-version produces ?v=<hash> URLs, so 1-year immutable is safe —
            // any content change yields a new query string and busts the cache.
            var contentTypeProvider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
            contentTypeProvider.Mappings[".avif"] = "image/avif";
            app.UseStaticFiles(new StaticFileOptions
            {
                ContentTypeProvider = contentTypeProvider,
                OnPrepareResponse = ctx =>
                {
                    var headers = ctx.Context.Response.Headers;
                    var hasVersionQuery = ctx.Context.Request.Query.ContainsKey("v");
                    if (hasVersionQuery)
                    {
                        headers.CacheControl = "public, max-age=31536000, immutable";
                    }
                    else
                    {
                        // Images and other unversioned static assets — 30 days, revalidatable.
                        headers.CacheControl = "public, max-age=2592000";
                    }
                }
            });

            // English URLs: serve /en/<english-slug> from the German route it maps to (LocalizedRoutes).
            // The culture is already English (decided above from the original path), so the view
            // engine renders <View>.en.cshtml. Must run before UseRouting.
            app.Use(async (context, next) =>
            {
                var path = context.Request.Path.Value;
                if (EndReinigung.Models.LocalizedRoutes.IsEnglishPath(path))
                {
                    var target = EndReinigung.Models.LocalizedRoutes.RewriteTarget(path!);
                    if (target != null)
                    {
                        context.Items[EndReinigung.Models.LocalizedRoutes.OriginalPathKey] = path;
                        context.Request.Path = target;
                    }
                }
                await next();
            });

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Attribute routing for SEO-friendly URLs
            app.MapControllers();

            app.Run();
        }
    }
}
