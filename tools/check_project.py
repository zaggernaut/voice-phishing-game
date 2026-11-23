#!/usr/bin/env python3
"""합치기 전에 자동으로 도는 검사 (GitHub Actions 의 unity-check). 내 컴퓨터에서도: python3 tools/check_project.py

1. .meta 짝 맞추기  : unity/Assets 아래 모든 파일·폴더에 .meta 가 있고, 주인 없는 .meta 가 없어야 한다.
                     (.meta 를 빼먹고 올리면 다른 사람 컴퓨터에서 연결이 끊어져 Missing 이 된다)
2. GUID 중복 없음    : 파일을 복사해서 .meta 까지 복사하면 같은 GUID 가 생겨 에셋이 뒤섞인다.
3. script.json 검사 : 테마 5 × 라운드 3 × 대사 5, 라운드마다 사기꾼 1 · 끊는 행동 2, 위험 구절이 대사 안에 있음.
4. 올리면 안 되는 것 : Library/·Temp/ 폴더, .env, 50MB 넘는 일반 파일(LFS 아님).
"""
import json, pathlib, re, subprocess, sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
ASSETS = ROOT / "unity" / "Assets"
errors = []

def tracked_files():
    try:
        out = subprocess.run(["git", "ls-files", "-z"], cwd=ROOT, capture_output=True, check=True).stdout
        return [ROOT / p for p in out.decode("utf-8").split("\0") if p]
    except Exception:
        return [p for p in ROOT.rglob("*") if p.is_file() and ".git" not in p.parts]

files = tracked_files()
asset_files = [p for p in files if ASSETS in p.parents]

# 1) .meta 짝
present = set(asset_files)
dirs = set()
for p in asset_files:
    for d in p.parents:
        if d == ASSETS or ASSETS not in d.parents:
            break
        dirs.add(d)
for p in list(present) + sorted(dirs):
    if p.suffix == ".meta" or p.name.startswith("."):
        continue
    meta = p.with_name(p.name + ".meta")
    if meta not in present:
        errors.append(f"[meta 없음] {meta.relative_to(ROOT)}  ← Unity 를 한 번 열어 .meta 를 만든 뒤 같이 커밋하세요.")
for m in present:
    if m.suffix != ".meta":
        continue
    owner = m.with_name(m.name[:-5])
    if owner not in present and owner not in dirs:
        errors.append(f"[주인 없는 meta] {m.relative_to(ROOT)}  ← 지운 파일의 .meta 도 같이 지우세요.")

# 2) GUID 중복
seen = {}
for m in present:
    if m.suffix != ".meta":
        continue
    g = re.search(r"^guid: ([0-9a-f]{32})", m.read_text(encoding="utf-8", errors="ignore"), re.M)
    if not g:
        errors.append(f"[GUID 없음] {m.relative_to(ROOT)}")
        continue
    if g.group(1) in seen:
        errors.append(f"[GUID 중복] {m.relative_to(ROOT)} 와 {seen[g.group(1)]}  ← 복사한 .meta 를 지우고 Unity 가 새로 만들게 하세요.")
    seen[g.group(1)] = m.relative_to(ROOT)

# 3) script.json
sj = ASSETS / "_Project/Resources/Content/script.json"
try:
    data = json.loads(sj.read_text(encoding="utf-8"))
    themes = data["themes"]
    if not data.get("motto"):
        errors.append("[대본] motto 가 비었어요")
    if [t["id"] for t in themes] != ["pros", "bank", "card", "deli", "pub"]:
        errors.append("[대본] 테마 id 는 pros, bank, card, deli, pub 순서여야 해요")
    for t in themes:
        if len(t["rounds"]) != 3:
            errors.append(f"[대본] {t['id']}: 라운드 3개가 아니에요")
        for r in t["rounds"]:
            q = f"{t['id']} R{r['index']}"
            kinds = [l["kind"] for l in r["lines"]]
            if len(kinds) != 5 or kinds.count("scam") != 1 or kinds.count("hangup") != 2:
                errors.append(f"[대본] {q}: 대사 5줄 / 사기꾼 1 / 끊는 행동 2 가 아니에요 {kinds}")
            for l in r["lines"]:
                if l["kind"] == "scam" and (not l["danger"] or l["danger"] not in l["text"]):
                    errors.append(f"[대본] {q}: 위험 구절이 대사 안에 없어요")
            if not r.get("situation") or not r.get("explanation"):
                errors.append(f"[대본] {q}: 상황 안내나 해설이 비었어요")
        if len(t["aftercare"]["cards"]) != 3:
            errors.append(f"[대본] {t['id']}: 사후 대처 카드가 3장이 아니에요")
except Exception as e:
    errors.append(f"[대본] script.json 을 읽지 못했어요: {e}")

# 4) 올리면 안 되는 것
lfs = set()
try:
    out = subprocess.run(["git", "lfs", "ls-files", "-n"], cwd=ROOT, capture_output=True, text=True).stdout
    lfs = {ROOT / l.strip() for l in out.splitlines() if l.strip()}
except Exception:
    pass
for p in files:
    rel = p.relative_to(ROOT)
    parts = rel.parts
    if len(parts) > 1 and parts[0] == "unity" and parts[1] in ("Library", "Temp", "Obj", "Logs", "UserSettings", "Build", "Builds"):
        errors.append(f"[올리면 안 됨] {rel}  ← Unity 가 만드는 폴더예요")
    if p.name == ".env" or (p.name.startswith(".env.") and p.name != ".env.example"):
        errors.append(f"[올리면 안 됨] {rel}  ← 비밀 키 파일")
    try:
        if p.exists() and p.stat().st_size > 50 * 1024 * 1024 and p not in lfs:
            errors.append(f"[너무 큼] {rel}  ← 50MB 넘는 파일은 Git LFS 로")
    except OSError:
        pass

if errors:
    print("검사 실패 {}건".format(len(errors)))
    for e in sorted(set(errors)):
        print(" -", e)
    sys.exit(1)
print(f"검사 통과: 파일 {len(asset_files)}개, meta {len(seen)}개, 대본 테마 {len(themes)}개")
