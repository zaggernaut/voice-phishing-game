using System;
using UnityEngine;

namespace Phishing.Core.Mocks
{
    /// <summary>가짜 음성: 소리 없이 자막 길이만큼 기다린 뒤 Ended.
    /// 시간 = max(4초, 공백·문장부호 뺀 글자 수 × 0.3초). ForceFail 이 켜져 있으면 바로 Failed(B-4 확인용, F2 키).</summary>
    public class MockVoice : MonoBehaviour, IVoice
    {
        public static bool ForceFail;

        Action<bool> pending;
        float remaining;
        bool failResult;
        protected bool paused;

        public virtual void Play(string audioId, string fallbackText, Action<bool> onEnd)
        {
            Stop();
            StartTimer(fallbackText, onEnd);
        }

        protected void StartTimer(string text, Action<bool> onEnd)
        {
            pending = onEnd;
            failResult = ForceFail;
            remaining = ForceFail ? 0.3f : Timing.SubtitleSeconds(text);
        }

        public virtual void Pause() { paused = true; }
        public virtual void Resume() { paused = false; }

        public virtual void Stop()
        {
            pending = null;
            remaining = 0f;
        }

        protected virtual void Update()
        {
            if (pending == null || paused) return;
            remaining -= Time.unscaledDeltaTime;
            if (remaining > 0f) return;
            var cb = pending;
            pending = null;
            cb?.Invoke(!failResult);
        }
    }
}
