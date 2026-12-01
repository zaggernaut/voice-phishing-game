namespace Phishing.Core
{
    /// <summary>화면 시간 규칙(명세·결정 기록 기준). 숫자는 여기 한 곳에서만 고친다.</summary>
    public static class Timing
    {
        public const float RoundTitle = 2f;        // E-1 「라운드 n」
        public const float DoorOpen = 1f;          // E-2
        public const float Walk = 2.5f;            // E-3
        public const float AfterNarration = 1f;    // (예전 E-4 안내 음성 뒤. 지금은 안 씀)
        public const int IntroCountdown = 5;       // E-4 안내 글을 보여 주고 5,4,3,2,1 센 뒤 첫 발언 (누르면 바로)
        public const float BetweenSpeakers = 1.5f; // 발언 사이
        public const float Judging = 1.5f;         // D-0 「정답을 확인하고 있어요…」
        public const float IdleFirst = 20f;        // C-1·H-0·H-1 첫 재안내
        public const float IdleRepeat = 40f;       // 그 뒤 재안내 간격
        public const int IdleMaxRepeats = 3;
        public const float VoiceStartTimeout = 3f; // 이 안에 소리가 안 나면 Failed
        public const float SecondsPerChar = 0.3f;
        public const float MinSubtitle = 4f;

        /// <summary>자막만 보여 줄 때 기다리는 시간 = max(4초, 공백·문장부호를 뺀 글자 수 × 0.3초).</summary>
        public static float SubtitleSeconds(string text)
        {
            if (string.IsNullOrEmpty(text)) return MinSubtitle;
            int n = 0;
            foreach (char c in text)
            {
                if (char.IsWhiteSpace(c) || char.IsPunctuation(c) || char.IsSymbol(c)) continue;
                n++;
            }
            float t = n * SecondsPerChar;
            return t < MinSubtitle ? MinSubtitle : t;
        }
    }

    /// <summary>음성 파일 이름 규칙: Resources/Audio/{id}.mp3</summary>
    public static class AudioIds
    {
        public static string Line(string theme, int round, int lineNo) => $"{theme}_r{round}_s{lineNo}";
        public static string Situation(string theme, int round) => $"{theme}_r{round}_sit";
        public static string Explanation(string theme, int round) => $"{theme}_r{round}_exp";
        public static string Aftercare(string theme) => $"{theme}_care";
        public static string Sys(string key) => $"sys_{key}";

        // 고정 안내 음성 키 (이지원이 녹음할 목록과 같음)
        public const string GuideE4 = "guide";        // E-4 「다섯 사람이 각각 나에게 전화를 걸어왔다고…」
        public const string ChoosePrompt = "choose";   // C-1 재안내 「사기꾼이라고 생각하는 사람을 눌러 주세요.」
        public const string AftercarePrompt = "order"; // H-1 재안내 「할 일을 순서대로 칸에 놓아 주세요.」
        public const string Correct = "correct";       // D-1·D-3 「정답이에요!」
        public const string Wrong = "wrong";           // D-2·D-4 「아쉬워요.」
        public const string Motto = "motto";           // 「끊고, 확인하고, 알린다.」
    }
}
