# 글꼴 줄이기: Noto Sans KR(가변) → 쓰는 글자만 남긴 Medium·Bold 두 개 + 기호 3개(↺ ✕ ⠿) 합치기.
# 사용: pip install fonttools && python3 tools/make_fonts.py <저장소 경로> <받은 글꼴 폴더>
#   받은 글꼴 폴더/../nskr.ttf = NotoSansKR[wght].ttf, 폴더 안 math.ttf = NotoSansMath-Regular, sym2.ttf = NotoSansSymbols2-Regular (모두 google/fonts, OFL)
# 대본이나 화면 문구에 새 글자가 생기면 다시 돌린다.
import sys, re, pathlib, json
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer
from fontTools import subset
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.pens.transformPen import TransformPen

repo = pathlib.Path(sys.argv[1]); dl = pathlib.Path(sys.argv[2]); out = repo / "unity/Assets/_Project/Resources/Fonts"
chars = set(chr(c) for c in range(0x20, 0x7F))
# KS X 1001 완성형 한글 2350자 (EUC-KR 0xB0A1~0xC8FE)
for hi in range(0xB0, 0xC9):
    for lo in range(0xA1, 0xFF):
        try: chars.add(bytes([hi, lo]).decode("euc-kr"))
        except UnicodeDecodeError: pass
# 실제로 쓰는 글자 전부(대본 + 코드 문자열)
for p in list((repo / "unity/Assets/_Project").rglob("*.cs")) + [repo / "unity/Assets/_Project/Resources/Content/script.json"]:
    chars.update(p.read_text(encoding="utf-8"))
chars.update("“”‘’…·「」『』○×✓▶Ⅱ☎←→↑↓◀%")
chars = {c for c in chars if ord(c) >= 0x20}
extra = {"↺": dl / "math.ttf", "✕": dl / "sym2.ttf", "⠿": dl / "sym2.ttf"}

for weight, name in [(500, "NotoSansKR-Medium"), (700, "NotoSansKR-Bold")]:
    f = TTFont(dl.parent / "nskr.ttf")
    f = instancer.instantiateVariableFont(f, {"wght": weight})
    opts = subset.Options(); opts.layout_features = ["*"]; opts.name_IDs = ["*"]; opts.notdef_outline = True
    s = subset.Subsetter(opts); s.populate(text="".join(chars)); s.subset(f)
    cmap_tables = [t for t in f["cmap"].tables if t.isUnicode()]
    glyf, hmtx = f["glyf"], f["hmtx"]
    for ch, src_path in extra.items():
        src = TTFont(src_path); scm = src.getBestCmap(); gname = scm[ord(ch)]
        gs = src.getGlyphSet()
        pen = TTGlyphPen(None)
        gs[gname].draw(pen)
        new = f"x_{ord(ch):04X}"
        g = pen.glyph()
        order = f.getGlyphOrder() + [new]
        f.setGlyphOrder(order)
        glyf.glyphs[new] = g
        if hasattr(glyf, "glyphOrder"): glyf.glyphOrder = order
        g.recalcBounds(glyf)
        hmtx.metrics[new] = (src["hmtx"].metrics[gname][0], getattr(g, "xMin", 0))
        for t in cmap_tables: t.cmap[ord(ch)] = new
        if "vmtx" in f: f["vmtx"].metrics[new] = (1000, 0)
    f["maxp"].numGlyphs = len(f.getGlyphOrder())
    for t in ("STAT", "MVAR", "HVAR", "VVAR"):
        if t in f: del f[t]
    out.mkdir(parents=True, exist_ok=True)
    f.save(out / f"{name}.ttf")
    print(name, (out / f"{name}.ttf").stat().st_size, "chars", len(chars))
