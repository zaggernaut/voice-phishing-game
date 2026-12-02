# 화면 44개 ↔ 코드 위치

화면 설명의 원본은 FigJam 화면 흐름도(명세 카드)입니다. 이 표는 「그 화면을 어느 코드가 그리는지」를 찾는 용도입니다.
상태 = `GameFlow.State`(Scripts/Flow/GameState.cs). 덮개(B-3, Q-1, R)는 상태가 아니라 `PauseState`의 「멈춘 이유」입니다.

| 화면 ID | 무엇 | 상태 | 그리는 코드 | 구현 |
| --- | --- | --- | --- | --- |
| L-0 | 불러오는 중(진행 막대) | Loading | `UI/MenuViews.cs` LoadingView | ✅ |
| L-1 | 불러오기 실패 + [다시 시도] | Loading | LoadingView.SetFailed(true) | ✅ |
| R-0 | 처음부터 세로 화면 → 「휴대폰을 옆으로 눕혀 주세요」 | (덮개) | OverlayViews.Rotate | ✅ |
| R-1 | 게임 중 세로로 돌림 → 멈춤 + 덮개 | (덮개) | OverlayViews.Rotate + PauseState.Rotate | ✅ |
| S01 | 제목, 한 줄 목표, [시작] | Start | StartView | ✅ |
| T-1 | 테마 카드 5장(손에 든 카드처럼 부채꼴, 12-02), [시작하기] 꺼짐(평평한 회색) | ThemeSelect | ThemeSelectView.Refresh(null) | ✅ |
| T-2 | 고른 카드가 위로 올라오고 노란 테두리 + ✓, [시작하기] 켜짐 | ThemeSelect | Refresh(선택) | ✅ |
| T-3 | 끝낸 테마에 「완료 n/3」 | ThemeSelect | Refresh + SessionRecord | ✅ |
| T-4 | 끝낸 테마를 고르면 「다시 도전」 | ThemeSelect | Refresh(끝낸 테마) | ✅ |
| E-1 | 「라운드 n」 + 닫힌 문 (섞기는 여기서) | Intro | GameFlow.RoundRoutine, HudView.ShowBanner | ✅ |
| E-2 | 문 열림 | Intro | IStage.PlayEntrance | ✅ (가짜 문) |
| E-3 | 다섯 명이 걸어 들어옴 | Intro | IStage.PlayEntrance | ✅ (캡슐) |
| E-4 | 이름표(머리 위) + 고정 안내 + 상황 안내(글자) + 5초 세기(오른쪽 큰 숫자, 12-02), 화면을 누르면 바로 시작 | Intro | PeopleTagsView(Names) + Hud | ✅ |
| B-1-1~5 | n번 발언(자막, 진행 점, 전화 아이콘, [↺ 다시 듣기][Ⅱ 일시정지]) | Speaking | GameFlow.SpeakRoutine, HudView.SetSubtitle(Speaking) | ✅ |
| B-2 | 다시 듣는 중 | Speaking | SpeakRoutine(replayRequested) | ✅ |
| B-3 | 일시정지 덮개 [▶ 계속하기] | (덮개) | OverlayViews.Pause + PauseState.User | ✅ |
| B-4 | 소리 실패 → 주황 띠 + 큰 자막 + 글자 수×0.3초 | Speaking | SpeakRoutine(done == false) | ✅ (F2로 확인) |
| C-1 | 고르기: 다섯 명 + 각자 대사 계속 표시, [확인](총 모양, 12-02) 꺼짐 = 회색 총 | Choose | ChooseRoutine, PeopleTagsView(Choose) | ✅ |
| C-2 | 한 명 고름(체크), [확인] 켜짐 | Choose | GameFlow.OnPick | ✅ |
| C-3 | 다른 사람으로 바꿈(같은 사람 다시 눌러도 해제 안 됨) | Choose | OnPick | ✅ |
| C-4 | 고르기 전 [▶ 다시 듣기] → 그 사람 대사 상자가 노랗게 + 「☎ 다시 듣는 중」(아래 자막 상자 없음, 12-02) | Choose | ChooseRoutine(chooseReplaySlot) | ✅ |
| C-5 | 고른 뒤 [▶ 다시 듣기] (선택 유지) | Choose | 같음 | ✅ |
| D-0 | 「정답을 확인하고 있어요…」 1.5초 | Judging | RoundRoutine | ✅ |
| D-1 | 정답 (라운드 1·2) + 위험 구절 + 해설 → [다음] → 고정 문구 크게 (두 단계). D-1~D-4 공통: 머리 위 사람마다 [보기] → 채점 판 해설 자리에 그 사람 대사, [닫기]로 돌아감 | Result | `UI/ResultViews.cs` RoundResultView | ✅ |
| D-2 | 오답 (라운드 1·2) + 「사기꾼은 ○○ n이었어요」 | Result | 같음 | ✅ |
| D-3 | 정답 (라운드 3) → [이미 속았다면?] | Result | 같음 | ✅ |
| D-4 | 오답 (라운드 3) → [이미 속았다면?] | Result | 같음 | ✅ |
| H-0 | 「3라운드가 끝났어요!」 + 테마별 상황 + [시작하기] | AftercareIntro | `UI/AftercareView.cs` ShowIntro | ✅ |
| H-1 | 빈 칸 3 + 섞인 카드 3 | Aftercare | StartBoard | ✅ |
| H-2 | 카드를 끄는 중(원래 자리 표시) | Aftercare | OnMove | ✅ |
| H-3 | 빈 칸 위 → 파란 표시 | Aftercare | RefreshBoard | ✅ |
| H-4 | 칸 밖에서 놓음 → 제자리로 미끄러짐 | Aftercare | Tick | ✅ |
| H-5 | 1장 놓음 [초기화] 켜짐 | Aftercare | RefreshBoard | ✅ |
| H-6 | 2장 놓음 | Aftercare | 같음 | ✅ |
| H-7 | 3장 놓음 [확인] 켜짐 | Aftercare | 같음 | ✅ |
| H-10 | 찬 칸 위 → 주황 「바꾸기」 → 자리 바꿈 | Aftercare | PlaceInto | ✅ |
| H-8 | 「올바른 순서예요!」 | AftercareResult | ShowResult(true) | ✅ |
| H-9 | 「순서가 조금 달라요.」 내 순서 / 올바른 순서 비교 | AftercareResult | ShowResult(false) | ✅ |
| G-e | 테마 결과(○/×, 위험 구절 3개 다시 보기) [처음으로][다른 테마]. 라운드 칸이 효과음과 함께 하나씩 나오고, 위험 구절·버튼이 마지막에 올라옴 | ThemeResult | ThemeResultView | ✅ |
| Q-1 | 「연습을 그만둘까요?」 [계속하기][그만두기] | (덮개) | OverlayViews.Quit + PauseState.Quit | ✅ |

## 소리 (`Scripts/Content/GameSound.cs`, 12-02)

| 언제 | 소리 | 파일 (`Resources/Audio/`) |
| --- | --- | --- |
| T-1부터 모든 화면(대사를 듣는 B, E-4 세기, 음성이 나오는 동안은 꺼짐) | 배경음악, 작게(0.35) | `bgm_main` |
| E-4 5초 세는 동안(끝나거나 화면을 누르면 멈춤) | 전화벨 | `sfx_ring` |
| 버튼·테마 카드를 누르는 순간 | 클릭 | `sfx_click` |
| C-2·C-3 조준경으로 사람을 누름 | 장전 「철컥」 | `sfx_reload` |
| C 의 [확인] = 총 모양 버튼(`UI/GunButton.cs`), 클릭 소리 대신 | 총소리 | `sfx_shot` |
| D-1·D-3 정답, G-e 맞힌 라운드 칸 | 정답 | `sfx_correct` |
| D-2·D-4 오답, G-e 틀린 라운드 칸 | 오답 | `sfx_wrong` |
| H 끌기 시작 | 「스르륵」 | `sfx_card_pick` |
| H 카드가 칸에 들어감(끌어서 놓음 / 눌러서 넣음은 손을 떼자마자, 바꾸기도 한 번) | 「톡」 | `sfx_card_drop` |
| H 카드가 제자리로(칸 밖에 놓음 / 칸에 있는 카드를 누름) | 가벼운 「슥」 | `sfx_card_return` |

- L·S01 에서는 소리가 없다(첫 소리는 [시작]을 누른 뒤). 배경음악은 음성이 끝나고 0.8초 뒤 1.5초에 걸쳐 다시 커진다.
- 일시정지·그만두기·세로 돌림 동안은 배경음악도 멈춘다. 크기는 `GameSound.cs` 맨 위 숫자만 고친다.

## 시간 규칙 (`Scripts/Core/Timing.cs`)

E-1 2초 · E-2 1초 · E-3 2.5초 · E-4 5초 세기(누르면 바로) · 발언 사이 1.5초 · D-0 1.5초 · 자막만 = max(4초, 글자 수×0.3초) · 재안내 20초 뒤, 그 뒤 40초마다 최대 3번(C-1, H-0, H-1).
