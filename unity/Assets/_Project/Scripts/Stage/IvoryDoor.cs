using System.Collections.Generic;
using UnityEngine;

namespace Phishing.Stage
{
    /// <summary>
    /// 문 꾸미기 (12-04): room.fbx 의 검은 문 판과 손잡이(문 밖 오른쪽 위 2.1m 에 떠 있던 것)를 숨기고,
    /// 경첩(DoorHinge) 아래에 아이보리 문을 새로 만든다. 세로 유리창 + 손잡이 + 아래 발판, 문틀은 밝은 은회색.
    /// 색은 빛 계산 없이 그대로(Phishing/BakedUnlit) → 밝은 테마 배경 옆에서도 흐릿하지 않고 또렷하게 보인다.
    /// 문은 경첩에서 +x 로 1.0m, 높이 2.2m (room.fbx 와 같은 크기), 앞(방 쪽) = -z.
    /// </summary>
    public static class IvoryDoor
    {
        static readonly Color Door = Hex(0xEFE5CF);      // 문 면(아이보리)
        static readonly Color Edge = Hex(0xD6C8A6);      // 문 가장자리·위쪽 줄
        static readonly Color Frame = Hex(0xA8AEB5);     // 문틀(은회색)
        static readonly Color WindowRim = Hex(0x6F767E); // 유리창 테
        static readonly Color Glass = Hex(0xBFCFD8);
        static readonly Color Shine = Hex(0xE6EEF2);     // 유리 반사 한 줄
        static readonly Color Plate = Hex(0xC7CCD1);     // 아래 발판
        static readonly Color PlateLine = Hex(0x8F969D);
        static readonly Color Lever = Hex(0xB8BEC4);
        static readonly Color LeverShade = Hex(0x7D848B);
        const float Center = 0.025f;                     // 문 두께 가운데(room.fbx 문과 같은 자리)
        static readonly string[] OldDoor = { "Door", "Door_Handle_In", "Door_Handle_Out", "Door_HandlePost_In", "Door_HandlePost_Out" };
        static readonly string[] Frames = { "DoorFrame_left", "DoorFrame_right", "DoorFrame_top" };

        /// <summary>room = Room 프리팹을 복제한 것, hinge = 그 안의 DoorHinge.</summary>
        public static void Dress(Transform room, Transform hinge)
        {
            if (room == null || hinge == null) return;
            var baseMat = Resources.Load<Material>(ThemeRoom.Folder + "BakedUnlit");
            if (baseMat == null) return; // 재질이 없으면 원래 문 그대로

            foreach (var n in OldDoor)
            {
                var t = Find(room, n);
                var r = t != null ? t.GetComponent<Renderer>() : null;
                if (r != null) r.enabled = false;
            }
            mats.Clear();
            var frameMat = Paint(baseMat, Frame);
            foreach (var n in Frames)
            {
                var t = Find(room, n);
                var r = t != null ? t.GetComponent<Renderer>() : null;
                if (r != null) r.sharedMaterial = frameMat;
            }

            var door = new GameObject("IvoryDoor").transform;
            door.SetParent(hinge, false);
            door.localPosition = Vector3.zero;
            door.localRotation = Quaternion.identity;

            Part(door, baseMat, Edge, 0.5f, 1.1f, 0f, 0.98f, 2.18f, 0.05f);
            foreach (float s in new[] { -1f, 1f })   // 앞뒤 두 면에 똑같이
            {
                Part(door, baseMat, Door, 0.5f, 1.1f, s * 0.0265f, 0.93f, 2.13f, 0.004f);
                Part(door, baseMat, Edge, 0.5f, 2.06f, s * 0.028f, 0.93f, 0.012f, 0.004f);
                Part(door, baseMat, WindowRim, 0.32f, 1.45f, s * 0.029f, 0.24f, 1.06f, 0.004f);
                Part(door, baseMat, Glass, 0.32f, 1.45f, s * 0.031f, 0.17f, 0.98f, 0.004f);
                Part(door, baseMat, Shine, 0.27f, 1.47f, s * 0.033f, 0.035f, 0.9f, 0.002f);
                Part(door, baseMat, Plate, 0.5f, 0.125f, s * 0.029f, 0.9f, 0.21f, 0.004f);
                Part(door, baseMat, PlateLine, 0.5f, 0.235f, s * 0.031f, 0.9f, 0.008f, 0.002f);
                Part(door, baseMat, PlateLine, 0.88f, 1.0f, s * 0.032f, 0.06f, 0.06f, 0.01f);   // 손잡이 받침
                Part(door, baseMat, Lever, 0.83f, 1.0f, s * 0.045f, 0.15f, 0.028f, 0.02f);       // 손잡이 막대
                Part(door, baseMat, LeverShade, 0.83f, 0.987f, s * 0.045f, 0.15f, 0.008f, 0.021f);
            }
        }

        static void Part(Transform parent, Material baseMat, Color color, float x, float y, float z, float w, float h, float d)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "DoorPart";
            var col = go.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, Center + z);
            go.transform.localScale = new Vector3(w, h, d);
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = Paint(baseMat, color);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        static readonly Dictionary<Color, Material> mats = new Dictionary<Color, Material>(); // 같은 색은 재질 하나로

        static Material Paint(Material baseMat, Color color)
        {
            if (mats.TryGetValue(color, out var cached) && cached != null) return cached;
            var m = new Material(baseMat) { color = color };
            if (m.HasProperty("_ShadowStrength")) m.SetFloat("_ShadowStrength", 0.35f);
            mats[color] = m;
            return m;
        }

        static Color Hex(int rgb) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);

        static Transform Find(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform c in t)
            {
                var f = Find(c, name);
                if (f != null) return f;
            }
            return null;
        }
    }
}
