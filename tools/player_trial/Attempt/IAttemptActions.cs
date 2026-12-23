// T111f8p (T111f8, specs/player/trial-architecture.md): контракт IAttemptActions фичи попытки — вынесен из AttemptFeature.cs слово в слово.

using System.Collections.Generic;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность фичи хода танца для чужих фич и окна (правило 9 шаблона выноса,
    /// T111f3-lite): команды хода вместо чужих записей флагов. Состав — ровно по букве задачи.
    /// Реализует AttemptFeature явно; RecordCardFeature и MediaFeature получают её отложенно
    /// (Func&lt;IAttemptActions&gt; в конструкторе, как Func&lt;IProfilesActions&gt;), окно зовёт
    /// из обработчика MediaOpened.</summary>
    internal interface IAttemptActions
    {
        /// <summary>Трек на паузе: читают RecordCardFeature (часы скорости, ветки media.Pause)
        /// и MediaFeature (конец показа, тик второго вида).</summary>
        bool Paused { get; }

        /// <summary>Поставить паузу (`paused = true`): предложение показа («Старт» карточки) и «К трекам»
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

        /// <summary>Носитель открылся после смены ракурса (окно, MediaOpened, ветка pendingRestore):
        /// пауза снята или поставлена по resume; media.Play()/Pause() остаются в обработчике.
        /// Изменение паузы пишет в журнал явную причину «смена ракурса» (B7e).</summary>
        void ResumeOrHold(bool resume);

        /// <summary>Носитель открылся в ожидании (окно, MediaOpened, ветка ожидания): пауза под
        /// ожидание начальной позы или экран показа; true — носитель держится на нуле.
        /// Экран показа (stage PreGame и экран PreviewOffer/PreviewDone) считает окно.
        /// Изменение паузы пишет в журнал явную причину «носитель открыт» (B7e).</summary>
        bool HoldAtZero(bool previewScreenOpen);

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
    }
}
