using System;
using System.Collections.Generic;

namespace Phishing.Core
{
    /// <summary>
    /// 「멈춘 이유」 묶음. 일시정지(B-3), 그만두기 확인(Q-1), 세로 돌림(R-1)이 겹칠 수 있어서
    /// 이유를 모두 풀어야 다시 재생한다. Time.timeScale 은 쓰지 않는다.
    /// </summary>
    public class PauseState
    {
        public const string Rotate = "rotate"; // R-1 (가장 위)
        public const string Quit = "quit";     // Q-1
        public const string User = "user";     // B-3

        readonly HashSet<string> reasons = new HashSet<string>();
        public event Action<bool> Changed;

        public bool IsPaused => reasons.Count > 0;
        public bool Has(string reason) => reasons.Contains(reason);

        public void Add(string reason)
        {
            bool was = IsPaused;
            reasons.Add(reason);
            if (!was && IsPaused) Changed?.Invoke(true);
        }

        public void Remove(string reason)
        {
            bool was = IsPaused;
            reasons.Remove(reason);
            if (was && !IsPaused) Changed?.Invoke(false);
        }

        public void Clear()
        {
            bool was = IsPaused;
            reasons.Clear();
            if (was) Changed?.Invoke(false);
        }
    }
}
