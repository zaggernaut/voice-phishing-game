using System.Collections.Generic;

namespace Phishing.Core
{
    /// <summary>테마 한 판(라운드 3개)의 진행과 점수. 감점 없음, 라운드마다 맞히면 +1.</summary>
    public class ThemeSession
    {
        public readonly ThemeData Theme;
        public int RoundIndex { get; private set; } // 0~2
        public readonly bool?[] Results = new bool?[3];
        public int Score { get; private set; }

        public ThemeSession(ThemeData theme, int startRound = 0)
        {
            Theme = theme;
            RoundIndex = startRound;
        }

        public RoundData Round => Theme.rounds[RoundIndex];
        public bool IsLastRound => RoundIndex >= Theme.rounds.Count - 1;

        /// <summary>D-0 판정. 맞으면 true.</summary>
        public bool Judge(int pickedSlot, int scamSlot)
        {
            bool ok = pickedSlot == scamSlot;
            if (Results[RoundIndex] == null && ok) Score++;
            Results[RoundIndex] = ok;
            return ok;
        }

        public void NextRound() { if (!IsLastRound) RoundIndex++; }
    }

    /// <summary>끝낸 테마 기록. 앱 실행 중에만 기억(로그인·저장 없음).
    /// 테마를 끝까지(G-e) 마친 경우에만 덮어쓴다. 그만두기는 기록을 바꾸지 않는다.</summary>
    public static class SessionRecord
    {
        static readonly Dictionary<string, int> done = new Dictionary<string, int>();
        public static bool HasAny => done.Count > 0;
        public static bool IsDone(string themeId) => done.ContainsKey(themeId);
        public static int CorrectCount(string themeId) => done.TryGetValue(themeId, out var n) ? n : 0;
        public static void Complete(string themeId, int correct) => done[themeId] = correct;
        public static void ResetForTests() => done.Clear();
    }

    /// <summary>H 화면 순서 채점. placed[칸] = 카드 번호(0~2, 0이 정답 1번).</summary>
    public static class OrderJudge
    {
        public static bool IsCorrect(IList<int> placed, AftercareData data)
        {
            if (placed == null || placed.Count != 3) return false;
            if (placed[0] == 0 && placed[1] == 1 && placed[2] == 2) return true;
            if (data?.altOrders == null) return false;
            foreach (var alt in data.altOrders)
            {
                if (alt?.v == null || alt.v.Count != 3) continue;
                if (alt.v[0] == placed[0] && alt.v[1] == placed[1] && alt.v[2] == placed[2]) return true;
            }
            return false;
        }

        /// <summary>처음 보여 줄 카드 순서. 정답 순서 그대로는 나오지 않게 섞는다.</summary>
        public static int[] ShuffledHand(System.Random rng)
        {
            int[][] options = { new[] { 1, 2, 0 }, new[] { 2, 0, 1 }, new[] { 2, 1, 0 }, new[] { 0, 2, 1 }, new[] { 1, 0, 2 } };
            return (int[])options[rng.Next(options.Length)].Clone();
        }
    }
}
