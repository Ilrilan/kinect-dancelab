// Regression/E2eGameDuoGame.cs: часть «игра» набора e2e вдвоём, фазы игры и потери игрока
// (T112z-b2-b): раскладка тремя зонами с именами (game-duo, DuoPlayStartRegression.cs:123-127)
// и подсказка «игрока не видно» с замершим процентом правого (game-duo-lost, S8, механика
// DuoPlayerLossRegression: тело правого убирается, через полторы секунды подсказка видна,
// оценка и накопитель правого заморожены). Тело правого — подмена среды: печатается строкой
// «e2e: подмена среды: ...» и возвращается. Карточка записи вдвоём: загрузка записи без видео
// по идентификатору остаётся единственным исключением набора.
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Фазы игры и потери части «игра» вдвоём: карточка вдвоём жестом, утверждение
    /// раскладки тремя зонами с именами игроков, потеря правого игрока с замершим процентом.</summary>
    internal sealed partial class E2eGameDuo
    {
        /// <summary>Карточка записи вдвоём (record-card-duo) жестом: «Танцевать» меню,
        /// «лок» голосом, карточка записи сочетания по --seq с целями «Один»/«Вдвоём»;
        /// жест не прошёл: строку отказа печатает шагомер, прямой загрузки нет; карточек
        /// нет — загрузка по идентификатору остаётся единственным исключением (как в
        /// E2eGame.OpenCard). Возвращает признак прямой загрузки (T112z-b1-e-f, пункт 3).</summary>
        private async Task<E2eCardPath> OpenCardDuo()
        {
            var dance = walk.RequireButton("Танцевать", PreGameScreen.Menu, "«Танцевать» главного меню");
            if (dance == null || !await walk.GesturePress(dance, PreGameScreen.Styles, "«Танцевать» главного меню"))
            {
                return E2eCardPath.Failed;
            }

            if (!await walk.Voice("лок", PreGameScreen.Records, "голос «лок» открывает записи"))
            {
                return E2eCardPath.Failed;
            }

            // карточка записи сочетания по --seq, не первая из списка (замечание 2 review-t112zb2b)
            var inCatalog = window.catalog.Any(e => e.Seq == window.opts.Seq);
            var card = walk.TargetByFlow(Targets.RecordOpen(window.opts.Seq));
            if (card == null)
            {
                if (inCatalog)
                {
                    walk.StepFact(PreGameScreen.Record, "жест", false, "карточка записи вдвоём (record-card-duo)",
                        "запись в каталоге есть, карточки жестом нет");
                    return E2eCardPath.Failed; // запись в каталоге есть, карточки нет: отказ без прямой загрузки
                }
            }
            else
            {
                if (!await walk.GesturePress(card, PreGameScreen.Record,
                        "карточка записи вдвоём (record-card-duo)", () => window.preGame.PlayersTwoButton != null))
                {
                    return E2eCardPath.Failed; // жест не прошёл: строку отказа печатает шагомер, прямой загрузки нет
                }

                return E2eCardPath.Card;
            }

            // карточек нет (прямая ветка каталог не наполняет, WindowStartupDirect.cs:16-41)
            // и записи в каталоге нет: загрузка по идентификатору — единственное исключение
            // набора; признак видео — от записи тем же источником, что у продукта
            // (track.Video, RecordCardLoader.cs:124), не константа (T112z-b1-e-f, пункт 2)
            window.LoadRecord(window.opts.Seq);
            return walk.StepDirectLoad("загрузка записи по идентификатору, карточка вдвоём", duo: true,
                window.track?.Video != null) ? E2eCardPath.Direct : E2eCardPath.Failed;
        }

        /// <summary>Игра вдвоём (game-duo): раскладка тремя зонами с именами игроков вместо
        /// сетки views (DuoPlayStartRegression.cs:123-127); имена зон это имена игроков мест.
        /// Отказ раскладки: путь продолжается к итогам доигрыванием.</summary>
        private async Task<bool> RunGameDuoPhase()
        {
            var duo = await walk.AwaitGame(() => window.duo && window.duoScreen.DuoViews.Visibility == Visibility.Visible
                && window.views.Visibility == Visibility.Collapsed
                && window.duoScreen.LeftZone.Visibility == Visibility.Visible
                && window.duoScreen.RightZone.Visibility == Visibility.Visible
                && window.game.ZoneScoreLine(0).Contains(window.duoPlayers[0].Name)
                && window.game.ZoneScoreLine(1).Contains(window.duoPlayers[1].Name), 5.0);
            walk.StepGame("game-duo", "отсчёт", duo, "танец вдвоём: раскладка тремя зонами с именами игроков");
            if (!duo)
            {
                return await RunFinalTailDuo(); // раскладка не подтвердилась: итоги достижимы доигрыванием
            }

            await RunPlayerLoss();
            return await RunPausePhaseDuo();
        }

        /// <summary>Потеря игрока (game-duo-lost, S8, механика DuoPlayerLossRegression):
        /// тело правого убирается (подмена среды), через полторы секунды подсказка «игрока
        /// не видно» видна, оценка и накопитель правого заморожены (пустое место не
        /// оценивается, DuoAttemptRunner.UpdateLiveDuo); тело возвращается в finally.</summary>
        private async Task RunPlayerLoss()
        {
            var rightScore = window.duoPlayers[1].LastScore;
            var rightCoverage = window.duoPlayers[1].CoverageCount;
            window.SetDuoDemoRightBody(null);
            walk.Say("e2e: подмена среды: тело правого игрока убрано (имитация сенсора: место пустеет)");
            try
            {
                var hint = await walk.AwaitGame(() => window.game.ZoneHintElement(1).Visibility == Visibility.Visible, 5.0);
                var frozen = ReferenceEquals(window.duoPlayers[1].LastScore, rightScore)
                    && window.duoPlayers[1].CoverageCount == rightCoverage;
                walk.StepGame("game-duo-lost", "жест", hint && frozen,
                    "«игрока не видно» через полторы секунды пустого места, процент правого замер", null,
                    "подмена среды: тело правого игрока убрано");
            }
            finally
            {
                window.SetDuoDemoRightBody(WindowLoginState.DuoDemoRightId);
                walk.Say("e2e: подмена среды снята: тело правого игрока возвращено");
            }
        }
    }
}
