using System;
using System.Collections.Generic;
using Phishing.Core.Mocks;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Phishing.Stage
{
    /// <summary>
    /// 테마별 방 꾸미기 (12-04). 뒷벽에 테마 그림을 붙이고, 바닥·옆벽·천장을 그 그림과 이어지는 무늬로 바꾼다.
    /// - 그림: Resources/Stage/Backdrop/{테마}_back(뒷벽)·_floor(바닥 무늬)·_wall(옆벽 무늬)·_ceil(천장 전체). tools/backdrop 로 만든다.
    /// - 뒷벽 그림은 E-4 카메라 자리(0, 1.6, -8.525)에서 본 모습으로 미리 구운 것이라, 빛 계산 없는 재질(Phishing/BakedUnlit)로 그대로 보여 준다.
    ///   바닥·옆벽·천장도 같은 재질이고 이음매 색을 맞춰 구웠다. 캐릭터 그림자만 받는다.
    /// - 바닥·옆벽·천장은 방 앞쪽(z = FrontZ)까지 늘린다. 카메라를 들거나 뒤로 빼도 방 밖 빈 곳이 안 보이게.
    /// - 그림이 없는 테마(또는 테마를 고르기 전)는 원래 방 재질로 같은 면을 만든다.
    /// 좌표는 room.fbx 안쪽 면 기준: 옆벽 x = ±5.2, 천장 y = 2.8, 뒷벽 z = MockStage.BackWallZ, 문 구멍 x = ±0.5 · 높이 2.2.
    /// </summary>
    public class ThemeRoom
    {
        public const string Folder = "Stage/Backdrop/";
        public const float HalfWidth = 5.2f;
        public const float Height = 2.8f;
        public const float FrontZ = -12f;          // 가장 먼 카메라(Wide z -10.4)보다 뒤
        public const float DoorHalf = 0.5f, DoorTop = 2.2f;
        const float BackOffset = 0.003f;           // 뒷벽 그림을 벽 면보다 살짝 앞에(겹쳐 깜빡이지 않게)
        const float FloorShadow = 0.5f, WallShadow = 0.35f;
        static readonly string[] OriginalShell = { "Floor", "Ceiling", "Wall_L_end", "Wall_R_end" };

        [Serializable] public class Entry { public string id; public float floorTile = 2.4f; }
        [Serializable] public class Table { public float wallTile = 2f; public Entry[] themes = new Entry[0]; }
        static Table table;

        readonly Transform root;
        readonly List<Renderer> originals = new List<Renderer>();
        readonly Material floorFallback, wallFallback, ceilFallback;
        readonly List<Object> made = new List<Object>();      // 테마를 바꿀 때 지울 것(오브젝트·메시·재질)
        readonly List<Texture> loaded = new List<Texture>();  // 테마를 바꿀 때 풀어 줄 그림

        public string Current { get; private set; }

        public ThemeRoom(Transform room)
        {
            root = room;
            foreach (var n in OriginalShell)
            {
                var t = Find(room, n);
                var r = t != null ? t.GetComponent<Renderer>() : null;
                if (r != null) originals.Add(r);
            }
            floorFallback = MaterialOf("Floor");
            wallFallback = MaterialOf("Wall_L_end");
            ceilFallback = MaterialOf("Ceiling");
            Apply(null);
        }

        /// <summary>테마 배경으로 바꾼다. 그림이 하나라도 없으면 원래 방 재질로(방 앞쪽은 늘린 채).</summary>
        public void Apply(string themeId)
        {
            Discard();
            Current = themeId;
            foreach (var r in originals) r.enabled = false;

            Texture2D back = null, floor = null, wall = null, ceil = null;
            bool themed = !string.IsNullOrEmpty(themeId)
                && (back = Load(themeId, "_back")) != null && (floor = Load(themeId, "_floor")) != null
                && (wall = Load(themeId, "_wall")) != null && (ceil = Load(themeId, "_ceil")) != null;

            var holder = new GameObject(themed ? "ThemeRoom_" + themeId : "ThemeRoom_Default");
            holder.transform.SetParent(root, false);
            holder.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            made.Add(holder);
            Transform h = holder.transform;

            float x = HalfWidth, y = Height, b = MockStage.BackWallZ, f = FrontZ;
            float floorTile = themed ? FloorTileOf(themeId) : 2f;
            float wallTile = themed ? WallTile : 2f;

            // 바닥: 무늬를 월드 좌표에 맞춰 반복(뒷벽 그림 속 바닥 줄눈과 이어지게 뒷벽 z 를 0 으로)
            var floorPts = new[] { new Vector3(-x, 0f, f), new Vector3(x, 0f, f), new Vector3(x, 0f, b), new Vector3(-x, 0f, b) };
            Quad(h, "Floor", floorPts, Uv(floorPts, p => new Vector2(p.x / floorTile, (p.z - b) / floorTile)), Vector3.up,
                themed ? Baked(floor, FloorShadow) : floorFallback, true);

            // 천장: 그림 한 장이 천장 전체(조명판 자리가 정해져 있음)
            var ceilPts = new[] { new Vector3(-x, y, f), new Vector3(x, y, f), new Vector3(x, y, b), new Vector3(-x, y, b) };
            Quad(h, "Ceiling", ceilPts, Uv(ceilPts, p => new Vector2((p.x + x) / (2f * x), (p.z - f) / (b - f))), Vector3.down,
                themed ? Baked(ceil, 0f) : ceilFallback, false);

            // 옆벽: 가로(앞뒤)는 반복, 세로는 바닥~천장 한 장(아래 걸레받이 포함)
            foreach (float sx in new[] { -x, x })
            {
                var wallPts = new[] { new Vector3(sx, 0f, f), new Vector3(sx, 0f, b), new Vector3(sx, y, b), new Vector3(sx, y, f) };
                Quad(h, sx < 0f ? "Wall_L" : "Wall_R", wallPts, Uv(wallPts, p => new Vector2((p.z - b) / wallTile, p.y / y)),
                    sx < 0f ? Vector3.right : Vector3.left, themed ? Baked(wall, WallShadow) : wallFallback, true);
            }

            if (!themed) return;

            // 뒷벽 그림: 문 구멍을 뺀 세 조각(왼쪽·오른쪽·문 위). 그림 한 장의 해당 부분을 쓴다.
            float z = b - BackOffset;
            var backMat = Baked(back, 0f);
            Func<Vector3, Vector2> backUv = p => new Vector2((p.x + x) / (2f * x), p.y / y);
            var left = new[] { new Vector3(-x, 0f, z), new Vector3(-DoorHalf, 0f, z), new Vector3(-DoorHalf, y, z), new Vector3(-x, y, z) };
            var right = new[] { new Vector3(DoorHalf, 0f, z), new Vector3(x, 0f, z), new Vector3(x, y, z), new Vector3(DoorHalf, y, z) };
            var above = new[] { new Vector3(-DoorHalf, DoorTop, z), new Vector3(DoorHalf, DoorTop, z), new Vector3(DoorHalf, y, z), new Vector3(-DoorHalf, y, z) };
            Quad(h, "Back_L", left, Uv(left, backUv), Vector3.back, backMat, false);
            Quad(h, "Back_R", right, Uv(right, backUv), Vector3.back, backMat, false);
            Quad(h, "Back_Above", above, Uv(above, backUv), Vector3.back, backMat, false);
        }

        // ───────────── 표(backdrops.json) ─────────────

        /// <summary>바닥 무늬 한 장이 덮는 길이(m). 표에 없으면 2.4.</summary>
        public static float FloorTileOf(string themeId)
        {
            foreach (var e in LoadTable().themes)
                if (e != null && e.id == themeId && e.floorTile > 0f) return e.floorTile;
            return 2.4f;
        }

        /// <summary>옆벽 무늬 한 장이 덮는 앞뒤 길이(m).</summary>
        public static float WallTile => LoadTable().wallTile > 0f ? LoadTable().wallTile : 2f;

        static Table LoadTable()
        {
            if (table != null) return table;
            var ta = Resources.Load<TextAsset>(Folder + "backdrops");
            table = ta != null ? JsonUtility.FromJson<Table>(ta.text) : null;
            if (table == null) table = new Table();
            if (table.themes == null) table.themes = new Entry[0];
            return table;
        }

        // ───────────── 내부 ─────────────

        Texture2D Load(string themeId, string part)
        {
            var t = Resources.Load<Texture2D>(Folder + themeId + part);
            if (t != null) loaded.Add(t);
            return t;
        }

        Material Baked(Texture tex, float shadow)
        {
            var baseMat = Resources.Load<Material>(Folder + "BakedUnlit");
            Material m;
            if (baseMat != null) m = new Material(baseMat);
            else
            {
                Debug.LogWarning("[ThemeRoom] Resources/Stage/Backdrop/BakedUnlit.mat 이 없어요. Unlit/Texture 로 대신합니다.");
                var sh = Shader.Find("Unlit/Texture");
                m = new Material(sh != null ? sh : Shader.Find("Standard"));
            }
            m.mainTexture = tex;
            if (m.HasProperty("_ShadowStrength")) m.SetFloat("_ShadowStrength", shadow);
            made.Add(m);
            return m;
        }

        Material MaterialOf(string name)
        {
            var t = Find(root, name);
            var r = t != null ? t.GetComponent<Renderer>() : null;
            return r != null ? r.sharedMaterial : null;
        }

        static Vector2[] Uv(Vector3[] pts, Func<Vector3, Vector2> f)
        {
            var uv = new Vector2[pts.Length];
            for (int i = 0; i < pts.Length; i++) uv[i] = f(pts[i]);
            return uv;
        }

        /// <summary>네 꼭짓점(월드 좌표, 둘레 순서) 사각형. 앞면이 normal 쪽을 보게 감는 방향을 맞춘다.</summary>
        void Quad(Transform parent, string name, Vector3[] v, Vector2[] uv, Vector3 normal, Material mat, bool receiveShadows)
        {
            if (mat == null) return; // 원래 방 재질을 못 찾으면(방 모델이 바뀐 경우) 그 면은 만들지 않음
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var mesh = new Mesh { name = name };
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.normals = new[] { normal, normal, normal, normal };
            // 유니티: Cross(b - a, c - a) 쪽이 앞면
            bool flip = Vector3.Dot(Vector3.Cross(v[1] - v[0], v[2] - v[0]), normal) < 0f;
            mesh.triangles = flip ? new[] { 0, 2, 1, 0, 3, 2 } : new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = receiveShadows;
            made.Add(mesh);
        }

        void Discard()
        {
            foreach (var o in made)
            {
                if (o == null) continue;
                if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o);
            }
            made.Clear();
            foreach (var t in loaded) if (t != null) Resources.UnloadAsset(t);
            loaded.Clear();
        }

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
