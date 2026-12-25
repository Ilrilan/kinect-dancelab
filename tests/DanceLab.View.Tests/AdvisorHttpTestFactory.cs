// T111f8sd1: фабрика тестового транспорта для DanceLab.View.Tests. Живёт в
// tests/DanceLab.View.Tests рядом с тестами: ссылка System.Net.Http в тестовом
// проекте есть (задача T111f8sg1), поэтому инстанцирование AdvisorHttpStubHandler
// (его база HttpMessageHandler) и вызов ctor AdvisorHttp с HttpMessageHandler
// происходят здесь. Сигнатура фабрики упоминает только типы DanceLab.Player и базовые
// типы. В продакшн-коде не используется.

using System;

namespace DanceLab.Player
{
    /// <summary>Создаёт AdvisorHttp на подменном транспорте для безоконных тестов:
    /// healthCode — код ответа на GET /health, postBody — тело ответа на POST,
    /// failOnSend — бросать исключение при отправке, onPostBody — колбэк с телом запроса.</summary>
    internal static class AdvisorHttpTestFactory
    {
        internal static AdvisorHttp Create(int healthCode, string postBody, bool failOnSend, Action<string> debugLog, Action<string>? onPostBody = null)
        {
            return new AdvisorHttpStubHandler(healthCode, postBody, failOnSend, onPostBody).CreateHttp(debugLog);
        }
    }
}
