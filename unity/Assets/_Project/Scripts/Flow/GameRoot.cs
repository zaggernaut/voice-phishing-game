using Phishing.Content;
using Phishing.Core;
using Phishing.Stage;
using Phishing.UI;
using UnityEngine;

namespace Phishing
{
    /// <summary>
    /// 게임 시작점. 씬에 이 컴포넌트 하나만 있으면 된다(없어도 Play 하면 자동으로 만든다).
    /// 카메라·무대·음성·데이터·화면을 모두 코드로 만든다 → 인스펙터에서 끌어다 연결할 것이 없다.
    /// 연습용 씬(Sandbox_*)에서 게임이 자동으로 켜지지 않게 하려면 씬에 "NoGameRoot" 라는 이름의 빈 오브젝트를 둔다.
    /// </summary>
    public class GameRoot : MonoBehaviour
    {
        public static GameRoot Instance { get; private set; }

        public IStage Stage { get; private set; }
        public IVoice Voice { get; private set; }
        public IContent Content { get; private set; }
        public UiRoot Ui { get; private set; }
        public GameFlow Flow { get; private set; }
        Camera cam;
        public CameraDirector Shots { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoBoot()
        {
            if (FindAnyObjectByType<GameRoot>() != null) return;
            if (GameObject.Find("NoGameRoot") != null) return;
            new GameObject("GameRoot").AddComponent<GameRoot>();
        }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Application.targetFrameRate = 60;

            cam = SetupCamera();
            Shots = new CameraDirector(cam);
            Content = ContentDB.LoadFromResources();
            if (Content != null)
            {
                var errors = ContentDB.Validate(Content.Data);
                foreach (var e in errors) Debug.LogWarning("[script.json] " + e);
            }

            var stageGo = new GameObject("Stage");
            stageGo.transform.SetParent(transform, false);
            Stage = stageGo.AddComponent<StageView>();

            var voiceGo = new GameObject("Voice");
            voiceGo.transform.SetParent(transform, false);
            Voice = voiceGo.AddComponent<VoicePlayer>();
            voiceGo.AddComponent<GameSound>(); // 배경음악·효과음 (12-02)

            Ui = new UiRoot(gameObject, Content);
            Flow = new GameFlow(this, Stage, Voice, Ui, Content);
            Flow.Shots = Shots;
        }

        void Start() => Flow.GoLoading();

        void Update()
        {
            Flow.Tick();
            Ui.Tick(Time.unscaledDeltaTime);
        }

        void LateUpdate()
        {
            Shots.Tick(Time.unscaledDeltaTime); // 카메라를 먼저 옮기고 이름표를 맞춘다
            Ui.Tags.UpdatePositions(cam, Stage.GetSlotAnchor);
        }

        /// <summary>카메라 만들기. 어디를 볼지는 CameraDirector 가 정한다.</summary>
        Camera SetupCamera()
        {
            var c = Camera.main;
            if (c == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                c = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            if (FindAnyObjectByType<AudioListener>() == null) c.gameObject.AddComponent<AudioListener>();
            // 위치·각도·화각은 CameraDirector 가 장면(Wide·Choose·Close·Focus)마다 정한다.
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = new Color(0.12f, 0.14f, 0.18f);
            return c;
        }
    }
}
