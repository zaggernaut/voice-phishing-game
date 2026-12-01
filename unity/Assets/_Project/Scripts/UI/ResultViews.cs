using System;
using System.Collections.Generic;
using Phishing.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>D-1 ~ D-4 채점. 아래쪽 판, 두 단계(11-30 결정):
    /// 1단계 = 결과(○/×) · 위험 신호였던 말 + 해설 · [다음]
    /// 2단계 = 고정 문구 「끊고, 확인하고, 알린다.」 크게 · [다음 라운드]/[이미 속았다면?]
    /// 머리 위 [보기]를 누르면 해설(또는 고정 문구) 자리에 그 사람 대사가 크게 나오고, [닫기]로 돌아온다(12-01)</summary>
    public class RoundResultView
    {
        public readonly VisualElement Root;
        public event Action NextPressed;

        readonly Label mark, headline, scamWas, score, dangerTitle, danger, explanation, motto;
        readonly Button next;
        readonly VisualElement left, mid, mottoBox, lineBox;
        readonly Label mottoBig, lineTitle, lineQuote;
        bool lastRound;
        bool lineOpen;

        /// <summary>1 = 결과·해설, 2 = 고정 문구</summary>
        public int Step { get; private set; } = 1;

        public RoundResultView()
        {
            Root = Ui.Card(new Color(1f, 1f, 1f, 0.97f), 36, 30, 44);
            Root.name = "D";
            Root.style.position = Position.Absolute;
            Root.style.left = 30; Root.style.right = 30; Root.style.bottom = 24;
            Root.style.flexDirection = FlexDirection.Row;
            Root.style.alignItems = Align.Center;

            left = Ui.Box();
            left.style.width = 520; left.style.flexShrink = 0;
            left.style.alignItems = Align.Center;
            var head = Ui.Row();
            mark = Ui.Text("○", 110, Ui.Green, true);
            mark.style.marginRight = 16;
            headline = Ui.Text("", 60, Ui.Green, true);
            head.Add(mark); head.Add(headline);
            left.Add(head);
            scamWas = Ui.Text("", Ui.Small, Ui.Ink, true);
            scamWas.style.marginTop = 10;
            left.Add(scamWas);
            score = Ui.Text("", Ui.Small, Ui.Gray, true);
            score.style.marginTop = 10;
            left.Add(score);
            Root.Add(left);

            mid = Ui.Box();
            mid.style.flexGrow = 1; mid.style.flexShrink = 1;
            mid.style.marginLeft = 30; mid.style.marginRight = 30;
            Ui.Border(mid, 0, Ui.Paper);
            mid.style.borderLeftWidth = 4; mid.style.borderLeftColor = new Color(0f, 0f, 0f, 0.12f);
            mid.style.paddingLeft = 36;
            dangerTitle = Ui.Text("", Ui.Tiny + 4, Ui.Red, true);
            dangerTitle.style.unityTextAlign = TextAnchor.MiddleLeft;
            danger = Ui.Text("", 54, Ui.Ink, true);
            danger.style.unityTextAlign = TextAnchor.MiddleLeft;
            danger.style.marginTop = 6;
            explanation = Ui.Text("", 42, Ui.Ink);
            explanation.style.unityTextAlign = TextAnchor.MiddleLeft;
            explanation.style.marginTop = 14;
            motto = Ui.Text("", 46, Ui.Blue, true);
            motto.style.unityTextAlign = TextAnchor.MiddleLeft;
            motto.style.marginTop = 18;
            mid.Add(dangerTitle); mid.Add(danger); mid.Add(explanation); mid.Add(motto);
            Root.Add(mid);
            Ui.Show(motto, false); // 고정 문구는 2단계에서 따로 크게

            // [보기]로 연 사람 대사: 해설 자리와 같은 모양으로 (12-01)
            lineBox = Ui.Box("D-Line");
            lineBox.style.flexGrow = 1; lineBox.style.flexShrink = 1;
            lineBox.style.marginLeft = 30; lineBox.style.marginRight = 30;
            lineBox.style.borderLeftWidth = 4; lineBox.style.borderLeftColor = new Color(0f, 0f, 0f, 0.12f);
            lineBox.style.paddingLeft = 36;
            lineTitle = Ui.Text("", Ui.Tiny + 4, Ui.Blue, true);
            lineTitle.style.unityTextAlign = TextAnchor.MiddleLeft;
            lineQuote = Ui.Text("", 44, Ui.Ink, true);
            lineQuote.style.unityTextAlign = TextAnchor.MiddleLeft;
            lineQuote.style.marginTop = 10;
            lineBox.Add(lineTitle); lineBox.Add(lineQuote);
            Root.Add(lineBox);
            Ui.Show(lineBox, false);

            // 2단계: 고정 문구만 크게
            mottoBox = Ui.Box("D-Motto");
            mottoBox.style.flexGrow = 1; mottoBox.style.flexShrink = 1;
            mottoBox.style.alignItems = Align.Center;
            mottoBox.style.justifyContent = Justify.Center;
            mottoBox.style.minHeight = 200;
            mottoBig = Ui.Text("", Ui.Title, Ui.Blue, true);
            mottoBox.Add(mottoBig);
            Root.Add(mottoBox);

            next = Ui.Btn(Txt.NextRound, () => NextPressed?.Invoke(), Ui.Kind.Primary, 54, 380, 160);
            next.style.flexShrink = 0;
            Root.Add(next);
        }

        public void Show(bool correct, string job, int scamSlot, int themeScore, bool lastRound, string dangerText, string explanationText, string mottoText)
        {
            mark.text = correct ? "○" : "×";
            mark.style.color = correct ? Ui.Green : Ui.Red;
            headline.text = correct ? Txt.Correct : Txt.Wrong;
            headline.style.color = correct ? Ui.Green : Ui.Red;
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
            Ui.Show(left, Step == 1);
            Ui.Show(mid, Step == 1 && !lineOpen);
            Ui.Show(mottoBox, Step == 2 && !lineOpen);
            Ui.Show(lineBox, lineOpen);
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
            themeName = Ui.Text("", 64, Ui.Gray, true);
            Root.Add(themeName);
            Root.Add(Ui.Gap(16));
            total = Ui.Text("", 88, Ui.Ink, true);
            Root.Add(total);
            Root.Add(Ui.Gap(40));
            marks = Ui.Row();
            Root.Add(marks);
            Root.Add(Ui.Gap(40));
            phrases = Ui.Card(Ui.Paper, 28, 24, 40);
            phrases.style.maxWidth = 1500;
            Root.Add(phrases);
            Root.Add(Ui.Gap(50));
            buttons = Ui.Row();
            buttons.Add(Ui.Btn(Txt.Home, () => HomePressed?.Invoke(), Ui.Kind.Secondary, Ui.Body, 420));
            buttons.Add(Ui.Btn(Txt.OtherTheme, () => OtherThemePressed?.Invoke(), Ui.Kind.Primary, Ui.Body, 420));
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
                var box = Ui.Card(ok ? Ui.Green : Ui.Red, 28, 18, 40);
                box.style.marginLeft = 18; box.style.marginRight = 18;
                box.style.alignItems = Align.Center;
                box.Add(Ui.Text($"라운드 {i + 1}", Ui.Small, Ui.Paper, true));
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
            phrases.Add(Ui.Text(Txt.DangerTitle, Ui.Tiny + 4, Ui.Red, true));
            foreach (var r in theme.rounds)
            {
                foreach (var l in r.lines)
                {
                    if (!l.IsScam) continue;
                    var t = Ui.Text($"“{l.danger}”", 40, Ui.Ink);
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
