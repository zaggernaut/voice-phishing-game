using System;
using System.Collections.Generic;
using UnityEngine;

namespace Phishing.Core
{
    /// <summary>
    /// 캐릭터 배정(11-30 결정): 목소리 성별에 맞는 캐릭터가 그 대사를 말하게 한다.
    /// 대사 순서(역할)는 지금처럼 섞고, 섞인 자리마다 "그 대사 목소리와 같은 성별" 캐릭터를 골라 세운다.
    /// 그래서 사기꾼 자리는 여전히 1~5 고르게 나오고, 목소리와 겉모습 성별은 항상 맞는다.
    /// 데이터: Resources/Casting.json (없거나 그 테마가 없으면 예전처럼 자리 n = 캐릭터 n)
    /// 12-04: voiceChars 가 있으면 목소리마다 정해진 캐릭터가 말한다(같은 목소리 = 세 라운드 내내 같은 얼굴, 성별·나이를 맞춤).
    /// </summary>
    public static class Casting
    {
        public const string ResourcePath = "Casting";

        [Serializable] public class ThemeCast
        {
            public string id;
            /// <summary>캐릭터 1~5 의 성별. 예: "FMMFM" (F = 여자, M = 남자)</summary>
            public string chars;
            /// <summary>라운드 1~3 의 대사 1~5 목소리 성별. 예: ["FFMFF", ...]</summary>
            public List<string> rounds = new List<string>();
            /// <summary>(선택, 12-04) 대사 s1~s5 목소리를 맡은 캐릭터 번호(1~5, 한 번씩). 예: "23541" = s1 목소리는 캐릭터 2, s2 는 캐릭터 3 …
            /// 목소리는 대사 번호마다 세 라운드 모두 같은 사람이라, 성별뿐 아니라 나이까지 맞출 수 있다. 비어 있으면 같은 성별 안에서 무작위.</summary>
            public string voiceChars;
        }

        [Serializable] public class Data { public List<ThemeCast> themes = new List<ThemeCast>(); }

        static Data cached;
        static bool loaded;

        public static Data Load()
        {
            if (loaded) return cached;
            loaded = true;
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset != null)
            {
                try { cached = JsonUtility.FromJson<Data>(asset.text); }
                catch (Exception e) { Debug.LogWarning("[Casting.json] 읽기 실패: " + e.Message); }
            }
            return cached;
        }

        public static int[] Identity() => new[] { 0, 1, 2, 3, 4 };

        /// <summary>voiceChars → [대사 인덱스 0~4] = 캐릭터 번호 0~4. 1~5 가 한 번씩 있지 않으면 null(무작위 방식으로).</summary>
        public static int[] FixedMap(ThemeCast cast)
        {
            if (cast == null || string.IsNullOrEmpty(cast.voiceChars) || cast.voiceChars.Length != 5) return null;
            var map = new int[5];
            var seen = new bool[5];
            for (int k = 0; k < 5; k++)
            {
                int c = cast.voiceChars[k] - '1';
                if (c < 0 || c > 4 || seen[c]) return null;
                seen[c] = true;
                map[k] = c;
            }
            return map;
        }

        /// <summary>
        /// 자리별 캐릭터 번호(0~4)를 돌려준다. order[자리] = 대사 인덱스(0~4, 대사 번호 - 1).
        /// 같은 성별 캐릭터가 모자라면 남은 캐릭터로 채우고 경고를 남긴다.
        /// </summary>
        public static int[] Assign(string themeId, int roundIndex, int[] order, System.Random rng, Data data = null)
        {
            data ??= Load();
            var cast = data?.themes?.Find(t => t.id == themeId);
            var fixedMap = FixedMap(cast);
            if (fixedMap != null)
            {
                var byVoice = new int[5];
                for (int slot = 0; slot < 5; slot++) byVoice[slot] = fixedMap[order[slot]];
                return byVoice;
            }
            if (cast == null || cast.chars == null || cast.chars.Length < 5
                || cast.rounds == null || roundIndex < 1 || roundIndex > cast.rounds.Count
                || cast.rounds[roundIndex - 1] == null || cast.rounds[roundIndex - 1].Length < 5)
                return Identity();
            string voices = cast.rounds[roundIndex - 1].ToUpperInvariant();
            string chars = cast.chars.ToUpperInvariant();

            var result = new int[5];
            var used = new bool[5];
            var missing = new List<int>();
            for (int slot = 0; slot < 5; slot++)
            {
                char g = voices[order[slot]];
                var pool = new List<int>();
                for (int c = 0; c < 5; c++) if (!used[c] && chars[c] == g) pool.Add(c);
                if (pool.Count == 0) { missing.Add(slot); continue; }
                int pick = pool[rng == null ? 0 : rng.Next(pool.Count)];
                used[pick] = true;
                result[slot] = pick;
            }
            if (missing.Count > 0)
            {
                Debug.LogWarning($"[Casting] {themeId} 라운드 {roundIndex}: 목소리 성별({voices})에 맞는 캐릭터({chars})가 모자라 {missing.Count}명은 성별이 다를 수 있어요.");
                foreach (int slot in missing)
                    for (int c = 0; c < 5; c++) if (!used[c]) { used[c] = true; result[slot] = c; break; }
            }
            return result;
        }
    }
}
