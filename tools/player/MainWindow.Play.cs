// MainWindow.Play.cs — ход танца: пересылки области в AttemptFeature.
// Фича вынесена в Features/AttemptFeature.cs (T111f5b, specs/player/architecture.md,
// «Шаблон выноса фичи»): методы области переехали туда слово в слово (принцип 11); здесь
// остались пересылки для чужих вызовов (шаг 5 шаблона), свойство фичи и явные реализации
// IAttemptHost — члены окна вне области, которые перенесённый код зовёт; их видимость не меняется.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;


namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window, IAttemptHost, IAttemptDemoInput, IGameChecks
    {
        private AttemptFeature? _attemptFeature;

        /// <summary>Поверхность хода попытки (T111f3b4+T111f3c1a): окно реализует IAttemptFlow
        /// классом AttemptFlow и отдаёт фиче в конструкторе; создаётся в конструкторе окна
        /// сразу после userInput с автоматом, читателем линзы ReadFlowState и координатором —
        /// до RegisterFlowActions и до первого обращения фичи.</summary>
        private readonly AttemptFlow attemptFlow;

        /// <summary>Фича «ход танца» (запуск, пауза, отсчёт, ожидание позы, поза остановки, итоги,
        /// экрани паузы) (T111f5b): создаётся лениво, при первом обращении из пересылок. Личное
        /// состояние человека и игроки пары идут адаптерами над вложенными классами окна
        /// (T111f5b2): типы soloBody/duoPlayers фиче не видны. Контролы вида фиче не передаются
        /// (T111f5e, правило 9 шаблона): элементы отладочного слоя, призрак и видео-трансформы
        /// окно соединяет с видом (UseAttemptElements), показ идёт через IAttemptView.</summary>
        internal AttemptFeature attemptFeature => _attemptFeature ??= CreateAttemptFeature(); // internal: Regression/PreGameHistoryAttemptsRegression (T111f8sr)

        // --- флаги хода танца переехали в AttemptFeature (T111f3-lite): окно только читает
        // (читатели — Input, Journal, Views, Duo, Startup и MediaOpened); записи остаются в
        // реализации IGameChecks ниже и в командах попытки/обработчике MediaOpened ---
        internal bool paused => attemptFeature.Paused; // internal: Regression/PreGameProfileEditorRegression (К16-i), только чтение
        internal bool previewMode => attemptFeature.PreviewMode; // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
        internal int countdownRemaining => attemptFeature.CountdownRemaining; // internal: Regression/PreGamePlaybackRegression, Regression/UiStopPosePauseRegression, (T111f8sr)
        internal bool finalShown => attemptFeature.FinalShown; // internal: Regression/MusicPlaybackRegression.cs, MusicShortWavRegression.cs (T111f8sr)
        internal bool pauseMenuOpen => attemptFeature.PauseMenuOpen; // internal: Regression/UiGameScreensRegression (T111f8sr)
        internal bool startGate => attemptFeature.StartGate; // internal: Regression/UiStartGateRegression.cs (T111f8sr)
        internal bool resumeCountdown => attemptFeature.ResumeCountdown;   // читают водители проверок (UiRegression, DuoRegression) // internal: Regression/UiStopPosePauseRegression, UiPauseContinueRegression (T111f8sr)
        internal bool stopPoseRollback => attemptFeature.StopPoseRollback; // читают водители проверок (UiRegression, DuoRegression) // internal: Regression/UiStopPosePauseRegression, UiPauseContinueRegression (T111f8sr)

        /// <summary>Команды хода танца (T111f3-lite): обработчик MediaOpened и чужие фичи зовут их
        /// вместо записей флагов; реализация фичей явная, поэтому присваивание интерфейсу.</summary>
        internal IAttemptActions attempt => attemptFeature; // internal: нужен коду вне класса окна; единственный читатель — лямбда () => window.attempt в Startup/WindowChromeSetup.cs:85, фабрика передаёт её в CarrierEvents (T112a1-b)

        /// <summary>Создание фичи хода танца (T111f5e): вид получает элементы отладочного слоя,
        /// призрак, вторую сцену второго вида и видео-трансформы до первого показа; фича —
        /// устройства и поверхности.</summary>
        private AttemptFeature CreateAttemptFeature()
        {
            game.UseAttemptElements(debugPanel.Hud, debugPanel.CountdownText, debugPanel.PlayButton, final.FinalCard, final.FinalTitle, final.FinalTotal,
                final.FinalStats, final.FinalSoloStack, final.FinalDuoGrid, final.FinalDuoNames, final.FinalDuoTitles, final.FinalDuoBigs,
                final.FinalDuoStats, final.FinalDuoDuration, ghost, videoPanel, videoZoom, videoPan);
            game.AttachSecondScene(secondGhost); // вторая сцена второго вида кормится вместе с призраком (S135, T109ze-a)
            return new AttemptFeature(this, game, journal, restartState, carrierState, carrierView, carrierView2, speedCarrierView, follower, // носители — обёртками (T112s-c6d)
                playerPicker, attemptSoloBody, attemptDuoPlayers, stopPoseTrackers, settingsState.StopPoseParams,
                countdownTimer, () => recordCard, () => mediaFeature, () => historyFeature,
                () => login, () => viewsFeature, () => sceneFeature, attemptFlow, Clock);
        }

        // --- Адаптеры над вложенными классами окна (образец — ClockForward/DuoRunForward в
        // MainWindow.Card.cs): фича видит узкие поверхности IAttemptBody/IAttemptDuoRun/
        // IAttemptClock, не типы окна (T111f5b2). Имена попытки, чтобы не путать с
        // пересылками карточки (fallbackClockForward, musicTailClockForward в Card). ---

        /// <summary>Личное состояние одиночной игры: один адаптер на soloBody (поле только для чтения).</summary>
        private IAttemptBody? _attemptSoloBody;
        private IAttemptBody attemptSoloBody => _attemptSoloBody ??= new AttemptBodyForward(soloBody);

        /// <summary>Игроки пары: один набор адаптеров на состав пары (duoPlayers только для чтения,
        /// элементы не переназначаются — состав за сеанс не меняется).</summary>
        private IAttemptDuoRun[]? _attemptDuoPlayers;
        private IAttemptDuoRun[] attemptDuoPlayers => _attemptDuoPlayers ??= new IAttemptDuoRun[]
        {
            new AttemptDuoRunForward(duoPlayers[0]),
            new AttemptDuoRunForward(duoPlayers[1]),
        };

        /// <summary>Часы от конца файла музыки: один адаптер на поле окна.</summary>
        private IAttemptClock? _attemptMusicTailClock;
        private IAttemptClock attemptMusicTailClock => _attemptMusicTailClock ??= new AttemptClockForward(carrierState.MusicTailClock);

        /// <summary>Часы резерва без видео: один адаптер на поле окна.</summary>
        private IAttemptClock? _attemptFallbackClock;
        private IAttemptClock attemptFallbackClock => _attemptFallbackClock ??= new AttemptClockForward(restartState.FallbackClock);

        /// <summary>Пересылка к личному состоянию человека (UserBody): ровно члены, которые
        /// перенесённый код читает и пишет (замер T111f5b2).</summary>
        private sealed class AttemptBodyForward : IAttemptBody
        {
            private readonly UserBody body;

            public AttemptBodyForward(UserBody body) { this.body = body; }

            public HeadingUnwrapper Heading => body.Heading;

            /// <summary>Сущность «калибровка тела» одним членом (T111f8i): буферы длин, готовность,
            /// длина ноги и словарь — внутри типа.</summary>
            public BodyCalibration Calibration => body.Calibration;
            public AttemptScorer? Scorer { get => body.Scorer; set => body.Scorer = value; }
            public AttemptScore? LastScore { get => body.LastScore; set => body.LastScore = value; }
            public double LastScoredT { get => body.LastScoredT; set => body.LastScoredT = value; }
            public bool AttemptOpen { get => body.AttemptOpen; set => body.AttemptOpen = value; }
            public double CoverageSum { get => body.CoverageSum; set => body.CoverageSum = value; }
            public int CoverageCount { get => body.CoverageCount; set => body.CoverageCount = value; }
            public CanonicalFrame? LastFrame { get => body.LastFrame; set => body.LastFrame = value; }
        }

        /// <summary>Пересылка к игроку пары (PlayerRun): ровно члены, которые перенесённый код читает.</summary>
        private sealed class AttemptDuoRunForward : IAttemptDuoRun
        {
            private readonly PlayerRun run;

            public AttemptDuoRunForward(PlayerRun run) { this.run = run; }

            public string Name => run.Name;
            public AttemptScore? LastScore => run.LastScore;
            public double CoverageSum => run.CoverageSum;
            public int CoverageCount => run.CoverageCount;
            public CanonicalFrame? LastFrame => run.LastFrame;
        }

        /// <summary>Пересылка к часам окна (IMusicClock): ровно члены, которые перенесённый код зовёт.</summary>
        private sealed class AttemptClockForward : IAttemptClock
        {
            private readonly IMusicClock clock;

            public AttemptClockForward(IMusicClock clock) { this.clock = clock; }

            public void Restart() => clock.Restart();

            public void SetRate(double rate) => clock.SetRate(rate);
        }

        // --- Пересылки: методы зовутся из других областей окна и из проверок (шаблон, шаг 5) ---

        internal (double Zoom, double PanX, double PanY, ScreenBox Box) StepVideoFrame(double t) => attemptFeature.StepVideoFrame(t);

        private void UpdateVideoFrame(double t) => attemptFeature.UpdateVideoFrame(t);

        private void UpdateLive(double t) => attemptFeature.UpdateLive(t);

        private AttemptComparison? StepUserBody(UserBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score = true)
            => attemptFeature.StepUserBody(new AttemptBodyForward(body), t, pose, lengths, readyFrame, deviceTimeUs, profileLegM, out userFrame, score);


        private void ResetBodyCalibration() => attemptFeature.ResetBodyCalibration();

        internal void UpdateHud(double t) => attemptFeature.UpdateHud(t);

        internal void UpdateGameChrome(double t) => attemptFeature.UpdateGameChrome(t);

        internal void RefreshPauseCameraScreens() => attemptFeature.RefreshPauseCameraScreens(); // internal: WindowFlowActions (T111f8in3)

        internal void ClosePauseCameraScreens() => attemptFeature.ClosePauseCameraScreens(); // internal: CarrierWindowHost (T111f8mw4); InputWindowHost (T111f8in4)

        internal void PlayOrResume() => attemptFeature.PlayOrResume(); // internal: WindowKeys (T111f8mw1)

        internal void SetPauseMenu(bool open) => attemptFeature.SetPauseMenu(open);


        internal void TogglePlay(bool fromStopPose = false) => attemptFeature.TogglePlay(fromStopPose); // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)

        internal void UpdatePlayButton() => attemptFeature.UpdatePlayButton(); // internal: Regression/PreGamePlaybackRegression, PreGameHistoryAttemptsRegression (T111f8sr)

        /// <summary>Конец носителя (T111f3b4): таймер и обработчики конца носителя подают
        /// событие PlaybackEnded в автомат — тело ведёт действие AttemptFinish строки таблицы.
        /// Прямой метод фичи зовут регистрация AttemptFinish и драйверы внутренних путей.</summary>
        internal void FinishPlayback() => attemptFlow.Emit(CommandKind.PlaybackEnded, null); // internal: CarrierWindowHost (T111f8mw4)

        /// <summary>Окно закрыло экраны ракурсов паузы само (B7c): отказ носителя и смена
        /// оформления подают событие PauseScreensClosed в автомат — тело ведёт действие
        /// PauseCameraClose строки таблицы шагов экранов.</summary>
        internal void PauseScreensClosedByWindow() => attemptFlow.Emit(CommandKind.PauseScreensClosed, null); // internal: CarrierWindowHost (T111f8mw4); InputWindowHost (T111f8in4)

        internal void StartAttempt() => attemptFeature.StartAttempt(); // internal: Regression/UiStartGateRegression.cs (T111f8sr)

        /// <summary>Тик отсчёта (T111f3b4): таймер отсчёта подаёт событие CountdownTick
        /// в автомат; тело ведёт действие CountdownTick строки таблицы.</summary>
        internal void CountdownTick() => attemptFlow.Emit(CommandKind.CountdownTick, null); // internal: WindowChromeSetup (T111f8mw3)

        internal void ShowFinalOverlay() => attemptFeature.ShowFinalOverlay();


        internal void FinalToTracks() => attemptFeature.FinalToTracks(); // internal: WindowFlowActions (T111f8in3)

        internal void HideFinalOverlay() => attemptFeature.HideFinalOverlay(); // internal: Regression/MusicShortWavRegression.cs (T111f8sr)

        internal void RestartFromZero(bool viaStartGate = false) => attemptFeature.RestartFromZero(viaStartGate); // internal: Regression/PreGameHistoryAttemptsRegression (T111f8sr)

        // --- Поведение окна вне области, которое зовёт переносимый код фичи. Явные
        // реализации: одноимённые члены окна private в файлах других областей — задача
        // их видимость не меняет. ---
        bool IAttemptHost.DuoAttemptOn() => DuoAttemptOn();
        void IAttemptHost.UpdateLiveDuo(double t) => UpdateLiveDuo(t);
        bool IAttemptHost.CoverageOk(AttemptComparison comparison) => CoverageOk(comparison);
        double IAttemptHost.PoseScore01(double meanDevRad) => PoseScore01(meanDevRad);
        void IAttemptHost.RestartDiag(string who, string extra) => RestartDiag(who, extra);
        double IAttemptHost.ClockSeconds() => ClockSeconds();
        string IAttemptHost.AttemptPlayersText() => AttemptPlayersText();
        void IAttemptHost.StartDuoAttempt() => StartDuoAttempt();
        Options IAttemptHost.Opts => opts;
        UiMode IAttemptHost.UiMode => settingsState.UiMode;
        Stage IAttemptHost.Stage => stage;
        PlayerSession? IAttemptHost.Session => session;
        TuningSettings IAttemptHost.Tuning => settingsState.Tuning;
        CanonicalTrack? IAttemptHost.Track => track;
        IAttemptClock IAttemptHost.MusicTailClock => attemptMusicTailClock;
        IAttemptClock IAttemptHost.FallbackClock => attemptFallbackClock;
        int IAttemptHost.CountdownIndex => debugPanel.CountdownBox.SelectedIndex;
        ScoringParams IAttemptHost.AttemptParams => settingsState.AttemptParams;
        IAttemptDemoInput IAttemptHost.DemoInput => this; // суррогаты регрессий: окно реализует IAttemptDemoInput поверх своих нынешних свойств (T111f8sl37)
        CanonicalFrame? IAttemptDemoInput.StopPoseDemoFrame => stopPoseDemoFrame;
        CanonicalFrame? IAttemptDemoInput.StartGateDemoFrame => startGateDemoFrame;
        bool IAttemptDemoInput.StartGateSessionDemo => startGateSessionDemo;
        string IAttemptHost.MenuHintText => preGame.MenuHintText;

        // --- Поверхность проверок IGameChecks (T111f5a2): записи состояния хода танца от водителей
        // проверок и снимков. Постановку шага ведёт AttemptFeature.StagePlay (T111f3c1b): данные
        // попытки и данные носителя по шагу; на ступени Play тот же шаг пишется автомату тем же
        // единственным методом записи FlowMachine.Jump (с задачи C2 изменения автомата прямо из
        // окна: сверка с полями снята, IAttemptFlow.Jump снят); вне ступени автомат не трогается. ---
        void IGameChecks.StagePlay(string step)
        {
            attemptFeature.StagePlay(step);
            if (stage == Stage.Play)
            {
                machine.Jump(FlowState.Play(step));
            }
        }
    }
}
