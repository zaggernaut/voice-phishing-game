#!/usr/bin/env python3
"""대사 대본(markdown) → unity/Assets/_Project/Resources/Content/script.json

사용: python3 tools/build_script_json.py docs/source/대사대본_v3.1.md
대본 형식: '## 테마 N · 이름' / '### 라운드 n · ... — 사기꾼 k번' / '상황 안내: “...”' / 표 행 '| 순서 | 대사 | 판정 · 역할 | 근거 |'
해설·사후 대처는 tools/content_extra.json 에서 합칩니다(대본에 없어서).
"""
import json, re, sys, pathlib

ROOT = pathlib.Path(__file__).resolve().parent.parent
OUT = ROOT / "unity/Assets/_Project/Resources/Content/script.json"
EXTRA = ROOT / "tools/content_extra.json"
THEME_CODES = {"검찰·경찰": "pros", "은행·대출": "bank", "카드사": "card", "택배·등기": "deli", "공공기관": "pub"}

def main(src):
    extra = json.loads(EXTRA.read_text(encoding="utf-8"))
    text = pathlib.Path(src).read_text(encoding="utf-8")
    themes, theme, rnd = [], None, None
    for raw in text.splitlines():
        line = raw.strip()
        m = re.match(r"^## 테마 \d+ · ([^(]+)", line)
        if m:
            name = m.group(1).strip()
            code = THEME_CODES[name]
            ex = extra["themes"][code]
            care = dict(ex["aftercare"])
            # JsonUtility 는 int[][] 를 못 읽으므로 [{"v": [...]}] 모양으로 바꾼다
            care["altOrders"] = [{"v": o} for o in care.get("altOrders", [])]
            theme = {"id": code, "name": name, "job": ex["job"], "summary": ex["summary"],
                     "rounds": [], "aftercare": care}
            themes.append(theme); rnd = None; continue
        if line.startswith("## "):
            theme = None; continue
        m = re.match(r"^### 라운드 (\d+) · (.+?) — 사기꾼 (\d)번", line)
        if m and theme is not None:
            n = int(m.group(1))
            rnd = {"index": n, "ring": m.group(2).strip(), "scamLine": int(m.group(3)),
                   "situation": "", "explanation": extra["themes"][theme["id"]]["explanations"][n - 1],
                   "lines": []}
            theme["rounds"].append(rnd); continue
        if rnd is None:
            continue
        m = re.match(r"^상황 안내: [“\"](.+)[”\"]$", line)
        if m:
            rnd["situation"] = m.group(1); continue
        m = re.match(r"^\| (\d) \| (.+?) \| (진짜|사기) · ([^|]+?) \|", line)
        if m:
            no, body, verdict, role = int(m.group(1)), m.group(2), m.group(3), m.group(4).strip()
            danger = "".join(re.findall(r"\*\*(.+?)\*\*", body))
            plain = body.replace("**", "")
            if verdict == "사기":
                kind = "scam"
            elif role.startswith("끊는"):
                kind = "hangup"
            else:
                kind = "info"
            rnd["lines"].append({"no": no, "text": plain, "kind": kind, "danger": danger})
    validate(themes)
    data = {"version": "3.1", "motto": extra["motto"], "themes": themes}
    OUT.parent.mkdir(parents=True, exist_ok=True)
    OUT.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"wrote {OUT.relative_to(ROOT)}: {len(themes)} themes, {sum(len(t['rounds']) for t in themes)} rounds")

def validate(themes):
    assert len(themes) == 5, len(themes)
    for t in themes:
        assert len(t["rounds"]) == 3, t["id"]
        for r in t["rounds"]:
            kinds = [l["kind"] for l in r["lines"]]
            assert len(kinds) == 5, (t["id"], r["index"])
            assert kinds.count("scam") == 1 and kinds.count("hangup") == 2, (t["id"], r["index"], kinds)
            scam = next(l for l in r["lines"] if l["kind"] == "scam")
            assert scam["no"] == r["scamLine"] and scam["danger"], (t["id"], r["index"])
            assert r["situation"], (t["id"], r["index"])
        assert len(t["aftercare"]["cards"]) == 3

if __name__ == "__main__":
    main(sys.argv[1])
