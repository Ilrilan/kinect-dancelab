// Features/AttemptFlowCommands.cs — команды автомата фичи попытки (явные реализации
// IAttemptActions: сброс новой записи, уход в библиотеку, вход в показ и конец показа,
// продолжение или удержание носителя, применение шага автомата к носителю) как сущность
// (T111f8af4, specs/player/architecture.md, правило о выделенных сущностях): тела
// переехали из Features/AttemptFeature.cs слово в слово (принцип 11). Данные фичи и окна
// сущность читает и пишет через узкую поверхность IAttemptCommandsHost (реализует
// AttemptFeature), показ — через IAttemptCountdownView и IAttemptPreviewView.
using System.Windows.Threading;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи и окна для команд автомата (T111f8af4): только члены,
    /// которые читают и пишут перенесённые тела. Ядра чужих групп (меню паузы, вуаль итога,
    /// рестарт с нуля, трекеры позы, удержание старта, экраны ракурсов) и канал событий
    /// сущность зовёт через хост: переходы в шаг ставят фича и окно (правило 9 шаблона
    /// выноса).</summary>
    internal interface IAttemptCommandsHost
    {
        /// <summary>Программный переход в шаг ступени Play (T111f3b4): автомат и строку flow
        /// пишет координатор с источником Program.</summary>
        void NoteProgram(string step, string reason);
        /// <summary>Носитель стоит: данные носителя «стоит или идёт» (C1c-2).</summary>
        bool CarrierHalted { get; set; }
        /// <summary>Ход в ожидании начальной позы (шаг автомата, C1c-1).</summary>
        bool StartGate { get; }
        /// <summary>Признак паузы хода: из шага автомата и данных носителя (C1c).</summary>
        bool Paused { get; }
        /// <summary>Остаток отсчёта попытки (запись: ноль при входе в показ).</summary>
        int CountdownRemaining { set; }
        /// <summary>Журнал сеанса с явными причинами (B7e); null — записи нет.</summary>
        SessionJournal? Journal { get; }
        /// <summary>Таймер отсчёта попытки.</summary>
        DispatcherTimer CountdownTimer { get; }
        /// <summary>Ядро рестарта с нуля (T111f8x2): носитель с нуля и играет.</summary>
        void RestartFromZeroCore();
        /// <summary>Ядро меню паузы (T111f3c1a): открыть или закрыть.</summary>
        void SetPauseMenuCore(bool open);
        /// <summary>Ядро прятанья итоговой вуали (T111f3c1a).</summary>
        void HideFinalOverlayCore();
        /// <summary>Сброс трекеров позы остановки (T111f8af1).</summary>
        void ResetStopPoseTrackers();
        /// <summary>Сброс удержания стартовой позы (T111f8af2).</summary>
        void ResetStartGateHold();
        /// <summary>Закрытие экранов ракурсов паузы (T109le).</summary>
        void ClosePauseCameraScreensCore();
    }

    /// <summary>Команды автомата фичи попытки (T111f8af4): тела явных реализаций IAttemptActions
    /// — решают по флагам хода и состоянию носителя и зовут ядра фичи. Данные — через
    /// IAttemptCommandsHost, показ — через IAttemptCountdownView и IAttemptPreviewView
    /// (принцип 11, specs/player/architecture.md).</summary>
    internal sealed class AttemptFlowCommands
    {
        private readonly IAttemptCommandsHost host;
        private readonly IAttemptCountdownView game; // отсчёт: ShowCountdown, ShowPrepare, SetCountdownOverlay
        private readonly IAttemptPreviewView preview; // режим показа: SetPreview

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2): контролы
        /// вида не передаются, показ — через IAttemptCountdownView и IAttemptPreviewView.</summary>
        public AttemptFlowCommands(IAttemptCommandsHost host, IAttemptView game)
        {
            this.host = host;
            this.game = game;
            this.preview = game;
        }

        /// <summary>Загружена новая запись (RecordCardFeature.LoadRecord): пауза снята, меню
        /// паузы закрыто, таймер отсчёта остановлен, трекеры позы остановки сброшены. Шаг
        /// не пишет (B7a): это данные о носителе, ступень меняет окно.</summary>
        internal void ResetForNewRecord()
        {
            host.CarrierHalted = false;
            host.SetPauseMenuCore(false); // новая запись: меню паузы закрыто (S103); отметка отката и отсчёт «Приготовиться» — признаки шага, вне ступени Play они ложны (C1c-1); ядро — перехода не пишет (T111f3c1a)
            host.CountdownTimer.Stop(); // загрузка во время отсчёта «Приготовиться»: его конец не должен запустить трек (S102)
            host.ResetStopPoseTrackers();
        }

        /// <summary>Уход в библиотеку (RecordCardFeature.BackToLibrary): ожидание начальной позы
        /// и режим показа закрыты, меню паузы и экраны ракурсов закрыты, таймер отсчёта
        /// остановлен. Шаг не пишет: следом окно меняет ступень (T111f3c1b).</summary>
        internal void LeaveToPreGame()
        {
            host.ResetStartGateHold();
            preview.SetPreview(false);
            host.SetPauseMenuCore(false); // уход в библиотеку закрывает меню паузы (S103); ядро — перехода не пишет (T111f3c1a)
            host.ClosePauseCameraScreensCore(); // и экраны ракурсов паузы (T109le)
            host.CountdownTimer.Stop();
        }

        /// <summary>Показ начался (MediaFeature.StartPreview): программный переход в шаг
        /// Preview пишется до тела (B7a), финал, меню, отсчёт и трекеры позы сброшены, носитель
        /// с нуля, режим показа включён. Порядок вызовов ядер значим.</summary>
        internal void BeginPreview()
        {
            host.NoteProgram(PlaySteps.Preview, "показ"); // программный переход в шаг входа в показ (B7a): автомат и строка flow; шаг пишется до тела (C1c-1), шесть признаков хода выводятся из шага
            host.HideFinalOverlayCore(); // ядра — перехода не пишут (T111f3c1a): вне ступени это данные о носителе
            host.SetPauseMenuCore(false);
            host.CountdownTimer.Stop();
            host.CountdownRemaining = 0;
            game.SetCountdownOverlay(false); // скрытие подписи отсчёта: тот же элемент, что был у MediaFeature
            game.ShowCountdown(null);
            game.ShowPrepare(null);
            host.ResetStopPoseTrackers();
            host.RestartFromZeroCore(); // носитель с нуля и играет; счётчик и оценка сброшены, «Сначала» в показе не работает
            preview.SetPreview(true);
        }

        /// <summary>Показ кончился (MediaFeature.EndPreview): режим показа выключен. Шаг не
        /// пишет (B7a): цель строки задаёт автомат до действия.</summary>
        internal void PreviewEnded()
        {
            preview.SetPreview(false); // признак показа снял автомат, ведя на экран после показа (C1c-1): здесь только вид
        }

        /// <summary>Носитель открылся после смены ракурса (окно, MediaOpened, ветка
        /// pendingRestore) вне ступени Play: носитель стоит или идёт по resume; media.Play() и
        /// Pause() остаются в обработчике. Изменение носителя пишет в журнал явную причину
        /// «смена ракурса» (B7e). На ступени Play обработчик зовёт ApplyStepToCarrier (C1c-2).</summary>
        internal void ResumeOrHold(bool resume)
        {
            var target = !resume;
            if (target != host.CarrierHalted)
            {
                host.Journal?.Reason("смена ракурса"); // носитель открыт после смены ракурса: стоит или идёт не от ввода (B7e, контракт «Явные причины»)
            }

            host.CarrierHalted = target;
        }

        /// <summary>Носитель открылся в ожидании (окно, MediaOpened, ветка ожидания) вне ступени
        /// Play: носитель стоит под ожиданием начальной позы или экраном показа; true — носитель
        /// держится на нуле. Экран показа (stage PreGame и экран PreviewOffer/PreviewDone)
        /// считает окно. Изменение носителя пишет в журнал явную причину «носитель открыт»
        /// (B7e).</summary>
        internal bool HoldAtZero(bool previewScreenOpen)
        {
            var hold = host.StartGate || previewScreenOpen;
            if (hold != host.CarrierHalted)
            {
                host.Journal?.Reason("носитель открыт"); // носитель стоит или идёт при открытии не от ввода (B7e, контракт «Явные причины»)
            }
            host.CarrierHalted = hold;
            return hold;
        }

        /// <summary>Операция «применить шаг к носителю» (C1c-2, specs/player/
        /// architecture-change.md, пункт C1c): зовёт окно из MediaOpened на ступени Play
        /// вместо ResumeOrHold и HoldAtZero. Идемпотентная: на шаге, где носитель стоит,
        /// останавливает его, иначе пускает с текущего места; в показе носитель остаётся таким,
        /// каковы данные носителя. Пишет данные носителя и возвращает «стоит» — сам носитель
        /// останавливает или пускает обработчик. Причину журнала не ставит: на ступени Play
        /// пауза выводится из шага автомата, событие носителя её не меняет.</summary>
        internal bool ApplyStepToCarrier()
        {
            var halted = host.Paused; // на ступени Play вне показа — правило шага (CarrierHalted); в показе — данные носителя
            host.CarrierHalted = halted;
            return halted;
        }
    }
}
