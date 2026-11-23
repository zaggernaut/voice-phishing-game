# Resources/Stage (강주희)
게임이 이름으로 찾아서 불러오는 프리팹. 이름을 바꾸면 안 된다.
- `Char_pros.prefab` `Char_bank.prefab` `Char_card.prefab` `Char_deli.prefab` `Char_pub.prefab`
  - 발밑이 원점(0,0,0), 앞이 +Z, 키 약 1.7m, 자식 어딘가에 Animator
- `Room.prefab` (선택) : 안에 문 경첩 위치에 빈 오브젝트 `DoorHinge`, 그 아래 문 모델
없으면 캡슐·상자로 대신 그린다(가짜 무대). 자리 좌표: x = -4.4, -2.2, 0, 2.2, 4.4 (z = 0), 문은 (0, 0, 4).
