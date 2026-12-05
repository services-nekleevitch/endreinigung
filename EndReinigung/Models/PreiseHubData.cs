using System.Globalization;
using System.Text.Json;
using EndReinigung.Services;

namespace EndReinigung.Models
{
    /// <summary>
    /// C# port of rich-lease-shine/src/lib/preiseHubData.ts (commit 33a523a) for the /preise price hub.
    /// Every amount shown is an existing tariff: apartment and house move-out prices and the calculator extras are read
    /// from Services/PriceCalculator (the calculator's own table), construction cleaning from BaureinigungPricing.
    /// The other services' amounts live inside their own pages; they are repeated here once, exactly as in Lovable.
    /// German and English copy are Lovable's approved wording. All URLs are German paths; English pages get the
    /// /en URL from LocalizedRoutes (markup: link tag helper, JSON-LD: <see cref="Url"/>).
    /// </summary>
    public static class PreiseHubData
    {
        public const string SiteUrl = LocalizedRoutes.SiteUrl;
        public const string PathDe = "/preise";
        public const string PathEn = "/en/prices";
        public const string TableId = "preise-nach-zimmerzahl";
        public const string DefaultRoom = "3.5";

        public sealed record L(string De, string En)
        {
            public string this[string lang] => lang == "en" ? En : De;
        }

        private static L Same(string text) => new(text, text);

        // ---- Formatting ------------------------------------------------------------------------

        /// <summary>1349 -> "1’349" (Lovable formatChf, typographic apostrophe).</summary>
        public static string FormatChf(int amount) =>
            amount.ToString("#,0", CultureInfo.InvariantCulture).Replace(",", "’");

        public static string Chf(int amount) => $"CHF {FormatChf(amount)}";

        private static string Range(int from, int to) => $"CHF {FormatChf(from)}–{FormatChf(to)}";

        private static L Rooms(string size) => new($"{size} Zimmer", size == "1" ? "1 room" : $"{size} rooms");

        /// <summary>"3.5 Zimmer" / "3.5 rooms", singular for exactly one room.</summary>
        public static string RoomsLabel(string size, string lang) => Rooms(size)[lang];

        public static string PageUrl(string lang) => SiteUrl + (lang == "en" ? PathEn : PathDe);

        /// <summary>Absolute URL of a German path in the given language.</summary>
        public static string Url(string dePath, string lang)
        {
            if (lang != "en") return SiteUrl + dePath;
            var cut = dePath.IndexOfAny(new[] { '?', '#' });
            var path = cut < 0 ? dePath : dePath.Substring(0, cut);
            var rest = cut < 0 ? "" : dePath.Substring(cut);
            return SiteUrl + (LocalizedRoutes.ToEn(path) ?? path) + rest;
        }

        // ---- Move-out cleaning (shared calculator table) ----------------------------------------

        public sealed record RoomPrice(string Rooms, int Price);

        public static IReadOnlyList<RoomPrice> RoomPrices =>
            PriceCalculator.ApartmentRoomPrices.Select(r => new RoomPrice(r.Rooms, r.Price)).ToList();

        public static int PriceOf(string rooms) => PriceCalculator.ApartmentPrice(rooms)!.Value;

        /// <summary>The room count a request asks for (?room=), or the default when it is not a calculator size.</summary>
        public static RoomPrice Selected(string? requested) =>
            RoomPrices.FirstOrDefault(r => r.Rooms == requested) ?? RoomPrices.First(r => r.Rooms == DefaultRoom);

        public sealed record Band(string Whole, int FromPrice, int ToPrice);

        /// <summary>The six table rows: the whole-room and the half-room price of each size.</summary>
        public static IReadOnlyList<Band> Bands =>
            new[] { "1", "2", "3", "4", "5", "6" }.Select(b => new Band(b, PriceOf(b), PriceOf(b + ".5"))).ToList();

        public sealed record Extra(L Label, int Price);

        /// <summary>Optional extras of the move-out calculator, per item.</summary>
        public static readonly IReadOnlyList<Extra> EndExtras = new[]
        {
            new Extra(new L("Estrich", "Attic"), (int)PriceCalculator.PriceBasement),
            new Extra(new L("Zusätzlicher Balkon / Terrasse", "Additional balcony / terrace"), (int)PriceCalculator.PriceBalcony),
            new Extra(new L("Zusätzlicher Reduit-Balkon", "Additional utility balcony"), (int)PriceCalculator.PriceUtilityBalcony),
            new Extra(new L("Zusätzliches Badezimmer", "Additional bathroom"), (int)PriceCalculator.PriceBath),
            new Extra(new L("Separates WC", "Separate WC"), (int)PriceCalculator.PriceWc),
            new Extra(new L("Teppich Shampoo-Reinigung, pro Zimmer", "Carpet shampoo cleaning, per room"), (int)PriceCalculator.PriceCarpet),
            new Extra(new L("Balkon / Terrasse Hochdruckreinigung", "Balcony / terrace pressure washing"), (int)PriceCalculator.PriceBalconyPressure),
            new Extra(new L("Garage / Carport Hochdruckreinigung", "Garage / carport pressure washing"), (int)PriceCalculator.PriceGaragePressure),
        };

        private static int ExtraPrice(string labelDe) => EndExtras.First(e => e.Label.De == labelDe).Price;

        public static readonly IReadOnlyList<L> Included = new[]
        {
            new L("Komplettreinigung alle Räume", "Complete cleaning of all rooms"),
            new L("Bad, WC & Entkalkung", "Bathroom, WC & descaling"),
            new L("Küche & alle Geräte", "Kitchen & all appliances"),
            new L("Fenster, Storen & Balkon", "Windows, blinds & balcony"),
            new L("Keller besenrein & Briefkasten", "Basement swept clean & mailbox"),
            new L("100% Abnahmegarantie", "100% handover guarantee"),
        };

        public static readonly L NotIncluded = new(
            "Nicht im Fixpreis: Entsorgung, Teppich-Shampoonierung (als Zusatzleistung buchbar), Behandlung von tiefem Schimmel und das Wiederherstellen verwitterter Materialien.",
            "Not in the fixed price: waste disposal, carpet shampooing (bookable as an extra), deep mould treatment and restoring weathered materials.");

        /// <summary>One extra that changes the price: a separate WC, which the calculator does not preselect at 3.5 rooms.</summary>
        public static (string Rooms, int Base, int Extra, int Total) AddonExample
        {
            get
            {
                const string rooms = "3.5";
                var b = PriceOf(rooms);
                var e = ExtraPrice("Separates WC");
                return (rooms, b, e, b + e);
            }
        }

        // ---- Real examples ----------------------------------------------------------------------

        public sealed record Example(string Id, L Place, string Rooms, L Documented, L Alt, string Image, int Width, int Height, string? Href);

        /// <summary>Real, already published jobs. Only documented facts; the amount shown is today's list price.</summary>
        public static readonly IReadOnlyList<Example> Examples = new[]
        {
            new Example("zuerich", new L("Zürich-Oerlikon", "Zürich-Oerlikon"), "3.5",
                new L("Endreinigung der Wohnung; Abnahme ohne Reinigungsbeanstandungen.", "End-of-lease cleaning of the apartment; handover without cleaning-related complaints."),
                new L("Küche der 3.5-Zimmer-Wohnung in Zürich-Oerlikon nach der Endreinigung", "Kitchen of the 3.5-room apartment in Zürich-Oerlikon after the end-of-lease cleaning"),
                "/img/projects/kueche.webp", 800, 363, null),
            new Example("altstetten", new L("Zürich-Altstetten", "Zürich-Altstetten"), "4.5",
                new L("Endreinigung der Wohnung; Abnahme ohne Reinigungsbeanstandungen.", "End-of-lease cleaning of the apartment; handover without cleaning-related complaints."),
                new L("Wohnzimmer der 4.5-Zimmer-Wohnung in Zürich-Altstetten nach der Endreinigung", "Living room of the 4.5-room apartment in Zürich-Altstetten after the end-of-lease cleaning"),
                "/img/projects/wohnzimmer.webp", 800, 322, null),
            new Example("affoltern", Same("Affoltern am Albis"), "5.5",
                new L("Endreinigung der Wohnung; mit Fotos dokumentiert sind Küche, Badezimmer, Zimmer, Eingangsbereich und Balkon.", "End-of-lease cleaning of the apartment; kitchen, bathroom, rooms, entrance area and balcony are documented with photos."),
                new L("Küche der 5.5-Zimmer-Wohnung in Affoltern am Albis", "Kitchen of the 5.5-room apartment in Affoltern am Albis"),
                "/img/affoltern/apartment-55-photo-1.webp", 1200, 675, "/umzugsreinigung-affoltern-am-albis"),
        };

        // ---- FAQ --------------------------------------------------------------------------------

        public sealed record Faq(string Question, string Answer);

        private const string FaqRoom = "3.5";

        public static IReadOnlyList<Faq> Faqs(string lang)
        {
            var faqPrice = Chf(PriceOf(FaqRoom));
            var faqFromPrice = Chf(RoomPrices[0].Price);
            var bath = Chf(ExtraPrice("Zusätzliches Badezimmer"));
            var attic = Chf(ExtraPrice("Estrich"));
            return lang == "en"
                ? new[]
                {
                    new Faq($"How much does move-out cleaning for a {FaqRoom}-room apartment in Zurich cost?",
                        $"Move-out cleaning for a {FaqRoom}-room apartment costs {faqPrice} as a fixed price, including travel, materials and the handover guarantee. Extras such as an additional bathroom ({bath}) or an attic ({attic}) are added only if you choose them."),
                    new Faq("What is included in the move-out cleaning price?",
                        "The price covers complete cleaning of all rooms, the kitchen with all appliances, one bathroom with descaling, windows, accessible blinds and one balcony, the basement swept clean and the mailbox. Travel, materials, the 100% handover guarantee and our personal attendance at the handover are also included. Waste disposal, carpet shampooing and deep mould treatment are not included."),
                    new Faq("When do I get a binding fixed price for my apartment?",
                        $"\"From {faqFromPrice}\" is the starting price: it applies to the smallest apartment with 1 room. The calculator shows the price for your room count and your extras; nothing is booked at that point. Your fixed price becomes binding once we confirm your booking request in writing by email. The order confirmation states the services, the fixed price and the date."),
                    new Faq("Do you attend the apartment handover, and when is a re-clean free?",
                        "Yes. Our personal attendance at the handover is included in the fixed price. If the property manager objects to the cleaning there, we re-clean free of charge. The handover guarantee applies to cleaning-related complaints about the agreed services."),
                }
                : new[]
                {
                    new Faq($"Was kostet die Endreinigung einer {FaqRoom}-Zimmer-Wohnung in Zürich?",
                        $"Die Endreinigung einer {FaqRoom}-Zimmer-Wohnung kostet {faqPrice} als Fixpreis, inklusive Anfahrt, Material und Abnahmegarantie. Zusatzleistungen wie ein zusätzliches Badezimmer ({bath}) oder ein Estrich ({attic}) kommen nur dazu, wenn Sie sie wählen."),
                    new Faq("Was ist im Preis der Endreinigung enthalten?",
                        "Enthalten sind die Komplettreinigung aller Räume, Küche mit allen Geräten, ein Badezimmer mit Entkalkung, Fenster, zugängliche Storen und ein Balkon, der Keller besenrein und der Briefkasten. Dazu kommen Anfahrt, Material, die 100% Abnahmegarantie und unsere persönliche Anwesenheit bei der Wohnungsabgabe. Nicht enthalten sind Entsorgung, Teppich-Shampoonierung und die Behandlung von tiefem Schimmel."),
                    new Faq("Wann erhalte ich einen verbindlichen Fixpreis für meine Wohnung?",
                        $"«Ab {faqFromPrice}» ist der Startpreis: Er gilt für die kleinste Wohnung mit 1 Zimmer. Der Rechner zeigt den Preis für Ihre Zimmerzahl und Ihre Zusatzleistungen; damit ist noch nichts gebucht. Verbindlich wird Ihr Fixpreis, sobald wir Ihre Buchungsanfrage schriftlich per E-Mail bestätigen. Die Auftragsbestätigung nennt Leistungen, Fixpreis und Termin."),
                    new Faq("Sind Sie bei der Wohnungsabgabe dabei, und wann ist eine Nachreinigung kostenlos?",
                        "Ja. Unsere persönliche Anwesenheit bei der Wohnungsabgabe ist im Fixpreis enthalten. Beanstandet die Verwaltung dabei die Reinigung, reinigen wir kostenlos nach. Die Abnahmegarantie gilt für reinigungsbezogene Beanstandungen zu den vereinbarten Leistungen."),
                };
        }

        // ---- Other services ---------------------------------------------------------------------

        public enum Kind { Online, Offer, Quote }

        public sealed record Row(L Label, L Price);
        public sealed record Group(L? Title, IReadOnlyList<Row> Rows);
        public sealed record Tariff(int Low, int? High, L Unit, string? UnitCode = null);
        public sealed record ServiceImage(string Src, int Width, int Height);

        public sealed record Service(
            string Id, L Name, Kind Kind, L Basis, L Summary, Tariff Tariff,
            IReadOnlyList<Group> Groups, IReadOnlyList<L> Notes, string Url, L Cta, ServiceImage Image);

        private static Row Amount(L label, int price) => new(label, Same(Chf(price)));
        private static Row BandRow(string size, int price) => Amount(Rooms(size.Replace("-", "–")), price);
        private static Row QuoteRow(L label) => new(label, new L("Offerte", "Quote"));
        private static readonly L Wohnung = new("Wohnung", "Apartment");
        private static readonly L Haus = new("Einfamilienhaus", "House");
        private static readonly L PerProperty = new("Wohnung oder Haus", "apartment or house");

        // Window cleaning: base amounts of the cards on /fensterreinigung and of Lovable's window calculator.
        private static readonly (string Size, int Price)[] FensterWohnung = { ("1-1.5", 249), ("2-2.5", 289), ("3-3.5", 389), ("4-4.5", 459), ("5-5.5", 529) };
        private static readonly (string Size, int Price)[] FensterHaus = { ("3-3.5", 649), ("4-4.5", 779), ("5-5.5", 909) };
        private static readonly int[] FensterStoren = { 79, 109, 149, 189, 229 };
        private const int FensterGitter = 12;

        // Spring cleaning: [size, standard, ECO] as on /fruehlingsputz-zuerich.
        private static readonly (string Size, int Std, int Eco)[] FruehlingWohnung = { ("1-1.5", 390, 490), ("2-2.5", 490, 610), ("3-3.5", 590, 740), ("4-4.5", 740, 920), ("5-5.5", 890, 1110) };
        private static readonly (string Size, int Std, int Eco)[] FruehlingHaus = { ("3-3.5", 790, 990), ("4-4.5", 990, 1240), ("5-5.5", 1190, 1490) };

        // Pressure washing: the twelve base packages of /hochdruckreinigung-zuerich (name, limit, price).
        private static readonly (string Name, string Limit, int Price)[] Hochdruck =
        {
            ("Balkon S", "Bis 8 m²", 150), ("Balkon M", "Bis 15 m²", 225),
            ("Terrasse S", "Bis 20 m²", 390), ("Terrasse M", "Bis 40 m²", 560), ("Terrasse L", "Bis 70 m²", 790),
            ("Sitzplatz S", "Bis 25 m²", 350), ("Sitzplatz M", "Bis 50 m²", 560),
            ("Einfahrt S", "Bis 40 m²", 430), ("Einfahrt M", "Bis 70 m²", 670),
            ("Hauseingang & Treppe", "Pauschal", 290), ("Pool-Umrandung", "Bis 30 m²", 720), ("Frühlingsputz XL", "Bundle", 970),
        };

        // Upholstery: per-piece amounts of the calculator on /polsterreinigung.
        private static readonly (L Label, int Price)[] PolsterPieces =
        {
            (new L("2-Sitzer", "2-seater"), 180), (new L("3-Sitzer", "3-seater"), 240),
            (new L("Eck-Couch klein", "L-shaped couch"), 330), (new L("Eck-Couch gross", "U-shaped couch"), 420),
            (new L("Sessel", "Armchair"), 110), (new L("Hocker", "Ottoman"), 70),
            (new L("Stuhl mit Lehne", "Chair with backrest"), 55), (new L("Stuhl ohne Lehne", "Stool"), 50),
            (new L("Bürostuhl", "Office chair"), 75), (new L("Matratze", "Mattress"), 120),
        };
        private const int PolsterMinOrder = 220;

        // Airbnb: on-demand amounts per cleaning, as on the package cards.
        private static readonly (string Name, int[] Prices)[] AirbnbPackages =
        {
            ("Express", new[] { 89, 119, 149, 189 }),
            ("Turnover", new[] { 129, 159, 199, 249 }),
            ("Full Service", new[] { 199, 249, 319, 389 }),
        };
        private static readonly L[] AirbnbSizes =
        {
            new("Studio / 1 Zimmer", "Studio / 1 bedroom"), new("2 Zimmer", "2 bedrooms"),
            new("3 Zimmer", "3 bedrooms"), new("4 Zimmer", "4 bedrooms"),
        };

        private const int TapetenPerRoom = 140;
        private static readonly int[] BueroHourly = { 50, 60 };
        private const int PraxisEntry = 120;

        private static L HochdruckLimit(string limit) => new(limit, limit.Replace("Bis", "Up to").Replace("Pauschal", "Flat rate"));

        public static readonly IReadOnlyList<Service> Services = BuildServices();

        private static IReadOnlyList<Service> BuildServices()
        {
            var bauWohnung = BaureinigungPricing.WohnungRoomSizes;
            var bauHaus = BaureinigungPricing.HausRoomSizes;
            var hd = Hochdruck.Select(p => p.Price).ToArray();
            var polster = PolsterPieces.Select(p => p.Price).ToArray();
            var airbnb = AirbnbPackages.SelectMany(p => p.Prices).ToArray();
            var fensterLow = FensterWohnung.Min(r => r.Price);
            var fensterHigh = FensterHaus.Max(r => r.Price);

            return new[]
            {
                new Service("fensterreinigung", new L("Fensterreinigung", "Window cleaning"), Kind.Online,
                    new L("pro Wohnung oder Haus, nach Zimmerzahl", "per apartment or house, by room count"),
                    Same(Range(fensterLow, fensterHigh)),
                    new Tariff(fensterLow, fensterHigh, PerProperty),
                    new[]
                    {
                        new Group(Wohnung, FensterWohnung.Select(r => BandRow(r.Size, r.Price)).ToList()),
                        new Group(Haus, FensterHaus.Select(r => BandRow(r.Size, r.Price)).ToList()),
                        new Group(new L("Zusatzleistungen", "Extras"), new[]
                        {
                            new Row(new L("Storenreinigung, je nach Wohnungsgrösse", "Blind cleaning, depending on apartment size"), Same(Range(FensterStoren[0], FensterStoren[^1]))),
                            new Row(new L("Insektenschutzgitter, pro Stück", "Insect screen, each"), Same(Chf(FensterGitter))),
                        }),
                    },
                    new[] { new L("Ab 6 Zimmern und für Gewerbeliegenschaften erstellen wir eine individuelle Offerte.", "For 6 rooms or more and for commercial properties we prepare an individual quote.") },
                    "/fensterreinigung", new L("Fensterreinigung berechnen", "Calculate window cleaning"),
                    new ServiceImage("/img/services/fensterreinigung.avif", 1376, 768)),

                new Service("baureinigung", new L("Baureinigung", "Construction cleaning"), Kind.Online,
                    new L("pro Wohnung oder Haus, nach Zimmerzahl", "per apartment or house, by room count"),
                    Same(Range(bauWohnung[0].Price, bauHaus[^1].Price)),
                    new Tariff(bauWohnung[0].Price, bauHaus[^1].Price, PerProperty),
                    new[]
                    {
                        new Group(Wohnung, bauWohnung.Select(r => Amount(Rooms(r.Value), r.Price)).ToList()),
                        new Group(Haus, bauHaus.Select(r => Amount(Rooms(r.Value), r.Price)).ToList()),
                    },
                    new[] { new L("Gewerbeobjekte: individuelle Offerte über das Kontaktformular.", "Commercial properties: individual quote via the contact form.") },
                    "/baureinigung", new L("Baureinigung berechnen", "Calculate construction cleaning"),
                    new ServiceImage("/img/services/baureinigung.webp", 800, 1071)),

                new Service("fruehlingsputz", new L("Frühlingsputz", "Spring cleaning"), Kind.Online,
                    new L("pro Wohnung oder Haus, Standard oder ECO", "per apartment or house, standard or ECO"),
                    Same(Range(FruehlingWohnung[0].Std, FruehlingHaus[^1].Std)),
                    new Tariff(FruehlingWohnung[0].Std, FruehlingHaus[^1].Std, new L("Wohnung oder Haus, Standard", "apartment or house, standard")),
                    new[]
                    {
                        new Group(Wohnung, FruehlingWohnung.Select(r => new Row(Rooms(r.Size.Replace("-", "–")), Same($"{Chf(r.Std)} · ECO {Chf(r.Eco)}"))).ToList()),
                        new Group(Haus, FruehlingHaus.Select(r => new Row(Rooms(r.Size.Replace("-", "–")), Same($"{Chf(r.Std)} · ECO {Chf(r.Eco)}"))).ToList()),
                    },
                    new[] { new L("Schränke werden aussen gereinigt. Gewerbe- und Grossprojekte: individuelle Offerte.", "Cabinets are cleaned on the outside. Commercial and large projects: individual quote.") },
                    "/fruehlingsputz-zuerich", new L("Frühlingsputz buchen", "Book spring cleaning"),
                    new ServiceImage("/img/fruehlingsreinigung.jpg", 800, 512)),

                new Service("hochdruckreinigung", new L("Hochdruckreinigung", "Pressure washing"), Kind.Offer,
                    new L("pro Paket, nach Objekt und Fläche", "per package, by object and area"),
                    Same(Range(hd.Min(), hd.Max())),
                    new Tariff(hd.Min(), hd.Max(), new L("Paket", "package")),
                    new[]
                    {
                        new Group(null, Hochdruck.Select(p =>
                        {
                            var limit = HochdruckLimit(p.Limit);
                            return Amount(new L($"{p.Name} · {limit.De}", $"{p.Name} · {limit.En}"), p.Price);
                        }).ToList()),
                    },
                    new[]
                    {
                        new L("Mindestauftrag CHF 150. Anfahrt ab Zürich HB: bis 20 km CHF 0, über 20 bis 30 km CHF 60, darüber individuelle Offerte.", "Minimum order CHF 150. Travel from Zürich main station: up to 20 km CHF 0, over 20 to 30 km CHF 60, beyond that an individual quote."),
                        new L("Der Paketpreis gilt für normale Verschmutzung und Standardbeläge und wird nach Ihrer Foto-Offerte bestätigt.", "The package price applies to normal soiling and standard surfaces and is confirmed after your photo quote."),
                    },
                    "/hochdruckreinigung-zuerich", new L("Pakete und Foto-Offerte", "Packages and photo quote"),
                    new ServiceImage("/img/services/hochdruck-terrasse-nachher.jpg", 1024, 1024)),

                new Service("polsterreinigung", new L("Polster- und Matratzenreinigung", "Upholstery and mattress cleaning"), Kind.Offer,
                    new L("pro Möbelstück", "per piece of furniture"),
                    Same(Range(polster.Min(), polster.Max())),
                    new Tariff(polster.Min(), polster.Max(), new L("Möbelstück", "piece of furniture")),
                    new[]
                    {
                        new Group(null, PolsterPieces.Select(p => Amount(p.Label, p.Price))
                            .Append(new Row(new L("Couch individuell", "Custom couch"), new L("auf Anfrage", "on request"))).ToList()),
                    },
                    new[]
                    {
                        new L($"Mindestauftragswert CHF {PolsterMinOrder}. Mengenrabatt: 10 % bei 2 Stücken, 20 % ab 3 Stücken.", $"Minimum order value CHF {PolsterMinOrder}. Volume discount: 10% for 2 pieces, 20% for 3 or more."),
                        new L("Verschmutzungsgrad, Leder, ECO-Reinigung (+25 %) und Imprägnierung (CHF 25 pro Sitzplatz) rechnet der Rechner als geschätzten Fixpreis mit ein.", "Soiling level, leather, ECO cleaning (+25%) and fabric protection (CHF 25 per seat) are added by the calculator as an estimated fixed price."),
                    },
                    "/polsterreinigung", new L("Polsterreinigung berechnen", "Calculate upholstery cleaning"),
                    new ServiceImage("/img/services/polsterreinigung.avif", 1024, 1024)),

                new Service("airbnb-reinigung", new L("Airbnb-Reinigung", "Airbnb cleaning"), Kind.Offer,
                    new L("pro Reinigung, nach Paket und Wohnungsgrösse", "per cleaning, by package and apartment size"),
                    Same(Range(airbnb.Min(), airbnb.Max())),
                    new Tariff(airbnb.Min(), airbnb.Max(), new L("Reinigung", "cleaning")),
                    AirbnbPackages.Select(pkg => new Group(Same(pkg.Name),
                        pkg.Prices.Select((price, i) => Amount(AirbnbSizes[i], price))
                            .Append(QuoteRow(new L("5+ Zimmer", "5+ bedrooms"))).ToList())).ToList(),
                    new[] { new L("Preise auf Abruf. Bei 4 Reinigungen pro Monat 10 % Rabatt, ab 8 pro Monat 15 %.", "On-demand prices. 10% discount at 4 cleanings per month, 15% from 8 per month.") },
                    "/airbnb-reinigung-zuerich", new L("Airbnb-Reinigung berechnen", "Calculate Airbnb cleaning"),
                    new ServiceImage("/img/services/airbnb-reinigung.avif", 702, 392)),

                new Service("tapeten-entfernen", new L("Tapeten entfernen", "Wallpaper removal"), Kind.Offer,
                    new L("pro Zimmer", "per room"),
                    new L($"{Chf(TapetenPerRoom)} pro Zimmer", $"{Chf(TapetenPerRoom)} per room"),
                    new Tariff(TapetenPerRoom, null, new L("Zimmer", "room")),
                    new[] { new Group(null, new[] { Amount(new L("Pro Zimmer, eine Tapetenschicht", "Per room, one wallpaper layer"), TapetenPerRoom) }) },
                    new[] { new L("Mehrere Tapetenschichten werden vor Arbeitsbeginn kalkuliert. Malen und Verputzen sind nicht enthalten.", "Several wallpaper layers are calculated before work starts. Painting and plastering are not included.") },
                    "/tapeten-entfernen", new L("Offerte anfragen", "Request a quote"),
                    new ServiceImage("/img/services/tapeten-entfernen.avif", 1376, 768)),

                new Service("buero-praxis", new L("Büro- und Praxisreinigung", "Office and practice cleaning"), Kind.Offer,
                    new L("pro Stunde bzw. pro Termin (Richtpreis)", "per hour or per visit (guide price)"),
                    new L($"CHF {BueroHourly[0]}–{BueroHourly[1]} pro Stunde", $"CHF {BueroHourly[0]}–{BueroHourly[1]} per hour"),
                    new Tariff(BueroHourly[0], BueroHourly[1], new L("Stunde", "hour"), "HUR"),
                    new[]
                    {
                        new Group(null, new[]
                        {
                            new Row(new L("Büro: Unterhaltsreinigung, pro Stunde", "Office: regular cleaning, per hour"), Same($"CHF {BueroHourly[0]}–{BueroHourly[1]}")),
                            new Row(new L("Praxis: wöchentliche Reinigung einer Einzelpraxis bis 80 m², Einstiegspreis pro Termin", "Practice: weekly cleaning of a single practice up to 80 m², starting rate per visit"), Same(Chf(PraxisEntry))),
                        }),
                    },
                    new[] { new L("Richtpreise zur Orientierung. Fläche, Ausstattung und Reinigungsrhythmus bestimmen den Aufwand; verbindlich ist die individuelle Offerte.", "Guide prices for orientation. Area, fittings and cleaning frequency determine the effort; the individual quote is what counts.") },
                    "/bueroreinigung", new L("Zur Büroreinigung", "Office cleaning"),
                    new ServiceImage("/img/services/bueroreinigung-zuerich.webp", 1920, 1080)),
            };
        }

        public sealed record QuoteOnly(L Name, string Url, L Basis);

        /// <summary>Services whose own pages state no tariff: price by individual quote only.</summary>
        public static readonly IReadOnlyList<QuoteOnly> QuoteOnlyServices = new[]
        {
            new QuoteOnly(new L("Teppichreinigung", "Carpet cleaning"), "/teppichreinigung", new L("nach Fläche und Material", "by area and material")),
            new QuoteOnly(new L("Grundreinigung", "Deep cleaning"), "/grundreinigung", new L("nach Fläche und Zustand", "by area and condition")),
            new QuoteOnly(new L("Eventreinigung", "Event cleaning"), "/event-reinigung", new L("nach Grösse und Aufwand", "by venue size and effort")),
            new QuoteOnly(new L("Boot Reinigung", "Boat cleaning"), "/boot-reinigung", new L("nach Bootsgrösse und Umfang", "by boat size and scope")),
            new QuoteOnly(new L("Gebäudereinigung", "Building cleaning"), "/gebaeudereinigung", new L("nach Objekt", "by property")),
            new QuoteOnly(new L("Gewerbereinigung", "Commercial cleaning"), "/gewerbereinigung", new L("nach Objekt und Rhythmus", "by property and frequency")),
        };

        public static readonly IReadOnlyDictionary<Kind, L> KindLabel = new Dictionary<Kind, L>
        {
            [Kind.Online] = new("Fixpreis, online buchbar", "Fixed price, bookable online"),
            [Kind.Offer] = new("Preisbasis, Bestätigung per Offerte", "Price basis, confirmed by quote"),
            [Kind.Quote] = new("Individuelle Offerte", "Individual quote"),
        };

        public sealed record JumpLink(string Id, L Label);

        /// <summary>Labelled jump links at the top of the page; every id exists as a section on the page.</summary>
        public static readonly IReadOnlyList<JumpLink> JumpLinks =
            new[] { new JumpLink("endreinigung", new L("Endreinigung", "Move-out cleaning")), new JumpLink("uebersicht", new L("Weitere Leistungen", "Other services")) }
                .Concat(Services.Select(s => new JumpLink(s.Id, s.Name)))
                .Concat(new[] { new JumpLink("offerte", new L("Auf Offerte", "By quote")), new JumpLink("verbindlichkeit", new L("Schätzung oder verbindlich?", "Estimate or binding?")) })
                .ToList();

        // ---- Copy -------------------------------------------------------------------------------

        public sealed record Step(string Title, string Text);

        public sealed class Copy
        {
            public string InLanguage { get; init; } = "";
            public string OgLocale { get; init; } = "";
            public string MetaTitle { get; init; } = "";
            public string MetaDescription { get; init; } = "";
            public string BreadcrumbLabel { get; init; } = "";
            public string BreadcrumbHome { get; init; } = "";
            public string BreadcrumbCurrent { get; init; } = "";
            public string H1 { get; init; } = "";
            public string Tagline { get; init; } = "";
            public string HeroSecondary { get; init; } = "";
            public string CalculatorCta { get; init; } = "";
            public string QuoteCta { get; init; } = "";
            public string PickerTitle { get; init; } = "";
            public string PickerPrice { get; init; } = "";
            public string PickerIncl { get; init; } = "";
            public string PickerCta { get; init; } = "";
            public string JumpLabel { get; init; } = "";
            public string EndHeading { get; init; } = "";
            public string TableCaption { get; init; } = "";
            public string ColSize { get; init; } = "";
            public string ColWhole { get; init; } = "";
            public string ColHalf { get; init; } = "";
            public string ColBase { get; init; } = "";
            public string TableNote { get; init; } = "";
            public string DetailsHeading { get; init; } = "";
            public string AddonTitle { get; init; } = "";
            public string AddonText { get; init; } = "";
            public string ExamplesHeading { get; init; } = "";
            public string ExamplesIntro { get; init; } = "";
            public string ExSize { get; init; } = "";
            public string ExDocumented { get; init; } = "";
            public string ExListPrice { get; init; } = "";
            public string ExLink { get; init; } = "";
            public string ExamplesNote { get; init; } = "";
            public string FaqHeading { get; init; } = "";
            public string IncludedHeading { get; init; } = "";
            public string ExtrasHeading { get; init; } = "";
            public string ExtrasNote { get; init; } = "";
            public string LargerHeading { get; init; } = "";
            public string LargerHouse { get; init; } = "";
            public string LargerQuote { get; init; } = "";
            public string GuaranteeLink { get; init; } = "";
            public string OverviewHeading { get; init; } = "";
            public string OverviewIntro { get; init; } = "";
            public string OverviewCaption { get; init; } = "";
            public string ColService { get; init; } = "";
            public string ColBasis { get; init; } = "";
            public string ColTariff { get; init; } = "";
            public string ColKind { get; init; } = "";
            public string DetailsLink { get; init; } = "";
            public string ServicesHeading { get; init; } = "";
            public string QuoteHeading { get; init; } = "";
            public string QuoteIntro { get; init; } = "";
            public string QuoteBasis { get; init; } = "";
            public string BindingHeading { get; init; } = "";
            public string BindingIntro { get; init; } = "";
            public Step[] BindingSteps { get; init; } = Array.Empty<Step>();
            public string BindingQuote { get; init; } = "";
            public string BindingTerms { get; init; } = "";
            public string CtaBandTitle { get; init; } = "";
            public string CtaBandText { get; init; } = "";
            public string ContactTitle { get; init; } = "";
            public string ContactSubtitle { get; init; } = "";
        }

        private static RoomPrice RoomMin => RoomPrices[0];
        private static RoomPrice RoomMax => RoomPrices[^1];

        public static readonly Copy CopyDe = BuildDe();
        public static readonly Copy CopyEn = BuildEn();

        public static Copy CopyFor(string lang) => lang == "en" ? CopyEn : CopyDe;

        private static Copy BuildDe()
        {
            var a = AddonExample;
            var h = PriceCalculator.HouseRange;
            return new Copy
            {
                InLanguage = "de-CH",
                OgLocale = "de_CH",
                MetaTitle = "Was kostet eine Endreinigung oder Umzugsreinigung in Zürich?",
                MetaDescription = $"Zimmerzahl wählen und sofort Ihren Preis sehen. Endreinigung ab {Chf(RoomMin.Price)} mit Abnahmegarantie in der Stadt Zürich und in sieben weiteren Bezirken.",
                BreadcrumbLabel = "Brotkrumen",
                BreadcrumbHome = "Startseite",
                BreadcrumbCurrent = "Preise",
                H1 = "Was kostet die Endreinigung einer Wohnung in Zürich?",
                Tagline = $"Ab {Chf(RoomMin.Price)} für eine {RoomMin.Rooms}-Zimmer-Wohnung. Abnahmegarantie und persönliche Anwesenheit bei der Wohnungsabgabe inklusive.",
                HeroSecondary = "Preise für weitere Reinigungen",
                CalculatorCta = "Fixpreis berechnen",
                QuoteCta = "Offerte anfragen",
                PickerTitle = "Wie viele Zimmer hat Ihre Wohnung?",
                PickerPrice = "Grundpreis",
                PickerIncl = "Fixpreis inkl. Anfahrt, Material",
                PickerCta = "Preis mit Extras berechnen",
                JumpLabel = "Direkt zu einer Leistung",
                EndHeading = "Umzugsreinigung in Zürich – Preise nach Zimmerzahl",
                TableCaption = "Grundpreise der Umzugsreinigung für Wohnungen in Zürich nach Zimmerzahl",
                ColSize = "Grösse",
                ColWhole = "Ganze Zimmer",
                ColHalf = "Halbe Zimmer",
                ColBase = "Grundpreis",
                TableNote = "Alle Grundpreise gelten inklusive Anfahrt und Material.",
                DetailsHeading = "Endreinigung: Leistungsumfang und Zusatzleistungen",
                AddonTitle = $"Beispiel für {a.Rooms} Zimmer: {Chf(a.Base)}.",
                AddonText = $"Hat die Wohnung zusätzlich zum Badezimmer ein separates WC, kommen {Chf(a.Extra)} hinzu. Total mit separatem WC: {Chf(a.Total)}.",
                ExamplesHeading = "Drei reale Endreinigungen: Stadt Zürich und Affoltern am Albis",
                ExamplesIntro = "Alle drei Aufträge haben wir ausgeführt. Genannt ist nur, was dokumentiert ist: Ort, Zimmerzahl und Umfang.",
                ExSize = "Wohnungsgrösse",
                ExDocumented = "Dokumentiert",
                ExListPrice = "Heutiger Fixpreis dieser Grösse",
                ExLink = "Zur Seite Affoltern am Albis",
                ExamplesNote = "Die damals vereinbarten Auftragsbeträge und die Wohnflächen sind nicht veröffentlicht. Der genannte Betrag ist der heutige Fixpreis laut Preisliste für diese Zimmerzahl, ohne Zusatzleistungen.",
                FaqHeading = "Häufige Fragen zu den Kosten der Endreinigung",
                IncludedHeading = "Im Fixpreis enthalten",
                ExtrasHeading = "Optionale Zusatzleistungen im Rechner",
                ExtrasNote = "Ein Badezimmer und ein Balkon sind im Fixpreis enthalten. Ab 4 Zimmern wählt der Rechner ein separates WC vor, ab 5 Zimmern zusätzlich ein zweites Badezimmer; Sie können beides anpassen.",
                LargerHeading = "Haus, 7+ Zimmer, Spezialobjekt",
                LargerHouse = $"Einfamilienhäuser von {h.MinRooms} bis {h.MaxRooms} Zimmern rechnen Sie im selben Rechner: je nach Zimmerzahl {Range(h.From, h.To)}.",
                LargerQuote = "Wohnungen ab 7 Zimmern, Büros, Praxen, Werkstätten und Spezialobjekte erhalten eine individuelle Offerte.",
                GuaranteeLink = "So funktioniert die Abnahmegarantie",
                OverviewHeading = "Preise für Fensterreinigung, Polsterreinigung und weitere Leistungen",
                OverviewIntro = "Für die übrigen Leistungen zeigt die Spanne den tiefsten und den höchsten veröffentlichten Tarif. Die Einzelpreise stehen im jeweiligen Abschnitt.",
                OverviewCaption = "Übersicht der weiteren Leistungen mit Preisbasis, Tarif und Art der Bestätigung",
                ColService = "Leistung",
                ColBasis = "Bezieht sich auf",
                ColTariff = "Tarif",
                ColKind = "Bestätigung",
                DetailsLink = "Einzelpreise",
                ServicesHeading = "Weitere Leistungen im Einzelnen",
                QuoteHeading = "Leistungen mit individueller Offerte",
                QuoteIntro = "Für diese Leistungen gibt es keinen veröffentlichten Tarif. Den Preis nennen wir in einer kostenlosen Offerte, sobald wir Objekt und Umfang kennen.",
                QuoteBasis = "Preis",
                BindingHeading = "Schätzung oder verbindlich?",
                BindingIntro = "Ein Betrag auf dieser Seite oder im Rechner ist Ihr Preis für die gemachten Angaben. Verbindlich wird er mit unserer schriftlichen Bestätigung.",
                BindingSteps = new[]
                {
                    new Step("Preis berechnen", "Der Rechner zeigt den Fixpreis für Zimmerzahl und gewählte Zusatzleistungen. Bis dahin ist nichts gebucht."),
                    new Step("Buchung absenden", "Sie senden Ihre Buchungsanfrage mit Adresse und Wunschtermin über das Buchungsformular."),
                    new Step("Schriftliche Bestätigung", "Der Vertrag kommt zustande, sobald wir Ihre Anfrage per E-Mail bestätigen. Die Auftragsbestätigung nennt Leistungen, Fixpreis und Termin."),
                },
                BindingQuote = "Bei Leistungen mit Offerte ist der veröffentlichte Tarif die Preisbasis. Verbindlich ist der Betrag in der Offerte, die wir nach Ihren Angaben oder Fotos erstellen.",
                BindingTerms = "Allgemeine Geschäftsbedingungen",
                CtaBandTitle = "Ihre Zimmerzahl, Ihr Fixpreis",
                CtaBandText = "Der Rechner führt in wenigen Schritten zum Preis und zur Buchung.",
                ContactTitle = "Offerte anfragen",
                ContactSubtitle = "Schreiben Sie uns Objekt, Grösse und gewünschte Leistung. Sie erhalten eine kostenlose Offerte.",
            };
        }

        private static Copy BuildEn()
        {
            var a = AddonExample;
            var h = PriceCalculator.HouseRange;
            return new Copy
            {
                InLanguage = "en",
                OgLocale = "en_GB",
                MetaTitle = "How much does move-out or end-of-tenancy cleaning cost in Zurich?",
                MetaDescription = $"Choose your room count and see your price straight away. Move-out cleaning from {Chf(RoomMin.Price)} with handover guarantee in the city of Zurich and seven further districts.",
                BreadcrumbLabel = "Breadcrumb",
                BreadcrumbHome = "Home",
                BreadcrumbCurrent = "Prices",
                H1 = "How much does move-out cleaning for an apartment in Zurich cost?",
                Tagline = $"From {Chf(RoomMin.Price)} for a {RoomMin.Rooms}-room apartment. Handover guarantee and our personal attendance at the handover included.",
                HeroSecondary = "Prices for other cleaning services",
                CalculatorCta = "Calculate fixed price",
                QuoteCta = "Request a quote",
                PickerTitle = "How many rooms does your apartment have?",
                PickerPrice = "Base price",
                PickerIncl = "Fixed price incl. travel, materials",
                PickerCta = "Calculate price with extras",
                JumpLabel = "Jump to a service",
                EndHeading = "Move-out cleaning in Zurich – prices by room count",
                TableCaption = "Base prices of move-out cleaning for apartments in Zurich by room count",
                ColSize = "Size",
                ColWhole = "Whole rooms",
                ColHalf = "Half rooms",
                ColBase = "Base price",
                TableNote = "All base prices include travel and materials.",
                DetailsHeading = "Move-out cleaning: scope and extras",
                AddonTitle = $"Example for {a.Rooms} rooms: {Chf(a.Base)}.",
                AddonText = $"If the apartment has a separate WC in addition to the bathroom, {Chf(a.Extra)} is added. Total with separate WC: {Chf(a.Total)}.",
                ExamplesHeading = "Three real move-out cleanings: city of Zurich and Affoltern am Albis",
                ExamplesIntro = "We carried out all three jobs. Only what is documented is stated: place, room count and scope.",
                ExSize = "Apartment size",
                ExDocumented = "Documented",
                ExListPrice = "Today's fixed price for this size",
                ExLink = "Go to the Affoltern am Albis page",
                ExamplesNote = "The order amounts agreed at the time and the floor areas are not published. The amount shown is today's fixed list price for this room count, without extras.",
                FaqHeading = "Frequently asked questions about move-out cleaning costs",
                IncludedHeading = "Included in the fixed price",
                ExtrasHeading = "Optional extras in the calculator",
                ExtrasNote = "One bathroom and one balcony are included in the fixed price. From 4 rooms the calculator preselects a separate WC, from 5 rooms also a second bathroom; you can change both.",
                LargerHeading = "House, 7+ rooms, special property",
                LargerHouse = $"Houses with {h.MinRooms} to {h.MaxRooms} rooms are priced in the same calculator: {Range(h.From, h.To)} depending on room count.",
                LargerQuote = "Apartments with 7 or more rooms, offices, practices, workshops and special properties receive an individual quote.",
                GuaranteeLink = "How the handover guarantee works",
                OverviewHeading = "Prices for window cleaning, upholstery cleaning and other services",
                OverviewIntro = "For the other services, the range shows the lowest and the highest published rate. Individual prices are listed in each section.",
                OverviewCaption = "Overview of the other services with price basis, rate and type of confirmation",
                ColService = "Service",
                ColBasis = "Refers to",
                ColTariff = "Rate",
                ColKind = "Confirmation",
                DetailsLink = "Individual prices",
                ServicesHeading = "Other services in detail",
                QuoteHeading = "Services with an individual quote",
                QuoteIntro = "There is no published rate for these services. We state the price in a free quote once we know the property and the scope.",
                QuoteBasis = "Price",
                BindingHeading = "Estimate or binding?",
                BindingIntro = "An amount on this page or in the calculator is your price for the details you entered. It becomes binding with our written confirmation.",
                BindingSteps = new[]
                {
                    new Step("Calculate the price", "The calculator shows the fixed price for the room count and the extras you choose. Nothing is booked at this point."),
                    new Step("Send the booking", "You send your booking request with address and preferred date through the booking form."),
                    new Step("Written confirmation", "The contract is concluded once we confirm your request by email. The order confirmation states the services, the fixed price and the date."),
                },
                BindingQuote = "For services confirmed by quote, the published rate is the price basis. The binding amount is the one in the quote we prepare from your details or photos.",
                BindingTerms = "General terms and conditions",
                CtaBandTitle = "Your room count, your fixed price",
                CtaBandText = "The calculator takes you to the price and the booking in a few steps.",
                ContactTitle = "Request a quote",
                ContactSubtitle = "Tell us the property, its size and the service you need. You receive a free quote.",
            };
        }

        // ---- JSON-LD ----------------------------------------------------------------------------

        /// <summary>Where the room-count prices apply: the city and the seven districts the description names.</summary>
        private static readonly string[] AreaDistricts = { "Affoltern", "Bülach", "Dielsdorf", "Dietikon", "Horgen", "Uster", "Winterthur" };

        /// <summary>
        /// One JSON-LD graph (port of buildPreiseSchemaGraph): the page, its breadcrumb, the apartment move-out offers read
        /// from the shared price table, and a catalog of the other services built from the same lists the page shows.
        /// Only adaptation: page, breadcrumb and destination URLs are the page language's own URLs (/en on English).
        /// </summary>
        public static string BuildSchemaGraphJson(string lang)
        {
            var copy = CopyFor(lang);
            var en = lang == "en";
            var pageUrl = PageUrl(lang);
            string Id(string fragment) => $"{pageUrl}#{fragment}";
            var business = new Dictionary<string, object> { ["@id"] = $"{SiteUrl}/#business" };
            var rooms = RoomPrices;

            Dictionary<string, object> CatalogOffer(string name, string path, string description, Tariff? tariff)
            {
                var url = Url(path, lang);
                var offer = new Dictionary<string, object>
                {
                    ["@type"] = "Offer",
                    ["name"] = name,
                    ["description"] = description,
                    ["url"] = url,
                    ["offeredBy"] = business,
                    ["itemOffered"] = new Dictionary<string, object> { ["@type"] = "Service", ["name"] = name, ["url"] = url, ["provider"] = business },
                };
                if (tariff != null)
                {
                    var spec = new Dictionary<string, object> { ["@type"] = "UnitPriceSpecification", ["priceCurrency"] = "CHF" };
                    if (tariff.High == null) spec["price"] = tariff.Low;
                    else { spec["minPrice"] = tariff.Low; spec["maxPrice"] = tariff.High.Value; }
                    spec["unitText"] = tariff.Unit[lang];
                    if (tariff.UnitCode != null) spec["unitCode"] = tariff.UnitCode;
                    offer["priceSpecification"] = spec;
                }
                return offer;
            }

            var quoteLabel = en ? "Individual quote" : "Individuelle Offerte";
            var catalog = Services.Select(s => CatalogOffer(s.Name[lang], s.Url, s.Basis[lang], s.Tariff))
                .Concat(QuoteOnlyServices.Select(s => CatalogOffer(s.Name[lang], s.Url, $"{quoteLabel}: {s.Basis[lang]}", null)))
                .ToList();

            var graph = new List<object>
            {
                new Dictionary<string, object>
                {
                    ["@type"] = "WebPage",
                    ["@id"] = Id("webpage"),
                    ["url"] = pageUrl,
                    ["name"] = copy.MetaTitle,
                    ["headline"] = copy.H1,
                    ["description"] = copy.MetaDescription,
                    ["inLanguage"] = copy.InLanguage,
                    ["isPartOf"] = new Dictionary<string, object> { ["@id"] = $"{SiteUrl}/#website" },
                    ["about"] = business,
                    ["publisher"] = business,
                    ["breadcrumb"] = new Dictionary<string, object> { ["@id"] = Id("breadcrumb") },
                    ["mainEntity"] = new Dictionary<string, object> { ["@id"] = Id("endreinigung") },
                    ["mentions"] = new Dictionary<string, object> { ["@id"] = Id("weitere-leistungen") },
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "BreadcrumbList",
                    ["@id"] = Id("breadcrumb"),
                    ["itemListElement"] = new List<object>
                    {
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = copy.BreadcrumbHome, ["item"] = en ? $"{SiteUrl}/en" : $"{SiteUrl}/" },
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = copy.BreadcrumbCurrent, ["item"] = pageUrl },
                    },
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "Service",
                    ["@id"] = Id("endreinigung"),
                    ["name"] = en ? "Apartment move-out cleaning by room count" : "Endreinigung von Wohnungen nach Zimmerzahl",
                    ["description"] = en
                        ? $"Move-out (end-of-tenancy) cleaning of apartments with {RoomMin.Rooms} to {RoomMax.Rooms} rooms at the base price per room count, including travel and materials. Houses and optional extras are not part of these prices."
                        : $"Endreinigung (Umzugsreinigung) von Wohnungen mit {RoomMin.Rooms} bis {RoomMax.Rooms} Zimmern zum Grundpreis je Zimmerzahl, inklusive Anfahrt und Material. Einfamilienhäuser und Zusatzleistungen sind in diesen Preisen nicht enthalten.",
                    ["serviceType"] = "Endreinigung",
                    ["provider"] = business,
                    ["areaServed"] = new object[] { new Dictionary<string, object> { ["@type"] = "City", ["name"] = "Zürich" } }
                        .Concat(AreaDistricts.Select(n => (object)new Dictionary<string, object> { ["@type"] = "AdministrativeArea", ["name"] = $"Bezirk {n}" }))
                        .ToList(),
                    ["offers"] = new Dictionary<string, object>
                    {
                        ["@type"] = "AggregateOffer",
                        ["priceCurrency"] = "CHF",
                        ["lowPrice"] = rooms.Min(r => r.Price),
                        ["highPrice"] = rooms.Max(r => r.Price),
                        ["offerCount"] = rooms.Count,
                        ["offers"] = rooms.Select(r => (object)new Dictionary<string, object>
                        {
                            ["@type"] = "Offer",
                            ["name"] = en ? $"Move-out cleaning, {r.Rooms}-room apartment" : $"Endreinigung {r.Rooms}-Zimmer-Wohnung",
                            ["price"] = r.Price,
                            ["priceCurrency"] = "CHF",
                            ["url"] = Url($"/calculator?room={r.Rooms}", lang),
                        }).ToList(),
                    },
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "OfferCatalog",
                    ["@id"] = Id("weitere-leistungen"),
                    ["name"] = copy.OverviewHeading,
                    ["url"] = $"{pageUrl}#uebersicht",
                    ["numberOfItems"] = catalog.Count,
                    ["itemListElement"] = catalog,
                },
            };

            return JsonSerializer.Serialize(new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@graph"] = graph,
            }, StandorteHubData.JsonOptions);
        }
    }
}
