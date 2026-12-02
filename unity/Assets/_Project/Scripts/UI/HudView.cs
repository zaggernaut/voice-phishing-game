using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>
    /// 게임 중 화면 위에 얹는 부분(E·B·C·D, H 의 윗줄):
    /// 윗줄(테마·라운드, [✕ 그만두기]), 발언 진행 점, 가운데 안내판, 아래 자막 상자 + [↺ 다시 듣기][Ⅱ 일시정지] 또는 [확인], 소리 실패 띠(B-4).
    /// 12-02 A안 수정본: 윗줄은 흰 띠 없이 따로따로(왼쪽 남색 이름표, 가운데 진행 점, 오른쪽 입체 [그만두기]).
    /// 자막 상자는 반투명 남색 + 노란 이름 탭, 버튼은 입체. E-4 는 오른쪽에 큰 숫자 세기.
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
        readonly Label speakerLabel, subtitleLabel, countdown;
        readonly VisualElement speakControls;
        readonly Button replayButton, pauseButton;
        readonly GunButton confirmButton; // 고르기(C) [확인] = 총 모양 (12-02)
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

            // 윗줄: 흰 띠 없이 따로따로 (화면을 덜 가림, 12-02)
            var top = Ui.Box("TopBar");
            top.style.position = Position.Absolute;
            top.style.left = 0; top.style.right = 0; top.style.top = 0; top.style.height = 147;
            top.style.flexDirection = FlexDirection.Row;
            top.style.justifyContent = Justify.SpaceBetween;
            top.style.alignItems = Align.Center;
            Ui.Pad(top, 0, 30);
            top.pickingMode = PickingMode.Ignore;
            topLabel = Ui.Pill("", 40, Ui.Paper, Ui.Navy, 0f, Ui.Navy);
            Ui.Radius(topLabel, 27);
            topLabel.style.height = 93;
            topLabel.style.paddingTop = 0; topLabel.style.paddingBottom = 0;
            top.Add(topLabel);
            demoBadge = Ui.Text(Txt.Demo, Ui.Tiny, Ui.Paper, true);
            demoBadge.style.backgroundColor = Ui.Orange;
            Ui.Radius(demoBadge, 12); Ui.Pad(demoBadge, 8, 20);
            top.Add(demoBadge);
            quitButton = Ui.Btn(Txt.Quit, () => QuitPressed?.Invoke(), Ui.Kind.Secondary, Ui.Small, 280, 111);
            quitButton.style.marginLeft = 0; quitButton.style.marginRight = 0;
            top.Add(quitButton);
            Root.Add(top);

            // 소리 실패 띠 (B-4): 윗줄 아래 가운데 주황 알약
            var failRow = Ui.Row();
            failRow.style.position = Position.Absolute;
            failRow.style.left = 0; failRow.style.right = 0; failRow.style.top = 144;
            failRow.pickingMode = PickingMode.Ignore;
            failBand = Ui.Pill(Txt.SoundFail, Ui.Small + 4, Ui.Paper, Ui.Orange, 0f, Ui.Orange, false);
            Ui.Radius(failBand, 24);
            failRow.Add(failBand);
            Root.Add(failRow);

            // 발언 진행 점: 윗줄 가운데 흰 알약 (발언 2 / 5 ●●○○○)
            var dotsRow = Ui.Row();
            dotsRow.style.position = Position.Absolute;
            dotsRow.style.left = 0; dotsRow.style.right = 0; dotsRow.style.top = 27;
            dotsRow.pickingMode = PickingMode.Ignore;
            dotsBox = Ui.Box("Dots");
            dotsBox.style.flexDirection = FlexDirection.Row;
            dotsBox.style.alignItems = Align.Center;
            dotsBox.style.height = 93;
            dotsBox.style.backgroundColor = new Color(1f, 1f, 1f, 0.95f);
            Ui.Border(dotsBox, 4, Ui.Navy);
            Ui.Radius(dotsBox, 47);
            Ui.Pad(dotsBox, 0, 33);
            dotsBox.pickingMode = PickingMode.Ignore;
            dotsLabel = Ui.Head("", 39, Ui.Navy);
            dotsLabel.style.marginRight = 12;
            dotsBox.Add(dotsLabel);
            for (int i = 0; i < 5; i++)
            {
                var d = Ui.Box();
                d.style.marginLeft = 7; d.style.marginRight = 7;
                dots[i] = d;
                dotsBox.Add(d);
            }
            dotsRow.Add(dotsBox);
            Root.Add(dotsRow);

            // 가운데 안내판 (E-1 「라운드 1」, E-4 안내)
            var bannerRow = Ui.Row();
            bannerRow.style.position = Position.Absolute;
            bannerRow.style.left = 0; bannerRow.style.right = 0; bannerRow.style.top = 150;
            bannerRow.pickingMode = PickingMode.Ignore;
            banner = Ui.Card(new Color(1f, 1f, 1f, 0.95f), 42, 30, 70);
            Ui.Border(banner, 5, Ui.Navy);
            banner.style.maxWidth = Length.Percent(90);
            banner.style.alignItems = Align.Center;
            banner.pickingMode = PickingMode.Ignore;
            bannerBig = Ui.Head("", 111, Ui.Navy);
            bannerSmall = Ui.Text("", 50, Ui.Ink, true);
            bannerSmall.style.marginTop = 10;
            banner.Add(bannerBig);
            banner.Add(bannerSmall);
            bannerRow.Add(banner);
            Root.Add(bannerRow);

            // 아래 자막 상자: 반투명 남색 + 위쪽에 튀어나온 노란 이름 탭
            subtitleBox = Ui.Box("Subtitle");
            subtitleBox.style.position = Position.Absolute;
            subtitleBox.style.left = 30; subtitleBox.style.right = 30; subtitleBox.style.bottom = 33;
            subtitleBox.style.minHeight = 240;
            subtitleBox.style.flexDirection = FlexDirection.Row;
            subtitleBox.style.alignItems = Align.Center;
            subtitleBox.style.backgroundColor = Ui.SubtitleBg;
            Ui.Radius(subtitleBox, 39);
            Ui.Pad(subtitleBox, 39, 45);
            subtitleBox.style.paddingRight = 33;

            speakerLabel = Ui.Pill("", 36, Ui.Navy, Ui.Yellow, 0f, Ui.Yellow);
            Ui.Radius(speakerLabel, 21);
            speakerLabel.style.position = Position.Absolute;
            speakerLabel.style.top = -33; speakerLabel.style.left = 39;
            speakerLabel.style.height = 69;
            speakerLabel.style.paddingTop = 0; speakerLabel.style.paddingBottom = 0;
            speakerLabel.pickingMode = PickingMode.Ignore;
            subtitleBox.Add(speakerLabel);

            var textCol = Ui.Box();
            textCol.style.flexGrow = 1; textCol.style.flexShrink = 1;
            subtitleLabel = Ui.Text("", Ui.Subtitle, Ui.Paper, true);
            subtitleLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
            textCol.Add(subtitleLabel);
            subtitleBox.Add(textCol);

            speakControls = Ui.Box();
            speakControls.style.flexDirection = FlexDirection.Column;
            speakControls.style.flexShrink = 0;
            speakControls.style.marginLeft = 30;
            replayButton = Ui.Btn(Txt.Replay, () => ReplayPressed?.Invoke(), Ui.Kind.Primary, 44, 294, 138);
            pauseButton = Ui.Btn(Txt.Pause, () => PausePressed?.Invoke(), Ui.Kind.Primary, 44, 294, 138);
            replayButton.style.marginLeft = 0; replayButton.style.marginRight = 0;
            pauseButton.style.marginLeft = 0; pauseButton.style.marginRight = 0;
            pauseButton.style.marginTop = 22;
            speakControls.Add(replayButton);
            speakControls.Add(pauseButton);
            subtitleBox.Add(speakControls);

            // E-4 큰 숫자 세기 (12-02 제안 채택): 5,4,3,2,1
            countdown = Ui.Head("", 96, Ui.Navy);
            countdown.style.width = 168; countdown.style.height = 168;
            countdown.style.flexShrink = 0;
            countdown.style.marginLeft = 30;
            countdown.style.backgroundColor = Ui.Yellow;
            Ui.Border(countdown, 7, Ui.Navy);
            Ui.Radius(countdown, 84);
            countdown.pickingMode = PickingMode.Ignore;
            subtitleBox.Add(countdown);

            // [확인] = 총 모양(총구는 사람들 쪽). 누르면 클릭 소리 대신 총소리(GameFlow) (12-02)
            confirmButton = new GunButton(Txt.Confirm, () => ConfirmPressed?.Invoke());
            confirmButton.style.marginLeft = 16;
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
            Ui.Show(topLabel, !string.IsNullOrEmpty(text));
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
            // 큰 글자(라운드 n)는 글자만큼 작게 감싸고, 안내 글(E-4)은 넓게
            banner.style.width = string.IsNullOrEmpty(big) ? new StyleLength(1560f) : new StyleLength(StyleKeyword.Auto);
        }

        /// <summary>진행 점. current = 0~4, -1 이면 숨김. 지난 사람 = 파랑, 지금 = 노랑(크게), 남은 사람 = 흰 동그라미.</summary>
        public void SetDots(int current)
        {
            Ui.Show(dotsBox, current >= 0);
            if (current < 0) return;
            dotsLabel.text = Txt.TalkOf(current + 1);
            for (int i = 0; i < 5; i++)
            {
                var d = dots[i];
                float s = i == current ? 42 : 30;
                d.style.width = s; d.style.height = s;
                Ui.Radius(d, s / 2f);
                if (i < current) { d.style.backgroundColor = Ui.Blue; Ui.Border(d, 4, Ui.Navy); }
                else if (i == current) { d.style.backgroundColor = Ui.Yellow; Ui.Border(d, 4, Ui.Navy); }
                else { d.style.backgroundColor = Ui.Paper; Ui.Border(d, 4, Ui.DisabledText); }
            }
        }

        public enum SubMode { Hidden, Narration, Speaking, Choose, Message }

        /// <summary>자막 상자. Speaking 은 [다시 듣기][일시정지], Choose 는 [확인] 이 붙는다.
        /// speaker 는 상자 위쪽에 튀어나온 노란 이름 탭으로 보인다(없으면 탭 없음).</summary>
        public void SetSubtitle(SubMode mode, string speaker, string text, bool big = false)
        {
            Ui.Show(subtitleBox, mode != SubMode.Hidden);
            if (mode != SubMode.Narration) SetCountdown(0);
            if (mode == SubMode.Hidden) return;
            // 고르기(C) 에서는 발밑에 각자 대사가 나오므로 안내 + [확인] 을 위쪽 줄로 올린다.
            bool atTop = mode == SubMode.Choose;
            bool hasTab = !string.IsNullOrEmpty(speaker);
            subtitleBox.style.top = atTop ? new StyleLength(144f) : new StyleLength(StyleKeyword.Auto);
            subtitleBox.style.bottom = atTop ? new StyleLength(StyleKeyword.Auto) : new StyleLength(33f);
            subtitleBox.style.minHeight = atTop ? 0f : 240f;
            // 고르기(C): 총 버튼(169px)이 상자 안에 들어가게 위아래 여백만 줄임 → 상자는 전보다 약 7px 커짐, 사람 머리는 가리지 않음 (12-02)
            subtitleBox.style.paddingTop = atTop ? 12f : (hasTab ? 51f : 39f);
            subtitleBox.style.paddingBottom = atTop ? 12f : 39f;
            subtitleBox.style.justifyContent = mode == SubMode.Message ? Justify.Center : Justify.FlexStart;
            speakerLabel.text = speaker ?? "";
            Ui.Show(speakerLabel, hasTab);
            subtitleLabel.text = text ?? "";
            subtitleLabel.style.fontSize = big ? 84 : (mode == SubMode.Choose || mode == SubMode.Message ? Ui.Body : Ui.Subtitle);
            subtitleLabel.style.unityTextAlign = mode == SubMode.Message ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            Ui.Show(speakControls, mode == SubMode.Speaking);
            Ui.Show(confirmButton, mode == SubMode.Choose);
        }

        /// <summary>E-4 큰 숫자 세기. 0 이하면 숨김. (12-02 제안 채택)</summary>
        public void SetCountdown(int left)
        {
            Ui.Show(countdown, left > 0);
            if (left > 0) countdown.text = left.ToString();
        }

        /// <summary>E-4 세기 중 「화면을 누르면 바로 시작」 받기.</summary>
        public void SetIntroTapEnabled(bool on) => Ui.Show(introTap, on);

        public void SetSoundFail(bool on) => Ui.Show(failBand, on);
        public void SetConfirmEnabled(bool on) => confirmButton.SetOn(on);
        public void SetSpeakControlsEnabled(bool on) { Ui.Enable(replayButton, on); Ui.Enable(pauseButton, on); }

        /// <summary>20초 재안내 때 안내 문구를 잠깐 노랗게 강조.</summary>
        public void Flash(float t)
        {
            subtitleLabel.style.color = t > 0f && Mathf.Repeat(t, 0.5f) < 0.25f ? Ui.Yellow : Ui.Paper;
        }
    }
}
