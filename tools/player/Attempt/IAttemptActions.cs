// T111f8p (T111f8, specs/player/architecture.md): контракт IAttemptActions фичи попытки — вынесен из AttemptFeature.cs слово в слово.

using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи хода танца для чужих фич и окна (правило 9 шаблона выноса,
    /// T111f3-lite): команды хода вместо чужих записей флагов. Состав — ровно по букве задачи.
    /// Реализует AttemptFeature явно; RecordCardFeature, MediaFeature и обработчик событий
    /// носителя CarrierEvents получают её отложенно (Func&lt;IAttemptActions&gt; в конструкторе,
    /// как Func&lt;IProfilesActions&gt;), окно зовёт из обработчика MediaOpened.</summary>
    internal interface IAttemptActions
    {
        /// <summary>Носитель стоит: данные носителя «стоит или идёт» (C1c-2). Читают RecordCardFeature (часы
        /// скорости, ветки media.Pause) и MediaFeature (конец показа, тик второго вида) — охраны носителя;
        /// признак паузы хода на ступени Play выводится из шага автомата и здесь не читается.</summary>
        bool CarrierHalted { get; }

        /// <summary>Носитель стоит (данные носителя): предложение показа («Старт» карточки) и «К трекам»
        /// в RecordCardFeature, конец показа в MediaFeature — рядом с их media.Pause().</summary>
        void Hold();

        /// <summary>Загружена новая запись (RecordCardFeature.LoadRecord): пауза снята, меню паузы закрыто,
        /// отметка отката и отсчёт «Приготовиться» сброшены, таймер отсчёта остановлен, трекеры позы
        /// остановки сброшены. Шаг не пишет (B7a): это данные о носителе, ступень меняет окно.</summary>
        void ResetForNewRecord();

        /// <summary>Уход в библиотеку (RecordCardFeature.BackToLibrary): ожидание начальной позы и режим
        /// показа закрыты, меню паузы и экраны ракурсов закрыты, таймер отсчёта остановлен. Шаг
        /// не пишет: следом окно меняет ступень (T111f3c1b).</summary>
        void LeaveToPreGame();

        /// <summary>Показ начался (MediaFeature.StartPreview): финал, меню, отсчёт и трекеры позы
        /// сброшены, носитель с нуля, режим показа включён. В конце — программный переход в шаг
        /// Preview (B7a): автомат и строка flow с источником Program.</summary>
        void BeginPreview();

        /// <summary>Показ кончился (MediaFeature.EndPreview): режим показа выключен. Шаг не пишет
        /// (B7a): цель строки задаёт автомат до действия.</summary>
        void PreviewEnded();

        /// <summary>Носитель открылся после смены ракурса (окно, MediaOpened, ветка pendingRestore) вне
        /// ступени Play: носитель стоит или идёт по resume; media.Play()/Pause() остаются в обработчике.
        /// Изменение носителя пишет в журнал явную причину «смена ракурса» (B7e). На ступени Play
        /// обработчик зовёт ApplyStepToCarrier (C1c-2).</summary>
        void ResumeOrHold(bool resume);

        /// <summary>Носитель открылся в ожидании (окно, MediaOpened, ветка ожидания) вне ступени Play:
        /// носитель стоит под ожиданием начальной позы или экраном показа; true — носитель держится на нуле.
        /// Экран показа (stage PreGame и экран PreviewOffer/PreviewDone) считает окно.
        /// Изменение носителя пишет в журнал явную причину «носитель открыт» (B7e).</summary>
        bool HoldAtZero(bool previewScreenOpen);

        /// <summary>Операция «применить шаг к носителю» (C1c-2, specs/player/architecture-change.md,
        /// пункт C1c): зовёт окно из MediaOpened на ступени Play вместо ResumeOrHold и HoldAtZero —
        /// носитель открылся после смены ракурса или в ожидании. Идемпотентная: на шаге, где носитель стоит
        /// (PlaySteps.CarrierHalted), останавливает его, иначе пускает с текущего места; в показе носитель
        /// остаётся таким, каковы данные носителя. Пишет данные носителя и возвращает «стоит» — сам
        /// носитель останавливает или пускает обработчик. Причину журнала не ставит: на ступени Play пауза
        /// выводится из шага автомата, событие носителя её не меняет.</summary>
        bool ApplyStepToCarrier();

        /// <summary>Кнопка «Плей/Пауза» и игровое оформление по флагам хода (S102): носители
        /// после смены носителей и карточка после смены состояния (T111f5b3-2).</summary>
        void UpdatePlayButton();

        /// <summary>Старт попытки по программе (S66): «Старт» карточки, «Сразу танцевать», «Танцевать»
        /// после показа (T111f5b3-2); в конце — программный переход в шаг ступени Play (B7a).</summary>
        void StartAttempt();

        /// <summary>Спрятать финальную карточку (T20): повтор и «К трекам» (T111f5b3-2).</summary>
        void HideFinalOverlay();

        /// <summary>Пересчитать интервалы позы остановки: загрузка записи и смена скорости
        /// (контракт «Замер по каталогу»; T111f5b3-2).</summary>
        void RecomputeStopPoseIntervals();

        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи; владелец —
        /// наблюдатель StopPoseWatcher (T111f8c). Зовёт окно — пересылка для регрессий
        /// (Regression/UiRegression.cs, Regression/DuoRegression.cs).</summary>
        IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals { get; }

        /// <summary>Подставить интервалы эталона (регрессии): окно — пересылка для
        /// Regression/UiRegression.cs и Regression/DuoRegression.cs.</summary>
        void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals);

        /// <summary>Рестарт с нуля (S102): носитель, счётчики и кнопка (T111f5b3-2). Шаг автомата не пишет (B7d-2): на ступени Play рестарт ведёт автомат по строке.</summary>
        void RestartFromZero();

        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): зовёт область ракурсов
        /// (T111f5b3-2). Шаг автомата не пишет (B7c): на ступени Play его пишет автомат по
        /// строке либо по событию PauseScreensClosed.</summary>
        void ClosePauseCameraScreens();

        /// <summary>Сброс калибровки тела при смене профиля (S67; T111f5b3-2).</summary>
        void ResetBodyCalibration();

        // --- Состояние попытки (T112a4-a): владелец — фича попытки; хранилище прежнее
        // (soloBody, GhostLen у UserBodyDisplay, AttemptParams через IAttemptHost). Зовут
        // загрузчик карточки (RecordCardLoader) и фича истории (HistoryFeature) ---

        /// <summary>Сброс прежней оценки при смене записи (T112a4-a): оценщик null, оценка null,
        /// время оценки NaN, накопители покрытия 0 и 0, попытка закрыта. Единый метод сброса полей
        /// оценки фичи; от сброса при рестарте с нуля отличается закрытием попытки и null-оценщиком.</summary>
        void ResetAttemptState();

        /// <summary>Оценщик по эталону и параметрам попытки, длины костей призрака по эталону
        /// (T112a4-a); операция возвращает эти длины — их получают призрак и холсты второй сцены.
        /// Зовёт загрузчик карточки после загрузки эталона; эталон не загрузился — операция не зовётся.</summary>
        GhostLengths SetAttemptTrack(CanonicalTrack track);

        /// <summary>Попытка в ходу (history, раздел 2): те же значения, что окно возвращало
        /// через IRecordCardHost и IHistoryHost (T112a4-a).</summary>
        bool AttemptOpen { get; }

        /// <summary>Последняя оценка одного игрока: чтение состояния попытки (T112a4-a).</summary>
        AttemptScore? LastScore { get; }

        /// <summary>Накопитель покрытия одного игрока: чтение состояния попытки (T112a4-a).</summary>
        double CoverageSum { get; }

        /// <summary>Счётчик покрытия одного игрока: чтение состояния попытки (T112a4-a).</summary>
        int CoverageCount { get; }

        /// <summary>Попытка закрыта (T112a4-a): AttemptOpen = false, остальные поля состояния
        /// не тронуты. Зовёт фича истории при записи попытки в историю.</summary>
        void CloseAttempt();
    }
}
