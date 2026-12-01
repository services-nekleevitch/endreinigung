using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace EndReinigung.Models
{
    public sealed record DistrictFaq(string Question, string Answer);

    public sealed record DistrictLink(string Name, string Href);

    public sealed record DistrictFaqSection(IReadOnlyList<DistrictFaq> Faqs, IReadOnlyList<DistrictLink> Neighbours);

    public sealed record SpringPackage(string Id, string Name, string NameEn, int Price);

    /// <summary>
    /// Shared content for the district pages (Umzugsreinigung, Baureinigung, Frühlingsputz).
    /// Port of Lovable's districtPageContent.ts (2026-11-21), German and English.
    /// </summary>
    public static class DistrictPageContent
    {
        public static readonly IReadOnlyList<SpringPackage> SpringPackages = new[]
        {
            new SpringPackage("basis", "Basis-Paket", "Basic package", 390),
            new SpringPackage("komfort", "Komfort-Paket", "Comfort package", 590),
            new SpringPackage("premium", "Premium-Paket", "Premium package", 890),
        };

        // House cards on the district Baureinigung pages show the living area instead of the room count.
        public static readonly int[] HausAreas = { 130, 170, 210 };

        // Lovable's neighbour map (districtPageContent.ts).
        private static readonly Dictionary<string, string[]> Neighbours = new()
        {
            ["affoltern"] = new[] { "dietikon", "horgen" },
            ["buelach"] = new[] { "dielsdorf", "winterthur" },
            ["dielsdorf"] = new[] { "buelach", "dietikon" },
            ["dietikon"] = new[] { "affoltern", "dielsdorf" },
            ["horgen"] = new[] { "affoltern" },
            ["uster"] = Array.Empty<string>(),
            ["winterthur"] = new[] { "buelach" },
            ["zuerich"] = new[] { "dietikon", "horgen" },
        };

        /// <summary>The city of Zurich is shown as "Stadt Zürich" in body text (Lovable), all other districts as "Bezirk X".</summary>
        public static string DisplayName(Bezirk b) => b.Slug == "zuerich" ? "Stadt Zürich" : b.Name;

        /// <summary>"im Bezirk X" / "in Stadt Zürich".</summary>
        public static string Location(string name) => (name.StartsWith("Bezirk ") ? "im " : "in ") + name;

        public static string EnglishName(Bezirk b) =>
            b.Slug == "zuerich" ? "Zurich district" : b.Name.Replace("Bezirk ", "") + " district";

        public static string Path(string service, string slug) => service switch
        {
            "bau" => $"/baureinigung/{slug}",
            "spring" => $"/fruehlingsputz-bezirk-{slug}",
            _ => $"/umzugsreinigung-bezirk-{slug}",
        };

        public static IReadOnlyList<DistrictLink> NeighbourLinks(string service, string slug, bool en)
        {
            var list = new List<DistrictLink>();
            if (!Neighbours.TryGetValue(slug, out var slugs)) return list;
            var label = Label(service, en);
            foreach (var s in slugs)
            {
                var b = BezirkData.FindBySlug(s);
                if (b == null) continue;
                list.Add(new DistrictLink($"{label} {(en ? EnglishName(b) : DisplayName(b))}", Path(service, s)));
            }
            return list;
        }

        private static string Label(string service, bool en) => (service, en) switch
        {
            ("bau", false) => "Baureinigung",
            ("spring", false) => "Frühlingsputz",
            (_, false) => "Umzugsreinigung",
            ("bau", true) => "Construction cleaning",
            ("spring", true) => "Spring cleaning",
            _ => "Move-out cleaning",
        };

        /// <summary>
        /// The three district FAQs. <paramref name="name"/> is the display name ("Bezirk X" / "X district").
        /// </summary>
        public static IReadOnlyList<DistrictFaq> Faqs(string service, string name, IEnumerable<(string Name, string Plz)> gemeinden, bool en)
        {
            var list = gemeinden.ToList();
            var gemeindenText = string.Join(", ", list.Select(g => $"{g.Name} ({g.Plz})"));
            if (en)
            {
                var loc = "in the " + name;
                var label = service switch { "bau" => "construction cleaning", "spring" => "spring cleaning", _ => "move-out cleaning" };
                var price = service switch
                {
                    "bau" => "The apartment packages cost "
                        + string.Join(", ", BaureinigungPricing.Wohnung.Select(p => $"CHF {BaureinigungPricing.FormatChf(p.Standard)}"))
                        + ". The house packages cost "
                        + string.Join(", ", BaureinigungPricing.Haus.Take(2).Select(p => $"CHF {BaureinigungPricing.FormatChf(p.Standard)}"))
                        + " and CHF " + BaureinigungPricing.FormatChf(BaureinigungPricing.Haus[2].Standard)
                        + ". Fixed price incl. travel and materials. For commercial properties we prepare an individual quote.",
                    "spring" => "The Basic package costs CHF 390, the Comfort package CHF 590 and the Premium package CHF 890. The services and property sizes are listed with each package.",
                    _ => "The fixed prices are listed in the price offers on this page. Use the calculator to select the right offer for your apartment.",
                };
                var book = service switch
                {
                    "spring" => "Choose Basic, Comfort or Premium. Your package is already selected in the enquiry form. We will agree the services and the date with you.",
                    "bau" => "Open the construction cleaning calculator and select your property. For commercial properties and large projects, request an individual quote.",
                    _ => "Use the move-out cleaning calculator or contact us for a quote and to arrange a date.",
                };
                return new[]
                {
                    new DistrictFaq($"How much does {label} cost {loc}?", price),
                    new DistrictFaq($"Which municipalities {loc} do you serve?", $"We serve {gemeindenText}."),
                    new DistrictFaq($"How can I book {label}?", book),
                };
            }
            else
            {
                var loc = Location(name);
                var label = Label(service, false);
                var price = service switch
                {
                    "bau" => "Die Wohnungspakete kosten "
                        + string.Join(", ", BaureinigungPricing.Wohnung.Select(p => $"CHF {BaureinigungPricing.FormatChf(p.Standard)}"))
                        + ". Die Hauspakete kosten "
                        + string.Join(", ", BaureinigungPricing.Haus.Take(2).Select(p => $"CHF {BaureinigungPricing.FormatChf(p.Standard)}"))
                        + " und CHF " + BaureinigungPricing.FormatChf(BaureinigungPricing.Haus[2].Standard)
                        + ". Fixpreis inkl. Anfahrt, Material. Für Gewerbe erstellen wir eine individuelle Offerte.",
                    "spring" => "Das Basis-Paket kostet CHF 390, das Komfort-Paket CHF 590 und das Premium-Paket CHF 890. Die Leistungen und Objektgrössen stehen bei den jeweiligen Paketen.",
                    _ => "Die Fixpreise sind in den Preisangeboten auf dieser Seite aufgeführt. Mit dem Rechner können Sie das passende Angebot für Ihre Wohnung auswählen.",
                };
                var book = service switch
                {
                    "spring" => "Wählen Sie Basis, Komfort oder Premium aus. Im Anfrageformular ist Ihr Paket bereits ausgewählt. Wir klären die vereinbarten Leistungen und den Termin mit Ihnen.",
                    "bau" => "Öffnen Sie den Baureinigungsrechner und wählen Sie Ihr Objekt aus. Für Gewerbe und Grossprojekte fordern Sie eine individuelle Offerte an.",
                    _ => "Nutzen Sie den Umzugsreinigungsrechner oder kontaktieren Sie uns für eine Offerte und Terminabsprache.",
                };
                return new[]
                {
                    new DistrictFaq($"Was kostet die {label} {loc}?", price),
                    new DistrictFaq($"Welche Gemeinden {loc} bedienen Sie?", $"Wir bedienen {gemeindenText}."),
                    new DistrictFaq($"Wie kann ich die {label} buchen?", book),
                };
            }
        }

        private static readonly JsonSerializerOptions JsonOpts = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        /// <summary>FAQ questions as JSON-LD "Question" objects, comma separated (for use inside a mainEntity array).</summary>
        public static string FaqJsonItems(IEnumerable<DistrictFaq> faqs) =>
            string.Join(",\n", faqs.Select(f =>
                "{ \"@type\": \"Question\", \"name\": " + JsonSerializer.Serialize(f.Question, JsonOpts)
                + ", \"acceptedAnswer\": { \"@type\": \"Answer\", \"text\": " + JsonSerializer.Serialize(f.Answer, JsonOpts) + " } }"));
    }
}
