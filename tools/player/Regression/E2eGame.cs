// Regression/E2eGame.cs: часть «игра» набора e2e, путь соло (T112z-b2, specs/player/
// arch-critic-t109-change.md, строка задачи T112z-b2): от карточки записи, открытой жестом,
// через «Старт» и голос «старт», ожидание начальной позы, отсчёт, игру, стоп-позу, паузу
// с меню паузы, продолжение и сначала голосом, ракурс и экран положений, два ракурса,
// скорость 0,5 задаётся голосом «медленнее» на карточке записи до первого «старт»; на
// игровом экране только пассивная проверка скорости 0,5 (E2eGamePause.cs), затем голосом
// подаются «быстрее» и «обычная скорость» с проверкой, что скорость не меняется (по
// спеке на Play голосовой команды скорости нет, E2eGamePause.cs:91-98), показ, итоги
// и возврат к трекам. Ввод только жестами и голосом
// (E2eGameWalk.cs); ожидание начальной позы и поза остановки ведены суррогатами сенсора
// (startGateSessionDemo, startGateDemoFrame, stopPoseDemoFrame, как в UiStartGateRegression
// и E2ePreGameCard), пометка «демо-кадр» в строках шагов. Фазы паузы и показа в
// E2eGamePause.cs и E2eGamePreview.cs.
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Часть «игра» набора e2e: старт попытки с ожидания начальной позы и доигрывание
    /// до итогов, между ними пауза, экраны ракурсов и показ; итог части это строка
    /// «e2e игра: шагов N, отказов K, пропусков S» по своим шагам.</summary>
    internal sealed partial class E2eGame
    {
        private readonly MainWindow window;
        private readonly E2eWalk walk;
        private readonly CultureInfo inv;

        public E2eGame(MainWindow window, E2eWalk walk, CultureInfo inv)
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

        /// <summary>Фаза старта: карточка жестом, «Старт» в ожидание начальной позы (суррогат
        /// сессии), удержание начальной позы демо-кадром даёт отсчёт, после отсчёта танец,
        /// поза остановки ставит паузу с меню и откатом. После отказа путь идёт дальше:
        /// фаза паузы начинается с меню паузы, из него продолжение достижимо. Суррогат
        /// сессии снимается в finally на всех путях (замечание 2 review-t112zb2).</summary>
        private async Task<bool> RunPlayPhase()
        {
            // попытка может быть уже начата сегментом «карточка и показ» ответом «Сразу
            // танцевать» на предложение (T112z-b1-e-i, решение 3): меню и карточка не нужны,
            // путь продолжается с открытого ожидания начальной позы
            var carried = window.startGate && window.paused && walk.CardCarry != null;
            if (!carried)
            {
                if (!walk.EnsureMenu())
                {
                    return false; // SKIP «нет пути в меню» печатает EnsureMenu (T112z-b1-e, пункт Б)
                }

                var path = await OpenCard();
                if (path == E2eCardPath.Failed)
                {
                    return false;
                }

                if (path == E2eCardPath.Direct)
                {
                    // прямой путь: продуктового пути старта нет, каждый шаг части «игра» печатает
                    // свою строку SKIP с причиной, сегмент закрывается — шаги недостижимое не ждут
                    // (T112z-b1-e-f, пункт 3; T112z-b1-e-g, пункт 4-г); пропуск обязательных шагов
                    // делает часть отказной: строка отказа и ложь, итог и RESULT показывают отказ
                    // (T112z-b1-e-h, пункт 3)
                    walk.SkipDirectLoadSteps(duo: false, wholePart: true);
                    walk.StepFact(PreGameScreen.Record, "итог", false, "часть «игра»: обязательные шаги пропущены (прямой путь)",
                        "пути старта нет: «Старт» несёт карточка записи, прямая загрузка карточку не показывает");
                    return false;
                }
            }
            else
            {
                card = walk.CardCarry;
                walk.SkipFact(PreGameScreen.Record, "жест", "попытка начата ответом «Сразу танцевать» на предложение",
                    "карточка записи жестом");
            }

            var countdown = false;
            window.startGateSessionDemo = true; // суррогат сессии: ожидание открывается без сенсора (T109zg)
            walk.Say("e2e: подмена среды: суррогат сессии: ожидание начальной позы открывается без сенсора (T109zg)");
            try
            {
                countdown = carried ? await HoldThroughGate() : await StartThroughGate();
            }
            finally
            {
                // замечание 2 review-t112zb2: суррогат сессии и кадр снимаются на всех путях, включая отказные
                window.startGateDemoFrame = null;
                window.startGateSessionDemo = false;
            }

            E2eComboCard.CheckVideo(walk, window, inv, card!.First); // после старта (T112z-b1-e-h, пункт 4)
            walk.StepGame("countdown", "жест", countdown, "начальная поза удержана, отсчёт попытки", null,
                "демо-кадр начальной позы, предел " + Sec(window.settingsState.Tuning.HoldSec + 2.0)
                + ": удержание по настройкам + 2 с");
            if (!countdown)
            {
                // продолжение с достижимого состояния: поза и фазы ниже выходят из попытки
                return await RunStopPose();
            }

            if (!await RunPlayStep())
            {
                return await RunPausePhase();
            }

            return await RunStopPose();
        }

        /// <summary>Старт через ожидание начальной позы: «Старт» карточки при суррогате сессии
        /// (или «Сразу танцевать» открывшегося предложения), удержание начальной позы
        /// демо-кадром даёт отсчёт; отказ старта и ожидания печатается шагомером.</summary>
        private async Task<bool> StartThroughGate()
        {
            var start = walk.Button("Старт");
            if (start == null)
            {
                walk.StepFact(PreGameScreen.Record, "жест", false, "кнопки «Старт» на карточке нет");
                return false;
            }

            var started = await walk.GesturePressGame(start, "start-gate", "«Старт» карточки: ожидание начальной позы",
                () => window.startGate && window.paused, 5.0, "суррогат сессии (сенсора нет)");
            if (!started && window.preGame.CurrentScreen == PreGameScreen.PreviewOffer)
            {
                // предложение показа открылось (история профиля для записи пуста): «Сразу танцевать» ведёт в то же ожидание;
                // на предложении кнопка безусловна (PreviewScreens.BuildOffer) — нет кнопки FAIL
                // печатает RequireButton (T112z-b1-e-d, пункт 4), тихого возврата нет
                var now = walk.RequireButton("Сразу танцевать", PreGameScreen.PreviewOffer, "«Сразу танцевать» предложения");
                started = now != null && await walk.GesturePressGame(now, "start-gate",
                    "«Сразу танцевать» предложения: ожидание начальной позы",
                    () => window.startGate && window.paused, 5.0, "суррогат сессии (сенсора нет)");
            }

            if (!started)
            {
                return false;
            }

            return await HoldThroughGate();
        }

        /// <summary>Удержание начальной позы демо-кадром: кадр игрока равен кадру эталона
        /// на нуле (UiStartGateRegression.cs:129); общий хвост старта с карточки и
        /// продолжения попытки, начатой ответом «Сразу танцевать» (T112z-b1-e-i).</summary>
        private async Task<bool> HoldThroughGate()
        {
            var hold = window.settingsState.Tuning.HoldSec;
            window.startGateDemoFrame = window.track!.Sample(0);
            walk.Say("e2e: подмена среды: демо-кадр начальной позы: удержание ведёт кадр вместо сенсора");
            return await walk.AwaitGame(() => window.countdownRemaining > 0 && !window.startGate, hold + 2.0);
        }

        /// <summary>Шаг игры: отсчёт попытки кончился, танец идёт (предел: отсчёт по спеке 5 с + 2 с).</summary>
        private async Task<bool> RunPlayStep()
        {
            var play = await walk.AwaitGame(() => !window.paused && window.stage == Stage.Play && !window.previewMode, 7.0);
            walk.StepGame("play", "отсчёт", play, "отсчёт попытки кончился, танец идёт", null,
                "предел 7 с: отсчёт попытки по спеке 5 с + 2 с");
            return play;
        }

        /// <summary>Поза остановки демо-кадром: пауза с меню паузы и отметкой отката
        /// (S101-S103), предел: удержание позы по настройкам + 2 с.</summary>
        private async Task<bool> RunStopPose()
        {
            var hold = window.settingsState.StopPoseParams.HoldSec;
            window.stopPoseDemoFrame = StopPoseDemo.Pose(); // поза остановки демо-кадром (E2ePreGameCard.cs:171)
            walk.Say("e2e: подмена среды: демо-кадр позы остановки: пауза ставится без сенсора");
            var stopped = await walk.AwaitGame(() => window.paused && window.stopPoseRollback && window.pauseMenuOpen, hold + 2.0);
            window.stopPoseDemoFrame = null;
            walk.StepGame("stop-pose", "жест", stopped, "поза остановки: пауза с меню и откатом", null,
                "демо-кадр позы остановки, предел " + Sec(hold + 2.0) + ": удержание позы по настройкам + 2 с");
            // после отказа фаза паузы начинается с отказа экрана положений и уходит в фазу
            // показа: из попытки выходят голосом «к трекам» (путь продолжается)
            return await RunPausePhase();
        }

        /// <summary>Карточка записи жестом как у пользователя (помощник E2eComboCard:
        /// вкладка класса записи и страницы «Записей», T112z-b1-e-h, пункт 2): каталог в
        /// среде есть (PrepareE2eRun → RecordCatalog.LoadGame, E2eRegression.cs), карточки
        /// на всех страницах вкладки ищет помощник; жест не прошёл: строку отказа печатает
        /// шагомер. Записи --seq в каталоге нет только на прямом пути (--seq вне каталога):
        /// загрузка по идентификатору остаётся единственным исключением (бриф T112z-b1,
        /// пункт 2). Возвращает признак прямой загрузки (T112z-b1-e-f, пункт 3): прямой путь
        /// ведёт шаги части в SKIP и часть в отказ (T112z-b1-e-h, пункт 3).</summary>
        private async Task<E2eCardPath> OpenCard()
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

            if (window.catalog.All(e => e.Seq != window.opts.Seq))
            {
                // прямой путь (--seq вне каталога, карточек нет): признак видео — от записи
                // тем же источником, что у продукта (track.Video, RecordCardLoader.cs:124),
                // не константа (T112z-b1-e-f, пункт 2)
                window.LoadRecord(window.opts.Seq);
                return walk.StepDirectLoad("загрузка записи по идентификатору", duo: false,
                    window.track?.Video != null) ? E2eCardPath.Direct : E2eCardPath.Failed;
            }

            var combo = await E2eComboCard.FindAsync(window, walk, inv, "карточка записи жестом");
            if (combo == null)
            {
                return E2eCardPath.Failed; // строку отказа с вкладкой, страницами и заголовками печатает помощник
            }

            if (!await walk.GesturePress(combo.Element, PreGameScreen.Record, "карточка записи жестом"))
            {
                return E2eCardPath.Failed; // жест не прошёл: строку отказа печатает шагомер, прямой загрузки нет
            }

            card = combo;
            return E2eCardPath.Card;
        }

        /// <summary>Стеночный предел отрезка трека: реальное время фазы растёт как 1/speedFactor
        /// (TrackClock.cs:195), пол скорости 0,2 (specs/player/play-states.md:272), запас 2 с.</summary>
        internal static double TrackLimitSec(double durationSec, double speedFactor)
        {
            return durationSec / Math.Max(speedFactor, 0.2) + 2.0;
        }

        /// <summary>Число секунд для строк пределов: одна десятичная, без хвостового нуля.</summary>
        private string Sec(double value)
        {
            return value.ToString("0.#", inv) + " с";
        }
    }
}
