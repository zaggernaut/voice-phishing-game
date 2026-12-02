using UnityEngine;

namespace Phishing.Content
{
    /// <summary>효과음 종류. 파일 이름은 GameSound.FileOf 로 (Resources/Audio/sfx_*.mp3).</summary>
    public enum Sfx
    {
        Click,   // 버튼·테마 카드를 누르는 순간
        Reload,  // 고르기 화면(C)에서 조준경으로 사람을 누를 때 「철컥」 장전
        Shot,    // 고르기 화면(C)에서 [확인]을 누를 때 총소리
        Correct, // 채점(D)·테마 결과(G-e) 맞힘
        Wrong,   // 채점(D)·테마 결과(G-e) 틀림
        CardPick,   // 순서 맞추기(H): 끌기 시작 「스르륵」
        CardDrop,   // 순서 맞추기(H): 카드가 칸에 들어감(끌어서 놓음 / 눌러서 넣음) 「톡」
        CardReturn, // 순서 맞추기(H): 카드가 제자리로 돌아감(칸 밖에 놓음 / 칸에 있는 카드를 누름) 가벼운 「슥」
    }

    /// <summary>
    /// 배경음악·효과음 (이지원 담당, 12-02). 소리는 모두 이지원이 고른 파일 6개.
    /// 음성(VoicePlayer)과 다른 AudioSource 3개(배경음악 1, 전화벨 1, 효과음 1)를 써서, 효과음이 음성을 끊지 않는다.
    /// - 효과음: GameSound.Play(Sfx.Click) 처럼 부른다. 파일이 없거나 GameSound 가 없으면(테스트·연습 씬) 조용히 넘어간다.
    /// - 배경음악: GameFlow 가 화면마다 Music(켜기/끄기)을 알려 준다. 대사 음성이 나오는 동안은 저절로 꺼지고,
    ///   음성이 끝나고 0.8초 뒤 1.5초에 걸쳐 다시 커진다.
    /// - 전화벨: E-4 5초 세는 동안 Ring(true) → 배경음악 대신 벨이 울리고, 세기가 끝나거나 화면을 누르면 Ring(false) 로 멈춘다.
    /// - 멈춘 이유(일시정지·그만두기·세로 돌림)가 하나라도 있으면 배경음악도 그 자리에서 멈춘다. Time.timeScale 은 쓰지 않는다.
    /// - 소리 크기는 아래 「소리 크기」 숫자만 고치면 된다.
    /// </summary>
    public class GameSound : MonoBehaviour
    {
        // ───── 소리 크기 (0 ~ 1) ─────
        /// <summary>배경음악 크기. 0.35 = 대사보다 훨씬 작게(약 13LU 아래). 시끄러우면 낮추고, 안 들리면 올린다.</summary>
        public const float BgmVolume = 0.35f;
        /// <summary>전화벨 크기. 파일을 정답·오답 소리와 비슷하게 다듬어 두어서 1.</summary>
        public const float RingVolume = 1f;
        // 효과음 크기(Sfx 순서대로). 파일 자체를 대사에 맞춰 다듬어 두어서 지금은 모두 1.
        static readonly float[] SfxVolume =
        {
            1f, // Click
            1f, // Reload
            1f, // Shot
            1f, // Correct
            1f, // Wrong
            1f, // CardPick
            1f, // CardDrop
            1f, // CardReturn
        };

        // ───── 배경음악 켜고 끄는 빠르기(초) ─────
        const float FadeOut = 0.4f;   // 꺼질 때
        const float FadeIn = 1.5f;    // 다시 켜질 때
        const float VoiceHold = 0.8f;
        const float RingFadeOut = 0.15f; // 전화벨이 멈출 때 // 음성이 끝나고 이만큼 조용히 있다가 켜짐(대사 사이사이 켜졌다 꺼졌다 하지 않게)

        // ───── 파일 이름 (Resources/Audio/, 확장자 빼고) ─────
        public const string BgmFile = "bgm_main";
        public const string RingFile = "sfx_ring";
        static readonly string[] Files = { "sfx_click", "sfx_reload", "sfx_shot", "sfx_correct", "sfx_wrong", "sfx_card_pick", "sfx_card_drop", "sfx_card_return" };
        public static string FileOf(Sfx s) => Files[(int)s];

        static GameSound inst;
        AudioSource bgm, ring, sfx;
        readonly AudioClip[] clips = new AudioClip[Files.Length];
        bool musicOn, voiceOn, ringOn, paused, started;
        float hold; // 음성이 끝난 뒤 남은 기다림

        void Awake()
        {
            inst = this;
            bgm = NewSource(true);
            ring = NewSource(true);
            sfx = NewSource(false);
            bgm.clip = Preload(BgmFile);
            ring.clip = Preload(RingFile);
            for (int i = 0; i < Files.Length; i++) clips[i] = Preload(Files[i]);
        }

        void OnDestroy()
        {
            if (inst == this) inst = null;
        }

        AudioSource NewSource(bool loop)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            s.spatialBlend = 0f;
            s.volume = loop ? 0f : 1f; // 배경음악은 0 에서 천천히 커진다(전화벨은 켤 때 정함)
            return s;
        }

        // 누르는 순간 바로 소리가 나도록 미리 읽어 둔다
        static AudioClip Preload(string file)
        {
            var c = Resources.Load<AudioClip>("Audio/" + file);
            if (c != null && c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData();
            return c;
        }

        /// <summary>효과음 한 번. 여러 개가 겹쳐도 서로 끊지 않는다.</summary>
        public static void Play(Sfx s)
        {
            if (inst == null) return;
            var c = inst.clips[(int)s];
            if (c != null) inst.sfx.PlayOneShot(c, SfxVolume[(int)s]);
        }

        /// <summary>이 화면에서 배경음악을 켤지(GameFlow.Enter 가 부름). 켜고 끌 때는 천천히.</summary>
        public static void Music(bool on)
        {
            if (inst != null) inst.musicOn = on;
        }

        /// <summary>E-4 5초 세기 동안 전화벨(GameFlow 가 부름). 켜면 처음부터 바로 울리고 배경음악은 꺼진다. 끄면 0.15초 만에 멈춘다.</summary>
        public static void Ring(bool on)
        {
            if (inst == null || inst.ring.clip == null || inst.ringOn == on) return;
            inst.ringOn = on;
            if (on)
            {
                inst.ring.volume = RingVolume;
                inst.ring.Play();
                inst.ring.time = 0f; // 늘 첫 벨부터
                if (inst.paused) inst.ring.Pause();
            }
            else if (!inst.ring.isPlaying)
            {
                inst.ring.Stop(); // 멈춘 채로 꺼졌으면 바로 정리
            }
        }

        /// <summary>대사 음성이 나오는 중인지(VoicePlayer 가 부름). 나오는 동안은 배경음악을 끈다.</summary>
        public static void Voice(bool on)
        {
            if (inst == null) return;
            inst.voiceOn = on;
            if (on) inst.hold = VoiceHold;
        }

        /// <summary>멈춘 이유가 있는지(VoicePlayer.Pause·Resume 이 부름). 멈춘 동안은 배경음악도 멈춘다.</summary>
        public static void Paused(bool on)
        {
            if (inst != null) inst.paused = on;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            UpdateRing(dt);
            if (bgm.clip == null) return;
            if (paused)
            {
                if (bgm.isPlaying) bgm.Pause();
                return;
            }

            if (voiceOn) hold = VoiceHold;
            else if (hold > 0f) hold -= dt;

            bool want = musicOn && !voiceOn && !ringOn && hold <= 0f;
            float speed = BgmVolume / (want ? FadeIn : FadeOut);
            bgm.volume = Mathf.MoveTowards(bgm.volume, want ? BgmVolume : 0f, speed * dt);

            if (bgm.volume > 0f && !bgm.isPlaying)
            {
                if (started) bgm.UnPause(); // 멈췄던 자리부터 이어서
                else { bgm.Play(); started = true; }
            }
            else if (bgm.volume <= 0f && bgm.isPlaying)
            {
                bgm.Pause();
            }
        }

        // 전화벨: 멈춘 이유가 있으면 그 자리에서 멈췄다가 이어서, 끄면 짧게 줄이며 멈춤
        void UpdateRing(float dt)
        {
            if (ring.clip == null) return;
            if (ringOn)
            {
                if (paused) { if (ring.isPlaying) ring.Pause(); }
                else if (!ring.isPlaying) ring.UnPause();
                return;
            }
            if (!ring.isPlaying) return;
            ring.volume = Mathf.MoveTowards(ring.volume, 0f, RingVolume / RingFadeOut * dt);
            if (ring.volume <= 0f) ring.Stop();
        }
    }
}
