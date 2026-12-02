using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>
    /// 고르기 화면(C)의 [확인] = 총 모양 버튼 (12-02, 디자인 「B안 권총 실루엣」). 누르면 클릭 소리 대신 총소리(GameFlow).
    /// 그림 파일 없이 Painter2D(UI Toolkit 벡터 그리기)로 그린다. 같은 모양을 ① 아래 두께 ② 진한 테두리 ③ 겉면 순서로 겹친다.
    /// - 켜짐(사람을 고른 뒤): 파란 입체 / 누르는 동안: 아래로 쑥 들어감 / 꺼짐(고르기 전): 평평한 회색
    /// - 총구는 왼쪽(사람들 쪽). 「확인」 글자는 총 위에 얹은 Label(게임 글꼴 57px)
    /// - 좌표는 디자인 단위(총 약 306×120)로 적고 K 배로 키운다. 누를 수 있는 범위 = 보이는 범위(365×169px)
    /// </summary>
    public class GunButton : VisualElement
    {
        const float K = 1.2f;                // 디자인 단위 → 화면 px(1920×1080 기준)
        const float OX = 1f, OY = 7f;        // 테두리·가늠쇠가 잘리지 않게 그림을 옮기는 양
        public const float Width = 304f * K;  // 365px
        public const float Height = 141f * K; // 169px (버튼 높이 140px 이상)
        const float EdgeWidth = 10f;          // 진한 테두리(양쪽 합, 디자인 단위)
        const float Depth = 9f, DownDepth = 3f, Sink = 6f; // 아래 두께, 누른 동안 두께, 누르면 내려가는 양
        const float TextSize = 57f;

        static readonly Color GripOn = new Color32(0x1D, 0x4E, 0xD8, 0xFF);   // 손잡이·공이치기·방아쇠(겉면보다 조금 진함)
        static readonly Color EdgeOff = new Color32(0xCB, 0xD5, 0xE1, 0xFF);  // 꺼짐 테두리(다른 버튼과 같음)
        static readonly Color GripOff = new Color32(0xD6, 0xDB, 0xE3, 0xFF);
        static readonly Color Lines = new Color(1f, 1f, 1f, 0.22f);           // 뒤쪽 미끄럼 홈 3줄
        static readonly TextShadow Shadow = new TextShadow { offset = new Vector2(0f, 3f), blurRadius = 0f, color = new Color(0.06f, 0.09f, 0.16f, 0.35f) };

        enum Part { Muzzle, FrontSight, RearSight, Frame, Guard, Trigger, Grip, Slide, Hammer }
        static readonly Part[] Order = { Part.Muzzle, Part.FrontSight, Part.RearSight, Part.Frame, Part.Guard, Part.Trigger, Part.Grip, Part.Slide, Part.Hammer };

        readonly Label label;
        bool on = true, down;

        public GunButton(string text, Action onClick)
        {
            name = "GunButton";
            style.width = Width;
            style.height = Height;
            style.flexShrink = 0;
            AddToClassList(Ui.PressClass); // 마우스를 올리면 살짝 커짐(UiRoot)
            AddToClassList(Ui.QuietClass); // 클릭 소리 없음(총소리가 대신 남)
            style.transitionProperty = new System.Collections.Generic.List<StylePropertyName> { new StylePropertyName("scale") };
            style.transitionDuration = new System.Collections.Generic.List<TimeValue> { new TimeValue(0.1f, TimeUnit.Second) };

            label = new Label(text);
            Ui.ApplyDisplay(label);
            label.style.fontSize = TextSize;
            label.style.position = Position.Absolute;
            label.style.left = (26f + OX) * K;
            label.style.top = (8f + OY) * K;
            label.style.width = 214f * K;
            label.style.height = 64f * K;
            label.style.marginLeft = 0; label.style.marginRight = 0; label.style.marginTop = 0; label.style.marginBottom = 0;
            label.style.paddingLeft = 0; label.style.paddingRight = 0; label.style.paddingTop = 0; label.style.paddingBottom = 0;
            label.style.unityTextAlign = TextAnchor.MiddleCenter;
            label.style.whiteSpace = WhiteSpace.NoWrap;
            label.pickingMode = PickingMode.Ignore;
            Add(label);

            generateVisualContent += Draw;
            this.AddManipulator(new Clickable(() => onClick?.Invoke()));
            RegisterCallback<PointerDownEvent>(_ => SetDown(true), TrickleDown.TrickleDown);
            RegisterCallback<PointerUpEvent>(_ => SetDown(false), TrickleDown.TrickleDown);
            RegisterCallback<PointerCancelEvent>(_ => SetDown(false), TrickleDown.TrickleDown);
            RegisterCallback<PointerCaptureOutEvent>(_ => SetDown(false));
            RegisterCallback<PointerLeaveEvent>(_ => SetDown(false));
            Refresh();
        }

        /// <summary>켜기/끄기. 꺼지면 평평한 회색이고 눌리지 않는다.</summary>
        public void SetOn(bool value)
        {
            on = value;
            down = false;
            SetEnabled(value);
            if (!value) style.scale = new Scale(Vector3.one); // 커진 채로 꺼지지 않게
            Refresh();
        }

        void SetDown(bool value)
        {
            if (value && (!on || !enabledInHierarchy)) return;
            if (down == value) return;
            down = value;
            Refresh();
        }

        void Refresh()
        {
            label.style.color = on ? Ui.Paper : Ui.DisabledText;
            label.style.textShadow = on ? new StyleTextShadow(Shadow) : new StyleTextShadow(StyleKeyword.Null);
            label.style.translate = new Translate(0, on && down ? Sink * K : 0f);
            MarkDirtyRepaint();
        }

        // ───────── 그리기 ─────────

        void Draw(MeshGenerationContext mgc)
        {
            var p = mgc.painter2D;
            p.lineJoin = LineJoin.Round;
            p.lineCap = LineCap.Round;
            float sink = on && down ? Sink : 0f;
            float depth = !on ? 0f : (down ? DownDepth : Depth);
            Color face = !on ? Ui.Disabled : (down ? Dark(Ui.Blue) : Ui.Blue);
            Color grip = !on ? GripOff : (down ? Dark(GripOn) : GripOn);
            Color edge = on ? Ui.BlueDeep : EdgeOff;

            if (depth > 0f) Layer(p, sink + depth, edge, edge, EdgeWidth); // ① 아래 두께
            Layer(p, sink, edge, edge, EdgeWidth);                         // ② 진한 테두리
            Layer(p, sink, face, grip, 0f);                                // ③ 겉면
            if (on)
            {
                p.fillColor = Lines;
                foreach (float x in new[] { 252f, 262f, 272f })
                {
                    p.BeginPath();
                    RoundRect(p, x, 20f, 5f, 40f, 2.5f, sink);
                    p.Fill();
                }
            }
        }

        static Color Dark(Color c) => new Color(c.r * 0.88f, c.g * 0.88f, c.b * 0.88f, c.a);

        /// <summary>총 전체를 한 겹 그린다. extra > 0 이면 모양마다 그만큼 두꺼운 테두리를 둘러 「한 덩어리 테두리」를 만든다.</summary>
        static void Layer(Painter2D p, float dy, Color face, Color grip, float extra)
        {
            foreach (var part in Order)
            {
                Color c = part == Part.Grip || part == Part.Hammer || part == Part.Trigger ? grip : face;
                p.BeginPath();
                float lineWidth = Build(p, part, dy);
                if (lineWidth > 0f)
                {
                    // 선으로 된 부분(방아쇠울·방아쇠)
                    p.strokeColor = c;
                    p.lineWidth = (lineWidth + extra) * K;
                    p.Stroke();
                }
                else
                {
                    p.fillColor = c;
                    p.Fill();
                    if (extra > 0f)
                    {
                        p.strokeColor = c;
                        p.lineWidth = extra * K;
                        p.Stroke();
                    }
                }
            }
        }

        /// <summary>모양 하나의 길(path)을 만든다. 채우는 모양이면 0, 선이면 선 굵기(디자인 단위)를 돌려준다.</summary>
        static float Build(Painter2D p, Part part, float dy)
        {
            switch (part)
            {
                case Part.Muzzle: RoundRect(p, 4, 24, 30, 30, 7, dy); return 0f;      // 총구
                case Part.FrontSight: RoundRect(p, 40, 0, 14, 14, 3, dy); return 0f;  // 가늠쇠
                case Part.RearSight: RoundRect(p, 252, -2, 22, 16, 3, dy); return 0f; // 가늠자
                case Part.Frame: RoundRect(p, 70, 62, 200, 22, 8, dy); return 0f;     // 몸통 아래
                case Part.Slide: RoundRect(p, 26, 8, 262, 64, 12, dy); return 0f;     // 윗부분(「확인」 자리)
                case Part.Hammer: RoundRect(p, 282, 16, 16, 22, 5, dy); return 0f;    // 공이치기
                case Part.Guard: // 방아쇠울
                    p.MoveTo(V(128, 78, dy));
                    p.LineTo(V(128, 88, dy));
                    p.QuadraticCurveTo(V(128, 104, dy), V(146, 104, dy));
                    p.LineTo(V(168, 104, dy));
                    p.QuadraticCurveTo(V(184, 104, dy), V(184, 90, dy));
                    p.LineTo(V(184, 80, dy));
                    return 8f;
                case Part.Trigger: // 방아쇠
                    p.MoveTo(V(156, 80, dy));
                    p.QuadraticCurveTo(V(158, 90, dy), V(152, 97, dy));
                    return 9f;
                default: // 손잡이(뒤로 비스듬히)
                    p.MoveTo(V(200, 70, dy));
                    p.LineTo(V(272, 70, dy));
                    p.QuadraticCurveTo(V(280, 70, dy), V(282, 78, dy));
                    p.LineTo(V(296, 110, dy));
                    p.QuadraticCurveTo(V(299, 120, dy), V(289, 120, dy));
                    p.LineTo(V(236, 120, dy));
                    p.QuadraticCurveTo(V(226, 120, dy), V(224, 112, dy));
                    p.LineTo(V(200, 82, dy));
                    p.ClosePath();
                    return 0f;
            }
        }

        static Vector2 V(float x, float y, float dy) => new Vector2((x + OX) * K, (y + OY + dy) * K);

        // 모서리가 둥근 네모(모서리는 베지어 곡선으로 원에 가깝게)
        static void RoundRect(Painter2D p, float x, float y, float w, float h, float r, float dy)
        {
            const float k = 0.5523f;
            float c = r * k;
            p.MoveTo(V(x + r, y, dy));
            p.LineTo(V(x + w - r, y, dy));
            p.BezierCurveTo(V(x + w - r + c, y, dy), V(x + w, y + r - c, dy), V(x + w, y + r, dy));
            p.LineTo(V(x + w, y + h - r, dy));
            p.BezierCurveTo(V(x + w, y + h - r + c, dy), V(x + w - r + c, y + h, dy), V(x + w - r, y + h, dy));
            p.LineTo(V(x + r, y + h, dy));
            p.BezierCurveTo(V(x + r - c, y + h, dy), V(x, y + h - r + c, dy), V(x, y + h - r, dy));
            p.LineTo(V(x, y + r, dy));
            p.BezierCurveTo(V(x, y + r - c, dy), V(x + r - c, y, dy), V(x + r, y, dy));
            p.ClosePath();
        }
    }
}
