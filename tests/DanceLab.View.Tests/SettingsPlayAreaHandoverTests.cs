// SettingsPlayAreaHandoverTests.cs — передача площадки окна фиче настроек (T112s-c8a, ревью):
// до передачи поверхности ApplyPlayArea не обрабатывает событие размера, после передачи —
// зовёт SetPlayAreaSize с прежними числами. Класс по-настоящему безоконный: VoiceController
// и элементы WPF не создаются — заглушки из SettingsFeatureTests.Helpers.cs; факт перенесён
// сюда из SettingsFeatureTests.MethodToggles.cs, чей класс в конструкторе создаёт
// VoiceController с диспетчером WPF (дополнение ревью T112s-c8a).
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Площадка передаётся фиче после создания (T112s-c8a, ревью): до передачи
    /// событие размера не обрабатывается — нет ни падения, ни вызовов; после передачи
    /// ApplyPlayArea зовёт SetPlayAreaSize с прежними числами.</summary>
    public class SettingsPlayAreaHandoverTests
    {
        [Fact]
        public void ApplyPlayArea_BeforeHandover_NoCalls_AfterHandover_WritesSize()
        {
            var host = new StubSettingsHost();
            var view = new StubSettingsView();
            var card = new StubSettingsCard();
            var feature = new SettingsFeature(host, view, () => card); // площадка приходит методом UsePlayAreaView (T112s-c8a)

            feature.ApplyPlayArea(); // поверхность ещё не передана: ни падения, ни вызовов

            var playArea = new StubPlayAreaView { PlayAreaHostWidthValue = 1600, PlayAreaHostHeightValue = 900 };
            feature.UsePlayAreaView(playArea);
            feature.ApplyPlayArea();

            Assert.Single(playArea.SetPlayAreaSizeCalls); // операция вида задана из фичи
            Assert.Equal((1600.0, 900.0, 0.0, 0.0, 0.0, 0.0), playArea.SetPlayAreaSizeCalls[0]);
        }
    }
}
