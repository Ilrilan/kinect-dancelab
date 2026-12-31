// Regression/E2eWalkChecks.cs — проверочная часть шагомера e2e (T112z-b1-e-c, пункты 3-4):
// общая проверка безусловной кнопки и шаг прямой загрузки записи по состоянию; шаг старта
// после прямой загрузки и признак подмены сцены (T112z-b1-e-f); частичный класс E2eWalk
// (E2eWalk.cs на пределе 200 строк кода).
using System.Collections.Generic;
using System.Windows;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Итог открытия карточки в сегменте игры (T112z-b1-e-f, пункт 3): отказ,
    /// карточка открыта жестом, запись загружена напрямую.</summary>
    internal enum E2eCardPath
    {
        Failed,
        Card,
        Direct,
    }

    /// <summary>Проверочная часть шагомера e2e: безусловная кнопка, прямая загрузка,
    /// старт после прямой загрузки.</summary>
    internal sealed partial class E2eWalk
    {
        /// <summary>Подмена среды сцены выполнялась в этом прогоне (ставит сегмент «сцена»,
        /// E2ePreGameScene.cs:111-117): шаг «среда» сегмента карточки различает «подмена
        /// не снята» и несоответствие режима (T112z-b1-e-f, пункт 1).</summary>
        internal bool SceneSubstituted { get; set; }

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

        /// <summary>Шаг прямой загрузки по состоянию (T112z-b1-e-f, пункт 2): LoadRecord грузит
        /// трек без показа карточки (RecordCardLoader.cs:39; прямой пуск так же, карточку он не
        /// показывает — WindowStartupDirect.cs:19), экран «Record» не требуется. Признак видео
        /// проверяется против ожидания вызывающего по записи — источник тот же, каким пользуется
        /// продукт (track.Video, RecordCardLoader.cs:124), не константа; кнопка «Вдвоём» на пути
        /// прямой загрузки не требуется: её строит только хром показанной карточки
        /// (PreGameChrome.Card.cs:93), поэтому в duo проверка члена режима — SKIP с причиной.
        /// Строка отказа называет каждый ложный член отдельно; отказ различим со сменой экрана
        /// в строке шага: причина задана, фактический экран печатается.</summary>
        internal bool StepDirectLoad(string detail, bool duo, bool expectedVideo)
        {
            window.shell.UpdateLayout();
            var trackOk = window.track != null;
            var videoOk = window.carrierState.VideoOk == expectedVideo;
            var loaded = trackOk && videoOk;
            StepFact(PreGameScreen.Record, "загрузка напрямую", loaded, detail,
                loaded ? null : DirectLoadFailReason(trackOk, videoOk, expectedVideo));
            if (duo)
            {
                // член режима вдвоём прямой загрузкой не выставляется: duo ведёт вход
                // (LoginDuoAnswers.cs:174 ставит ложь, вход ставит истину), LoadRecord его
                // не трогает (RecordCardLoader.cs:39-45) — проверка члена заменена SKIP
                SkipFact(PreGameScreen.Record, "загрузка напрямую",
                    "член «вдвоём» прямой загрузкой не выставляется (duo ведёт вход, LoadRecord его не трогает)");
            }

            return loaded;
        }

        /// <summary>Причина отказа прямой загрузки: каждый ложный член назван отдельно
        /// (T112z-b1-e-f, пункт 2).</summary>
        private string DirectLoadFailReason(bool trackOk, bool videoOk, bool expectedVideo)
        {
            var members = new List<string>();
            if (!trackOk)
            {
                members.Add("трек не загружен");
            }

            if (!videoOk)
            {
                members.Add("признак видео не совпал с записью (видео "
                    + (expectedVideo ? "есть" : "нет") + ", признак "
                    + (window.carrierState.VideoOk ? "выставлен" : "не выставлен") + ")");
            }

            return string.Join("; ", members);
        }

        /// <summary>Шаг старта после прямой загрузки (T112z-b1-e-f, пункт 3): продуктового пути
        /// старта из состояния «трек загружен напрямую, экран Records» нет — строки старта
        /// попытки несёт карточка записи (PlayerFlow.PreGame.Record.cs:74-87), карточку строит
        /// SetRecord (PreGameChrome.Card.cs:58), прямая загрузка её не зовёт
        /// (RecordCardLoader.cs:39-45); на «Записях» строк старта нет
        /// (PlayerFlow.PreGame.Record.cs:51-58), список записей прямая ветка не наполняет
        /// (WindowStartupDirect.cs:16-41). Явный SKIP с причиной: последующие шаги сегмента
        /// недостижимое не ждут.</summary>
        internal void SkipDirectLoadStart(string kind)
        {
            SkipFact(PreGameScreen.Record, kind,
                "пути старта нет: «Старт» несёт карточка записи, прямая загрузка карточку не показывает");
        }
    }
}
