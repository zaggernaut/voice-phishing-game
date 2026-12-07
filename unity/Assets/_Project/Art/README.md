# Art (강주희)
원본 3D 에셋을 넣는 곳. 여기 파일은 게임 코드가 직접 읽지 않는다. 프리팹을 만들어 `Resources/Stage/`에 둔다.
- `char_{테마}.fbx` : Meshy 캐릭터 (T자세, 미터 단위, 앞이 +Z, 1.5만 삼각형 이하, Rig = Humanoid)
- `anim_idle / anim_talk / anim_walk / anim_nod / anim_reveal.fbx` : Mixamo 「Without Skin」
- `Room/` : 방 배경 (Blender → fbx)
- `Shaders/BakedUnlit.shader` : 테마 배경용(미리 구운 그림을 그대로 + 캐릭터 그림자만, 12-04)
- `Char.controller` : 애니메이터 (파라미터 Walk·Talk(bool), Nod·Reveal(trigger))
FBX·PNG 는 Git LFS 로 올라간다(.gitattributes). 처음 한 번 `git lfs install`.
