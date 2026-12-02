using System;
using System.Collections;
using Phishing.Content;
using Phishing.Core;
using Phishing.Core.Mocks;
using Phishing.UI;
using UnityEngine;

namespace Phishing
{
    /// <summary>
    /// 화면 흐름(상태 기계) 하나. 모든 화면 이동은 여기서만 한다. 화면(UI)은 버튼 이벤트만 보낸다.
    /// 시간이 흐르는 부분(입장·발언·채점)은 코루틴으로 진행하고, 「멈춘 이유」가 있으면 시간을 멈춘다.
    /// </summary>
    public class GameFlow
    {
        readonly MonoBehaviour host;
        readonly IStage stage;
        readonly IVoice voice;
        readonly UiRoot ui;
        readonly PauseState pause = new PauseState();
        IContent content;

        public GameState State { get; private set; }
        public bool DemoMode { get; private set; }
        public PauseState Pause => pause;

        /// <summary>카메라 장면(GameRoot 가 넣어 줌). 없으면(테스트 등) 카메라는 움직이지 않는다.</summary>
        public CameraDirector Shots { get; set; }
        void Shot(CameraDirector.Shot shot, int? slot = null, bool snap = false) => Shots?.Set(shot, slot, snap);

        Coroutine routine;
        readonly System.Random rng = new System.Random();

        // 테마·라운드 진행
        string selectedTheme;
        int demoStartRound;
        ThemeSession session;
        int[] order;      // order[자리] = 대사 인덱스
        int scamSlot;
        int? picked;
        int[] hand;

        // 입력 신호 (코루틴이 읽음)
        bool replayRequested, skipRequested, confirmRequested, nextRequested;
        bool introTapped;
        int? chooseReplaySlot;
        bool choosingBusy;
        float idleTimer;
        int idleRepeats;
        bool portrait;

        public GameFlow(MonoBehaviour host, IStage stage, IVoice voice, UiRoot ui, IContent content)
        {
            this.host = host; this.stage = stage; this.voice = voice; this.ui = ui; this.content = content;
            pause.Changed += paused => { if (paused) voice.Pause(); else voice.Resume(); };
            Wire();
        }

        void Wire()
        {
            ui.AnyPointerDown += () => idleTimer = 0f;
            ui.Hud.IntroTapped += () => { if (State == GameState.Intro && !pause.IsPaused) introTapped = true; };
            ui.Loading.RetryPressed += () => GoLoading();
            ui.Start.StartPressed += () => GoThemeSelect();
            ui.ThemeSelect.BackPressed += () => GoStart();
            ui.ThemeSelect.ThemePicked += id => { selectedTheme = id; ui.ThemeSelect.Refresh(selectedTheme, DemoMode); };
            ui.ThemeSelect.StartPressed += () => { if (selectedTheme != null) StartTheme(selectedTheme); };

            ui.Hud.QuitPressed += OpenQuit;
            ui.Hud.PausePressed += () => { if (State == GameState.Speaking) { pause.Add(PauseState.User); Ui.Show(ui.Overlays.Pause, true); } };
            ui.Hud.ReplayPressed += () => { if (State == GameState.Speaking && !pause.IsPaused) replayRequested = true; };
            ui.Hud.ConfirmPressed += () => { if (State == GameState.Choose && picked != null && !choosingBusy) confirmRequested = true; };
            ui.Overlays.ResumePressed += () => { Ui.Show(ui.Overlays.Pause, false); pause.Remove(PauseState.User); };
            ui.Overlays.QuitContinuePressed += () => { Ui.Show(ui.Overlays.Quit, false); pause.Remove(PauseState.Quit); };
            ui.Overlays.QuitConfirmPressed += AbortTheme;

            ui.Tags.Picked += OnPick;
            ui.Tags.LineToggled += OnLineToggled;
            ui.Tags.ReplayPressed += slot => { if (State == GameState.Choose && !choosingBusy && !pause.IsPaused) chooseReplaySlot = slot; };
            ui.RoundResult.NextPressed += () => nextRequested = true;
            ui.Aftercare.StartPressed += () => nextRequested = true;
            ui.Aftercare.ConfirmPressed += () => confirmRequested = true;
            ui.Aftercare.NextPressed += () => nextRequested = true;
            ui.Aftercare.Touched += () => idleTimer = 0f;
            ui.ThemeResult.HomePressed += GoStart;
            ui.ThemeResult.OtherThemePressed += GoThemeSelect;
        }

        // ═════════════ 공통 ═════════════

        void Enter(GameState s)
        {
            State = s;
            ui.ShowState(s);
            ui.Hud.SetDemo(DemoMode);
            // 배경음악: 시작 화면까지는 없음(첫 소리 규칙), 대사를 듣는 동안(B)은 끔, 나머지 화면은 작게.
            // 그 밖에도 음성이 나오는 동안은 GameSound 가 저절로 끈다 (12-02)
            GameSound.Music(s != GameState.Loading && s != GameState.Start && s != GameState.Speaking);
            if (s != GameState.Intro) GameSound.Ring(false); // 세는 도중 그만두기 등으로 화면이 바뀌어도 벨은 멈춤
        }

        void Run(IEnumerator r)
        {
            if (routine != null) host.StopCoroutine(routine);
            routine = host.StartCoroutine(r);
        }

        void StopRun()
        {
            if (routine != null) host.StopCoroutine(routine);
            routine = null;
        }

        bool Paused() => pause.IsPaused;

        /// <summary>멈춘 동안은 흐르지 않는 기다리기.</summary>
        IEnumerator Wait(float seconds)
        {
            float t = 0f;
            while (t < seconds)
            {
                if (!pause.IsPaused) t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        /// <summary>음성 하나를 끝까지 재생. 실패하면 자막 시간만큼 기다린다. 결과: true = 소리 남.</summary>
        IEnumerator PlayAndWait(string audioId, string text, Action<bool> result = null)
        {
            bool? done = null;
            voice.Play(audioId, text, ok => done = ok);
            while (done == null && !skipRequested) yield return null;
            if (skipRequested) { voice.Stop(); skipRequested = false; done = true; }
            if (done == false) yield return Wait(Timing.SubtitleSeconds(text));
            result?.Invoke(done == true);
        }

        string Job => session.Theme.job;
        LineData LineAt(int slot) => session.Round.lines[order[slot]];

        // ═════════════ L · S · T ═════════════

        public void GoLoading() => Run(LoadingRoutine());

        IEnumerator LoadingRoutine()
        {
            Enter(GameState.Loading);
            ui.Loading.SetFailed(false);
            ui.Loading.SetProgress(0f);
            ui.Hud.SetTop("", false);
            if (content == null)
            {
                var req = Resources.LoadAsync<TextAsset>(Content.ContentDB.ResourcePath);
                while (!req.isDone) { ui.Loading.SetProgress(req.progress * 0.9f); yield return null; }
                var asset = req.asset as TextAsset;
                if (asset != null) content = new Content.ContentDB(Content.ContentDB.Parse(asset.text));
            }
            if (content == null)
            {
                ui.Loading.SetFailed(true); // L-1
                yield break;
            }
            ui.Loading.SetProgress(1f);
            yield return new WaitForSecondsRealtime(0.4f);
            GoStart();
        }

        public void GoStart()
        {
            StopRun();
            voice.Stop();
            stage.Clear();
            session = null;
            selectedTheme = null;
            choosingBusy = false;
            pause.Remove(PauseState.Quit); pause.Remove(PauseState.User);
            Ui.Show(ui.Overlays.Quit, false); Ui.Show(ui.Overlays.Pause, false);
            Shot(CameraDirector.Shot.Wide, null, true);
            Enter(GameState.Start);
        }

        void GoThemeSelect()
        {
            StopRun();
            voice.Stop();
            stage.Clear();
            session = null;
            selectedTheme = null;
            demoStartRound = 0;
            Shot(CameraDirector.Shot.Wide, null, true);
            Enter(GameState.ThemeSelect); // T-1 (끝낸 테마가 있으면 T-3 표시)
            ui.ThemeSelect.Refresh(null, DemoMode);
        }

        void StartTheme(string themeId)
        {
            var theme = content.GetTheme(themeId);
            if (theme == null) { Debug.LogError($"[GameFlow] 테마 {themeId} 가 script.json 에 없어요."); return; }
            session = new ThemeSession(theme, Mathf.Clamp(demoStartRound, 0, theme.rounds.Count - 1));
            Run(RoundRoutine());
        }

        // ═════════════ E · B · C · D (라운드 하나) ═════════════

        IEnumerator RoundRoutine()
        {
            var theme = session.Theme;
            var round = session.Round;
            order = DemoMode ? RoundShuffler.ScriptOrder() : RoundShuffler.Shuffle(round.lines, rng);
            scamSlot = RoundShuffler.ScamSlot(order, round.lines);
            picked = null;
            choosingBusy = false;
            ui.Tags.SetMode(PeopleTagsView.Mode.Hidden);
            replayRequested = skipRequested = confirmRequested = nextRequested = false;
            chooseReplaySlot = null;

            // 목소리 성별에 맞는 캐릭터를 자리마다 세운다(Resources/Casting.json, 없으면 자리 n = 캐릭터 n)
            stage.LoadTheme(theme.id, Casting.Assign(theme.id, round.index, order, DemoMode ? null : rng));
            Shot(CameraDirector.Shot.Wide); // 입장은 문이 보이게 넓게
            ui.Tags.SetNames(theme.job);
            ui.Tags.SetPicked(null);

            // E-1 「라운드 n」
            Enter(GameState.Intro);
            ui.Hud.SetTop($"{theme.name} · {Txt.RoundOf(round.index)}", true);
            ui.Hud.SetDots(-1);
            ui.Hud.SetSubtitle(HudView.SubMode.Hidden, null, null);
            ui.Hud.ShowBanner($"라운드 {round.index}", null);
            yield return Wait(Timing.RoundTitle);

            // E-2 문 열림, E-3 입장
            ui.Hud.ShowBanner(null, null);
            yield return stage.PlayEntrance(Paused);
            Shot(CameraDirector.Shot.Close); // 다 들어오면 가까이

            // E-4 이름표 + 고정 안내 + 상황 안내: 글자로 보여 주고 5,4,3,2,1 센 뒤 첫 발언. 화면을 누르면 바로 시작 (11-30 결정, 음성 없음)
            ui.Tags.SetMode(PeopleTagsView.Mode.Names);
            ui.Tags.SetSpeaker(null, null);
            ui.Hud.ShowBanner(null, Txt.GuideSubtitle);
            yield return IntroCountdown(round.situation);
            ui.Hud.ShowBanner(null, null);

            // B-1-1 ~ B-1-5 한 사람씩
            Enter(GameState.Speaking);
            for (int slot = 0; slot < 5; slot++)
            {
                yield return SpeakRoutine(slot);
                stage.SetSpeaker(null);
                ui.Tags.SetSpeaker(null, null);
                if (slot < 4) yield return Wait(Timing.BetweenSpeakers);
            }
            ui.Hud.SetSoundFail(false);
            ui.Hud.SetDots(-1);

            // C-1 ~ C-5 고르기
            yield return ChooseRoutine();

            // D-0 판정
            Enter(GameState.Judging);
            stage.SetSelectable(false);
            ui.Tags.SetMode(PeopleTagsView.Mode.Names);
            ui.Tags.SetPicked(picked);
            ui.Hud.SetSubtitle(HudView.SubMode.Message, null, Txt.Judging);
            yield return Wait(Timing.Judging);

            // D-1 ~ D-4 채점
            int pick = picked ?? -1;
            bool ok = session.Judge(pick, scamSlot);
            stage.Reveal(scamSlot, pick);
            GameSound.Play(ok ? Sfx.Correct : Sfx.Wrong); // 정답·오답 효과음 (12-02)
            Shot(CameraDirector.Shot.Wide); // 머리 위 판정 표시 + 아래 채점 판 자리
            ui.Tags.ShowVerdict(scamSlot, Job);
            ui.Tags.SetPicked(pick);
            ui.Hud.SetSubtitle(HudView.SubMode.Hidden, null, null);
            Enter(GameState.Result);
            var scamLine = LineAt(scamSlot);
            ui.RoundResult.Show(ok, Job, scamSlot, session.Score, session.IsLastRound, scamLine.danger, round.explanation, content.Data.motto);
            ui.RoundResult.SetNextEnabled(false);
            nextRequested = false;
            yield return PlayAndWait(AudioIds.Sys(ok ? AudioIds.Correct : AudioIds.Wrong), ok ? Txt.Correct : Txt.Wrong);
            // 해설은 음성이 있을 때만 끝까지 듣게 한다(없으면 바로 버튼을 켠다).
            if (Resources.Load<AudioClip>("Audio/" + AudioIds.Explanation(theme.id, round.index)) != null)
                yield return PlayAndWait(AudioIds.Explanation(theme.id, round.index), round.explanation);
            ui.RoundResult.SetNextEnabled(true);
            nextRequested = false;
            while (!nextRequested) yield return null;

            // D 2단계: 「끊고, 확인하고, 알린다.」 (음성 파일이 있으면 다 들은 뒤 버튼을 켠다)
            ui.RoundResult.SetStep(2);
            ui.Tags.CloseLine(); // 열어 본 대사는 단계가 바뀌면 닫힌다 (12-01)
            ui.RoundResult.SetNextEnabled(false);
            if (Resources.Load<AudioClip>("Audio/" + AudioIds.Sys(AudioIds.Motto)) != null)
                yield return PlayAndWait(AudioIds.Sys(AudioIds.Motto), content.Data.motto);
            ui.RoundResult.SetNextEnabled(true);
            nextRequested = false;
            while (!nextRequested) yield return null;

            if (session.IsLastRound)
            {
                Run(AftercareRoutine());
                yield break;
            }
            session.NextRound();
            Run(RoundRoutine());
        }

        /// <summary>E-4 세기. 멈춘 동안은 흐르지 않고, 화면(버튼 밖)을 누르면 바로 끝난다.</summary>
        IEnumerator IntroCountdown(string situation)
        {
            introTapped = false;
            ui.Hud.SetIntroTapEnabled(true);
            GameSound.Ring(true); // 세는 동안 배경음악 대신 전화벨 (12-02)
            float t = 0f;
            int shown = -1;
            while (t < Timing.IntroCountdown && !skipRequested && !introTapped)
            {
                int left = Mathf.Max(1, Mathf.CeilToInt(Timing.IntroCountdown - t));
                if (left != shown)
                {
                    shown = left;
                    ui.Hud.SetSubtitle(HudView.SubMode.Narration, Txt.IntroCountdown(left), situation);
                    ui.Hud.SetCountdown(left); // 오른쪽 큰 숫자 5,4,3,2,1 (12-02)
                }
                yield return null;
                if (!pause.IsPaused) t += Time.unscaledDeltaTime;
            }
            ui.Hud.SetIntroTapEnabled(false);
            ui.Hud.SetCountdown(0);
            GameSound.Ring(false);
            skipRequested = false;
            introTapped = false;
        }

        IEnumerator SpeakRoutine(int slot)
        {
            var line = LineAt(slot);
            string id = AudioIds.Line(session.Theme.id, session.Round.index, line.no);
            bool replaying = false;
            while (true)
            {
                replayRequested = false;
                stage.SetSpeaker(slot);
                Shot(CameraDirector.Shot.Focus, slot); // 말하는 사람 쪽으로 줌인 (발언 사이에도 그대로 두고 다음 사람으로 바로 옮김)
                ui.Tags.SetSpeaker(slot, replaying ? Txt.Replaying : Txt.Speaking);
                ui.Hud.SetDots(slot);
                ui.Hud.SetSubtitle(HudView.SubMode.Speaking, $"☎ {Txt.Person(Job, slot)} · {(replaying ? Txt.Replaying : Txt.Speaking)}", line.text);
                ui.Hud.SetSpeakControlsEnabled(true);

                bool? done = null;
                voice.Play(id, line.text, r => done = r);
                while (done == null && !replayRequested && !skipRequested) yield return null;
                if (skipRequested) { voice.Stop(); skipRequested = false; ui.Hud.SetSoundFail(false); break; }
                if (replayRequested) { voice.Stop(); replaying = true; continue; } // B-2

                if (done == false)
                {
                    // B-4 자막만: 글자 수 × 0.3초(최소 4초) 기다린 뒤 다음 사람
                    ui.Hud.SetSoundFail(true);
                    ui.Tags.SetSpeaker(slot, Txt.ReadingSubtitle);
                    ui.Hud.SetSubtitle(HudView.SubMode.Speaking, $"{Txt.Person(Job, slot)} · {Txt.ReadingSubtitle}", line.text, true);
                    float t = 0f, dur = Timing.SubtitleSeconds(line.text);
                    while (t < dur && !replayRequested && !skipRequested)
                    {
                        if (!pause.IsPaused) t += Time.unscaledDeltaTime;
                        yield return null;
                    }
                    skipRequested = false;
                    if (replayRequested) { replaying = true; continue; }
                }
                else ui.Hud.SetSoundFail(false);
                break;
            }
        }

        IEnumerator ChooseRoutine()
        {
            Enter(GameState.Choose);
            stage.SetSpeaker(null);
            Shot(CameraDirector.Shot.Choose); // 발밑 대사 상자 자리가 남게 조금 뒤로
            stage.SetSelectable(true);
            stage.SetSelected(null);
            var texts = new string[5];
            for (int s = 0; s < 5; s++) texts[s] = LineAt(s).text;
            ui.Tags.SetLines(texts);
            ui.Tags.SetMode(PeopleTagsView.Mode.Choose);
            ui.Tags.SetPicked(null);
            ui.Tags.SetReplayEnabled(true);
            ui.Hud.SetTop($"{session.Theme.name} · {Txt.RoundOf(session.Round.index)} · {Txt.ChooseTitle}", true);
            ui.Hud.SetSubtitle(HudView.SubMode.Choose, null, Txt.ChooseGuide);
            ui.Hud.SetConfirmEnabled(false);
            confirmRequested = false;
            chooseReplaySlot = null;
            ResetIdle();

            float flash = 0f;
            while (!confirmRequested)
            {
                if (chooseReplaySlot != null)
                {
                    // C-4 / C-5 그 사람 대사만 다시 (선택은 그대로)
                    int s = chooseReplaySlot.Value;
                    chooseReplaySlot = null;
                    choosingBusy = true;
                    ui.Hud.SetConfirmEnabled(false);
                    ui.Tags.SetReplayEnabled(false);
                    stage.SetSpeaker(s);
                    // 12-02: 아래 자막 상자를 띄우지 않고(발밑 대사 상자를 가림), 그 사람 대사 상자를 노랗게 + 「☎ 다시 듣는 중」
                    ui.Tags.SetSpeaker(s, Txt.Replaying);
                    yield return PlayAndWait(AudioIds.Line(session.Theme.id, session.Round.index, LineAt(s).no), LineAt(s).text);
                    stage.SetSpeaker(null);
                    ui.Tags.SetSpeaker(null, null);
                    ui.Tags.SetReplayEnabled(true);
                    ui.Hud.SetSubtitle(HudView.SubMode.Choose, null, Txt.ChooseGuide);
                    ui.Hud.SetConfirmEnabled(picked != null);
                    choosingBusy = false;
                    ResetIdle();
                }

                if (TickIdle())
                {
                    flash = 1.5f;
                    voice.Play(AudioIds.Sys(AudioIds.ChoosePrompt), Txt.ChooseGuide, null);
                }
                if (flash > 0f) { flash -= Time.unscaledDeltaTime; ui.Hud.Flash(flash); }
                yield return null;
            }
            ui.Hud.Flash(0f);
            voice.Stop();
            GameSound.Play(Sfx.Shot); // [확인] = 쏘기 (버튼 클릭 소리 대신, 12-02)
            confirmRequested = false;
        }

        void OnPick(int slot)
        {
            if (State != GameState.Choose || choosingBusy || pause.IsPaused) return;
            picked = slot; // 같은 사람을 다시 눌러도 해제되지 않음 (C-3)
            GameSound.Play(Sfx.Reload); // 조준경으로 사람을 누르면 장전 「철컥」 (12-02)
            stage.SetSelected(slot);
            ui.Tags.SetPicked(slot);
            ui.Hud.SetConfirmEnabled(true);
            idleTimer = 0f;
        }

        /// <summary>D 채점 화면: 머리 위 [보기]/[닫기]. 그 사람 대사를 채점 판에 보여 주거나 닫는다 (12-01)</summary>
        void OnLineToggled(int? slot)
        {
            if (State != GameState.Result) return;
            if (slot == null) { ui.RoundResult.HideLine(); return; }
            int s = slot.Value;
            bool scam = s == scamSlot;
            string title = $"{Txt.SaidBy(Txt.Person(Job, s))} · {(scam ? Txt.Scammer : Txt.Real(Job))}";
            ui.RoundResult.ShowLine(title, LineAt(s).text, scam);
        }

        // ═════════════ H · G ═════════════

        IEnumerator AftercareRoutine()
        {
            var theme = session.Theme;
            var care = theme.aftercare;
            stage.Clear();
            Enter(GameState.AftercareIntro); // H-0
            ui.Hud.SetTop(Txt.AftercareTop(theme.name), true);
            ui.Aftercare.ShowIntro(care.situation);
            nextRequested = false;
            ResetIdle();
            string introVoice = $"{Txt.RoundsDone} {Txt.LetsPretend} {care.situation}";
            voice.Play(AudioIds.Aftercare(theme.id), introVoice, null);
            while (!nextRequested)
            {
                if (TickIdle()) voice.Play(AudioIds.Aftercare(theme.id), introVoice, null);
                yield return null;
            }
            voice.Stop();

            // H-1 ~ H-7, H-10
            Enter(GameState.Aftercare);
            hand = OrderJudge.ShuffledHand(rng);
            ui.Aftercare.StartBoard(care.situation, care.cards, hand);
            confirmRequested = false;
            ResetIdle();
            while (!confirmRequested)
            {
                if (TickIdle()) voice.Play(AudioIds.Sys(AudioIds.AftercarePrompt), Txt.OrderGuide, null);
                yield return null;
            }
            voice.Stop();

            // H-8 / H-9
            var placed = ui.Aftercare.Placed;
            bool ok = OrderJudge.IsCorrect(placed, care);
            Enter(GameState.AftercareResult);
            ui.Aftercare.ShowResult(ok, placed);
            nextRequested = false;
            while (!nextRequested) yield return null;

            // G-e (테마를 끝까지 마쳤을 때만 기록)
            SessionRecord.Complete(theme.id, session.Score);
            Enter(GameState.ThemeResult);
            ui.ThemeResult.Show(theme, session.Results, session.Score);
            yield return ThemeResultReveal(session.Results);
            routine = null;
        }

        /// <summary>G-e 차례로 보여 주기: 화면이 뜬 뒤 라운드 칸을 하나씩(맞힘·틀림 효과음과 함께) → 위험 구절·버튼.
        /// 효과음은 채점(D)과 같은 정답·오답 소리 (12-02, 예전 합성 소리 「딩동」「둥」「짜잔」은 뺌)</summary>
        IEnumerator ThemeResultReveal(bool?[] results)
        {
            yield return Wait(Ui.FadeSeconds + 0.3f); // 화면이 다 나타난 뒤
            for (int i = 0; i < results.Length; i++)
            {
                ui.ThemeResult.RevealRound(i);
                GameSound.Play(results[i] == true ? Sfx.Correct : Sfx.Wrong);
                yield return Wait(0.6f);
            }
            ui.ThemeResult.RevealRest();
        }

        // ═════════════ 재안내(20초 → 40초마다, 최대 3번) ═════════════

        void ResetIdle() { idleTimer = 0f; idleRepeats = 0; }

        bool TickIdle()
        {
            if (pause.IsPaused || idleRepeats >= Timing.IdleMaxRepeats) return false;
            idleTimer += Time.unscaledDeltaTime;
            float limit = idleRepeats == 0 ? Timing.IdleFirst : Timing.IdleRepeat;
            if (idleTimer < limit) return false;
            idleTimer = 0f;
            idleRepeats++;
            return true;
        }

        // ═════════════ Q-1 · R ═════════════

        void OpenQuit()
        {
            if (pause.Has(PauseState.Quit)) return;
            pause.Add(PauseState.Quit);
            Ui.Show(ui.Overlays.Quit, true);
        }

        void AbortTheme()
        {
            // 테마 진행을 버리고 처음으로. 끝낸 테마 기록은 바꾸지 않는다.
            GoStart();
        }

        /// <summary>GameRoot.Update 에서 매 프레임 호출.</summary>
        public void Tick()
        {
            bool nowPortrait = Screen.height > Screen.width;
            if (nowPortrait != portrait)
            {
                portrait = nowPortrait;
                bool inGame = State != GameState.Loading && State != GameState.Start && State != GameState.ThemeSelect;
                if (portrait) pause.Add(PauseState.Rotate); else pause.Remove(PauseState.Rotate);
                ui.Overlays.ShowRotate(portrait, inGame);
            }

            // ── 시연용 숨은 단축키 ──
            if (SafeInput.KeyDown(KeyCode.F1))
            {
                DemoMode = !DemoMode;
                ui.Toast(DemoMode ? "시연 모드: 대본 순서 고정 (1·2·3 = 시작 라운드)" : "시연 모드 끔");
                ui.Hud.SetDemo(DemoMode);
                if (State == GameState.ThemeSelect) ui.ThemeSelect.Refresh(selectedTheme, DemoMode);
            }
            if (SafeInput.KeyDown(KeyCode.F2))
            {
                MockVoice.ForceFail = !MockVoice.ForceFail;
                ui.Toast(MockVoice.ForceFail ? "음성 실패 흉내 켬 (B-4 확인)" : "음성 실패 흉내 끔");
            }
            if (DemoMode && State == GameState.ThemeSelect)
            {
                if (SafeInput.KeyDown(KeyCode.Alpha1)) { demoStartRound = 0; ui.Toast("라운드 1부터"); }
                if (SafeInput.KeyDown(KeyCode.Alpha2)) { demoStartRound = 1; ui.Toast("라운드 2부터"); }
                if (SafeInput.KeyDown(KeyCode.Alpha3)) { demoStartRound = 2; ui.Toast("라운드 3부터"); }
            }
            if (SafeInput.KeyDown(KeyCode.N) && !pause.IsPaused && (State == GameState.Intro || State == GameState.Speaking))
                skipRequested = true; // 지금 음성 건너뛰기(녹화 리허설용)
        }
    }
}
