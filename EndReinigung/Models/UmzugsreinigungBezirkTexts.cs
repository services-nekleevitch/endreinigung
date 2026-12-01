using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace EndReinigung.Models
{
    /// <summary>
    /// English page texts for the district move-out cleaning pages
    /// (/en/move-out-cleaning-district-{slug}). The German texts stay in HomeController.
    /// </summary>
    public record UmzugsreinigungBezirkEn(
        string Name,
        string H1,
        string H2,
        string HyperLocalH2,
        string LocalValueProp,
        string Title,
        string Description,
        string HeroIntroLine,
        string LogisticsParagraph,
        string RegionalAvailability,
        string GemeindenSubtitle,
        string[]? Paragraphs = null);

    public static class UmzugsreinigungBezirkTexts
    {
        public static bool IsEnglish =>
            System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en";

        /// <summary>Overrides the German ViewData values with the English ones (English requests only).</summary>
        public static void ApplyEnglishIfNeeded(ViewDataDictionary viewData, string slug)
        {
            if (!IsEnglish || !En.TryGetValue(slug, out var t)) return;

            viewData["BezirkName"] = t.Name;
            viewData["BezirkBadgeLabel"] = t.Name;
            viewData["H1"] = t.H1;
            viewData["H2"] = t.H2;
            viewData["HyperLocalH2"] = t.HyperLocalH2;
            viewData["LocalValueProp"] = t.LocalValueProp;
            viewData["Title"] = t.Title;
            viewData["Description"] = t.Description;
            viewData["Canonical"] = "https://zurich-endreinigung.ch/en/move-out-cleaning-district-" + slug;
            viewData["HeroIntroLine"] = t.HeroIntroLine;
            viewData["LogisticsParagraph"] = t.LogisticsParagraph;
            viewData["RegionalAvailability"] = t.RegionalAvailability;
            if (t.Paragraphs != null) viewData["Paragraphs"] = t.Paragraphs;
            viewData["GemeindenSubtitle"] = t.GemeindenSubtitle;
        }

        private static string Desc(string district) =>
            $"Move-out cleaning in the {district} district: 1–1.5 rooms CHF 550, 2–2.5 rooms CHF 650, 3–3.5 rooms CHF 850. 100% handover guarantee, we attend the handover in person.";

        public static readonly IReadOnlyDictionary<string, UmzugsreinigungBezirkEn> En =
            new Dictionary<string, UmzugsreinigungBezirkEn>
            {
                ["affoltern"] = new(
                    Name: "Affoltern district",
                    H1: "Move-Out Cleaning Affoltern District — End-of-Lease Cleaning with Handover Guarantee in the Knonaueramt",
                    H2: "Cleaning company in the Säuliamt — locally rooted, with handover guarantee",
                    HyperLocalH2: "Your cleaning partner in every municipality of the Affoltern district",
                    LocalValueProp: "Move-out cleaning Affoltern district – local office in 8910",
                    Title: "Move-Out Cleaning Affoltern | 100% Guarantee from CHF 550",
                    Description: Desc("Affoltern"),
                    HeroIntroLine: "<strong>Move-out cleaning in the Affoltern district</strong> is our home turf. We cover the entire Knonaueramt region (also known as the Säuliamt) — <strong>from Aeugst am Albis to Maschwanden</strong>, from Bonstetten to Rifferswil. Our office is in 8910 Affoltern am Albis.",
                    LogisticsParagraph: "We know the property managers in the Säuliamt personally — <strong>housing cooperatives such as ABZ in Bonstetten, regional managers in Affoltern and Mettmenstetten</strong> and the smaller private letting agencies in the villages. The Knonaueramt has its own logistics: tight courtyard access in the village centres of Hedingen and Mettmenstetten, narrow side roads in Kappel, and in Obfelden we can often park our cleaning vehicles right at the entrance — which saves time and makes the apartment handover more relaxed.",
                    RegionalAvailability: "Throughout the Knonaueramt we offer, besides move-out cleaning, <strong>subscription cleaning for apartment buildings, window and blind cleaning and specialist cleaning</strong> after renovations or water damage. As a local cleaning company we are often on site within 30 minutes.",
                    Paragraphs: new[] {
                        "As a local cleaning company in Zurich, we clean your rental apartment ready for handover and we attend the apartment handover in person — until the report is signed.",
                        "The <strong>Knonaueramt</strong> has been growing strongly for years — young families move out from the city, and rental apartments change tenants accordingly often. With our office at <strong>Seewadelstrasse 5 in Affoltern am Albis (8910)</strong> we are the obvious choice for <strong>move-out cleaning in the Affoltern district</strong>. We know the family apartments in Bonstetten and Hedingen just as well as the more rural properties in Kappel am Albis, Knonau and Rifferswil.",
                        "An <strong>end-of-lease cleaning with handover guarantee</strong> means for us: we attend the handover in person, and if the property manager notes any defects, we fix them on the spot — at no extra charge. In the Säuliamt many property managers check ovens, extractor hoods, venetian blinds and the insides of cupboards particularly closely. We go through these points as standard before the landlord arrives.",
                        "As a <strong>cleaning company in the Affoltern district</strong> we work with short distances: we reach Mettmenstetten, Obfelden, Wettswil, Stallikon and Maschwanden reliably and on time. Fixed prices apply to all 14 municipalities in the Knonaueramt — whether you live in a 2.5-room apartment in Hausen am Albis or a detached house in Aeugst."
                    },
                    GemeindenSubtitle: "We clean in all 14 municipalities in the Knonaueramt"),

                ["buelach"] = new(
                    Name: "Bülach district",
                    H1: "Move-Out Cleaning Bülach District — End-of-Lease Cleaning with Handover Guarantee in the Unterland",
                    H2: "Cleaning company in the Zurich Unterland — from Kloten to Embrach",
                    HyperLocalH2: "Your cleaning partner in every municipality of the Bülach district",
                    LocalValueProp: "Move-out cleaning Bülach district – airport region and Unterland",
                    Title: "Move-Out Cleaning Bülach | 100% Guarantee from CHF 550",
                    Description: Desc("Bülach"),
                    HeroIntroLine: "<strong>Move-out cleaning in the Bülach district</strong> covers the entire Zurich Unterland (the northern lowlands) — <strong>from Bachenbülach to Wil, from Rafz to Wallisellen</strong>. We clean in the airport region and in every Unterland municipality.",
                    LogisticsParagraph: "In the Bülach district we know the large property managers around the <strong>airport region</strong> — Kloten, Opfikon, Glattpark — and the expat-oriented landlords who often hand over apartments at short notice. Logistically the high-rise developments in Glattpark and The Circle are demanding: we need registrations for underground car parks, lift bookings and have to carry cleaning equipment up to the 12th floor in one trip. In more rural municipalities such as Hüntwangen, Rafz and Eglisau, access is straightforward.",
                    RegionalAvailability: "Throughout the airport region we offer, besides move-out cleaning, <strong>office and medical practice cleaning, pressure washing, window and blind cleaning and subscription cleaning</strong> for private and business customers. Particularly popular with the many international tenants in Kloten and Opfikon.",
                    Paragraphs: new[] {
                        "The <strong>Bülach district</strong> is the most dynamic region of the canton. With Zurich Airport in <strong>Kloten</strong> and the business centre <strong>Opfikon-Glattpark</strong>, tenant turnover here is very high — many expats and professionals move on every few years. The property managers are set up accordingly professionally and often work with standardised handover reports that we know inside out. For <strong>move-out cleaning in the Bülach district</strong> we bring exactly this routine.",
                        "We clean both the compact apartments in the high-rise developments around Glattpark and the spacious detached houses in <strong>Embrach, Höri, Bachenbülach</strong> and <strong>Winkel</strong>. Our <strong>end-of-lease cleaning with handover guarantee</strong> covers all rooms, the insides of cupboards, the oven including a pyrolysis check, extractor-hood filters, blinds, radiators and the often forgotten ventilation slots in new builds. We attend the apartment handover in person.",
                        "As a <strong>cleaning company in the Bülach district</strong> we are active throughout the Unterland: <strong>Bülach, Kloten, Opfikon, Wallisellen, Bassersdorf, Dietlikon, Eglisau, Embrach, Glattfelden, Rafz</strong> — the same fixed price everywhere. Appointments at short notice within 48 hours are also possible, which is often decisive for short-notice handover dates in the airport region."
                    },
                    GemeindenSubtitle: "We clean in all municipalities of the Zurich Unterland"),

                ["dielsdorf"] = new(
                    Name: "Dielsdorf district",
                    H1: "Move-Out Cleaning Dielsdorf District — End-of-Lease Cleaning with Handover Guarantee in the Furttal & Wehntal",
                    H2: "Cleaning company between city and countryside — Dielsdorf district",
                    HyperLocalH2: "Your cleaning partner in every municipality of the Dielsdorf district",
                    LocalValueProp: "Move-out cleaning Dielsdorf district – Furttal, Wehntal and the Rafzerfeld foothills",
                    Title: "Move-Out Cleaning Dielsdorf | 100% Guarantee from CHF 550",
                    Description: Desc("Dielsdorf"),
                    HeroIntroLine: "<strong>Move-out cleaning in the Dielsdorf district</strong> stretches <strong>from Otelfingen in the Furttal valley to Weiach on the Rhine</strong>. We know every municipality between the Lägern ridge and the Wehntal valley.",
                    LogisticsParagraph: "In the Dielsdorf district we find an interesting mix: <strong>larger institutional property managers in Regensdorf and Rümlang</strong>, plus many smaller local managers in the Wehntal villages who hand over their properties in person. Logistically, Regensdorf-Watt with its large housing estates is well connected — but resident parking permits, lift bookings and access to waste containers must be clarified in advance. In Boppelsen, Bachs and Steinmaur we can stop right at the entrance instead.",
                    RegionalAvailability: "Across the whole Dielsdorf region we offer, besides move-out cleaning, <strong>window cleaning, stairwell subscriptions for apartment buildings and post-construction final cleaning</strong> for the many new-build projects in the Furttal.",
                    Paragraphs: new[] {
                        "The <strong>Dielsdorf district</strong> is a bridge between urban Zurich and the rural Unterland. In the Furttal — <strong>Regensdorf, Buchs, Dällikon, Otelfingen</strong> — larger rental apartments and cooperative housing estates dominate. In the Wehntal — <strong>Niederweningen, Oberweningen, Schöfflisdorf, Schleinikon</strong> — we often find detached houses and rural properties. For <strong>move-out cleaning in the Dielsdorf district</strong> we adapt to both worlds.",
                        "An <strong>end-of-lease cleaning with handover guarantee</strong> is particularly important in the Dielsdorf district because the property managers — whether institutional in Regensdorf or private in Bachs — look very closely at the handover. We clean the oven, dishwasher seals, extractor-hood filters, limescale in bathroom and kitchen, blinds, slats, the insides of cupboards and the outsides of the letterboxes — points that regularly appear in handover reports.",
                        "As a <strong>cleaning company in the Dielsdorf district</strong> we serve all municipalities in the Furttal and Wehntal — and also the outlying municipalities such as <strong>Stadel, Neerach, Niederhasli and Niederglatt</strong> towards Bülach. Fixed prices are the same everywhere, with no call-out fee for the more rural municipalities."
                    },
                    GemeindenSubtitle: "We clean in all municipalities in the Furttal and Wehntal"),

                ["dietikon"] = new(
                    Name: "Dietikon district",
                    H1: "Move-Out Cleaning Dietikon District — End-of-Lease Cleaning with Handover Guarantee in the Limmattal",
                    H2: "Cleaning company in the Limmattal — urban, efficient, guaranteed",
                    HyperLocalH2: "Your cleaning partner in every municipality of the Dietikon district",
                    LocalValueProp: "Move-out cleaning Dietikon district – across the whole Limmattal",
                    Title: "Move-Out Cleaning Dietikon | 100% Guarantee from CHF 550",
                    Description: Desc("Dietikon"),
                    HeroIntroLine: "<strong>Move-out cleaning in the Dietikon district</strong> covers the entire Limmattal (Limmat valley) — <strong>from Aesch and Birmensdorf to Weiningen on the Limmat</strong>. We work in every municipality on a regular basis.",
                    LogisticsParagraph: "The Limmattal is one of the most densely populated regions of the canton — and we notice that in the logistics. <strong>Resident parking permits in Dietikon and Schlieren</strong>, scarce delivery zones in front of high-rise developments and lift bookings for the large housing estates are standard. We know property managers such as <strong>Allreal, Mobimo, Pensimo</strong> and the regional cooperatives, and we know which handover standards they apply. In the hillside municipalities such as Uitikon and Birmensdorf access is often narrower — we come with smaller service vehicles when needed.",
                    RegionalAvailability: "Throughout the Limmattal we offer, besides move-out cleaning, <strong>office cleaning for the many business parks in Schlieren and Dietikon, post-construction final cleaning, window cleaning and subscription cleaning for stairwells and business premises</strong>.",
                    Paragraphs: new[] {
                        "The <strong>Limmattal</strong> has a very high tenant turnover: <strong>Dietikon (8953), Schlieren (8952) and Geroldswil</strong> are classic commuter municipalities with many rental apartments that change tenants every few years. The property managers are accordingly routine and often hand over apartments in batches — which means that <strong>move-out cleaning in the Dietikon district</strong> has to be spot on.",
                        "We clean all common apartment types in the Limmattal: high-rise developments around Dietikon station, cooperative apartments in Schlieren, family apartments in <strong>Urdorf, Geroldswil and Oetwil an der Limmat</strong>, as well as detached houses in <strong>Birmensdorf and Uitikon</strong>. Our <strong>end-of-lease cleaning with handover guarantee</strong> covers all rooms according to the handover report — oven, extractor hood, dishwasher, bathroom with limescale removal, blinds and outdoor areas such as balconies and terraces.",
                        "As a <strong>cleaning company in the Dietikon district</strong>, thanks to our location in Affoltern am Albis we are quickly on site in the Limmattal — usually within 30 minutes. We attend the apartment handover in person and fix complaints immediately. Fixed prices for all municipalities in the Dietikon district — no surprises on the invoice."
                    },
                    GemeindenSubtitle: "We clean in all municipalities in the Limmattal"),

                ["uster"] = new(
                    Name: "Uster district",
                    H1: "Move-Out Cleaning Uster District — End-of-Lease Cleaning with Handover Guarantee at Lake Greifensee",
                    H2: "Cleaning company between Lake Greifensee and Lake Pfäffikon — Uster district",
                    HyperLocalH2: "Your cleaning partner in every municipality of the Uster district",
                    LocalValueProp: "Move-out cleaning Uster district – across the whole Greifensee area",
                    Title: "Move-Out Cleaning Uster | 100% Guarantee from CHF 550",
                    Description: Desc("Uster"),
                    HeroIntroLine: "<strong>Move-out cleaning in the Uster district</strong> covers the entire Greifensee region — <strong>from Dübendorf on the Glatt to Mönchaltorf on Lake Greifensee</strong>.",
                    LogisticsParagraph: "The Uster district is one of the most populous in the canton — and the property managers are set up accordingly professionally. <strong>Mobimo, Allreal, Pensimo</strong> and large regional managers look after the housing developments around Dübendorf, Volketswil and Uster. Logistically, resident parking permits and lift bookings are standard in the high-rise developments. In the lakeside municipalities of Greifensee, Maur and Egg access is often narrower, but parking is more relaxed — usually right at the entrance.",
                    RegionalAvailability: "Across the whole Uster region we offer, besides move-out cleaning, <strong>office cleaning for the numerous business areas in Dübendorf and Volketswil, window cleaning with a lake-view guarantee, pressure washing and subscription cleaning</strong>.",
                    Paragraphs: new[] {
                        "The <strong>Uster district</strong> is dynamic and urban, yet close to nature at Lake Greifensee. <strong>Dübendorf (8600)</strong>, <strong>Uster (8610)</strong> and <strong>Volketswil (8604)</strong> are classic commuter municipalities with high tenant turnover and correspondingly routine property managers. For <strong>move-out cleaning in the Uster district</strong> we often work on larger housing developments with standardised handover reports.",
                        "On Lake Greifensee and Lake Pfäffikon we find attractive residential areas close to the water — <strong>Greifensee, Maur, Mönchaltorf and Schwerzenbach</strong>. Floor-to-ceiling windows with lake views, balconies and terraces must be streak-free. In the more urban municipalities such as <strong>Dübendorf and Wangen-Brüttisellen</strong> we clean more compact apartments in apartment buildings. Our <strong>end-of-lease cleaning with handover guarantee</strong> covers all apartment types to the same standard.",
                        "As a <strong>cleaning company in the Uster district</strong> we work in all 10 municipalities: <strong>Dübendorf, Egg, Fällanden, Greifensee, Maur, Mönchaltorf, Schwerzenbach, Uster, Volketswil and Wangen-Brüttisellen</strong>. Personal attendance at the apartment handover is included — no extra charge."
                    },
                    GemeindenSubtitle: "We clean in all municipalities in the Uster district"),

                ["winterthur"] = new(
                    Name: "Winterthur district",
                    H1: "Move-Out Cleaning Winterthur District — End-of-Lease Cleaning with Handover Guarantee",
                    H2: "Cleaning company in the Winterthur region — from the old town to the Töss valley",
                    HyperLocalH2: "Your cleaning partner in every municipality of the Winterthur district",
                    LocalValueProp: "Move-out cleaning Winterthur district – city and surrounding area",
                    Title: "Move-Out Cleaning Winterthur | 100% Guarantee from CHF 550",
                    Description: Desc("Winterthur"),
                    HeroIntroLine: "<strong>Move-out cleaning in the Winterthur district</strong> covers every municipality of the region — <strong>from Altikon to Wiesendangen, from Brütten to Turbenthal</strong>. We work regularly in the Winterthur old town as well as in the Töss valley.",
                    LogisticsParagraph: "In the city of Winterthur we know the large property managers — <strong>Allreal, Mobimo, Wincasa</strong> as well as the regional managers based in Winterthur — and their handover standards. Logistically the old town, with its pedestrian zone and narrow lanes, is demanding: we need day permits for deliveries in the blue zone, plan loading windows early in the morning and use smaller service vehicles for city-centre jobs. In the outer districts of Seen, Wülflingen and Veltheim and in the surrounding municipalities of Brütten, Pfungen and Neftenbach, parking is uncomplicated.",
                    RegionalAvailability: "Across the whole Winterthur region we offer, besides move-out cleaning, <strong>window and subscription cleaning, office cleaning for the many commercial spaces in Neuhegi and Grüze, post-construction final cleaning and specialist cleaning for the numerous loft apartments in converted industrial buildings</strong>.",
                    Paragraphs: new[] {
                        "<strong>Winterthur</strong> is the sixth-largest city in Switzerland — and <strong>move-out cleaning in the Winterthur district</strong> is correspondingly varied. Renovated old buildings in the historic <strong>old town (8400)</strong>, workers' housing in <strong>Töss</strong>, modern new-build projects in <strong>Neuhegi and Grüze</strong>, plus loft apartments in converted Sulzer halls. Every neighbourhood has its own property managers with their own handover standards — and we know them all.",
                        "In the Winterthur district we particularly often encounter larger apartments with an industrial heritage: high ceilings, exposed concrete, industrial windows, original wooden floors. These properties need cleaning suited to the materials — no aggressive chemicals on concrete, no overly wet mopping on old parquet. Our <strong>end-of-lease cleaning with handover guarantee</strong> covers all rooms according to the handover report, including window frames, blinds, ventilation, oven, extractor hood and the insides of all cupboards.",
                        "As a <strong>cleaning company in the Winterthur district</strong> we serve the city and all surrounding municipalities: <strong>Brütten, Dättlikon, Dinhard, Elgg, Elsau, Hagenbuch, Hettlingen, Neftenbach, Pfungen, Rickenbach, Schlatt, Seuzach, Turbenthal, Wiesendangen, Winterthur and Zell</strong>. Fixed prices are the same everywhere — no surcharges for the Töss valley municipalities."
                    },
                    GemeindenSubtitle: "We clean in Winterthur and all surrounding municipalities"),
            };
    }
}
