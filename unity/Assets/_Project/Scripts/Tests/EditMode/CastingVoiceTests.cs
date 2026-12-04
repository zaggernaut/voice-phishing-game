using System.Collections.Generic;
using NUnit.Framework;
using Phishing.Core;

namespace Phishing.Tests
{
    /// <summary>목소리마다 정해진 캐릭터(voiceChars)와 실제 Casting.json (12-04).</summary>
    public class CastingVoiceTests
    {
        static readonly string[] Themes = { "pros", "bank", "card", "deli", "pub" };

        [Test]
        public void FixedMap_CharacterFollowsVoice()
        {
            var data = new Casting.Data();
            data.themes.Add(new Casting.ThemeCast { id = "bank", chars = "FFMMF", rounds = new List<string> { "FMFMF", "FMFMF", "FMFMF" }, voiceChars = "23541" });
            var rng = new System.Random(3);
            var lines = new[] { 0, 1, 2, 3, 4 };
            for (int n = 0; n < 200; n++)
            {
                // 대사 순서를 섞어도 목소리 s_k 는 언제나 voiceChars[k] 캐릭터
                var order = (int[])lines.Clone();
                for (int i = 4; i > 0; i--) { int j = rng.Next(i + 1); (order[i], order[j]) = (order[j], order[i]); }
                var cast = Casting.Assign("bank", 1 + n % 3, order, rng, data);
                Assert.AreEqual(5, new HashSet<int>(cast).Count, "캐릭터 5명이 한 번씩");
                for (int slot = 0; slot < 5; slot++)
                    Assert.AreEqual("23541"[order[slot]] - '1', cast[slot]);
            }
        }

        [Test]
        public void FixedMap_BadValue_FallsBackToGender()
        {
            Assert.IsNull(Casting.FixedMap(new Casting.ThemeCast { voiceChars = "11345" }), "같은 번호 두 번");
            Assert.IsNull(Casting.FixedMap(new Casting.ThemeCast { voiceChars = "1234" }), "4글자");
            Assert.IsNull(Casting.FixedMap(new Casting.ThemeCast { voiceChars = "" }));
        }

        [Test]
        public void CastingJson_EveryThemeHasVoiceChars_AndGenderMatches()
        {
            var data = Casting.Load();
            Assert.IsNotNull(data, "Resources/Casting.json 을 읽을 수 있어야 함");
            foreach (var id in Themes)
            {
                var t = data.themes.Find(x => x.id == id);
                Assert.IsNotNull(t, $"Casting.json 에 {id} 가 없어요(목소리와 캐릭터 성별이 안 맞게 나와요)");
                var map = Casting.FixedMap(t);
                Assert.IsNotNull(map, $"{id} voiceChars 는 1~5 를 한 번씩: {t.voiceChars}");
                string chars = t.chars.ToUpperInvariant();
                foreach (var r in t.rounds)
                    for (int k = 0; k < 5; k++)
                        Assert.AreEqual(char.ToUpperInvariant(r[k]), chars[map[k]], $"{id} {r}: 목소리 s{k + 1} 성별과 캐릭터 {map[k] + 1} 성별이 달라요");
            }
        }
    }
}
