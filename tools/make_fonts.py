# 글꼴 줄이기: 게임에서 쓰는 글자만 남긴 글꼴 3개를 만든다.
#   - GameSans-Medium·Bold : 자막·해설·안내(본문, 12-03) — Pretendard Medium/Bold 를 줄인 판.
#     Pretendard 는 OFL 예약 이름(Reserved Font Name)이 있어서 고친 글꼴 이름을 GameSans 로 바꾼다.
#   - GameRound-ExtraBold : 제목·버튼·이름표(게임 글꼴, 12-02) — 나눔스퀘어라운드 ExtraBold 를 줄인 판.
#     OFL 규칙(고친 글꼴은 원래 예약 이름을 쓰지 않음)에 따라 글꼴 이름을 GameRound 로 바꾼다.
#   빠진 기호는 다른 글꼴에서 옮겨 붙인다: ↺ = Noto Sans Math, ✕ ⠿ = Noto Sans Symbols 2, ☎ = Noto Sans KR(Pretendard 에만), ✓ = Noto Sans KR(나눔스퀘어라운드에만)
#   글꼴마다 단위(unitsPerEm)가 달라서(Pretendard 2048, Noto 1000) 옮길 때 크기를 맞춘다.
# 사용: pip install fonttools && python3 tools/make_fonts.py <저장소 경로> <받은 글꼴 폴더>
#   받은 글꼴 폴더/../nskr.ttf = NotoSansKR[wght].ttf, 폴더 안 math.ttf = NotoSansMath-Regular, sym2.ttf = NotoSansSymbols2-Regular (모두 google/fonts, OFL)
#   폴더 안 Pretendard-Medium.ttf·Pretendard-Bold.ttf = github.com/orioncactus/pretendard 릴리스 zip 의 public/static/alternative/ (OFL)
#   폴더 안 nsr.ttf = NanumSquareRoundEB.ttf (네이버 나눔글꼴, OFL). 없으면 나눔스퀘어라운드는 건너뛴다.
# 대본이나 화면 문구에 새 글자가 생기면 다시 돌린다.
import sys, pathlib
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


def subset_font(f):
    opts = subset.Options(); opts.layout_features = ["*"]; opts.name_IDs = ["*"]; opts.notdef_outline = True
    s = subset.Subsetter(opts); s.populate(text="".join(chars)); s.subset(f)


def add_glyph(f, ch, src):
    """src 글꼴의 ch 모양을 f 에 붙인다(이미 있으면 덮어쓰지 않음)."""
    cmap_tables = [t for t in f["cmap"].tables if t.isUnicode()]
    if any(ord(ch) in t.cmap for t in cmap_tables):
        return
    glyf, hmtx = f["glyf"], f["hmtx"]
    scm = src.getBestCmap(); gname = scm[ord(ch)]
    gs = src.getGlyphSet()
    k = f["head"].unitsPerEm / src["head"].unitsPerEm  # 단위가 다르면 크기를 맞춘다
    pen = TTGlyphPen(None)
    gs[gname].draw(TransformPen(pen, (k, 0, 0, k, 0, 0)) if k != 1 else pen)
    new = f"x_{ord(ch):04X}"
    g = pen.glyph()
    order = f.getGlyphOrder() + [new]
    f.setGlyphOrder(order)
    glyf.glyphs[new] = g
    if hasattr(glyf, "glyphOrder"): glyf.glyphOrder = order
    g.recalcBounds(glyf)
    hmtx.metrics[new] = (round(src["hmtx"].metrics[gname][0] * k), getattr(g, "xMin", 0))
    for t in cmap_tables: t.cmap[ord(ch)] = new
    if "vmtx" in f: f["vmtx"].metrics[new] = (f["head"].unitsPerEm, 0)


def rename(f, family, style):
    """글꼴 안의 이름(name 표)을 바꾼다."""
    full, ps = f"{family} {style}", f"{family}-{style}"
    for rec in f["name"].names:
        if rec.nameID in (1, 16): rec.string = family
        elif rec.nameID in (2, 17): rec.string = style
        elif rec.nameID == 3: rec.string = f"{ps};made-by-make_fonts"
        elif rec.nameID == 4: rec.string = full
        elif rec.nameID == 6: rec.string = ps


def finish(f, name):
    f["maxp"].numGlyphs = len(f.getGlyphOrder())
    for t in ("STAT", "MVAR", "HVAR", "VVAR"):
        if t in f: del f[t]
    out.mkdir(parents=True, exist_ok=True)
    f.save(out / f"{name}.ttf")
    print(name, (out / f"{name}.ttf").stat().st_size, "chars", len(chars))


math, sym2 = TTFont(dl / "math.ttf"), TTFont(dl / "sym2.ttf")
extra = {"↺": math, "✕": sym2, "⠿": sym2}

noto_medium = instancer.instantiateVariableFont(TTFont(dl.parent / "nskr.ttf"), {"wght": 500})

# 1) 본문: Pretendard Medium / Bold (12-03, 예전 Noto Sans KR 대신)
for style in ["Medium", "Bold"]:
    f = TTFont(dl / f"Pretendard-{style}.ttf")
    subset_font(f)
    for ch, src in list(extra.items()) + [("☎", noto_medium)]: add_glyph(f, ch, src)
    rename(f, "GameSans", style)
    missing = sorted(c for c in chars if ord(c) > 0x20 and ord(c) not in f.getBestCmap())
    if missing: print(f"GameSans-{style} 에 없는 글자:", "".join(missing))
    finish(f, f"GameSans-{style}")

# 2) 제목·버튼: 나눔스퀘어라운드 ExtraBold (+ ✓ 는 Noto Sans KR Bold 에서)
nsr = dl / "nsr.ttf"
if nsr.exists():
    noto_bold = instancer.instantiateVariableFont(TTFont(dl.parent / "nskr.ttf"), {"wght": 700})
    f = TTFont(nsr)
    subset_font(f)
    for ch, src in list(extra.items()) + [("✓", noto_bold)]: add_glyph(f, ch, src)
    rename(f, "GameRound", "ExtraBold")
    finish(f, "GameRound-ExtraBold")
else:
    print("nsr.ttf 가 없어서 나눔스퀘어라운드는 건너뜀")
