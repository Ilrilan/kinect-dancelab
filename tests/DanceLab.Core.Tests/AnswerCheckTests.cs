using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Результат проверки ответа модели (T111f8sa5): поля задаются конструктором,
    /// пустая ссылка на причину читается как пустая строка.</summary>
    public class AnswerCheckTests
    {
        [Fact]
        public void Constructor_SetsOkAndReason()
        {
            var check = new AnswerCheck(true, "");

            Assert.True(check.Ok);
            Assert.Equal("", check.Reason);
        }

        [Fact]
        public void NotOk_KeepsReasonText()
        {
            var check = new AnswerCheck(false, "Текст оборван.");

            Assert.False(check.Ok);
            Assert.Equal("Текст оборван.", check.Reason);
        }

        [Fact]
        public void NullReason_BecomesEmptyString()
        {
            Assert.Equal("", new AnswerCheck(false, null!).Reason);
        }
    }
}
