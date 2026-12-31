#!/usr/bin/env python3
# =============================================================================
# Purpose: branding guard for Czernova ERP (by Czerny Systems). Fails (exit 1)
# if any prior candidate name, placeholder name, or unreplaced product token
# appears anywhere in the repo — file contents or file/dir names. Run before
# every publish/push and in CI so the decided name is the only name shipped.
#
# The forbidden strings are assembled dynamically below so this script does
# not itself contain them (it is also excluded from its own scan).
#
# Exclusions (documented, deliberate): .git, dependencies, build output,
# binary files, and CONTRACT.md (internal coordination doc that records the
# naming decision itself; pass --include-contract to scan it too, e.g. once
# it is deleted/kept for publish). Base64 payloads inside generated SVG
# wrappers are stripped before matching so random base64 cannot false-fire,
# while visible SVG text/captions are still scanned.
#
# Usage: python3 scripts/verify-branding.py [--root PATH] [--include-contract]
#        python3 scripts/verify-branding.py --json
# Exit:  0 = clean, 1 = forbidden branding found, 2 = usage error.
# =============================================================================

# -----------------------------------------------------------------------------
# Imports
# -----------------------------------------------------------------------------
import argparse        # CLI parsing (--help / --root / --json)
import json            # --json report
import os              # tree walking
import re              # forbidden-pattern matching
import sys             # exit codes

# -----------------------------------------------------------------------------
# Constants
# -----------------------------------------------------------------------------
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))  # repo root
PRODUCT_NAME = "Czernova ERP"          # the one decided product name
EXCLUDE_DIRS = {".git", "node_modules", "dist", "build", "bin", "obj",
                ".next", "coverage", "__pycache__", ".venv", "venv"}  # deps/output
BINARY_EXTENSIONS = {".png", ".jpg", ".jpeg", ".gif", ".webp", ".ico", ".mp4",
                     ".mov", ".woff", ".woff2", ".ttf", ".otf", ".dll", ".exe",
                     ".pdb", ".zip", ".gz", ".pdf", ".lock"}  # not text-scanned
MAX_FILE_BYTES = 5_000_000             # skip pathological blobs, report count
# Forbidden terms, assembled so this file never literally contains them.
_PRIOR = "Manu" + "fax"                # prior candidate name (conflicting)
_PLACEHOLDER = "Forge" + " ERP"        # interim placeholder display name
_PLACEHOLDER_IDENT = "Forge" + "Erp"   # interim placeholder identifier
_PLACEHOLDER_KEBAB = "forge" + "-erp"  # interim placeholder slug
_TOKEN = "{" + "{PRODUCT"              # unreplaced product token opener
FORBIDDEN = [  # (label, compiled pattern) — all case-insensitive
    ("prior candidate name", re.compile(re.escape(_PRIOR), re.IGNORECASE)),
    ("placeholder name", re.compile(re.escape(_PLACEHOLDER), re.IGNORECASE)),
    ("placeholder identifier", re.compile(re.escape(_PLACEHOLDER_IDENT), re.IGNORECASE)),
    ("placeholder slug", re.compile(re.escape(_PLACEHOLDER_KEBAB), re.IGNORECASE)),
    ("name-pending marker", re.compile(r"\(name pending\)", re.IGNORECASE)),
    ("unreplaced product token", re.compile(re.escape(_TOKEN))),
]
BASE64_DATA_URI = re.compile(r"data:[^;]+;base64,[A-Za-z0-9+/=]+")  # strip payloads

# -----------------------------------------------------------------------------
# Types / Interfaces
# -----------------------------------------------------------------------------
# scan() returns {findings: [{file, line, label, excerpt}], files_scanned,
# files_skipped, product_mentions}. Line 0 means the path name itself matched.

# -----------------------------------------------------------------------------
# Core Logic: scanning
# -----------------------------------------------------------------------------
def iter_files(root, include_contract):
    """Yield (absolute, relative) for every scannable file under root."""
    self_path = os.path.abspath(__file__)  # never scan this guard itself
    for dirpath, dirnames, filenames in os.walk(root):
        dirnames[:] = [d for d in dirnames if d not in EXCLUDE_DIRS]  # prune
        for name in filenames:
            absolute = os.path.join(dirpath, name)
            relative = os.path.relpath(absolute, root)
            if os.path.abspath(absolute) == self_path:
                continue
            if relative == "CONTRACT.md" and not include_contract:
                continue  # internal naming-decision record; see header
            yield absolute, relative

def scan(root, include_contract=False):
    findings, scanned, skipped, mentions = [], 0, 0, 0
    for absolute, relative in iter_files(root, include_contract):
        # Path names are branding too (project files, folders, assets).
        for label, pattern in FORBIDDEN:
            if pattern.search(relative):
                findings.append({"file": relative, "line": 0, "label": label,
                                 "excerpt": "(path name)"})
        if os.path.splitext(relative)[1].lower() in BINARY_EXTENSIONS:
            skipped += 1
            continue
        try:
            if os.path.getsize(absolute) > MAX_FILE_BYTES:
                skipped += 1
                continue
            with open(absolute, "r", encoding="utf-8", errors="strict") as handle:
                text = handle.read()
        except (OSError, UnicodeDecodeError):
            skipped += 1  # binary or unreadable; name check above still applied
            continue
        scanned += 1
        mentions += text.count(PRODUCT_NAME)  # informational only
        text = BASE64_DATA_URI.sub("data:stripped", text)  # no base64 false hits
        for line_number, line in enumerate(text.splitlines(), start=1):
            for label, pattern in FORBIDDEN:
                if pattern.search(line):
                    findings.append({"file": relative, "line": line_number,
                                     "label": label, "excerpt": line.strip()[:160]})
    return {"findings": findings, "files_scanned": scanned,
            "files_skipped": skipped, "product_mentions": mentions}

# -----------------------------------------------------------------------------
# Exports / entry point
# -----------------------------------------------------------------------------
def main(argv=None):
    parser = argparse.ArgumentParser(
        description="Fail if prior/placeholder branding or product tokens remain.")
    parser.add_argument("--root", default=ROOT, help="repo root (default: parent of scripts/)")
    parser.add_argument("--include-contract", action="store_true",
                        help="also scan CONTRACT.md (excluded by default; see header)")
    parser.add_argument("--json", action="store_true", help="emit JSON report")
    args = parser.parse_args(argv if argv is not None else sys.argv[1:])
    root = os.path.abspath(args.root)
    if not os.path.isdir(root):
        parser.error(f"root is not a directory: {args.root}")
    result = scan(root, include_contract=args.include_contract)
    if args.json:
        print(json.dumps(result, indent=2))
    elif result["findings"]:
        print(f"BRANDING CHECK FAILED — {len(result['findings'])} forbidden hit(s) "
              f"({result['files_scanned']} files scanned):")
        for hit in result["findings"]:
            where = f"{hit['file']}:{hit['line']}" if hit["line"] else hit["file"]
            print(f"  {where}  [{hit['label']}]  {hit['excerpt']}")
        print(f"Replace with '{PRODUCT_NAME}' / CzernovaErp identifiers, then re-run.")
    else:
        print(f"Branding OK: no prior/placeholder names or product tokens "
              f"({result['files_scanned']} files scanned, {result['files_skipped']} binary/skipped, "
              f"'{PRODUCT_NAME}' mentioned {result['product_mentions']}x).")
    return 1 if result["findings"] else 0

if __name__ == "__main__":
    sys.exit(main())
