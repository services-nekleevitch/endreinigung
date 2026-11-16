using EndReinigung.Models;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace EndReinigung.Services
{
    /// <summary>
    /// On English pages, rewrites internal links to their English URL: &lt;a href="/kontakt"&gt; renders as
    /// href="/en/contact". Views keep writing German paths, so a German view copied to View.en.cshtml
    /// links to the English site automatically. No-op on German pages.
    ///
    /// Only literal &lt;a&gt; tags in Razor markup are covered — links inside Html.Raw strings or built in
    /// JavaScript must use the English URL themselves (or LocalizedRoutes.LocalizeHref).
    /// </summary>
    [HtmlTargetElement("a", Attributes = "href")]
    public sealed class LocalizedLinkTagHelper : TagHelper
    {
        // Run after other tag helpers (e.g. asp-append-version) have produced the final href.
        public override int Order => 1000;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            // Opt-out for links that must keep their exact target, e.g. the language switcher's DE link.
            if (output.Attributes.TryGetAttribute("data-keep-href", out var keep))
            {
                output.Attributes.Remove(keep);
                return;
            }
            if (!LocalizedRoutes.IsEnglish) return;
            if (!output.Attributes.TryGetAttribute("href", out var attr) || attr.Value == null) return;

            var href = attr.Value switch
            {
                string s => s,
                Microsoft.AspNetCore.Html.HtmlString h => h.Value ?? "",
                Microsoft.AspNetCore.Html.IHtmlContent c => Render(c),
                var o => o.ToString() ?? ""
            };
            var localized = LocalizedRoutes.LocalizeHref(System.Net.WebUtility.HtmlDecode(href));
            if (localized != System.Net.WebUtility.HtmlDecode(href))
                output.Attributes.SetAttribute("href", localized);
        }

        private static string Render(Microsoft.AspNetCore.Html.IHtmlContent content)
        {
            using var w = new StringWriter();
            content.WriteTo(w, System.Text.Encodings.Web.HtmlEncoder.Default);
            return w.ToString();
        }
    }
}
