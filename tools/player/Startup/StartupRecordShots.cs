// StartupRecordShots (T111f8st2, вынесен из MainWindow.Startup.cs): ветки лестницы ApplyStartup
// для снимков записей и ракурсов — record, record-card, camera-view*, record-card-duo, views,
// preview-offer, preview-done, record-duo; duo-лестница: game-duo, game-duo-lost, two-views-duo,
// pause-duo, final-duo.
// Тела веток перенесены слово в слово, обращения к членам окна — через window.
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Состояния снимков карточки записи и ракурсов (S145, S146, S106, duel): лестница ApplyStartup.</summary>
    internal static class StartupRecordShots
    {
        internal static async Task<bool> Apply(MainWindow window, string preGameState, RecordEntry? entry)
        {
            if (preGameState == "record" && entry != null)
            {
                window.OpenRecord(entry.Seq); // карточка записи вместе с рядом исполнений связки (T95, раздел 9)
                return true;
            }
            else if (preGameState == "record-card" && entry != null)
            {
                window.OpenRecord(entry.Seq); // карточка записи двумя рядами целей (S145, T109lc)
                return true;
            }
            else if (preGameState == "camera-view" && entry != null)
            {
                window.OpenRecord(entry.Seq); // экран «Ракурс», основной ряд с «Ракурсы ›» (S146, T109lc)
                window.preGame.Show(PreGameScreen.Camera);
                return true;
            }
            else if (preGameState == "camera-view-page2" && entry != null)
            {
                // снимок второй страницы «Ракурса» (S146, T110y2): положения 6-9 и «Ракурсы ›»
                window.OpenRecord(entry.Seq);
                window.preGame.Show(PreGameScreen.Camera);
                window.preGame.TurnPage(1); // листание у края зовёт тот же TurnPage (S149, T110y2)
                return true;
            }
            else if (preGameState == "record-card-duo" && entry != null)
            {
                // снимок карточки записи парного запуска с рядом целей (S145, T110y2):
                // «Один», «Вдвоём» и исполнения; связка с несколькими исполнениями, если есть
                window.StartDuoDemo();
                var combo = window.catalog.FirstOrDefault(e => !e.Full && window.TakesOf(e).Count > 1) ?? entry;
                window.OpenRecord(combo.Seq);
                return true;
            }
            else if (preGameState == "camera-view-second" && entry != null)
            {
                // экран «Ракурс» в ряду второго ракурса (S146, T109zc2): положения второго
                // вида и «Основной ›»; число ракурсов и второй ракурс — из хранилища
                window.OpenRecord(entry.Seq);
                window.preGame.SetViewsState(window.viewsFeature.ViewCount, window.viewsFeature.SecondViewCamera);
                window.preGame.OpenSecondRow();
                window.preGame.Show(PreGameScreen.Camera);
                return true;
            }
            else if (preGameState == "views" && entry != null)
            {
                window.OpenRecord(entry.Seq); // экран «Ракурсы эталона» поверх открытой карточки (S146, T109zc2)
                window.preGame.Show(PreGameScreen.Views);
                return true;
            }
            else if (preGameState == "preview-offer" && entry != null)
            {
                window.OpenRecord(entry.Seq); // карточка под предложением: «‹ Записи» ведёт на неё (S106, T109o2)
                window.preGame.Show(PreGameScreen.PreviewOffer);
                return true;
            }
            else if (preGameState == "preview-done" && entry != null)
            {
                window.OpenRecord(entry.Seq); // карточка под экраном «Показ закончен» (S106, T109o2)
                window.preGame.Show(PreGameScreen.PreviewDone);
                return true;
            }
            else if (preGameState == "record-duo" && entry != null)
            {
                // снимок карточки записи вдвоём (duel, S12, T107c): duo включён, игроки
                // «Аня» и «Гость», на карточке виден переключатель игроков
                window.StartDuoDemo();
                window.OpenRecord(entry.Seq);
                return true;
            }
            else if ((preGameState == "game-duo" || preGameState == "game-duo-lost" || preGameState == "two-views-duo"
                || preGameState == "pause-duo" || preGameState == "final-duo") && entry != null)
            {
                // снимок игрового экрана вдвоём (duel, S12, T107e): duo включён, игроки
                // «Аня» и «Гость»; попытка стартует теми же шагами, что шаг 11 регрессии duo —
                // карточка записи, LoadRecord, ShowPreGame(false), клавиша R; снимок делает
                // ShotIfRequested через --shot-after. two-views-duo (S131, T109zb): то же с
                // панелью второго вида в средней колонке — число ракурсов задаётся до загрузки
                // записи, чтобы источник второго вида выбрался в LoadRecord.
                // pause-duo и final-duo (T112z-e2): та же лестница — duo-игра идёт к паузе и
                // итогам, как в game-duo; паузу и итог ставит ApplyGameStateForShot перед снимком
                // (Shots/GameScreenShots.cs), раскладку двух колонок ведёт DuoAttemptOn
                if (preGameState == "two-views-duo")
                {
                    window.SetViewCount(2);
                }

                window.StartDuoDemo();
                window.OpenRecord(entry.Seq);
                window.LoadRecord(entry.Seq);
                window.ShowPreGame(false);
                var mediaReady = await MainWindow.WaitFor(() => window.carrierState.MediaOk, TimeSpan.FromSeconds(15));
                window.SendKey(Key.R);
                if (preGameState == "game-duo-lost")
                {
                    // вариант с подсказкой (duel, S8, раздел 5, T107f): через секунду игры
                    // правое демонстрационное тело убирается; снимок через --shot-after 4 —
                    // к нему место правого пустует дольше трёх секунд, подсказка «игрока не
                    // видно» видна, процент правого замирает
                    await Task.Delay(1000);
                    window.SetDuoDemoRightBody(null);
                }
                return true;
            }

            return false;
        }
    }
}
