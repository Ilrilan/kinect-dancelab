// StartupPlan (T111f8st1, вынесен из MainWindow.Startup.cs): чистый план старта окна
// по аргументам, без окна: путь сцены, состояние снимка до игры, прямой старт игры,
// демонстрационная история. Дробление длинного файла (T111f8, правило размеров).
using System;
using System.IO;

namespace DanceLab.Player
{
    /// <summary>План старта окна по аргументам: сцена, preGameState, playDirectly, demoHistory.</summary>
    internal sealed class StartupPlan
    {
        private StartupPlan(string scenePath, string? preGameState, bool playDirectly, bool demoHistoryWanted)
        {
            ScenePath = scenePath;
            PreGameState = preGameState;
            PlayDirectly = playDirectly;
            DemoHistoryWanted = demoHistoryWanted;
        }

        internal string ScenePath { get; }
        internal string? PreGameState { get; }
        internal bool PlayDirectly { get; }
        internal bool DemoHistoryWanted { get; }

        internal static StartupPlan From(Options opts, string repoRoot)
        {
            // сцена комнаты (specs/player/scene.md, S110, окно T109u): загружается при старте;
            // в регрессиях и на снимках файл демо-сцены data/preview/scene-demo.json, настоящий
            // data/scene/scene.json не читается; файла нет — пустое состояние (демо-подмена в отладке)
            var scenePath = opts.Regress != null || opts.GameState != null
                ? Path.Combine(repoRoot, "data", "preview", "scene-demo.json")
                : Path.Combine(repoRoot, "data", "scene", "scene.json");
            // экраны до трека (specs/player/pre-game.md, S66, S69, T70, T71, T72a): в игре без аргументов
            // снимков, регрессий (кроме pregame, catalog и duo) и туров окно стартует на ступени PreGame без записи;
            // перечень состояний снимков до игры — единый с Program.cs: Options.PreGameShotStates (T110y3g)
            var preGameState = opts.GameState != null
                && Array.IndexOf(Options.PreGameShotStates, opts.GameState) >= 0
                ? opts.GameState
                : null;
            var playDirectly = opts.Tour != null
                || (opts.Regress != null && opts.Regress != "pregame" && opts.Regress != "catalog" && opts.Regress != "duo"
                    && opts.Regress != "capture") // регрессия capture (T111c) идёт полным путём игры: ритуал, узнавание, настройка сцены
                || (opts.GameState != null && preGameState == null);
            // демонстрационная история снимков (history, раздел 7, T103d2a): вместо файла
            // истории — DemoHistory.Build(); в снимках модель советов не запускается (T103d2b)
            var demoHistoryWanted = preGameState == "history" || preGameState == "history-page2" || preGameState == "next-up"
                || preGameState == "game-duo" || preGameState == "game-duo-lost"
                || preGameState == "two-views-duo" || preGameState == "pause-duo" || preGameState == "final-duo"
                || preGameState == "preview-offer" || preGameState == "preview-done"; // снимки показа: демо-история, файлы не читаются (T109o2)
            return new StartupPlan(scenePath, preGameState, playDirectly, demoHistoryWanted);
        }
    }
}
