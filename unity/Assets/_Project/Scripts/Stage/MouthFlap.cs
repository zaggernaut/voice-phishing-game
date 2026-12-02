using UnityEngine;

namespace Phishing.Stage
{
    /// <summary>
    /// 말하는 동안 입 BlendShape("MouthOpen")를 움직인다(강주희 담당). StageView 가 캐릭터를 만들 때 자동으로 붙인다.
    /// - 음성 파일(mp3)이 재생되면: 소리 크기에 맞춰 입을 벌린다.
    /// - 음성 파일이 없거나(자막 시간만 기다림) WebGL 빌드면: 자연스러운 랜덤 리듬으로 입을 여닫는다.
    /// 캐릭터 메시에 "MouthOpen" 이 들어간 BlendShape 가 없으면 아무것도 하지 않는다.
    /// </summary>
    public class MouthFlap : MonoBehaviour
    {
        [Tooltip("입 벌림 BlendShape 이름(대소문자·앞부분 무시, 포함되면 찾음)")]
        public string blendShapeName = "MouthOpen";
        [Tooltip("입을 최대로 벌릴 때의 값(0~100). 너무 크게 벌어지면 낮추세요.")]
        [Range(0f, 100f)] public float maxWeight = 80f;
        [Tooltip("소리 크기 → 입 벌림 배율. 음성이 작게 들리면 올리세요.")]
        public float gain = 8f;
        [Tooltip("입이 목표 모양을 따라가는 빠르기")]
        public float speed = 18f;

        SkinnedMeshRenderer smr;
        int index = -1;
        bool talking;
        bool heardAudio;
        float weight;
        float seed;

        static readonly float[] samples = new float[256];
        static int sampledFrame = -1;
        static float lastLevel;

        void Awake()
        {
            seed = Random.value * 100f;
            foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (r.sharedMesh == null) continue;
                int i = FindIndex(r.sharedMesh);
                if (i < 0) continue;
                smr = r;
                index = i;
                return;
            }
            Debug.LogWarning($"[MouthFlap] {name} 에서 '{blendShapeName}' BlendShape 를 못 찾았어요. FBX Import BlendShapes 가 켜져 있는지 확인하세요.");
        }

        int FindIndex(Mesh mesh)
        {
            int exact = mesh.GetBlendShapeIndex(blendShapeName);
            if (exact >= 0) return exact;
            string want = blendShapeName.ToLowerInvariant();
            for (int i = 0; i < mesh.blendShapeCount; i++)
                if (mesh.GetBlendShapeName(i).ToLowerInvariant().Contains(want)) return i;
            return -1;
        }

        /// <summary>StageView.OnTalk 에서 부른다.</summary>
        public void SetTalking(bool value)
        {
            if (value && !talking) heardAudio = false;
            talking = value;
        }

        // Animator 가 포즈를 잡은 뒤에 입을 덮어쓰도록 LateUpdate.
        void LateUpdate()
        {
            if (index < 0) return;
            float target = 0f;
            if (talking)
            {
                float level = OutputLevel();
                if (level > 0.01f) heardAudio = true;
                target = heardAudio ? Mathf.Clamp01(level * gain) : Procedural();
            }
            weight = Mathf.Lerp(weight, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
            smr.SetBlendShapeWeight(index, weight * maxWeight);
        }

        float Procedural()
        {
            float t = Time.unscaledTime * 9f;
            float v = Mathf.PerlinNoise(t + seed, seed);
            return Mathf.Clamp01((v - 0.25f) * 1.6f);
        }

        /// <summary>지금 나오는 전체 소리 크기(RMS). 한 프레임에 한 번만 계산한다.</summary>
        static float OutputLevel()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return 0f; // WebGL 은 소리 데이터를 읽을 수 없음 → 랜덤 리듬 사용
#else
            if (sampledFrame == Time.frameCount) return lastLevel;
            sampledFrame = Time.frameCount;
            AudioListener.GetOutputData(samples, 0);
            float sum = 0f;
            for (int i = 0; i < samples.Length; i++) sum += samples[i] * samples[i];
            lastLevel = Mathf.Sqrt(sum / samples.Length);
            return lastLevel;
#endif
        }
    }
}
