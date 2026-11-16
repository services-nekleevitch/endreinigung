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

                ["andelfingen"] = new(
                    Name: "Andelfingen district",
                    H1: "Move-Out Cleaning Andelfingen District — End-of-Lease Cleaning with Handover Guarantee in the Weinland",
                    H2: "Cleaning company in the Zurich Weinland — from half-timbered houses to farmhouses",
                    HyperLocalH2: "Your cleaning partner in every municipality of the Andelfingen district",
                    LocalValueProp: "Move-out cleaning Andelfingen district – across the whole Zurich Weinland",
                    Title: "Move-Out Cleaning Andelfingen | 100% Guarantee from CHF 550",
                    Description: Desc("Andelfingen"),
                    HeroIntroLine: "<strong>Move-out cleaning in the Andelfingen district</strong> covers the entire Zurich Weinland (wine country) — <strong>from Adlikon to Volken, from Rheinau to Stammheim</strong>. We know every municipality between the Thur and the Rhine.",
                    LogisticsParagraph: "In the Weinland we often deal with smaller, personal <strong>property managers and private landlords</strong> who still hand over their properties themselves. That means the apartment handover is checked thoroughly, sometimes meticulously — especially in old half-timbered houses in Flaach or farmhouses in Kleinandelfingen. Logistically the journeys are longer, but parking is relaxed: in most villages we can stop right in front of the house and need no permits for parking spaces or delivery zones.",
                    RegionalAvailability: "Across the whole Andelfingen region we offer, besides move-out cleaning, <strong>window cleaning, cleaning of conservatories and terraces and deep cleaning after renovations</strong>. Cleaning subscriptions for holiday apartments and bed &amp; breakfasts in the Weinland are part of our service too.",
                    GemeindenSubtitle: "We clean in all municipalities of the Zurich Weinland"),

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
                    GemeindenSubtitle: "We clean in all municipalities in the Limmattal"),

                ["hinwil"] = new(
                    Name: "Hinwil district",
                    H1: "Move-Out Cleaning Hinwil District — End-of-Lease Cleaning with Handover Guarantee in the Oberland",
                    H2: "Cleaning company in the Zurich Oberland — from the Bachtel to Lake Greifensee",
                    HyperLocalH2: "Your cleaning partner in every municipality of the Hinwil district",
                    LocalValueProp: "Move-out cleaning Hinwil district – across the whole Zurich Oberland",
                    Title: "Move-Out Cleaning Hinwil | 100% Guarantee from CHF 550",
                    Description: Desc("Hinwil"),
                    HeroIntroLine: "<strong>Move-out cleaning in the Hinwil district</strong> stretches <strong>from Lake Greifensee to the Schnebelhorn</strong>, the highest point in the canton. We clean in every municipality of the Zurich Oberland.",
                    LogisticsParagraph: "In the Hinwil district we look after properties of <strong>regional property managers in Wetzikon and Rüti</strong> as well as many privately run houses in the more rural municipalities of Bauma, Wald and Fischenthal. Logistically the journeys into the Töss valley are longer, but parking is simple: in the centre of Wetzikon we need resident permits for the blue zone, in most other municipalities we can stop right in front of the house. For detached houses with garages and carports we plan the cleaning route so that outdoor areas such as the terrace and fireplace cover are included efficiently.",
                    RegionalAvailability: "Across the whole Oberland region we offer, besides move-out cleaning, <strong>window and blind cleaning, pressure washing of terraces and carports, specialist cleaning and subscription cleaning for apartment buildings and medical practices</strong>.",
                    GemeindenSubtitle: "We clean in all municipalities of the Zurich Oberland"),

                ["meilen"] = new(
                    Name: "Meilen district",
                    H1: "Move-Out Cleaning Meilen District — End-of-Lease Cleaning with Handover Guarantee on the Gold Coast",
                    H2: "Cleaning company on the Gold Coast (Goldküste) — premium cleaning for premium locations",
                    HyperLocalH2: "Your cleaning partner in every municipality of the Meilen district",
                    LocalValueProp: "Move-out cleaning Meilen district – along the whole Gold Coast (Goldküste)",
                    Title: "Move-Out Cleaning Meilen | 100% Guarantee from CHF 550",
                    Description: Desc("Meilen"),
                    HeroIntroLine: "<strong>Move-out cleaning in the Meilen district</strong> covers the entire Gold Coast (Goldküste) — <strong>from Zollikon to Stäfa, along the right shore of Lake Zurich</strong>. We are the cleaning company for demanding handovers.",
                    LogisticsParagraph: "On the Gold Coast we deal with <strong>premium property managers such as Wincasa, Livit, Privera</strong> and specialised letting agents who look after high-quality properties to high standards. Logistically many properties sit on hillsides — narrow private driveways in Küsnacht-Itschnach, Zumikon and Erlenbach, underground car parks with height limits and some paths that we can only partly drive on with cleaning trolleys. We plan the equipment accordingly and bring light, manoeuvrable devices.",
                    RegionalAvailability: "Along the whole Gold Coast we offer, besides move-out cleaning, <strong>premium window cleaning with a view guarantee for floor-to-ceiling lake-view windows, specialist cleaning for marble and natural stone, upholstery and carpet cleaning and subscription cleaning for villas and apartments</strong>.",
                    GemeindenSubtitle: "We clean in all 11 municipalities on the Gold Coast"),

                ["pfaeffikon"] = new(
                    Name: "Pfäffikon district",
                    H1: "Move-Out Cleaning Pfäffikon District — End-of-Lease Cleaning with Handover Guarantee",
                    H2: "Cleaning company in the Pfäffikon district — from Illnau-Effretikon to Fehraltorf",
                    HyperLocalH2: "Your cleaning partner in every municipality of the Pfäffikon district",
                    LocalValueProp: "Move-out cleaning Pfäffikon district – at Lake Pfäffikon and in the Töss valley",
                    Title: "Move-Out Cleaning Pfäffikon ZH | 100% Guarantee from CHF 550",
                    Description: Desc("Pfäffikon ZH"),
                    HeroIntroLine: "<strong>Move-out cleaning in the Pfäffikon district</strong> covers the whole region — <strong>from Illnau-Effretikon to Sternenberg in the Töss valley</strong>. We work in each of the twelve municipalities on a regular basis.",
                    LogisticsParagraph: "In the Pfäffikon district we work with <strong>regional property managers in Pfäffikon and Illnau-Effretikon</strong> as well as many smaller private landlords in the Töss valley municipalities of Bauma, Wila and Sternenberg. Logistically Illnau-Effretikon, with its housing estates around the station, is well connected; there we coordinate resident permits and lift bookings. In the Töss valley villages access is often narrow, but parking is relaxed — we can usually stop right at the entrance.",
                    RegionalAvailability: "Across the whole Pfäffikon region we offer, besides move-out cleaning, <strong>window cleaning, blind cleaning, post-construction final cleaning and subscription cleaning for stairwells and commercial properties</strong>.",
                    GemeindenSubtitle: "We clean in all municipalities in the Pfäffikon district"),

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
                    GemeindenSubtitle: "We clean in Winterthur and all surrounding municipalities"),
            };
    }
}
