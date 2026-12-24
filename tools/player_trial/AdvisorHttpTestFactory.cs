// T111f8sd1: фабрика тестового транспорта для DanceLab.View.Tests: тестовый проект не
// ссылается на System.Net.Http (менять csproj бриф запрещает), поэтому инстанцирование
// AdvisorHttpStubHandler (его база HttpMessageHandler) и вызов ctor AdvisorHttp с
// HttpMessageHandler происходят здесь, внутри player_trial. Сигнатура фабрики упоминает
// только типы PlayerTrial и базовые типы, чтобы тесты собирались без ссылки. В
// продакшн-коде не используется.

using System;

namespace PlayerTrial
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
