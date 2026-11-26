using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>색·글자 크기·버튼 모양을 한 곳에 모은 도우미. 화면 크기 기준 1920×1080.
    /// 어르신 기준: 자막 72px, 본문 56px 이상, 버튼 높이 140px 이상, 정답·오답은 색 + ○·×.</summary>
    public static class Ui
    {
        // 글자 크기 단계(1920×1080 기준). 한 화면에 쓰는 크기를 이 단계로만 고른다.
        public const int Display = 120;   // 첫 화면 제목
        public const int Headline = 88;   // 화면의 큰 결과·질문
        public const int Subtitle = 64;   // 자막, 강조 문장
        public const int Body = 56;       // 본문, 버튼
        public const int Small = 44;      // 보조 설명, 이름표, 윗줄 (본문보다 덜 중요한 글)
        public const int Tiny = 36;       // 작은 표(칩). 이보다 작은 글자는 쓰지 않는다
        public const int Title = 96;

        /// <summary>
        /// 화면 전체 글자 배율. 위 단계 값(1920×1080 기준)에 곱해서 실제 크기를 정한다.
        /// 11-26 승재: 캐릭터에 비해 글자가 커서 전체를 0.85배로 줄임(자막 64→54, 본문 56→48). 버튼 높이는 그대로.
        /// </summary>
        public const float FontScale = 0.85f;
        public static int F(int px) => Mathf.RoundToInt(px * FontScale);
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
            l.style.fontSize = F(size);
            l.style.color = color;
            l.style.whiteSpace = WhiteSpace.Normal;
            l.style.unityTextAlign = TextAnchor.MiddleCenter;
            l.style.marginLeft = 0; l.style.marginRight = 0; l.style.marginTop = 0; l.style.marginBottom = 0;
            l.style.paddingLeft = 0; l.style.paddingRight = 0; l.style.paddingTop = 0; l.style.paddingBottom = 0;
            ApplyFont(l, isBold);
            if (isBold) l.style.unityFontStyleAndWeight = hasFont ? FontStyle.Normal : FontStyle.Bold;
            // 큰 굵은 글씨는 한글 글자 사이가 벌어져 보여서 조금 좁힌다. 본문은 그대로 둔다.
            if (isBold && size >= Subtitle) l.style.letterSpacing = -1.5f;
            else if (isBold && size >= Body) l.style.letterSpacing = -0.5f;
            return l;
        }

        // ───────── 한국어 줄바꿈 ─────────
        // UI Toolkit 은 한글을 글자 단위로 꺾어서 「지정 계 / 좌로」처럼 낱말이 잘린다.
        // Words() 를 붙인 글상자는 띄어쓰기에서만 줄을 바꾼다(낱말 하나가 한 줄보다 길 때만 글자 단위).
        // 글을 바꿀 때는 label.text 대신 Ui.SetText(label, 글) 을 쓴다.

        sealed class WrapInfo { public string Raw; public float LastWidth = -1f; }

        /// <summary>띄어쓰기에서만 줄을 바꾸는 글상자로 만든다. 폭은 부모 칸의 폭을 따른다.</summary>
        public static Label Words(Label l)
        {
            if (l.userData is WrapInfo) return l;
            l.userData = new WrapInfo { Raw = l.text };
            l.RegisterCallback<GeometryChangedEvent>(_ => Rewrap(l, false));
            return l;
        }

        /// <summary>글 바꾸기. Words() 를 붙인 글상자는 줄바꿈을 다시 계산한다.</summary>
        public static void SetText(Label l, string text)
        {
            text = text ?? "";
            if (l.userData is WrapInfo w)
            {
                w.Raw = text;
                l.text = text;
                Rewrap(l, true);
                // 글자 크기를 같이 바꾼 경우 다음 프레임에 새 크기로 한 번 더 맞춘다.
                l.schedule.Execute(() => Rewrap(l, true));
            }
            else l.text = text;
        }

        static void Rewrap(Label l, bool force)
        {
            if (!(l.userData is WrapInfo w) || string.IsNullOrEmpty(w.Raw) || l.panel == null) return;
            var box = l.parent;
            if (box == null) return;
            float width = box.contentRect.width;
            // 가로줄 안에 있으면 옆 칸(아이콘 등)이 차지한 폭을 뺀다.
            if (box.resolvedStyle.flexDirection == FlexDirection.Row || box.resolvedStyle.flexDirection == FlexDirection.RowReverse)
            {
                foreach (var sib in box.Children())
                {
                    if (sib == l || sib.resolvedStyle.display == DisplayStyle.None || sib.resolvedStyle.position == Position.Absolute) continue;
                    width -= sib.layout.width + sib.resolvedStyle.marginLeft + sib.resolvedStyle.marginRight;
                }
            }
            var mw = l.resolvedStyle.maxWidth;
            if (mw.keyword == StyleKeyword.Undefined && mw.value > 0f) width = Mathf.Min(width, mw.value);
            width -= l.resolvedStyle.marginLeft + l.resolvedStyle.marginRight + l.resolvedStyle.paddingLeft + l.resolvedStyle.paddingRight
                     + l.resolvedStyle.borderLeftWidth + l.resolvedStyle.borderRightWidth;
            if (float.IsNaN(width) || width < 10f) return;
            if (!force && Mathf.Abs(width - w.LastWidth) < 0.5f) return;
            w.LastWidth = width;
            string wrapped = BreakAtSpaces(l, w.Raw, width + 0.5f);
            if (wrapped != l.text) l.text = wrapped;
        }

        static string BreakAtSpaces(Label l, string raw, float width)
        {
            var sb = new System.Text.StringBuilder(raw.Length + 8);
            var paragraphs = raw.Split('\n');
            for (int p = 0; p < paragraphs.Length; p++)
            {
                if (p > 0) sb.Append('\n');
                var words = paragraphs[p].Split(' ');
                string line = "";
                bool firstLine = true;
                foreach (var word in words)
                {
                    if (word.Length == 0) continue;
                    string candidate = line.Length == 0 ? word : line + " " + word;
                    if (line.Length > 0 && Measure(l, candidate) > width)
                    {
                        if (!firstLine) sb.Append('\n');
                        sb.Append(line);
                        firstLine = false;
                        line = word;
                    }
                    else line = candidate;
                }
                if (!firstLine) sb.Append('\n');
                sb.Append(line);
            }
            return sb.ToString();
        }

        /// <summary>뜻 단위 줄바꿈: 문장이 끝나는 곳(. ! ?) 뒤에서 줄을 바꾼다. 상황 안내·해설처럼 짧은 문장 두세 개짜리 글에 쓴다.</summary>
        public static string Sentences(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return System.Text.RegularExpressions.Regex.Replace(text.Trim(), @"(?<=[.!?。])\s+(?=\S)", "\n");
        }

        static float Measure(Label l, string s) =>
            l.MeasureTextSize(s, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;

        public enum Kind { Primary, Secondary, Danger, Ghost }

        public static Button Btn(string text, Action onClick, Kind kind = Kind.Primary, int size = Body, float minWidth = 360f, float height = ButtonHeight)
        {
            var b = new Button(onClick) { text = text };
            b.style.fontSize = F(size);
            b.style.height = height;
            b.style.minWidth = minWidth;
            b.style.paddingLeft = 48; b.style.paddingRight = 48;
            b.style.marginLeft = 16; b.style.marginRight = 16; b.style.marginTop = 0; b.style.marginBottom = 0;
            b.style.unityTextAlign = TextAnchor.MiddleCenter;
            b.style.whiteSpace = WhiteSpace.NoWrap;
            Radius(b, height * 0.22f);
            ApplyFont(b, true);
            Paint(b, kind);
            return b;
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
        public const string Goal = "다섯 사람의 전화 중\n사기꾼 한 명을 찾아보세요.";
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
        public const string GuideSubtitle = "이 중 한 명이 사기꾼!\n다 듣고 골라 주세요.";
        public const string GuideVoice = "다섯 사람이 각각 나에게 전화를 걸어왔다고 생각해 보세요. 이 중 한 명은 사기꾼이에요. 다 듣고 골라 주세요.";
        public const string ChooseTitle = "누가 사기꾼일까?";
        public const string ChooseGuide = "사기꾼이라고 생각하는 사람을 눌러 주세요.";
        public const string Confirm = "확인";
        public const string Judging = "정답을 확인하고 있어요…";
        public const string Correct = "정답이에요! +1점";
        public const string Wrong = "아쉬워요. +0점";
        public const string MyPick = "내가 고름";
        public const string Scammer = "사기꾼";
        public const string NextRound = "다음 라운드";
        public const string IfFooled = "이미 속았다면?";
        public const string DangerTitle = "위험 신호였던 말";
        public const string RoundsDone = "3라운드가 끝났어요!";
        public const string LetsPretend = "이번엔 이미 속았다고 해 볼게요.";
        public const string HowToOrder = "카드를 끌어서 칸에 놓거나,\n누르면 빈 칸에 차례로 들어가요.";
        public const string OrderSuffix = "\n할 일을 순서대로 칸에 놓아 주세요.";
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
        public static string ScamWas(string job, int slot) => $"사기꾼은 {job} {slot + 1}{(HasBatchim(slot + 1) ? "이었어요" : "였어요")}";
        public static string ThemeScore(int score) => $"이번 테마 점수 {score} / 3";
        public static string DoneBadge(int correct) => $"완료 {correct}/3";
        public static string ThemeTotal(int correct) => $"3라운드 중 {correct}개 맞혔어요";
        public static string AftercareTop(string theme) => $"{theme} · 사후 대처 연습";

        // 1(일) 3(삼) 6(육) 7(칠) 8(팔) 0 은 받침 있음 → 「이었어요」, 2 4 5 9 는 「였어요」
        static bool HasBatchim(int n) => n == 1 || n == 3 || n == 6 || n == 7 || n == 8 || n == 0;
    }
}
