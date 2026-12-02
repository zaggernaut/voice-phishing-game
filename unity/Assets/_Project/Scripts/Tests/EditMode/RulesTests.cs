using System.Collections.Generic;
using NUnit.Framework;
using Phishing.Content;
using Phishing.Core;
using Phishing.Stage;

namespace Phishing.Tests
{
    public class RulesTests
    {
        static List<LineData> Lines(params string[] kinds)
        {
            var list = new List<LineData>();
            for (int i = 0; i < kinds.Length; i++) list.Add(new LineData { no = i + 1, text = "대사" + i, kind = kinds[i] });
            return list;
        }

        [Test]
        public void Shuffle_KeepsAllLines_AndHangupsNeverAdjacent()
        {
            var lines = Lines("hangup", "info", "scam", "info", "hangup");
            var rng = new System.Random(1234);
            for (int n = 0; n < 2000; n++)
            {
                var order = RoundShuffler.Shuffle(lines, rng);
                var seen = new HashSet<int>(order);
                Assert.AreEqual(5, seen.Count, "모든 대사가 한 번씩");
                Assert.IsTrue(RoundShuffler.IsValid(order, lines), "끊는 행동 2명이 붙으면 안 됨");
            }
        }

        [Test]
        public void Shuffle_ScamSlotIsRoughlyUniform()
        {
            var lines = Lines("scam", "hangup", "info", "hangup", "info");
            var rng = new System.Random(42);
            var counts = new int[5];
            const int N = 10000;
            for (int n = 0; n < N; n++) counts[RoundShuffler.ScamSlot(RoundShuffler.Shuffle(lines, rng), lines)]++;
            foreach (var c in counts) Assert.That(c, Is.InRange(N / 5 - 300, N / 5 + 300), "사기꾼 자리는 1~5번에 고르게");
        }

        [Test]
        public void SubtitleSeconds_IgnoresSpacesAndPunctuation_Min4()
        {
            Assert.AreEqual(4f, Timing.SubtitleSeconds("네."), 1e-4);
            // 20글자(공백·문장부호 제외) × 0.3 = 6초
            Assert.AreEqual(6f, Timing.SubtitleSeconds("가나다라마 바사아자차, 카타파하가 나다라마바!"), 1e-4);
        }

        [Test]
        public void Session_ScoresOncePerRound()
        {
            var theme = new ThemeData { rounds = new List<RoundData> { new RoundData(), new RoundData(), new RoundData() } };
            var s = new ThemeSession(theme);
            Assert.IsTrue(s.Judge(2, 2));
            s.NextRound();
            Assert.IsFalse(s.Judge(1, 3));
            s.NextRound();
            Assert.IsTrue(s.IsLastRound);
            Assert.IsTrue(s.Judge(0, 0));
            Assert.AreEqual(2, s.Score);
            CollectionAssert.AreEqual(new bool?[] { true, false, true }, s.Results);
        }

        [Test]
        public void SessionRecord_OnlyCompletedThemes()
        {
            SessionRecord.ResetForTests();
            Assert.IsFalse(SessionRecord.HasAny);
            SessionRecord.Complete("pros", 2);
            Assert.IsTrue(SessionRecord.IsDone("pros"));
            Assert.AreEqual(2, SessionRecord.CorrectCount("pros"));
            SessionRecord.Complete("pros", 3); // 다시 끝내면 덮어씀
            Assert.AreEqual(3, SessionRecord.CorrectCount("pros"));
            SessionRecord.ResetForTests();
        }

        [Test]
        public void OrderJudge_AcceptsCorrectAndAlternates()
        {
            var care = new AftercareData { cards = new List<string> { "a", "b", "c" } };
            Assert.IsTrue(OrderJudge.IsCorrect(new[] { 0, 1, 2 }, care));
            Assert.IsFalse(OrderJudge.IsCorrect(new[] { 0, 2, 1 }, care));
            care.altOrders.Add(new IntList { v = new List<int> { 0, 2, 1 } });
            Assert.IsTrue(OrderJudge.IsCorrect(new[] { 0, 2, 1 }, care));
            Assert.IsFalse(OrderJudge.IsCorrect(new[] { 0, 1, -1 }, care));
        }

        [Test]
        public void OrderJudge_HandIsNeverAlreadySolved()
        {
            var rng = new System.Random(7);
            for (int n = 0; n < 200; n++)
            {
                var h = OrderJudge.ShuffledHand(rng);
                Assert.IsFalse(h[0] == 0 && h[1] == 1 && h[2] == 2);
            }
        }

        [Test]
        public void ScriptJson_IsValid()
        {
            var db = ContentDB.LoadFromResources();
            Assert.IsNotNull(db, "Resources/Content/script.json 이 있어야 함");
            var errors = ContentDB.Validate(db.Data);
            Assert.IsEmpty(errors, string.Join("\n", errors));
            Assert.AreEqual(75 + 15 + 15 + 5 + 6, ContentDB.RequiredAudioIds(db.Data).Count);
        }

        [Test]
        public void ScriptJson_EveryRoundCanBeShuffled()
        {
            var db = ContentDB.LoadFromResources();
            var rng = new System.Random(3);
            foreach (var t in db.Data.themes)
                foreach (var r in t.rounds)
                {
                    var order = RoundShuffler.Shuffle(r.lines, rng);
                    Assert.IsTrue(RoundShuffler.IsValid(order, r.lines), $"{t.id} R{r.index}");
                }
        }

        [Test]
        public void StageView_CharPrefabName_IsPerSlot_OneBased()
        {
            Assert.AreEqual("Char_pros_1", StageView.CharPrefabName("pros", 0));
            Assert.AreEqual("Char_pros_5", StageView.CharPrefabName("pros", 4));
            Assert.AreEqual("Char_bank_3", StageView.CharPrefabName("bank", 2));
        }

        [Test]
        public void Casting_VoiceGenderMatchesCharacter_AndEachCharacterOnce()
        {
            var data = new Casting.Data();
            data.themes.Add(new Casting.ThemeCast { id = "pros", chars = "FMMFM", rounds = new List<string> { "MFMFM", "FFMMM", "MMFMF" } });
            var lines = Lines("hangup", "info", "scam", "info", "hangup");
            var rng = new System.Random(7);
            for (int n = 0; n < 500; n++)
            {
                var order = RoundShuffler.Shuffle(lines, rng);
                for (int r = 1; r <= 3; r++)
                {
                    var cast = Casting.Assign("pros", r, order, rng, data);
                    Assert.AreEqual(5, new HashSet<int>(cast).Count, "캐릭터 5명이 한 번씩");
                    for (int slot = 0; slot < 5; slot++)
                        Assert.AreEqual(data.themes[0].rounds[r - 1][order[slot]], data.themes[0].chars[cast[slot]], "목소리와 캐릭터 성별이 같아야 함");
                }
            }
        }

        [Test]
        public void CastingJson_EachRoundHasSameGenderCountAsCharacters()
        {
            var data = Casting.Load();
            Assert.IsNotNull(data, "Resources/Casting.json 을 읽을 수 있어야 함");
            foreach (var t in data.themes)
            {
                Assert.AreEqual(5, t.chars.Length, t.id + " chars 는 5글자");
                Assert.AreEqual(3, t.rounds.Count, t.id + " 라운드 3개");
                int charF = t.chars.ToUpperInvariant().Split('F').Length - 1;
                foreach (var r in t.rounds)
                {
                    Assert.AreEqual(5, r.Length, t.id + " 대사 5개");
                    Assert.AreEqual(charF, r.ToUpperInvariant().Split('F').Length - 1, $"{t.id} {r}: 여자 목소리 수가 여자 캐릭터 수와 같아야 성별이 모두 맞음");
                }
            }
        }

        [Test]
        public void Casting_NoData_IsIdentity()
        {
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, Casting.Assign("bank", 1, new[] { 4, 3, 2, 1, 0 }, null, new Casting.Data()));
        }
    }
}
