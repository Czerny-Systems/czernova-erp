#!/usr/bin/env python3
# =============================================================================
# Purpose: build shareable demo assets for Czernova ERP (by Czerny Systems)
# from the REAL browser captures made by scripts/capture-screenshots.mjs.
# Nothing here generates app imagery: the browser frame, aurora backdrop,
# headlines and captions are composited AROUND unaltered captures (resized /
# re-encoded only), and every asset labels the data as demo / fictional.
#
# Outputs:
#   docs/screenshots/<slug>.svg  refreshed text wrappers (JPEG-embedded) so
#                                screenshots survive text-only GitHub pushes
#   docs/screenshots/hero.png    1920x1200 hero: dashboard capture in a
#                                desktop browser-frame mockup, black aurora
#   docs/screenshots/hero.svg    same hero as a text-pushable SVG wrapper
#   docs/demo/demo.svg           animated looping module tour (README inline)
#   docs/demo/demo.mp4           same tour, 16:9 1920x1080, caption bars
# Usage: python3 scripts/build-demo-assets.py [--only hero,demo-svg,mp4,wrappers]
#        python3 scripts/build-demo-assets.py --check   (report, build nothing)
# Requires: Pillow (installed), ffmpeg on PATH for the MP4.
# =============================================================================

# -----------------------------------------------------------------------------
# Imports
# -----------------------------------------------------------------------------
import argparse        # CLI parsing (--help / --check / --only / --flow)
import base64          # embed captures inside SVG text
import io              # in-memory JPEG encoding
import os              # paths / environment
import shutil          # locate ffmpeg
import subprocess      # ffmpeg subprocess
import sys             # exit codes
from PIL import Image, ImageDraw, ImageFilter, ImageFont  # compositing

# -----------------------------------------------------------------------------
# Constants
# -----------------------------------------------------------------------------
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))  # repo root
DEFAULT_SHOTS = os.path.join(ROOT, "docs", "screenshots")  # capture in/out dir
DEFAULT_DEMO = os.path.join(ROOT, "docs", "demo")          # demo output dir
PRODUCT_NAME = "Czernova ERP"                              # decided product name
PRODUCT_BYLINE = "Manufacturing ERP by Czerny Systems"     # hero tagline
DEMO_COMPANY = "Apex Fabrication Works (fictional)"        # seed demo company
DEMO_LABEL = "Demo data · fictional company"               # honesty label everywhere
FONT_STACK = "-apple-system,'Segoe UI',Roboto,'DejaVu Sans',sans-serif"  # SVG text
FONT_BOLD = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"       # PIL bold
FONT_REGULAR = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"         # PIL regular

# Every captured view (must match capture-screenshots.mjs SCREENS slugs).
ALL_SCREENS = ["dashboard", "inventory", "bom", "mrp", "schedule", "shopfloor",
               "oee", "quality", "spc", "purchasing", "sales-orders",
               "warehouse", "finance", "employees", "maintenance",
               "engineering", "crm", "reports", "admin"]
# Animated tour order with on-screen captions (module story, dashboard first).
DEMO_FLOW = [
    ("dashboard", "Operations dashboard", "KPIs computed from demo seed data"),
    ("inventory", "Inventory", "Stock, lots, locations and reorder points"),
    ("bom", "Bills of material", "Multi-level BOMs with cost rollup"),
    ("mrp", "MRP", "Planned orders and shortage signals"),
    ("schedule", "Production schedule", "Work orders across work centers"),
    ("oee", "Shop floor OEE", "Availability, performance, quality"),
    ("spc", "Quality / SPC", "Control charts and process capability"),
    ("finance", "Finance", "Ledger, payables, receivables, variance"),
]
HERO_SIZE = (1920, 1200)        # hero composite canvas
VIDEO_SIZE = (1920, 1080)       # 16:9 demo video canvas
DEMO_SVG_SIZE = (1280, 900)     # animated README tour canvas
STEP_SECONDS = 2.8              # seconds per module in SVG + MP4 tours
FADE_SECONDS = 0.5              # crossfade length between modules
VIDEO_FPS = 30                  # MP4 frame rate

# -----------------------------------------------------------------------------
# Types / Interfaces
# -----------------------------------------------------------------------------
# CLI options (argparse.Namespace): shots, demo, only(set|None), flow(list of
# (slug, title, caption)), check(bool), allow_missing(bool).

# -----------------------------------------------------------------------------
# Core Logic: image encoding helpers
# -----------------------------------------------------------------------------
def embedded_jpeg(png_path, width, quality=72):
    """Resize a real capture and return (base64 JPEG, height) for SVG embedding."""
    image = Image.open(png_path).convert("RGB")            # captures are opaque
    height = round(image.height * width / image.width)     # keep aspect ratio
    image = image.resize((width, height), Image.LANCZOS)   # quality downscale
    buffer = io.BytesIO()                                  # encode in memory
    image.save(buffer, "JPEG", quality=quality, optimize=True)
    return base64.b64encode(buffer.getvalue()).decode(), height

def missing_captures(shots, slugs):
    """Slugs whose PNG capture is absent (integration has not run yet)."""
    return [s for s in slugs if not os.path.exists(os.path.join(shots, f"{s}.png"))]

def write_svg_wrappers(shots, slugs):
    """One self-contained SVG per PNG capture (text-pushable, GitHub-safe)."""
    for slug in slugs:
        png = os.path.join(shots, f"{slug}.png")
        data, height = embedded_jpeg(png, 1400, quality=74)  # readable, compact
        svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="1400" height="{height}" '
               f'viewBox="0 0 1400 {height}" role="img">'
               f"<title>{PRODUCT_NAME} {slug} — real app capture, {DEMO_LABEL}</title>"
               f'<image width="1400" height="{height}" href="data:image/jpeg;base64,{data}"/></svg>\n')
        out = os.path.join(shots, f"{slug}.svg")
        with open(out, "w") as handle:
            handle.write(svg)
        print(f"{os.path.relpath(out, ROOT)}  {len(svg)//1024} KB")

# -----------------------------------------------------------------------------
# Core Logic: shared black-aurora backdrop (SVG + PIL variants)
# -----------------------------------------------------------------------------
def svg_backdrop(width, height):
    """Black liquid-glass backdrop with aurora glow (SVG defs + shapes)."""
    return f'''<defs>
<radialGradient id="auroraA"><stop offset="0%" stop-color="#22d3ee" stop-opacity=".50"/><stop offset="100%" stop-color="#22d3ee" stop-opacity="0"/></radialGradient>
<radialGradient id="auroraB"><stop offset="0%" stop-color="#8b5cf6" stop-opacity=".50"/><stop offset="100%" stop-color="#8b5cf6" stop-opacity="0"/></radialGradient>
<radialGradient id="auroraC"><stop offset="0%" stop-color="#34d399" stop-opacity=".36"/><stop offset="100%" stop-color="#34d399" stop-opacity="0"/></radialGradient>
<linearGradient id="titleGrad" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#7dd3fc"/><stop offset=".55" stop-color="#c4b5fd"/><stop offset="1" stop-color="#6ee7b7"/></linearGradient>
<filter id="blur" x="-30%" y="-30%" width="160%" height="160%"><feGaussianBlur stdDeviation="18"/></filter>
</defs>
<rect width="{width}" height="{height}" fill="#030408"/>
<ellipse cx="{width*0.20}" cy="{height*0.28}" rx="{width*0.42}" ry="{height*0.42}" fill="url(#auroraA)"/>
<ellipse cx="{width*0.82}" cy="{height*0.22}" rx="{width*0.40}" ry="{height*0.40}" fill="url(#auroraB)"/>
<ellipse cx="{width*0.55}" cy="{height*0.98}" rx="{width*0.48}" ry="{height*0.38}" fill="url(#auroraC)"/>
<rect width="{width}" height="{height}" fill="#000" opacity="0.25"/>'''

def pil_backdrop(size):
    """Same black-aurora backdrop as a PIL image (hero + video scenes)."""
    width, height = size
    scene = Image.new("RGB", size, (3, 4, 8))              # near-black base
    glow = Image.new("RGB", size, (0, 0, 0))               # aurora layer
    draw = ImageDraw.Draw(glow)
    for box, colour in (((-0.18*width, -0.05*height, 0.42*width, 0.55*height), (10, 70, 90)),    # cyan
                        ((0.58*width, -0.15*height, 1.18*width, 0.45*height), (55, 35, 110)),    # violet
                        ((0.08*width, 0.62*height, 0.92*width, 1.22*height), (8, 70, 45))):      # green
        draw.ellipse(box, fill=colour)
    blurred = glow.filter(ImageFilter.GaussianBlur(round(width * 0.07)))
    return Image.blend(scene, Image.blend(scene, blurred, 0.9), 0.85)

def pil_font(bold, size):
    """Load a DejaVu font at size, falling back to PIL's bitmap default."""
    path = FONT_BOLD if bold else FONT_REGULAR
    if os.path.exists(path):
        return ImageFont.truetype(path, size)
    return ImageFont.load_default()  # last resort; layout still completes

def draw_demo_pill(draw, centre_x, top, font_size=26):
    """Amber demo-data pill centred at centre_x (honesty label, PIL scenes)."""
    font = pil_font(True, font_size)
    text_w = draw.textlength(DEMO_LABEL, font=font)        # measure for pill width
    pill_w, pill_h = text_w + 56, font_size + 26
    draw.rounded_rectangle((centre_x - pill_w/2, top, centre_x + pill_w/2, top + pill_h),
                           pill_h/2, fill=(245, 158, 11, 34), outline=(245, 158, 11), width=2)
    draw.text((centre_x, top + pill_h/2), DEMO_LABEL, font=font,
              fill=(251, 191, 36), anchor="mm")
    return pill_h

# -----------------------------------------------------------------------------
# Core Logic: desktop browser-frame mockup (PIL, around a real capture)
# -----------------------------------------------------------------------------
def paste_browser_frame(scene, capture_path, box, url_text):
    """Composite a capture inside a desktop browser frame at box (x, y, w).

    Returns the frame height. Chrome bar carries traffic lights and an honest
    demo URL pill (never a fake live-product address)."""
    x, y, width = box
    bar_h = round(width * 0.032)                           # browser chrome bar
    capture = Image.open(capture_path).convert("RGB")
    screen_h = round((width - 4) * capture.height / capture.width)
    height = bar_h + screen_h + 2
    # Soft drop shadow under the frame.
    shadow = Image.new("RGBA", scene.size, (0, 0, 0, 0))
    ImageDraw.Draw(shadow).rounded_rectangle(
        (x + 6, y + 26, x + width + 6, y + height + 26), 22, fill=(0, 0, 0, 190))
    scene.paste(Image.alpha_composite(scene.convert("RGBA"),
                                      shadow.filter(ImageFilter.GaussianBlur(24))).convert("RGB"), (0, 0))
    draw = ImageDraw.Draw(scene, "RGBA")
    # Frame body + chrome bar.
    draw.rounded_rectangle((x, y, x + width, y + height), 18,
                           fill=(11, 13, 18), outline=(58, 65, 82), width=2)
    draw.rounded_rectangle((x, y, x + width, y + bar_h), 18, fill=(17, 20, 28))
    draw.rectangle((x, y + bar_h - 18, x + width, y + bar_h), fill=(17, 20, 28))
    # Traffic lights.
    dot_r = max(6, round(bar_h * 0.16))
    for index, colour in enumerate(((248, 113, 113), (251, 191, 36), (52, 211, 153))):
        cx = x + 30 + index * (dot_r * 2 + 14)
        draw.ellipse((cx - dot_r, y + bar_h/2 - dot_r, cx + dot_r, y + bar_h/2 + dot_r), fill=colour)
    # URL pill with honest demo text.
    pill_x0, pill_x1 = x + width * 0.24, x + width * 0.76
    draw.rounded_rectangle((pill_x0, y + bar_h*0.18, pill_x1, y + bar_h*0.82),
                           bar_h*0.32, fill=(255, 255, 255, 18), outline=(255, 255, 255, 46), width=1)
    draw.text((width/2 + x, y + bar_h/2), url_text, font=pil_font(False, max(15, round(bar_h*0.42))),
              fill=(203, 213, 225), anchor="mm")
    # The real capture, clipped to the frame's rounded bottom corners.
    screen = capture.resize((width - 4, screen_h), Image.LANCZOS)
    mask = Image.new("L", (width - 4, screen_h), 0)
    mask_draw = ImageDraw.Draw(mask)
    mask_draw.rounded_rectangle((0, 0, width - 4, screen_h), 16, fill=255)
    mask_draw.rectangle((0, 0, width - 4, 16), fill=255)   # square top under chrome bar
    scene.paste(screen, (x + 2, y + bar_h), mask)
    # Liquid-glass reflection sweep (very subtle, over frame edge only).
    draw = ImageDraw.Draw(scene, "RGBA")
    draw.polygon([(x, y + height), (x + width*0.42, y), (x + width*0.58, y), (x + width*0.16, y + height)],
                 fill=(255, 255, 255, 10))
    return height

# -----------------------------------------------------------------------------
# Core Logic: hero composite (dashboard in browser frame on aurora backdrop)
# -----------------------------------------------------------------------------
def build_hero(shots):
    width, height = HERO_SIZE
    scene = pil_backdrop(HERO_SIZE)
    draw = ImageDraw.Draw(scene, "RGBA")
    draw.text((width/2, 58), PRODUCT_NAME, font=pil_font(True, 92),
              fill=(226, 240, 255), anchor="ma")           # product headline
    draw.text((width/2, 168), PRODUCT_BYLINE, font=pil_font(False, 36),
              fill=(203, 213, 225), anchor="ma")           # byline
    draw_demo_pill(draw, width/2, 224, font_size=27)       # honesty pill
    frame_w = 1240                                         # frame fits above footer
    frame_x = (width - frame_w) // 2
    paste_browser_frame(scene, os.path.join(shots, "dashboard.png"),
                        (frame_x, 310, frame_w),
                        f"{PRODUCT_NAME} · demo console · {DEMO_COMPANY}")
    draw = ImageDraw.Draw(scene, "RGBA")
    draw.text((width/2, height - 52),
              f"Real capture of the running app · {DEMO_LABEL} · https://www.czernysystems.com",
              font=pil_font(False, 25), fill=(148, 163, 184), anchor="ma")
    out_png = os.path.join(shots, "hero.png")
    scene.save(out_png, optimize=True)
    print(f"{os.path.relpath(out_png, ROOT)}  {os.path.getsize(out_png)//1024} KB")
    # Text-pushable SVG wrapper around the hero (JPEG-embedded).
    data, embed_h = embedded_jpeg(out_png, 1600, quality=76)
    svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="1600" height="{embed_h}" '
           f'viewBox="0 0 1600 {embed_h}" role="img">'
           f"<title>{PRODUCT_NAME} hero — real dashboard capture in a browser frame. {DEMO_LABEL}.</title>"
           f'<image width="1600" height="{embed_h}" href="data:image/jpeg;base64,{data}"/></svg>\n')
    out_svg = os.path.join(shots, "hero.svg")
    with open(out_svg, "w") as handle:
        handle.write(svg)
    print(f"{os.path.relpath(out_svg, ROOT)}  {len(svg)//1024} KB")

# -----------------------------------------------------------------------------
# Core Logic: animated demo.svg (CSS crossfade cycle, loops, no JavaScript)
# -----------------------------------------------------------------------------
def build_demo_svg(shots, demo_dir, flow):
    width, height = DEMO_SVG_SIZE
    total = STEP_SECONDS * len(flow)                       # full loop seconds
    # Keyframe percentages computed for any flow length (hold, then fade out).
    fade_pct = FADE_SECONDS / total * 100
    step_pct = STEP_SECONDS / total * 100
    css = [f".screen{{opacity:0;animation:cycle {total:.1f}s ease-in-out infinite}}",
           ".d0{opacity:1}",  # static fallback: first screen if animation unsupported
           "@keyframes cycle{"
           f"0%{{opacity:0;transform:translateX(36px)}}"
           f"{fade_pct:.2f}%{{opacity:1;transform:translateX(0)}}"
           f"{step_pct - fade_pct:.2f}%{{opacity:1;transform:translateX(0)}}"
           f"{step_pct:.2f}%{{opacity:0;transform:translateX(-36px)}}"
           "100%{opacity:0;transform:translateX(-36px)}}"]
    groups = []
    frame_w, frame_x, frame_y = 1040, (width - 1040) // 2, 150  # browser frame box
    bar_h = round(frame_w * 0.032)
    for index, (slug, title, caption) in enumerate(flow):
        css.append(f".d{index}{{animation-delay:{index * STEP_SECONDS:.1f}s}}")
        data, embed_h = embedded_jpeg(os.path.join(shots, f"{slug}.png"), 1040, quality=68)
        screen_h = round(frame_w * embed_h / 1040)
        dots = "".join(  # progress dots, current one lit within this group
            f'<circle cx="{width/2 + (i - (len(flow)-1)/2) * 30}" cy="{height - 118}" r="6" '
            f'fill="{"#7dd3fc" if i == index else "#334155"}"/>'
            for i in range(len(flow)))
        groups.append(
            f'<g class="screen d{index}">'
            f'<rect x="{frame_x+6}" y="{frame_y+20}" width="{frame_w}" height="{bar_h+screen_h}" rx="18" fill="#000" opacity="0.65" filter="url(#blur)"/>'
            f'<rect x="{frame_x}" y="{frame_y}" width="{frame_w}" height="{bar_h+screen_h}" rx="18" fill="#0b0d12" stroke="#3a4152" stroke-width="2"/>'
            f'<clipPath id="clip{index}"><rect x="{frame_x+2}" y="{frame_y+bar_h}" width="{frame_w-4}" height="{screen_h-2}" rx="14"/></clipPath>'
            f'<image x="{frame_x+2}" y="{frame_y+bar_h}" width="{frame_w-4}" height="{screen_h-2}" '
            f'preserveAspectRatio="xMidYMin slice" clip-path="url(#clip{index})" href="data:image/jpeg;base64,{data}"/>'
            + "".join(  # traffic lights
                f'<circle cx="{frame_x + 30 + i * 34}" cy="{frame_y + bar_h/2}" r="8" fill="{c}"/>'
                for i, c in enumerate(("#f87171", "#fbbf24", "#34d399")))
            + f'<rect x="{frame_x + frame_w*0.26}" y="{frame_y + bar_h*0.18}" width="{frame_w*0.48}" height="{bar_h*0.64}" rx="{bar_h*0.32}" fill="#ffffff12" stroke="#ffffff2e"/>'
            f'<text x="{width/2}" y="{frame_y + bar_h/2 + 6}" text-anchor="middle" font-family="{FONT_STACK}" font-size="17" fill="#cbd5e1">{PRODUCT_NAME} · demo · {slug}</text>'
            f'<text x="{width/2}" y="{height - 168}" text-anchor="middle" font-family="{FONT_STACK}" font-size="40" font-weight="800" fill="#f8fafc">{title}</text>'
            f'<text x="{width/2}" y="{height - 130}" text-anchor="middle" font-family="{FONT_STACK}" font-size="24" fill="#cbd5e1">{caption}</text>'
            f"{dots}</g>")
    pill_w = 520
    svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="{height}" '
           f'viewBox="0 0 {width} {height}" role="img">'
           f"<title>{PRODUCT_NAME} animated demo — real app captures. {DEMO_LABEL}.</title>"
           f"<style>{''.join(css)}</style>"
           + svg_backdrop(width, height)
           + f'<text x="{width/2}" y="66" text-anchor="middle" font-family="{FONT_STACK}" font-size="52" font-weight="800" fill="url(#titleGrad)">{PRODUCT_NAME}</text>'
           f'<g><rect x="{width/2 - pill_w/2}" y="86" width="{pill_w}" height="42" rx="21" fill="#f59e0b22" stroke="#f59e0b"/>'
           f'<text x="{width/2}" y="114" text-anchor="middle" font-family="{FONT_STACK}" font-size="23" font-weight="700" fill="#fbbf24">{DEMO_LABEL}</text></g>'
           + "".join(groups)
           + f'<text x="{width/2}" y="{height - 34}" text-anchor="middle" font-family="{FONT_STACK}" font-size="20" fill="#94a3b8">'
             f"Real captures of the running app · {DEMO_COMPANY} · https://www.czernysystems.com</text></svg>\n")
    out = os.path.join(demo_dir, "demo.svg")
    with open(out, "w") as handle:
        handle.write(svg)
    print(f"{os.path.relpath(out, ROOT)}  {len(svg)//1024} KB  ({len(flow)} modules, {total:.0f}s loop)")

# -----------------------------------------------------------------------------
# Core Logic: demo.mp4 (PIL scenes piped to ffmpeg, crossfades + caption bars)
# -----------------------------------------------------------------------------
def pil_scene(shots, slug, title, caption):
    """One 16:9 video scene: aurora, browser-framed capture, caption bar."""
    width, height = VIDEO_SIZE
    scene = pil_backdrop(VIDEO_SIZE)
    draw = ImageDraw.Draw(scene, "RGBA")
    draw.text((width/2, 40), PRODUCT_NAME, font=pil_font(True, 56),
              fill=(226, 240, 255), anchor="ma")
    draw_demo_pill(draw, width/2, 112, font_size=24)
    frame_w = 1140  # frame bottom clears the caption bar
    paste_browser_frame(scene, os.path.join(shots, f"{slug}.png"),
                        ((width - frame_w)//2, 186, frame_w),
                        f"{PRODUCT_NAME} · demo console · {slug}")
    # Caption bar across the bottom: module title + caption + demo label.
    draw = ImageDraw.Draw(scene, "RGBA")
    bar_y = height - 132
    draw.rectangle((0, bar_y, width, height), fill=(3, 4, 8, 215))
    draw.rectangle((0, bar_y, width, bar_y + 3), fill=(34, 211, 238, 200))
    draw.text((64, bar_y + 22), title, font=pil_font(True, 44), fill=(248, 250, 252))
    draw.text((64, bar_y + 78), caption, font=pil_font(False, 30), fill=(203, 213, 225))
    draw.text((width - 64, bar_y + 30), DEMO_LABEL, font=pil_font(True, 27),
              fill=(251, 191, 36), anchor="ra")
    draw.text((width - 64, bar_y + 78), "czernysystems.com", font=pil_font(False, 26),
              fill=(148, 163, 184), anchor="ra")
    return scene

def build_demo_mp4(shots, demo_dir, flow):
    """Module tour video: STEP_SECONDS per scene, crossfades, 30fps H.264."""
    if not shutil.which("ffmpeg"):
        raise RuntimeError("ffmpeg not on PATH; install ffmpeg to build demo.mp4")
    scenes = [pil_scene(shots, slug, title, caption) for slug, title, caption in flow]
    out = os.path.join(demo_dir, "demo.mp4")
    width, height = VIDEO_SIZE
    ffmpeg = subprocess.Popen(
        ["ffmpeg", "-y", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{width}x{height}",
         "-r", str(VIDEO_FPS), "-i", "-", "-an", "-c:v", "libx264", "-pix_fmt", "yuv420p",
         "-crf", "20", "-movflags", "+faststart", out],
        stdin=subprocess.PIPE, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    frames_per_scene = round(STEP_SECONDS * VIDEO_FPS)
    fade_frames = round(FADE_SECONDS * VIDEO_FPS)
    try:
        for index, scene in enumerate(scenes):
            following = scenes[(index + 1) % len(scenes)]  # loop back to dashboard
            hold_bytes = scene.tobytes()                   # reuse for held frames
            for frame in range(frames_per_scene):
                if frame >= frames_per_scene - fade_frames:  # crossfade tail
                    alpha = (frame - (frames_per_scene - fade_frames) + 1) / fade_frames
                    ffmpeg.stdin.write(Image.blend(scene, following, alpha).tobytes())
                else:
                    ffmpeg.stdin.write(hold_bytes)
    finally:
        ffmpeg.stdin.close()
    if ffmpeg.wait() != 0:
        raise RuntimeError("ffmpeg failed building demo.mp4")
    seconds = len(scenes) * STEP_SECONDS
    print(f"{os.path.relpath(out, ROOT)}  {os.path.getsize(out)//1024} KB  "
          f"({width}x{height}, {seconds:.0f}s, {len(scenes)} modules)")

# -----------------------------------------------------------------------------
# Exports / entry point
# -----------------------------------------------------------------------------
def parse_args(argv):
    parser = argparse.ArgumentParser(
        description="Build Czernova ERP demo assets from real browser captures.")
    parser.add_argument("--shots", default=DEFAULT_SHOTS, help="screenshots dir (default docs/screenshots)")
    parser.add_argument("--demo", default=DEFAULT_DEMO, help="demo output dir (default docs/demo)")
    parser.add_argument("--only", default=None,
                        help="comma list subset of: wrappers,hero,demo-svg,mp4 (default all)")
    parser.add_argument("--flow", default=None,
                        help="comma list of slugs for the animated tour (default: 8 modules)")
    parser.add_argument("--allow-missing", action="store_true",
                        help="build from whichever captures exist instead of failing")
    parser.add_argument("--check", action="store_true",
                        help="report captures/tooling readiness; build nothing")
    args = parser.parse_args(argv)
    args.only = ({part.strip() for part in args.only.split(",") if part.strip()}
                 if args.only else {"wrappers", "hero", "demo-svg", "mp4"})
    unknown = args.only - {"wrappers", "hero", "demo-svg", "mp4"}
    if unknown:
        parser.error(f"unknown --only value(s): {', '.join(sorted(unknown))}")
    if args.flow:  # custom tour: keep known captions, title-case the rest
        captions = {slug: (title, caption) for slug, title, caption in DEMO_FLOW}
        args.flow = [(slug.strip(), *captions.get(slug.strip(),
                      (slug.strip().replace("-", " ").title(), f"{PRODUCT_NAME} module")))
                     for slug in args.flow.split(",") if slug.strip()]
    else:
        args.flow = DEMO_FLOW
    return args

def main(argv=None):
    args = parse_args(argv if argv is not None else sys.argv[1:])
    needed = set()
    if "wrappers" in args.only:
        needed.update(ALL_SCREENS)
    if "hero" in args.only:
        needed.add("dashboard")
    if args.only & {"demo-svg", "mp4"}:
        needed.update(slug for slug, _, _ in args.flow)
    missing = missing_captures(args.shots, sorted(needed))
    if args.check:  # readiness report only; exit non-zero if not ready
        print(f"product      : {PRODUCT_NAME} ({PRODUCT_BYLINE})")
        print(f"screenshots  : {args.shots}")
        print(f"captures     : {len(needed) - len(missing)}/{len(needed)} present"
              + (f"; missing: {', '.join(missing)}" if missing else ""))
        print(f"ffmpeg       : {shutil.which('ffmpeg') or 'NOT FOUND'}")
        print(f"fonts        : {'ok' if os.path.exists(FONT_BOLD) else 'DejaVu missing (fallback font)'}")
        if missing:
            print("next         : build frontend, then node scripts/capture-screenshots.mjs")
        return 1 if missing else 0
    if missing and not args.allow_missing:
        sys.exit(f"Missing captures {missing} in {args.shots}; "
                 "run scripts/capture-screenshots.mjs first (or pass --allow-missing).")
    flow = [(s, t, c) for s, t, c in args.flow if s not in missing]  # usable tour
    os.makedirs(args.shots, exist_ok=True)
    os.makedirs(args.demo, exist_ok=True)
    if "wrappers" in args.only:
        write_svg_wrappers(args.shots, [s for s in ALL_SCREENS if s not in missing])
    if "hero" in args.only and "dashboard" not in missing:
        build_hero(args.shots)
    if "demo-svg" in args.only and flow:
        build_demo_svg(args.shots, args.demo, flow)
    if "mp4" in args.only and flow:
        build_demo_mp4(args.shots, args.demo, flow)
    return 0

if __name__ == "__main__":
    sys.exit(main())
