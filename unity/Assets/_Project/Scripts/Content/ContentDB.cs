using System.Collections.Generic;
using Phishing.Core;
using UnityEngine;

namespace Phishing.Content
{
    /// <summary>대본 데이터(이지원 담당). Resources/Content/script.json 을 읽는다.
    /// json 은 손으로 고치지 말고 tools/build_script_json.py 로 다시 만든다.</summary>
    public class ContentDB : IContent
    {
        public const string ResourcePath = "Content/script";
        public ScriptData Data { get; }

        public ContentDB(ScriptData data) { Data = data; }

        public static ContentDB LoadFromResources()
        {
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                Debug.LogError("[ContentDB] Resources/Content/script.json 이 없어요.");
                return null;
            }
            return new ContentDB(Parse(asset.text));
        }

        public static ScriptData Parse(string json) => JsonUtility.FromJson<ScriptData>(json);

        public ThemeData GetTheme(string themeId)
        {
            foreach (var t in Data.themes) if (t.id == themeId) return t;
            return null;
        }

        /// <summary>데이터 검사. 문제가 없으면 빈 목록. 테스트와 에디터 메뉴에서 쓴다.</summary>
        public static List<string> Validate(ScriptData data)
        {
            var errors = new List<string>();
            if (data == null) { errors.Add("데이터가 비었어요."); return errors; }
            if (string.IsNullOrEmpty(data.motto)) errors.Add("motto(고정 문구)가 없어요.");
            if (data.themes.Count != 5) errors.Add($"테마가 5개가 아니에요: {data.themes.Count}개");
            foreach (var t in data.themes)
            {
                string p = t.id;
                if (string.IsNullOrEmpty(t.name) || string.IsNullOrEmpty(t.job)) errors.Add($"{p}: name/job 이 비었어요.");
                if (t.rounds.Count != 3) errors.Add($"{p}: 라운드가 3개가 아니에요.");
                foreach (var r in t.rounds)
                {
                    string q = $"{p} R{r.index}";
                    if (r.lines.Count != 5) { errors.Add($"{q}: 대사가 5줄이 아니에요."); continue; }
                    int scam = 0, hang = 0;
                    foreach (var l in r.lines)
                    {
                        if (string.IsNullOrEmpty(l.text)) errors.Add($"{q} {l.no}번: 대사가 비었어요.");
                        if (l.IsScam)
                        {
                            scam++;
                            if (string.IsNullOrEmpty(l.danger)) errors.Add($"{q}: 사기꾼 위험 구절(danger)이 비었어요.");
                            else if (!l.text.Contains(l.danger)) errors.Add($"{q}: 위험 구절이 대사 안에 없어요.");
                            if (l.no != r.scamLine) errors.Add($"{q}: scamLine 과 사기꾼 대사 번호가 달라요.");
                        }
                        else if (l.IsHangup) hang++;
                        else if (l.kind != "info") errors.Add($"{q} {l.no}번: kind 는 scam/hangup/info 중 하나여야 해요.");
                    }
                    if (scam != 1) errors.Add($"{q}: 사기꾼이 1명이 아니에요({scam}).");
                    if (hang != 2) errors.Add($"{q}: 끊는 행동(hangup)이 2명이 아니에요({hang}).");
                    if (string.IsNullOrEmpty(r.situation)) errors.Add($"{q}: 상황 안내가 비었어요.");
                    if (string.IsNullOrEmpty(r.explanation)) errors.Add($"{q}: 해설이 비었어요.");
                }
                if (t.aftercare == null || t.aftercare.cards.Count != 3) errors.Add($"{p}: 사후 대처 카드가 3장이 아니에요.");
            }
            return errors;
        }

        /// <summary>이 대본에 필요한 음성 ID 전체(대사 75 + 상황 15 + 해설 15 + 사후 5 + 고정 안내).</summary>
        public static List<string> RequiredAudioIds(ScriptData data)
        {
            var ids = new List<string>();
            foreach (var t in data.themes)
            {
                foreach (var r in t.rounds)
                {
                    foreach (var l in r.lines) ids.Add(AudioIds.Line(t.id, r.index, l.no));
                    ids.Add(AudioIds.Situation(t.id, r.index));
                    ids.Add(AudioIds.Explanation(t.id, r.index));
                }
                ids.Add(AudioIds.Aftercare(t.id));
            }
            foreach (var k in new[] { AudioIds.GuideE4, AudioIds.ChoosePrompt, AudioIds.AftercarePrompt, AudioIds.Correct, AudioIds.Wrong, AudioIds.Motto })
                ids.Add(AudioIds.Sys(k));
            return ids;
        }
    }
}
