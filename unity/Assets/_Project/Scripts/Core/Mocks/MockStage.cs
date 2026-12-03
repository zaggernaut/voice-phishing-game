using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Phishing.Core.Mocks
{
    /// <summary>
    /// 가짜 무대: 기본 도형으로 방·문·캐릭터(캡슐 5개)를 만든다. 에셋이 하나도 없어도 게임 전체가 돈다.
    /// 진짜 무대(Scripts/Stage/StageView)는 이 클래스를 상속해서 CreateCharacter·BuildRoom·On* 만 바꾼다.
    /// 좌표: 미터, 캐릭터는 z=0 줄에 x = -4.4 ~ 4.4 (2.2m 간격), 문은 뒷벽(z = BackWallZ = 2) 가운데, 카메라는 z=-10.4 ~ -7.9 에서 앞을 본다(장면별 위치는 Flow/CameraDirector).
    /// </summary>
    public class MockStage : MonoBehaviour, IStage
    {
        public static readonly float[] SlotX = { -4.4f, -2.2f, 0f, 2.2f, 4.4f };
        /// <summary>뒷벽 안쪽 면 z. 12-04: 4 → 2 (뒷벽을 캐릭터 쪽으로 당겨 테마 배경이 덜 작아 보이게). 문도 이 벽에 있다.</summary>
        public const float BackWallZ = 2f;
        public static readonly Vector3 DoorPos = new Vector3(0f, 0f, BackWallZ);

        protected readonly GameObject[] chars = new GameObject[5];
        readonly GameObject[] rings = new GameObject[5];
        readonly List<Renderer>[] renderers = new List<Renderer>[5];
        readonly List<Color>[] baseColors = new List<Color>[5];

        protected Transform doorHinge;
        protected Transform roomRoot;
        protected string themeId;
        int? speaker;
        bool selectable;
        int? selected;

        static readonly Color CapsuleColor = new Color(0.36f, 0.45f, 0.62f);
        static readonly Color RingIdle = new Color(0.2f, 0.55f, 1f);
        static readonly Color RingPicked = new Color(1f, 0.78f, 0.1f);
        static readonly Color ScamRed = new Color(0.9f, 0.2f, 0.2f);

        protected virtual void Awake()
        {
            BuildRoom();
        }

        // ───────────── IStage ─────────────

        public void LoadTheme(string id) => LoadTheme(id, null);

        public void LoadTheme(string id, int[] charOfSlot)
        {
            Clear();
            themeId = id;
            OnThemeLoaded(id);
            for (int i = 0; i < 5; i++)
            {
                int who = charOfSlot != null && charOfSlot.Length == 5 ? charOfSlot[i] : i;
                var go = CreateCharacter(id, who); // who = 캐릭터 번호(0~4). 자리 i 에 세운다
                go.name = $"Char_{id}_{i + 1}";
                go.transform.SetParent(transform, false);
                go.transform.position = DoorPos + new Vector3((i - 2) * 0.3f, 0f, -0.6f - i * 0.05f);
                go.transform.rotation = Quaternion.LookRotation(Vector3.back);
                go.SetActive(false); // 문이 열린 뒤 보인다
                chars[i] = go;

                renderers[i] = new List<Renderer>(go.GetComponentsInChildren<Renderer>(true));
                baseColors[i] = new List<Color>();
                foreach (var r in renderers[i]) baseColors[i].Add(GetColor(r.material));

                rings[i] = CreateRing(i);
            }
            speaker = null; selectable = false; selected = null;
        }

        public IEnumerator PlayEntrance(Func<bool> isPaused)
        {
            // E-2 문 열림
            float t = 0f;
            while (t < Timing.DoorOpen)
            {
                if (!isPaused()) t += Time.deltaTime;
                if (doorHinge != null) doorHinge.localRotation = Quaternion.Euler(0f, Mathf.Lerp(0f, -100f, Smooth(t / Timing.DoorOpen)), 0f);
                yield return null;
            }

            // E-3 다섯 명이 자리로 걸어감 (조금씩 시차)
            var start = new Vector3[5];
            for (int i = 0; i < 5; i++)
            {
                if (chars[i] == null) continue;
                chars[i].SetActive(true);
                start[i] = chars[i].transform.position;
                OnWalk(i, true);
            }
            const float stagger = 0.15f;
            float walkEach = Timing.Walk - stagger * 4f;
            t = 0f;
            while (t < Timing.Walk)
            {
                if (!isPaused()) t += Time.deltaTime;
                for (int i = 0; i < 5; i++)
                {
                    if (chars[i] == null) continue;
                    float k = Mathf.Clamp01((t - i * stagger) / walkEach);
                    var target = SlotPosition(i);
                    var tr = chars[i].transform;
                    tr.position = Vector3.Lerp(start[i], target, Smooth(k));
                    var dir = target - start[i];
                    dir.y = 0f;
                    tr.rotation = k < 0.85f && dir.sqrMagnitude > 0.01f
                        ? Quaternion.LookRotation(dir)
                        : Quaternion.Slerp(tr.rotation, Quaternion.LookRotation(Vector3.back), 0.25f);
                }
                yield return null;
            }
            for (int i = 0; i < 5; i++)
            {
                if (chars[i] == null) continue;
                chars[i].transform.SetPositionAndRotation(SlotPosition(i), Quaternion.LookRotation(Vector3.back));
                OnWalk(i, false);
            }
        }

        public void SetSpeaker(int? slot)
        {
            speaker = slot;
            for (int i = 0; i < 5; i++)
            {
                if (chars[i] == null) continue;
                float b = slot == null ? 1f : (slot == i ? 1.15f : 0.45f);
                Tint(i, b, null);
                OnTalk(i, slot == i);
            }
        }

        public void SetSelectable(bool value)
        {
            selectable = value;
            RefreshRings();
        }

        public void SetSelected(int? slot)
        {
            selected = slot;
            RefreshRings();
        }

        public void Reveal(int scamSlot, int pickedSlot)
        {
            speaker = null;
            selectable = false;
            for (int i = 0; i < 5; i++)
            {
                if (chars[i] == null) continue;
                OnTalk(i, false);
                if (i == scamSlot)
                {
                    Tint(i, 1f, ScamRed);
                    OnReveal(i);
                }
                else
                {
                    Tint(i, 0.8f, null);
                    OnNod(i);
                }
            }
            selected = pickedSlot;
            RefreshRings();
        }

        public Vector3 GetSlotAnchor(int slot) => SlotPosition(slot);

        public void Clear()
        {
            for (int i = 0; i < 5; i++)
            {
                if (chars[i] != null) Destroy(chars[i]);
                if (rings[i] != null) Destroy(rings[i]);
                chars[i] = null; rings[i] = null;
            }
            speaker = null; selectable = false; selected = null;
            if (doorHinge != null) doorHinge.localRotation = Quaternion.identity;
        }

        // ───────────── 바꿔 끼우는 부분 (StageView 가 override) ─────────────

        protected virtual Vector3 SlotPosition(int slot) => new Vector3(SlotX[slot], 0f, 0f);

        /// <summary>캐릭터 하나(slot = 캐릭터 번호 0~4, Char_{테마}_{slot+1}). 발밑이 (0,0,0), 앞이 +Z 인 오브젝트를 돌려준다.</summary>
        protected virtual GameObject CreateCharacter(string id, int slot)
        {
            var root = new GameObject();
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "MockBody";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            body.transform.localScale = new Vector3(0.7f, 0.85f, 0.7f);
            SetColor(body.GetComponent<Renderer>().material, CapsuleColor);

            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(root.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.85f, 0f);
            head.transform.localScale = Vector3.one * 0.42f;
            SetColor(head.GetComponent<Renderer>().material, new Color(0.96f, 0.84f, 0.72f));
            Destroy(head.GetComponent<Collider>());

            var badge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            badge.name = "Badge";
            badge.transform.SetParent(root.transform, false);
            badge.transform.localPosition = new Vector3(0.15f, 1.3f, 0.34f);
            badge.transform.localScale = new Vector3(0.18f, 0.1f, 0.02f);
            SetColor(badge.GetComponent<Renderer>().material, Color.white);
            Destroy(badge.GetComponent<Collider>());
            return root;
        }

        protected virtual void BuildRoom()
        {
            roomRoot = new GameObject("Room").transform;
            roomRoot.SetParent(transform, false);

            MakeBox("Floor", new Vector3(0f, -0.05f, -2f), new Vector3(16f, 0.1f, 18f), new Color(0.78f, 0.7f, 0.6f));
            // 뒷벽·문은 BackWallZ 기준(예전 z 5·4.86·4.78 에서 2 만큼 앞으로, 12-04)
            MakeBox("BackWall", new Vector3(0f, 3f, BackWallZ + 1f), new Vector3(16f, 6f, 0.2f), new Color(0.93f, 0.9f, 0.84f));
            MakeBox("LeftWall", new Vector3(-8f, 3f, -2f), new Vector3(0.2f, 6f, 14f), new Color(0.88f, 0.85f, 0.79f));
            MakeBox("RightWall", new Vector3(8f, 3f, -2f), new Vector3(0.2f, 6f, 14f), new Color(0.88f, 0.85f, 0.79f));
            MakeBox("DoorFrame", new Vector3(0f, 1.15f, BackWallZ + 0.86f), new Vector3(1.6f, 2.4f, 0.1f), new Color(0.35f, 0.25f, 0.18f));

            doorHinge = new GameObject("DoorHinge").transform;
            doorHinge.SetParent(roomRoot, false);
            doorHinge.localPosition = new Vector3(-0.7f, 0f, BackWallZ + 0.78f);
            var panel = MakeBox("Door", Vector3.zero, new Vector3(1.4f, 2.2f, 0.08f), new Color(0.55f, 0.38f, 0.24f));
            panel.transform.SetParent(doorHinge, false);
            panel.transform.localPosition = new Vector3(0.7f, 1.1f, 0f);

            if (FindAnyObjectByType<Light>() == null)
            {
                var light = new GameObject("Sun").AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.1f;
                light.transform.rotation = Quaternion.Euler(45f, -20f, 0f);
                light.transform.SetParent(transform, false);
            }
        }

        /// <summary>LoadTheme 때마다(캐릭터를 세우기 전). 진짜 무대는 여기서 테마 배경을 바꾼다(12-04).</summary>
        protected virtual void OnThemeLoaded(string id) { }

        protected virtual void OnWalk(int slot, bool walking) { }
        protected virtual void OnTalk(int slot, bool talking) { }
        protected virtual void OnNod(int slot) { }
        protected virtual void OnReveal(int slot) { }

        // ───────────── 내부 ─────────────

        protected virtual void Update()
        {
            // 가짜 무대에서는 말하는 사람이 살짝 들썩인다(말하기 동작 대신).
            for (int i = 0; i < 5; i++)
            {
                if (chars[i] == null) continue;
                var body = chars[i].transform.Find("MockBody");
                if (body == null) continue;
                float s = speaker == i ? 0.85f + Mathf.Sin(Time.time * 10f) * 0.02f : 0.85f;
                body.localScale = new Vector3(0.7f, s, 0.7f);
            }
        }

        GameObject CreateRing(int slot)
        {
            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = $"Ring_{slot + 1}";
            Destroy(ring.GetComponent<Collider>());
            ring.transform.SetParent(transform, false);
            ring.transform.position = SlotPosition(slot) + new Vector3(0f, 0.01f, 0f);
            ring.transform.localScale = new Vector3(1.2f, 0.01f, 1.2f);
            ring.SetActive(false);
            return ring;
        }

        void RefreshRings()
        {
            for (int i = 0; i < 5; i++)
            {
                if (rings[i] == null) continue;
                bool picked = selected == i;
                rings[i].SetActive(selectable || picked);
                SetColor(rings[i].GetComponent<Renderer>().material, picked ? RingPicked : RingIdle);
                rings[i].transform.localScale = picked ? new Vector3(1.45f, 0.012f, 1.45f) : new Vector3(1.2f, 0.01f, 1.2f);
            }
        }

        void Tint(int slot, float brightness, Color? overrideColor)
        {
            var rs = renderers[slot];
            if (rs == null) return;
            for (int k = 0; k < rs.Count; k++)
            {
                if (rs[k] == null) continue;
                var c = overrideColor ?? baseColors[slot][k];
                SetColor(rs[k].material, new Color(c.r * brightness, c.g * brightness, c.b * brightness, c.a));
            }
        }

        GameObject MakeBox(string name, Vector3 pos, Vector3 size, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(roomRoot, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            SetColor(go.GetComponent<Renderer>().material, color);
            return go;
        }

        static float Smooth(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }

        /// <summary>내장 렌더 파이프라인(_Color)과 URP(_BaseColor) 모두에서 색을 바꾼다.</summary>
        protected static void SetColor(Material m, Color c)
        {
            if (m == null) return;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }

        protected static Color GetColor(Material m)
        {
            if (m == null) return Color.white;
            if (m.HasProperty("_BaseColor")) return m.GetColor("_BaseColor");
            if (m.HasProperty("_Color")) return m.GetColor("_Color");
            return Color.white;
        }
    }
}
