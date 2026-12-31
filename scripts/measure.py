#!/usr/bin/env python3
# =============================================================================
# Purpose: measure the Czernova ERP codebase honestly for README metrics —
# files/lines by language, API routes registered in the backend, frontend
# views, and tests. Counts come from the actual tree (generated output,
# dependencies and binary assets excluded); nothing is estimated or rounded
# up. Prints a Markdown table ready to paste into README.md.
#
# Usage: python3 scripts/measure.py              # Markdown table
#        python3 scripts/measure.py --routes     # + every API route found
#        python3 scripts/measure.py --json       # machine-readable counts
#        python3 scripts/measure.py --root PATH  # measure another checkout
# =============================================================================

# -----------------------------------------------------------------------------
# Imports
# -----------------------------------------------------------------------------
import argparse        # CLI parsing (--help / --routes / --json / --root)
import json            # --json output
import os              # tree walking
import re              # route / test-case extraction
import sys             # exit codes
from collections import Counter, defaultdict  # tallies

# -----------------------------------------------------------------------------
# Constants
# -----------------------------------------------------------------------------
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))  # repo root
EXCLUDE_DIRS = {".git", "node_modules", "dist", "build", "bin", "obj",
                ".next", "coverage", "__pycache__", ".venv", "venv"}  # generated/deps
# Extension -> language label for the metrics table.
LANGUAGES = {
    ".cs": "C#", ".ts": "TypeScript", ".tsx": "TypeScript (TSX)",
    ".js": "JavaScript", ".mjs": "JavaScript", ".jsx": "JavaScript (JSX)",
    ".css": "CSS", ".html": "HTML", ".py": "Python", ".md": "Markdown",
    ".json": "JSON", ".yml": "YAML", ".yaml": "YAML", ".sql": "SQL",
    ".sh": "Shell", ".csproj": "MSBuild", ".sln": "MSBuild", ".toml": "TOML",
}
# Generated demo assets are outputs, not source: excluded from line counts.
GENERATED_PATHS = (os.path.join("docs", "screenshots"), os.path.join("docs", "demo"))
# ASP.NET Core minimal-API registrations: receiver.MapGet("/path", ...)
ROUTE_PATTERN = re.compile(
    r'\.Map(Get|Post|Put|Delete|Patch)\s*\(\s*"([^"]*)"')
# Attribute-routed controllers, if any appear later: [HttpGet("path")]
ATTRIBUTE_ROUTE_PATTERN = re.compile(
    r'\[\s*Http(Get|Post|Put|Delete|Patch)(?:\s*\(\s*"([^"]*)"\s*\))?\s*\]')
# MapGroup prefixes, reported so grouped routes can be read in context.
GROUP_PATTERN = re.compile(r'\.MapGroup\s*\(\s*"([^"]*)"')
# Test-case markers: xUnit facts/theories + JS/TS it()/test() blocks.
CS_TEST_PATTERN = re.compile(r'\[\s*(Fact|Theory)\b')
JS_TEST_PATTERN = re.compile(r'\b(?:it|test)\s*\(')
# Frontend route definitions: path: "/x" or hash links "#/x" in nav tables.
FRONTEND_ROUTE_PATTERN = re.compile(r'(?:path\s*:\s*["\']([^"\']+)["\']|["\']#(/[\w\-/]*)["\'])')

# -----------------------------------------------------------------------------
# Types / Interfaces
# -----------------------------------------------------------------------------
# measure() returns a dict: {languages: {label: {files, lines}}, totals,
# routes: [{verb, path, file}], route_groups: [prefix], views: {files,
# routes}, tests: {files, cases, lines}}.

# -----------------------------------------------------------------------------
# Core Logic: tree walking + line counting
# -----------------------------------------------------------------------------
def iter_source_files(root):
    """Yield (absolute, relative) paths of countable source files."""
    for dirpath, dirnames, filenames in os.walk(root):
        dirnames[:] = [d for d in dirnames if d not in EXCLUDE_DIRS]  # prune
        for name in filenames:
            absolute = os.path.join(dirpath, name)
            relative = os.path.relpath(absolute, root)
            if relative.startswith(GENERATED_PATHS):  # demo outputs, not source
                continue
            if os.path.splitext(name)[1].lower() in LANGUAGES:
                yield absolute, relative

def read_text(path):
    """Read a file as text, tolerating stray bytes in odd encodings."""
    with open(path, "r", encoding="utf-8", errors="replace") as handle:
        return handle.read()

def count_lines(text):
    """Physical line count (a trailing newline does not add a line)."""
    if not text:
        return 0
    return text.count("\n") + (0 if text.endswith("\n") else 1)

def is_test_file(relative):
    """Heuristic: test projects, *.test.*, *.spec.*, __tests__ folders."""
    lower = relative.lower()
    name = os.path.basename(lower)
    return (".tests" in lower or "__tests__" in lower or ".test." in name
            or ".spec." in name or name.endswith("tests.cs"))

def is_view_file(relative):
    """Frontend view components: .tsx under views/pages/routes folders."""
    parts = relative.split(os.sep)
    return (relative.endswith(".tsx")
            and any(part in ("views", "pages", "routes", "screens") for part in parts))

# -----------------------------------------------------------------------------
# Core Logic: measurement
# -----------------------------------------------------------------------------
def measure(root):
    languages = defaultdict(lambda: {"files": 0, "lines": 0})  # per-language tally
    routes, route_groups = [], []          # backend API registrations
    view_files, frontend_routes = 0, set()  # frontend surface
    test_files, test_cases, test_lines = 0, 0, 0  # test surface
    for absolute, relative in iter_source_files(root):
        text = read_text(absolute)
        lines = count_lines(text)
        label = LANGUAGES[os.path.splitext(relative)[1].lower()]
        languages[label]["files"] += 1
        languages[label]["lines"] += lines
        if relative.endswith(".cs"):  # backend routes live in C# sources
            for verb, path in ROUTE_PATTERN.findall(text):
                routes.append({"verb": verb.upper(), "path": path, "file": relative})
            for verb, path in ATTRIBUTE_ROUTE_PATTERN.findall(text):
                routes.append({"verb": verb.upper(), "path": path or "", "file": relative})
            route_groups.extend(GROUP_PATTERN.findall(text))
            test_cases += len(CS_TEST_PATTERN.findall(text))
        if relative.endswith((".ts", ".tsx", ".js", ".mjs")):
            if is_test_file(relative):
                test_cases += len(JS_TEST_PATTERN.findall(text))
            for path_route, hash_route in FRONTEND_ROUTE_PATTERN.findall(text):
                frontend_routes.add(path_route or hash_route)
        if is_view_file(relative):
            view_files += 1
        if is_test_file(relative):
            test_files += 1
            test_lines += lines
    routes.sort(key=lambda r: (r["path"], r["verb"]))  # stable, readable order
    return {
        "languages": dict(sorted(languages.items(), key=lambda kv: -kv[1]["lines"])),
        "total_files": sum(v["files"] for v in languages.values()),
        "total_lines": sum(v["lines"] for v in languages.values()),
        "routes": routes,
        "route_groups": sorted(set(route_groups)),
        "views": {"files": view_files, "routes": sorted(frontend_routes)},
        "tests": {"files": test_files, "cases": test_cases, "lines": test_lines},
    }

# -----------------------------------------------------------------------------
# Core Logic: reporting
# -----------------------------------------------------------------------------
def markdown_report(result, show_routes):
    """README-ready Markdown: language table + surface summary."""
    out = ["| Language | Files | Lines |", "|---|---:|---:|"]
    for label, counts in result["languages"].items():
        out.append(f"| {label} | {counts['files']:,} | {counts['lines']:,} |")
    out.append(f"| **Total** | **{result['total_files']:,}** | **{result['total_lines']:,}** |")
    verbs = Counter(route["verb"] for route in result["routes"])
    verb_text = ", ".join(f"{verb} {count}" for verb, count in sorted(verbs.items())) or "none found"
    out += ["",
            f"- API route registrations (backend grep): **{len(result['routes'])}** ({verb_text})"
            + (f"; route groups: {', '.join(result['route_groups'])}" if result["route_groups"] else ""),
            f"- Frontend view components: **{result['views']['files']}**; "
            f"route strings found: **{len(result['views']['routes'])}**",
            f"- Tests: **{result['tests']['files']}** files, **{result['tests']['cases']}** cases, "
            f"**{result['tests']['lines']:,}** lines",
            "",
            "_Counted from source by `scripts/measure.py`; generated output, "
            "dependencies and demo assets excluded._"]
    if show_routes and result["routes"]:
        out += ["", "| Verb | Route (as registered) | File |", "|---|---|---|"]
        out += [f"| {r['verb']} | `{r['path']}` | `{r['file']}` |" for r in result["routes"]]
    return "\n".join(out)

# -----------------------------------------------------------------------------
# Exports / entry point
# -----------------------------------------------------------------------------
def main(argv=None):
    parser = argparse.ArgumentParser(
        description="Measure the Czernova ERP codebase for README metrics.")
    parser.add_argument("--root", default=ROOT, help="repo root (default: parent of scripts/)")
    parser.add_argument("--routes", action="store_true", help="also list every API route found")
    parser.add_argument("--json", action="store_true", help="emit JSON instead of Markdown")
    args = parser.parse_args(argv if argv is not None else sys.argv[1:])
    if not os.path.isdir(args.root):
        parser.error(f"root is not a directory: {args.root}")
    result = measure(os.path.abspath(args.root))
    if args.json:
        print(json.dumps(result, indent=2))
    else:
        print(markdown_report(result, args.routes))
    return 0

if __name__ == "__main__":
    sys.exit(main())
