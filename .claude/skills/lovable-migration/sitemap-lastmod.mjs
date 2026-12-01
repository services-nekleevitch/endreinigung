// Sets <lastmod> in wwwroot/sitemap.xml: Ratgeber articles (DE /ratgeber/<slug> and EN /en/guide/<enSlug>)
// get the article's dateModified from App_Data/ratgeber-articles.json; every other URL gets the given date.
import fs from "node:fs";
const [root, today] = process.argv.slice(2);
const file = root + "/EndReinigung/wwwroot/sitemap.xml";
const data = JSON.parse(fs.readFileSync(root + "/EndReinigung/App_Data/ratgeber-articles.json", "utf8"));
const articles = Array.isArray(data) ? data : data.articles;
const byPath = {};
for (const a of articles) {
  const d = (a.dateModified || a.datePublished || "").slice(0, 10);
  if (!d) continue;
  byPath[`/ratgeber/${a.slug}`] = d;
  if (a.enSlug) byPath[`/en/guide/${a.enSlug}`] = d;
}
let xml = fs.readFileSync(file, "utf8");
const counts = {};
xml = xml.replace(/(<url>[\s\S]*?<loc>https:\/\/zurich-endreinigung\.ch([^<]*)<\/loc>[\s\S]*?<lastmod>)([^<]*)(<\/lastmod>)/g,
  (_, pre, path, _old, post) => {
    const d = byPath[path || "/"] ?? today;
    counts[d] = (counts[d] ?? 0) + 1;
    return pre + d + post;
  });
fs.writeFileSync(file, xml);
console.log(counts);
