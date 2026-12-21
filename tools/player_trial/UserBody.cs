// UserBody.cs — личное состояние одного человека в пробном плеере: разворот взгляда,
// калибровка, счётчик оценки, накопители покрытия. Вынесено из MainWindow.cs (было
// закрытым вложенным типом окна), задача T111f8f, правило о размерах файлов
// (specs/player/trial-architecture.md, задача T111f8, «Размеры и размещение»).

using DanceLab.Core.Canonical;

namespace PlayerTrial
{
    /// <summary>
    /// Личное состояние одного человека (specs/player/trial-duel.md, раздел 4, T107d): разворот
    /// взгляда, калибровка длин костей и ноги, счётчик оценки, последняя оценка, накопители
    /// покрытия и личный признак «попытка в ходу». Одиночная игра держит состояние здесь (окно
    /// даёт к нему прежние имена полей), игроки пары наследуют тот же набор в PlayerRun; общее
    /// на кадр (пол floorYm и его калибровка) остаётся на окне.
    /// </summary>
    internal class UserBody
    {
        public readonly HeadingUnwrapper Heading = new HeadingUnwrapper();

        // калибровка тела: медианы длин костей по первым секундам живого скелета, потом фиксированы
        // (T111f8i): буферы длин, готовность, длина ноги и словарь — внутри типа BodyCalibration
        public readonly BodyCalibration Calibration = new BodyCalibration();

        public TrialScorer? Scorer;

        public TrialScore? LastScore;

        public double LastScoredT = double.NaN;

        public bool AttemptOpen;

        public double CoverageSum;

        public int CoverageCount;

        /// <summary>Канонический кадр последнего тика кода игрока (StepUserBody): тот же кадр,
        /// что идёт в оценку; им кормится распознавание позы остановки (trial-dance-flow.md).
        /// Места нет или кадра не было — null (сбрасывается, чтобы застывший кадр не держал позу).</summary>
        public CanonicalFrame? LastFrame;
    }
}
