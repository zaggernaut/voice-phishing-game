using System;
using System.Collections.Generic;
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
        public readonly AftercareView Aftercare;
        public readonly ThemeResultView ThemeResult;
        public readonly OverlayViews Overlays;
        readonly Label toast;
        readonly VisualElement curtain;
        float toastUntil;

        /// <summary>화면 어디든 누르면 불림(20초 재안내 타이머 초기화용).</summary>
        public event Action AnyPointerDown;

        public UiRoot(GameObject host, IContent content)
        {
            var settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.name = "RuntimePanelSettings";
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            // Expand: 1920×1080 판 전체가 언제나 화면 안에 들어오게 줄인다(남는 쪽은 넓어짐).
            // 예전 MatchWidthOrHeight(0.5)는 휴대폰 가로(약 19.5:9)나 주소창이 높이를 먹은 브라우저에서
            // 판 높이가 1080보다 작아져, 아래쪽(T 화면 [시작하기] 등)이 화면 밖으로 밀렸다(12-03).
            settings.screenMatchMode = PanelScreenMatchMode.Expand;
            settings.clearColor = false;
            var theme = Resources.Load<ThemeStyleSheet>("UI/RuntimeTheme");
            if (theme != null) settings.themeStyleSheet = theme;

            var go = new GameObject("UI");
            go.transform.SetParent(host.transform, false);
            go.SetActive(false);
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = settings;
            go.SetActive(true);

            // 본문 = GameSans(Pretendard Medium·Bold 를 줄인 판, 12-03), 제목·버튼·이름표 = GameRound(나눔스퀘어라운드 ExtraBold 를 줄인 판, 12-02). 없으면 굵은 본문 글꼴로
            Ui.SetFonts(Resources.Load<Font>("Fonts/GameSans-Medium"), Resources.Load<Font>("Fonts/GameSans-Bold"),
                        Resources.Load<Font>("Fonts/GameRound-ExtraBold"));
            // 게임 커서: 노란 화살표, 고르기 화면 사람 위에서는 조준경 (휴대폰에는 커서가 없어 PC에서만, 12-02)
            Ui.SetCursors(Resources.Load<Texture2D>("UI/cursor_arrow"), Resources.Load<Texture2D>("UI/cursor_aim"));

            Root = doc.rootVisualElement;
            Root.pickingMode = PickingMode.Ignore;
            Ui.ApplyFont(Root, false);
            Root.RegisterCallback<PointerDownEvent>(_ => AnyPointerDown?.Invoke(), TrickleDown.TrickleDown);

            Tags = new PeopleTagsView();
            Hud = new HudView();
            RoundResult = new RoundResultView();
            Loading = new LoadingView();
            Start = new StartView();
            ThemeSelect = new ThemeSelectView(content != null ? content.Data.themes : new System.Collections.Generic.List<ThemeData>());
            Aftercare = new AftercareView();
            ThemeResult = new ThemeResultView();
            Overlays = new OverlayViews();

            Root.Add(Tags.Root);
            Root.Add(Hud.Root);
            Root.Add(RoundResult.Root);
            Root.Add(Loading.Root);
            Root.Add(Start.Root);
            Root.Add(ThemeSelect.Root);
            Root.Add(Aftercare.Root);
            Root.Add(ThemeResult.Root);

            // 라운드가 시작될 때(사람이 바뀌는 순간) 어두운 막이 걷히듯 밝아지는 전환 (12-01)
            curtain = Ui.Box("Curtain");
            Ui.Fill(curtain);
            curtain.style.backgroundColor = new Color(0.05f, 0.07f, 0.12f, 1f);
            curtain.pickingMode = PickingMode.Ignore;
            Ui.Show(curtain, false);
            Root.Add(curtain);

            // 큰 화면은 처음에 모두 숨겨 둔다(불러오는 중 화면만). 이후 ShowState 가 부드럽게 바꾼다
            Ui.Show(Start.Root, false); Ui.Show(ThemeSelect.Root, false); Ui.Show(Hud.Root, false);
            Ui.Show(RoundResult.Root, false); Ui.Show(Aftercare.Root, false); Ui.Show(ThemeResult.Root, false);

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
            // 화면 전환: 확 바뀌지 않게 흐려지고 나타난다(채점 판은 아래에서 올라온다) (12-01)
            Ui.FadeShow(Loading.Root, s == Phishing.GameState.Loading);
            Ui.FadeShow(Start.Root, s == Phishing.GameState.Start);
            Ui.FadeShow(ThemeSelect.Root, s == Phishing.GameState.ThemeSelect);
            Ui.FadeShow(Hud.Root, inRound || inCare);
            Ui.FadeShow(RoundResult.Root, s == Phishing.GameState.Result, 60f);
            Ui.FadeShow(Aftercare.Root, inCare, 30f);
            Ui.FadeShow(ThemeResult.Root, s == Phishing.GameState.ThemeResult, 30f);
            if (s == Phishing.GameState.Intro) Curtain();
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

        /// <summary>어두운 막을 덮었다가 천천히 걷는다(라운드 시작 때 사람·카메라가 확 바뀌는 것을 가림).</summary>
        public void Curtain(float seconds = 0.6f)
        {
            curtain.style.transitionProperty = new List<StylePropertyName> { new StylePropertyName("opacity") };
            curtain.style.transitionDuration = new List<TimeValue> { new TimeValue(0f, TimeUnit.Second) };
            curtain.style.opacity = 1f;
            Ui.Show(curtain, true);
            curtain.schedule.Execute(() =>
            {
                curtain.style.transitionDuration = new List<TimeValue> { new TimeValue(seconds, TimeUnit.Second) };
                curtain.style.opacity = 0f;
            }).StartingIn(80);
            curtain.schedule.Execute(() => { if (curtain.style.opacity.value < 0.01f) Ui.Show(curtain, false); })
                   .StartingIn(80 + (long)(seconds * 1000f) + 50);
        }

        public void Tick(float dt)
        {
            if (toastUntil > 0f && Time.unscaledTime > toastUntil) { Ui.Show(toast, false); toastUntil = 0f; }
            Aftercare.Tick(dt);
            UpdateHover();
        }

        /// <summary>마우스 아래를 보고: 켜진 버튼(Ui.PressClass) → 살짝 키우고 노란 화살표,
        /// 고르기 화면의 사람(Ui.AimClass) → 조준경 커서, 그 밖 → 노란 화살표 커서. 휴대폰이나 손가락으로 누르는 중에는 하지 않는다.</summary>
        void UpdateHover()
        {
            if (Root.panel == null) return;
            Vector3 m;
            try
            {
                // 웹(WebGL)에서는 PC 브라우저도 touchSupported 가 true 로 나와 조준경이 한 번도 안 나왔다(12-04).
                // 그래서 '터치를 지원하는 기기'가 아니라 '휴대폰이거나 지금 손가락으로 누르는 중'일 때만 끈다.
                if (Application.isMobilePlatform || Input.touchCount > 0) { Ui.SetPointer(null, false); return; }
                m = Input.mousePosition;
            }
            catch (InvalidOperationException) { return; }
            var pos = RuntimePanelUtils.ScreenToPanel(Root.panel, new Vector2(m.x, Screen.height - m.y));
            VisualElement press = null;
            bool aim = false;
            for (var e = Root.panel.Pick(pos); e != null; e = e.parent)
            {
                if (e.ClassListContains(Ui.PressClass)) { if (e.enabledInHierarchy) press = e; break; }
                if (e.ClassListContains(Ui.AimClass)) { aim = true; break; }
            }
            Ui.SetPointer(press, aim);
        }
    }
}
