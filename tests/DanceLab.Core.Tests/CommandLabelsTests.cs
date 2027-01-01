using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Метки команд одним местом (T112s-c4): три константы держат строки в букву
    /// прежних литералов видов; значения не менялись.</summary>
    public class CommandLabelsTests
    {
        [Fact]
        public void Start_IsAttemptLabel()
        {
            Assert.Equal("Старт", CommandLabels.Start);
        }

        [Fact]
        public void Dance_IsDanceLabel()
        {
            Assert.Equal("Танцевать", CommandLabels.Dance);
        }

        [Fact]
        public void Cancel_IsCancelLabel()
        {
            Assert.Equal("Отмена", CommandLabels.Cancel);
        }
    }
}
