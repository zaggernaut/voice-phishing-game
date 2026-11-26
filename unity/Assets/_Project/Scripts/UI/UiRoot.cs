using System;
using Phishing.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Phishing.UI
{
    /// <summary>
    /// UI Toolkit 화면 전체. UIDocument·PanelSettings 를 코드로 만들고(인스펙터 연결 없음) 층을 쌓는다:
    /// 0 무대 위 이름표 → 1 게임 HUD → 2 채점 판 → 3 전체 화면(L·S·T·H·G) → 4 덮개(B-3·Q-1) → 5 세로 덮개(R).
    /// 화면 이동 결정은 GameFlow 가 하고, 여기서는 보여 주기만 한다.
    /// </summary>
    public class UiRoot
    {
        public readonly VisualElement Root;
        public readonly LoadingView Loading;
        public readonly StartView Start;
        public readonly ThemeSelectView ThemeSelect;
        public readonly HudView Hud;
        public readonly PeopleTagsView Tags;
        public readonly RoundResultView RoundResult;
        public readonly SituationCardView SituationCard;
        public readonly AftercareView Aftercare;
        public readonly ThemeResultView ThemeResult;
        public readonly OverlayViews Overlays;
        readonly Label toast;
        float toastUntil;

        /// <summary>화면 어디든 누르면 불림(20초 재안내 타이머 초기화용).</summary>
        public event Action AnyPointerDown;

        public UiRoot(GameObject host, IContent content)
        {
            var settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.name = "RuntimePanelSettings";
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0.5f;
            settings.clearColor = false;
            var theme = Resources.Load<ThemeStyleSheet>("UI/RuntimeTheme");
            if (theme != null) settings.themeStyleSheet = theme;

            var go = new GameObject("UI");
            go.transform.SetParent(host.transform, false);
            go.SetActive(false);
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = settings;
            go.SetActive(true);

            Ui.SetFonts(Resources.Load<Font>("Fonts/NotoSansKR-Medium"), Resources.Load<Font>("Fonts/NotoSansKR-Bold"));

            Root = doc.rootVisualElement;
            Root.pickingMode = PickingMode.Ignore;
            Ui.ApplyFont(Root, false);
            Root.RegisterCallback<PointerDownEvent>(_ => AnyPointerDown?.Invoke(), TrickleDown.TrickleDown);

            Tags = new PeopleTagsView();
            Hud = new HudView();
            RoundResult = new RoundResultView();
            SituationCard = new SituationCardView();
            Loading = new LoadingView();
            Start = new StartView();
            ThemeSelect = new ThemeSelectView(content != null ? content.Data.themes : new System.Collections.Generic.List<ThemeData>());
            Aftercare = new AftercareView();
            ThemeResult = new ThemeResultView();
            Overlays = new OverlayViews();

            Root.Add(Tags.Root);
            Root.Add(Hud.Root);
            Root.Add(RoundResult.Root);
            Root.Add(SituationCard.Root);
            Root.Add(Loading.Root);
            Root.Add(Start.Root);
            Root.Add(ThemeSelect.Root);
            Root.Add(Aftercare.Root);
            Root.Add(ThemeResult.Root);
            Root.Add(Overlays.Pause);
            Root.Add(Overlays.Quit);
            Root.Add(Overlays.Rotate);

            toast = Ui.Text("", Ui.Small, Ui.Paper, true);
            toast.style.position = Position.Absolute;
            toast.style.bottom = 320; toast.style.alignSelf = Align.Center;
            toast.style.backgroundColor = new Color(0f, 0f, 0f, 0.8f);
            Ui.Radius(toast, 20); Ui.Pad(toast, 14, 30);
            toast.pickingMode = PickingMode.Ignore;
            Root.Add(toast);
            Ui.Show(toast, false);
        }

        /// <summary>상태에 맞는 큰 화면만 보이게 한다. 세부 표시는 각 View 메서드로.</summary>
        public void ShowState(Phishing.GameState s)
        {
            bool inRound = s == Phishing.GameState.Intro || s == Phishing.GameState.Speaking || s == Phishing.GameState.Choose || s == Phishing.GameState.Judging || s == Phishing.GameState.Result;
            bool inCare = s == Phishing.GameState.AftercareIntro || s == Phishing.GameState.Aftercare || s == Phishing.GameState.AftercareResult;
            Ui.Show(Loading.Root, s == Phishing.GameState.Loading);
            Ui.Show(Start.Root, s == Phishing.GameState.Start);
            Ui.Show(ThemeSelect.Root, s == Phishing.GameState.ThemeSelect);
            Ui.Show(Hud.Root, inRound || inCare);
            Ui.Show(RoundResult.Root, s == Phishing.GameState.Result);
            if (s != Phishing.GameState.Intro) SituationCard.Hide();
            Ui.Show(Aftercare.Root, inCare);
            Ui.Show(ThemeResult.Root, s == Phishing.GameState.ThemeResult);
            if (!inRound) Tags.SetMode(PeopleTagsView.Mode.Hidden);
            if (inCare)
            {
                // 사후 대처 화면은 HUD 의 윗줄만 쓴다. 윗줄이 맨 앞에 오도록 HUD 를 위로 올린다.
                Hud.HideAll();
                Hud.Root.BringToFront();
                Overlays.Pause.BringToFront(); Overlays.Quit.BringToFront(); Overlays.Rotate.BringToFront(); toast.BringToFront();
            }
            else
            {
                Hud.Root.PlaceBehind(RoundResult.Root);
            }
        }

        public void Toast(string text, float seconds = 2f)
        {
            toast.text = text;
            Ui.Show(toast, true);
            toastUntil = Time.unscaledTime + seconds;
        }

        public void Tick(float dt)
        {
            if (toastUntil > 0f && Time.unscaledTime > toastUntil) { Ui.Show(toast, false); toastUntil = 0f; }
            Aftercare.Tick(dt);
        }
    }
}
