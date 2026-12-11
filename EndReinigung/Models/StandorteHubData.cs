using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace EndReinigung.Models
{
    /// <summary>
    /// C# port of rich-lease-shine/src/lib/standorteHubData.ts (commit 5dfef61) for the /standorte hub.
    /// All German/English copy, regions, municipalities, FAQ, image credits and the JSON-LD graph
    /// come from here, so the page and its structured data cannot drift apart (same idea as Lovable).
    /// Map geometry lives in StandorteMapData.
    /// </summary>
    public static class StandorteHubData
    {
        public const string SiteUrl = "https://zurich-endreinigung.ch";
        public const string SiteName = "Zürich Endreinigung";
        public const string PathDe = "/standorte";
        public const string PathEn = "/en/locations";

        public const string GooglePlaceId = "ChIJC48RWyzclEsRsHndo70t9eU";
        public const string GoogleUrl = "https://share.google/f60Gr7soQQux5lExT";
        public const string ProvenExpertUrl = "https://www.provenexpert.com/de-de/zuerich-endreinigung/";

        public const string StarPath =
            "M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z";

        public sealed record L(string De, string En)
        {
            public string this[string lang] => lang == "en" ? En : De;
        }

        public sealed record ShareImage(string Url, int Width, int Height, L Alt);

        /// <summary>Share image: the page's own Stadt Zürich photo, cropped to 1200x630 (wwwroot/og-standorte.jpg).</summary>
        public static readonly ShareImage HubShareImage = new(
            SiteUrl + "/og-standorte.jpg", 1200, 630,
            new L("Blick über die Limmat auf die Zürcher Altstadt", "View across the Limmat to Zurich's old town"));

        public sealed record Region(string Slug, string Group, string Url, string Image, L Label, L Name, L Description, L Cta);

        public sealed record Municipality(string Name, string Plz, string Url, string DistrictSlug);

        public sealed record ImageCredit(string Title, string Author, string Source, string License, string LicenseUrl);

        public sealed record Faq(string Question, string Answer);

        public sealed record MainPage(string Url, L Label);

        public sealed record TrustItem(string Key, L Title, L Detail);

        public sealed record CityFact(string Value, L Label);

        public sealed record CityDistrict(string Kreis, string Quarters);

        // ---- Regions -----------------------------------------------------------------------

        private static readonly L DistrictCta = new("Gemeinden entdecken", "Explore municipalities");

        private static Region District(string slug, string name, string examples, string url) => new(
            slug, "district", url, $"/img/standorte/{slug}.webp",
            new L($"Bezirk {name}", $"District of {name}"),
            new L(name, name),
            new L($"{examples} und weitere Gemeinden", $"{examples} and further municipalities"),
            DistrictCta);

        private static string BezirkUrl(string slug) => $"/umzugsreinigung-bezirk-{slug}";

        /// <summary>The city first, then the districts in alphabetical order.</summary>
        public static readonly IReadOnlyList<Region> Regions = new[]
        {
            new Region("zuerich", "city", "/umzugsreinigung-stadt-zuerich", "/img/standorte/zuerich-city.webp",
                new L("Stadt Zürich", "City of Zurich"),
                new L("Zürich Stadt", "Zurich City"),
                new L("Alle 12 Stadtkreise und 34 Quartiere", "All 12 city districts (Stadtkreise) and 34 quarters"),
                new L("Stadtkreise entdecken", "Explore city districts")),
            District("affoltern", "Affoltern", "Affoltern am Albis, Hedingen, Bonstetten", BezirkUrl("affoltern")),
            District("buelach", "Bülach", "Bülach, Kloten, Opfikon, Wallisellen", BezirkUrl("buelach")),
            District("dielsdorf", "Dielsdorf", "Dielsdorf, Regensdorf, Rümlang, Niederhasli", BezirkUrl("dielsdorf")),
            District("dietikon", "Dietikon", "Dietikon, Schlieren, Urdorf", BezirkUrl("dietikon")),
            District("horgen", "Horgen", "Adliswil, Thalwil, Kilchberg, Horgen, Wädenswil", "/umzugsreinigung-bezirk-horgen"),
            District("uster", "Uster", "Uster, Dübendorf, Volketswil", BezirkUrl("uster")),
            District("winterthur", "Winterthur", "Winterthur, Seuzach, Elgg", BezirkUrl("winterthur")),
        };

        /// <summary>Wikimedia photographs, cropped to 4:3 with restrained colour/contrast adjustments.</summary>
        public static readonly IReadOnlyDictionary<string, ImageCredit> ImageCredits = new Dictionary<string, ImageCredit>
        {
            ["affoltern"] = new("Reformierte Kirche Affoltern am Albis 4.JPG", "Sandro Senn",
                "https://commons.wikimedia.org/wiki/File:Reformierte_Kirche_Affoltern_am_Albis_4.JPG", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
            ["buelach"] = new("Bülach, Altstadt.JPG", "Charly Bernasconi",
                "https://commons.wikimedia.org/wiki/File:B%C3%BClach,_Altstadt.JPG", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
            ["dielsdorf"] = new("Dielsdorf - Wehntalerstrasse 2011-08-28 14-51-28.jpg", "Roland zh",
                "https://commons.wikimedia.org/wiki/File:Dielsdorf_-_Wehntalerstrasse_2011-08-28_14-51-28.jpg", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
            ["dietikon"] = new("Dietikon - Limmattal - Grunschen IMG 6123.JPG", "Roland zh",
                "https://commons.wikimedia.org/wiki/File:Dietikon_-_Limmattal_-_Grunschen_IMG_6123.JPG", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
            ["horgen"] = new("Horgen - Zürichsee 2010-06-01 17-33-30.jpg", "Roland zh",
                "https://commons.wikimedia.org/wiki/File:Horgen_-_Z%C3%BCrichsee_2010-06-01_17-33-30.jpg", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
            ["uster"] = new("Uster - Kirche - Schloss IMG 3550.jpg", "Roland zh",
                "https://commons.wikimedia.org/wiki/File:Uster_-_Kirche_-_Schloss_IMG_3550.jpg", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
            ["winterthur"] = new("Winterthur Stadthaus.jpg", "Ikiwaner",
                "https://commons.wikimedia.org/wiki/File:Winterthur_Stadthaus.jpg", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
        };

        /// <summary>Only municipalities whose own page already exists as a route.</summary>
        public static readonly IReadOnlyList<Municipality> Municipalities = new[]
        {
            new Municipality("Adliswil", "8134", "/umzugsreinigung-adliswil", "horgen"),
            new Municipality("Affoltern am Albis", "8910", "/umzugsreinigung-affoltern-am-albis", "affoltern"),
            new Municipality("Hedingen", "8908", "/umzugsreinigung-hedingen", "affoltern"),
            new Municipality("Knonau", "8934", "/umzugsreinigung-knonau", "affoltern"),
            new Municipality("Mettmenstetten", "8932", "/umzugsreinigung-mettmenstetten", "affoltern"),
        };

        public static readonly IReadOnlyList<MainPage> MainPages = new[]
        {
            new MainPage("/", new L("Endreinigung Zürich", "End-of-tenancy cleaning Zurich")),
            new MainPage("/umzugsreinigung-stadt-zuerich", new L("Umzugsreinigung Zürich", "Move-out cleaning Zurich")),
        };

        public static readonly IReadOnlyDictionary<string, IReadOnlyList<Faq>> Faqs = new Dictionary<string, IReadOnlyList<Faq>>
        {
            ["de"] = new[]
            {
                new Faq("In welchen Regionen sind Sie tätig?",
                    "Unser Einsatzgebiet umfasst die Stadt Zürich sowie zahlreiche Gemeinden und Bezirke des Kantons Zürich."),
                new Faq("Wo befindet sich Ihr Hauptsitz?",
                    "Unser Hauptsitz befindet sich an der Seewadelstrasse 5, 8910 Affoltern am Albis."),
                new Faq("Fallen zusätzliche Anfahrtskosten an?",
                    "Nein. Innerhalb unserer aufgeführten Einsatzgebiete ist die Anfahrt im vereinbarten Fixpreis enthalten."),
                new Faq("Wie finde ich die passende Seite für meinen Wohnort?",
                    "Wählen Sie auf dieser Seite Ihre Region – die Stadt Zürich oder Ihren Bezirk. Dort finden Sie die zugehörigen Stadtkreise oder Gemeinden und, wo vorhanden, die lokalen Seiten. Hat Ihr Wohnort keine eigene Seite, kontaktieren Sie uns direkt."),
                new Faq("Sind Aufträge ausserhalb des Kantons Zürich möglich?",
                    "Anfragen aus angrenzenden Kantonen prüfen wir individuell. Kontaktieren Sie uns für weitere Informationen."),
            },
            ["en"] = new[]
            {
                new Faq("Which regions do you serve?",
                    "Our service area covers the city of Zurich as well as numerous municipalities and districts of the canton of Zurich."),
                new Faq("Where is your head office?",
                    "Our head office is at Seewadelstrasse 5, 8910 Affoltern am Albis."),
                new Faq("Are there additional travel costs?",
                    "No. Within the service areas listed here, travel is included in the agreed fixed price."),
                new Faq("How do I find the right page for where I live?",
                    "Select your region on this page – the city of Zurich or your district. There you will find the city districts or municipalities that belong to it and, where available, the local pages. If your town has no page of its own, contact us directly."),
                new Faq("Do you take jobs outside the canton of Zurich?",
                    "We review enquiries from neighbouring cantons individually. Contact us for further information."),
            },
        };

        // ---- Copy ---------------------------------------------------------------------------

        public sealed class Copy
        {
            public string MetaTitle { get; init; } = "";
            public string MetaDescription { get; init; } = "";
            public string InLanguage { get; init; } = "";
            public string OgLocale { get; init; } = "";
            public string BreadcrumbLabel { get; init; } = "";
            public string BreadcrumbHome { get; init; } = "";
            public string BreadcrumbCurrent { get; init; } = "";
            public string H1 { get; init; } = "";
            public string MainPagesIntro { get; init; } = "";
            public string TldrTitle { get; init; } = "";
            public string TldrBody { get; init; } = "";
            public string[] TldrBullets { get; init; } = Array.Empty<string>();
            public string Eyebrow { get; init; } = "";
            public string HeroTagline { get; init; } = "";
            public string ProjectsHeading { get; init; } = "";
            public string HeroLead { get; init; } = "";
            public string SecondaryCta { get; init; } = "";
            public string MapAltTemplate { get; init; } = "";
            public string MapLegend { get; init; } = "";
            public string MapLake { get; init; } = "";
            public string MapCredit { get; init; } = "";
            public string MapNearbyLabel { get; init; } = "";
            public string MapSelect { get; init; } = "";
            public string MapConfirmTemplate { get; init; } = "";
            public string MapShow { get; init; } = "";
            public string CantonEyebrow { get; init; } = "";
            public string CantonIntroTemplate { get; init; } = "";
            public string CantonCtaTemplate { get; init; } = "";
            public string CantonMapAltTemplate { get; init; } = "";
            public string MapZoomIn { get; init; } = "";
            public string MapZoomOut { get; init; } = "";
            public string MapBase { get; init; } = "";
            public string SearchServiceArea { get; init; } = "";
            public string SearchMunicipalitiesPartial { get; init; } = "";
            public string SearchMunicipalitiesOne { get; init; } = "";
            public string SearchMunicipalitiesMany { get; init; } = "";
            public string SearchMunicipalitiesLink { get; init; } = "";
            public string TrustHeading { get; init; } = "";
            public string RatingLabelTemplate { get; init; } = "";
            public string GoogleLabel { get; init; } = "";
            public string ProvenExpertLabel { get; init; } = "";
            public string FloatingTrustLabel { get; init; } = "";
            public string FloatingTopRated { get; init; } = "";
            public string FloatingTrustCollapse { get; init; } = "";
            public string FloatingTrustExpand { get; init; } = "";
            public string FloatingProfileLink { get; init; } = "";
            public string SearchTitle { get; init; } = "";
            public string SearchIntro { get; init; } = "";
            public string SearchLabel { get; init; } = "";
            public string SearchPlaceholder { get; init; } = "";
            public string SearchClear { get; init; } = "";
            public string SearchHint { get; init; } = "";
            public string SearchCountOne { get; init; } = "";
            public string SearchCountManyTemplate { get; init; } = "";
            public string SearchOwnPage { get; init; } = "";
            public string SearchRegionPageTemplate { get; init; } = "";
            public string SearchNoMatchTemplate { get; init; } = "";
            public string ImageCredits { get; init; } = "";
            public string ImageCreditsNote { get; init; } = "";
            public string ContactLink { get; init; } = "";
            public string CityNote { get; init; } = "";
            public string DistrictEyebrow { get; init; } = "";
            public string OtherTitle { get; init; } = "";
            public string OtherText { get; init; } = "";
            public string CtaBandTitle { get; init; } = "";
            public string CtaBandText { get; init; } = "";
            public string RegionsHeading { get; init; } = "";
            public string MunicipalitiesHeading { get; init; } = "";
            public string MunicipalitiesIntro { get; init; } = "";
            public string ItemListName { get; init; } = "";
            public string FaqHeading { get; init; } = "";
            public string CalculatorCta { get; init; } = "";
            public string ContactTitle { get; init; } = "";
            public string ContactSubtitle { get; init; } = "";

            public string MapAlt(string served, string other) =>
                MapAltTemplate.Replace("{served}", served).Replace("{other}", other);

            public string RatingLabel(string rating) => RatingLabelTemplate.Replace("{rating}", rating);

            public string MapConfirm(string place, string canton) =>
                MapConfirmTemplate.Replace("{place}", place).Replace("{canton}", canton);

            public string CantonIntro(string canton) => CantonIntroTemplate.Replace("{canton}", canton);

            public string CantonCta(string canton) => CantonCtaTemplate.Replace("{canton}", canton);

            public string CantonMapAlt(string canton) => CantonMapAltTemplate.Replace("{canton}", canton);
        }

        public static readonly Copy CopyDe = new()
        {
            MetaTitle = "Standorte & Einsatzgebiete im Kanton Zürich",
            MetaDescription = "Wir reinigen in allen 12 Zürcher Stadtkreisen und in sieben weiteren Bezirken. Finden Sie Ihre Gemeinde über die PLZ-Suche. Die Anfahrt ist im Fixpreis inbegriffen.",
            InLanguage = "de-CH",
            OgLocale = "de_CH",
            BreadcrumbLabel = "Brotkrümelnavigation",
            BreadcrumbHome = "Start",
            BreadcrumbCurrent = "Standorte",
            H1 = "Ihre Reinigungsfirma in der Region Zürich",
            MainPagesIntro = "Informationen zu Leistungen, Fixpreisen und Abnahmegarantie finden Sie auf unseren Hauptseiten:",
            TldrTitle = "Kurz erklärt",
            TldrBody = "Diese Seite führt Sie zu unseren Einsatzgebieten im Kanton Zürich. Unser Hauptsitz liegt an der Seewadelstrasse 5 in 8910 Affoltern am Albis.",
            TldrBullets = new[]
            {
                "Alle 12 Zürcher Stadtkreise",
                "Städte und Gemeinden",
                "Anfahrt im Fixpreis inklusive",
                "Hauptsitz in Affoltern am Albis",
            },
            Eyebrow = "Stadt Zürich · Zürichsee · Säuliamt",
            HeroTagline = "Professionelle Endreinigung mit Abnahmegarantie – auch in Ihrer Gemeinde.",
            ProjectsHeading = "Unsere Reinigungen in der Region Zürich",
            HeroLead = "Von der Stadt Zürich über das linke Zürichseeufer bis zum Säuliamt: Wählen Sie Ihren Stadtkreis, Bezirk oder Ihre Gemeinde.",
            SecondaryCta = "Region entdecken",
            MapAltTemplate = "Karte des Kantons Zürich mit seinen Bezirken. Hervorgehoben sind unsere Einsatzgebiete: {served}. Nicht hervorgehoben: {other}.",
            MapLegend = "Unsere Einsatzgebiete",
            MapLake = "Zürichsee",
            MapCredit = "Geodaten © swisstopo",
            MapNearbyLabel = "Weitere Einsatzgebiete nach Kanton",
            MapSelect = "Ort wählen",
            MapConfirmTemplate = "Ja, wir reinigen in {place} (Kanton {canton}).",
            MapShow = "Auf der Karte zeigen",
            CantonEyebrow = "Kanton",
            CantonIntroTemplate = "In diesen Orten im Kanton {canton} reinigen wir.",
            CantonCtaTemplate = "Anfrage für den Kanton {canton}",
            CantonMapAltTemplate = "Karte unseres Einsatzgebiets im Kanton {canton}",
            MapZoomIn = "Säuliamt, Freiamt und Zug vergrössern",
            MapZoomOut = "Ganzen Kanton zeigen",
            MapBase = "Unser Standort: Affoltern am Albis",
            SearchServiceArea = "Anfrage für diesen Ort",
            SearchMunicipalitiesPartial = "nur Gebiet der ",
            SearchMunicipalitiesOne = "Gemeinde",
            SearchMunicipalitiesMany = "Gemeinden",
            SearchMunicipalitiesLink = " ",
            TrustHeading = "Darauf können Sie sich verlassen",
            RatingLabelTemplate = "{rating}/5 Bewertung auf",
            GoogleLabel = "Google-Bewertungen ansehen",
            ProvenExpertLabel = "Zürich Endreinigung auf ProvenExpert",
            FloatingTrustLabel = "Bewertungen und Profile",
            FloatingTopRated = "Top bewertet bei",
            FloatingTrustCollapse = "Bewertungen ausblenden",
            FloatingTrustExpand = "Bewertungen einblenden",
            FloatingProfileLink = "Sehr Gut",
            SearchTitle = "Finden Sie Ihre lokale Seite",
            SearchIntro = "Der direkte Weg zu Ihrer Gemeinde oder Region.",
            SearchLabel = "Gemeinde oder PLZ suchen",
            SearchPlaceholder = "z. B. Thalwil oder 8800",
            SearchClear = "Suche löschen",
            SearchHint = "Die Suche führt nur zu bestehenden Seiten: zur eigenen Gemeindeseite oder zur Seite der zugehörigen Region.",
            SearchCountOne = "1 Treffer",
            SearchCountManyTemplate = "{n} Treffer",
            SearchOwnPage = "Eigene Seite",
            SearchRegionPageTemplate = "Seite {region}",
            SearchNoMatchTemplate = "Kein Treffer für «{q}». Die Suche kennt nur die hier aufgeführten Gemeinden und Postleitzahlen – Anfragen für weitere Orte prüfen wir individuell.",
            ImageCredits = "Bildnachweise",
            ImageCreditsNote = "Das Stadt-Zürich-Foto wurde vom Betreiber bereitgestellt; die übrigen sieben Regionalfotos stammen von Wikimedia Commons und wurden für diese Seite auf 4:3 zugeschnitten und farblich angeglichen.",
            ContactLink = "Kontakt aufnehmen",
            CityNote = "Von der Altstadt im Kreis 1 bis Schwamendingen im Kreis 12.",
            DistrictEyebrow = "Bezirk",
            OtherTitle = "Ihr Ort ist nicht dabei?",
            OtherText = "Anfragen aus weiteren Gemeinden prüfen wir individuell.",
            CtaBandTitle = "Wissen Sie schon, wo wir reinigen sollen?",
            CtaBandText = "Geben Sie Ihre Postleitzahl und Wohnungsgrösse an und sehen Sie Ihren Fixpreis.",
            RegionsHeading = "Wählen Sie Ihre Region",
            MunicipalitiesHeading = "Direkt zu Ihrer Gemeinde",
            MunicipalitiesIntro = "Für diese Gemeinden gibt es bereits eine eigene lokale Seite. Alle weiteren Gemeinden finden Sie auf der Seite Ihres Bezirks.",
            ItemListName = "Regionen und Gemeinden im Einsatzgebiet",
            FaqHeading = "Häufige Fragen zu unserem Einsatzgebiet",
            CalculatorCta = "Preis für meine Adresse berechnen",
            ContactTitle = "Ist Ihr Wohnort in unserem Einsatzgebiet?",
            ContactSubtitle = "Sie haben Fragen zu Ihrem Standort oder möchten eine individuelle Offerte erhalten? Kontaktieren Sie uns unverbindlich.",
        };

        public static readonly Copy CopyEn = new()
        {
            MetaTitle = "Locations & Service Areas in the Canton of Zurich",
            MetaDescription = "Explore our service areas in the canton of Zurich. Find your city district, district or municipality and learn about our local cleaning services.",
            InLanguage = "en",
            OgLocale = "en_GB",
            BreadcrumbLabel = "Breadcrumb",
            BreadcrumbHome = "Home",
            BreadcrumbCurrent = "Locations",
            H1 = "Your cleaning company in the Zurich region",
            MainPagesIntro = "You will find information on services, fixed prices and the handover guarantee on our main pages:",
            TldrTitle = "In brief",
            TldrBody = "This page takes you to our service areas in the canton of Zurich. Our head office is at Seewadelstrasse 5, 8910 Affoltern am Albis.",
            TldrBullets = new[]
            {
                "All 12 Zurich city districts",
                "Towns and municipalities",
                "Travel included in the fixed price",
                "Head office in Affoltern am Albis",
            },
            Eyebrow = "City of Zurich · Lake Zurich · Säuliamt",
            HeroTagline = "Professional end-of-tenancy cleaning with a handover guarantee – in your municipality too.",
            ProjectsHeading = "Our cleaning projects in the Zurich region",
            HeroLead = "From the city of Zurich along the left shore of Lake Zurich to the Säuliamt: choose your city district, district or municipality.",
            SecondaryCta = "Explore regions",
            MapAltTemplate = "Map of the canton of Zurich with its districts. Our service areas are highlighted: {served}. Not highlighted: {other}.",
            MapLegend = "Our service areas",
            MapLake = "Lake Zurich",
            MapCredit = "Geodata © swisstopo",
            MapNearbyLabel = "Additional service areas by canton",
            MapSelect = "Choose a locality",
            MapConfirmTemplate = "Yes, we clean in {place} (canton of {canton}).",
            MapShow = "Show on the map",
            CantonEyebrow = "Canton of",
            CantonIntroTemplate = "We clean in these places in the canton of {canton}.",
            CantonCtaTemplate = "Enquire for the canton of {canton}",
            CantonMapAltTemplate = "Map of our service area in the canton of {canton}",
            MapZoomIn = "Zoom in on Säuliamt, Freiamt and Zug",
            MapZoomOut = "Show the whole canton",
            MapBase = "Our base: Affoltern am Albis",
            SearchServiceArea = "Enquire for this locality",
            SearchMunicipalitiesPartial = "only the part in the ",
            SearchMunicipalitiesOne = "municipality",
            SearchMunicipalitiesMany = "municipalities",
            SearchMunicipalitiesLink = " of ",
            TrustHeading = "What you can rely on",
            RatingLabelTemplate = "{rating}/5 Rating on",
            GoogleLabel = "View Google reviews",
            ProvenExpertLabel = "Zürich Endreinigung on ProvenExpert",
            FloatingTrustLabel = "Reviews and profiles",
            FloatingTopRated = "Top rated on",
            FloatingTrustCollapse = "Hide reviews",
            FloatingTrustExpand = "Show reviews",
            FloatingProfileLink = "Very Good",
            SearchTitle = "Find your local page",
            SearchIntro = "The direct route to your municipality or region.",
            SearchLabel = "Search by municipality or postcode",
            SearchPlaceholder = "e.g. Thalwil or 8800",
            SearchClear = "Clear search",
            SearchHint = "The search only leads to existing pages: the municipality's own page or the page of the region it belongs to.",
            SearchCountOne = "1 result",
            SearchCountManyTemplate = "{n} results",
            SearchOwnPage = "Own page",
            SearchRegionPageTemplate = "{region} page",
            SearchNoMatchTemplate = "No result for \"{q}\". The search only knows the municipalities and postcodes listed here – we review enquiries for other places individually.",
            ImageCredits = "Image credits",
            ImageCreditsNote = "The City of Zurich photo was supplied by the owner; the other seven regional photographs are from Wikimedia Commons, cropped to 4:3 and colour-adjusted for this page.",
            ContactLink = "Get in touch",
            CityNote = "From the old town in Kreis 1 to Schwamendingen in Kreis 12.",
            DistrictEyebrow = "District of",
            OtherTitle = "Your town is not listed?",
            OtherText = "We review enquiries from other municipalities individually.",
            CtaBandTitle = "Already know where we should clean?",
            CtaBandText = "Enter your postcode and apartment size to see your fixed price.",
            RegionsHeading = "Choose your region",
            MunicipalitiesHeading = "Straight to your municipality",
            MunicipalitiesIntro = "These municipalities already have a local page of their own. You will find all other municipalities on the page for your district.",
            ItemListName = "Regions and municipalities in our service area",
            FaqHeading = "Frequently asked questions about our service area",
            CalculatorCta = "Calculate the price for my address",
            ContactTitle = "Is your town in our service area?",
            ContactSubtitle = "Do you have questions about your location or would you like an individual quote? Contact us without obligation.",
        };

        public static Copy CopyFor(string lang) => lang == "en" ? CopyEn : CopyDe;

        // ---- Trust strip ---------------------------------------------------------------------

        public static readonly L Insurance = new(
            "Betriebshaftpflicht bis CHF 5 Mio. bei AXA",
            "Business liability insurance up to CHF 5 million with AXA");

        public const string InsuranceProvider = "AXA";
        public static readonly L InsuranceAmount = new("CHF 5 Mio.", "CHF 5 million");
        public static readonly L InsuranceLabel = new("Betriebshaftpflicht", "Business liability insurance");

        public static readonly IReadOnlyList<TrustItem> Trust = new[]
        {
            new TrustItem("guarantee", new L("Abnahmegarantie", "Handover guarantee"),
                new L("Kostenlose Nachreinigung bei reinigungsbedingten Beanstandungen im vereinbarten Leistungsumfang.",
                      "Free re-cleaning for cleaning-related complaints within the agreed scope.")),
            new TrustItem("travel", new L("Anfahrt im Fixpreis inklusive", "Travel included in the fixed price"),
                new L("Innerhalb der aufgeführten Einsatzgebiete.", "Within the listed service areas.")),
            new TrustItem("price", new L("Transparente Fixpreise", "Transparent fixed prices"),
                new L("Vor dem Auftrag vereinbart.", "Agreed before the job starts.")),
            new TrustItem("insurance", Insurance,
                new L("Versicherungsschutz unseres Betriebs.", "Insurance cover held by our company.")),
        };

        public static readonly IReadOnlyList<CityFact> CityFacts = new[]
        {
            new CityFact("12", new L("Stadtkreise", "city districts")),
            new CityFact("34", new L("Quartiere", "quarters")),
        };

        public static readonly L CityDistrictsHeading = new("Die Stadtkreise der Stadt Zürich", "The city districts (Kreise) of Zurich");

        // ---- Municipality registry (Lovable bezirkPagesData.gemeinden; the city entries feed the Kreis pills and the
        // search's Kreis entries, all other searchable localities come from StandorteSearchData) ----

        private static IReadOnlyList<(string Name, string Plz)> G(params (string, string)[] items) => items;

        private static readonly IReadOnlyDictionary<string, IReadOnlyList<(string Name, string Plz)>> Gemeinden =
            new Dictionary<string, IReadOnlyList<(string Name, string Plz)>>
            {
                ["zuerich"] = G(
                    ("Kreis 1 (Altstadt)", "8001"), ("Kreis 2 (Enge, Wollishofen)", "8002"), ("Kreis 3 (Wiedikon)", "8003"),
                    ("Kreis 4 (Aussersihl)", "8004"), ("Kreis 5 (Industriequartier)", "8005"), ("Kreis 6 (Oberstrass, Unterstrass)", "8006"),
                    ("Kreis 7 (Fluntern, Hottingen)", "8032"), ("Kreis 8 (Seefeld, Riesbach)", "8008"), ("Kreis 9 (Albisrieden, Altstetten)", "8047"),
                    ("Kreis 10 (Höngg, Wipkingen)", "8037"), ("Kreis 11 (Affoltern, Oerlikon, Seebach)", "8050"), ("Kreis 12 (Schwamendingen)", "8051")),
                ["affoltern"] = G(
                    ("Aeugst am Albis", "8914"), ("Affoltern am Albis", "8910"), ("Bonstetten", "8906"), ("Hausen am Albis", "8915"),
                    ("Hedingen", "8908"), ("Kappel am Albis", "8926"), ("Knonau", "8934"), ("Maschwanden", "8933"),
                    ("Mettmenstetten", "8932"), ("Obfelden", "8912"), ("Ottenbach", "8913"), ("Rifferswil", "8911"),
                    ("Stallikon", "8143"), ("Wettswil am Albis", "8907")),
                ["buelach"] = G(
                    ("Bachenbülach", "8184"), ("Bassersdorf", "8303"), ("Bülach", "8180"), ("Dietlikon", "8305"), ("Eglisau", "8193"),
                    ("Embrach", "8424"), ("Freienstein-Teufen", "8427"), ("Glattfelden", "8192"), ("Hochfelden", "8182"), ("Höri", "8181"),
                    ("Hüntwangen", "8194"), ("Kloten", "8302"), ("Lufingen", "8426"), ("Nürensdorf", "8309"), ("Oberembrach", "8425"),
                    ("Opfikon", "8152"), ("Rafz", "8197"), ("Rorbas", "8427"), ("Wallisellen", "8304"), ("Wasterkingen", "8195"),
                    ("Wil", "8196"), ("Winkel", "8185")),
                ["dielsdorf"] = G(
                    ("Bachs", "8164"), ("Boppelsen", "8113"), ("Buchs", "8107"), ("Dällikon", "8108"), ("Dänikon", "8114"),
                    ("Dielsdorf", "8157"), ("Hüttikon", "8115"), ("Neerach", "8173"), ("Niederglatt", "8172"), ("Niederhasli", "8155"),
                    ("Niederweningen", "8166"), ("Oberglatt", "8154"), ("Oberweningen", "8165"), ("Otelfingen", "8112"), ("Regensberg", "8158"),
                    ("Regensdorf", "8105"), ("Rümlang", "8153"), ("Schleinikon", "8165"), ("Schöfflisdorf", "8165"), ("Stadel", "8174"),
                    ("Steinmaur", "8162"), ("Weiach", "8187")),
                ["dietikon"] = G(
                    ("Aesch", "8904"), ("Birmensdorf", "8903"), ("Dietikon", "8953"), ("Geroldswil", "8954"), ("Oberengstringen", "8102"),
                    ("Oetwil an der Limmat", "8955"), ("Schlieren", "8952"), ("Uitikon", "8142"), ("Unterengstringen", "8103"),
                    ("Urdorf", "8902"), ("Weiningen", "8104")),
                ["uster"] = G(
                    ("Dübendorf", "8600"), ("Egg", "8132"), ("Fällanden", "8117"), ("Greifensee", "8606"), ("Maur", "8124"),
                    ("Mönchaltorf", "8617"), ("Schwerzenbach", "8603"), ("Uster", "8610"), ("Volketswil", "8604"), ("Wangen-Brüttisellen", "8306")),
                ["winterthur"] = G(
                    ("Brütten", "8311"), ("Dättlikon", "8421"), ("Dinhard", "8474"), ("Elgg", "8353"), ("Elsau", "8352"),
                    ("Hagenbuch", "8523"), ("Hettlingen", "8442"), ("Neftenbach", "8413"), ("Pfungen", "8422"), ("Rickenbach", "8545"),
                    ("Schlatt", "8418"), ("Seuzach", "8472"), ("Turbenthal", "8488"), ("Wiesendangen", "8542"), ("Winterthur", "8400"), ("Zell", "8486")),
            };

        /// <summary>The city's Kreise with their quarters, read from the shared city data.</summary>
        public static readonly IReadOnlyList<CityDistrict> CityDistricts = Gemeinden["zuerich"]
            .Select(g => Regex.Match(g.Name, @"^(Kreis \d+) \((.+)\)$"))
            .Where(m => m.Success)
            .Select(m => new CityDistrict(m.Groups[1].Value, m.Groups[2].Value))
            .ToList();

        // ---- Derived lists -----------------------------------------------------------------

        /// <summary>German path -> URL for the given language (English pages use the /en URL where one exists).</summary>
        public static string LocalPath(string dePath, string lang) =>
            lang == "en" ? (LocalizedRoutes.ToEn(dePath) ?? dePath) : dePath;

        public static string PageUrl(string lang) => SiteUrl + (lang == "en" ? PathEn : PathDe);

        public static string HomeUrl(string lang) => SiteUrl + (lang == "en" ? "/en" : "/");

        /// <summary>Every link shown as a region card or municipality link, in display order.</summary>
        public static IReadOnlyList<(string Name, string DeUrl)> ListItems(string lang) =>
            Regions.Select(r => (r.Label[lang], r.Url))
                .Concat(Municipalities.Select(m => (m.Name, m.Url)))
                .ToList();

        public static Region RegionBySlug(string slug) => Regions.First(r => r.Slug == slug);

        /// <summary>The city's Kreis names by postcode ("Kreis 1 (Altstadt)"), from the shared city data.</summary>
        public static IReadOnlyDictionary<string, string> CityKreisByPlz() =>
            Gemeinden["zuerich"].ToDictionary(g => g.Plz, g => g.Name);

        // ---- Rating --------------------------------------------------------------------------

        /// <summary>Only a finite rating from 1 to 5 is shown; there is no review count anywhere on the hub.</summary>
        public static double? VerifiedRating()
        {
            var r = GoogleReviewData.Snapshot.Rating;
            return double.IsFinite(r) && r >= 1 && r <= 5 ? r : null;
        }

        /// <summary>Share of each of the five stars to fill (0-1) for a rating shown to one decimal.</summary>
        public static double[] StarFills(double rating)
        {
            static double R1(double v) => Math.Floor(v * 10 + 0.5) / 10;
            var shown = R1(rating);
            return Enumerable.Range(0, 5).Select(i => Math.Min(1, Math.Max(0, R1(shown - i)))).ToArray();
        }

        // ---- JSON-LD --------------------------------------------------------------------------

        public static readonly JsonSerializerOptions JsonOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        /// <summary>
        /// The page's whole structured data as one graph (port of buildHubSchemaGraph). The business and the
        /// website are defined once in _Layout and only referenced here by @id. The only adaptation: on the
        /// English page the page URL and destination URLs are the /en ones.
        /// </summary>
        public static string BuildSchemaGraphJson(string lang)
        {
            var copy = CopyFor(lang);
            var pageUrl = PageUrl(lang);
            string Id(string fragment) => $"{pageUrl}#{fragment}";
            var business = new Dictionary<string, object> { ["@id"] = $"{SiteUrl}/#business" };
            var items = ListItems(lang);

            var graph = new List<object>
            {
                new Dictionary<string, object>
                {
                    ["@type"] = "CollectionPage",
                    ["@id"] = Id("collection"),
                    ["url"] = pageUrl,
                    ["name"] = copy.MetaTitle,
                    ["headline"] = copy.H1,
                    ["description"] = copy.MetaDescription,
                    ["inLanguage"] = copy.InLanguage,
                    ["isPartOf"] = new Dictionary<string, object> { ["@id"] = $"{SiteUrl}/#website" },
                    ["about"] = business,
                    ["publisher"] = business,
                    ["breadcrumb"] = new Dictionary<string, object> { ["@id"] = Id("breadcrumb") },
                    ["primaryImageOfPage"] = new Dictionary<string, object> { ["@id"] = Id("primaryimage") },
                    ["hasPart"] = new Dictionary<string, object> { ["@id"] = Id("faq") },
                    ["mainEntity"] = new Dictionary<string, object>
                    {
                        ["@type"] = "ItemList",
                        ["@id"] = Id("regions"),
                        ["name"] = copy.ItemListName,
                        ["numberOfItems"] = items.Count,
                        ["itemListElement"] = items.Select((item, idx) =>
                        {
                            var url = SiteUrl + LocalPath(item.DeUrl, lang);
                            return (object)new Dictionary<string, object>
                            {
                                ["@type"] = "ListItem",
                                ["position"] = idx + 1,
                                ["name"] = item.Name,
                                ["item"] = new Dictionary<string, object>
                                {
                                    ["@type"] = "WebPage", ["@id"] = url, ["url"] = url, ["name"] = item.Name,
                                },
                            };
                        }).ToList(),
                    },
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "BreadcrumbList",
                    ["@id"] = Id("breadcrumb"),
                    ["itemListElement"] = new List<object>
                    {
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = copy.BreadcrumbHome, ["item"] = HomeUrl(lang) },
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = copy.BreadcrumbCurrent, ["item"] = pageUrl },
                    },
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "ImageObject",
                    ["@id"] = Id("primaryimage"),
                    ["url"] = HubShareImage.Url,
                    ["contentUrl"] = HubShareImage.Url,
                    ["width"] = HubShareImage.Width,
                    ["height"] = HubShareImage.Height,
                    ["caption"] = HubShareImage.Alt[lang],
                    ["inLanguage"] = copy.InLanguage,
                },
                new Dictionary<string, object>
                {
                    // The visible question section of this page, not a second page.
                    ["@type"] = "FAQPage",
                    ["@id"] = Id("faq"),
                    ["name"] = copy.FaqHeading,
                    ["inLanguage"] = copy.InLanguage,
                    ["isPartOf"] = new Dictionary<string, object> { ["@id"] = Id("collection") },
                    ["mainEntity"] = Faqs[lang].Select(f => (object)new Dictionary<string, object>
                    {
                        ["@type"] = "Question",
                        ["name"] = f.Question,
                        ["acceptedAnswer"] = new Dictionary<string, object> { ["@type"] = "Answer", ["text"] = f.Answer },
                    }).ToList(),
                },
            };

            return JsonSerializer.Serialize(new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@graph"] = graph,
            }, JsonOptions);
        }

        // ---- Search data for the page script ---------------------------------------------------

        public static string SearchDataJson(string lang)
        {
            var copy = CopyFor(lang);
            return JsonSerializer.Serialize(new Dictionary<string, object>
            {
                // [postcode, official locality, municipality, hub region, share %, partial]: the page script builds the
                // index from these rows exactly like hubSearchIndex in standorteHubData.ts.
                ["rows"] = StandorteSearchData.Rows.Concat(StandorteNearbyData.PlzRows)
                    .Select(r => new object[] { r.Plz, r.Locality, r.Municipality, r.Slug, r.Share, r.Partial }).ToList(),
                ["regions"] = Regions.ToDictionary(r => r.Slug, r => new Dictionary<string, object>
                {
                    ["label"] = r.Label[lang],
                    ["url"] = LocalPath(r.Url, lang),
                }),
                ["own"] = Municipalities.Select(m => new Dictionary<string, object>
                {
                    ["name"] = m.Name,
                    ["slug"] = m.DistrictSlug,
                    ["url"] = LocalPath(m.Url, lang),
                }).ToList(),
                ["nearby"] = StandorteNearbyData.Groups.ToDictionary(g => g.Slug, g => new Dictionary<string, object>
                {
                    ["label"] = g.Label[lang],
                    ["name"] = g.Name,
                    ["canton"] = g.Canton,
                }),
                ["kreis"] = CityKreisByPlz(),
                ["places"] = StandorteNearbyData.Places.Select(p =>
                {
                    var pos = StandorteMapData.Position(p.Easting, p.Northing);
                    return new Dictionary<string, object>
                    {
                        ["name"] = p.Name,
                        ["plz"] = p.Plz,
                        ["municipality"] = p.Municipality,
                        ["canton"] = p.Canton,
                        ["x"] = Math.Round(pos.X, 4),
                        ["y"] = Math.Round(pos.Y, 4),
                    };
                }).ToList(),
                ["limit"] = 8,
                ["countOne"] = copy.SearchCountOne,
                ["countMany"] = copy.SearchCountManyTemplate,
                ["ownPage"] = copy.SearchOwnPage,
                ["regionPage"] = copy.SearchRegionPageTemplate,
                ["noMatch"] = copy.SearchNoMatchTemplate,
                ["mapConfirm"] = copy.MapConfirmTemplate,
                ["mapShow"] = copy.MapShow,
                ["serviceArea"] = copy.SearchServiceArea,
                ["munPartial"] = copy.SearchMunicipalitiesPartial,
                ["munOne"] = copy.SearchMunicipalitiesOne,
                ["munMany"] = copy.SearchMunicipalitiesMany,
                ["munLink"] = copy.SearchMunicipalitiesLink,
            }, JsonOptions);
        }

        public static string Num(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
