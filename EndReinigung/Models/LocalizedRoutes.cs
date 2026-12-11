using System.Globalization;

namespace EndReinigung.Models
{
    /// <summary>
    /// The single source of truth for German ↔ English URLs.
    ///
    /// The URL decides the language: everything under /en is English, everything else German.
    /// Most English URLs are served by rewriting them to their German route (see Program.cs), so
    /// controllers stay German-only and the view engine picks <c>View.en.cshtml</c> when the culture
    /// is English (AddViewLocalization with Suffix format).
    ///
    /// Used by: the /en rewrite middleware, the language switcher (_Navigation), hreflang and
    /// canonical (_Layout), the link tag helper that turns /x into /en/... on English pages, and
    /// the sitemap.
    /// </summary>
    public static class LocalizedRoutes
    {
        public const string SiteUrl = "https://zurich-endreinigung.ch";

        // Exact page pairs: German path -> English path.
        private static readonly (string De, string En)[] Pages =
        {
            ("/", "/en"),
            ("/dienstleistungen", "/en/services"),
            ("/umzugsreinigung-stadt-zuerich", "/en/move-out-cleaning-zurich"),
            ("/umzugsreinigung-affoltern-am-albis", "/en/move-out-cleaning-affoltern-am-albis"),
            ("/umzugsreinigung-hedingen", "/en/move-out-cleaning-hedingen"),
            ("/umzugsreinigung-adliswil", "/en/move-out-cleaning-adliswil"),
            ("/umzugsreinigung-mettmenstetten", "/en/move-out-cleaning-mettmenstetten"),
            ("/umzugsreinigung-knonau", "/en/move-out-cleaning-knonau"),
            ("/abnahmegarantie", "/en/handover-guarantee"),
            ("/calculator", "/en/calculator"),
            ("/fensterreinigung", "/en/window-cleaning-zurich"),
            ("/polsterreinigung", "/en/upholstery-cleaning-zurich"),
            ("/teppichreinigung", "/en/carpet-cleaning-zurich"),
            ("/matratzenreinigung", "/en/mattress-cleaning-zurich"),
            ("/tapeten-entfernen", "/en/wallpaper-removal-zurich"),
            ("/grundreinigung", "/en/deep-cleaning-zurich"),
            ("/fruehlingsputz-zuerich", "/en/spring-cleaning-zurich"),
            ("/hochdruckreinigung-zuerich", "/en/pressure-washing-zurich"),
            ("/event-reinigung", "/en/event-cleaning-zurich"),
            ("/boot-reinigung", "/en/boat-cleaning-zurich"),
            ("/spezialreinigung", "/en/specialist-cleaning-zurich"),
            ("/airbnb-reinigung-zuerich", "/en/airbnb-cleaning-zurich"),
            ("/baureinigung", "/en/construction-cleaning-zurich"),
            ("/baureinigung-calculator", "/en/construction-cleaning-calculator"),
            ("/gewerbereinigung", "/en/commercial-cleaning-zurich"),
            ("/bueroreinigung", "/en/office-cleaning-zurich"),
            ("/praxisreinigung-zuerich", "/en/medical-practice-cleaning-zurich"),
            ("/gebaeudereinigung", "/en/building-cleaning-zurich"),
            ("/reinigungsfirma-zuerich", "/en/cleaning-company-zurich"),
            ("/standorte", "/en/locations"),
            ("/preise", "/en/prices"),
            ("/referenzen", "/en/references"),
            ("/kontakt", "/en/contact"),
            ("/faq", "/en/faq"),
            ("/ratgeber", "/en/guide"),
            ("/impressum", "/en/legal-notice"),
            ("/agb", "/en/terms"),
            ("/datenschutz", "/en/privacy-policy"),
        };

        // Prefix pairs for pages generated per district: German prefix + slug -> English prefix + slug.
        private static readonly (string De, string En)[] Prefixes =
        {
            ("/umzugsreinigung-bezirk-", "/en/move-out-cleaning-district-"),
            ("/fruehlingsputz-bezirk-", "/en/spring-cleaning-district-"),
            ("/baureinigung/", "/en/construction-cleaning-zurich/"),
        };

        // English URLs that have their own controller route and must NOT be rewritten to German.
        private static readonly string[] OwnEnglishRoutes =
        {
            "/en/airbnb-cleaning-zurich",
            "/en/upholstery-cleaning-zurich",
        };
        private const string GuidePrefixDe = "/ratgeber/";
        private const string GuidePrefixEn = "/en/guide/";

        // Old German URLs that 301-redirect (HomeController) — resolved before mapping, so English
        // pages never link to a German redirect chain.
        private static readonly Dictionary<string, string> GermanAliases = new(StringComparer.OrdinalIgnoreCase)
        {
            ["/umzugsreinigung-zuerich"] = "/umzugsreinigung-stadt-zuerich",
            ["/reinigung-zuerich"] = "/umzugsreinigung-stadt-zuerich",
            ["/reinigung-stadt-zuerich"] = "/umzugsreinigung-stadt-zuerich",
            ["/extra-services"] = "/dienstleistungen",
            ["/garantie"] = "/abnahmegarantie",
            ["/abgabegarantie"] = "/abnahmegarantie",
            ["/ueber-uns"] = "/reinigungsfirma-zuerich",
            ["/einsatzgebiete"] = "/standorte",
            ["/polster-reinigung"] = "/polsterreinigung",
            ["/praxisreinigung"] = "/praxisreinigung-zuerich",
            ["/services/hochdruckreinigung"] = "/hochdruckreinigung-zuerich",
            ["/reinigung-horgen"] = "/umzugsreinigung-bezirk-horgen",
            ["/booking"] = "/calculator",
            ["/reinigungsdienste-zuerich"] = "/",
        };

        private static readonly Dictionary<string, string> DeToEnMap =
            Pages.ToDictionary(p => p.De, p => p.En, StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, string> EnToDeMap =
            Pages.ToDictionary(p => p.En, p => p.De, StringComparer.OrdinalIgnoreCase);

        public static IEnumerable<(string De, string En)> AllPages => Pages;

        public static bool IsEnglish =>
            CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en";

        public static bool IsEnglishPath(string? path) =>
            path != null && (path.Equals("/en", StringComparison.OrdinalIgnoreCase)
                             || path.StartsWith("/en/", StringComparison.OrdinalIgnoreCase));

        public static string Normalize(string? path)
        {
            if (string.IsNullOrEmpty(path)) return "/";
            return path.Length > 1 ? path.TrimEnd('/') : path;
        }

        /// <summary>German path -> English path, or null when the page has no English version.</summary>
        public static string? ToEn(string? dePath)
        {
            var p = Normalize(dePath);
            if (IsEnglishPath(p)) return p;
            if (GermanAliases.TryGetValue(p, out var alias)) p = alias;
            if (p.StartsWith("/reinigung-", StringComparison.OrdinalIgnoreCase) && !DeToEnMap.ContainsKey(p))
                p = "/umzugsreinigung-bezirk-" + p.Substring("/reinigung-".Length); // old district URLs
            if (DeToEnMap.TryGetValue(p, out var en)) return en;
            foreach (var (de, enPrefix) in Prefixes)
                if (p.StartsWith(de, StringComparison.OrdinalIgnoreCase) && p.Length > de.Length)
                    return enPrefix + p.Substring(de.Length);
            if (p.StartsWith(GuidePrefixDe, StringComparison.OrdinalIgnoreCase))
            {
                var article = RatgeberArticleData.FindBySlug(p.Substring(GuidePrefixDe.Length));
                if (article != null && !string.IsNullOrEmpty(article.EnSlug))
                    return GuidePrefixEn + article.EnSlug;
            }
            return null;
        }

        /// <summary>English path -> German path, or null when unknown.</summary>
        public static string? ToDe(string? enPath)
        {
            var p = Normalize(enPath);
            if (!IsEnglishPath(p)) return p;
            if (EnToDeMap.TryGetValue(p, out var de)) return de;
            foreach (var (dePrefix, en) in Prefixes)
                if (p.StartsWith(en, StringComparison.OrdinalIgnoreCase) && p.Length > en.Length)
                    return dePrefix + p.Substring(en.Length);
            if (p.StartsWith(GuidePrefixEn, StringComparison.OrdinalIgnoreCase))
            {
                var article = RatgeberArticleData.FindByEnSlug(p.Substring(GuidePrefixEn.Length));
                if (article != null) return GuidePrefixDe + article.Slug;
            }
            return null;
        }

        /// <summary>
        /// The German path an incoming /en request should be served from, or null when the English
        /// URL has its own route (or is unknown and should 404).
        /// </summary>
        public static string? RewriteTarget(string enPath)
        {
            var p = Normalize(enPath);
            if (OwnEnglishRoutes.Contains(p, StringComparer.OrdinalIgnoreCase)) return null;
            if (p.StartsWith(GuidePrefixEn, StringComparison.OrdinalIgnoreCase)) return null;
            return ToDe(p);
        }

        /// <summary>
        /// Localizes an href for the current culture. On English pages, internal German links
        /// ("/kontakt", "/#pakete", "/fensterreinigung?x=1#top") become their English URL.
        /// Anything else (external, files, unmapped pages, German culture) is returned unchanged.
        /// </summary>
        public static string LocalizeHref(string href)
        {
            if (!IsEnglish || string.IsNullOrEmpty(href) || href[0] != '/' || href.StartsWith("//")) return href;
            var cut = href.IndexOfAny(new[] { '?', '#' });
            var path = cut < 0 ? href : href.Substring(0, cut);
            var rest = cut < 0 ? "" : href.Substring(cut);
            if (path.Contains('.')) return href; // static file
            var en = ToEn(path);
            return en == null ? href : en + rest;
        }

        private static readonly System.Text.RegularExpressions.Regex HrefInHtml =
            new("href=\"(/[^\"]*)\"", System.Text.RegularExpressions.RegexOptions.Compiled);

        /// <summary>
        /// Localizes every internal href inside an HTML string (content rendered with Html.Raw,
        /// e.g. Ratgeber blocks or FAQ answers). No-op on German pages.
        /// </summary>
        public static string LocalizeHtml(string? html)
        {
            if (string.IsNullOrEmpty(html) || !IsEnglish) return html ?? "";
            return HrefInHtml.Replace(html, m => $"href=\"{LocalizeHref(m.Groups[1].Value)}\"");
        }

        /// <summary>Both language versions of the page being rendered.</summary>
        public static (string? De, string? En) Alternates(HttpContext context)
        {
            // English requests served via rewrite carry the original URL; their Request.Path is German.
            var original = context.Items[OriginalPathKey] as string;
            var path = Normalize(original ?? context.Request.Path.Value);
            return IsEnglishPath(path) ? (ToDe(path), path) : (path, ToEn(path));
        }

        public const string OriginalPathKey = "LocalizedRoutes.OriginalPath";
    }
}
