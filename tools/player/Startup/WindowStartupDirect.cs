// Startup/WindowStartupDirect.cs — прямая ветвь применения настроек старта (T111f7f): вынесена
// из WindowStartup.Apply слово в слово. Игровое оформление или игра, загрузка записи,
// сенсор или статус, регрессии media, ui, stress, music, тур ракурсов, полный экран и снимок.
using System.Threading.Tasks;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>
    /// Прямая ветвь старта (T111f7f): запись грузится сразу, без каталога записей
    /// и снимков состояний.
    /// </summary>
    internal static class WindowStartupDirect
    {
        /// <summary>Прямая ветвь: оформление, загрузка записи, сенсор, регрессии, тур, полный экран, снимок.</summary>
        internal static async Task RunAsync(MainWindow window)
        {
            if (window.opts.Ui == "game") { window.SetUiMode(UiMode.Game); } // игровое оформление, ступень Play: запись грузится сразу (S57)
            window.LoadRecord(window.opts.Seq);

            if (window.opts.GameState == "stop-pose")
            {
                // снимок позы остановки (S101, T109le): синтетический кадр подан с самого
                // старта окна — удержание идёт, пока играет носитель, и пауза с меню придёт
                // через HoldSec; снимок с --shot-after ~3.5 ловит последние секунды удержания
                window.stopPoseDemoFrame = StopPoseDemo.Pose();
            }

            if (!window.opts.NoSensor)
            {
                window.wantRunning = true;
                await window.StartAsync();
            }
            else if (window.carrierState.VideoOk)
            {
                window.SetStatus(window.mode == AppMode.Scene
                        ? "Сцена сенсора: сенсор не запущен, «Старт сенсора» его запускает."
                        : "Идёт игра: " + window.opts.Seq + ", без сенсора (--no-sensor). Space: пауза/плей, R: рестарт.");
            }

            // регрессионный сценарий (T23, S57): закрытие окна в конце сценария,
            // поэтому раньше --shot (одновременно их не задают)
            if (window.opts.Regress == "media")
            {
                await window.RunMediaRegression();
            }
            else if (window.opts.Regress == "ui")
            {
                await window.RunUiRegression();
            }
            else if (window.opts.Regress == "stress")
            {
                await window.RunStressRegression(); // сегменты-стрессы открытий носителя (T112y-a)
            }
            else if (window.opts.Regress == "e2e")
            {
                await window.RunE2eRegression(); // сквозной путь жестами и голосом, часть до игры (T112z-b1)
            }
            else if (window.opts.Regress == "music")
            {
                await window.RunMusicRegression();
            }

            // тур ракурсов (S34): вместо --shot, окно закрывается в конце тура
            if (window.opts.Tour != null)
            {
                await window.shotDrivers.Tour.RunTourAsync();
                return;
            }

            if (window.opts.FullScreen)
            {
                window.ApplyFullScreen(true); // --fullscreen (specs/player/fullscreen.md, S3): полный экран и со снимком
            }

            await window.shotDrivers.Screen.ShotIfRequested();
        }
    }
}
