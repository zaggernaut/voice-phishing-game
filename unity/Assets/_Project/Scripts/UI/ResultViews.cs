using System;
using System.Collections.Generic;
using Phishing.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>D-1 ~ D-4 채점. 아래쪽 판, 두 단계(11-30 결정):
    /// 1단계 = 결과(○/×) · 위험 신호였던 말 + 해설 · 오른쪽에 고정 문구(작게)와 [다음]
    /// 2단계 = 고정 문구 「끊고, 확인하고, 알린다.」 크게 · 그 아래 [다음 라운드]/[이미 속았다면?]
    /// 머리 위 [보기]를 누르면 해설(또는 고정 문구) 자리에 그 사람 대사가 크게 나오고, [닫기]로 돌아온다(12-01)
    /// 12-02 A안 수정본: 흰 판 위쪽에 맞으면 초록·틀리면 빨강 띠, 위에 결과 줄 → 가는 선 → 내용, 버튼은 입체.</summary>
    public class RoundResultView
    {
        public readonly VisualElement Root;
        public event Action NextPressed;

        readonly Label mark, headline, scamWas, score, dangerTitle, danger, explanation, motto;
        readonly Button next;
        readonly VisualElement header, divider, body, mid, rightCol, mottoBox, lineBox;
        readonly Label mottoBig, lineTitle, lineQuote;
        bool lastRound;
        bool lineOpen;

        /// <summary>1 = 결과·해설, 2 = 고정 문구</summary>
        public int Step { get; private set; } = 1;

        public RoundResultView()
        {
            Root = Ui.Card(Ui.Paper, 39, 21, 42);
            Root.name = "D";
            Root.style.position = Position.Absolute;
            Root.style.left = 30; Root.style.right = 30; Root.style.bottom = 33;
            Root.style.minHeight = 444;
            Root.style.paddingBottom = 33;
            Root.style.borderTopWidth = 15; // 위쪽 색 띠(맞음 초록 / 틀림 빨강)
            Root.style.flexDirection = FlexDirection.Column;

            // 결과 줄: ○ 정답이에요! +1점 (틀리면 「사기꾼은 ○○ n이었어요」) ······ 이번 테마 점수 n / 3
            header = Ui.Box();
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;
            header.style.height = 87;
            mark = Ui.Text("○", 75, Ui.Green, true);
            mark.style.marginRight = 18;
            headline = Ui.Head("", 60, Ui.Green);
            scamWas = Ui.Text("", Ui.Small, Ui.Ink, true);
            scamWas.style.marginLeft = 24;
            var spacer = Ui.Box(); spacer.style.flexGrow = 1;
            score = Ui.Text("", 39, Ui.Gray, true);
            header.Add(mark); header.Add(headline); header.Add(scamWas); header.Add(spacer); header.Add(score);
            Root.Add(header);

            divider = Ui.Box();
            divider.style.height = 3;
            divider.style.backgroundColor = (Color)new Color32(0xEE, 0xE8, 0xDD, 0xFF);
            divider.style.marginTop = 18; divider.style.marginBottom = 18;
            Root.Add(divider);

            body = Ui.Box();
            body.style.flexDirection = FlexDirection.Row;
            body.style.alignItems = Align.Stretch;
            body.style.flexGrow = 1;
            Root.Add(body);

            mid = Ui.Box();
            mid.style.flexGrow = 1; mid.style.flexShrink = 1;
            dangerTitle = Ui.Text("", 34, Ui.Red, true);
            dangerTitle.style.unityTextAlign = TextAnchor.MiddleLeft;
            danger = Ui.Text("", 54, Ui.Ink, true);
            danger.style.unityTextAlign = TextAnchor.MiddleLeft;
            danger.style.marginTop = 6;
            danger.style.alignSelf = Align.FlexStart;
            danger.style.backgroundColor = (Color)new Color32(0xFE, 0xE2, 0xE2, 0xFF); // 형광펜처럼 옅은 빨강
            Ui.Radius(danger, 9); Ui.Pad(danger, 0, 9);
            explanation = Ui.Text("", 42, new Color32(0x37, 0x41, 0x51, 0xFF));
            explanation.style.unityTextAlign = TextAnchor.MiddleLeft;
            explanation.style.marginTop = 12;
            mid.Add(dangerTitle); mid.Add(danger); mid.Add(explanation);
            body.Add(mid);

            // [보기]로 연 사람 대사: 해설 자리와 같은 모양으로 (12-01)
            lineBox = Ui.Box("D-Line");
            lineBox.style.flexGrow = 1; lineBox.style.flexShrink = 1;
            lineTitle = Ui.Text("", 34, Ui.Blue, true);
            lineTitle.style.unityTextAlign = TextAnchor.MiddleLeft;
            lineQuote = Ui.Text("", 44, Ui.Ink, true);
            lineQuote.style.unityTextAlign = TextAnchor.MiddleLeft;
            lineQuote.style.marginTop = 9;
            lineBox.Add(lineTitle); lineBox.Add(lineQuote);
            body.Add(lineBox);
            Ui.Show(lineBox, false);

            // 2단계: 고정 문구만 크게 + 그 아래 버튼
            mottoBox = Ui.Box("D-Motto");
            mottoBox.style.flexGrow = 1; mottoBox.style.flexShrink = 1;
            mottoBox.style.alignItems = Align.Center;
            mottoBox.style.justifyContent = Justify.Center;
            mottoBox.style.minHeight = 330;
            mottoBig = Ui.Head("", 99, Ui.Blue);
            mottoBig.style.marginBottom = 40;
            mottoBox.Add(mottoBig);
            body.Add(mottoBox);

            // 1단계 오른쪽: 고정 문구(작게) + [다음]
            rightCol = Ui.Box();
            rightCol.style.width = 435; rightCol.style.flexShrink = 0;
            rightCol.style.marginLeft = 42;
            rightCol.style.justifyContent = Justify.SpaceBetween;
            motto = Ui.Text("", 44, Ui.Blue, true);
            motto.style.whiteSpace = WhiteSpace.NoWrap;
            rightCol.Add(motto);
            body.Add(rightCol);

            next = Ui.Btn(Txt.NextRound, () => NextPressed?.Invoke(), Ui.Kind.Primary, 60, 435, 144);
            next.style.marginLeft = 0; next.style.marginRight = 0;
            next.style.flexShrink = 0;
            rightCol.Add(next);
        }

        public void Show(bool correct, string job, int scamSlot, int themeScore, bool lastRound, string dangerText, string explanationText, string mottoText)
        {
            var accent = correct ? Ui.Green : Ui.Red;
            Root.style.borderTopColor = accent;
            mark.text = correct ? "○" : "×";
            mark.style.color = accent;
            headline.text = correct ? Txt.Correct : Txt.Wrong;
            headline.style.color = accent;
            scamWas.text = correct ? "" : Txt.ScamWas(job, scamSlot);
            Ui.Show(scamWas, !correct);
            score.text = Txt.ThemeScore(themeScore);
            dangerTitle.text = $"{Txt.DangerTitle} ({Txt.Person(job, scamSlot)})";
            danger.text = $"“{dangerText}”";
            explanation.text = explanationText;
            motto.text = mottoText;
            mottoBig.text = mottoText;
            this.lastRound = lastRound;
            SetStep(1);
        }

        /// <summary>1단계(결과·해설, [다음]) ↔ 2단계(고정 문구, [다음 라운드]/[이미 속았다면?]). 단계가 바뀌면 열어 본 대사는 닫는다.</summary>
        public void SetStep(int step)
        {
            Step = step;
            lineOpen = false;
            ApplyView();
            next.text = step == 1 ? Txt.Next : (lastRound ? Txt.IfFooled : Txt.NextRound);
        }

        /// <summary>머리 위 [보기]로 연 사람 대사를 해설(2단계면 고정 문구) 자리에 보여 준다. 사기꾼이면 제목이 빨강.</summary>
        public void ShowLine(string title, string text, bool scam)
        {
            lineTitle.text = title;
            lineTitle.style.color = scam ? Ui.Red : Ui.Blue;
            lineQuote.text = $"“{text}”";
            lineOpen = true;
            ApplyView();
        }

        /// <summary>[닫기]: 해설(또는 고정 문구)로 돌아간다.</summary>
        public void HideLine()
        {
            lineOpen = false;
            ApplyView();
        }

        void ApplyView()
        {
            bool motto2 = Step == 2 && !lineOpen; // 2단계 고정 문구 화면: 문구 아래 가운데에 버튼
            Ui.Show(header, Step == 1);
            Ui.Show(divider, Step == 1);
            Ui.Show(mid, Step == 1 && !lineOpen);
            Ui.Show(mottoBox, motto2);
            Ui.Show(lineBox, lineOpen);
            Ui.Show(rightCol, !motto2);
            Ui.Show(motto, Step == 1);
            if (motto2) { if (next.parent != mottoBox) mottoBox.Add(next); }
            else if (next.parent != rightCol) rightCol.Add(next);
        }

        public void SetNextEnabled(bool on) => Ui.Enable(next, on);
    }

    /// <summary>G-e 테마 결과. 12-01: 한꺼번에 뜨지 않고 차례로 나타난다 —
    /// 테마 이름·점수 → (GameFlow 가 RevealRound 로) 라운드 칸 하나씩 톡 튀어나옴 → (RevealRest) 위험 구절·버튼</summary>
    public class ThemeResultView
    {
        public readonly VisualElement Root;
        public event Action HomePressed, OtherThemePressed;
        readonly Label themeName, total;
        readonly VisualElement marks, phrases, buttons;
        readonly List<VisualElement> boxes = new List<VisualElement>();

        public ThemeResultView()
        {
            Root = Ui.Box("G-e");
            Ui.Fill(Root); Ui.Center(Root);
            Root.style.backgroundColor = Ui.Cream;
            themeName = Ui.Head("", 60, Ui.Gray);
            Root.Add(themeName);
            Root.Add(Ui.Gap(12));
            total = Ui.Head("", 87, Ui.Ink);
            Root.Add(total);
            Root.Add(Ui.Gap(36));
            marks = Ui.Row();
            Root.Add(marks);
            Root.Add(Ui.Gap(36));
            phrases = Ui.Card(Ui.Paper, 33, 21, 45);
            Ui.Border(phrases, 4, new Color32(0xE2, 0xD8, 0xC6, 0xFF));
            phrases.style.width = 1350;
            phrases.style.maxWidth = Length.Percent(90);
            Root.Add(phrases);
            Root.Add(Ui.Gap(42));
            buttons = Ui.Row();
            buttons.Add(Ui.Btn(Txt.Home, () => HomePressed?.Invoke(), Ui.Kind.Secondary, Ui.Body, 420, 138));
            buttons.Add(Ui.Btn(Txt.OtherTheme, () => OtherThemePressed?.Invoke(), Ui.Kind.Primary, Ui.Body, 420, 138));
            Root.Add(buttons);
            Motion(phrases, 0.4f, EasingMode.EaseOut);
            Motion(buttons, 0.4f, EasingMode.EaseOut);
        }

        /// <summary>나타날 때 움직임: 흐릿함(opacity)·크기(scale)·위치(translate)가 seconds 동안 부드럽게 바뀐다.</summary>
        static void Motion(VisualElement e, float seconds, EasingMode ease)
        {
            var t = new TimeValue(seconds, TimeUnit.Second);
            e.style.transitionProperty = new List<StylePropertyName> { new StylePropertyName("opacity"), new StylePropertyName("scale"), new StylePropertyName("translate") };
            e.style.transitionDuration = new List<TimeValue> { t, t, t };
            e.style.transitionTimingFunction = new List<EasingFunction> { new EasingFunction(ease), new EasingFunction(ease), new EasingFunction(ease) };
        }

        public void Show(ThemeData theme, bool?[] results, int score)
        {
            themeName.text = theme.name;
            total.text = Txt.ThemeTotal(score);
            marks.Clear();
            boxes.Clear();
            for (int i = 0; i < results.Length; i++)
            {
                bool ok = results[i] == true;
                var box = Ui.Card(ok ? Ui.Green : Ui.Red, 36, 12, 12);
                Ui.Border(box, 6, ok ? (Color)new Color32(0x14, 0x53, 0x2D, 0xFF) : (Color)new Color32(0x7F, 0x1D, 0x1D, 0xFF));
                box.style.width = 225; box.style.height = 210;
                box.style.marginLeft = 18; box.style.marginRight = 18;
                box.style.alignItems = Align.Center;
                box.style.justifyContent = Justify.Center;
                box.Add(Ui.Head($"라운드 {i + 1}", 37, Ui.Paper));
                box.Add(Ui.Text(ok ? "○" : "×", 96, Ui.Paper, true));
                // 처음엔 작고 안 보이게 → RevealRound 에서 톡 튀어나옴
                Motion(box, 0.35f, EasingMode.EaseOutBack);
                box.style.opacity = 0f;
                box.style.scale = new Scale(new Vector3(0.6f, 0.6f, 1f));
                marks.Add(box);
                boxes.Add(box);
            }
            // 위험 구절·버튼도 처음엔 숨겨 두고(버튼은 안 눌리게) RevealRest 에서 아래에서 올라오며 나타남
            phrases.style.opacity = 0f; phrases.style.translate = new Translate(0, 30);
            buttons.style.opacity = 0f; buttons.style.translate = new Translate(0, 30);
            buttons.SetEnabled(false);
            phrases.Clear();
            var pt = Ui.Text(Txt.DangerTitle, Ui.Tiny + 4, Ui.Red, true);
            pt.style.unityTextAlign = TextAnchor.MiddleLeft;
            phrases.Add(pt);
            foreach (var r in theme.rounds)
            {
                foreach (var l in r.lines)
                {
                    if (!l.IsScam) continue;
                    var t = Ui.Text($"“{l.danger}”", 39, Ui.Ink, true);
                    t.style.unityTextAlign = TextAnchor.MiddleLeft;
                    t.style.marginTop = 10;
                    phrases.Add(t);
                }
            }
        }

        /// <summary>라운드 칸 하나를 톡 튀어나오게 한다(GameFlow 가 효과음과 함께 부름).</summary>
        public void RevealRound(int i)
        {
            if (i < 0 || i >= boxes.Count) return;
            boxes[i].style.opacity = 1f;
            boxes[i].style.scale = new Scale(Vector3.one);
        }

        /// <summary>남은 것(위험 구절, 버튼)을 아래에서 올라오며 나타나게 하고 버튼을 켠다. 라운드 칸이 덜 나왔으면 마저 보인다.</summary>
        public void RevealRest()
        {
            for (int i = 0; i < boxes.Count; i++) RevealRound(i);
            phrases.style.opacity = 1f; phrases.style.translate = new Translate(0, 0);
            buttons.style.opacity = 1f; buttons.style.translate = new Translate(0, 0);
            buttons.SetEnabled(true);
        }
    }
}
