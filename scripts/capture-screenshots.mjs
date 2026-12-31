// =============================================================================
// Purpose: capture REAL screenshots of the built Czernova ERP web console
// (apps/web/dist, or a running dev server via --url) with headless Chromium
// over the DevTools protocol. No generated imagery: every PNG is a direct
// browser capture of the running app, which must label its data as demo /
// simulated on-screen (capture fails if the label is missing, unless
// --allow-unlabelled is passed). Each view is saved twice into
// docs/screenshots/: <slug>.png (full fidelity) and <slug>.svg (a text
// wrapper embedding a JPEG of the same frame, so screenshots survive
// text-only GitHub pushes). A manifest.json records route/title/label proof.
//
// Tooling note: no Playwright/Puppeteer package is installed in this
// environment; this adapts the proven Northstar pattern — system /
// Playwright-cache Chromium driven over raw CDP with Node's built-in
// WebSocket and fetch. Zero npm dependencies.
//
// Usage:  cd apps/web && npm run build && cd ../..
//         node scripts/capture-screenshots.mjs
//         node scripts/capture-screenshots.mjs --url http://localhost:5173
//         node scripts/capture-screenshots.mjs --only dashboard,mrp,oee
//         node scripts/capture-screenshots.mjs --list | --dry-run | --help
// Env:    CHROME_PATH=/path/to/chrome  (optional override)
//         CAPTURE_INIT_JS="..."        (optional JS run before each capture,
//                                       e.g. mark onboarding complete)
// Output: docs/screenshots/<slug>.png + <slug>.svg + manifest.json
//         (desktop 1680x1050 @1x by default; --width/--height override)
// Next:   python3 scripts/build-demo-assets.py
// =============================================================================

// -----------------------------------------------------------------------------
// Imports
// -----------------------------------------------------------------------------
import { spawn } from "node:child_process"; // launch headless Chromium
import { createHash } from "node:crypto"; // manifest checksums
import { createServer } from "node:http"; // static server for apps/web/dist
import { existsSync, globSync, mkdirSync, readFileSync, writeFileSync } from "node:fs"; // fs access
import { extname, join, resolve } from "node:path"; // path helpers
import { fileURLToPath } from "node:url"; // locate repo root from this file

// -----------------------------------------------------------------------------
// Constants
// -----------------------------------------------------------------------------
const REPO_ROOT = resolve(fileURLToPath(new URL("..", import.meta.url))); // repo root
const DEFAULT_DIST_DIR = join(REPO_ROOT, "apps/web/dist"); // built frontend
const DEFAULT_OUT_DIR = join(REPO_ROOT, "docs/screenshots"); // capture destination
const DEBUG_PORT = 9334; // Chromium remote-debugging port (localhost only)
const DEFAULT_VIEWPORT = { width: 1680, height: 1050, deviceScaleFactor: 1, mobile: false }; // desktop console
const RENDER_WAIT_MS = 900; // settle time for charts/animations per view
const LOAD_TIMEOUT_MS = 25000; // hard cap waiting for a view to render
const MIN_BODY_TEXT = 300; // a dense ERP view renders far more than this
const JPEG_QUALITY = 78; // quality of the JPEG embedded in the SVG wrapper
const DEMO_LABEL_PATTERN = /demo|simulated/i; // honesty label required on-screen
const LOADING_PATTERN = /loading(…|\.\.\.)?\s*$/im; // lone loading placeholder line
const FIXED_TIMEZONE = "America/New_York"; // deterministic dates in captures
const FIXED_LOCALE = "en-US"; // deterministic number/date formatting

// Views to capture: file slug, hash-route candidates (first that renders the
// expected keyword wins), and keywords proving the right view rendered.
// Route names follow CONTRACT.md frontend views; nested aliases cover
// shopfloor/oee and quality/spc style routers. If the router differs, edit
// this table only — everything else is route-agnostic.
const SCREENS = [
  { slug: "dashboard", hashes: ["#/dashboard", "#/"], keywords: ["dashboard", "kpi", "oee"] },
  { slug: "inventory", hashes: ["#/inventory"], keywords: ["inventory", "on hand", "sku"] },
  { slug: "bom", hashes: ["#/bom", "#/boms"], keywords: ["bill of materials", "bom"] },
  { slug: "mrp", hashes: ["#/mrp"], keywords: ["mrp", "planned order", "shortage"] },
  { slug: "schedule", hashes: ["#/schedule"], keywords: ["schedule", "gantt", "work center"] },
  { slug: "shopfloor", hashes: ["#/shopfloor"], keywords: ["shop floor", "shopfloor", "work order"] },
  { slug: "oee", hashes: ["#/oee", "#/shopfloor/oee"], keywords: ["oee", "availability", "performance"] },
  { slug: "quality", hashes: ["#/quality"], keywords: ["quality", "inspection", "ncr"] },
  { slug: "spc", hashes: ["#/spc", "#/quality/spc"], keywords: ["spc", "control chart", "cpk"] },
  { slug: "purchasing", hashes: ["#/purchasing"], keywords: ["purchasing", "purchase order", "supplier"] },
  { slug: "sales-orders", hashes: ["#/sales-orders"], keywords: ["sales order", "customer"] },
  { slug: "warehouse", hashes: ["#/warehouse"], keywords: ["warehouse", "pick", "pack"] },
  { slug: "finance", hashes: ["#/finance"], keywords: ["finance", "general ledger", "accounts"] },
  { slug: "employees", hashes: ["#/employees"], keywords: ["employee", "department", "shift"] },
  { slug: "maintenance", hashes: ["#/maintenance"], keywords: ["maintenance", "asset", "work request"] },
  { slug: "engineering", hashes: ["#/engineering"], keywords: ["engineering", "ecr", "eco"] },
  { slug: "crm", hashes: ["#/crm"], keywords: ["crm", "lead", "opportunit"] },
  { slug: "reports", hashes: ["#/reports"], keywords: ["report"] },
  { slug: "admin", hashes: ["#/admin"], keywords: ["admin", "users", "roles", "audit"] },
];
const MIME_TYPES = { ".html": "text/html", ".js": "text/javascript", ".css": "text/css", ".svg": "image/svg+xml", ".png": "image/png", ".jpg": "image/jpeg", ".ico": "image/x-icon", ".json": "application/json", ".woff2": "font/woff2" };

// -----------------------------------------------------------------------------
// Types / Interfaces (CLI options shape)
// -----------------------------------------------------------------------------
// parseArgs returns: { help, list, dryRun, url, distDir, outDir, only:Set|null,
//   width, height, allowUnlabelled, keepGoing }

// -----------------------------------------------------------------------------
// Core Logic: CLI parsing
// -----------------------------------------------------------------------------
function parseArgs(argv) {
  const options = { // defaults; flags below override
    help: false, list: false, dryRun: false, url: null,
    distDir: DEFAULT_DIST_DIR, outDir: DEFAULT_OUT_DIR, only: null,
    width: DEFAULT_VIEWPORT.width, height: DEFAULT_VIEWPORT.height,
    allowUnlabelled: false, keepGoing: false,
  };
  for (let i = 0; i < argv.length; i++) { // walk argv once
    const arg = argv[i]; // current flag
    const next = () => { // value-taking flags consume the next token
      if (i + 1 >= argv.length) throw new Error(`${arg} needs a value`);
      return argv[++i];
    };
    if (arg === "--help" || arg === "-h") options.help = true;
    else if (arg === "--list") options.list = true;
    else if (arg === "--dry-run") options.dryRun = true;
    else if (arg === "--url") options.url = next().replace(/\/$/, ""); // strip trailing slash
    else if (arg === "--dist") options.distDir = resolve(next());
    else if (arg === "--out") options.outDir = resolve(next());
    else if (arg === "--only") options.only = new Set(next().split(",").map((s) => s.trim()).filter(Boolean));
    else if (arg === "--width") options.width = Number(next());
    else if (arg === "--height") options.height = Number(next());
    else if (arg === "--allow-unlabelled") options.allowUnlabelled = true;
    else if (arg === "--keep-going") options.keepGoing = true; // record failures, continue
    else throw new Error(`Unknown flag: ${arg} (see --help)`);
  }
  if (!(options.width > 0) || !(options.height > 0)) throw new Error("--width/--height must be positive numbers");
  if (options.only) { // validate slugs up front so typos fail fast
    const known = new Set(SCREENS.map((s) => s.slug));
    const unknown = [...options.only].filter((slug) => !known.has(slug));
    if (unknown.length) throw new Error(`Unknown slug(s): ${unknown.join(", ")} (see --list)`);
  }
  return options;
}

function printHelp() {
  console.log(`capture-screenshots.mjs — real headless captures of the built web console

Usage:
  node scripts/capture-screenshots.mjs [flags]

Flags:
  --url <base>        Capture a running server (e.g. http://localhost:5173)
                      instead of serving apps/web/dist statically.
  --dist <dir>        Built frontend dir (default apps/web/dist).
  --out <dir>         Output dir (default docs/screenshots).
  --only a,b,c        Capture only these slugs (see --list).
  --width/--height N  Viewport size (default 1680x1050).
  --allow-unlabelled  Do not fail when no demo/simulated label is visible.
  --keep-going        Continue past a failed view; exit non-zero at the end.
  --list              Print the view/route table and exit.
  --dry-run           Print the plan + environment checks; capture nothing.
  --help              This text.

Env: CHROME_PATH overrides Chromium discovery.
     CAPTURE_INIT_JS runs in-page before each capture (e.g. onboarding flags).`);
}

// -----------------------------------------------------------------------------
// Core Logic: Chromium discovery + static server
// -----------------------------------------------------------------------------
// Find a Chromium binary: explicit env first, then Playwright's cache, then PATH names.
function findChrome() {
  if (process.env.CHROME_PATH && existsSync(process.env.CHROME_PATH)) return process.env.CHROME_PATH;
  const home = process.env.HOME ?? "";
  const candidates = [
    ...globSync(join(home, ".cache/ms-playwright/chromium-*/chrome-linux64/chrome")),
    ...globSync(join(home, ".cache/ms-playwright/chromium_headless_shell-*/chrome-headless-shell-linux64/chrome-headless-shell")),
    "/usr/bin/chromium", "/usr/bin/chromium-browser", "/usr/bin/google-chrome", "/opt/meta-chromium/chrome",
  ];
  const found = candidates.find((p) => existsSync(p));
  if (!found) throw new Error("No Chromium found; set CHROME_PATH to a chrome/chromium binary.");
  return found;
}

// Serve the built frontend on an ephemeral localhost port; SPA fallback.
function serveDist(distDir) {
  const server = createServer((req, res) => {
    const urlPath = decodeURIComponent(new URL(req.url, "http://localhost").pathname);
    const filePath = join(distDir, urlPath === "/" ? "index.html" : urlPath);
    const target = existsSync(filePath) && extname(filePath) ? filePath : join(distDir, "index.html");
    res.writeHead(200, { "Content-Type": MIME_TYPES[extname(target)] ?? "application/octet-stream" });
    res.end(readFileSync(target));
  });
  return new Promise((resolveServer) =>
    server.listen(0, "127.0.0.1", () => resolveServer({ server, port: server.address().port })));
}

// -----------------------------------------------------------------------------
// Core Logic: minimal CDP client (Node built-in WebSocket, no dependencies)
// -----------------------------------------------------------------------------
const sleep = (ms) => new Promise((r) => setTimeout(r, ms)); // promise delay

async function connectCdp() {
  let targets = null; // poll until Chromium's debug endpoint answers
  for (let attempt = 0; attempt < 50 && !targets; attempt++) {
    try { targets = await (await fetch(`http://127.0.0.1:${DEBUG_PORT}/json/list`)).json(); }
    catch { await sleep(200); }
  }
  const page = targets?.find((t) => t.type === "page");
  if (!page) throw new Error("Chromium debugging target never appeared.");
  const socket = new WebSocket(page.webSocketDebuggerUrl);
  await new Promise((resolveOpen, rejectOpen) => { socket.onopen = resolveOpen; socket.onerror = rejectOpen; });
  let nextId = 1; // CDP message id counter
  const pending = new Map(); // id -> resolver for in-flight calls
  let inflight = 0; // network requests currently in flight (for idle waits)
  socket.onmessage = (event) => {
    const message = JSON.parse(event.data);
    if (message.method === "Network.requestWillBeSent") inflight++;
    else if (message.method === "Network.loadingFinished" || message.method === "Network.loadingFailed") {
      inflight = Math.max(0, inflight - 1);
    } else if (message.id && pending.has(message.id)) {
      pending.get(message.id)(message);
      pending.delete(message.id);
    }
  };
  const send = (method, params = {}) => new Promise((resolveSend) => {
    const id = nextId++;
    pending.set(id, resolveSend);
    socket.send(JSON.stringify({ id, method, params }));
  });
  return { socket, send, inflight: () => inflight };
}

// Evaluate an expression in the page and return its value.
async function evaluate(send, expression) {
  const reply = await send("Runtime.evaluate", { expression, returnByValue: true, awaitPromise: true });
  if (reply.result?.exceptionDetails) {
    const detail = reply.result.exceptionDetails.exception?.description ?? expression;
    throw new Error(`evaluate failed: ${detail}`);
  }
  return reply.result?.result?.value;
}

// -----------------------------------------------------------------------------
// Core Logic: deterministic rendering + robust waits
// -----------------------------------------------------------------------------
// Freeze motion and pin locale/timezone so repeat captures are identical.
async function applyDeterminism(send, options) {
  await send("Emulation.setDeviceMetricsOverride", {
    width: options.width, height: options.height,
    deviceScaleFactor: DEFAULT_VIEWPORT.deviceScaleFactor, mobile: false,
  });
  await send("Emulation.setTimezoneOverride", { timezoneId: FIXED_TIMEZONE });
  await send("Emulation.setLocaleOverride", { locale: FIXED_LOCALE }).catch(() => {}); // older builds may lack it
  await send("Emulation.setEmulatedMedia", {
    features: [{ name: "prefers-reduced-motion", value: "reduce" }],
  });
  // Kill CSS animations/transitions and smooth scrolling on every document.
  await send("Page.addScriptToEvaluateOnNewDocument", {
    source: `document.addEventListener("DOMContentLoaded", () => {
      const style = document.createElement("style");
      style.textContent = "*,*::before,*::after{animation:none!important;transition:none!important;scroll-behavior:auto!important}";
      document.head.appendChild(style);
    });`,
  });
}

// Wait until the app rendered real content for the expected view: document
// complete, network idle, fonts ready, enough text, a view keyword present,
// and no lone loading placeholder. Returns the observed page state.
async function waitForRender(send, cdp, screen) {
  const started = Date.now();
  let lastState = null;
  while (Date.now() - started < LOAD_TIMEOUT_MS) {
    const state = await evaluate(send, `({
      ready: document.readyState,
      text: document.body?.innerText ?? "",
      title: document.title,
      fontsReady: document.fonts ? document.fonts.status === "loaded" : true,
    })`);
    lastState = state;
    const lower = state.text.toLowerCase();
    const keywordHit = screen.keywords.some((k) => lower.includes(k));
    if (state.ready === "complete" && state.fontsReady && cdp.inflight() === 0
        && state.text.length > MIN_BODY_TEXT && keywordHit
        && !LOADING_PATTERN.test(state.text)) {
      await sleep(RENDER_WAIT_MS); // let charts settle after last paint
      return state;
    }
    await sleep(250);
  }
  const seen = lastState ? `title="${lastState.title}" text=${lastState.text.length} chars` : "no state";
  throw new Error(`did not render (keywords: ${screen.keywords.join("|")}; ${seen})`);
}

// -----------------------------------------------------------------------------
// Core Logic: capture one view (PNG + SVG wrapper), trying route candidates
// -----------------------------------------------------------------------------
function svgWrapper(slug, jpegBase64, width, height) {
  // Self-contained text SVG embedding a JPEG of the real capture, so the
  // screenshot renders on GitHub even after a text-only push.
  const title = `Czernova ERP ${slug} — real app capture, demo data (fictional)`;
  return `<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="${height}" ` +
    `viewBox="0 0 ${width} ${height}" role="img"><title>${title}</title>` +
    `<image width="${width}" height="${height}" href="data:image/jpeg;base64,${jpegBase64}"/></svg>\n`;
}

async function captureScreen(send, cdp, baseUrl, screen, options) {
  let lastError = null; // remember why each route candidate failed
  for (const hash of screen.hashes) {
    try {
      await send("Page.navigate", { url: `${baseUrl}/${hash}` });
      if (process.env.CAPTURE_INIT_JS) { // e.g. mark onboarding complete
        await sleep(300); // let the app boot before touching its storage
        await evaluate(send, process.env.CAPTURE_INIT_JS);
        await send("Page.reload", { ignoreCache: true });
      }
      const state = await waitForRender(send, cdp, screen);
      const labelled = DEMO_LABEL_PATTERN.test(state.text); // honesty check
      if (!labelled && !options.allowUnlabelled) {
        throw new Error("no demo/simulated labelling visible (fix UI label or pass --allow-unlabelled)");
      }
      // Same frozen frame twice: PNG for fidelity, JPEG for the SVG wrapper.
      const png = await send("Page.captureScreenshot", { format: "png", captureBeyondViewport: false });
      const jpeg = await send("Page.captureScreenshot", { format: "jpeg", quality: JPEG_QUALITY, captureBeyondViewport: false });
      const pngBuffer = Buffer.from(png.result.data, "base64");
      const svgText = svgWrapper(screen.slug, jpeg.result.data, options.width, options.height);
      writeFileSync(join(options.outDir, `${screen.slug}.png`), pngBuffer);
      writeFileSync(join(options.outDir, `${screen.slug}.svg`), svgText);
      console.log(`${screen.slug}.png  route=${hash}  title="${state.title}"  ` +
        `demo-label:${labelled ? "yes" : "MISSING"}  png=${Math.round(pngBuffer.length / 1024)}KB svg=${Math.round(svgText.length / 1024)}KB`);
      return { // manifest entry proves what was captured, from where
        slug: screen.slug, route: hash, title: state.title, demoLabel: labelled,
        width: options.width, height: options.height,
        pngBytes: pngBuffer.length, svgBytes: svgText.length,
        pngSha256: createHash("sha256").update(pngBuffer).digest("hex"),
      };
    } catch (error) {
      lastError = error; // try the next hash candidate for this view
    }
  }
  throw new Error(`${screen.slug}: all routes failed (${screen.hashes.join(", ")}): ${lastError?.message}`);
}

// -----------------------------------------------------------------------------
// Exports / entry point
// -----------------------------------------------------------------------------
async function main() {
  const options = parseArgs(process.argv.slice(2));
  if (options.help) { printHelp(); return; }
  const screens = options.only ? SCREENS.filter((s) => options.only.has(s.slug)) : SCREENS;
  if (options.list) {
    for (const s of SCREENS) console.log(`${s.slug.padEnd(14)} ${s.hashes.join("  |  ")}  keywords: ${s.keywords.join(", ")}`);
    return;
  }
  // Environment checks shared by --dry-run and real runs.
  const chromePath = findChrome(); // throws with guidance if absent
  const distReady = existsSync(join(options.distDir, "index.html"));
  if (!options.url && !distReady && !options.dryRun) {
    throw new Error(`${options.distDir}/index.html missing; build the frontend first ` +
      `(cd apps/web && npm run build) or pass --url http://localhost:5173 for a dev server.`);
  }
  if (options.dryRun) {
    console.log("DRY RUN — nothing captured.");
    console.log(`chromium : ${chromePath}`);
    console.log(`source   : ${options.url ?? `${options.distDir} (${distReady ? "built" : "NOT BUILT YET"})`}`);
    console.log(`output   : ${options.outDir}  viewport ${options.width}x${options.height}`);
    console.log(`views    : ${screens.length} (${screens.map((s) => s.slug).join(", ")})`);
    console.log("per view : <slug>.png + <slug>.svg (JPEG-embedded wrapper), plus manifest.json");
    return;
  }

  mkdirSync(options.outDir, { recursive: true });
  let server = null; // static server handle when serving dist ourselves
  let baseUrl = options.url;
  if (!baseUrl) {
    const served = await serveDist(options.distDir);
    server = served.server;
    baseUrl = `http://127.0.0.1:${served.port}`;
  }
  const chrome = spawn(chromePath, [
    "--headless=new", "--disable-gpu", "--no-sandbox", "--hide-scrollbars",
    "--force-color-profile=srgb", // deterministic colour rendering
    `--window-size=${options.width},${options.height}`,
    `--remote-debugging-port=${DEBUG_PORT}`, "--remote-debugging-address=127.0.0.1",
    "--user-data-dir=/tmp/czernova-erp-capture-profile", "about:blank",
  ], { stdio: "ignore" });
  const manifest = []; // one entry per successful capture
  const failures = []; // collected when --keep-going is set
  try {
    const cdp = await connectCdp();
    const { socket, send } = cdp;
    await send("Page.enable");
    await send("Runtime.enable");
    await send("Network.enable"); // enables the in-flight counter for idle waits
    await applyDeterminism(send, options);
    for (const screen of screens) {
      try {
        manifest.push(await captureScreen(send, cdp, baseUrl, screen, options));
      } catch (error) {
        if (!options.keepGoing) throw error; // fail fast by default
        failures.push(error.message);
        console.error(`FAILED ${error.message}`);
      }
    }
    socket.close();
  } finally {
    chrome.kill();
    if (server) server.close();
  }
  // Manifest is written even on partial (--keep-going) success.
  writeFileSync(join(options.outDir, "manifest.json"),
    JSON.stringify({ viewport: { width: options.width, height: options.height }, captures: manifest }, null, 2) + "\n");
  console.log(`Done: ${manifest.length}/${screens.length} views -> ${options.outDir}`);
  if (failures.length) {
    console.error(`${failures.length} view(s) failed; see above.`);
    process.exit(1);
  }
  console.log("Next: python3 scripts/build-demo-assets.py");
}

main().catch((error) => { console.error(error.message ?? error); process.exit(1); });
