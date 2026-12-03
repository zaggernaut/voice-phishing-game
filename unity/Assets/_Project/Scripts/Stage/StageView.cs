using Phishing.Core.Mocks;
using UnityEngine;

namespace Phishing.Stage
{
    /// <summary>
    /// 진짜 무대(강주희 담당). 가짜 무대(MockStage)를 상속해서 에셋이 있으면 에셋을 쓰고, 없으면 캡슐로 돌아간다.
    /// - 캐릭터: Resources/Stage/Char_{테마}_{자리}.prefab (자리 = 화면 왼쪽부터 1~5. 발밑 원점, 앞 +Z, Animator 포함)
    ///   자리별 프리팹이 없으면 Char_{테마}.prefab 하나를 그 자리에 쓰고, 그것도 없으면 캡슐.
    ///   외모는 화면 자리에 묶이고 역할(사기꾼·진짜)은 라운드마다 섞이므로 겉모습으로는 사기꾼을 알 수 없다.
    /// - 방:     Resources/Stage/Room.prefab (선택. 안에 "DoorHinge" 라는 이름의 빈 오브젝트가 있으면 문으로 돌린다)
    ///           12-04: 뒷벽·문·복도는 MockStage.BackWallZ(2) 까지 앞으로 당기고, 테마 배경은 ThemeRoom 이 붙인다.
    /// - Animator 파라미터: Walk(bool) Talk(bool) Nod(trigger) Reveal(trigger)
    /// 자리·문 좌표는 MockStage.SlotX(-4.4, -2.2, 0, 2.2, 4.4) / MockStage.DoorPos(0,0,2) 를 따른다. 바꾸려면 SlotPosition 을 override.
    /// </summary>
    public class StageView : MockStage
    {
        /// <summary>room.fbx 의 뒷벽 안쪽 면 z. 이 값과 MockStage.BackWallZ 의 차이만큼 뒷벽 쪽을 옮긴다.</summary>
        const float RoomBackWallZ = 4f;
        /// <summary>뒷벽과 함께 옮기는 room.fbx 부분(문틀·문·문 뒤 복도).</summary>
        static readonly string[] BackWallParts =
        {
            "Wall_Back_left", "Wall_Back_right", "Wall_Back_above", "DoorFrame_left", "DoorFrame_right", "DoorFrame_top",
            "DoorHinge", "Hall_Wall_L", "Hall_Wall_R", "Hall_Ceiling", "Hall_Floor", "Hall_Wall_End",
        };

        ThemeRoom themeRoom;

        protected override GameObject CreateCharacter(string id, int slot)
        {
            string name = CharPrefabName(id, slot);
            var prefab = Resources.Load<GameObject>("Stage/" + name);
            if (prefab == null)
            {
                name = "Char_" + id;
                prefab = Resources.Load<GameObject>("Stage/" + name);
            }
            if (prefab == null) return base.CreateCharacter(id, slot);
            var go = Instantiate(prefab);
            if (go.GetComponent<MouthFlap>() == null) go.AddComponent<MouthFlap>();
            if (go.GetComponent<MaterialTintSync>() == null) go.AddComponent<MaterialTintSync>();
            if (go.GetComponentInChildren<Animator>() == null)
                Debug.LogWarning($"[StageView] {name} 프리팹에 Animator 가 없어요. 움직임 없이 진행합니다.");
            return go;
        }

        /// <summary>자리별 캐릭터 프리팹 이름. slot 은 0~4, 파일 번호는 1~5. 예: ("pros", 0) → "Char_pros_1"</summary>
        public static string CharPrefabName(string themeId, int slot) => $"Char_{themeId}_{slot + 1}";

        protected override void BuildRoom()
        {
            var roomPrefab = Resources.Load<GameObject>("Stage/Room");
            if (roomPrefab == null)
            {
                base.BuildRoom();
                return;
            }
            var room = Instantiate(roomPrefab, transform);
            room.name = "Room";
            roomRoot = room.transform;

            // 12-04: 뒷벽·문·복도를 BackWallZ 까지 앞으로(배경이 덜 작아 보이게). 옆벽·바닥·천장은 ThemeRoom 이 새로 만든다.
            var shift = new Vector3(0f, 0f, BackWallZ - RoomBackWallZ);
            foreach (var part in BackWallParts)
            {
                var t = FindDeep(room.transform, part);
                if (t != null) t.position += shift;
            }
            doorHinge = FindDeep(room.transform, "DoorHinge");
            IvoryDoor.Dress(room.transform, doorHinge); // 12-04: 아이보리 문 + 은회색 문틀(원래 검은 문·떠 있던 손잡이는 숨김)
            themeRoom = new ThemeRoom(room.transform);
        }

        protected override void OnThemeLoaded(string id)
        {
            if (themeRoom != null && themeRoom.Current != id) themeRoom.Apply(id);
        }

        protected override void OnWalk(int slot, bool walking) => SetBool(slot, "Walk", walking);
        protected override void OnTalk(int slot, bool talking)
        {
            SetBool(slot, "Talk", talking);
            if (chars[slot] != null && chars[slot].TryGetComponent<MouthFlap>(out var mouth)) mouth.SetTalking(talking);
        }
        protected override void OnNod(int slot) => SetTrigger(slot, "Nod");
        protected override void OnReveal(int slot) => SetTrigger(slot, "Reveal");

        Animator AnimatorOf(int slot) => chars[slot] == null ? null : chars[slot].GetComponentInChildren<Animator>();

        void SetBool(int slot, string name, bool value)
        {
            var a = AnimatorOf(slot);
            if (a != null && HasParam(a, name)) a.SetBool(name, value);
        }

        void SetTrigger(int slot, string name)
        {
            var a = AnimatorOf(slot);
            if (a != null && HasParam(a, name)) a.SetTrigger(name);
        }

        static bool HasParam(Animator a, string name)
        {
            if (a.runtimeAnimatorController == null) return false;
            foreach (var p in a.parameters) if (p.name == name) return true;
            return false;
        }

        static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            foreach (Transform c in root)
            {
                var f = FindDeep(c, name);
                if (f != null) return f;
            }
            return null;
        }
    }
}
