using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Работа с текстом модели (specs/player/trial-history.md, раздел 5, S9, S11): системный
    /// образец, названия вариантов, пользовательский образец на фикстуре (буквальный текст),
    /// проверка ответа на годных и негодных случаях, шаблонная фраза.
    /// </summary>
    public partial class AdvisorPromptsTests
    {
        [Fact]
        public void SystemPrompt_IsVerbatim()
        {
            Assert.Equal("Ты — наставник танцевальной игры DanceLab. Пиши по-русски ровно два-три предложения. " +
                "Советуй только варианты из списка игрока, называй их так, как в списке. " +
                "Используй только сведения из сообщения: не придумывай числа, названия и факты. " +
                "Без обещаний и оценок личности. Дружелюбно и коротко.", AdvisorPrompts.SystemPrompt);
        }
    }
}
