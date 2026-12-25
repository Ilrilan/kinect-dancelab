// Группа «DemoInput» файла AttemptFeatureTests.cs (T111f8sl37): фича читает суррогаты
// регрессий и снимков через узкий контракт IAttemptDemoInput, а не через узел IAttemptHost —
// члены StopPoseDemoFrame/StartGateDemoFrame/StartGateSessionDemo сняты с узла, состояние
// проверок живёт в Regression/ (пишут водители регрессий и снимки через окно).

using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class AttemptFeatureTests
    {
        /// <summary>Факт 1: узел IAttemptHost больше не открывает суррогаты регрессий (члены
        /// сняты), контракт IAttemptDemoInput открывает их только для чтения.</summary>
        [Fact]
        public void DemoInputContract_NodeSurfaceLostDemoMembers()
        {
            Assert.Null(typeof(IAttemptHost).GetProperty("StopPoseDemoFrame"));
            Assert.Null(typeof(IAttemptHost).GetProperty("StartGateDemoFrame"));
            Assert.Null(typeof(IAttemptHost).GetProperty("StartGateSessionDemo"));

            Assert.NotNull(typeof(IAttemptDemoInput).GetProperty("StopPoseDemoFrame"));
            Assert.NotNull(typeof(IAttemptDemoInput).GetProperty("StartGateDemoFrame"));
            var sessionDemo = typeof(IAttemptDemoInput).GetProperty("StartGateSessionDemo");
            Assert.NotNull(sessionDemo);
            Assert.False(sessionDemo!.CanWrite); // контракт только для чтения
        }

        /// <summary>Факт 2: контракт реализован поверх нынешних свойств окна/заглушки — то, что
        /// пишут водители регрессий свойствами, читается через DemoInput без потерь.</summary>
        [Fact]
        public void DemoInputContract_ImplementedOverHostProperties()
        {
            Run((feature, _, host) =>
            {
                var pose = StopPoseDemo.Pose();
                host.StopPoseDemoFrame = pose;
                host.StartGateDemoFrame = EmptyFrame();
                host.StartGateSessionDemo = true;

                Assert.Same(pose, host.DemoInput.StopPoseDemoFrame);
                Assert.Same(host.StartGateDemoFrame, host.DemoInput.StartGateDemoFrame);
                Assert.True(host.DemoInput.StartGateSessionDemo);
            });
        }

        /// <summary>Факт 3: фича читает признак суррогата через контракт (S104, T109zg):
        /// StartGateWanted реагирует на суррогаты сессии и кадра, записанные свойствами окна.</summary>
        [Fact]
        public void DemoInputContract_FeatureReadsSurrogatesViaContract()
        {
            Run((feature, _, host) =>
            {
                Assert.False(feature.StartGateWanted()); // без сессии и суррогатов ожидания нет
                host.StartGateSessionDemo = true;
                Assert.True(feature.StartGateWanted());
                host.StartGateSessionDemo = false;
                host.StartGateDemoFrame = EmptyFrame();
                Assert.True(feature.StartGateWanted()); // кадр-суррогат тоже включает ожидание
            });
        }
    }
}
