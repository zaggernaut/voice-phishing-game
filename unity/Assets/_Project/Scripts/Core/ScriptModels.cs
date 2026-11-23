using System;
using System.Collections.Generic;

namespace Phishing.Core
{
    // script.json 구조. JsonUtility 는 public 필드만 읽으므로 필드 이름을 json 키와 똑같이 둔다.

    [Serializable]
    public class ScriptData
    {
        public string version;
        public string motto;
        public List<ThemeData> themes = new List<ThemeData>();
    }

    [Serializable]
    public class ThemeData
    {
        public string id;       // pros | bank | card | deli | pub
        public string name;     // 검찰·경찰
        public string job;      // 수사관 → 이름표 「수사관 1」
        public string summary;  // 한 줄 설명
        public List<RoundData> rounds = new List<RoundData>();
        public AftercareData aftercare;
    }

    [Serializable]
    public class RoundData
    {
        public int index;        // 1~3
        public string ring;      // 행동 고리 / 확인 막기 고리 / 고립 고리
        public int scamLine;     // 대본 표에서 사기꾼 대사 번호(1~5)
        public string situation; // 상황 안내 자막
        public string explanation; // 채점 해설 한 줄
        public List<LineData> lines = new List<LineData>();
    }

    [Serializable]
    public class LineData
    {
        public int no;        // 대본 표 순서(1~5). 음성 파일 이름에 쓴다. 화면 자리와 다를 수 있다.
        public string text;   // 자막
        public string kind;   // scam | hangup | info
        public string danger; // 사기꾼 대사의 위험 구절(대본의 굵은 글씨). 진짜는 빈 문자열

        public bool IsScam => kind == "scam";
        public bool IsHangup => kind == "hangup";
    }

    [Serializable]
    public class AftercareData
    {
        public string situation;        // 「만약 지정 계좌로 예금을 옮겼다면?」
        public List<string> cards = new List<string>(); // 올바른 순서대로 3장
        public List<IntList> altOrders = new List<IntList>(); // 같이 정답으로 칠 순서(카드 번호 0~2)
    }

    /// <summary>JsonUtility 는 int[][] 를 못 읽어서 한 겹 감싼다. json 에서는 [[0,2,1]] 대신 [{"v":[0,2,1]}] 로 쓴다.</summary>
    [Serializable]
    public class IntList
    {
        public List<int> v = new List<int>();
    }
}
