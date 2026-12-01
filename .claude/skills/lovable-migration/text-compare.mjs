#!/usr/bin/env node
// Compares the visible German text of our pages with Lovable's rendered pages.
//
// Lovable is the source of truth for German text and design (user rule, 2026-12-01). The
// per-commit diff of a migration never shows drift that already existed, so check the rendered result.
//
// Prerequisites:
//   1. Lovable's current code on :8089. Vite must run from INSIDE rich-lease-shine, or Tailwind
//      fails ("border-border class does not exist") and every page renders empty:
//        cd rich-lease-shine && npx vite --port 8089 --strictPort --host 127.0.0.1
//   2. Our site, e.g. `dotnet watch` on :5031.
//
// Usage (from the repo root):
//   node .claude/skills/lovable-migration/text-compare.mjs                  # all German sitemap URLs
//   node .claude/skills/lovable-migration/text-compare.mjs /faq /standorte  # selected pages
// Options via env: OURS=http://localhost:5031  LOVABLE=http://127.0.0.1:8089  REPORT=<file>
//
// Output per page: "- LOVABLE" = text Lovable shows that we don't, "+ OURS" = text only we show.
// "+ OURS (in Lovable source)" means the text exists in Lovable's code but was not rendered,
// usually a collapsed accordion (FAQ answers) or a dialog — normally not a real difference.
import { execFile } from "node:child_process";
import fs from "node:fs";
import os from "node:os";
import path from "node:path";

const ROOT = process.cwd();
const OURS = process.env.OURS ?? "http://localhost:5031";
const LOVABLE = process.env.LOVABLE ?? "http://127.0.0.1:8089";
const REPORT = process.env.REPORT;
const CHROME = ["C:/Program Files/Google/Chrome/Application/chrome.exe", "C:/Program Files (x86)/Google/Chrome/Application/chrome.exe",
  "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome", "/usr/bin/google-chrome"].find((p) => fs.existsSync(p));

let paths = process.argv.slice(2);
if (!paths.length) {
  const xml = fs.readFileSync(path.join(ROOT, "EndReinigung/wwwroot/sitemap.xml"), "utf8");
  paths = [...xml.matchAll(/<loc>https:\/\/zurich-endreinigung\.ch([^<]*)<\/loc>/g)]
    .map((m) => m[1] || "/").filter((p) => !/^\/en(\/|$)/.test(p));
}

// All Lovable source text, to tell "collapsed in Lovable" from "only ours".
const srcText = (() => {
  let all = "";
  const walk = (d) => { for (const f of fs.readdirSync(d, { withFileTypes: true })) {
    const p = path.join(d, f.name);
    if (f.isDirectory()) walk(p); else if (/\.(tsx?|json)$/.test(f.name)) all += fs.readFileSync(p, "utf8") + "\n";
  } };
  walk(path.join(ROOT, "rich-lease-shine/src"));
  return all.replace(/\s+/g, " ");
})();

const render = (url) => new Promise((res) => {
  // Fresh profile per page: Lovable keeps the language in localStorage.
  const prof = fs.mkdtempSync(path.join(os.tmpdir(), "lv-"));
  execFile(CHROME, ["--headless=new", "--disable-gpu", "--no-first-run", "--lang=de-CH", `--user-data-dir=${prof}`,
    "--virtual-time-budget=20000", "--dump-dom", url], { maxBuffer: 64 << 20, timeout: 120000 },
    (e, out) => { fs.rm(prof, { recursive: true, force: true }, () => {}); res(e ? "" : out); });
});
const decode = (s) => s.replace(/&#x([0-9a-f]+);/gi, (_, h) => String.fromCodePoint(parseInt(h, 16)))
  .replace(/&#(\d+);/g, (_, d) => String.fromCodePoint(+d)).replace(/&nbsp;/g, " ").replace(/&amp;/g, "&")
  .replace(/&lt;/g, "<").replace(/&gt;/g, ">").replace(/&quot;/g, '"').replace(/&#39;|&apos;/g, "'");
// Visible text of <body> without nav, footer, scripts, styles, svgs and the cookie banner.
function lines(html) {
  let b = html.slice(Math.max(0, html.indexOf("<body")));
  b = b.replace(/<(script|style|svg|noscript|template)[\s\S]*?<\/\1>/gi, " ").replace(/<!--[\s\S]*?-->/g, " ");
  b = b.replace(/<nav[\s\S]*?<\/nav>/gi, " ").replace(/<footer[\s\S]*?<\/footer>/gi, " ");
  return decode(b.replace(/<(br|\/p|\/h\d|\/li|\/div|\/span|\/a|\/button|\/td|\/th|\/summary|\/label|\/option|\/dt|\/dd)[^>]*>/gi, "\n").replace(/<[^>]+>/g, " "))
    .split("\n").map((l) => l.replace(/\s+/g, " ").replace(/\s+([.,:;!?])/g, "$1").trim())
    .filter((l) => l.length > 1 && !/cookie|Datenschutzerklärung lesen|Alle akzeptieren|Einstellungen verwalten|^Ablehnen$/i.test(l));
}
const strip = (s) => s.replace(/<[^>]+>/g, "").replace(/\s+/g, " ");

const out = [];
const log = (s = "") => { out.push(s); console.log(s); };
let totalL = 0, totalO = 0;
for (const p of paths) {
  const [lovHtml, ourRes] = await Promise.all([render(LOVABLE + p), fetch(OURS + p).catch(() => null)]);
  const lov = lines(lovHtml), ours = ourRes?.ok ? lines(await ourRes.text()) : [];
  if (!lov.length || !ours.length) { log(`== ${p}  !! could not render (${lov.length ? "" : "Lovable "}${ours.length ? "" : "ours"})`); continue; }
  const setL = new Set(lov), setO = new Set(ours);
  const onlyL = [...new Set(lov.filter((l) => !setO.has(l)))];
  const onlyO = [...new Set(ours.filter((l) => !setL.has(l)))].map((l) => (srcText.includes(strip(l)) ? `(in Lovable source) ${l}` : l));
  const realO = onlyO.filter((l) => !l.startsWith("(in Lovable source)"));
  totalL += onlyL.length; totalO += realO.length;
  log(`== ${p}  Lovable-only: ${onlyL.length}  ours-only: ${realO.length}  (+${onlyO.length - realO.length} collapsed in Lovable)`);
  for (const l of onlyL) log("   - LOVABLE  " + l.slice(0, 220));
  for (const l of onlyO) log("   + OURS     " + l.slice(0, 220));
}
log(`\nTOTAL  Lovable-only lines: ${totalL}  ours-only lines: ${totalO}  pages: ${paths.length}`);
if (REPORT) fs.writeFileSync(REPORT, out.join("\n") + "\n");
