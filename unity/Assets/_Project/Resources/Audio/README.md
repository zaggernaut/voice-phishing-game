# Resources/Audio (이지원)
mp3, 192kbps. ElevenLabs eleven_v4로 생성(`tools/elevenlabs/make_voices.py`, 목소리 배정은 `tools/elevenlabs/voices.json`). 파일 이름 = 음성 ID (확장자 빼고 코드가 찾는다).
- 대사: `{테마}_r{라운드}_s{대사번호}.mp3` 예) `pros_r1_s3.mp3` (대사 번호 = 대본 표 순서)
- 상황 안내: `{테마}_r{n}_sit.mp3`, 해설: `{테마}_r{n}_exp.mp3`, 사후 대처 안내: `{테마}_care.mp3`
- 고정 안내: `sys_guide.mp3` `sys_choose.mp3` `sys_order.mp3` `sys_correct.mp3` `sys_wrong.mp3` `sys_motto.mp3`
테마 = pros, bank, card, deli, pub. 전체 목록과 빠진 파일은 Unity 메뉴 「누가 사기꾼 → 2. 대본·음성 검사」.
파일이 없으면 게임은 자막 길이만큼 기다렸다가 넘어간다(오류 아님).
