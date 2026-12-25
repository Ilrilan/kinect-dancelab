// T111f8pr5: ленивая сборка шести экранов профилей вынесена в ProfileScreens (правило
// размеров файлов). Факты о единственности: повторное обращение к экранам списков и к
// «Меркам», редактору и экрану «Удалить» даёт те же объекты. Окно не создаётся, поток
// STA (StaRunner), как в FlowProfilesButtonsTests.

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Сборка экранов профилей (T111f8pr5): единственность ленивых экземпляров.</summary>
    public class ProfileScreensTests
    {
        /// <summary>(а) Экраны списков («Кто играет», «История», «Что потренировать»):
        /// повторное обращение даёт те же объекты.</summary>
        [Fact]
        public void ListScreens_AreBuiltOnce()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var screens = new ProfileScreens(chrome);
                Assert.Same(screens.ProfilesList, screens.ProfilesList);
                Assert.Same(screens.HistoryList, screens.HistoryList);
                Assert.Same(screens.NextUpList, screens.NextUpList);
            });
        }

        /// <summary>(б) «Мерки», вид редактора и экран «Удалить»: повторное обращение
        /// даёт те же объекты.</summary>
        [Fact]
        public void MeasuresEditorAndDelete_AreBuiltOnce()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var screens = new ProfileScreens(chrome);
                Assert.Same(screens.Measures, screens.Measures);
                Assert.Same(screens.Editor, screens.Editor);
                Assert.Same(screens.Delete, screens.Delete);
            });
        }
    }
}
