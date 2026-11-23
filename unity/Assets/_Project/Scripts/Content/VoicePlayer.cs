using System;
using Phishing.Core;
using Phishing.Core.Mocks;
using UnityEngine;

namespace Phishing.Content
{
    /// <summary>
    /// 진짜 음성 재생(이지원 담당). Resources/Audio/{audioId}.mp3 를 AudioSource 하나로 재생한다.
    /// - 파일이 아직 없으면: 가짜 음성처럼 자막 길이만큼 기다린 뒤 Ended (개발 중에도 게임이 끝까지 돌게).
    /// - 파일은 있는데 3초 안에 소리가 시작되지 않으면: Failed → 흐름이 B-4(자막만) 로 간다.
    /// </summary>
    public class VoicePlayer : MockVoice
    {
        enum Phase { None, Loading, Playing }

        AudioSource source;
        AudioClip clip;
        Phase phase;
        float waited;
        bool sawPlaying;
        Action<bool> pendingAudio;

        void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
        }

        public override void Play(string audioId, string fallbackText, Action<bool> onEnd)
        {
            Stop();
            var c = string.IsNullOrEmpty(audioId) ? null : Resources.Load<AudioClip>("Audio/" + audioId);
            if (c == null || ForceFail)
            {
                StartTimer(fallbackText, onEnd);
                return;
            }
            clip = c;
            pendingAudio = onEnd;
            phase = Phase.Loading;
            waited = 0f;
            sawPlaying = false;
            if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
        }

        public override void Pause()
        {
            base.Pause();
            if (source != null && phase == Phase.Playing) source.Pause();
        }

        public override void Resume()
        {
            base.Resume();
            if (source != null && phase == Phase.Playing) source.UnPause();
        }

        public override void Stop()
        {
            base.Stop();
            pendingAudio = null;
            phase = Phase.None;
            if (source != null) source.Stop();
        }

        protected override void Update()
        {
            if (phase == Phase.None)
            {
                base.Update();
                return;
            }
            if (paused) return;

            float dt = Time.unscaledDeltaTime;
            if (phase == Phase.Loading)
            {
                waited += dt;
                if (clip.loadState == AudioDataLoadState.Loaded)
                {
                    source.clip = clip;
                    source.Play();
                    phase = Phase.Playing;
                    waited = 0f;
                }
                else if (clip.loadState == AudioDataLoadState.Failed || waited > Timing.VoiceStartTimeout)
                {
                    Finish(false);
                }
                return;
            }

            // Playing
            if (source.isPlaying)
            {
                sawPlaying = true;
                return;
            }
            if (sawPlaying)
            {
                Finish(true);
                return;
            }
            waited += dt;
            if (waited > Timing.VoiceStartTimeout) Finish(false);
        }

        void Finish(bool ok)
        {
            var cb = pendingAudio;
            pendingAudio = null;
            phase = Phase.None;
            source.Stop();
            cb?.Invoke(ok);
        }
    }
}
