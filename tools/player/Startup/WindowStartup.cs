// Startup/WindowStartup.cs — применение аргументов запуска окна (T111f8st4): тело ApplyStartup()
// из MainWindow.Startup.cs перенесено слово в слово; в окне остаётся переходник одной строкой.
// Члены окна читаются через параметр window, статические члены окна — через MainWindow.
// Ветви Apply вынесены в WindowStartupGame и WindowStartupDirect (T111f7f).
using System.Globalization;
using System.Threading.Tasks;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>
    /// Применение аргументов запуска (T111f8st4): план старта, сцена, затем игровая ветвь
    /// (WindowStartupGame) или прямая (WindowStartupDirect) (T111f7f).
    /// </summary>
    internal static class WindowStartup
    {
        /// <summary>Пуск: эталон, видео, сенсор (--no-sensor пропускает), затем снимок --shot.</summary>
        internal static async Task Apply(MainWindow window)
        {
            // план старта (T111f8st1): путь сцены, состояние снимка до игры, прямой старт,
            // демонстрационная история; сцена пишется в тот же файл после ритуала и быстрой
            // проверки (T109s), файла нет — пустое состояние (демо-подмена в отладке)
            var plan = StartupPlan.From(window.opts, MainWindow.RepoRoot());
            window.settingsState.ScenePath = plan.ScenePath;
            var sceneAtStart = SceneStore.Load(window.settingsState.ScenePath);
            window.scene = sceneAtStart.Current;
            window.journal?.Note("event", "сцена при старте: " + (window.scene.Screen != null ? "экран есть" : "экрана нет")
                + ", версий " + (sceneAtStart.Versions.Count + 1).ToString(CultureInfo.InvariantCulture)); // сцена при старте (T110ad2)
            window.preGame.SetScene(window.scene); // таблица «Параметров сцены» строится по сцене запуска (S117, T109t1)

            var playDirectly = plan.PlayDirectly;
            if ((window.opts.Ui == "game" || window.opts.Regress == "capture") && !playDirectly)
            {
                // игровая ветвь (T111f7f): каталог, экран старта, снимки состояний, регрессии, сенсор, снимок
                await WindowStartupGame.RunAsync(window, plan);
                return;
            }

            // прямая ветвь (T111f7f): игровое оформление или проба, запись сразу, регрессии, тур, снимок
            await WindowStartupDirect.RunAsync(window);
        }
    }
}
