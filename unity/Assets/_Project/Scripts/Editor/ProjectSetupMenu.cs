using System.IO;
using System.Linq;
using Phishing.Content;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Phishing.EditorTools
{
    /// <summary>
    /// 상단 메뉴 「누가 사기꾼」 — 에디터에서 손으로 할 설정을 버튼 하나로.
    /// 1) 처음 설정: Main 씬 만들기 + 빌드 목록 등록 + 협업 설정(Force Text, Visible Meta) + WebGL 설정
    /// 2) 대본·음성 검사: script.json 오류와 아직 없는 음성 파일 목록을 Console 에 출력
    /// </summary>
    public static class ProjectSetupMenu
    {
        const string ScenePath = "Assets/_Project/Scenes/Main.unity";

        [MenuItem("누가 사기꾼/1. 처음 설정 (Main 씬 + 빌드 설정)", priority = 1)]
        public static void FirstSetup()
        {
            // 협업 설정: 파일을 글자로 저장, .meta 파일 보이기 → Git 충돌을 줄인다
            EditorSettings.serializationMode = SerializationMode.ForceText;
            VersionControlSettings.mode = "Visible Meta Files";

            // 씬: 카메라 + GameRoot 하나
            if (!File.Exists(ScenePath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var cam = new GameObject("Main Camera") { tag = "MainCamera" };
                cam.AddComponent<Camera>();
                cam.AddComponent<AudioListener>();
                new GameObject("GameRoot").AddComponent<GameRoot>();
                Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
                EditorSceneManager.SaveScene(scene, ScenePath);
                Debug.Log("[설정] Main 씬을 만들었어요: " + ScenePath);
            }
            else
            {
                EditorSceneManager.OpenScene(ScenePath);
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            // 플레이어: 가로 화면, WebGL 압축
            PlayerSettings.productName = "누가 사기꾼일까";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = true;
            // 휴대폰 주소창·탭 막대를 뺀 보이는 높이에 맞추는 웹 페이지 틀(Assets/WebGLTemplates/Phishing, 12-03)
            PlayerSettings.WebGL.template = "PROJECT:Phishing";
            PlayerSettings.runInBackground = false;

            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("누가 사기꾼",
                "처음 설정을 마쳤어요.\n\n1. 위쪽 ▶(Play) 버튼을 누르면 게임이 시작돼요.\n2. 바뀐 파일(ProjectSettings, Main.unity)을 GitHub Desktop 에서 커밋해 주세요.",
                "확인");
        }

        [MenuItem("누가 사기꾼/2. 대본·음성 검사", priority = 2)]
        public static void CheckContent()
        {
            var db = ContentDB.LoadFromResources();
            if (db == null) return;
            var errors = ContentDB.Validate(db.Data);
            foreach (var e in errors) Debug.LogError("[대본] " + e);

            var ids = ContentDB.RequiredAudioIds(db.Data);
            var missing = ids.Where(id => Resources.Load<AudioClip>("Audio/" + id) == null).ToList();
            Debug.Log($"[음성] 필요한 파일 {ids.Count}개 중 {ids.Count - missing.Count}개 있음, {missing.Count}개 없음.");
            if (missing.Count > 0) Debug.Log("[음성] 없는 파일(Resources/Audio/ 에 mp3 로):\n" + string.Join("\n", missing));
            EditorUtility.DisplayDialog("대본·음성 검사",
                $"대본 오류 {errors.Count}개\n음성 {ids.Count - missing.Count}/{ids.Count}개 준비됨\n\n자세한 목록은 Console 창에 있어요.", "확인");
        }

        [MenuItem("누가 사기꾼/3. 음성 가져오기 설정 맞추기 (모노·압축)", priority = 3)]
        public static void FixAudioImport()
        {
            int n = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/_Project/Resources/Audio" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(path) is AudioImporter imp)) continue;
                imp.forceToMono = true;
                imp.loadInBackground = false;
                var s = imp.defaultSampleSettings;
                s.loadType = AudioClipLoadType.CompressedInMemory;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.5f;
                imp.defaultSampleSettings = s;
                imp.SaveAndReimport();
                n++;
            }
            Debug.Log($"[음성] {n}개 파일의 가져오기 설정을 맞췄어요.");
        }
    }
}
