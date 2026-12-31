// Regression/E2ePreGameDuoAsk.cs — блок «Играем вдвоём?» набора e2e (T112z-b1-b, бриф
// пункт 9): вопрос на одиночном входе вызывается подменой числа людей демо-сенсора
// (LoginDemoPeople, как в DuoLoginConfirmRegression.cs:43-45); имитация сенсора разрешена
// решением ведущего только здесь. Вызов вопроса печатается SKIP «демо-сенсор: два человека»,
// ответы — голос «нет» на пути соло и жест «Да, вдвоём» на пути вдвоём — несут ту же пометку
// в строке шага; вопрос не показан — отказ (кандидат в дефекты, не обходится).
using System;
using System.Threading.Tasks;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Блок «Играем вдвоём?» набора e2e: подмена числа людей демо-сенсора вызывает
    /// вопрос, ответ голосом или жестом; строки шагов блока несут пометку
    /// «демо-сенсор: два человека».</summary>
    internal sealed class E2ePreGameDuoAsk
    {
        /// <summary>Пометка шагов блока: подмена числа людей это имитация сенсора
        /// (бриф T112z-b1-b, пункт 9).</summary>
        private const string Note = "демо-сенсор: два человека";

        private readonly MainWindow window;
        private readonly E2eWalk walk;

        public E2ePreGameDuoAsk(MainWindow window, E2eWalk walk)
        {
            this.window = window;
            this.walk = walk;
        }

        /// <summary>Вызов вопроса и ответ на него: answerDuo=true — жест «Да, вдвоём» (путь
        /// вдвоём), false — голос «нет» (путь соло, возврат к одиночному входу). Возвращает,
        /// показан ли вопрос и принят ли ответ. Вопрос не показан, ответ не подаётся
        /// (замечание 2 review-t112zb1b), строка отказа уже напечатана.</summary>
        internal async Task<bool> Run(bool answerDuo)
        {
            window.windowLoginState.LoginDemoPeople = 2; // зацепка проверок: двое в кадре (T110z1)
            var shown = AwaitOfferByTicks();
            if (!shown)
            {
                walk.StepFact(PreGameScreen.Login, "жест", false, "вопрос «Играем вдвоём?»",
                    "вопрос не показан за 5 с", Note);
                window.windowLoginState.LoginDemoPeople = -1; // зацепка снята: счёт ведут демо-позы (T107c2)
                return false;
            }

            walk.SkipFact(PreGameScreen.Login, "жест", Note); // вызов — имитация сенсора, не утверждение
            var answered = answerDuo
                ? await AnswerYes()
                : await walk.Voice("нет", PreGameScreen.Login, "«нет» закрывает вопрос, вход остаётся одиночным",
                    () => !window.preGame.LoginDuoConfirmOffer && !window.preGame.LoginDuoMode, Note);
            window.windowLoginState.LoginDemoPeople = -1; // зацепка снята: счёт ведут демо-позы (T107c2)
            return answered;
        }

        /// <summary>Жест «да»: наведение и кивок по кнопке «Да, вдвоём» вопроса (цель
        /// Duo.Confirm) — вход вдвоём начат, вопрос скрыт. Кнопки нет: строка отказа
        /// «кнопки нет», как в GesturePressButton (замечание 2 review-t112zb1b).</summary>
        private async Task<bool> AnswerYes()
        {
            var yes = window.preGame.LoginDuoConfirmButton;
            if (yes == null)
            {
                walk.StepFact(PreGameScreen.Login, "жест", false, "«Да, вдвоём» на вопросе",
                    "кнопки «Да, вдвоём» нет", Note);
                return false;
            }

            return await walk.GesturePress(yes, PreGameScreen.Login, "«Да, вдвоём» на вопросе",
                () => window.preGame.LoginDuoMode && !window.preGame.LoginDuoConfirmOffer, Note);
        }

        /// <summary>Вопрос ждут тиками окна с шагом 0,04 с (образец
        /// DuoLoginConfirmRegression.DuoTick), предел 5 с.</summary>
        private bool AwaitOfferByTicks()
        {
            for (var i = 0; i < 125 && !window.preGame.LoginDuoConfirmOffer; i++)
            {
                window.ritualState.RitualLastTickUtc = DateTime.UtcNow.AddMilliseconds(-40.0);
                window.UpdateRitual();
            }

            return window.preGame.LoginDuoConfirmOffer;
        }
    }
}
