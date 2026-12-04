# tools/backdrop — 테마 배경 굽기 (12-04)

게임 뒷벽에 붙는 테마 그림과, 그 그림과 이어지는 바닥·옆벽·천장 무늬를 만든다.
결과는 `unity/Assets/_Project/Resources/Stage/Backdrop/` 에 들어가고, 게임에서는 `Scripts/Stage/ThemeRoom.cs` 가 붙인다.

| 테마 | 뒷벽 그림 |
| --- | --- |
| `pros` 검찰·경찰 | 경찰서 수사팀 사무실(마주 보는 책상 섬, 팀장 책상, 보호실 철창, 조사실 문) |
| `bank` 은행·대출 | 상담 창구 |
| `card` 카드사 | 상담 센터(칸막이 책상) |
| `deli` 택배·등기 | 물류창고 선반 |
| `pub` 공공기관 | 민원실 |

실제 로고·기관 마크·실제 인물은 넣지 않는다(모니터의 방패, 표어는 지어낸 것).

## 어떻게 만드나

- `themes.js` 에 테마마다 벽 뒤 공간을 3D 로 짓고(`kit.js` = 가구·재질·빛 도우미), 게임 E-4 카메라 자리
  (0, 1.6, -8.525)에서 뒷벽 사각형(가로 ±5.2m, 높이 2.8m, z = 2)만 정확히 담아 4096×1024 로 굽는다.
  그래서 그 자리에서 보면 벽 뒤로 방이 이어진 것처럼 보인다.
- 같은 빛으로 빈 방도 구워서 이음매(바닥·천장·옆벽 모서리) 색을 재고, 바닥·옆벽·천장 무늬에 곱해 색을 맞춘다.
- 카메라 자리(`Flow/CameraDirector` 의 Close)나 뒷벽 위치(`MockStage.BackWallZ`)를 바꾸면
  `kit.js` 맨 위 `ROOM`(D = 눈에서 뒷벽까지 거리)을 맞추고 다시 굽는다.

## 다시 굽기

처음 한 번:

```
cd tools/backdrop
npm install
pip install playwright numpy pillow
python -m playwright install chromium
```

굽기(테마 하나에 30초쯤):

```
python tools/backdrop/bake.py              # 5개 테마 모두 → tools/backdrop/out/
python tools/backdrop/make_shell.py        # out/ → Resources/Stage/Backdrop/*.jpg, backdrops.json
```

일부만: `python tools/backdrop/bake.py pros,bank` 다음 `python tools/backdrop/make_shell.py pros,bank`.
그림을 바꾼 뒤 Unity 를 열면 새 그림을 다시 불러온다(.meta 의 가져오기 설정은 그대로).

## 파일

- `kit.js` 방 크기(`ROOM`), 무늬, 재질, 가구, 빛 / `themes.js` 테마별 공간(`THEMES` 표)
- `bake.html` 굽는 페이지(`mode=back` 뒷벽, `empty` 빈 방, `floortex` 바닥 무늬 원본) / `bake.py` 브라우저로 돌려 저장
- `make_shell.py` 게임용 그림 만들기(이음매 색 맞추기, 천장 격자·조명판, 옆벽 걸레받이)
- `out/`, `node_modules/` 는 올리지 않는다(.gitignore)
