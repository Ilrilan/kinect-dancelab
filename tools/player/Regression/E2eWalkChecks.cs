// Regression/E2eWalkChecks.cs — проверочная часть шагомера e2e (T112z-b1-e-c, пункты 3-4):
// общая проверка безусловной кнопки и шаг прямой загрузки записи по состоянию; частичный
// класс E2eWalk (E2eWalk.cs на пределе 200 строк кода).
using System.Windows;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Проверочная часть шагомера e2e: безусловная кнопка и прямая загрузка.</summary>
    internal sealed partial class E2eWalk
    {
        /// <summary>Общая проверка кнопки, безусловной на своём экране (T112z-b1-e-c, пункт 4;
        /// замечание 4 review-t112zb1eb): отсутствие кнопки там, где она безусловна («Танцевать»
        /// на «Меню», PreGameChrome.Menu.cs:51), это FAIL с именем кнопки и экраном, тихого
        /// возврата и SKIP нет. Кнопка есть — возвращается без строки шага.</summary>
        internal FrameworkElement? RequireButton(string text, PreGameScreen screen, string detail)
        {
            var button = Button(text);
            if (button == null)
            {
                StepFact(screen, "жест", false, detail, "кнопки «" + text + "» нет на экране " + screen);
            }

            return button;
        }

        /// <summary>Шаг прямой загрузки по состоянию (T112z-b1-e-c, пункт 3): LoadRecord грузит
        /// трек без показа карточки (RecordCardLoader.cs:39; прямой пуск так же, карточку он не
        /// показывает — WindowStartupDirect.cs:19-24), экран «Record» не требуется. Загрузка
        /// проверяется состоянием: трек загружен, у записи без видео признак видео не выставлен;
        /// вдвоём добавлена кнопка «Вдвоём» карточки. Отказ по состоянию различим со сменой
        /// экрана в строке шага: причина задана, фактический экран печатается.</summary>
        internal bool StepDirectLoad(string detail, bool duo)
        {
            window.shell.UpdateLayout();
            var loaded = window.track != null && !window.carrierState.VideoOk
                && (!duo || window.preGame.PlayersTwoButton != null);
            StepFact(PreGameScreen.Record, "загрузка напрямую", loaded, detail,
                loaded ? null : duo
                    ? "трек не загружен, признак видео выставлен или «Вдвоём» нет"
                    : "трек не загружен или признак видео выставлен");
            return loaded;
        }
    }
}
