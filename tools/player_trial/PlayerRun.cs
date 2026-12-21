// PlayerRun.cs — игрок пары в пробном плеере: сторона, профиль, имя, мерки, время потери;
// личное состояние человека — в унаследованном UserBody. Вынесено из MainWindow.cs (было
// закрытым вложенным типом окна), задача T111f8f, правило о размерах файлов
// (specs/player/trial-architecture.md, задача T111f8, «Размеры и размещение»).

using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Игрок пары (specs/player/trial-duel.md, раздел 4, T107c): сторона, профиль, имя,
    /// тело, мерки и длина ноги из профиля, время потери; личное состояние человека (калибровка,
    /// разворот взгляда, счётчик оценки, накопители покрытия, признак «попытка в ходу») — в
    /// унаследованном UserBody (T107d).</summary>
    internal sealed class PlayerRun : UserBody
    {
        public PlayerSide Side;

        public string? ProfileId;

        public string Name = string.Empty;

        public int? BodyId;

        public BodyMeasures? Measures;

        public double LegM;

        /// <summary>Время трека первого пустого тика игрока (S8, T107f2): подсказка «игрока
        /// не видно» считается по нему, не по времени пустоты места EmptySinceSec — то
        /// переживает «Сначала». null — тело в кадре; обнуляется в StartDuoAttempt и при
        /// возврате тела.</summary>
        public double? LostSinceSec;

        // Результат последнего тика для зоны игрока (trial-duel, S5, T107e): сравнение из
        // StepUserBody; места нет — сравнение сбрасывается, призрак в зоне не рисуется.
        // Канонический кадр того же тика — унаследованный UserBody.LastFrame.
        public TrialComparison? LastComparison;
    }
}
