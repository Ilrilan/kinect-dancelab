// T111f12f: прямой вызов реального узла таблицы голосовой скорости: MainWindow реализует
// IRecordFlowNode.SetSpeed (MainWindow.Flow.Record.cs) и передаёт значение в фичу карточки
// записи (RecordCardSpeed.SetSpeed, T111f12b). Прежние проверки голосовой скорости звали
// только заглушку FlowPreGameActionsStubNode, путь окна оставался без факта. Окно создаётся
// без показа, как в MainWindowStartValuesTests.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class RecordFlowNodeSetSpeedTests
    {
        [Fact]
        public void RecordFlowNode_SetSpeed_ReachesRecordCardSpeed()
        {
            StaRunner.Run(() =>
            {
                var window = new MainWindow(new Options());
                ((IRecordFlowNode)window).SetSpeed(1.5); // реальный узел окна, не заглушка
                Assert.Equal(1.5, window.speedFactor);
                Assert.Equal("x1.5", window.debugPanel.SpeedValue.Text); // показ ShowSpeed поверхности окна
            });
        }
    }
}
