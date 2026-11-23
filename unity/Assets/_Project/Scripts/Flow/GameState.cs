namespace Phishing
{
    /// <summary>큰 화면 단위 상태. 세부 화면 ID 는 상태 안에서 HUD 표시로 구분한다.
    /// Loading=L-0·L-1, Start=S01, ThemeSelect=T-1~T-4, Intro=E-1~E-4, Speaking=B-1~B-4, Choose=C-1~C-5,
    /// Judging=D-0, Result=D-1~D-4, AftercareIntro=H-0, Aftercare=H-1~H-7·H-10, AftercareResult=H-8·H-9, ThemeResult=G-e.
    /// 덮개(B-3 일시정지, Q-1 그만두기, R-0·R-1 세로)는 상태가 아니라 PauseState 의 「멈춘 이유」로 다룬다.</summary>
    public enum GameState
    {
        Loading,
        Start,
        ThemeSelect,
        Intro,
        Speaking,
        Choose,
        Judging,
        Result,
        AftercareIntro,
        Aftercare,
        AftercareResult,
        ThemeResult,
    }
}
