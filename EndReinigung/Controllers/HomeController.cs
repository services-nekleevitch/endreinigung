using EndReinigung.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EndReinigung.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("extra-services")]
        public IActionResult ExtraServicesRedirect() => RedirectPermanent("/dienstleistungen");

        [Route("fensterreinigung")]
        public IActionResult Fensterreinigung()
        {
            return View();
        }

        [Route("polsterreinigung")]
        public IActionResult Polsterreinigung()
        {
            return View();
        }

        [Route("tapeten-entfernen")]
        public IActionResult TapetenEntfernen()
        {
            return View();
        }

        [Route("lp2")]
        public IActionResult LP2()
        {
            return View();
        }

        [Route("calculator")]
        public IActionResult Calculator()
        {
            return View();
        }

        [Route("ratgeber")]
        public IActionResult Ratgeber()
        {
            return View();
        }

        [Route("ratgeber/{slug}")]
        public IActionResult RatgeberArticle(string slug)
        {
            var article = RatgeberArticleData.FindBySlug(slug);
            if (article == null)
            {
                return RedirectPermanent("/ratgeber");
            }
            ViewData["Lang"] = "de";
            return View(article);
        }

        // English URLs are mapped in Models/LocalizedRoutes.cs and rewritten to the German routes
        // below (Program.cs). Only English pages with their own view/logic have a route here.
        [Route("en/guide/{enSlug}")]
        public IActionResult RatgeberArticleEn(string enSlug)
        {
            var article = RatgeberArticleData.FindByEnSlug(enSlug);
            if (article == null)
            {
                return RedirectPermanent("/ratgeber");
            }
            ViewData["Lang"] = "en";
            return View("RatgeberArticle", article);
        }

        [Route("abnahmegarantie")]
        public IActionResult Abnahmegarantie()
        {
            return View();
        }

        [Route("faq")]
        public IActionResult FAQ()
        {
            return View();
        }

        [Route("garantie")]
        public IActionResult Garantie() => RedirectPermanent("/abnahmegarantie");

        [Route("impressum")]
        public IActionResult Impressum()
        {
            return View();
        }

        [Route("agb")]
        public IActionResult AGB()
        {
            return View();
        }

        [Route("datenschutz")]
        public IActionResult Datenschutz()
        {
            return View();
        }

        [Route("ueber-uns")]
        public IActionResult UeberUns() => RedirectPermanent("/reinigungsfirma-zuerich");

        [Route("referenzen")]
        public IActionResult Referenzen()
        {
            return View();
        }

        [Route("kontakt")]
        public IActionResult Kontakt()
        {
            return View();
        }

        // /dienstleistungen renders the full service catalogue (formerly /extra-services).
        [Route("dienstleistungen")]
        public IActionResult Dienstleistungen() => View("ExtraServices");

        [Route("gebaeudereinigung")]
        public IActionResult Gebaeudereinigung()
        {
            return View();
        }

        [Route("reinigungsfirma-zuerich")]
        public IActionResult ReinigungsfirmaZuerich()
        {
            return View();
        }

        [Route("reinigung-horgen")]
        public IActionResult BezirkHorgen() => RedirectPermanent("/umzugsreinigung-bezirk-horgen");

        [Route("airbnb-reinigung-zuerich")]
        public IActionResult AirbnbReinigung()
        {
            return View();
        }

        [Route("en/airbnb-cleaning-zurich")]
        public IActionResult AirbnbCleaningEN()
        {
            return View("AirbnbReinigung");
        }

        [Route("en/upholstery-cleaning-zurich")]
        public IActionResult UpholsteryCleaning()
        {
            return View();
        }

        [Route("bueroreinigung")]
        public IActionResult Bueroreinigung()
        {
            return View();
        }

        [Route("praxisreinigung-zuerich")]
        public IActionResult Praxisreinigung()
        {
            return View();
        }

        [Route("praxisreinigung")]
        public IActionResult PraxisreinigungRedirect()
        {
            return RedirectPermanent("/praxisreinigung-zuerich");
        }

        [Route("baureinigung")]
        public IActionResult Baureinigung()
        {
            return View();
        }

        [Route("baureinigung/{slug}")]
        public IActionResult BaureinigungBezirk(string slug)
        {
            if (BezirkData.IsRemoved(slug)) return Gone();
            var bezirk = BezirkData.FindBySlug(slug);
            if (bezirk == null)
            {
                return RedirectPermanent("/baureinigung");
            }
            return View(bezirk);
        }

        [Route("baureinigung-calculator")]
        public IActionResult BaureinigungCalculator()
        {
            return View();
        }

        [Route("teppichreinigung")]
        public IActionResult Teppichreinigung()
        {
            return View();
        }

        [Route("matratzenreinigung")]
        public IActionResult Matratzenreinigung()
        {
            return View();
        }

        [Route("grundreinigung")]
        public IActionResult Grundreinigung()
        {
            return View();
        }

        // The Umzugsreinigung service page moved to /umzugsreinigung-stadt-zuerich (Lovable 2026-09-29).
        // The old URL keeps its link equity via a 301.
        [Route("umzugsreinigung-zuerich")]
        public IActionResult UmzugsreinigungRedirect() => RedirectPermanent("/umzugsreinigung-stadt-zuerich");

        [Route("fruehlingsputz-zuerich")]
        public IActionResult Fruehlingsreinigung()
        {
            return View();
        }

        [Route("fruehlingsputz-bezirk-{slug}")]
        public IActionResult FruehlingsputzBezirk(string slug)
        {
            if (BezirkData.IsRemoved(slug)) return Gone();
            var bezirk = BezirkData.FindBySlug(slug);
            if (bezirk == null)
            {
                return RedirectPermanent("/fruehlingsputz-zuerich");
            }
            return View(bezirk);
        }

        // Districts Lovable removed on 2026-11-13 (Andelfingen, Hinwil, Meilen, Pfäffikon). The user chose
        // 410 Gone over a redirect: the pages were removed on purpose. Baureinigung/Frühlingsputz district
        // pages of these districts answer 410 through BezirkData.IsRemoved.
        [Route("umzugsreinigung-bezirk-andelfingen")]
        [Route("reinigung-andelfingen")]
        [Route("umzugsreinigung-bezirk-hinwil")]
        [Route("reinigung-hinwil")]
        [Route("umzugsreinigung-bezirk-meilen")]
        [Route("reinigung-meilen")]
        [Route("umzugsreinigung-bezirk-pfaeffikon")]
        [Route("reinigung-pfaeffikon")]
        public IActionResult RemovedDistrict() => Gone();

        private IActionResult Gone()
        {
            Response.StatusCode = StatusCodes.Status410Gone;
            return View("NotFound");
        }

        // Town page for Affoltern am Albis (Lovable UmzugsreinigungAffolternAmAlbis.tsx, 2026-11-11).
        [Route("umzugsreinigung-affoltern-am-albis")]
        public IActionResult UmzugsreinigungAffolternAmAlbis() => View();

        // Town page for Hedingen (Lovable UmzugsreinigungHedingen.tsx, 2026-11-28).
        [Route("umzugsreinigung-hedingen")]
        public IActionResult UmzugsreinigungHedingen() => View();

        // Town page for Adliswil (Lovable UmzugsreinigungAdliswil.tsx, 2026-12-02).
        [Route("umzugsreinigung-adliswil")]
        public IActionResult UmzugsreinigungAdliswil() => View();

        // Town page for Mettmenstetten (Lovable UmzugsreinigungMettmenstetten.tsx, 2026-12-03).
        [Route("umzugsreinigung-mettmenstetten")]
        public IActionResult UmzugsreinigungMettmenstetten() => View();

        // Town page for Knonau (Lovable UmzugsreinigungKnonau.tsx, 2026-12-11).
        [Route("umzugsreinigung-knonau")]
        public IActionResult UmzugsreinigungKnonau() => View();

        [Route("umzugsreinigung-stadt-zuerich")]
        public IActionResult UmzugsreinigungStadtZuerich() => View("Umzugsreinigung");

        [Route("umzugsreinigung-bezirk-affoltern")]
        public IActionResult UmzugsreinigungBezirkAffoltern()
        {
            ViewData["BezirkSlug"] = "affoltern";
            ViewData["BezirkName"] = "Bezirk Affoltern";
            ViewData["BezirkBadgeLabel"] = "Bezirk Affoltern";
            ViewData["H1"] = "Umzugsreinigung Bezirk Affoltern — Endreinigung mit Abnahmegarantie im Knonaueramt";
            ViewData["H2"] = "Reinigungsfirma im Säuliamt — lokal verwurzelt, mit Abnahmegarantie";
            ViewData["HyperLocalH2"] = "Ihr Partner für Reinigungen in allen Gemeinden des Bezirks Affoltern";
            ViewData["LocalValueProp"] = "Umzugsreinigung Bezirk Affoltern – Büro vor Ort in 8910";
            ViewData["ExamplePlz"] = "8910";
            ViewData["Title"] = "Umzugsreinigung Affoltern | 100% Abnahmegarantie ab CHF 499";
            ViewData["Description"] = "Umzugsreinigung im Bezirk Affoltern: 1–1.5 Zi. ab CHF 499, 2–2.5 Zi. ab CHF 599, 3–3.5 Zi. ab CHF 799. 100% Abnahmegarantie mit persönlicher Begleitung bei der Übergabe.";
            ViewData["Canonical"] = "https://zurich-endreinigung.ch/umzugsreinigung-bezirk-affoltern";
            ViewData["HeroImage"] = "/img/bezirke/umzugsreinigung-bezirk-affoltern-zuerich-hero.avif";
            ViewData["KeywordRegion"] = "Bezirk Affoltern";
            ViewData["BoundaryPhrase"] = "von Aeugst am Albis bis Maschwanden";
            ViewData["HeroIntroLine"] = "Wir übernehmen Umzugs- und Endreinigungen in allen 14 Gemeinden des <strong>Bezirks Affoltern / Knonaueramts</strong> – von Aeugst am Albis bis Maschwanden. Diese Seite bietet Ihnen den regionalen Überblick über unser Einsatzgebiet und die Reinigung zum Fixpreis.";
            ViewData["LogisticsParagraph"] = "Für Einsätze im Knonaueramt klären wir den Zugang zum Gebäude, die Schlüsselübergabe und Möglichkeiten zum Ausladen des Materials vorab. Bitte nennen Sie uns bei der Anfrage die Gemeinde, die Wohnungsgrösse und den gewünschten Termin. So können wir Reinigung und eine Begleitung bei der Wohnungsabgabe nach Vereinbarung abstimmen.";
            ViewData["RegionalAvailability"] = "Neben der Umzugsreinigung können Sie im Bezirk Affoltern auch <strong>Fenster- und Storenreinigung sowie weitere Spezialreinigungen</strong> anfragen. Den Leistungsumfang und die Terminmöglichkeiten klären wir für Ihr Objekt individuell.";
            ViewData["Paragraphs"] = new[] {
                "Unser Einsatzgebiet umfasst alle 14 Gemeinden im <strong>Knonaueramt</strong>. Dazu gehören Obfelden, Bonstetten und Hedingen ebenso wie Mettmenstetten, Hausen am Albis und die weiteren unten aufgeführten Gemeinden. Wählen Sie Ihre Gemeinde, um eine Reinigung für Ihre Postleitzahl anzufragen.",
                "Dieser regionale Überblick ergänzt unsere Stadtseite für Affoltern am Albis (8910), wo sich unser Firmensitz befindet. Für jede Anfrage stimmen wir die vereinbarten Reinigungsleistungen, den Zugang zur Wohnung und den Termin mit Ihnen ab.",
                "<strong>100% Abnahmegarantie – kostenlose Nachreinigung bei reinigungsbezogenen Beanstandungen.</strong> Die Garantie gilt für die vereinbarten Reinigungsleistungen, nicht für Schäden, Reparaturen oder andere mietrechtliche Forderungen. Eine persönliche Begleitung bei der Wohnungsabgabe erfolgt nach Vereinbarung."
            };
            ViewData["GemeindenSubtitle"] = "Wir reinigen in allen 14 Gemeinden im Knonaueramt";
            ViewData["Gemeinden"] = "Aeugst am Albis:8914,Affoltern am Albis:8910,Bonstetten:8906,Hausen am Albis:8915,Hedingen:8908,Kappel am Albis:8926,Knonau:8934,Maschwanden:8933,Mettmenstetten:8932,Obfelden:8912,Ottenbach:8913,Rifferswil:8911,Stallikon:8143,Wettswil am Albis:8907";
            Models.UmzugsreinigungBezirkTexts.ApplyEnglishIfNeeded(ViewData, "affoltern");
            return View("UmzugsreinigungBezirk");
        }

        [Route("umzugsreinigung-bezirk-buelach")]
        public IActionResult UmzugsreinigungBezirkBuelach()
        {
            ViewData["BezirkSlug"] = "buelach";
            ViewData["BezirkName"] = "Bezirk Bülach";
            ViewData["BezirkBadgeLabel"] = "Bezirk Bülach";
            ViewData["H1"] = "Umzugsreinigung Bezirk Bülach — Endreinigung mit Abnahmegarantie im Unterland";
            ViewData["H2"] = "Reinigungsfirma im Zürcher Unterland — von Kloten bis Embrach";
            ViewData["HyperLocalH2"] = "Ihr Partner für Reinigungen in allen Gemeinden des Bezirks Bülach";
            ViewData["LocalValueProp"] = "Umzugsreinigung Bezirk Bülach – Flughafenregion und Unterland";
            ViewData["ExamplePlz"] = "8180";
            ViewData["Title"] = "Umzugsreinigung Bülach | 100% Abnahmegarantie ab CHF 499";
            ViewData["Description"] = "Umzugsreinigung im Bezirk Bülach: 1–1.5 Zi. ab CHF 499, 2–2.5 Zi. ab CHF 599, 3–3.5 Zi. ab CHF 799. 100% Abnahmegarantie mit persönlicher Begleitung bei der Übergabe.";
            ViewData["Canonical"] = "https://zurich-endreinigung.ch/umzugsreinigung-bezirk-buelach";
            ViewData["HeroImage"] = "/img/bezirke/umzugsreinigung-bezirk-buelach-zuerich-hero.avif";
            ViewData["KeywordRegion"] = "Bezirk Bülach";
            ViewData["BoundaryPhrase"] = "von Bachenbülach bis Wil, von Rafz bis Wallisellen";
            ViewData["HeroIntroLine"] = "Die <strong>Umzugsreinigung Bezirk Bülach</strong> deckt das gesamte Zürcher Unterland ab — <strong>von Bachenbülach bis Wil, von Rafz bis Wallisellen</strong>. Wir reinigen in der Flughafenregion und in jeder Unterland-Gemeinde.";
            ViewData["LogisticsParagraph"] = "Im Bezirk Bülach kennen wir die grossen Verwaltungen rund um die <strong>Flughafenregion</strong> — Kloten, Opfikon, Glattpark — und die expat-orientierten Vermieter, die Wohnungen oft kurzfristig übergeben. Logistisch sind die Hochhaus-Überbauungen in Glattpark und The Circle anspruchsvoll: Wir brauchen Anmeldungen für Tiefgaragen, Liftreservationen und müssen Reinigungsmaterial in einem Gang ins 12. Stockwerk transportieren. In den ländlicheren Gemeinden wie Hüntwangen, Rafz und Eglisau sind die Zufahrten dagegen unkompliziert.";
            ViewData["RegionalAvailability"] = "In der ganzen Flughafenregion bieten wir neben der Umzugsreinigung auch <strong>Büro- und Praxisreinigungen, Hochdruckreinigung, Fenster- und Storenreinigung sowie Abo-Reinigungen</strong> für Privat- und Geschäftskunden an. Besonders gefragt bei den vielen internationalen Mietern in Kloten und Opfikon.";
            ViewData["Paragraphs"] = new[] {
                "Der <strong>Bezirk Bülach</strong> ist die dynamischste Region des Kantons. Mit dem Flughafen Zürich in <strong>Kloten</strong> und dem Geschäftszentrum <strong>Opfikon-Glattpark</strong> ist die Mieterfluktuation hier sehr hoch — viele Expats und Berufstätige ziehen alle paar Jahre weiter. Die Verwaltungen sind entsprechend professionell aufgestellt und arbeiten oft mit standardisierten Übergabeprotokollen, die wir aus dem Effeff kennen. Bei der <strong>Umzugsreinigung Bezirk Bülach</strong> bringen wir genau diese Routine mit.",
                "Wir reinigen sowohl die kompakten Wohnungen in Hochhaus-Überbauungen rund um Glattpark als auch die grosszügigen Einfamilienhäuser in <strong>Embrach, Höri, Bachenbülach</strong> und <strong>Winkel</strong>. Unsere <strong>Endreinigung mit Abnahmegarantie</strong> umfasst alle Räume, Innenseiten der Schränke, Backofen mit Pyrolyse-Kontrolle, Dampfabzug-Filter, Storen, Heizkörper und die oft vergessenen Lüftungsschlitze in Neubauten. Wir sind bei der Wohnungsabgabe persönlich dabei.",
                "Als <strong>Reinigungsfirma Bezirk Bülach</strong> sind wir im gesamten Unterland aktiv: <strong>Bülach, Kloten, Opfikon, Wallisellen, Bassersdorf, Dietlikon, Eglisau, Embrach, Glattfelden, Rafz</strong> — überall der gleiche Fixpreis. Auch kurzfristige Termine innert 48 Stunden sind möglich, was bei kurzfristigen Übergabe-Daten in der Flughafenregion oft entscheidend ist."
            };
            ViewData["GemeindenSubtitle"] = "Wir reinigen in allen Gemeinden des Zürcher Unterlands";
            ViewData["Gemeinden"] = "Bachenbülach:8184,Bassersdorf:8303,Bülach:8180,Dietlikon:8305,Eglisau:8193,Embrach:8424,Freienstein-Teufen:8427,Glattfelden:8192,Hochfelden:8182,Höri:8181,Hüntwangen:8194,Kloten:8302,Lufingen:8426,Nürensdorf:8309,Oberembrach:8425,Opfikon:8152,Rafz:8197,Rorbas:8427,Wallisellen:8304,Wasterkingen:8195,Wil:8196,Winkel:8185";
            Models.UmzugsreinigungBezirkTexts.ApplyEnglishIfNeeded(ViewData, "buelach");
            return View("UmzugsreinigungBezirk");
        }

        [Route("umzugsreinigung-bezirk-dielsdorf")]
        public IActionResult UmzugsreinigungBezirkDielsdorf()
        {
            ViewData["BezirkSlug"] = "dielsdorf";
            ViewData["BezirkName"] = "Bezirk Dielsdorf";
            ViewData["BezirkBadgeLabel"] = "Bezirk Dielsdorf";
            ViewData["H1"] = "Umzugsreinigung Bezirk Dielsdorf — Endreinigung mit Abnahmegarantie im Furttal & Wehntal";
            ViewData["H2"] = "Reinigungsfirma zwischen Stadt und Land — Bezirk Dielsdorf";
            ViewData["HyperLocalH2"] = "Ihr Partner für Reinigungen in allen Gemeinden des Bezirks Dielsdorf";
            ViewData["LocalValueProp"] = "Umzugsreinigung Bezirk Dielsdorf – Furttal, Wehntal und Rafzerfeld-Vorland";
            ViewData["ExamplePlz"] = "8157";
            ViewData["Title"] = "Umzugsreinigung Dielsdorf | 100% Abnahmegarantie ab CHF 499";
            ViewData["Description"] = "Umzugsreinigung im Bezirk Dielsdorf: 1–1.5 Zi. ab CHF 499, 2–2.5 Zi. ab CHF 599, 3–3.5 Zi. ab CHF 799. 100% Abnahmegarantie mit persönlicher Begleitung bei der Übergabe.";
            ViewData["Canonical"] = "https://zurich-endreinigung.ch/umzugsreinigung-bezirk-dielsdorf";
            ViewData["HeroImage"] = "/img/bezirke/umzugsreinigung-bezirk-dielsdorf-zuerich-hero.avif";
            ViewData["KeywordRegion"] = "Bezirk Dielsdorf";
            ViewData["BoundaryPhrase"] = "von Otelfingen im Furttal bis Weiach am Rhein";
            ViewData["HeroIntroLine"] = "Die <strong>Umzugsreinigung Bezirk Dielsdorf</strong> spannt sich <strong>von Otelfingen im Furttal bis Weiach am Rhein</strong>. Wir kennen jede Gemeinde zwischen Lägern und Wehntal.";
            ViewData["LogisticsParagraph"] = "Im Bezirk Dielsdorf treffen wir auf eine spannende Mischung: <strong>Grössere institutionelle Verwaltungen in Regensdorf und Rümlang</strong>, dazu viele kleinere lokale Hausverwaltungen in den Wehntaler Dörfern, die ihre Liegenschaften persönlich übergeben. Logistisch ist Regensdorf-Watt mit seinen grossen Wohnsiedlungen gut erschlossen — Anwohnerparkkarten, Liftreservationen und Müll-Container-Zugang müssen aber im Voraus geklärt werden. In Boppelsen, Bachs und Steinmaur können wir dagegen direkt am Hauseingang halten.";
            ViewData["RegionalAvailability"] = "In der gesamten Region Dielsdorf bieten wir neben der Umzugsreinigung auch <strong>Fensterreinigung, Treppenhaus-Abos für Mehrfamilienhäuser und Bauschlussreinigung</strong> für die vielen Neubauprojekte im Furttal an.";
            ViewData["Paragraphs"] = new[] {
                "Der <strong>Bezirk Dielsdorf</strong> ist eine Brücke zwischen urbanem Zürich und ländlichem Unterland. Im Furttal — <strong>Regensdorf, Buchs, Dällikon, Otelfingen</strong> — dominieren grössere Mietwohnungen und Genossenschaftssiedlungen. Im Wehntal — <strong>Niederweningen, Oberweningen, Schöfflisdorf, Schleinikon</strong> — finden wir oft Einfamilienhäuser und ländlich geprägte Liegenschaften. Bei der <strong>Umzugsreinigung Bezirk Dielsdorf</strong> stellen wir uns auf beide Welten ein.",
                "Eine <strong>Endreinigung mit Abnahmegarantie</strong> ist im Bezirk Dielsdorf besonders wichtig, weil die Verwaltungen — egal ob institutionell in Regensdorf oder privat in Bachs — bei der Wohnungsabgabe genau hinschauen. Wir reinigen Backofen, Geschirrspüler-Dichtungen, Dampfabzug-Filter, Kalk in Bad und Küche, Storen, Lamellen, Schrankinnenseiten und die Aussenseiten der Briefkästen — Punkte, die in Übergabeprotokollen regelmässig auftauchen.",
                "Als <strong>Reinigungsfirma Bezirk Dielsdorf</strong> bedienen wir alle Gemeinden im Furttal und Wehntal — und auch die Randgemeinden wie <strong>Stadel, Neerach, Niederhasli und Niederglatt</strong> Richtung Bülach. Fixpreise gelten überall gleich, ohne Anfahrtspauschale für die ländlicheren Gemeinden."
            };
            ViewData["GemeindenSubtitle"] = "Wir reinigen in allen Gemeinden im Furttal und Wehntal";
            ViewData["Gemeinden"] = "Bachs:8164,Boppelsen:8113,Buchs:8107,Dällikon:8108,Dänikon:8114,Dielsdorf:8157,Hüttikon:8115,Neerach:8173,Niederglatt:8172,Niederhasli:8155,Niederweningen:8166,Oberglatt:8154,Oberweningen:8165,Otelfingen:8112,Regensberg:8158,Regensdorf:8105,Rümlang:8153,Schleinikon:8165,Schöfflisdorf:8165,Stadel:8174,Steinmaur:8162,Weiach:8187";
            Models.UmzugsreinigungBezirkTexts.ApplyEnglishIfNeeded(ViewData, "dielsdorf");
            return View("UmzugsreinigungBezirk");
        }

        [Route("umzugsreinigung-bezirk-dietikon")]
        public IActionResult UmzugsreinigungBezirkDietikon()
        {
            ViewData["BezirkSlug"] = "dietikon";
            ViewData["BezirkName"] = "Bezirk Dietikon";
            ViewData["BezirkBadgeLabel"] = "Bezirk Dietikon";
            ViewData["H1"] = "Umzugsreinigung Bezirk Dietikon — Endreinigung mit Abnahmegarantie im Limmattal";
            ViewData["H2"] = "Reinigungsfirma im Limmattal — urban, effizient, mit Garantie";
            ViewData["HyperLocalH2"] = "Ihr Partner für Reinigungen in allen Gemeinden des Bezirks Dietikon";
            ViewData["LocalValueProp"] = "Umzugsreinigung Bezirk Dietikon – im ganzen Limmattal";
            ViewData["ExamplePlz"] = "8953";
            ViewData["Title"] = "Umzugsreinigung Dietikon | 100% Abnahmegarantie ab CHF 499";
            ViewData["Description"] = "Umzugsreinigung im Bezirk Dietikon: 1–1.5 Zi. ab CHF 499, 2–2.5 Zi. ab CHF 599, 3–3.5 Zi. ab CHF 799. 100% Abnahmegarantie mit persönlicher Begleitung bei der Übergabe.";
            ViewData["Canonical"] = "https://zurich-endreinigung.ch/umzugsreinigung-bezirk-dietikon";
            ViewData["HeroImage"] = "/img/bezirke/umzugsreinigung-bezirk-dietikon-zuerich-hero.avif";
            ViewData["KeywordRegion"] = "Bezirk Dietikon";
            ViewData["BoundaryPhrase"] = "von Aesch und Birmensdorf bis Weiningen an der Limmat";
            ViewData["HeroIntroLine"] = "Die <strong>Umzugsreinigung Bezirk Dietikon</strong> deckt das gesamte Limmattal ab — <strong>von Aesch und Birmensdorf bis Weiningen an der Limmat</strong>. Wir sind in jeder Gemeinde regelmässig im Einsatz.";
            ViewData["LogisticsParagraph"] = "Das Limmattal ist eine der dichtest besiedelten Regionen des Kantons — und das merken wir bei der Logistik. <strong>Anwohnerparkkarten in Dietikon und Schlieren</strong>, knappe Lieferzonen vor Hochhaus-Überbauungen und Liftreservationen für die grossen Wohnsiedlungen sind Standard. Wir kennen die Verwaltungen wie <strong>Allreal, Mobimo, Pensimo</strong> und die regionalen Genossenschaften und wissen, welche Übergabe-Standards sie ansetzen. In den Hanggemeinden wie Uitikon und Birmensdorf sind die Zufahrten oft enger — wir kommen mit kleineren Servicefahrzeugen, wenn nötig.";
            ViewData["RegionalAvailability"] = "Im gesamten Limmattal bieten wir neben der Umzugsreinigung auch <strong>Büroreinigungen für die vielen Gewerbegebiete in Schlieren und Dietikon, Bauschlussreinigung, Fensterreinigung sowie Abo-Reinigungen für Treppenhäuser und Geschäftsräume</strong> an.";
            ViewData["Paragraphs"] = new[] {
                "Das <strong>Limmattal</strong> hat eine sehr hohe Mieterfluktuation: <strong>Dietikon (8953), Schlieren (8952) und Geroldswil</strong> sind klassische Pendler-Gemeinden mit vielen Mietwohnungen, die alle paar Jahre den Mieter wechseln. Die Verwaltungen sind entsprechend routiniert und übergeben Wohnungen oft im Akkord — was bedeutet, dass die <strong>Umzugsreinigung Bezirk Dietikon</strong> auf den Punkt sitzen muss.",
                "Wir reinigen alle gängigen Wohnungstypen im Limmattal: Hochhaus-Überbauungen rund um den Bahnhof Dietikon, Genossenschaftswohnungen in Schlieren, Familienwohnungen in <strong>Urdorf, Geroldswil und Oetwil an der Limmat</strong>, sowie Einfamilienhäuser in <strong>Birmensdorf und Uitikon</strong>. Unsere <strong>Endreinigung mit Abnahmegarantie</strong> umfasst alle Räume nach Übergabeprotokoll — Backofen, Dampfabzug, Geschirrspüler, Bad mit Kalkentfernung, Storen und die Aussenflächen wie Balkone und Terrassen.",
                "Als <strong>Reinigungsfirma Bezirk Dietikon</strong> sind wir dank unserer Lage in Affoltern am Albis schnell im Limmattal vor Ort — meist innerhalb von 30 Minuten. Wir sind bei der Wohnungsabgabe persönlich dabei und beheben Beanstandungen sofort. Festpreise für alle Gemeinden im Bezirk Dietikon — keine Überraschungen auf der Rechnung."
            };
            ViewData["GemeindenSubtitle"] = "Wir reinigen in allen Gemeinden im Limmattal";
            ViewData["Gemeinden"] = "Aesch:8904,Birmensdorf:8903,Dietikon:8953,Geroldswil:8954,Oberengstringen:8102,Oetwil an der Limmat:8955,Schlieren:8952,Uitikon:8142,Unterengstringen:8103,Urdorf:8902,Weiningen:8104";
            Models.UmzugsreinigungBezirkTexts.ApplyEnglishIfNeeded(ViewData, "dietikon");
            return View("UmzugsreinigungBezirk");
        }

        [Route("umzugsreinigung-bezirk-uster")]
        public IActionResult UmzugsreinigungBezirkUster()
        {
            ViewData["BezirkSlug"] = "uster";
            ViewData["BezirkName"] = "Bezirk Uster";
            ViewData["BezirkBadgeLabel"] = "Bezirk Uster";
            ViewData["H1"] = "Umzugsreinigung Bezirk Uster — Endreinigung mit Abnahmegarantie am Greifensee";
            ViewData["H2"] = "Reinigungsfirma zwischen Greifensee und Pfäffikersee — Bezirk Uster";
            ViewData["HyperLocalH2"] = "Ihr Partner für Reinigungen in allen Gemeinden des Bezirks Uster";
            ViewData["LocalValueProp"] = "Umzugsreinigung Bezirk Uster – im ganzen Greifensee-Gebiet";
            ViewData["ExamplePlz"] = "8610";
            ViewData["Title"] = "Umzugsreinigung Uster | 100% Abnahmegarantie ab CHF 499";
            ViewData["Description"] = "Umzugsreinigung im Bezirk Uster: 1–1.5 Zi. ab CHF 499, 2–2.5 Zi. ab CHF 599, 3–3.5 Zi. ab CHF 799. 100% Abnahmegarantie mit persönlicher Begleitung bei der Übergabe.";
            ViewData["Canonical"] = "https://zurich-endreinigung.ch/umzugsreinigung-bezirk-uster";
            ViewData["HeroImage"] = "/img/bezirke/umzugsreinigung-bezirk-uster-zuerich-hero.avif";
            ViewData["KeywordRegion"] = "Bezirk Uster";
            ViewData["BoundaryPhrase"] = "von Dübendorf am Glattufer bis Mönchaltorf am Greifensee";
            ViewData["HeroIntroLine"] = "Die <strong>Umzugsreinigung Bezirk Uster</strong> deckt die gesamte Greifensee-Region ab — <strong>von Dübendorf am Glattufer bis Mönchaltorf am Greifensee</strong>.";
            ViewData["LogisticsParagraph"] = "Der Bezirk Uster ist einer der bevölkerungsreichsten im Kanton — entsprechend professionell sind die Verwaltungen aufgestellt. <strong>Mobimo, Allreal, Pensimo</strong> und grosse regionale Verwaltungen betreuen die Wohnüberbauungen rund um Dübendorf, Volketswil und Uster. Logistisch sind Anwohnerparkkarten und Liftreservationen in den Hochhaus-Überbauungen Standard. In den Seegemeinden Greifensee, Maur und Egg sind die Zufahrten oft schmaler, dafür entspannter beim Parken — meist direkt am Hauseingang.";
            ViewData["RegionalAvailability"] = "In der ganzen Region Uster bieten wir neben der Umzugsreinigung auch <strong>Büroreinigungen für die zahlreichen Gewerbegebiete in Dübendorf und Volketswil, Fensterreinigung mit Seeblick-Garantie, Hochdruckreinigung sowie Abo-Reinigungen</strong> an.";
            ViewData["Paragraphs"] = new[] {
                "Der <strong>Bezirk Uster</strong> ist dynamisch und urban, gleichzeitig naturnah am Greifensee gelegen. <strong>Dübendorf (8600)</strong>, <strong>Uster (8610)</strong> und <strong>Volketswil (8604)</strong> sind klassische Pendler-Gemeinden mit hoher Mieterfluktuation und entsprechend routinierten Verwaltungen. Bei der <strong>Umzugsreinigung Bezirk Uster</strong> arbeiten wir oft an grösseren Wohnüberbauungen mit standardisierten Übergabeprotokollen.",
                "Am Greifensee und am Pfäffikersee finden wir attraktive Wohnlagen mit Seenähe — <strong>Greifensee, Maur, Mönchaltorf und Schwerzenbach</strong>. Bodentiefe Fenster mit Seeblick, Balkone und Terrassen müssen streifenfrei sein. In den urbaneren Gemeinden wie <strong>Dübendorf und Wangen-Brüttisellen</strong> reinigen wir kompaktere Wohnungen in Mehrfamilienhäusern. Unsere <strong>Endreinigung mit Abnahmegarantie</strong> deckt alle Wohnungstypen mit dem gleichen Standard ab.",
                "Als <strong>Reinigungsfirma Bezirk Uster</strong> sind wir in allen 10 Gemeinden im Einsatz: <strong>Dübendorf, Egg, Fällanden, Greifensee, Maur, Mönchaltorf, Schwerzenbach, Uster, Volketswil und Wangen-Brüttisellen</strong>. Persönliche Anwesenheit bei der Wohnungsabgabe inklusive — kein zusätzlicher Aufpreis."
            };
            ViewData["GemeindenSubtitle"] = "Wir reinigen in allen Gemeinden im Bezirk Uster";
            ViewData["Gemeinden"] = "Dübendorf:8600,Egg:8132,Fällanden:8117,Greifensee:8606,Maur:8124,Mönchaltorf:8617,Schwerzenbach:8603,Uster:8610,Volketswil:8604,Wangen-Brüttisellen:8306";
            Models.UmzugsreinigungBezirkTexts.ApplyEnglishIfNeeded(ViewData, "uster");
            return View("UmzugsreinigungBezirk");
        }

        [Route("umzugsreinigung-bezirk-winterthur")]
        public IActionResult UmzugsreinigungBezirkWinterthur()
        {
            ViewData["BezirkSlug"] = "winterthur";
            ViewData["BezirkName"] = "Bezirk Winterthur";
            ViewData["BezirkBadgeLabel"] = "Bezirk Winterthur";
            ViewData["H1"] = "Umzugsreinigung Bezirk Winterthur — Endreinigung mit Abnahmegarantie";
            ViewData["H2"] = "Reinigungsfirma in der Region Winterthur — von der Altstadt bis ins Tösstal";
            ViewData["HyperLocalH2"] = "Ihr Partner für Reinigungen in allen Gemeinden des Bezirks Winterthur";
            ViewData["LocalValueProp"] = "Umzugsreinigung Bezirk Winterthur – Stadt und Umland";
            ViewData["ExamplePlz"] = "8400";
            ViewData["Title"] = "Umzugsreinigung Winterthur | 100% Abnahmegarantie ab CHF 499";
            ViewData["Description"] = "Umzugsreinigung im Bezirk Winterthur: 1–1.5 Zi. ab CHF 499, 2–2.5 Zi. ab CHF 599, 3–3.5 Zi. ab CHF 799. 100% Abnahmegarantie mit persönlicher Begleitung bei der Übergabe.";
            ViewData["Canonical"] = "https://zurich-endreinigung.ch/umzugsreinigung-bezirk-winterthur";
            ViewData["HeroImage"] = "/img/bezirke/umzugsreinigung-bezirk-winterthur-zuerich-hero.avif";
            ViewData["KeywordRegion"] = "Bezirk Winterthur";
            ViewData["BoundaryPhrase"] = "von Altikon bis Wiesendangen, von Brütten bis Turbenthal";
            ViewData["HeroIntroLine"] = "Die <strong>Umzugsreinigung Bezirk Winterthur</strong> deckt jede Gemeinde der Region ab — <strong>von Altikon bis Wiesendangen, von Brütten bis Turbenthal</strong>. Wir sind sowohl in der Winterthurer Altstadt wie auch im Tösstal regelmässig im Einsatz.";
            ViewData["LogisticsParagraph"] = "In der Stadt Winterthur kennen wir die grossen Verwaltungen — <strong>Allreal, Mobimo, Wincasa</strong> sowie die regionalen Hausverwaltungen mit Sitz in Winterthur — und ihre Übergabe-Standards. Logistisch ist die Altstadt mit der Fussgänger-Zone und schmalen Gassen anspruchsvoll: Wir brauchen Tagesbewilligungen für die Anlieferung in der blauen Zone, planen Belade-Fenster früh am Morgen und nutzen für Innenstadt-Aufträge kleinere Servicefahrzeuge. In den Aussenquartieren Seen, Wülflingen und Veltheim und in den Umlandgemeinden Brütten, Pfungen und Neftenbach sind die Parksituationen unkompliziert.";
            ViewData["RegionalAvailability"] = "In der gesamten Region Winterthur bieten wir neben der Umzugsreinigung auch <strong>Fenster- und Abo-Reinigungen, Büroreinigungen für die vielen Gewerbeflächen in Neuhegi und Grüze, Bauschlussreinigung sowie Spezialreinigungen für die zahlreichen Loft-Wohnungen in umgebauten Industriegebäuden</strong> an.";
            ViewData["Paragraphs"] = new[] {
                "<strong>Winterthur</strong> ist die sechstgrösste Stadt der Schweiz — und die <strong>Umzugsreinigung Bezirk Winterthur</strong> ist entsprechend vielfältig. Sanierte Altbauten in der historischen <strong>Altstadt (8400)</strong>, Arbeitersiedlungen in <strong>Töss</strong>, moderne Neubauprojekte in <strong>Neuhegi und Grüze</strong>, dazu Loft-Wohnungen in umgebauten Sulzer-Hallen. Jedes Quartier hat eigene Verwaltungen mit eigenen Standards bei der Wohnungsabgabe — und wir kennen sie alle.",
                "Im Bezirk Winterthur treffen wir besonders oft auf grössere Wohnungen mit industriellem Erbe: hohe Decken, Sichtbeton, Industrie-Fenster, originale Holzböden. Diese Objekte brauchen materialgerechte Reinigung — keine aggressiven Chemikalien auf Beton, kein zu nasses Wischen auf alten Parkettböden. Unsere <strong>Endreinigung mit Abnahmegarantie</strong> umfasst alle Räume nach Übergabeprotokoll, inklusive Fensterrahmen, Storen, Lüftungen, Backofen, Dampfabzug und alle Innenseiten der Schränke.",
                "Als <strong>Reinigungsfirma Bezirk Winterthur</strong> bedienen wir die Stadt und alle umliegenden Gemeinden: <strong>Brütten, Dättlikon, Dinhard, Elgg, Elsau, Hagenbuch, Hettlingen, Neftenbach, Pfungen, Rickenbach, Schlatt, Seuzach, Turbenthal, Wiesendangen, Winterthur und Zell</strong>. Fixpreise gelten überall gleich — keine Aufschläge für die Tösstal-Gemeinden."
            };
            ViewData["GemeindenSubtitle"] = "Wir reinigen in Winterthur und allen umliegenden Gemeinden";
            ViewData["Gemeinden"] = "Brütten:8311,Dättlikon:8421,Dinhard:8474,Elgg:8353,Elsau:8352,Hagenbuch:8523,Hettlingen:8442,Neftenbach:8413,Pfungen:8422,Rickenbach:8545,Schlatt:8418,Seuzach:8472,Turbenthal:8488,Wiesendangen:8542,Winterthur:8400,Zell:8486";
            Models.UmzugsreinigungBezirkTexts.ApplyEnglishIfNeeded(ViewData, "winterthur");
            return View("UmzugsreinigungBezirk");
        }

        [Route("reinigung-zuerich")]
        public IActionResult ReinigungZuerichRedirect()
        {
            return RedirectPermanent("/umzugsreinigung-stadt-zuerich");
        }

        [Route("reinigung-stadt-zuerich")]
        public IActionResult ReinigungStadtZuerichRedirect() => RedirectPermanent("/umzugsreinigung-stadt-zuerich");

        [Route("reinigung-affoltern")]
        public IActionResult ReinigungAffolternRedirect() => RedirectPermanent("/umzugsreinigung-bezirk-affoltern");

        [Route("reinigung-buelach")]
        public IActionResult ReinigungBuelachRedirect() => RedirectPermanent("/umzugsreinigung-bezirk-buelach");

        [Route("reinigung-dielsdorf")]
        public IActionResult ReinigungDielsdorfRedirect() => RedirectPermanent("/umzugsreinigung-bezirk-dielsdorf");

        [Route("reinigung-dietikon")]
        public IActionResult ReinigungDietikonRedirect() => RedirectPermanent("/umzugsreinigung-bezirk-dietikon");

        [Route("reinigung-uster")]
        public IActionResult ReinigungUsterRedirect() => RedirectPermanent("/umzugsreinigung-bezirk-uster");

        [Route("reinigung-winterthur")]
        public IActionResult ReinigungWinterthurRedirect() => RedirectPermanent("/umzugsreinigung-bezirk-winterthur");

        [Route("umzugsreinigung-bezirk-horgen")]
        public IActionResult UmzugsreinigungBezirkHorgen() => View("BezirkHorgen");

        // Price hub (Lovable /preise); replaces the former 301 to /#pakete. English: /en/prices via the /en rewrite.
        [Route("preise")]
        public IActionResult Preise() => View();

        [Route("einsatzgebiete")]
        public IActionResult EinsatzgebieteRedirect() => RedirectPermanent("/standorte");

        [Route("abgabegarantie")]
        public IActionResult AbgabegarantieRedirect() => RedirectPermanent("/abnahmegarantie");

        [Route("polster-reinigung")]
        public IActionResult PolsterReinigungRedirect() => RedirectPermanent("/polsterreinigung");

        [Route("reinigungsdienste-zuerich")]
        public IActionResult ReinigungsdiensteRedirect() => RedirectPermanent("/");

        [Route("booking")]
        public IActionResult BookingRedirect() => RedirectPermanent("/calculator");

        [Route("event-reinigung")]
        public IActionResult EventReinigung()
        {
            return View();
        }

        [Route("boot-reinigung")]
        public IActionResult BootReinigung()
        {
            return View();
        }

        [Route("hochdruckreinigung-zuerich")]
        public IActionResult Hochdruckreinigung()
        {
            return View();
        }

        [Route("services/hochdruckreinigung")]
        public IActionResult HochdruckreinigungRedirect() => RedirectPermanent("/hochdruckreinigung-zuerich");

        [Route("spezialreinigung")]
        public IActionResult Spezialreinigung()
        {
            return View();
        }

        [Route("gewerbereinigung")]
        public IActionResult Gewerbereinigung()
        {
            return View();
        }

        [Route("standorte")]
        public IActionResult Standorte()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Route("Home/NotFound")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public new IActionResult NotFound()
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View();
        }
    }
}
