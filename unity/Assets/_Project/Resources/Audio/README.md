# Resources/Audio (이지원)
mp3, 모노, 128kbps. 파일 이름 = 음성 ID (확장자 빼고 코드가 찾는다).
- 대사: `{테마}_r{라운드}_s{대사번호}.mp3` 예) `pros_r1_s3.mp3` (대사 번호 = 대본 표 순서)
- 상황 안내: `{테마}_r{n}_sit.mp3`, 해설: `{테마}_r{n}_exp.mp3`, 사후 대처 안내: `{테마}_care.mp3`
- 고정 안내: `sys_guide.mp3` `sys_choose.mp3` `sys_order.mp3` `sys_correct.mp3` `sys_wrong.mp3` `sys_motto.mp3`
테마 = pros, bank, card, deli, pub. 전체 목록과 빠진 파일은 Unity 메뉴 「누가 사기꾼 → 2. 대본·음성 검사」.
파일이 없으면 게임은 자막 길이만큼 기다렸다가 넘어간다(오류 아님).

## 배경음악·효과음 (12-02, `Scripts/Content/GameSound.cs`)
이지원이 직접 고른 소리 7개 + 순서 맞추기 카드 소리 3개(Kenney CC0 녹음에서 골라 다듬음, 이지원이 5가지 샘플 중 3번 선택). 앞의 빈 부분을 자르고, 대사(Unity 에서 약 -15 LUFS)에 맞춰 크기를 다듬었다.
그래서 .meta 의 `normalize` 를 0 으로 둔다(Unity 가 크기를 다시 바꾸지 않게). 크기 조절은 `GameSound.cs` 맨 위 숫자로.

| 파일 | 쓰임 | 길이 | 원본 출처 |
| --- | --- | --- | --- |
| `bgm_main.mp3` | 배경음악(되풀이, 게임에서 0.35 크기) | 2분 57초 | (받은 사이트 적기) |
| `sfx_click.mp3` | 버튼·테마 카드 누를 때 | 0.18초 | (받은 사이트 적기) |
| `sfx_reload.mp3` | 고르기(C) 사람 누를 때 장전 | 0.66초 | (받은 사이트 적기) |
| `sfx_shot.mp3` | 고르기(C) [확인] 총소리 | 2.0초 | (받은 사이트 적기) |
| `sfx_correct.mp3` | 정답(D·G-e) | 1.1초 | (받은 사이트 적기) |
| `sfx_wrong.mp3` | 오답(D·G-e) | 1.3초 | (받은 사이트 적기) |
| `sfx_ring.mp3` | E-4 5초 세는 동안 전화벨(배경음악 대신, 되풀이) | 8.6초(벨 3번) | (받은 사이트 적기) |
| `sfx_card_pick.mp3` | H 끌기 시작 「스르륵」 | 0.34초 | Kenney Casino Audio `cardSlide2` (CC0) |
| `sfx_card_drop.mp3` | H 카드가 칸에 들어감(끌어서 놓음 / 눌러서 넣음) 「톡」 | 0.3초 | Kenney Casino Audio `cardPlace3` (CC0) |
| `sfx_card_return.mp3` | H 카드가 제자리로 돌아감 가벼운 「슥」 | 0.26초 | Kenney Casino Audio `cardSlide8` (CC0) |

출처가 Pixabay·Mixkit 이면 출처를 밝히지 않아도 되지만, 나중에 확인할 수 있게 사이트 이름과 소리 제목을 적어 둔다.
