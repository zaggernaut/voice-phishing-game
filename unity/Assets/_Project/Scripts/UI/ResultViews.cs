using System;
using System.Collections.Generic;
using Phishing.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>
    /// D-1 ~ D-4 채점. 무대를 가리는 전체 화면으로 바뀐다(윗줄 [✕ 그만두기] 는 그대로 보임).
    /// 위: ○/× + 결과 · 가운데 카드: 위험 신호였던 말 + 해설 + 고정 문구 · 아래: [다음 라운드]/[이미 속았다면?]
    /// </summary>
    public class RoundResultView
    {
        public readonly VisualElement Root;
        public event Action NextPressed;

        readonly Label mark, headline, sub, dangerTitle, danger, explanation, motto;
        readonly Button next;

        public RoundResultView()
        {
            Root = Ui.Box("D");
            Root.style.position = Position.Absolute;
            Root.style.left = 0; Root.style.right = 0; Root.style.bottom = 0;
            Root.style.top = 130; // HudView 윗줄 높이. 윗줄은 보이게 둔다.
            Root.style.backgroundColor = Ui.Cream;
            Root.style.flexDirection = FlexDirection.Column;
            Root.style.alignItems = Align.Center;
            Root.style.justifyContent = Justify.SpaceEvenly;
            Ui.Pad(Root, 16, 80);

            // 결과 줄: ○ 정답이에요! +1점
            var head = Ui.Box();
            head.style.alignItems = Align.Center;
            var headRow = Ui.Row();
            mark = Ui.Text("○", 120, Ui.Green, true);
            mark.style.marginRight = 24;
            headline = Ui.Text("", 84, Ui.Green, true);
            headRow.Add(mark); headRow.Add(headline);
            head.Add(headRow);
            sub = Ui.Text("", Ui.Body, Ui.Ink, true);
            sub.style.marginTop = 4;
            head.Add(sub);
            Root.Add(head);

            // 가운데 카드: 위험 신호였던 말 + 해설 + 고정 문구
            var card = Ui.Card(Ui.Paper, 36, 36, 64);
            card.style.width = Length.Percent(100);
            card.style.maxWidth = 1640;
            card.style.flexShrink = 1;
            dangerTitle = Ui.Text("", Ui.Small, Ui.Red, true);
            dangerTitle.style.unityTextAlign = TextAnchor.MiddleLeft;
            danger = Ui.Words(Ui.Text("", 64, Ui.Ink, true));
            danger.style.unityTextAlign = TextAnchor.MiddleLeft;
            danger.style.marginTop = 10;
            explanation = Ui.Words(Ui.Text("", Ui.Body, Ui.Ink));
            explanation.style.unityTextAlign = TextAnchor.MiddleLeft;
            explanation.style.marginTop = 22;
            motto = Ui.Text("", 60, Ui.Blue, true);
            motto.style.unityTextAlign = TextAnchor.MiddleLeft;
            motto.style.marginTop = 26;
            card.Add(dangerTitle); card.Add(danger); card.Add(explanation); card.Add(motto);
            Root.Add(card);

            next = Ui.Btn(Txt.NextRound, () => NextPressed?.Invoke(), Ui.Kind.Primary, 60, 520, 150);
            next.style.flexShrink = 0;
            Root.Add(next);
        }

        public void Show(bool correct, string job, int scamSlot, int themeScore, bool lastRound, string dangerText, string explanationText, string mottoText)
        {
            mark.text = correct ? "○" : "×";
            mark.style.color = correct ? Ui.Green : Ui.Red;
            headline.text = correct ? Txt.Correct : Txt.Wrong;
            headline.style.color = correct ? Ui.Green : Ui.Red;
            // 오답이면 누가 사기꾼이었는지 + 점수, 정답이면 점수만
            sub.text = correct ? Txt.ThemeScore(themeScore) : $"{Txt.ScamWas(job, scamSlot)} · {Txt.ThemeScore(themeScore)}";
            dangerTitle.text = $"{Txt.DangerTitle} · {Txt.Person(job, scamSlot)}";
            Ui.SetText(danger, $"“{dangerText}”");
            Ui.SetText(explanation, Ui.Sentences(explanationText));
            motto.text = mottoText;
            next.text = lastRound ? Txt.IfFooled : Txt.NextRound;
        }

        public void SetNextEnabled(bool on) => Ui.Enable(next, on);
    }

    /// <summary>G-e 테마 결과</summary>
    public class ThemeResultView
    {
        public readonly VisualElement Root;
        public event Action HomePressed, OtherThemePressed;
        readonly Label themeName, total;
        readonly VisualElement marks, phrases;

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
            phrases.style.width = 1500; // 폭을 고정해야 줄바꿈 계산이 흔들리지 않는다
            Root.Add(phrases);
            Root.Add(Ui.Gap(50));
            var row = Ui.Row();
            row.Add(Ui.Btn(Txt.Home, () => HomePressed?.Invoke(), Ui.Kind.Secondary, Ui.Body, 420));
            row.Add(Ui.Btn(Txt.OtherTheme, () => OtherThemePressed?.Invoke(), Ui.Kind.Primary, Ui.Body, 420));
            Root.Add(row);
        }

        public void Show(ThemeData theme, bool?[] results, int score)
        {
            themeName.text = theme.name;
            total.text = Txt.ThemeTotal(score);
            marks.Clear();
            for (int i = 0; i < results.Length; i++)
            {
                bool ok = results[i] == true;
                var box = Ui.Card(ok ? Ui.Green : Ui.Red, 28, 18, 40);
                box.style.marginLeft = 18; box.style.marginRight = 18;
                box.style.alignItems = Align.Center;
                box.Add(Ui.Text($"라운드 {i + 1}", Ui.Small, Ui.Paper, true));
                box.Add(Ui.Text(ok ? "○" : "×", 96, Ui.Paper, true));
                marks.Add(box);
            }
            phrases.Clear();
            phrases.Add(Ui.Text(Txt.DangerTitle, Ui.Tiny + 4, Ui.Red, true));
            foreach (var r in theme.rounds)
            {
                foreach (var l in r.lines)
                {
                    if (!l.IsScam) continue;
                    var t = Ui.Words(Ui.Text("", 44, Ui.Ink));
                    t.style.marginTop = 10;
                    phrases.Add(t);
                    Ui.SetText(t, $"“{l.danger}”");
                }
            }
        }
    }
}
