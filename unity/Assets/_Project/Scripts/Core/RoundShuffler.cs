using System;
using System.Collections.Generic;

namespace Phishing.Core
{
    /// <summary>
    /// E-1 섞기 규칙 (결정 11-19):
    /// 1) 사기꾼 자리를 0~4 중 균등하게 먼저 뽑는다.
    /// 2) 나머지 4자리에 진짜 직원 4명을 놓되, 「끊는 행동(hangup)」 2명이 바로 옆자리(연달아)에 오지 않게 한다.
    ///    규칙을 지키는 배치 중에서 균등하게 하나를 고른다(다시 섞기 반복 X → 사기꾼 위치가 치우치지 않음).
    /// 결과: order[자리] = 대본 대사 인덱스(lines 리스트의 0~4).
    /// </summary>
    public static class RoundShuffler
    {
        public static int[] Shuffle(IList<LineData> lines, Random rng)
        {
            if (lines == null || lines.Count != 5) throw new ArgumentException("대사는 5줄이어야 해요.");
            int scamIdx = -1;
            var real = new List<int>();
            for (int i = 0; i < 5; i++)
            {
                if (lines[i].IsScam) scamIdx = i; else real.Add(i);
            }
            if (scamIdx < 0 || real.Count != 4) throw new ArgumentException("사기꾼 대사는 정확히 1줄이어야 해요.");

            int scamSlot = rng.Next(5);
            var freeSlots = new List<int>();
            for (int s = 0; s < 5; s++) if (s != scamSlot) freeSlots.Add(s);

            var valid = new List<int[]>();
            foreach (var perm in Permutations(real))
            {
                var order = new int[5];
                order[scamSlot] = scamIdx;
                for (int k = 0; k < 4; k++) order[freeSlots[k]] = perm[k];
                if (IsValid(order, lines)) valid.Add(order);
            }
            // 4자리 중 서로 붙지 않은 두 자리는 항상 있으므로 valid 는 비지 않는다.
            return valid[rng.Next(valid.Count)];
        }

        /// <summary>시연 모드: 대본 순서 그대로(사기꾼 자리 = 대본 번호).</summary>
        public static int[] ScriptOrder() => new[] { 0, 1, 2, 3, 4 };

        public static bool IsValid(int[] order, IList<LineData> lines)
        {
            for (int s = 0; s < 4; s++)
            {
                if (lines[order[s]].IsHangup && lines[order[s + 1]].IsHangup) return false;
            }
            return true;
        }

        public static int ScamSlot(int[] order, IList<LineData> lines)
        {
            for (int s = 0; s < order.Length; s++) if (lines[order[s]].IsScam) return s;
            return -1;
        }

        static IEnumerable<int[]> Permutations(List<int> items)
        {
            var a = items.ToArray();
            return Permute(a, 0);
        }

        static IEnumerable<int[]> Permute(int[] a, int k)
        {
            if (k == a.Length)
            {
                yield return (int[])a.Clone();
                yield break;
            }
            for (int i = k; i < a.Length; i++)
            {
                (a[k], a[i]) = (a[i], a[k]);
                foreach (var p in Permute(a, k + 1)) yield return p;
                (a[k], a[i]) = (a[i], a[k]);
            }
        }
    }
}
