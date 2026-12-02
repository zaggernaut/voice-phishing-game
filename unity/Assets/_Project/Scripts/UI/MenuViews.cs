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
            Root.Add(Ui.Head(Ui.TitleRich(), 120, Ui.Ink));
            Root.Add(Ui.Gap(60));
            var track = Ui.Box();
            track.style.width = 900; track.style.height = 48;
            track.style.backgroundColor = new Color(0.06f, 0.09f, 0.16f, 0.08f);
            Ui.Radius(track, 24);
            Ui.Border(track, 5, Ui.Navy);
            track.style.overflow = Overflow.Hidden;
            bar = Ui.Box();
            bar.style.height = Length.Percent(100);
            bar.style.width = Length.Percent(0);
            bar.style.backgroundColor = Ui.Blue;
            track.Add(bar);
            Root.Add(track);
            Root.Add(Ui.Gap(40));
            message = Ui.Text(Txt.Loading, Ui.Body, Ui.Ink, true);
            Root.Add(message);
            Root.Add(Ui.Gap(50));
            retry = Ui.Btn(Txt.TryAgain, () => RetryPressed?.Invoke(), Ui.Kind.Primary, 56, 480, 138);
            Root.Add(retry);
            SetFailed(false);
        }

        public void SetProgress(float p) => bar.style.width = Length.Percent(Mathf.Clamp01(p) * 100f);

        public void SetFailed(bool failed)
        {
            message.text = failed ? Txt.LoadFail : Txt.Loading;
            message.style.color = failed ? Ui.Red : Ui.Ink;
            bar.style.backgroundColor = failed ? Ui.DisabledText : Ui.Blue;
            Ui.Show(retry, failed);
        }
    }

    /// <summary>S01 첫 화면: 전화 동그라미, 제목(「사기꾼」만 파랑), 한 줄 목표, [시작]</summary>
    public class StartView
    {
        public readonly VisualElement Root;
        public event Action StartPressed;

        public StartView()
        {
            Root = Ui.Box("S01");
            Ui.Fill(Root); Ui.Center(Root);
            Root.style.backgroundColor = new Color(Ui.Cream.r, Ui.Cream.g, Ui.Cream.b, 0.92f);

            // 노란 전화 동그라미 (누를 수 없으므로 평평하게)
            var phone = Ui.Head("☎", 66, Ui.Navy);
            phone.style.width = 144; phone.style.height = 144;
            phone.style.backgroundColor = Ui.Yellow;
            Ui.Radius(phone, 72);
            Ui.Border(phone, 7, Ui.Navy);
            Root.Add(phone);
            Root.Add(Ui.Gap(40));

            var title = Ui.Head(Ui.TitleRich(), 150, Ui.Ink); // 입체 효과 없이 평평하게 (12-02)
            title.style.letterSpacing = -3;
            Root.Add(title);
            Root.Add(Ui.Gap(40));

            var goal = Ui.Text(Txt.Goal, Ui.Body, Ui.Ink, true);
            goal.style.backgroundColor = Ui.Paper;
            Ui.Border(goal, 4, Ui.Navy);
            Ui.Radius(goal, 39);
            Ui.Pad(goal, 26, 60);
            Root.Add(goal);
            Root.Add(Ui.Gap(56));

            Root.Add(Ui.Btn(Txt.Start, () => StartPressed?.Invoke(), Ui.Kind.Primary, 72, 570, 150));
        }
    }

    /// <summary>T-1 ~ T-4 테마 고르기. 12-02: 손에 든 카드처럼 부채꼴로 펼친 카드 5장.
    /// 고른 카드는 위로 쑥 올라오고 노란 테두리 + ✓. 끝낸 테마는 「완료 n/3」, 고르면 「다시 도전」.</summary>
    public class ThemeSelectView
    {
        public readonly VisualElement Root;
        public event Action BackPressed;
        public event Action<string> ThemePicked;
        public event Action StartPressed;

        // 카드 크기와 부채꼴 모양 (1920×1080 기준)
        const float CardW = 354f, CardH = 465f, Overlap = 18f, Lift = 51f;
        static readonly float[] FanAngle = { -6f, -3f, 0f, 3f, 6f };
        static readonly float[] FanDrop = { 36f, 12f, 0f, 12f, 36f };
        static readonly Color FrameNormal = new Color32(0xE2, 0xD8, 0xC6, 0xFF);   // 카드 안쪽 테두리(베이지)
        static readonly Color FrameSelected = new Color32(0xCB, 0xD5, 0xE1, 0xFF); // 고른 카드 안쪽 테두리·밑줄(회청)

        readonly List<string> order = new List<string>();
        readonly Dictionary<string, VisualElement> holders = new Dictionary<string, VisualElement>();
        readonly Dictionary<string, VisualElement> rings = new Dictionary<string, VisualElement>();
        readonly Dictionary<string, VisualElement> bars = new Dictionary<string, VisualElement>();
        readonly Dictionary<string, VisualElement> frames = new Dictionary<string, VisualElement>();
        readonly Dictionary<string, Label> badges = new Dictionary<string, Label>();
        readonly Dictionary<string, Label> checks = new Dictionary<string, Label>();
        readonly Button startButton;
        readonly Label demoBadge;

        public ThemeSelectView(IList<ThemeData> themes)
        {
            Root = Ui.Box("T");
            Ui.Fill(Root);
            Root.style.backgroundColor = Ui.Cream;

            var back = Ui.Btn(Txt.Back, () => BackPressed?.Invoke(), Ui.Kind.Secondary, 42, 300, 105);
            back.style.position = Position.Absolute; back.style.left = 44; back.style.top = 45;
            Root.Add(back);

            demoBadge = Ui.Text(Txt.Demo, Ui.Tiny, Ui.Paper, true);
            demoBadge.style.backgroundColor = Ui.Orange;
            Ui.Radius(demoBadge, 12); Ui.Pad(demoBadge, 8, 20);
            demoBadge.style.position = Position.Absolute; demoBadge.style.right = 60; demoBadge.style.top = 66;
            Root.Add(demoBadge);

            var title = Ui.Head(Txt.ThemeQuestion, 81, Ui.Navy);
            title.style.position = Position.Absolute; title.style.left = 0; title.style.right = 0; title.style.top = 56;
            title.pickingMode = PickingMode.Ignore;
            Root.Add(title);

            // 부채꼴 카드 자리: 가운데 정렬된 상자 안에 카드를 절대 위치로 놓는다(앞뒤 순서를 바꿔도 자리가 안 밀리게)
            var fanRow = Ui.Box("Fan");
            fanRow.style.position = Position.Absolute;
            fanRow.style.left = 0; fanRow.style.right = 0; fanRow.style.top = 262; fanRow.style.height = 560;
            fanRow.style.flexDirection = FlexDirection.Row;
            fanRow.style.justifyContent = Justify.Center;
            fanRow.pickingMode = PickingMode.Ignore;
            var fan = Ui.Box();
            int n = Mathf.Max(1, themes.Count);
            fan.style.width = CardW + (n - 1) * (CardW - Overlap);
            fan.style.height = 560;
            fan.pickingMode = PickingMode.Ignore;
            fanRow.Add(fan);
            Root.Add(fanRow);

            for (int i = 0; i < themes.Count; i++)
            {
                var t = themes[i];
                string id = t.id;
                order.Add(id);

                // holder = 카드 한 장 자리(돌리고 올리는 것은 여기에). ring(노란 테두리)을 카드 뒤에 깐다.
                var holder = Ui.Box($"Card-{id}");
                holder.style.position = Position.Absolute;
                holder.style.left = i * (CardW - Overlap); holder.style.top = 0;
                holder.style.width = CardW; holder.style.height = CardH;
                holder.pickingMode = PickingMode.Ignore;
                holder.style.transitionProperty = new List<StylePropertyName> { new StylePropertyName("translate"), new StylePropertyName("rotate") };
                holder.style.transitionDuration = new List<TimeValue> { new TimeValue(0.18f, TimeUnit.Second), new TimeValue(0.18f, TimeUnit.Second) };

                var ring = Ui.Box();
                ring.style.position = Position.Absolute;
                ring.style.left = -12; ring.style.right = -12; ring.style.top = -12; ring.style.bottom = -12;
                ring.style.backgroundColor = Ui.Yellow;
                Ui.Radius(ring, 42);
                ring.pickingMode = PickingMode.Ignore;
                holder.Add(ring);

                var card = Ui.Box();
                card.style.position = Position.Absolute;
                card.style.left = 0; card.style.right = 0; card.style.top = 0; card.style.bottom = 0;
                Ui.Radius(card, 30);
                card.style.alignItems = Align.Center;
                card.style.paddingTop = 150; card.style.paddingLeft = 30; card.style.paddingRight = 30;
                Ui.Raise(card, Ui.Paper, Ui.Navy, Ui.Ink, 6f, 13f); // 누를 수 있으므로 입체

                // 진짜 카드처럼 안쪽에 가는 테두리 한 줄
                var frame = Ui.Box();
                frame.style.position = Position.Absolute;
                frame.style.left = 13; frame.style.right = 13; frame.style.top = 13; frame.style.bottom = 13;
                Ui.Radius(frame, 18);
                Ui.Border(frame, 3, FrameNormal);
                frame.pickingMode = PickingMode.Ignore;
                card.Add(frame);

                var name = Ui.Head(t.name, 61, new Color32(0x0F, 0x17, 0x2A, 0xFF));
                name.style.whiteSpace = WhiteSpace.NoWrap;
                name.style.letterSpacing = -2;
                // 같은 색 글자 테두리로 한 단계 더 굵게(12-02)
                name.style.unityTextOutlineWidth = 1.8f;
                name.style.unityTextOutlineColor = (Color)new Color32(0x0F, 0x17, 0x2A, 0xFF);
                name.pickingMode = PickingMode.Ignore;
                card.Add(name);

                var bar = Ui.Box();
                bar.style.width = 66; bar.style.height = 6;
                Ui.Radius(bar, 3);
                bar.style.marginTop = 24; bar.style.marginBottom = 21;
                bar.pickingMode = PickingMode.Ignore;
                card.Add(bar);

                var summary = Ui.Text(t.summary, 33, new Color32(0x4B, 0x55, 0x63, 0xFF), true);
                summary.pickingMode = PickingMode.Ignore;
                card.Add(summary);

                // 「완료 n/3」 (끝낸 테마) — 카드 아래쪽 가운데
                var badgeRow = Ui.Row();
                badgeRow.style.position = Position.Absolute;
                badgeRow.style.left = 0; badgeRow.style.right = 0; badgeRow.style.bottom = 40;
                badgeRow.pickingMode = PickingMode.Ignore;
                var badge = Ui.Pill("", 30, Ui.Green, new Color32(0xDC, 0xFC, 0xE7, 0xFF), 0f, Ui.Green, false);
                badge.pickingMode = PickingMode.Ignore;
                badgeRow.Add(badge);
                card.Add(badgeRow);

                // 고른 카드 ✓ (오른쪽 위 파란 동그라미)
                var check = Ui.Head(Txt.PickCheck, 46, Ui.Paper);
                check.style.position = Position.Absolute;
                check.style.top = -30; check.style.right = -27;
                check.style.width = 81; check.style.height = 81;
                check.style.backgroundColor = Ui.Blue;
                Ui.Radius(check, 40.5f);
                Ui.Border(check, 6, Ui.Navy);
                check.pickingMode = PickingMode.Ignore;
                card.Add(check);

                card.RegisterCallback<ClickEvent>(_ => ThemePicked?.Invoke(id));
                Ui.AddPressEffect(card); // 테마 카드도 버튼처럼: 누르면 쑥 들어가고, 마우스를 올리면 살짝 커짐
                holder.Add(card);
                fan.Add(holder);

                holders[id] = holder; rings[id] = ring; bars[id] = bar; frames[id] = frame;
                badges[id] = badge; checks[id] = check;
            }

            startButton = Ui.Btn(Txt.StartTheme, () => StartPressed?.Invoke(), Ui.Kind.Primary, 66, 600, 144);
            var startRow = Ui.Row();
            startRow.style.position = Position.Absolute;
            startRow.style.left = 0; startRow.style.right = 0; startRow.style.top = 861;
            startRow.pickingMode = PickingMode.Ignore;
            startRow.Add(startButton);
            Root.Add(startRow);
        }

        /// <summary>표시 갱신. selected 가 null 이면 T-1/T-3(시작 꺼짐).</summary>
        public void Refresh(string selected, bool demo)
        {
            for (int i = 0; i < order.Count; i++)
            {
                string id = order[i];
                bool done = SessionRecord.IsDone(id);
                bool sel = id == selected;
                int k = Mathf.Min(i, FanAngle.Length - 1);
                float angle = sel ? FanAngle[k] / 1.5f : FanAngle[k];
                float drop = sel ? FanDrop[k] - Lift : FanDrop[k];
                var h = holders[id];
                h.style.rotate = new StyleRotate(new Rotate(new Angle(angle, AngleUnit.Degree)));
                h.style.translate = new Translate(0, drop);
                h.BringToFront(); // 왼쪽 카드부터 차례로 쌓고, 고른 카드는 맨 앞으로(아래에서)
                Ui.Show(rings[id], sel);
                Ui.Show(checks[id], sel);
                bars[id].style.backgroundColor = sel ? Ui.Blue : FrameSelected;
                Ui.Border(frames[id], 3, sel ? FrameSelected : FrameNormal);
                var b = badges[id];
                if (done)
                {
                    b.text = sel ? Txt.DoneBadge(SessionRecord.CorrectCount(id)) + " · " + Txt.Retry : Txt.DoneBadge(SessionRecord.CorrectCount(id));
                    Ui.Show(b, true);
                }
                else Ui.Show(b, false);
            }
            if (selected != null && holders.TryGetValue(selected, out var picked)) picked.BringToFront();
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
            Pause.Add(Ui.Head(Txt.Paused, 90, Ui.Paper));
            Pause.Add(Ui.Gap(60));
            Pause.Add(Ui.Btn(Txt.Continue, () => ResumePressed?.Invoke(), Ui.Kind.Primary, 63, 540, 150));

            Quit = Ui.Box("Q-1");
            Ui.Fill(Quit); Ui.Center(Quit);
            Quit.style.backgroundColor = Ui.Dim;
            var dlg = Ui.Card(Ui.Paper, 45, 60, 60);
            Ui.Border(dlg, 6, Ui.Navy);
            dlg.style.width = 1140;
            dlg.style.alignItems = Align.Center;
            dlg.Add(Ui.Head(Txt.QuitAsk, 75, Ui.Ink));
            dlg.Add(Ui.Gap(24));
            dlg.Add(Ui.Text(Txt.QuitNote, Ui.Small + 4, Ui.Gray, true));
            dlg.Add(Ui.Gap(50));
            var row = Ui.Row();
            row.Add(Ui.Btn(Txt.KeepGoing, () => QuitContinuePressed?.Invoke(), Ui.Kind.Primary, Ui.Body, 405, 144));
            row.Add(Ui.Btn(Txt.QuitConfirm, () => QuitConfirmPressed?.Invoke(), Ui.Kind.Secondary, Ui.Body, 405, 144));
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
            Rotate.Add(Ui.Head(Txt.RotateAsk, 72, Ui.Paper));
            Rotate.Add(Ui.Gap(24));
            rotateResume = Ui.Text(Txt.RotateResume, Ui.Small + 4, new Color(1f, 1f, 1f, 0.8f), true);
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
