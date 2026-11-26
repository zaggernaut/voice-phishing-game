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
            // 화질: 캡슐·방 가장자리의 계단 현상을 줄인다(WebGL 기본 품질 단계는 계단 다듬기가 꺼져 있음).
            QualitySettings.antiAliasing = 4;

            cam = SetupCamera();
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

            Ui = new UiRoot(gameObject, Content);
            Flow = new GameFlow(this, Stage, Voice, Ui, Content);
        }

        void Start() => Flow.GoLoading();

        void Update()
        {
            Flow.Tick();
            Ui.Tick(Time.unscaledDeltaTime);
        }

        void LateUpdate()
        {
            Ui.Tags.UpdatePositions(cam, Stage.GetSlotAnchor);
        }

        /// <summary>카메라: 다섯 명이 화면 가운데~위쪽에 서고, 발밑 아래로 이름표·자막 자리가 남게.</summary>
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
            // 1920×1080 기준: 머리 ≈ 330px, 발 ≈ 630px, 한 사람 간격 ≈ 315px.
            // 위 0~330 = 윗줄·고르기 안내, 발 아래 630~1080 = 이름표·자막. 캐릭터가 바뀌면 이 두 줄만 조정.
            c.transform.position = new Vector3(0f, 1.6f, -10.4f);
            c.transform.LookAt(new Vector3(0f, 0.63f, 0f));
            c.fieldOfView = 40f;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = new Color(0.12f, 0.14f, 0.18f);
            return c;
        }
    }
}
