"""Advance widths (1/1000 em) of the signature fonts for the shared layout engine."""
import json, sys, os
from fontTools.ttLib import TTFont

# Usage: python tools/gen-font-metrics.py Fonts > Services/SignatureDesign/font-metrics.json
# (needs fontTools). Copy the output to the portal's lib/signature-layout/font-metrics.json too.
FONTS_DIR = sys.argv[1]
EXTRA = [0x2013, 0x2014, 0x2018, 0x2019, 0x201A, 0x201C, 0x201D, 0x201E, 0x2022, 0x2026, 0x20AC]
# Latin-1, Latin Extended-A/B, Greek, Cyrillic and typographic marks.
CODEPOINTS = (list(range(0x20, 0x7F)) + list(range(0xA0, 0x250)) + list(range(0x370, 0x400))
              + list(range(0x400, 0x500)) + EXTRA)
FAMILIES = {"Helvetica": "LiberationSans", "Times": "LiberationSerif", "Courier": "LiberationMono",
            "Inter": "Inter", "Source Sans 3": "SourceSans3", "Lora": "Lora", "Merriweather": "Merriweather",
            "JetBrains Mono": "JetBrainsMono"}

out = {"unitsPerEm": 1000, "codepoints": "".join(chr(c) for c in CODEPOINTS), "fonts": {}}
for family, stem in FAMILIES.items():
    for weight in ("Regular", "Bold"):
        f = TTFont(os.path.join(FONTS_DIR, f"{stem}-{weight}.ttf"))
        cmap = f.getBestCmap(); hmtx = f["hmtx"]; upm = f["head"].unitsPerEm
        def w(cp):
            g = cmap.get(cp)
            return None if g is None else round(hmtx[g][0] * 1000 / upm)
        widths = [w(c) for c in CODEPOINTS]
        fallback = w(ord("n"))
        table = {"fallback": fallback, "widths": [x if x is not None else fallback for x in widths]}
        # Characters the font lacks (Greek, Cyrillic): the engine then draws with the Liberation counterpart.
        if not stem.startswith("Liberation"):
            table["missing"] = "".join(chr(c) for c, x in zip(CODEPOINTS, widths) if x is None)
        out["fonts"][f"{family}-{weight}"] = table
json.dump(out, sys.stdout, ensure_ascii=False, separators=(",", ":"))
