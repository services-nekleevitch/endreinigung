using System.Text.Encodings.Web;
using System.Text.Json;

namespace EndReinigung.Models
{
    /// <summary>
    /// Copy, cards, FAQs and structured data of /reinigungsfirma-zuerich (DE) and /en/cleaning-company-zurich (EN).
    /// 1:1 port of rich-lease-shine/src/pages/ReinigungsfirmaZuerich.tsx (commit 154c62f). German and English texts and
    /// the page metadata are Lovable's (owner decision for this page, 2026-12-09).
    /// Production differences: the English page has its own URL (/en/...), so its canonical, og:url and JSON-LD URLs
    /// are the English ones; quote buttons go straight to the working form on /kontakt (#contact-form).
    /// </summary>
    public static class ReinigungsfirmaData
    {
        public const string SiteUrl = LocalizedRoutes.SiteUrl;
        public const string PathDe = "/reinigungsfirma-zuerich";
        public const string PathEn = "/en/cleaning-company-zurich";
        public const string BusinessId = SiteUrl + "/#business";
        public const string WebsiteId = SiteUrl + "/#website";
        public const string ShareImage = SiteUrl + "/og-image.png";
        public const string PhoneHref = "tel:+41765017738";
        public const string PhoneLabel = "076 501 77 38";
        public const string WhatsAppHref = "https://wa.me/41765017738";
        /// <summary>The existing, working enquiry form (Views/Home/_Contact.cshtml on /kontakt).</summary>
        public const string QuoteHref = "/kontakt#contact-form";

        public static string PageUrl(string lang) => SiteUrl + (lang == "en" ? PathEn : PathDe);

        /// <summary>Absolute production URL of a German path in the given language.</summary>
        public static string Absolute(string dePath, string lang)
        {
            var path = lang == "en" ? (LocalizedRoutes.ToEn(dePath) ?? dePath) : dePath;
            return path == "/" ? SiteUrl + "/" : SiteUrl + path;
        }

        public sealed record Text(string Name, string Body, string Alt);
        public sealed record ServiceCard(string To, string Image, Text De, Text En)
        {
            public Text For(string lang) => lang == "en" ? En : De;
        }

        // Seven photo cards in business priority; every target is an existing page (Endreinigung is the homepage).
        public static readonly ServiceCard[] ServiceCards =
        {
            new("/umzugsreinigung-stadt-zuerich", "/img/services/umzugsreinigung.jpg",
                new("Umzugsreinigung Zürich", "Wohnungsreinigung beim Auszug in der Stadt Zürich.", "Saubere Küche einer leeren Wohnung nach der Umzugsreinigung"),
                new("Move-out cleaning Zurich", "Apartment cleaning when you move out in the city of Zurich.", "Clean kitchen of an empty apartment after move-out cleaning")),
            new("/", "/img/projects/kueche.webp",
                new("Endreinigung Zürich", "Wohnungsreinigung mit Abnahmegarantie.", "Endreinigung einer Küche in Zürich"),
                new("End-of-lease cleaning Zurich", "Apartment cleaning with a handover guarantee.", "End-of-lease cleaning of a kitchen in Zurich")),
            new("/fensterreinigung", "/img/services/fensterreinigung.avif",
                new("Fenster- & Storenreinigung", "Streifenfreie Sauberkeit für Glas, Rahmen und Storen.", "Fensterreinigung in Zürich"),
                new("Window & blind cleaning", "Streak-free glass, frames and blinds.", "Window cleaning in Zurich")),
            new("/bueroreinigung", "/img/services/bueroreinigung-zuerich.webp",
                new("Büro- & Praxisreinigung", "Saubere und gepflegte Arbeitsplätze.", "Büroreinigung in Zürich"),
                new("Office & practice cleaning", "Clean, well-kept workplaces.", "Office cleaning in Zurich")),
            new("/gebaeudereinigung", "/img/services/bueroreinigung.jpg",
                new("Unterhaltsreinigung", "Regelmässige Reinigung nach Plan.", "Regelmässige Unterhaltsreinigung von Geschäftsräumen"),
                new("Regular maintenance cleaning", "Regular cleaning to your schedule.", "Regular maintenance cleaning of business premises")),
            new("/hochdruckreinigung-zuerich", "/img/services/hochdruckreinigung-zuerich.webp",
                new("Hochdruckreinigung", "Gründliche Reinigung von Aussenflächen.", "Hochdruckreinigung einer Terrasse in Zürich"),
                new("Pressure washing", "Thorough cleaning of outdoor surfaces.", "Pressure washing of a terrace in Zurich")),
            new("/grundreinigung", "/img/services/grundreinigung.avif",
                new("Grundreinigung", "Intensive und nachhaltige Tiefenreinigung.", "Grundreinigung einer Wohnung in Zürich"),
                new("Deep cleaning", "Intensive, lasting deep cleaning.", "Deep cleaning of an apartment in Zurich")),
        };

        public sealed record MoreService(string To, string De, string En)
        {
            public string For(string lang) => lang == "en" ? En : De;
        }

        // Secondary services: each has its own page, none repeats a card address.
        public static readonly MoreService[] MoreServices =
        {
            new("/praxisreinigung-zuerich", "Praxisreinigung", "Practice cleaning"),
            new("/spezialreinigung", "Spezialreinigung", "Specialist cleaning"),
            new("/baureinigung", "Baureinigung", "Post-construction cleaning"),
            new("/polsterreinigung", "Polsterreinigung", "Upholstery cleaning"),
        };

        public sealed record TitleText(string Title, string Detail);
        public sealed record TrustItem(string Icon, TitleText De, TitleText En)
        {
            public TitleText For(string lang) => lang == "en" ? En : De;
        }

        public static readonly TrustItem[] TrustItems =
        {
            new("badgecheck", new("Professionelle Reinigungsqualität", "Sorgfältige Arbeit mit geeigneter Ausrüstung."),
                new("Professional cleaning quality", "Careful work with suitable equipment.")),
            new("users", new("Privat- und Geschäftskunden", "Wohnungen, Büros, Praxen und Gewerbeflächen."),
                new("Private and business clients", "Apartments, offices, practices and commercial premises.")),
            new("filecheck", new("Transparente Offerten", "Individuell und unverbindlich für Ihren Auftrag."),
                new("Transparent quotes", "Individual and non-binding for your job.")),
        };

        public sealed record InsuranceText(string Title, string Amount, string Label, string Detail);
        public static InsuranceText Insurance(string lang) => lang == "en"
            ? new("AXA business liability insurance CHF 5 million", "CHF 5 million", "Business liability insurance", "Insurance cover for our business")
            : new("AXA Betriebshaftpflicht CHF 5 Mio.", "CHF 5 Mio.", "Betriebshaftpflicht", "Versicherungsschutz unseres Betriebs");

        public static readonly TrustItem[] Benefits =
        {
            new("award", new("Hohe Qualität", "Sorgfältig, gründlich und zuverlässig."), new("High quality", "Careful, thorough and reliable.")),
            new("wrench", new("Professionelle Ausrüstung", "Effiziente und schonende Reinigungstechnik."), new("Professional equipment", "Efficient, gentle cleaning equipment.")),
            new("headset", new("Persönliche Beratung", "Individuelle Offerte und flexible Termine."), new("Personal advice", "Individual quotes and flexible appointments.")),
        };

        public sealed class Copy
        {
            public string Title { get; init; } = "";
            public string Description { get; init; } = "";
            public string HeroAlt { get; init; } = "";
            public string Home { get; init; } = "";
            public string OgLocale { get; init; } = "";
            public string InLanguage { get; init; } = "";
            public string CatalogName { get; init; } = "";
            public string CompanyHeading { get; init; } = "";
            public string CompanyText { get; init; } = "";
            public string FaqPrices { get; init; } = "";
            public string FaqPricesLink { get; init; } = "";
            public string Eyebrow { get; init; } = "";
            public string WhyIntro { get; init; } = "";
            public string H1 { get; init; } = "";
            public string Subtitle { get; init; } = "";
            public string Intro { get; init; } = "";
            public string Quote { get; init; } = "";
            public string QuoteShort { get; init; } = "";
            public string Prices { get; init; } = "";
            public string TrustHeading { get; init; } = "";
            public string ReviewsTemplate { get; init; } = "";
            public string GoogleLabel { get; init; } = "";
            public string ProvenExpertLabel { get; init; } = "";
            public string ServicesHeading { get; init; } = "";
            public string ServicesIntro { get; init; } = "";
            public string More { get; init; } = "";
            public string AllServices { get; init; } = "";
            public string WhyHeading { get; init; } = "";
            public string ReviewsHeading { get; init; } = "";
            public string AreaHeading { get; init; } = "";
            public string AreaText { get; init; } = "";
            public string AreaLink { get; init; } = "";
            public string AreaAlt { get; init; } = "";
            public string FaqHeading { get; init; } = "";
            public string CtaHeading { get; init; } = "";
            public string CtaText { get; init; } = "";
            // Review carousel and phone contact bar labels
            public string ReadMore { get; init; } = "";
            public string ReadLess { get; init; } = "";
            public string PrevReviews { get; init; } = "";
            public string NextReviews { get; init; } = "";
            public string ReviewsDot { get; init; } = "";
            public string BarContact { get; init; } = "";
            public string BarOptions { get; init; } = "";
            public string BarCall { get; init; } = "";
            public string BarWhatsApp { get; init; } = "";

            public string Reviews(int n) => ReviewsTemplate.Replace("{n}", n.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        public static readonly Copy CopyDe = new()
        {
            Title = "Reinigungsfirma Zürich | Professionelle Reinigungsdienste",
            Description = "Reinigungsfirma in Zürich für Privatkunden und Unternehmen: Fenster-, Büro-, Praxis-, Unterhalts-, Hochdruck-, Grund- und Endreinigung. Jetzt Offerte anfragen.",
            HeroAlt = "Blau-weisses Fahrzeug der Reinigungsfirma Zürich Endreinigung vor einem modernen Gebäude",
            Home = "Startseite",
            OgLocale = "de_CH",
            InLanguage = "de-CH",
            CatalogName = "Reinigungsdienstleistungen von Zürich Endreinigung",
            CompanyHeading = "Über Nekleevitch Services",
            CompanyText = "Hinter Zürich Endreinigung steht Nekleevitch Services, ein Einzelunternehmen mit Sitz in Affoltern am Albis. Von dort aus reinigen wir in der Stadt Zürich und im Kanton Zürich – für Privatkunden ebenso wie für Unternehmen und Verwaltungen. Sie haben einen persönlichen Kontakt, wir arbeiten mit moderner Ausrüstung und erstellen für jeden Auftrag eine individuelle, verlässliche Offerte.",
            FaqPrices = "Fixpreise und weitere Angaben finden Sie in unserer",
            FaqPricesLink = "Preisübersicht",
            Eyebrow = "IHRE REINIGUNGSFIRMA IN ZÜRICH",
            WhyIntro = "Wir stehen für hohe Reinigungsqualität, moderne Ausstattung und eine persönliche, zuverlässige Zusammenarbeit.",
            H1 = "Reinigungsfirma Zürich",
            Subtitle = "Professionelle Reinigung für Privatkunden und Unternehmen",
            Intro = "Ein breites Angebot an Reinigungsdienstleistungen – zuverlässig, gründlich und flexibel in der Stadt Zürich und im gesamten Kanton.",
            Quote = "Unverbindliche Offerte anfragen",
            QuoteShort = "Offerte anfragen",
            Prices = "Unsere Preise",
            TrustHeading = "Bewertungen und Versicherung",
            ReviewsTemplate = "{n} Bewertungen",
            GoogleLabel = "Google-Bewertungen ansehen",
            ProvenExpertLabel = "Profil auf ProvenExpert ansehen",
            ServicesHeading = "Unsere Reinigungsdienstleistungen",
            ServicesIntro = "Für Privatkunden, Unternehmen und Verwaltungen – professionell, effizient und auf Ihre Bedürfnisse abgestimmt.",
            More = "Weitere Leistungen:",
            AllServices = "Alle Dienstleistungen ansehen",
            WhyHeading = "Warum Zürich Endreinigung?",
            ReviewsHeading = "KUNDENBEWERTUNGEN",
            AreaHeading = "Unser Einsatzgebiet",
            AreaText = "Wir reinigen in allen 12 Kreisen der Stadt Zürich sowie in weiteren Bezirken des Kantons Zürich, darunter Winterthur, Uster, Dietikon, Bülach, Horgen, Dielsdorf und Affoltern am Albis.",
            AreaLink = "Alle Regionen und Orte ansehen",
            AreaAlt = "Blick über die Stadt Zürich",
            FaqHeading = "Häufige Fragen zur Reinigungsfirma in Zürich",
            CtaHeading = "Jetzt unverbindliche Offerte anfragen",
            CtaText = "Erzählen Sie uns kurz von Ihrem Reinigungsbedarf – wir melden uns schnell und zuverlässig.",
            ReadMore = "Mehr lesen",
            ReadLess = "Weniger lesen",
            PrevReviews = "Vorherige Bewertungen",
            NextReviews = "Nächste Bewertungen",
            ReviewsDot = "Bewertungen",
            BarContact = "Kontakt",
            BarOptions = "Kontaktmöglichkeiten",
            BarCall = "Anrufen",
            BarWhatsApp = "WhatsApp schreiben",
        };

        public static readonly Copy CopyEn = new()
        {
            Title = "Cleaning Company Zurich | Professional Cleaning Services",
            Description = "Cleaning company in Zurich for private clients and businesses: window, office, practice, maintenance, pressure, deep and end-of-lease cleaning. Request a quote.",
            HeroAlt = "Blue and white Zürich Endreinigung cleaning company vehicle in front of a modern building",
            Home = "Home",
            OgLocale = "en_GB",
            InLanguage = "en",
            CatalogName = "Cleaning services by Zürich Endreinigung",
            CompanyHeading = "About Nekleevitch Services",
            CompanyText = "Zürich Endreinigung is run by Nekleevitch Services, a sole proprietorship based in Affoltern am Albis. From there we clean throughout the city and canton of Zurich – for private clients as well as businesses and property managers. You deal with one personal contact, we work with modern equipment and prepare an individual, dependable quote for every job.",
            FaqPrices = "Fixed prices and further details are in our",
            FaqPricesLink = "price overview",
            Eyebrow = "YOUR CLEANING COMPANY IN ZURICH",
            WhyIntro = "High cleaning standards, modern equipment and a personal, dependable working relationship.",
            H1 = "Cleaning Company Zurich",
            Subtitle = "Professional cleaning for private clients and businesses",
            Intro = "A wide range of cleaning services – reliable, thorough and flexible throughout the city and canton of Zurich.",
            Quote = "Request a non-binding quote",
            QuoteShort = "Request a quote",
            Prices = "Our prices",
            TrustHeading = "Reviews and insurance",
            ReviewsTemplate = "{n} reviews",
            GoogleLabel = "View Google reviews",
            ProvenExpertLabel = "View profile on ProvenExpert",
            ServicesHeading = "Our cleaning services",
            ServicesIntro = "For private clients, businesses and property managers – professional, efficient and tailored to your needs.",
            More = "More services:",
            AllServices = "View all services",
            WhyHeading = "Why Zürich Endreinigung?",
            ReviewsHeading = "CUSTOMER REVIEWS",
            AreaHeading = "Our service area",
            AreaText = "We clean in all 12 districts of the city of Zurich and in further districts of the canton, including Winterthur, Uster, Dietikon, Bülach, Horgen, Dielsdorf and Affoltern am Albis.",
            AreaLink = "View all regions and towns",
            AreaAlt = "View over the city of Zurich",
            FaqHeading = "Frequently asked questions about our cleaning company in Zurich",
            CtaHeading = "Request your non-binding quote today",
            CtaText = "Tell us briefly what you need cleaned – we will get back to you promptly.",
            ReadMore = "Read more",
            ReadLess = "Read less",
            PrevReviews = "Previous reviews",
            NextReviews = "Next reviews",
            ReviewsDot = "Reviews",
            BarContact = "Contact",
            BarOptions = "Contact options",
            BarCall = "Call",
            BarWhatsApp = "Message on WhatsApp",
        };

        public static Copy CopyFor(string lang) => lang == "en" ? CopyEn : CopyDe;

        public sealed record Faq(string Question, string Answer);

        // Broad company questions only: no apartment price bands and no calculator promises.
        public static readonly Faq[] FaqsDe =
        {
            new("Welche Reinigungen bietet Ihre Reinigungsfirma in Zürich an?",
                "Wir übernehmen Umzugs- und Endreinigungen, Fenster- und Storenreinigung, Büro- und Praxisreinigung, Unterhaltsreinigung, Hochdruckreinigung und Grundreinigung. Dazu kommen Baureinigung, Polsterreinigung und Spezialreinigungen."),
            new("Was kostet eine Reinigungsfirma in Zürich?",
                "Der Preis hängt von der Art der Reinigung, der Fläche, dem Zustand der Räume und dem gewünschten Intervall ab. Für viele Leistungen erstellen wir deshalb eine individuelle, unverbindliche Offerte. Wo wir mit Fixpreisen arbeiten, stehen diese auf unserer Preisseite."),
            new("Arbeiten Sie für Privatkunden und für Unternehmen?",
                "Ja. Wir reinigen für Privatpersonen, zum Beispiel Wohnungen und Häuser, und für Unternehmen, Praxen und Liegenschaftsverwaltungen, zum Beispiel Büros, Ladenlokale und Gewerbeflächen."),
            new("Bieten Sie einmalige und regelmässige Reinigungen an?",
                "Beides. Einmalige Aufträge sind etwa eine Grundreinigung, eine Fensterreinigung oder die Reinigung zur Wohnungsübergabe; für Umzugs- und Endreinigungen gilt dabei unsere Abnahmegarantie. Die regelmässige Unterhaltsreinigung von Büros, Praxen und Geschäftsräumen planen wir nach einem vereinbarten Intervall – täglich, wöchentlich oder individuell."),
            new("Ist Ihre Reinigungsfirma versichert?",
                "Ja. Wir verfügen über eine Betriebshaftpflichtversicherung bei AXA mit einer Deckungssumme bis CHF 5 Mio."),
            new("In welchen Gebieten ist Ihre Reinigungsfirma tätig?",
                "Wir reinigen in allen 12 Kreisen der Stadt Zürich sowie in weiteren Bezirken des Kantons Zürich, darunter in Winterthur, Uster, Dietikon, Bülach, Horgen, Dielsdorf und Affoltern am Albis. Unser Sitz ist in Affoltern am Albis."),
            new("Wie erhalte ich eine Offerte?",
                "Beschreiben Sie uns Ihren Reinigungsbedarf über das Kontaktformular, telefonisch unter 076 501 77 38 oder per WhatsApp. Hilfreich sind Angaben zum Objekt, zur Fläche, zur gewünschten Leistung und zum Wunschtermin. Auf dieser Grundlage erstellen wir Ihnen eine unverbindliche Offerte."),
            new("Bringen Sie Reinigungsmittel und Geräte mit?",
                "Ja. Wir bringen die benötigten Reinigungsmittel und Geräte mit und setzen je nach Auftrag die passende Technik ein, zum Beispiel Hochdruckgeräte für Aussenflächen."),
        };

        public static readonly Faq[] FaqsEn =
        {
            new("Which cleaning services does your company offer in Zurich?",
                "We carry out move-out and end-of-lease cleaning, window and blind cleaning, office and practice cleaning, regular maintenance cleaning, pressure washing and deep cleaning. We also offer post-construction, upholstery and specialist cleaning."),
            new("How much does a cleaning company in Zurich cost?",
                "The price depends on the type of cleaning, the area, the condition of the rooms and the interval you need. For many services we therefore prepare an individual, non-binding quote. Where we work with fixed prices, they are listed on our prices page."),
            new("Do you work for private clients and for businesses?",
                "Yes. We clean for private individuals, for example apartments and houses, and for businesses, practices and property managers, for example offices, shops and commercial premises."),
            new("Do you offer one-off and regular cleaning?",
                "Both. One-off jobs include a deep clean, window cleaning or cleaning for an apartment handover; our handover guarantee applies to move-out and end-of-lease cleaning. Regular maintenance cleaning of offices, practices and business premises is scheduled at an agreed interval – daily, weekly or individually."),
            new("Is your cleaning company insured?",
                "Yes. We hold business liability insurance with AXA with cover of up to CHF 5 million."),
            new("In which areas does your cleaning company work?",
                "We clean in all 12 districts of the city of Zurich and in further districts of the canton of Zurich, including Winterthur, Uster, Dietikon, Bülach, Horgen, Dielsdorf and Affoltern am Albis. We are based in Affoltern am Albis."),
            new("How do I get a quote?",
                "Tell us what you need cleaned using the contact form, by phone on 076 501 77 38 or by WhatsApp. Details of the property, the area, the service you need and your preferred date are helpful. We then prepare a non-binding quote for you."),
            new("Do you bring cleaning products and equipment?",
                "Yes. We bring the cleaning products and equipment required and use suitable equipment for each job, for example pressure washers for outdoor surfaces."),
        };

        public static Faq[] FaqsFor(string lang) => lang == "en" ? FaqsEn : FaqsDe;

        private static readonly JsonSerializerOptions JsonOpts = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        /// <summary>
        /// One graph for this page: the company page itself (AboutPage), its service catalogue (OfferCatalog, 7 cards +
        /// 4 secondary services) and its breadcrumb, all pointing at the sitewide #business / #website from _Layout.
        /// </summary>
        public static string BuildSchemaGraphJson(string lang)
        {
            var c = CopyFor(lang);
            var pageUrl = PageUrl(lang);
            Dictionary<string, object> Offer(string to, string name, string? description)
            {
                var service = new Dictionary<string, object> { ["@type"] = "Service", ["name"] = name };
                if (description != null) service["description"] = description;
                service["url"] = Absolute(to, lang);
                service["provider"] = new Dictionary<string, object> { ["@id"] = BusinessId };
                return new Dictionary<string, object> { ["@type"] = "Offer", ["url"] = Absolute(to, lang), ["itemOffered"] = service };
            }
            var offers = ServiceCards.Select(s => Offer(s.To, s.For(lang).Name, s.For(lang).Body))
                .Concat(MoreServices.Select(m => Offer(m.To, m.For(lang), null)))
                .ToList();
            var graph = new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@graph"] = new object[]
                {
                    new Dictionary<string, object>
                    {
                        ["@type"] = "AboutPage",
                        ["@id"] = pageUrl + "#aboutpage",
                        ["url"] = pageUrl,
                        ["name"] = c.Title,
                        ["headline"] = c.H1,
                        ["description"] = c.Description,
                        ["inLanguage"] = c.InLanguage,
                        ["isPartOf"] = new Dictionary<string, object> { ["@id"] = WebsiteId },
                        ["about"] = new Dictionary<string, object> { ["@id"] = BusinessId },
                        ["mainEntity"] = new Dictionary<string, object> { ["@id"] = BusinessId },
                        ["mentions"] = new Dictionary<string, object> { ["@id"] = pageUrl + "#services" },
                        ["breadcrumb"] = new Dictionary<string, object> { ["@id"] = pageUrl + "#breadcrumb" },
                    },
                    new Dictionary<string, object>
                    {
                        ["@type"] = "OfferCatalog",
                        ["@id"] = pageUrl + "#services",
                        ["name"] = c.CatalogName,
                        ["inLanguage"] = c.InLanguage,
                        ["numberOfItems"] = offers.Count,
                        ["itemListElement"] = offers,
                    },
                    new Dictionary<string, object>
                    {
                        ["@type"] = "BreadcrumbList",
                        ["@id"] = pageUrl + "#breadcrumb",
                        ["itemListElement"] = new object[]
                        {
                            new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = c.Home, ["item"] = Absolute("/", lang) },
                            new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = c.H1, ["item"] = pageUrl },
                        },
                    },
                },
            };
            return JsonSerializer.Serialize(graph, JsonOpts);
        }

        /// <summary>FAQPage with exactly the visible questions and answers (Lovable FAQSchema).</summary>
        public static string BuildFaqJson(string lang) => JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "FAQPage",
            ["mainEntity"] = FaqsFor(lang).Select(f => new Dictionary<string, object>
            {
                ["@type"] = "Question",
                ["name"] = f.Question,
                ["acceptedAnswer"] = new Dictionary<string, object> { ["@type"] = "Answer", ["text"] = f.Answer },
            }).ToList(),
        }, JsonOpts);
    }
}
