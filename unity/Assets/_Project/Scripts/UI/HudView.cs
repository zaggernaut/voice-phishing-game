using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>
    /// 게임 중 화면 위에 얹는 부분(E·B·C·D, H 의 윗줄):
    /// 윗줄(테마·라운드, [✕ 그만두기]), 발언 진행 점, 가운데 안내판, 아래 자막 상자 + [↺ 다시 듣기][Ⅱ 일시정지] 또는 [확인], 소리 실패 띠(B-4).
    /// </summary>
    public class HudView
    {
        public readonly VisualElement Root;
        public event Action QuitPressed, ReplayPressed, PausePressed, ConfirmPressed;
        /// <summary>E-4 세기 중 화면(버튼 밖)을 눌렀을 때.</summary>
        public event Action IntroTapped;

        readonly Label topLabel;
        readonly Button quitButton;
        readonly VisualElement dotsBox;
        readonly Label dotsLabel;
        readonly VisualElement[] dots = new VisualElement[5];
        readonly VisualElement banner;
        readonly Label bannerBig, bannerSmall;
        readonly VisualElement subtitleBox;
        readonly Label speakerLabel, subtitleLabel;
        readonly VisualElement speakControls;
        readonly Button replayButton, pauseButton, confirmButton;
        readonly Label failBand;
        readonly Label demoBadge;
        readonly VisualElement introTap;

        public HudView()
        {
            Root = Ui.Box("HUD");
            Ui.Fill(Root);
            Root.pickingMode = PickingMode.Ignore;

            // E-4 세기 중에만 켜는 투명한 전체 화면 판. 윗줄([✕ 그만두기])보다 아래에 깔려서 버튼은 그대로 눌린다.
            introTap = Ui.Box("IntroTap");
            Ui.Fill(introTap);
            introTap.RegisterCallback<PointerDownEvent>(_ => IntroTapped?.Invoke());
            Root.Add(introTap);

            // 윗줄
            var top = Ui.Box("TopBar");
            top.style.position = Position.Absolute;
            top.style.left = 0; top.style.right = 0; top.style.top = 0; top.style.height = 130;
            top.style.flexDirection = FlexDirection.Row;
            top.style.justifyContent = Justify.SpaceBetween;
            top.style.alignItems = Align.Center;
            Ui.Pad(top, 0, 36);
            top.style.backgroundColor = new Color(1f, 1f, 1f, 0.9f);
            topLabel = Ui.Text("", 48, Ui.Ink, true);
            top.Add(topLabel);
            demoBadge = Ui.Text(Txt.Demo, Ui.Tiny, Ui.Paper, true);
            demoBadge.style.backgroundColor = Ui.Orange;
            Ui.Radius(demoBadge, 12); Ui.Pad(demoBadge, 8, 20);
            top.Add(demoBadge);
            quitButton = Ui.Btn(Txt.Quit, () => QuitPressed?.Invoke(), Ui.Kind.Ghost, Ui.Small + 4, 300, 104);
            top.Add(quitButton);
            Root.Add(top);

            // 소리 실패 띠 (B-4)
            failBand = Ui.Text(Txt.SoundFail, Ui.Small + 4, Ui.Paper, true);
            failBand.style.position = Position.Absolute;
            failBand.style.left = 0; failBand.style.right = 0; failBand.style.top = 130; failBand.style.height = 80;
            failBand.style.backgroundColor = Ui.Orange;
            Root.Add(failBand);

            // 발언 진행 점
            dotsBox = Ui.Box("Dots");
            dotsBox.style.position = Position.Absolute;
            dotsBox.style.top = 150; dotsBox.style.left = 0; dotsBox.style.right = 0;
            dotsBox.style.flexDirection = FlexDirection.Row;
            dotsBox.style.justifyContent = Justify.Center;
            dotsBox.style.alignItems = Align.Center;
            dotsBox.pickingMode = PickingMode.Ignore;
            dotsLabel = Ui.Text("", Ui.Small, Ui.Paper, true);
            dotsLabel.style.backgroundColor = new Color(0f, 0f, 0f, 0.55f);
            Ui.Radius(dotsLabel, 20); Ui.Pad(dotsLabel, 8, 24);
            dotsLabel.style.marginRight = 20;
            dotsBox.Add(dotsLabel);
            for (int i = 0; i < 5; i++)
            {
                var d = Ui.Box();
                d.style.width = 30; d.style.height = 30; d.style.marginLeft = 8; d.style.marginRight = 8;
                Ui.Radius(d, 15);
                dots[i] = d;
                dotsBox.Add(d);
            }
            Root.Add(dotsBox);

            // 가운데 안내판 (E-1 「라운드 1」, E-4 안내, D-0 「정답을 확인하고 있어요…」)
            banner = Ui.Card(new Color(1f, 1f, 1f, 0.95f), 40, 40, 70);
            banner.style.position = Position.Absolute;
            banner.style.top = 250; banner.style.left = 200; banner.style.right = 200;
            banner.style.alignItems = Align.Center;
            banner.pickingMode = PickingMode.Ignore;
            bannerBig = Ui.Text("", 110, Ui.Ink, true);
            bannerSmall = Ui.Text("", Ui.Body, Ui.Ink);
            bannerSmall.style.marginTop = 20;
            banner.Add(bannerBig);
            banner.Add(bannerSmall);
            Root.Add(banner);

            // 아래 자막 상자
            subtitleBox = Ui.Box("Subtitle");
            subtitleBox.style.position = Position.Absolute;
            subtitleBox.style.left = 30; subtitleBox.style.right = 30; subtitleBox.style.bottom = 16;
            subtitleBox.style.minHeight = 260;
            subtitleBox.style.flexDirection = FlexDirection.Row;
            subtitleBox.style.alignItems = Align.Center;
            subtitleBox.style.backgroundColor = Ui.SubtitleBg;
            Ui.Radius(subtitleBox, 32);
            Ui.Pad(subtitleBox, 28, 40);

            var textCol = Ui.Box();
            textCol.style.flexGrow = 1; textCol.style.flexShrink = 1;
            speakerLabel = Ui.Text("", Ui.Small, Ui.Yellow, true);
            speakerLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
            speakerLabel.style.marginBottom = 8;
            subtitleLabel = Ui.Text("", Ui.Subtitle, Ui.Paper);
            subtitleLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
            textCol.Add(speakerLabel);
            textCol.Add(subtitleLabel);
            subtitleBox.Add(textCol);

            speakControls = Ui.Box();
            speakControls.style.flexDirection = FlexDirection.Column;
            speakControls.style.flexShrink = 0;
            replayButton = Ui.Btn(Txt.Replay, () => ReplayPressed?.Invoke(), Ui.Kind.Ghost, Ui.Small + 4, 330, 140);
            pauseButton = Ui.Btn(Txt.Pause, () => PausePressed?.Invoke(), Ui.Kind.Ghost, Ui.Small + 4, 330, 140);
            pauseButton.style.marginTop = 16;
            speakControls.Add(replayButton);
            speakControls.Add(pauseButton);
            subtitleBox.Add(speakControls);

            confirmButton = Ui.Btn(Txt.Confirm, () => ConfirmPressed?.Invoke(), Ui.Kind.Primary, 64, 360, 160);
            confirmButton.style.flexShrink = 0;
            subtitleBox.Add(confirmButton);
            Root.Add(subtitleBox);

            HideAll();
        }

        public void HideAll()
        {
            Ui.Show(introTap, false);
            Ui.Show(failBand, false);
            Ui.Show(dotsBox, false);
            Ui.Show(banner, false);
            Ui.Show(subtitleBox, false);
        }

        public void SetTop(string text, bool showQuit)
        {
            topLabel.text = text;
            Ui.Show(quitButton, showQuit);
        }

        public void SetDemo(bool on) => Ui.Show(demoBadge, on);

        public void ShowBanner(string big, string small)
        {
            bool any = !string.IsNullOrEmpty(big) || !string.IsNullOrEmpty(small);
            Ui.Show(banner, any);
            bannerBig.text = big ?? "";
            Ui.Show(bannerBig, !string.IsNullOrEmpty(big));
            bannerSmall.text = small ?? "";
            Ui.Show(bannerSmall, !string.IsNullOrEmpty(small));
        }

        /// <summary>진행 점. current = 0~4, -1 이면 숨김.</summary>
        public void SetDots(int current)
        {
            Ui.Show(dotsBox, current >= 0);
            if (current < 0) return;
            dotsLabel.text = Txt.TalkOf(current + 1);
            for (int i = 0; i < 5; i++)
            {
                dots[i].style.backgroundColor = i == current ? Ui.Yellow : (i < current ? Ui.Paper : new Color(1f, 1f, 1f, 0.35f));
                float s = i == current ? 40 : 30;
                dots[i].style.width = s; dots[i].style.height = s;
                Ui.Radius(dots[i], s / 2f);
            }
        }

        public enum SubMode { Hidden, Narration, Speaking, Choose, Message }

        /// <summary>자막 상자. Speaking 은 [다시 듣기][일시정지], Choose 는 [확인] 이 붙는다.</summary>
        public void SetSubtitle(SubMode mode, string speaker, string text, bool big = false)
        {
            Ui.Show(subtitleBox, mode != SubMode.Hidden);
            if (mode == SubMode.Hidden) return;
            // 고르기(C) 에서는 발밑에 각자 대사가 나오므로 안내 + [확인] 을 위쪽 줄로 올린다.
            bool atTop = mode == SubMode.Choose;
            subtitleBox.style.top = atTop ? new StyleLength(140f) : new StyleLength(StyleKeyword.Auto);
            subtitleBox.style.bottom = atTop ? new StyleLength(StyleKeyword.Auto) : new StyleLength(16f);
            subtitleBox.style.minHeight = atTop ? 0f : 240f;
            subtitleBox.style.paddingTop = atTop ? 16f : 28f;
            subtitleBox.style.paddingBottom = atTop ? 16f : 28f;
            speakerLabel.text = speaker ?? "";
            Ui.Show(speakerLabel, !string.IsNullOrEmpty(speaker));
            subtitleLabel.text = text ?? "";
            subtitleLabel.style.fontSize = big ? 84 : (mode == SubMode.Choose || mode == SubMode.Message ? Ui.Body : Ui.Subtitle);
            subtitleLabel.style.unityTextAlign = mode == SubMode.Message ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            Ui.Show(speakControls, mode == SubMode.Speaking);
            Ui.Show(confirmButton, mode == SubMode.Choose);
        }

        /// <summary>E-4 세기 중 「화면을 누르면 바로 시작」 받기.</summary>
        public void SetIntroTapEnabled(bool on) => Ui.Show(introTap, on);

        public void SetSoundFail(bool on) => Ui.Show(failBand, on);
        public void SetConfirmEnabled(bool on) => Ui.Enable(confirmButton, on);
        public void SetSpeakControlsEnabled(bool on) { Ui.Enable(replayButton, on); Ui.Enable(pauseButton, on); }

        /// <summary>20초 재안내 때 안내 문구를 잠깐 노랗게 강조.</summary>
        public void Flash(float t)
        {
            subtitleLabel.style.color = t > 0f && Mathf.Repeat(t, 0.5f) < 0.25f ? Ui.Yellow : Ui.Paper;
        }
    }
}
