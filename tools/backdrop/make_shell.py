# 게임 방(바닥·천장·옆벽) 그림 만들기: 빈 방 굽기에서 이음매 근처 색을 재서, 원본 무늬에 곱해 맞춘다.
"""굽기 결과(tools/backdrop/out) → 게임 그림(Resources/Stage/Backdrop). 사용법은 README.md.
빈 방 굽기에서 이음매 근처 색을 재서 바닥·옆벽·천장 무늬에 곱해, 뒷벽 그림과 색이 이어지게 맞춘다.
"""
import json, pathlib, sys
import numpy as np
from PIL import Image, ImageDraw

HERE = pathlib.Path(__file__).resolve().parent
SRC = HERE / "out"
DST = HERE.parent.parent / "unity/Assets/_Project/Resources/Stage/Backdrop"
TH = {'pros': dict(floor='office', wall='#eceeef', skirt='#8a8e93', ceil='#e9e8e3', depth=4.7),
      'bank': dict(floor='porcelain', wall='#e8e6e1', skirt='#8e9092', ceil='#e9e8e3', depth=3.3),
      'card': dict(floor='carpet', wall='#e6e1d7', skirt='#77736c', ceil='#e9e8e3', depth=4.4),
      'deli': dict(floor='concrete', wall='#d9dcdc', skirt='#8f9496', ceil='#d6d8d8', depth=4.8),
      'pub':  dict(floor='beige', wall='#ebe8e1', skirt='#a69e89', ceil='#e9e8e3', depth=3.5)}
TILE = {'porcelain': 2.4, 'beige': 2.4, 'carpet': 2.5, 'concrete': 6.0, 'office': 2.5}
HX, HT, WALLZ, FRONTZ = 5.2, 2.8, 2.0, -12.0        # 유니티 좌표: 옆벽 ±5.2, 천장 2.8, 뒷벽 안쪽 면 z=2, 방 앞 끝 z=-12
WALL_U = 2.0                                          # 옆벽 무늬 한 장 = 2m (앞뒤 방향)
rng = np.random.default_rng(7)
hexc = lambda h: np.array([int(h[i:i+2], 16) for i in (1, 3, 5)], float)
med = lambda a: np.median(a.reshape(-1, 3), axis=0)
out = {}
only = sys.argv[1].split(',') if len(sys.argv) > 1 else list(TH)
for t, c in TH.items():
    if t not in only: continue
    e = np.asarray(Image.open(SRC / f'{t}_empty.png').convert('RGB'), float); H, W, _ = e.shape
    floor_s = med(e[H - 5:H - 1, int(W * .15):int(W * .85)])
    ceil_s = med(e[1:5, int(W * .15):int(W * .85)])
    wall_s = med(np.concatenate([e[int(H * .35):int(H * .6), 1:9], e[int(H * .35):int(H * .6), W - 9:W - 1]]))
    ft = np.asarray(Image.open(SRC / f'{t}_floortex.png').convert('RGB'), float)
    f_floor = floor_s / med(ft); f_wall = wall_s / hexc(c['wall']); f_ceil = ceil_s / hexc(c['ceil'])
    # 바닥: 무늬 한 장(반복)
    Image.fromarray(np.clip(ft * f_floor, 0, 255).astype(np.uint8)).save(DST / f'{t}_floor.jpg', quality=92)
    # 옆벽: 가로(앞뒤) 2m 반복, 세로 = 바닥~천장 전체, 아래 10cm 걸레받이
    S = 512; wa = np.ones((S, S, 3)) * hexc(c['wall']) + rng.uniform(-6, 6, (S, S, 1))
    sk = int(round(S * .1 / HT)); wa[S - sk:] = hexc(c['skirt']) + rng.uniform(-4, 4, (sk, S, 1)); wa[S - sk - 1] = hexc(c['skirt']) * .8
    Image.fromarray(np.clip(wa * f_wall, 0, 255).astype(np.uint8)).save(DST / f'{t}_wall.jpg', quality=92)
    # 천장: 전체 한 장(x -5.2~5.2, z -12~2). 60cm 격자는 굽기와 같은 자리, 조명판은 하얗게
    N = 2048; L = c['depth']; ppx = N / (2 * HX); ppz = N / (WALLZ - FRONTZ)
    base = np.ones((N, N, 3)) * hexc(c['ceil']) + rng.uniform(-5, 5, (N, N, 1))
    img = Image.fromarray(np.clip(base, 0, 255).astype(np.uint8)); d = ImageDraw.Draw(img, 'RGBA')
    lw = max(2, round(.0234 * ppx))
    for k in range(int(2 * HX / .6) + 2):
        x = k * .6 * ppx; d.rectangle([x - lw / 2, 0, x + lw / 2, N], fill=(150, 150, 145, 230))
    zn = 0.0
    k0 = int(np.ceil(L / .6))
    for k in range(k0, k0 + int((WALLZ - FRONTZ) / .6) + 2):
        zn = -L + k * .6                                   # 굽기 격자: (zn + L) 이 0.6 의 배수 (zn = 뒷벽에서 카메라 쪽으로 잰 거리)
        y = zn * ppz                                        # 그림 맨 위(행 0) = 뒷벽 쪽
        d.rectangle([0, y - lw / 2, N, y + lw / 2], fill=(150, 150, 145, 230))
    arr = np.asarray(img, float) * f_ceil
    img = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8)); d = ImageDraw.Draw(img)
    k = 0
    while True:
        zc = -L + .9 + 2.4 * k; k += 1
        if zc > WALLZ - FRONTZ: break
        if zc - .59 < .05: continue
        for xc in (-4.2, -2.1, 0, 2.1, 4.2):
            x0, x1 = (xc - .29 + HX) * ppx, (xc + .29 + HX) * ppx; y0, y1 = (zc - .59) * ppz, (zc + .59) * ppz
            d.rectangle([x0, y0, x1, y1], fill=(255, 253, 246))
    img.save(DST / f'{t}_ceil.jpg', quality=90)
    Image.open(SRC / f'{t}_back.png').convert('RGB').save(DST / f'{t}_back.jpg', quality=90, subsampling=0)
    out[t] = dict(floorTile=TILE[c['floor']], wallTile=WALL_U, f_floor=f_floor.round(3).tolist(), f_wall=f_wall.round(3).tolist(), f_ceil=f_ceil.round(3).tolist(),
                  floor_s=floor_s.round(1).tolist(), ceil_s=ceil_s.round(1).tolist(), wall_s=wall_s.round(1).tolist())
    print(t, out[t])
json.dump(out, open(SRC / "shell.json", "w"), indent=1)
table = {"_comment": "ThemeRoom 이 읽음(12-04). floorTile = 바닥 무늬 한 장이 덮는 길이(m), wallTile = 옆벽 무늬 한 장의 앞뒤 길이(m). tools/backdrop/make_shell.py 가 만든다.",
         "wallTile": WALL_U, "themes": [{"id": t, "floorTile": TILE[c["floor"]]} for t, c in TH.items()]}
(DST / "backdrops.json").write_text(json.dumps(table, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
