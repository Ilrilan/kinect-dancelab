// Features/AttemptStageOps.cs — входы попытки фичи хода танца (постановка состояния хода для
// проверок и снимков StagePlay, попытка по программе StartAttempt, продолжение с конца файла
// RestartFromEnd, пауза по позе остановки PauseByStopPose) как сущность (T111f8af5,
// specs/player/trial-architecture.md, правило о выделенных сущностях): тела переехали из
// Features/AttemptFeature.cs слово в слово (принцип 11). Данные попытки (PlayState), данные
// носителя (CarrierState), канал событий (IAttemptFlow) и соседние сущности (AttemptPlayback,
// AttemptRestart, AttemptStopPoseOps) переданы конструктором, как у sibling-сущностей;
// ступень окна, условие ожидания начальной позы и входы Start/StartHeld сущность читает
// через узкую поверхность IAttemptOpsHost (реализует AttemptOpsHost, T111f8af5).
using System;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Входы попытки фичи хода танца (T111f8af5): StagePlay — состояние хода для
    /// проверок и снимков, StartAttempt — попытка по программе, RestartFromEnd — продолжение
    /// с конца файла, PauseByStopPose — пауза по позе остановки. Данные — через IAttemptOpsHost
    /// и переданные конструктором держатели и сущности (принцип 11,
    /// specs/player/trial-architecture.md). Зовут переходники фичи с прежними именами.</summary>
    internal sealed class AttemptStageOps
    {
        private readonly IAttemptOpsHost host;
        private readonly IAttemptFlow flow; // поверхность хода попытки (T111f3b4+T111f3c1a): NoteProgram ведёт программный переход
        private readonly PlayState state; // данные попытки (T111f8t)
        private readonly CarrierState carrierState; // держатель состояния носителей, владелец — окно (T111f8y)
        private readonly AttemptPlayback playback; // управление воспроизведением (T111f8w): подготовка продолжения
        private readonly AttemptRestart restart; // отсчёт и рестарт (T111f8x2): пуск с нуля
        private readonly AttemptStopPoseOps stopPoseOps; // логика позы остановки (T111f8af1): пауза по позе

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public AttemptStageOps(IAttemptOpsHost host, IAttemptFlow flow, PlayState state, CarrierState carrierState,
            AttemptPlayback playback, AttemptRestart restart, AttemptStopPoseOps stopPoseOps)
        {
            this.host = host;
            this.flow = flow;
            this.state = state;
            this.carrierState = carrierState;
            this.playback = playback;
            this.restart = restart;
            this.stopPoseOps = stopPoseOps;
        }

        // --- члены прежнего окружения фичи, чтение и запись через переданные поверхности: имена
        // сохранены — перенесённые тела не менялись ---
        private Stage stage => host.Stage;
        private int countdownRemaining { get => state.CountdownRemaining; set => state.CountdownRemaining = value; }
        private bool StartGateWanted() => host.StartGateWanted();
        private void StartHeld() => host.StartHeld();
        private void Start() => host.Start();

        /// <summary>Состояние хода, которое ставят проверки и снимки (T111f3c1b, спека
        /// trial-play-states.md, «Этап T111f3c1»): пишет ровно то, что писали водители снятыми
        /// установщиками IGameChecks, и больше ничего — без носителей, вида и журнала. Признаки хода
        /// выводятся из шага автомата (AttemptFlags, C1c-1): метод ставит данные носителя по шагу
        /// (C1c-2: на шагах, где носитель стоит, — стоит, иначе идёт; в показе данные не меняются) и на
        /// ступени Play остаток отсчёта для шага Countdown, поэтому принимает и шаги, где носитель стоит
        /// (меню паузы, экраны паузы, ожидание позы): их ставят снимки состояний перед прямым открытием
        /// вида. Шаг автомата не пишет: его пишет окно (IGameChecks.StagePlay) тем же единственным
        /// методом записи FlowMachine.Jump (с задачи C2 изменения автомата, specs/player/
        /// trial-architecture-change.md, прямо из окна). Шаги с суффиксом .Stop и прочие имена —
        /// ArgumentException: их ставит только автомат по строке.</summary>
        internal void StagePlay(string step)
        {
            switch (step)
            {
                case PlaySteps.Playing:
                case PlaySteps.Paused:
                case PlaySteps.WaitStartPose:
                case PlaySteps.PauseMenu:
                case PlaySteps.PauseCamera:
                case PlaySteps.PauseViews:
                case PlaySteps.Countdown:
                case PlaySteps.Final:
                    carrierState.Halted = PlaySteps.CarrierHalted(step); // данные носителя по шагу (C1c-2): на шагах, где носитель стоит, — стоит, иначе идёт
                    break;
                case PlaySteps.Preview: break; // показ: носитель стоит или идёт по данным носителя, шаг их не задаёт
                default: throw new ArgumentException("шаг без постановки водителем: " + step, nameof(step));
            }

            if (step == PlaySteps.Countdown && stage == Stage.Play)
            {
                countdownRemaining = 3; // данные попытки — только на ступени Play
            }
        }

        /// <summary>Действие по эффекту строки «RestartFromEnd» (B1): продолжение с конца файла —
        /// подготовка продолжения и пуск с нуля действием Restart задачи B2; fromStep — прежний шаг
        /// строки для диагностики рестарта (C1c-2).</summary>
        internal void RestartFromEnd(string fromStep = "")
        {
            playback.ResumePrep();
            restart.Restart(fromStep);
        }

        /// <summary>Действие по эффекту строки «PauseByStopPose» (B3): отметка отката и диагностика
        /// позы остановки, пауза с меню; показа здесь нет — его на шаге Preview ведёт действие
        /// PreviewEndByPose (B4); причину «поза остановки танца» ставит координатор (C1b).
        /// Тело — в AttemptStopPoseOps (T111f8af1).</summary>
        internal void PauseByStopPose(int playerIndex) => stopPoseOps.PauseByStopPose(playerIndex);

        /// <summary>Попытка по программе (S14, S66): «Старт» карточки записи, «Сразу танцевать»,
        /// «Танцевать» после показа; пауза видео и обратный отсчёт 3-5 с поверх сцены, по нулю
        /// рестарт с нуля. Тела — те же, что у действий строк Start (B2): StartHeld или Start по
        /// условию начала (S104). Шаг пишется до тела (B7a, C1c-2): программный переход в шаг ядра
        /// рестарта — WaitStartPose или Countdown — стоит первым оператором, тело читает уже новый шаг.</summary>
        internal void StartAttempt()
        {
            if (StartGateWanted())
            {
                flow.NoteProgram(PlaySteps.WaitStartPose, "попытка: ожидание начальной позы"); // шаг до тела: автомат и строку flow пишет координатор
                StartHeld();
                return;
            }

            flow.NoteProgram(PlaySteps.Countdown, "попытка: старт"); // шаг до тела
            Start();
        }
    }
}
