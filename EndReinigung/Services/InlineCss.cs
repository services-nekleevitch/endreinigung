using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;

namespace EndReinigung.Services
{
    /// <summary>
    /// Serves a wwwroot stylesheet's contents for inlining into &lt;head&gt;. Inlining tailwind.css removes
    /// the only render-blocking request on the critical path (~0.6–0.8 s on Lighthouse's mobile throttling).
    /// Contents are cached and reloaded automatically when the file changes (e.g. after npm run build:css).
    /// </summary>
    public class InlineCss
    {
        private readonly IFileProvider _files;
        private readonly Dictionary<string, string?> _cache = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _watched = new(StringComparer.OrdinalIgnoreCase);
        private readonly object _lock = new();

        public InlineCss(IWebHostEnvironment env)
        {
            _files = env.WebRootFileProvider;
        }

        /// <summary>Returns the file's contents, or null if it doesn't exist (caller should fall back to a &lt;link&gt;).</summary>
        public string? Get(string webRootPath)
        {
            lock (_lock)
            {
                if (_cache.TryGetValue(webRootPath, out var cached)) return cached;

                var file = _files.GetFileInfo(webRootPath);
                string? content = null;
                if (file.Exists && !file.IsDirectory)
                {
                    using var reader = new StreamReader(file.CreateReadStream());
                    content = reader.ReadToEnd();
                    // A literal "</style" inside the CSS would close the inline block early.
                    if (content.Contains("</style", StringComparison.OrdinalIgnoreCase)) content = null;
                }
                _cache[webRootPath] = content;

                // OnChange re-subscribes itself after each change, so register only once per path.
                if (_watched.Add(webRootPath))
                {
                    ChangeToken.OnChange(() => _files.Watch(webRootPath), () =>
                    {
                        lock (_lock) _cache.Remove(webRootPath);
                    });
                }
                return content;
            }
        }
    }
}
