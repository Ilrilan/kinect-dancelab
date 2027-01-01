using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Корень игры через потребителя LoginFeature (ревью T112s-c8, замечание 1):
    /// вход в игру показывает корень, уход из игры скрывает, через операцию вида ShowGameRoot.
    /// Факт записывается до NRE от Root безоконной заглушки, поэтому ShowPreGame идёт
    /// через Record.Exception; тест падает, если операция не вызывается или получает
    /// не тот признак.</summary>
    public partial class LoginFeatureTests
    {
        [Fact]
        public void ShowPreGame_GameRootHiddenPreGame_ShownInPlay()
        {
            var (feature, view, host) = Make();

            Record.Exception(() => feature.ShowPreGame(true));

            Assert.Equal(new[] { false }, view.GameRootCalls); // уход из игры: корень скрыт

            Record.Exception(() => feature.ShowPreGame(false));

            Assert.Equal(new[] { false, true }, view.GameRootCalls); // вход в игру: корень показан
        }
    }
}
