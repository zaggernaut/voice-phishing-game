# 할 일 나누기 (11/23 ~ 11/28 녹화)

> 저장소에 처음 들어왔다면: **[CONTRIBUTING.md](CONTRIBUTING.md)의 「처음 한 번」**을 먼저 하고, 아래에서 자기 이름 칸을 보세요.
> 끝낸 일은 `[ ]`를 `[x]`로 바꿔서 PR에 같이 올립니다. 막히면 GitHub Issue를 열고 담당자를 적어 주세요.

지금 상태(11/23): **에셋이 하나도 없어도 게임 전체가 끝까지 돕니다.** 캐릭터는 캡슐, 음성은 자막 시간만큼 기다림으로 대신합니다.
각자 자기 폴더에 파일을 넣으면 그 부분만 진짜로 바뀝니다. 코드 연결은 이미 되어 있습니다.

## 하루 단위 목표

| 날짜 | 목표 | 확인 방법 |
| --- | --- | --- |
| 11/23 (월) | 저장소·Unity 설치, 메뉴 「처음 설정」, Play로 캡슐 버전 한 판 | 검찰 테마 3라운드 + 사후 대처 + 결과까지 |
| 11/24 (화) | 검찰 테마 진짜 에셋 1벌: 캐릭터 1명 + 걷기·말하기, 음성 15줄 | Play에서 검찰 캐릭터가 걸어 들어오고 말함 |
| 11/25 (수) | 5테마 캐릭터·음성 전부, 해설·사후 대처 문구 확정 | 메뉴 「대본·음성 검사」 빠진 파일 0개 |
| 11/26 (목) | 다듬기(방 배경, 조명, 공개 동작), WebGL 빌드 → 휴대폰에서 열기 | itch.io 비공개 링크로 휴대폰 가로 화면 한 판 |
| 11/27 (금) | 리허설 녹화 2번, 고칠 것 목록 → 고치기 | 녹화본 팀 확인 |
| 11/28 (토) | **데모 영상 녹화** (PC, 시연 모드 F1) | 영상 파일 |

## 승재 — 흐름·화면·통합 (`Scripts/Core` `Flow` `UI` `Editor`, `Main.unity`)

- [ ] Unity 6 LTS 설치 → `unity/` 폴더 열기 → 메뉴 「누가 사기꾼 → 1. 처음 설정」 → 생긴 `ProjectSettings/`, `Packages/packages-lock.json`, `Main.unity` 커밋 (**제일 먼저, 다른 사람은 이걸 받은 뒤 시작**)
- [ ] Play로 한 판 끝까지 → Console 빨간 오류가 있으면 고치기 (코드는 Unity 없이 작성돼서 처음 열 때 작은 오류가 있을 수 있음)
- [ ] Window → General → Test Runner → EditMode → Run All 통과
- [ ] 화면 크기 다듬기: 1920×1080, 2400×1080(휴대폰) 두 가지 Game 창 크기에서 글자가 잘리지 않는지
- [ ] 강주희 캐릭터가 들어오면 카메라 위치(`GameRoot.SetupCamera`)와 이름표 높이 맞추기
- [ ] 11/26 WebGL 빌드, itch.io 비공개 업로드
- [ ] PR 리뷰·합치기 (main 에 합치는 사람 = 승재)

## 강주희 — 캐릭터·방 (`Art/`, `Resources/Stage/`, `Scripts/Stage/`)

- [ ] CONTRIBUTING 「처음 한 번」 + 연습 씬 `Scenes/Sandbox_주희.unity` 만들기 (빈 오브젝트 이름 `NoGameRoot` 넣기)
- [ ] 검찰 캐릭터 5명 `Art/char_pros_1~5.fbx` 가져오기 → Inspector Rig 탭 → Animation Type = Humanoid → Apply
- [ ] Mixamo 동작 5개 `anim_idle / talk / walk / nod / reveal` (Without Skin) → 같은 방법으로 Humanoid
- [ ] `Art/Char.controller` 만들기: 파라미터 `Walk`(Bool) `Talk`(Bool) `Nod`(Trigger) `Reveal`(Trigger), 상태 idle↔walk↔talk, Any State→nod·reveal
- [ ] 프리팹 `Resources/Stage/Char_pros_1` ~ `Char_pros_5.prefab` (발밑 원점, 앞 +Z, 자리 = 화면 왼쪽부터) → Main 씬 Play 하면 캡슐 대신 이 캐릭터들이 나옴
- [ ] 나머지 4테마 `Char_bank_1~5 / card / deli / pub` (5개가 없으면 `Char_{테마}` 하나로도 돈다)
- [ ] (선택) 방 `Resources/Stage/Room.prefab` + 문 경첩 빈 오브젝트 `DoorHinge`
- 자세한 규칙: [Resources/Stage/README.md](unity/Assets/_Project/Resources/Stage/README.md), [Art/README.md](unity/Assets/_Project/Art/README.md)

## 이지원 — 대사·음성 (`Resources/Audio/`, `Resources/Content/`, `Scripts/Content/`, `tools/content_extra.json`)

- [ ] **해설 15줄·사후 대처 카드 확인**: `tools/content_extra.json` 에서 `explanationsDraft`·`aftercareDraft` 가 `true` 인 곳은 초안. 고친 뒤 `false` 로 바꾸고 `python3 tools/build_script_json.py docs/source/대사대본_v3.1.md`
- [ ] ElevenLabs로 대사 75개 (`pros_r1_s1.mp3` …), 모노 128kbps. 파일 이름 목록 = Unity 메뉴 「누가 사기꾼 → 2. 대본·음성 검사」의 Console 출력
- [ ] 상황 안내 15개 `_sit`, 고정 안내 6개 `sys_*`, 사후 대처 안내 5개 `_care`
- [ ] (팀 결정 후) 해설 15개 `_exp`
- [ ] mp3 를 `Resources/Audio/`에 넣고 메뉴 「3. 음성 가져오기 설정 맞추기」
- [ ] 같은 테마 5명 목소리는 서로 구별되게(성별·나이·속도). 사기꾼만 튀는 목소리는 피하기(정답 힌트가 됨)
- ElevenLabs API 키는 저장소에 절대 넣지 않습니다.

## 도와줄 사람(누구든) — 다른 사람 파일과 안 겹치는 일

아래는 혼자 끝낼 수 있고 다른 사람 폴더를 건드리지 않는 일입니다. 시작할 때 Issue에 「제가 할게요」를 남겨 주세요.

- [ ] **플레이 테스트**: 캡슐 버전으로 5테마 한 판씩 → 이상한 점을 Issue로 (화면 ID + 무엇이 + 어떻게). 코드는 안 고쳐도 됨
- [ ] **사실 확인**: 해설·사후 대처 문구의 기관 이름·번호(1332, 112, 엠세이퍼, 어카운트인포, 3영업일)가 맞는지 출처 링크와 함께 Issue로
- [ ] **녹화 대본**: 11/28 데모 영상 순서(어느 테마, 어느 라운드에서 정답·오답을 보여 줄지)를 `docs/demo-script.md` 로
- [ ] **휴대폰 확인**: 11/26 빌드가 나오면 안드로이드·아이폰 가로 화면에서 한 판, 글자 크기·버튼 크기 캡처
- [ ] **효과음**(선택): 문 열림, 정답, 오답 mp3 3개를 `Resources/Audio/sfx_door.mp3 sfx_correct.mp3 sfx_wrong.mp3` 로 (코드 연결은 승재)
