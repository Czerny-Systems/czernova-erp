# Czernova ERP — demo & infra scripts

Tooling for screenshots, demo assets, README metrics, and the branding
guard. No npm dependencies: the capture script drives headless Chromium
over the DevTools protocol with Node's built-in WebSocket (no
Playwright/Puppeteer package is installed in this environment; Chromium is
found via `CHROME_PATH`, the Playwright browser cache, or PATH). Python
scripts need Pillow; the MP4 step needs `ffmpeg`.

All demo imagery is real captures of the running app, labelled demo /
fictional (demo company: Apex Fabrication Works). Nothing is generated
app imagery.

## Integration sequence (run from repo root, after frontend build)

```bash
cd apps/web && npm run build && cd ../..
node scripts/capture-screenshots.mjs        # 19 desktop views, 1680x1050
python3 scripts/build-demo-assets.py        # hero + animated SVG + MP4
python3 scripts/measure.py                  # README metrics table
python3 scripts/verify-branding.py          # must exit 0 before publish
```

Captures work with the API offline (the console's honest demo-data
fallback) or against a running backend. To capture a dev server instead
of the static build: `node scripts/capture-screenshots.mjs --url http://localhost:5173`.

## Scripts

| Script | Purpose | Key flags |
|---|---|---|
| `capture-screenshots.mjs` | Headless capture of dashboard, inventory, bom, mrp, schedule, shopfloor, oee, quality, spc, purchasing, sales-orders, warehouse, finance, employees, maintenance, engineering, crm, reports, admin via hash routes. Saves `docs/screenshots/<slug>.png` + `<slug>.svg` (JPEG-embedded text wrapper for text-only GitHub pushes) + `manifest.json`. Fails if a view renders without demo/simulated labelling. | `--list`, `--dry-run`, `--only a,b`, `--url`, `--dist`, `--out`, `--width/--height`, `--keep-going`, `--allow-unlabelled` |
| `build-demo-assets.py` | Hero composite (dashboard in a desktop browser-frame mockup on a black aurora backdrop, PIL) as `docs/screenshots/hero.png` + `hero.svg`; animated module tour `docs/demo/demo.svg` (README-inline, CSS cycle, captions); 16:9 `docs/demo/demo.mp4` (1920x1080, caption bars, ffmpeg); refreshes SVG wrappers. | `--check`, `--only wrappers,hero,demo-svg,mp4`, `--flow slug,...`, `--allow-missing`, `--shots`, `--demo` |
| `measure.py` | Files/lines by language, backend API route registrations (grep), frontend view components + route strings, test files/cases. Prints a README-ready Markdown table. | `--routes`, `--json`, `--root` |
| `verify-branding.py` | Fails (exit 1) if the prior candidate name, placeholder name/identifier/slug, a name-pending marker, or an unreplaced product token appears in any file content or path name. `CONTRACT.md` is excluded by default (it records the naming decision); base64 payloads in generated SVGs are stripped before matching. | `--include-contract`, `--json`, `--root` |

Route note: capture tries hash-route candidates per view (e.g. `#/oee`
then `#/shopfloor/oee`, `#/spc` then `#/quality/spc`, `#/dashboard` then
`#/`), verifying expected keywords rendered. If the router changes, edit
the `SCREENS` table in `capture-screenshots.mjs` only.

Determinism: fixed 1680x1050 viewport, animations/transitions disabled,
`prefers-reduced-motion`, pinned timezone/locale, network-idle + fonts
waits before each shot.
