// Adds English twins + hreflang alternates to wwwroot/sitemap.xml, using the URL map in
// Models/LocalizedRoutes.cs (parsed, so there is one source of truth) and the ratgeber enSlugs.
// Idempotent: existing /en entries and xhtml:link lines are dropped and regenerated.
import fs from "node:fs";
const ROOT = process.argv[2] + "/EndReinigung";
const SITE = "https://zurich-endreinigung.ch";
const cs = fs.readFileSync(ROOT + "/Models/LocalizedRoutes.cs", "utf8");
const section = (name) => cs.slice(cs.indexOf(name), cs.indexOf("};", cs.indexOf(name)));
const pairs = (txt) => [...txt.matchAll(/\("([^"]+)",\s*"([^"]+)"\)/g)].map((m) => [m[1], m[2]]);
const pages = new Map(pairs(section("Pages =")));
const prefixes = pairs(section("Prefixes ="));
const data = JSON.parse(fs.readFileSync(ROOT + "/App_Data/ratgeber-articles.json", "utf8"));
const articles = Array.isArray(data) ? data : data.articles;

const toEn = (p) => {
  p = p.length > 1 ? p.replace(/\/$/, "") : p;
  if (pages.has(p)) return pages.get(p);
  for (const [de, en] of prefixes) if (p.startsWith(de) && p.length > de.length) return en + p.slice(de.length);
  if (p.startsWith("/ratgeber/")) {
    const a = articles.find((x) => x.slug === p.slice(10));
    if (a?.enSlug) return "/en/guide/" + a.enSlug;
  }
  return null;
};

const file = ROOT + "/wwwroot/sitemap.xml";
let xml = fs.readFileSync(file, "utf8");
const eol = xml.includes("\r\n") ? "\r\n" : "\n";
let added = 0, missing = [];
xml = xml.replace(/[ \t]*<url>[\s\S]*?<\/url>[ \t]*(\r?\n)?/g, (block) => {
  const loc = block.match(/<loc>([^<]+)<\/loc>/)[1];
  const path = loc.replace(SITE, "") || "/";
  if (path === "/en" || path.startsWith("/en/")) return ""; // regenerated from the German twin
  const clean = block.replace(/[ \t]*<xhtml:link[^>]*\/>\r?\n/g, "");
  const en = toEn(path);
  if (!en) { missing.push(path); return clean; }
  const alt = [
    `    <xhtml:link rel="alternate" hreflang="de-CH" href="${SITE}${path}" />`,
    `    <xhtml:link rel="alternate" hreflang="en" href="${SITE}${en}" />`,
    `    <xhtml:link rel="alternate" hreflang="x-default" href="${SITE}${path}" />`,
  ].join(eol) + eol;
  const de = clean.replace(/([ \t]*<\/url>)/, alt + "$1");
  const enBlock = de.replace(`<loc>${loc}</loc>`, `<loc>${SITE}${en}</loc>`);
  added++;
  return de + enBlock;
});
fs.writeFileSync(file, xml);
console.log(`English twins: ${added}; German URLs without English version: ${missing.join(", ") || "none"}`);
