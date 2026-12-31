// Экранные состояния снимков игры: единый перечень T110y3g и валидация --game-state.
// Вынесено из tools/player/Options.cs слово в слово (T111f8sg6, шаг дробления
// Options.cs); Options.PreGameShotStates остался алиасом для MainWindow.Startup.cs.
using System;

namespace DanceLab.Player
{
    /// <summary>Единый перечень состояний снимков (T110y3g): перечни PreGame и InGame и
    /// валидация значения --game-state по их объединению.</summary>
    internal static class ShotStates
    {
        /// <summary>Экранные состояния снимков до игры (единый перечень T110y3g): MainWindow
        /// показывает их на ступени PreGame, ParseArgs валидирует --game-state по объединению
        /// с InGameShotStates — списки Program.cs и MainWindow.cs не расходятся (S57, S64/T68,
        /// S67/T71, S147/T109ld, S119/T109t1, S119/T109t2, T110y3b, T110y3a, T110y3g).</summary>
        internal static readonly string[] PreGameShotStates =
        {
            "login", "login-count", "login-known", "login-new", "login-timeout", "login-timeout-new",
            "login-suggest", // вопрос «Это вы?» после ритуала (S121, T110b)
            "ritual-timeout", "scene-check", "scene-check-empty", "login-remeasure",
            "library", "library-advanced", "library-full", "library-full-last", // прежняя «Библиотека»
            "main-menu", "styles", "styles-page4", "styles-edge", "gesture-point",
            "records", "records-page2", "record", "record-card", "record-card-duo",
            "camera-view", "camera-view-second", "camera-view-page2", "views", // «Ракурсы эталона» (S146)
            "profiles", "profile", "profile-edit", "profile-colours", "profile-delete",
            "history", "history-page2", "next-up",
            "measures", // «Мерки» демо-профиля (T110y3g)
            "scene-params", "scene-params-empty", "scene-setup", "scene-setup-place", "scene-setup-low", "scene-setup-done", "scene-3d",
            "settings", // экран настроек (specs/player/settings.md, S7, T110ae3)
            "voice-heard", "record-duo", "login-duo", "login-duo-confirm", "login-duo-result",
            "game-duo", "game-duo-lost", "two-views-duo", "pause-duo", "final-duo",
            "tutorial-point", "tutorial-nod", "tutorial-sidearm", "tutorial-foot", "tutorial-hold", "tutorial-shake", "tutorial-stop",
            "settings-methods", // страница «Способы подтверждения» настроек (S156, S157, T157)
            "preview-offer", "preview-done",
        };

        /// <summary>Игровые состояния снимков (единый перечень T110y3g): валидация --game-state
        /// вместе с PreGameShotStates; окно сразу в игру, ступень PreGame не показывается.</summary>
        internal static readonly string[] InGameShotStates =
        {
            "play", "pause", "pause-menu", "countdown", "final", "camera",
            "camera-view-pause", "stop-pose", "two-views", "two-views-no-video",
            "gesture-pause", "start-gate", "preview",
        };

        // --game-state play|pause|countdown|final|camera (S57), main-menu|styles|records
        // (specs/player/layout-gesture.md, контракт, T109lb), record-card|camera-view
        // (specs/player/layout-gesture.md, S145-S146, T109lc: карточка записи и «Ракурс»),
        // camera-view-second — ряд второго ракурса «Ракурса», views — экран «Ракурсы эталона»
        // (reference-views S146, T109zc2),
        // profiles|profile|profile-edit|profile-colours|profile-delete|history|next-up
        // (specs/player/layout-gesture.md, S147, T109ld: экраны профилей), measures —
        // «Мерки» демо-профиля (T110y3g),
        // scene-params|scene-params-empty (specs/player/scene.md, S119, T109t1:
        // параметры сцены с известной сценой или «Сцена не настроена»),
        // scene-setup|scene-3d (specs/player/scene.md, S119, T109t2: шаг полной
        // настройки с подсвеченным углом и аксонометрия комнаты), scene-setup-place
        // (S128, T110af3b: шаг места «Сместитесь на шаг влево», «Осталось 40 см»),
        // scene-setup-low
        // (S113, T110y3b: шаг «Точность низка» после четырёх проходов со смещением),
        // scene-setup-done (S126, T110ac: шаг итога «Сцена настроена» с кнопкой «Готов»),
        // library* — записи стиля
        // (прежняя «Библиотека» разделена на «Стиль» и «Записи», S143-S144) или record (S64, S65/T68/T69),
        // library-advanced -- записи с открытой вкладкой «Продвинутые»,
        // library-full|library-full-last -- записи с открытой вкладкой «Полные»,
        // у last открыта последняя страница листания (catalog S12, T98),
        // login (S58, T72a), login-count|login-known|login-new (S71, T72b),
        // login-timeout|login-timeout-new (S63, S71), ritual-timeout (scene S111, T109s:
        // таймаут с подсказкой и автоперезапуском, кнопки «Повторить» нет), scene-check
        // (scene S119, T109s: быстрая проверка, точка на экране), login-remeasure (S67),
        // login-duo|record-duo (duel S12, T107c), login-duo-result (duel раздел 5, T107c2),
        // game-duo — игровой экран вдвоём (duel S12, T107e), game-duo-lost — то же с убранным
        // правым демонстрационным телом, подсказка «игрока не видно» (duel S8, T107f),
        // pause-duo|final-duo — пауза и итог вдвоём: duo-игра идёт с лестницы, как в game-duo,
        // паузу и итог ставит ApplyGameStateForShot к снимку (T112z-e2),
        // two-views — игра с двумя ракурсами эталона и пауза, two-views-duo — то же вдвоём,
        // two-views-no-video — два ракурса у записи без видео (reference-views S131-S133, T109zb),
        // start-gate — ожидание начальной позы с подсказкой (dance-flow S104-S105, T109n),
        // preview-offer|preview|preview-done — предложение показа, режим показа и «Показ
        // закончен» (dance-flow S106, T109o2),
        // gesture-point|gesture-pause (gesture-menu S83, T76, T77): состояние
        // игрового экрана или экранов до трека на снимке --shot; перечень значений —
        // единый, Options.PreGameShotStates и Options.InGameShotStates (T110y3g);
        // неизвестное значение — ошибка ParseError: раньше молча игнорировалось и окно
        // открывалось обычным запуском с рабочим файлом профилей владельца

        /// <summary>Валидация значения --game-state (S57, T110y3g): неизвестное значение —
        /// ParseError, допустимое — GameState.</summary>
        internal static void Apply(Options o, string gameState)
        {
            if (Array.IndexOf(PreGameShotStates, gameState) < 0
                && Array.IndexOf(InGameShotStates, gameState) < 0)
            {
                o.ParseError = "неизвестное состояние снимка " + gameState + "; допустимые: "
                    + string.Join(", ", PreGameShotStates)
                    + ", " + string.Join(", ", InGameShotStates);
            }
            else
            {
                o.GameState = gameState;
            }
        }
    }
}
