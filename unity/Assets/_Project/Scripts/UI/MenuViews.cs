using System;
using System.Collections.Generic;
using Phishing.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>L-0 불러오는 중 / L-1 실패</summary>
    public class LoadingView
    {
        public readonly VisualElement Root;
        public event Action RetryPressed;
        readonly VisualElement bar;
        readonly Label message;
        readonly Button retry;

        public LoadingView()
        {
            Root = Ui.Box("L-0");
            Ui.Fill(Root); Ui.Center(Root);
            Root.style.backgroundColor = Ui.Cream;
            Root.Add(Ui.Text(Txt.GameTitle, Ui.Title, Ui.Ink, true));
            Root.Add(Ui.Gap(60));
            var track = Ui.Box();
            track.style.width = 900; track.style.height = 36;
            track.style.backgroundColor = new Color(0f, 0f, 0f, 0.12f);
            Ui.Radius(track, 18);
            bar = Ui.Box();
            bar.style.height = Length.Percent(100);
            bar.style.width = Length.Percent(0);
            bar.style.backgroundColor = Ui.Blue;
            Ui.Radius(bar, 18);
            track.Add(bar);
            Root.Add(track);
            Root.Add(Ui.Gap(40));
            message = Ui.Text(Txt.Loading, Ui.Body, Ui.Ink);
            Root.Add(message);
            Root.Add(Ui.Gap(40));
            retry = Ui.Btn(Txt.TryAgain, () => RetryPressed?.Invoke());
            Root.Add(retry);
            SetFailed(false);
        }

        public void SetProgress(float p) => bar.style.width = Length.Percent(Mathf.Clamp01(p) * 100f);

        public void SetFailed(bool failed)
        {
            message.text = failed ? Txt.LoadFail : Txt.Loading;
            Ui.Show(retry, failed);
        }
    }

    /// <summary>S01 첫 화면</summary>
    public class StartView
    {
        public readonly VisualElement Root;
        public event Action StartPressed;

        public StartView()
        {
            Root = Ui.Box("S01");
            Ui.Fill(Root); Ui.Center(Root);
            Root.style.backgroundColor = new Color(Ui.Cream.r, Ui.Cream.g, Ui.Cream.b, 0.94f);
            Root.Add(Ui.Text(Txt.GameTitle, 140, Ui.Ink, true));
            Root.Add(Ui.Gap(36));
            Root.Add(Ui.Text(Txt.Goal, Ui.Body, Ui.Ink));
            Root.Add(Ui.Gap(90));
            Root.Add(Ui.Btn(Txt.Start, () => StartPressed?.Invoke(), Ui.Kind.Primary, 72, 520, 170));
        }
    }

    /// <summary>T-1 ~ T-4 테마 고르기. 끝낸 테마는 「완료 n/3」, 고르면 「다시 도전」.</summary>
    public class ThemeSelectView
    {
        public readonly VisualElement Root;
        public event Action BackPressed;
        public event Action<string> ThemePicked;
        public event Action StartPressed;

        readonly Dictionary<string, VisualElement> cards = new Dictionary<string, VisualElement>();
        readonly Dictionary<string, Label> badges = new Dictionary<string, Label>();
        readonly Dictionary<string, Label> checks = new Dictionary<string, Label>();
        readonly Button startButton;
        readonly Label demoBadge;

        public ThemeSelectView(IList<ThemeData> themes)
        {
            Root = Ui.Box("T");
            Ui.Fill(Root);
            Root.style.backgroundColor = Ui.Cream;
            Root.style.flexDirection = FlexDirection.Column;
            Root.style.alignItems = Align.Center;
            Ui.Pad(Root, 40, 60);

            var top = Ui.Box();
            top.style.flexDirection = FlexDirection.Row;
            top.style.alignSelf = Align.Stretch;
            top.style.justifyContent = Justify.SpaceBetween;
            top.Add(Ui.Btn(Txt.Back, () => BackPressed?.Invoke(), Ui.Kind.Secondary, Ui.Small, 300, 120));
            demoBadge = Ui.Text(Txt.Demo, Ui.Tiny, Ui.Paper, true);
            demoBadge.style.backgroundColor = Ui.Orange;
            Ui.Radius(demoBadge, 12); Ui.Pad(demoBadge, 8, 20);
            demoBadge.style.alignSelf = Align.Center;
            top.Add(demoBadge);
            Root.Add(top);

            Root.Add(Ui.Gap(20));
            Root.Add(Ui.Text(Txt.ThemeQuestion, 80, Ui.Ink, true));
            Root.Add(Ui.Gap(50));

            var row = Ui.Row();
            foreach (var t in themes)
            {
                string id = t.id;
                var card = Ui.Card(Ui.Paper, 36, 30, 20);
                card.style.width = 320; card.style.height = 440;
                card.style.marginLeft = 14; card.style.marginRight = 14;
                card.style.justifyContent = Justify.Center;
                card.style.alignItems = Align.Center;
                Ui.Border(card, 4, new Color(0f, 0f, 0f, 0.15f));
                var check = Ui.Text("✓", 64, Ui.Blue, true);
                check.style.position = Position.Absolute; check.style.top = 12; check.style.right = 22;
                card.Add(check);
                card.Add(Ui.Text(t.name, 54, Ui.Ink, true));
                card.Add(Ui.Gap(24));
                card.Add(Ui.Text(t.summary, Ui.Tiny + 6, Ui.Gray));
                card.Add(Ui.Gap(30));
                var badge = Ui.Text("", Ui.Tiny + 4, Ui.Paper, true);
                badge.style.backgroundColor = Ui.Green;
                Ui.Radius(badge, 14); Ui.Pad(badge, 10, 22);
                card.Add(badge);
                card.RegisterCallback<ClickEvent>(_ => ThemePicked?.Invoke(id));
                Ui.AddPressEffect(card); // 테마 카드도 버튼처럼: 누르면 진해지고, 마우스를 올리면 살짝 커짐 (12-01)
                row.Add(card);
                cards[id] = card; badges[id] = badge; checks[id] = check;
            }
            Root.Add(row);

            Root.Add(Ui.Gap(60));
            startButton = Ui.Btn(Txt.StartTheme, () => StartPressed?.Invoke(), Ui.Kind.Primary, 64, 520, 160);
            Root.Add(startButton);
        }

        /// <summary>표시 갱신. selected 가 null 이면 T-1/T-3(시작 비활성).</summary>
        public void Refresh(string selected, bool demo)
        {
            foreach (var kv in cards)
            {
                string id = kv.Key;
                bool done = SessionRecord.IsDone(id);
                bool sel = id == selected;
                kv.Value.style.backgroundColor = sel ? Ui.BlueSoft : Ui.Paper;
                Ui.Border(kv.Value, sel ? 10 : 4, sel ? Ui.Blue : new Color(0f, 0f, 0f, 0.15f));
                Ui.Show(checks[id], sel);
                var b = badges[id];
                if (done)
                {
                    b.text = sel ? Txt.DoneBadge(SessionRecord.CorrectCount(id)) + " · " + Txt.Retry : Txt.DoneBadge(SessionRecord.CorrectCount(id));
                    Ui.Show(b, true);
                }
                else Ui.Show(b, false);
            }
            Ui.Enable(startButton, selected != null);
            Ui.Show(demoBadge, demo);
        }
    }

    /// <summary>B-3 일시정지, Q-1 그만두기 확인, R-0·R-1 세로 화면 덮개.</summary>
    public class OverlayViews
    {
        public readonly VisualElement Pause, Quit, Rotate;
        public event Action ResumePressed, QuitContinuePressed, QuitConfirmPressed;
        readonly Label rotateResume;

        public OverlayViews()
        {
            Pause = Ui.Box("B-3");
            Ui.Fill(Pause); Ui.Center(Pause);
            Pause.style.backgroundColor = Ui.Dim;
            Pause.Add(Ui.Text(Txt.Paused, 88, Ui.Paper, true));
            Pause.Add(Ui.Gap(60));
            Pause.Add(Ui.Btn(Txt.Continue, () => ResumePressed?.Invoke(), Ui.Kind.Primary, 64, 520, 160));

            Quit = Ui.Box("Q-1");
            Ui.Fill(Quit); Ui.Center(Quit);
            Quit.style.backgroundColor = Ui.Dim;
            var dlg = Ui.Card(Ui.Paper, 40, 60, 80);
            dlg.style.alignItems = Align.Center;
            dlg.Add(Ui.Text(Txt.QuitAsk, 72, Ui.Ink, true));
            dlg.Add(Ui.Gap(24));
            dlg.Add(Ui.Text(Txt.QuitNote, Ui.Small + 4, Ui.Gray));
            dlg.Add(Ui.Gap(50));
            var row = Ui.Row();
            row.Add(Ui.Btn(Txt.KeepGoing, () => QuitContinuePressed?.Invoke(), Ui.Kind.Primary, Ui.Body, 400));
            row.Add(Ui.Btn(Txt.QuitConfirm, () => QuitConfirmPressed?.Invoke(), Ui.Kind.Secondary, Ui.Body, 400));
            dlg.Add(row);
            Quit.Add(dlg);

            Rotate = Ui.Box("R-1");
            Ui.Fill(Rotate); Ui.Center(Rotate);
            Rotate.style.backgroundColor = new Color(0.04f, 0.06f, 0.1f, 0.96f);
            var phone = Ui.Box();
            phone.style.width = 160; phone.style.height = 280;
            Ui.Border(phone, 12, Ui.Paper); Ui.Radius(phone, 28);
            phone.style.rotate = new StyleRotate(new Rotate(new Angle(-90f, AngleUnit.Degree)));
            Rotate.Add(phone);
            Rotate.Add(Ui.Gap(40));
            Rotate.Add(Ui.Text(Txt.RotateAsk, 72, Ui.Paper, true));
            Rotate.Add(Ui.Gap(24));
            rotateResume = Ui.Text(Txt.RotateResume, Ui.Small + 4, new Color(1f, 1f, 1f, 0.8f));
            Rotate.Add(rotateResume);

            Ui.Show(Pause, false); Ui.Show(Quit, false); Ui.Show(Rotate, false);
        }

        public void ShowRotate(bool on, bool inGame)
        {
            Ui.Show(Rotate, on);
            Ui.Show(rotateResume, inGame);
        }
    }
}
