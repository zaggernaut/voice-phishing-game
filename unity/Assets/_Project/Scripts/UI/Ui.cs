using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>색·글자 크기·버튼 모양을 한 곳에 모은 도우미. 화면 크기 기준 1920×1080.
    /// 어르신 기준: 자막 72px, 본문 56px 이상, 버튼 높이 140px 이상, 정답·오답은 색 + ○·×.</summary>
    public static class Ui
    {
        public const int Subtitle = 72;
        public const int Body = 56;
        public const int Title = 96;
        public const int Small = 40;
        public const int Tiny = 30;
        public const int ButtonHeight = 140;

        public static readonly Color Ink = new Color32(0x1A, 0x1A, 0x1A, 0xFF);
        public static readonly Color Paper = new Color32(0xFF, 0xFF, 0xFF, 0xFF);
        public static readonly Color Cream = new Color32(0xF6, 0xF1, 0xE7, 0xFF);
        public static readonly Color Blue = new Color32(0x1D, 0x4E, 0xD8, 0xFF);
        public static readonly Color BlueSoft = new Color32(0xDB, 0xE7, 0xFF, 0xFF);
        public static readonly Color Green = new Color32(0x15, 0x80, 0x3D, 0xFF);
        public static readonly Color Red = new Color32(0xB9, 0x1C, 0x1C, 0xFF);
        public static readonly Color Orange = new Color32(0xEA, 0x58, 0x0C, 0xFF);
        public static readonly Color Yellow = new Color32(0xFA, 0xCC, 0x15, 0xFF);
        public static readonly Color Gray = new Color32(0x6B, 0x72, 0x80, 0xFF);
        public static readonly Color Dim = new Color(0f, 0f, 0f, 0.72f);
        public static readonly Color SubtitleBg = new Color(0.05f, 0.07f, 0.12f, 0.86f);

        static FontDefinition regular, bold;
        static bool hasFont;

        public static void SetFonts(Font regularFont, Font boldFont)
        {
            if (regularFont == null) return;
            regular = FontDefinition.FromFont(regularFont);
            bold = FontDefinition.FromFont(boldFont != null ? boldFont : regularFont);
            hasFont = true;
        }

        public static void ApplyFont(VisualElement e, bool isBold)
        {
            if (!hasFont) return;
            e.style.unityFontDefinition = new StyleFontDefinition(isBold ? bold : regular);
        }

        // ───────── 만들기 ─────────

        public static VisualElement Box(string name = null)
        {
            var e = new VisualElement();
            if (name != null) e.name = name;
            return e;
        }

        public static Label Text(string text, int size, Color color, bool isBold = false)
        {
            var l = new Label(text);
            l.style.fontSize = size;
            l.style.color = color;
            l.style.whiteSpace = WhiteSpace.Normal;
            l.style.unityTextAlign = TextAnchor.MiddleCenter;
            l.style.marginLeft = 0; l.style.marginRight = 0; l.style.marginTop = 0; l.style.marginBottom = 0;
            l.style.paddingLeft = 0; l.style.paddingRight = 0; l.style.paddingTop = 0; l.style.paddingBottom = 0;
            ApplyFont(l, isBold);
            if (isBold) l.style.unityFontStyleAndWeight = hasFont ? FontStyle.Normal : FontStyle.Bold;
            return l;
        }

        public enum Kind { Primary, Secondary, Danger, Ghost }

        public static Button Btn(string text, Action onClick, Kind kind = Kind.Primary, int size = Body, float minWidth = 360f, float height = ButtonHeight)
        {
            var b = new Button(onClick) { text = text };
            b.style.fontSize = size;
            b.style.height = height;
            b.style.minWidth = minWidth;
            b.style.paddingLeft = 48; b.style.paddingRight = 48;
            b.style.marginLeft = 16; b.style.marginRight = 16; b.style.marginTop = 0; b.style.marginBottom = 0;
            b.style.unityTextAlign = TextAnchor.MiddleCenter;
            b.style.whiteSpace = WhiteSpace.NoWrap;
            Radius(b, height * 0.22f);
            ApplyFont(b, true);
            Paint(b, kind);
            AddPressEffect(b);
            return b;
        }

        // ───────── 버튼 반응 · 마우스 커서 (12-01) ─────────

        /// <summary>이 이름표가 붙은 요소가 「누를 수 있는 것」: 누르면 진해지고, 마우스를 올리면 살짝 커진다.</summary>
        public const string PressClass = "press";
        const float HoverScale = 1.05f;   // 마우스를 올렸을 때
        const float PressDarken = 0.78f;  // 눌렀을 때 바탕색 밝기(78%)
        static VisualElement hovered;

        /// <summary>버튼 반응: 누르는 동안 바탕색이 진해졌다가 떼면 원래대로 밝아진다(0.12초 부드럽게).
        /// 마우스를 올렸을 때 커지는 것은 SetPointer 가 맡는다(UiRoot.Tick 에서 매 프레임 확인).</summary>
        public static void AddPressEffect(VisualElement e)
        {
            e.AddToClassList(PressClass);
            e.style.transitionProperty = new List<StylePropertyName> { new StylePropertyName("scale"), new StylePropertyName("background-color") };
            e.style.transitionDuration = new List<TimeValue> { new TimeValue(0.12f, TimeUnit.Second), new TimeValue(0.12f, TimeUnit.Second) };
            bool down = false;
            StyleColor restore = default;
            e.RegisterCallback<PointerDownEvent>(_ =>
            {
                if (!e.enabledInHierarchy || down) return;
                down = true;
                restore = e.style.backgroundColor; // 눌렀다 떼면 이 색으로 돌아간다
                var c = e.resolvedStyle.backgroundColor;
                e.style.backgroundColor = new Color(c.r * PressDarken, c.g * PressDarken, c.b * PressDarken, c.a);
            }, TrickleDown.TrickleDown);
            void Release()
            {
                if (!down) return;
                down = false;
                e.style.backgroundColor = restore;
            }
            e.RegisterCallback<PointerUpEvent>(_ => Release(), TrickleDown.TrickleDown);
            e.RegisterCallback<PointerCancelEvent>(_ => Release(), TrickleDown.TrickleDown);
            e.RegisterCallback<PointerCaptureOutEvent>(_ => Release());
        }

        /// <summary>이 이름표가 붙은 요소 위에서는 조준경 커서(고르기 화면의 사람, PeopleTagsView 가 붙였다 뗐다 함).</summary>
        public const string AimClass = "aim";

        /// <summary>마우스 아래 상황을 알려 준다(UiRoot.Tick 이 매 프레임 부름). press = 누를 수 있는 요소(없으면 null),
        /// aim = 고르기 화면의 사람 위인지. 누를 수 있는 요소는 살짝 커지고, 커서는 사람 위면 조준경, 그 밖은 노란 화살표.</summary>
        public static void SetPointer(VisualElement press, bool aim)
        {
            if (press != hovered)
            {
                if (hovered != null) SetScale(hovered, 1f);
                hovered = press;
                if (press != null) SetScale(press, HoverScale);
            }
            UseCursor(press == null && aim ? GameCursor.Aim : GameCursor.Arrow);
        }

        static void SetScale(VisualElement e, float s) => e.style.scale = new Scale(new Vector3(s, s, 1f));

        /// <summary>게임 커서 2가지 (그림은 Resources/UI/, 48×48, Texture Type = Cursor) (12-02)</summary>
        public enum GameCursor { Arrow, Aim }
        // 0 기본(버튼 위 포함) = cursor_arrow(노란 광택 화살표), 1 고르기 화면 사람 위 = cursor_aim(노란 조준경)
        static readonly Texture2D[] cursorTex = new Texture2D[2];
        static readonly Vector2[] cursorHotspot = { new Vector2(4f, 5f), new Vector2(24f, 24f) }; // 화살표 끝, 조준경 가운데
        static int cursorNow = -1; // -1 = 아직 안 정함

        /// <summary>게임 커서 그림을 정하고 기본(노란 화살표)으로 시작한다. 그림이 없거나 설정이 안 맞으면 그 커서만 기본 커서로.</summary>
        public static void SetCursors(Texture2D arrow, Texture2D aim)
        {
            cursorTex[0] = CheckCursor(arrow, "cursor_arrow");
            cursorTex[1] = CheckCursor(aim, "cursor_aim");
            cursorNow = -1;
            UseCursor(GameCursor.Arrow);
        }

        // 그림의 Texture Type 이 Cursor 가 아니면 SetCursor 가 빨간 오류를 내므로 미리 걸러 낸다
        static Texture2D CheckCursor(Texture2D t, string name)
        {
            if (t == null || t.isReadable) return t;
            Debug.LogWarning($"[커서] {name} 그림의 Texture Type 을 Cursor 로 바꿔 주세요.");
            return null;
        }

        /// <summary>커서 바꾸기. 바뀔 때만 실제로 바꾼다. 그 그림이 없으면 기본 화살표, 그것도 없으면 컴퓨터 기본 커서.</summary>
        public static void UseCursor(GameCursor kind)
        {
            int want = (int)kind;
            if (cursorTex[want] == null) want = 0;
            if (want == cursorNow) return;
            cursorNow = want;
            if (cursorTex[want] == null) UnityEngine.Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            else UnityEngine.Cursor.SetCursor(cursorTex[want], cursorHotspot[want], CursorMode.Auto);
        }

        // ───────── 화면 전환 (12-01) ─────────

        public const float FadeSeconds = 0.3f;
        const string HidingClass = "fading-out";

        /// <summary>큰 화면 보이기/숨기기를 부드럽게: 보일 때는 흐릿→선명 + 아래에서 살짝 올라오고(rise px),
        /// 숨길 때는 흐려진 뒤 사라진다. 이미 그 상태면 아무것도 하지 않는다.</summary>
        public static void FadeShow(VisualElement e, bool on, float rise = 0f)
        {
            bool isOn = e.style.display.value != DisplayStyle.None && !e.ClassListContains(HidingClass);
            if (on == isOn) return;
            e.style.transitionProperty = new List<StylePropertyName> { new StylePropertyName("opacity"), new StylePropertyName("translate") };
            e.style.transitionDuration = new List<TimeValue> { new TimeValue(FadeSeconds, TimeUnit.Second), new TimeValue(FadeSeconds, TimeUnit.Second) };
            e.style.transitionTimingFunction = new List<EasingFunction> { new EasingFunction(EasingMode.EaseOut), new EasingFunction(EasingMode.EaseOut) };
            if (on)
            {
                e.RemoveFromClassList(HidingClass);
                e.SetEnabled(true);
                e.style.opacity = 0f;
                e.style.translate = new Translate(0, rise);
                e.style.display = DisplayStyle.Flex;
                // 한 프레임 뒤에 목표값을 주어야 전환(transition)이 움직인다
                e.schedule.Execute(() =>
                {
                    if (e.ClassListContains(HidingClass)) return;
                    e.style.opacity = 1f;
                    e.style.translate = new Translate(0, 0);
                }).StartingIn(16);
            }
            else
            {
                e.AddToClassList(HidingClass);
                e.SetEnabled(false); // 사라지는 동안 버튼이 두 번 눌리지 않게
                e.style.opacity = 0f;
                e.schedule.Execute(() =>
                {
                    if (!e.ClassListContains(HidingClass)) return; // 그 사이 다시 보이게 됐으면 그대로
                    e.RemoveFromClassList(HidingClass);
                    e.style.display = DisplayStyle.None;
                    e.SetEnabled(true);
                }).StartingIn((long)(FadeSeconds * 1000f) + 20);
            }
        }

        public static void Paint(Button b, Kind kind)
        {
            switch (kind)
            {
                case Kind.Primary: b.style.backgroundColor = Blue; b.style.color = Paper; Border(b, 0, Blue); break;
                case Kind.Secondary: b.style.backgroundColor = Paper; b.style.color = Blue; Border(b, 5, Blue); break;
                case Kind.Danger: b.style.backgroundColor = Red; b.style.color = Paper; Border(b, 0, Red); break;
                case Kind.Ghost: b.style.backgroundColor = new Color(1f, 1f, 1f, 0.92f); b.style.color = Ink; Border(b, 3, Gray); break;
            }
        }

        /// <summary>버튼 켜기/끄기. 꺼진 버튼은 흐리게(40%) 보이고 눌리지 않는다.</summary>
        public static void Enable(VisualElement e, bool on)
        {
            e.SetEnabled(on);
            e.style.opacity = on ? 1f : 0.4f;
            if (!on) SetScale(e, 1f); // 커진 채로 꺼지지 않게
        }

        public static void Show(VisualElement e, bool on) => e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;

        // ───────── 모양 ─────────

        public static void Radius(VisualElement e, float r)
        {
            e.style.borderTopLeftRadius = r; e.style.borderTopRightRadius = r;
            e.style.borderBottomLeftRadius = r; e.style.borderBottomRightRadius = r;
        }

        public static void Border(VisualElement e, float w, Color c)
        {
            e.style.borderTopWidth = w; e.style.borderBottomWidth = w; e.style.borderLeftWidth = w; e.style.borderRightWidth = w;
            e.style.borderTopColor = c; e.style.borderBottomColor = c; e.style.borderLeftColor = c; e.style.borderRightColor = c;
        }

        public static void Pad(VisualElement e, float v, float h)
        {
            e.style.paddingTop = v; e.style.paddingBottom = v; e.style.paddingLeft = h; e.style.paddingRight = h;
        }

        public static void Fill(VisualElement e)
        {
            e.style.position = Position.Absolute;
            e.style.left = 0; e.style.top = 0; e.style.right = 0; e.style.bottom = 0;
        }

        public static void Center(VisualElement e, FlexDirection dir = FlexDirection.Column)
        {
            e.style.flexDirection = dir;
            e.style.justifyContent = Justify.Center;
            e.style.alignItems = Align.Center;
        }

        public static VisualElement Row(float gap = 0f)
        {
            var r = Box();
            r.style.flexDirection = FlexDirection.Row;
            r.style.justifyContent = Justify.Center;
            r.style.alignItems = Align.Center;
            return r;
        }

        public static VisualElement Card(Color bg, float radius = 32f, float padV = 40f, float padH = 56f)
        {
            var c = Box();
            c.style.backgroundColor = bg;
            Radius(c, radius);
            Pad(c, padV, padH);
            return c;
        }

        public static VisualElement Gap(float px)
        {
            var g = Box();
            g.style.height = px; g.style.width = px;
            g.style.flexShrink = 0;
            return g;
        }
    }

    /// <summary>화면에 보이는 고정 문구(버튼·안내). 대사·상황·해설은 script.json 에서 읽는다.</summary>
    public static class Txt
    {
        public const string GameTitle = "누가 사기꾼일까?";
        public const string Goal = "다섯 사람의 전화 중 사기꾼 한 명을 찾아보세요.";
        public const string Start = "시작";
        public const string Back = "← 처음으로";
        public const string ThemeQuestion = "어떤 전화를 연습할까요?";
        public const string StartTheme = "시작하기";
        public const string Retry = "다시 도전";
        public const string Quit = "✕ 그만두기";
        public const string Replay = "↺ 다시 듣기";
        public const string ReplayOne = "▶ 다시 듣기";
        public const string Pause = "Ⅱ 일시정지";
        public const string Continue = "▶ 계속하기";
        public const string Paused = "잠시 멈췄어요";
        public const string Speaking = "말하는 중";
        public const string Replaying = "다시 듣는 중";
        public const string ReadingSubtitle = "자막 읽는 중";
        public const string SoundFail = "소리가 나오지 않아요. 자막을 읽어 주세요";
        public const string GuideSubtitle = "각자 걸어온 전화예요. 이 중 한 명이 사기꾼! 다 듣고 골라 주세요.";
        public const string GuideVoice = "다섯 사람이 각각 나에게 전화를 걸어왔다고 생각해 보세요. 이 중 한 명은 사기꾼이에요. 다 듣고 골라 주세요.";
        public static string IntroCountdown(int n) => $"{n}초 뒤에 첫 전화가 와요 · 화면을 누르면 바로 시작";
        public const string ChooseTitle = "누가 사기꾼일까?";
        public const string ChooseGuide = "사기꾼이라고 생각하는 사람을 눌러 주세요.";
        public const string Confirm = "확인";
        public const string Judging = "정답을 확인하고 있어요…";
        public const string Correct = "정답이에요! +1점";
        public const string Wrong = "아쉬워요. +0점";
        public const string PickCheck = "✓"; // 고른 사람 이름표 앞 표시 (12-01: 「내가 고름」 글자 대신)
        public const string ViewLine = "보기";  // 채점 화면: 그 사람 대사 다시 보기 (12-01)
        public const string CloseLine = "닫기";
        public const string Scammer = "사기꾼";
        public const string NextRound = "다음 라운드";
        public const string IfFooled = "이미 속았다면?";
        public const string DangerTitle = "위험 신호였던 말";
        public const string RoundsDone = "3라운드가 끝났어요!";
        public const string LetsPretend = "이번엔 이미 속았다고 해 볼게요.";
        public const string HowToOrder = "카드를 끌어서 칸에 놓거나, 카드를 누르면 빈 칸에 차례로 들어가요.";
        public const string OrderSuffix = " 할 일을 순서대로 칸에 놓아 주세요.";
        public const string OrderGuide = "할 일을 순서대로 칸에 놓아 주세요.";
        public const string Reset = "초기화";
        public const string Swap = "바꾸기";
        public const string OrderRight = "올바른 순서예요!";
        public const string OrderRemember = "이런 일이 생기면 이 순서를 기억하세요.";
        public const string OrderDiff = "순서가 조금 달라요.";
        public const string MyOrder = "내가 고른 순서";
        public const string RightOrder = "올바른 순서";
        public const string Next = "다음";
        public const string Home = "처음으로";
        public const string OtherTheme = "다른 테마";
        public const string QuitAsk = "연습을 그만둘까요?";
        public const string QuitNote = "지금 하던 테마의 점수는 남지 않아요.";
        public const string QuitConfirm = "그만두기";
        public const string KeepGoing = "계속하기";
        public const string RotateAsk = "휴대폰을 옆으로 눕혀 주세요";
        public const string RotateResume = "돌리면 멈춘 곳부터 이어서 들려 드려요";
        public const string Loading = "잠시만 기다려 주세요";
        public const string LoadFail = "인터넷 연결을 확인해 주세요";
        public const string TryAgain = "다시 시도";
        public const string Demo = "시연 모드";

        public static string RoundOf(int n, int total = 3) => $"라운드 {n} / {total}";
        public static string TalkOf(int n) => $"발언 {n} / 5";
        public static string Person(string job, int slot) => $"{job} {slot + 1}";
        public static string Real(string job) => $"진짜 {job}";
        public static string SaidBy(string person) => $"{person}의 말"; // 채점 화면 [보기] 제목 (12-01)
        public static string ScamWas(string job, int slot) => $"사기꾼은 {job} {slot + 1}{(HasBatchim(slot + 1) ? "이었어요" : "였어요")}";
        public static string ThemeScore(int score) => $"이번 테마 점수 {score} / 3";
        public static string DoneBadge(int correct) => $"완료 {correct}/3";
        public static string ThemeTotal(int correct) => $"3라운드 중 {correct}개 맞혔어요";
        public static string AftercareTop(string theme) => $"{theme} · 사후 대처 연습";

        // 1(일) 3(삼) 6(육) 7(칠) 8(팔) 0 은 받침 있음 → 「이었어요」, 2 4 5 9 는 「였어요」
        static bool HasBatchim(int n) => n == 1 || n == 3 || n == 6 || n == 7 || n == 8 || n == 0;
    }
}
