using UnityEngine;

namespace Phishing.Stage
{
    /// <summary>
    /// 재질이 여러 개인 캐릭터용(강주희 담당). 무대가 말하는 사람 강조·암전·사기꾼 빨강을 줄 때
    /// 렌더러의 첫 번째 재질 색만 바꾸므로, 나머지 재질(얼굴·입술 등)도 같은 비율로 따라 바꾼다.
    /// StageView 가 캐릭터를 만들 때 자동으로 붙인다.
    /// </summary>
    public class MaterialTintSync : MonoBehaviour
    {
        Renderer[] renderers;
        Material[][] mats;
        Color[][] baseColors;

        void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>(true);
            mats = new Material[renderers.Length][];
            baseColors = new Color[renderers.Length][];
            for (int r = 0; r < renderers.Length; r++)
            {
                // .materials 로 이 캐릭터 전용 사본을 만든다. 이후 무대 코드의 .material 은 이 사본의 [0] 을 받는다.
                mats[r] = renderers[r].materials;
                baseColors[r] = new Color[mats[r].Length];
                for (int k = 0; k < mats[r].Length; k++) baseColors[r][k] = GetColor(mats[r][k]);
            }
        }

        void LateUpdate()
        {
            for (int r = 0; r < renderers.Length; r++)
            {
                var m = mats[r];
                if (m == null || m.Length < 2 || m[0] == null) continue;
                Color b0 = baseColors[r][0];
                Color c0 = GetColor(m[0]);
                Color mul = new Color(Ratio(c0.r, b0.r), Ratio(c0.g, b0.g), Ratio(c0.b, b0.b), 1f);
                for (int k = 1; k < m.Length; k++)
                {
                    Color b = baseColors[r][k];
                    SetColor(m[k], new Color(b.r * mul.r, b.g * mul.g, b.b * mul.b, b.a));
                }
            }
        }

        static float Ratio(float now, float baseValue) => baseValue > 0.001f ? now / baseValue : now;

        static Color GetColor(Material m)
        {
            if (m == null) return Color.white;
            if (m.HasProperty("_BaseColor")) return m.GetColor("_BaseColor");
            if (m.HasProperty("_Color")) return m.GetColor("_Color");
            return Color.white;
        }

        static void SetColor(Material m, Color c)
        {
            if (m == null) return;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }
    }
}
