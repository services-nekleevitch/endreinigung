# English version of zurich-endreinigung.ch — translator brief

Repo: `C:\Users\STN-Work\source\repos\EndreinigungZurich`, ASP.NET Core 8 Razor site in `EndReinigung/`.
Several translators work **in parallel on different files**. Only touch the files assigned to you.

## How the English site works (already built — do not change it)

- The URL decides the language: `/en/...` is English, everything else German.
  `EndReinigung/Models/LocalizedRoutes.cs` maps every German URL to its English URL
  (e.g. `/hochdruckreinigung-zuerich` ↔ `/en/pressure-washing-zurich`). Read it for the list.
- English requests are rewritten to the German route, so the **same controller action** runs, with
  `CultureInfo.CurrentUICulture` = `en`.
- View localization is on (`LanguageViewLocationExpanderFormat.Suffix`): for an English request
  the view engine renders **`Foo.en.cshtml` if it exists**, otherwise `Foo.cshtml`. Same for partials
  (`_Bar.en.cshtml`).
- `LocalizedLinkTagHelper` rewrites every literal `<a href="/german-path">` on English pages to the
  English URL automatically. **So in `.en.cshtml` files keep the German hrefs** exactly as in the
  German view (`href="/kontakt"`, `href="/#pakete"`). Exceptions, where you must write the English URL
  yourself (look it up in LocalizedRoutes.cs, e.g. `/en/contact`):
  - links inside strings rendered with `@Html.Raw(...)` (FAQ answers, C# strings containing `<a href=...>`),
  - URLs inside JSON-LD (`"url"`, `"@id"`, `"item"` in breadcrumbs) → use `https://zurich-endreinigung.ch/en/...`,
  - URLs built in JavaScript (`location.href = '/calculator'`).
  `@id` references to the business entity (`https://zurich-endreinigung.ch/#business`) stay unchanged.
- The layout sets canonical + hreflang for English pages itself. Still set
  `ViewData["Canonical"]` in your `.en.cshtml` to the English absolute URL, for clarity.

## What to produce

For each assigned **page view** `Views/Home/Foo.cshtml`: create **`Views/Home/Foo.en.cshtml`** — a full
copy of the German view with every user-visible German text translated to English:
headings, paragraphs, buttons, labels, placeholders, `alt`/`title`/`aria-label` attributes, form
validation messages, option texts, table contents, FAQ questions and answers, C# arrays/objects of
texts at the top of the view, JavaScript strings shown to the user (alerts, result texts, mailto
subject/body), `ViewData["Title"]`, `ViewData["Description"]`, `ViewData["Keywords"]`, and all
JSON-LD text (`name`, `description`, FAQ `Question`/`acceptedAnswer` text, breadcrumb names;
add `"inLanguage": "en"` where a WebPage/Article-like node exists).

Keep **identical**: markup structure, CSS classes, ids, element order, images (`src`), prices and
numbers, phone numbers, emails, JS logic, form field `name`s/values that code depends on
(e.g. `<option value="Terrasse">` used by JS lookups — translate the visible text, keep the value
unless you also update the JS consistently), `@section` names, partial names, model types.

For **partials** (`_Something.cshtml`) and **shared layout files** prefer translating **in place**
in the single file, so there is one file to maintain:
`@{ var isEn = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en"; }`
then `@(isEn ? "English" : "Deutsch")`. Many partials already use `@SharedLocalizer["key"]` (resx in
`EndReinigung/Resources/`) — that's fine, leave it. Only the translator assigned "home + shared" may
edit the `.resx` files. The German output of a partial must stay byte-for-byte the same.

Do **not** modify the German `.cshtml` files of pages (except: none). Do not edit `HomeController.cs`,
`Program.cs`, `LocalizedRoutes.cs`, `_Layout.cshtml`, `_Navigation.cshtml` unless your assignment says so.

**Do not run `dotnet build`** — other translators are working at the same time and parallel builds
lock each other's files. Be careful with Razor syntax instead (see below); the coordinator builds
and sends back compile errors.

## Razor pitfalls

- `@` in text/JSON-LD must be `@@` (e.g. `"@@context"`), email addresses in plain markup are fine.
- Apostrophes inside single-quoted JS strings: escape them (`'We\'ll call you'`) or use double quotes.
- Apostrophes/quotes inside C# string literals: `"Zurich's"` is fine; a `"` needs `\"`.
- Inside `@{ }` blocks, text must be in C# strings. `<text>` tags for mixed content.
- Keep `@section Head { ... }` / `@section Scripts { ... }` exactly where they were.

## Language and terminology

- Audience: expats and international residents in Zurich. British-neutral English, clear and natural
  (not word-for-word). Keep the persuasive tone, keep it concise. Use "Zurich" in running text and
  slugs-like phrases; keep proper names with umlauts where they are names of places
  (`Zürich HB`, `Küsnacht`, `Bezirk` → "district of Meilen" / "Meilen district").
- Keep amounts as `CHF 550` (or `CHF 1'289` style where the German uses the Swiss apostrophe).
- SEO: titles ≤ ~60 chars, descriptions ≤ ~155 chars, include "Zurich" + the service keyword
  (e.g. "End-of-Lease Cleaning Zurich", "Pressure Washing Zurich").

Glossary (use consistently — matches what the site already uses):

| German | English |
| --- | --- |
| Endreinigung | end-of-lease cleaning |
| Umzugsreinigung | move-out cleaning |
| Wohnungsabgabe / Wohnungsübergabe / Übergabe | apartment handover / handover |
| Abnahme (bei der Übergabe) | handover inspection |
| Abnahmegarantie / 100% Abnahmegarantie | handover guarantee / 100% handover guarantee |
| persönliche Anwesenheit/Begleitung bei der Übergabe | we attend the handover in person |
| Fixpreis / Festpreis / Pauschalpreis | fixed price |
| Offerte / Foto-Offerte | quote / photo quote |
| unverbindlich | no-obligation |
| Verwaltung / Hausverwaltung / Liegenschaftsverwaltung | property management / letting agency |
| Vermieter / Mieter | landlord / tenant |
| Kaution / Mietkaution | (rental) deposit |
| Abgabeprotokoll / Übergabeprotokoll | handover report |
| Hauswart | caretaker |
| Zimmer (1.5-Zimmer-Wohnung) | rooms (1.5-room apartment) — keep Swiss room counts |
| Grundreinigung | deep cleaning |
| Fensterreinigung / Storen | window cleaning / blinds (shutters) |
| Polsterreinigung | upholstery cleaning |
| Teppichreinigung / Matratzenreinigung | carpet cleaning / mattress cleaning |
| Hochdruckreinigung | pressure washing |
| Baureinigung / Bauendreinigung / Bauschlussreinigung | construction cleaning / post-construction final cleaning |
| Büroreinigung / Praxisreinigung / Gewerbereinigung / Gebäudereinigung | office cleaning / medical practice cleaning / commercial cleaning / building cleaning |
| Frühlingsputz | spring cleaning |
| Spezialreinigung | specialist cleaning |
| Tapeten entfernen | wallpaper removal |
| Reinigungsfirma | cleaning company |
| Ratgeber | guide |
| Standorte / Einsatzgebiete | locations / service area |
| Bezirk / Gemeinde | district / municipality |
| Anfahrt | travel / call-out |
| Imprägnierung | sealing (protective impregnation) |
| Versichert / Haftpflicht | insured / liability insurance |
| Rechnung / TWINT / Bar | invoice / TWINT / cash |
| inkl. MwSt. | incl. VAT |

Brand names stay: "Zürich Endreinigung" / "Endreinigung Zürich" (company name), "TWINT", "Google".

## Report back

List the files you created/changed, anything you could not translate or were unsure about
(e.g. legal wording), and any German text you deliberately left (proper names).
