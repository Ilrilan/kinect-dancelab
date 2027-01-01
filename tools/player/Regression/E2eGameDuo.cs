// Regression/E2eGameDuo.cs: часть «игра» набора e2e вдвоём (T112z-b2-b, specs/player/
// arch-critic-t109-change.md, строка задачи T112z-b2-b; путь --players 2): от карточки записи
// (record-card-duo) голосом «старт» через ожидание начальной позы обоих игроков, отсчёт,
// игру вдвоём (game-duo: три зоны с именами), потерю игрока (game-duo-lost), паузу с
// «два/один ракурс» (two-views-duo), итоги вдвоём и возврат «к трекам» голосом. Ввод только
// жестами и голосом (E2eGameWalk.cs); подмены среды — суррогат сессии ожидания двоих,
// демо-кадры начальной позы и позы остановки, убранное тело правого игрока (механика
// DuoPlayerLossRegression): каждая печатается строкой «e2e: подмена среды: ...» и снимается.
// Фазы игры, паузы и итогов в E2eGameDuoGame.cs и E2eGameDuoPause.cs.
using System;
using System.Globalization;
using System.Threading.Tasks;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Часть «игра» набора e2e вдвоём: попытка от голоса «старт» через ожидание
    /// начальной позы двоих до итогов вдвоём и возврата «к трекам»; итог части это строка
    /// «e2e игра: шагов N, отказов K, пропусков S» по своим шагам, та же, что у соло.</summary>
    internal sealed partial class E2eGameDuo
    {
        private readonly MainWindow window;
        private readonly E2eWalk walk;
        private readonly CultureInfo inv;

        public E2eGameDuo(MainWindow window, E2eWalk walk, CultureInfo inv)
        {
            this.window = window;
            this.walk = walk;
            this.inv = inv;
        }

        /// <summary>Карточка записи сочетания, найденная помощником на «Записях»:
        /// несёт первый дубль связки для шага признака видео (T112z-b1-e-h, пункт 4).</summary>
        private E2eComboCard? card;

        public async Task<bool> Run()
        {
            var steps0 = walk.Steps;
            var fails0 = walk.Fails;
            var skips0 = walk.Skips;
            var ok = await RunPlayPhase();
            walk.Say("e2e игра: шагов " + (walk.Steps - steps0).ToString(inv)
                + ", отказов " + (walk.Fails - fails0).ToString(inv)
                + ", пропусков " + (walk.Skips - skips0).ToString(inv));
            return ok;
        }

        /// <summary>Фаза старта: карточка вдвоём жестом, «старт» голосом в ожидание начальной
        /// позы обоих (суррогат сессии), удержание демо-кадром даёт отсчёт, после отсчёта
        /// танец вдвоём. Отказ старта или отсчёта: продолжения без цикла нет, попытка не
        /// открыта (строки отказов напечатаны шагомером).</summary>
        private async Task<bool> RunPlayPhase()
        {
            // попытка может быть уже начата сегментом «карточка и показ» ответом «Сразу
            // танцевать» на предложение (T112z-b1-e-i, решение 3): меню и карточка вдвоём
            // не нужны, путь продолжается с открытого ожидания начальной позы двоих
            var carried = window.startGate && window.paused && walk.CardCarry != null;
            if (!carried)
            {
                if (!walk.EnsureMenu())
                {
                    return false;
                }

                var path = await OpenCardDuo();
                if (path == E2eCardPath.Failed)
                {
                    return false;
                }

                if (path == E2eCardPath.Direct)
                {
                    // прямой путь: продуктового пути старта нет, каждый шаг части «игра» вдвоём
                    // печатает свою строку SKIP с причиной, сегмент закрывается — шаги
                    // недостижимое не ждут (T112z-b1-e-f, пункт 3; T112z-b1-e-g, пункт 4-г);
                    // пропуск обязательных шагов делает часть отказной (T112z-b1-e-h, пункт 3)
                    walk.SkipDirectLoadSteps(duo: true, wholePart: true);
                    walk.StepFact(PreGameScreen.Record, "итог", false,
                        "часть «игра» вдвоём: обязательные шаги пропущены (прямой путь)",
                        "пути старта нет: «Старт» несёт карточка записи, прямая загрузка карточку не показывает");
                    return false;
                }
            }
            else
            {
                card = walk.CardCarry;
                walk.SkipFact(PreGameScreen.Record, "жест", "попытка начата ответом «Сразу танцевать» на предложение",
                    "карточка записи вдвоём (record-card-duo)");
            }

            var countdown = false;
            window.startGateSessionDemo = true; // суррогат сессии: ожидание двоих открывается без сенсора (T109zg)
            walk.Say("e2e: подмена среды: суррогат сессии: ожидание начальной позы обоих игроков открывается без сенсора (T109zg)");
            try
            {
                countdown = carried ? await HoldThroughGate() : await StartThroughGate();
            }
            finally
            {
                // подмена снимается на всех путях, включая отказные (замечание 2 review-t112zb2)
                window.startGateDemoFrame = null;
                window.startGateSessionDemo = false;
            }

            E2eComboCard.CheckVideo(walk, window, inv, card!.First); // после старта (T112z-b1-e-h, пункт 4)
            walk.StepGame("countdown", "жест", countdown, "начальная поза обоих игроков удержана, отсчёт попытки", null,
                "демо-кадр начальной позы двоих, предел " + Sec(window.settingsState.Tuning.HoldSec + 2.0)
                + ": удержание по настройкам + 2 с");
            if (!countdown)
            {
                return false; // попытка не открылась: игра, потеря и пауза недостижимы
            }

            if (!await RunPlayStepDuo())
            {
                return false; // танец не пошёл: отсчёт не кончился
            }

            return await RunGameDuoPhase();
        }

        /// <summary>Старт голосом «старт» (кнопки «Старт» карточки и «Танцевать» меню уже
        /// поданы частью до игры, T112z-b1): ожидание двоих; если вместо попытки открылось
        /// предложение показа, «Сразу танцевать» жестом ведёт в то же ожидание. Удержание
        /// ведёт демо-кадр: кадр игрока равен кадру эталона на нуле, как у соло
        /// (UiStartGateRegression.cs:129); наблюдатель ожидания читает кадры обоих мест
        /// через обёртки с демо-кадром (AttemptOpsHost.cs:103-108).</summary>
        private async Task<bool> StartThroughGate()
        {
            var started = await walk.VoiceGame("старт", "start-gate",
                "«старт» карточки открывает ожидание начальной позы двоих",
                () => window.startGate && window.paused, 5.0, "суррогат сессии (сенсора нет)");
            if (!started && window.preGame.CurrentScreen == PreGameScreen.PreviewOffer)
            {
                // на предложении кнопка безусловна (PreviewScreens.BuildOffer): нет кнопки —
                // FAIL печатает RequireButton (T112z-b1-e-d, пункт 4), тихого возврата нет
                var now = walk.RequireButton("Сразу танцевать", PreGameScreen.PreviewOffer, "«Сразу танцевать» предложения");
                started = now != null && await walk.GesturePressGame(now, "start-gate",
                    "«Сразу танцевать» предложения: ожидание начальной позы двоих",
                    () => window.startGate && window.paused, 5.0, "суррогат сессии (сенсора нет)");
            }

            if (!started)
            {
                return false;
            }

            return await HoldThroughGate();
        }

        /// <summary>Удержание начальной позы двоих демо-кадром: кадр игрока равен кадру
        /// эталона на нуле (UiStartGateRegression.cs:129); общий хвост старта с карточки
        /// вдвоём и продолжения попытки, начатой ответом «Сразу танцевать» (T112z-b1-e-i).
        /// Наблюдатель ожидания читает кадры обоих мест через обёртки с демо-кадром
        /// (AttemptOpsHost.cs:103-108).</summary>
        private async Task<bool> HoldThroughGate()
        {
            window.startGateDemoFrame = window.track!.Sample(0);
            walk.Say("e2e: подмена среды: демо-кадр начальной позы: удержание двоих ведёт кадр вместо сенсора");
            return await walk.AwaitGame(() => window.countdownRemaining > 0 && !window.startGate,
                window.settingsState.Tuning.HoldSec + 2.0);
        }

        /// <summary>Шаг игры: отсчёт попытки кончился, танец вдвоём идёт (предел: отсчёт
        /// по спеке 5 с + 2 с).</summary>
        private async Task<bool> RunPlayStepDuo()
        {
            var play = await walk.AwaitGame(() => !window.paused && window.stage == Stage.Play && !window.previewMode, 7.0);
            walk.StepGame("play", "отсчёт", play, "отсчёт попытки кончился, танец вдвоём идёт", null,
                "предел 7 с: отсчёт попытки по спеке 5 с + 2 с");
            return play;
        }

        /// <summary>Число секунд для строк пределов: одна десятичная, без хвостового нуля.</summary>
        private string Sec(double value)
        {
            return value.ToString("0.#", inv) + " с";
        }
    }
}
