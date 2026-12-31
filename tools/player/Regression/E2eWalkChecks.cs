// Regression/E2eWalkChecks.cs — проверочная часть шагомера e2e (T112z-b1-e-c, пункты 3-4):
// общая проверка безусловной кнопки и шаг прямой загрузки записи по состоянию; SKIP шагов
// части «игра» на прямом пути (T112z-b1-e-g, пункт 4-г) и признак подмены сцены
// (T112z-b1-e-f). Частичный класс E2eWalk (E2eWalk.cs на пределе 200 строк кода).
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
    /// SKIP шагов части «игра» на прямом пути.</summary>
    internal sealed partial class E2eWalk
    {
        /// <summary>Подмена среды сцены выполнялась в этом прогоне и не снята (ставит
        /// сегмент «сцена», E2ePreGameScene.cs:111-117, снимает RestoreScene там же):
        /// шаг «среда» сегмента карточки печатает «подмена не снята» только когда подмена
        /// осталась (T112z-b1-e-g, пункт 4-б).</summary>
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

        /// <summary>Прямой путь (T112z-b1-e-g, пункт 4-г): продуктового пути старта нет —
        /// «Старт» несёт карточка записи (PlayerFlow.PreGame.Record.cs:74-87), карточку строит
        /// SetRecord (PreGameChrome.Card.cs:58), прямая загрузка её не зовёт
        /// (RecordCardLoader.cs:39-45); на «Записях» строк старта нет
        /// (PlayerFlow.PreGame.Record.cs:51-58). Каждый шаг части «игра», который после
        /// прямой загрузки не выполняется, печатает свою строку SKIP с общей причиной и
        /// именем шага — не одна строка на сегмент (замечание 4 review-t112zb1ef).
        /// wholePart: фаза старта пропущена со всеми последующими (E2eGame.cs, E2eGameDuo.cs);
        /// иначе (E2eGamePreview.cs, пункт 4-а) — только шаги фазы показа.</summary>
        internal void SkipDirectLoadSteps(bool duo, bool wholePart)
        {
            var reason = "пути старта нет: «Старт» несёт карточка записи, прямая загрузка карточку не показывает";
            foreach (var step in DirectLoadSteps(duo, wholePart))
            {
                SkipGame(step.State, step.Kind, reason + ", шаг «" + step.Label + "»");
            }
        }

        /// <summary>Шаги части «игра» по порядку их фаз: соло (E2eGame.cs:111-139,
        /// E2eGamePause.cs:29-89, E2eGamePreview.cs:84-208) и вдвоём (E2eGameDuo.cs:109-130,
        /// E2eGameDuoGame.cs, E2eGameDuoPause.cs:37-95). Имена состояний — как их печатают
        /// сами шаги фаз.</summary>
        private static (string State, string Kind, string Label)[] DirectLoadSteps(bool duo, bool wholePart)
        {
            var tail = new (string, string, string)[]
            {
                ("PreviewOffer", "голос", "«старт» открывает предложение показа"),
                ("preview", "жест", "«Посмотреть» включает показ"),
                ("preview", "запись", "показ доигрывает до конца записи"),
                ("final", "запись", "запись доигрывает до итогов"),
                ("Menu", "голос", "«к трекам» с итогов"),
            };
            if (duo)
            {
                return new (string, string, string)[]
                {
                    ("start-gate", "голос", "«старт» карточки: ожидание начальной позы двоих"),
                    ("countdown", "отсчёт", "начальная поза двоих удержана, отсчёт попытки"),
                    ("play", "отсчёт", "танец вдвоём идёт"),
                    ("game-duo", "отсчёт", "раскладка тремя зонами с именами игроков"),
                    ("game-duo-lost", "жест", "потеря правого игрока: подсказка и замерший процент"),
                    ("stop-pose", "жест", "поза остановки: пауза с меню и откатом"),
                    ("two-views-duo", "голос", "«два ракурса» на паузе"),
                    ("pause-menu", "голос", "«один ракурс» на паузе"),
                    ("play", "голос", "«продолжить» с откатом"),
                    ("final", "запись", "запись доигрывает до итогов вдвоём"),
                    ("Menu", "голос", "«к трекам» с итогов вдвоём"),
                };
            }

            if (!wholePart)
            {
                return tail;
            }

            var steps = new (string, string, string)[]
            {
                ("start-gate", "жест", "«Старт» карточки: ожидание начальной позы"),
                ("countdown", "отсчёт", "начальная поза удержана, отсчёт попытки"),
                ("play", "отсчёт", "отсчёт кончился, танец идёт"),
                ("stop-pose", "жест", "поза остановки: пауза с меню и откатом"),
                ("camera", "жест", "«Ракурс» меню паузы"),
                ("pause-menu", "голос", "«ракурс пять» закрывает экран положений"),
                ("two-views", "голос", "«два ракурса» на паузе"),
                ("pause-menu", "голос", "«один ракурс» на паузе"),
                ("play", "голос", "«продолжить» с откатом"),
                ("play", "голос", "«сначала» перезапускает попытку"),
                ("play", "голос", "«медленнее»"),
                ("play", "голос", "«быстрее»"),
                ("play", "голос", "«обычная скорость»"),
            };
            var all = new (string, string, string)[steps.Length + tail.Length];
            steps.CopyTo(all, 0);
            tail.CopyTo(all, steps.Length);
            return all;
        }
    }
}
