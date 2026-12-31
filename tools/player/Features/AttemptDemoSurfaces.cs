// Features/AttemptDemoSurfaces.cs — обёртки данных игроков для двух поверхностей операции
// попытки (стоп-поза и ожидание начальной позы; T112a6-a, T112a6-b): правило подстановки
// демонстрационного кадра одно — LastFrame каждой обёртки равен demoFrame() ?? LastFrame
// внутреннего объекта, где функция demoFrame читается при каждом обращении. Каждая
// поверхность подставляет свой демонстрационный кадр (свою фабрику demoFrame).
using System;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Обёртка игрока пары для поверхностей стоп-позы и ожидания начальной позы
    /// (T112a6-a, T112a6-b): члены пересылаются внутреннему объекту, LastFrame — по правилу
    /// подстановки в заголовке файла.</summary>
    internal sealed class DemoDuoRun : IAttemptDuoRun
    {
        private readonly IAttemptDuoRun inner;
        private readonly Func<CanonicalFrame?> demoFrame;
        public DemoDuoRun(IAttemptDuoRun inner, Func<CanonicalFrame?> demoFrame) { this.inner = inner; this.demoFrame = demoFrame; }
        public string Name => inner.Name;
        public AttemptScore? LastScore => inner.LastScore;
        public double CoverageSum => inner.CoverageSum;
        public int CoverageCount => inner.CoverageCount;
        public CanonicalFrame? LastFrame => demoFrame() ?? inner.LastFrame;
    }

    /// <summary>Обёртка личных данных человека для поверхностей стоп-позы и ожидания начальной
    /// позы (T112a6-a, T112a6-b): члены пересылаются внутреннему объекту, LastFrame — по
    /// правилу подстановки в заголовке файла.</summary>
    internal sealed class DemoBody : IAttemptBody
    {
        private readonly IAttemptBody inner;
        private readonly Func<CanonicalFrame?> demoFrame;
        public DemoBody(IAttemptBody inner, Func<CanonicalFrame?> demoFrame) { this.inner = inner; this.demoFrame = demoFrame; }
        public HeadingUnwrapper Heading => inner.Heading;
        public BodyCalibration Calibration => inner.Calibration;
        public AttemptScorer? Scorer { get => inner.Scorer; set => inner.Scorer = value; }
        public AttemptScore? LastScore { get => inner.LastScore; set => inner.LastScore = value; }
        public double LastScoredT { get => inner.LastScoredT; set => inner.LastScoredT = value; }
        public bool AttemptOpen { get => inner.AttemptOpen; set => inner.AttemptOpen = value; }
        public double CoverageSum { get => inner.CoverageSum; set => inner.CoverageSum = value; }
        public int CoverageCount { get => inner.CoverageCount; set => inner.CoverageCount = value; }
        public CanonicalFrame? LastFrame { get => demoFrame() ?? inner.LastFrame; set => inner.LastFrame = value; }
    }
}
