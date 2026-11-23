using Phishing.Core.Mocks;
using UnityEngine;

namespace Phishing.Stage
{
    /// <summary>
    /// 진짜 무대(강주희 담당). 가짜 무대(MockStage)를 상속해서 에셋이 있으면 에셋을 쓰고, 없으면 캡슐로 돌아간다.
    /// - 캐릭터: Resources/Stage/Char_{테마}.prefab (발밑 원점, 앞 +Z, Animator 포함)
    /// - 방:     Resources/Stage/Room.prefab (선택. 안에 "DoorHinge" 라는 이름의 빈 오브젝트가 있으면 문으로 돌린다)
    /// - Animator 파라미터: Walk(bool) Talk(bool) Nod(trigger) Reveal(trigger)
    /// 자리·문 좌표는 MockStage.SlotX(-4.4, -2.2, 0, 2.2, 4.4) / MockStage.DoorPos(0,0,4) 를 따른다. 바꾸려면 SlotPosition 을 override.
    /// </summary>
    public class StageView : MockStage
    {
        protected override GameObject CreateCharacter(string id, int slot)
        {
            var prefab = Resources.Load<GameObject>("Stage/Char_" + id);
            if (prefab == null) return base.CreateCharacter(id, slot);
            var go = Instantiate(prefab);
            if (go.GetComponentInChildren<Animator>() == null)
                Debug.LogWarning($"[StageView] Char_{id} 프리팹에 Animator 가 없어요. 움직임 없이 진행합니다.");
            return go;
        }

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
            doorHinge = FindDeep(room.transform, "DoorHinge");
        }

        protected override void OnWalk(int slot, bool walking) => SetBool(slot, "Walk", walking);
        protected override void OnTalk(int slot, bool talking) => SetBool(slot, "Talk", talking);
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
