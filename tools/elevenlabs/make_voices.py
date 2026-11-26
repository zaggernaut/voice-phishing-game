"""ElevenLabs로 대사 음성(75개) 만들기. 표준 라이브러리만 씀.

키: 환경변수 ELEVENLABS_API_KEY 또는 ~/.elevenlabs_key 파일(한 줄). 저장소에 두지 않는다.

  python3 make_voices.py voices                 # 한국어 공유 목소리 찾기(미리듣기 링크)
  python3 make_voices.py add <owner_id> <voice_id> <이름>   # 공유 목소리를 내 목소리 목록에 추가
  python3 make_voices.py gen --only pros_r1_s1,bank_r2_s3   # 샘플 몇 개만
  python3 make_voices.py gen --force                   # 75개 전부 다시 (기본값 = 게임에 쓴 설정)

목소리 배정: voices.json  {"s1": "<voice_id>", ..., "s5": "<voice_id>"} (대사 번호별),
특정 줄만 바꾸려면 {"pros_r1_s3": "<voice_id>"} 처럼 음성 ID 키를 추가(우선 적용).
"""
import argparse, json, os, pathlib, ssl, sys, time, urllib.error, urllib.parse, urllib.request

try:  # python.org 맥 Python 은 시스템 인증서를 안 써서 certifi 로 보완
    import certifi
    CTX = ssl.create_default_context(cafile=certifi.where())
except ImportError:
    CTX = None

HERE = pathlib.Path(__file__).resolve().parent
API = "https://api.elevenlabs.io"


def key():
    k = os.environ.get("ELEVENLABS_API_KEY") or ""
    p = pathlib.Path.home() / ".elevenlabs_key"
    if not k and p.exists():
        k = p.read_text().strip()
    if not k:
        sys.exit("API 키가 없어요: ~/.elevenlabs_key 파일을 만들거나 ELEVENLABS_API_KEY 를 설정하세요.")
    return k


def call(method, path, body=None, raw=False):
    req = urllib.request.Request(API + path, method=method,
                                 data=None if body is None else json.dumps(body).encode(),
                                 headers={"xi-api-key": key(), "Content-Type": "application/json"})
    for attempt in range(4):
        try:
            with urllib.request.urlopen(req, timeout=120, context=CTX) as r:
                data = r.read()
                return data if raw else json.loads(data)
        except urllib.error.HTTPError as e:
            msg = e.read().decode(errors="replace")[:500]
            if e.code in (429, 500, 502, 503) and attempt < 3:
                time.sleep(2 ** attempt * 3)
                continue
            sys.exit(f"{method} {path} 실패 {e.code}: {msg}")  # 키는 메시지에 안 들어감


def lines(script_path):
    d = json.loads(pathlib.Path(script_path).read_text(encoding="utf-8"))
    for t in d["themes"]:
        for r in t["rounds"]:
            for ln in r["lines"]:
                yield f'{t["id"]}_r{r["index"]}_s{ln["no"]}', f's{ln["no"]}', ln["text"]


def cmd_voices(a):
    q = urllib.parse.urlencode({"language": "ko", "page_size": 50, "sort": "usage_character_count_1y"})
    for v in call("GET", "/v1/shared-voices?" + q)["voices"]:
        print(f'{v["name"]} | {v.get("gender")} {v.get("age")} {v.get("accent")} | {v.get("use_case")}'
              f' | owner={v["public_owner_id"]} id={v["voice_id"]} | {v.get("preview_url")}')


def cmd_add(a):
    r = call("POST", f"/v1/voices/add/{a.owner}/{a.voice}", {"new_name": a.name})
    print("내 목록에 추가됨, voice_id =", r["voice_id"])


def cmd_gen(a):
    vmap = json.loads((HERE / "voices.json").read_text(encoding="utf-8"))
    # 읽기용 텍스트(쉼표 등)만 바꿈. 자막(script.json)은 그대로.
    tts = json.loads(pathlib.Path(a.tts_text).read_text(encoding="utf-8")) if a.tts_text else {}
    only = set(a.only.split(",")) if a.only else None
    out = pathlib.Path(a.out)
    out.mkdir(parents=True, exist_ok=True)
    s = {"stability": a.stability, "similarity_boost": 0.75, "style": a.style, "use_speaker_boost": True, "speed": a.speed}
    n = 0
    for aid, slot, text in lines(a.script):
        if only and aid not in only:
            continue
        f = out / f"{aid}.mp3"
        if f.exists() and not a.force:
            continue
        text = tts.get(aid, text)
        voice = a.voice or vmap.get(aid) or vmap[slot]
        body = {"text": text, "model_id": a.model, "voice_settings": s}
        if a.model.startswith(("eleven_v3", "eleven_v4")):
            body["language_code"] = "ko"  # v2 는 언어 고정 옵션을 받지 않음
        f.write_bytes(call("POST", f"/v1/text-to-speech/{voice}?output_format={a.format}", body, raw=True))
        n += 1
        print("만듦", f.name, len(text), "자")
    print(f"{n}개 생성 → {out}")


p = argparse.ArgumentParser()
sub = p.add_subparsers(dest="cmd", required=True)
sub.add_parser("voices").set_defaults(fn=cmd_voices)
ad = sub.add_parser("add"); ad.add_argument("owner"); ad.add_argument("voice"); ad.add_argument("name"); ad.set_defaults(fn=cmd_add)
g = sub.add_parser("gen")
g.add_argument("--script", default=str(HERE.parents[1] / "unity/Assets/_Project/Resources/Content/script.json"))
g.add_argument("--out", default=str(HERE.parents[1] / "unity/Assets/_Project/Resources/Audio"))
g.add_argument("--only")
g.add_argument("--model", default="eleven_v4")
g.add_argument("--format", default="mp3_44100_192")
g.add_argument("--stability", type=float, default=0.3)
g.add_argument("--style", type=float, default=0.1)
g.add_argument("--speed", type=float, default=0.95)  # 0.7~1.2
g.add_argument("--voice", help="모든 줄에 이 voice_id (비교용)")
g.add_argument("--tts-text", help="읽기용 텍스트 덮어쓰기 json {음성ID: 텍스트}")
g.add_argument("--force", action="store_true")
g.set_defaults(fn=cmd_gen)
a = p.parse_args()
a.fn(a)
