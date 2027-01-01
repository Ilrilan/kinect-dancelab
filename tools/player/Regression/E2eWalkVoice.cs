// Regression/E2eWalkVoice.cs — голосовые шаги шагомера e2e (T112z-b1, довесок b1-b):
// голос фикстурой через FeedFixture (T82, T93; образец CatalogVoiceTabsRegression.cs:51),
// команда идёт путём VoiceInput в единый вход. Нет модели — отказ с причиной; нет записи
// манифеста — SKIP «нет фикстуры», не отказ (бриф T112z-b1-b, пункт 6). Подача без
// утверждения (VoiceSkip) — для «связки N» (бриф T112z-b1-b, пункт 2); подача с ожиданием
// обработки и утверждением экрана (VoiceStays) — для «сцена настроена» (T112z-b1-e-d, пункт 2).
using System;
using System.IO;
using System.Threading.Tasks;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Голосовая часть шагомера e2e: подача WAV-фикстур реальным путём голоса,
    /// строка шага с причиной и пометкой.</summary>
    internal sealed partial class E2eWalk
    {
        /// <summary>Число уступок диспетчеру ожидания обработки голосовой команды
        /// (T112z-b1-e-d, пункт 2): счётчика обработанных команд голоса у продукта нет
        /// (VoiceGate.cs, VoiceInput.cs, UserInput — команда идёт через очередь диспетчера
        /// за один цикл: FeedFixture → VoiceInput.Command → UserInput), поэтому фиксированное
        /// число: 50 тиков по 50 мс = 2,5 с — синтез распознаётся до ~1,8 с после подачи
        /// (журнал прогона 253, data/preview/sessions/20270101-052659: «назад» шага пришло
        /// через ~1,8 с после конца шага, T112z-b1-e-i, решение 2); прежние 6 тиков (0,3 с)
        /// такую задержку не покрывали, и команда срабатывала после конца шага.</summary>
        private const int VoiceSettleTicks = 50;

        /// <summary>Карточка записи сочетания, найденная сегментом «карточка и показ»
        /// (T112z-b1-e-i, решение 3): после ответа «Сразу танцевать» на предложение попытка
        /// уже открыта, часть «игра» продолжает её с этой карточкой — без EnsureMenu и
        /// повторного поиска карточки.</summary>
        internal E2eComboCard? CardCarry;

        /// <summary>Голос фикстурой (T82, T93): FeedFixture подаёт WAV в слушатель
        /// (VoiceController.cs:116-133), команда идёт путём VoiceInput в единый вход;
        /// нет модели — отказ с причиной; нет записи манифеста — SKIP «нет фикстуры»,
        /// не отказ (бриф T112z-b1-b, пункт 6). Отказ по факту печатает заданную причину,
        /// а не «ожидалось X, фактически X» (заметка 3 review-t112zb1ec).</summary>
        internal async Task<bool> Voice(string phrase, PreGameScreen expected, string label,
            Func<bool>? fact = null, string? note = null)
        {
            var path = MainWindow.VoiceFixturePath(phrase);
            if (!window.voice.ModelPresent)
            {
                StepFact(expected, "голос", false, label, "нет модели голоса", note);
                return false;
            }

            if (path == null || !File.Exists(path))
            {
                SkipFact(expected, "голос", "нет фикстуры", note);
                return false;
            }

            var wasOnScreen = window.preGame.CurrentScreen == expected;
            try
            {
                var pcm = MainWindow.ReadWavPcm16(path);
                window.voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
            }
            catch (Exception ex)
            {
                StepFact(expected, "голос", false, label, "фикстура не прочитана (" + ex.GetType().Name + ")", note);
                return false;
            }

            var startedUtc = DateTime.UtcNow;
            var ok = await Await(expected, fact, 5.0);
            if (ok && wasOnScreen && (DateTime.UtcNow - startedUtc).TotalSeconds < 1.0)
            {
                // Await вернулся на совпавшем экране до обработки команды: шаг не завершается,
                // пока команда не пришла (распознавание синтеза до ~1,8 с, VoiceSettleTicks);
                // экран уполз — это и есть честный исход шага (T112z-b1-e-i, решение 2)
                for (var tick = 0; tick < VoiceSettleTicks && window.preGame.CurrentScreen == expected; tick++)
                {
                    await Task.Delay(50);
                }

                window.shell.UpdateLayout();
                ok = window.preGame.CurrentScreen == expected && (fact == null || fact());
            }

            StepFact(expected, "голос", ok, label + " «" + phrase + "»",
                ok ? null : "команда не распознана или переход не случился", note);
            return ok;
        }

        /// <summary>Голосовая команда на экране, который она менять не должен (T112z-b1-e-d,
        /// пункт 2; замечание 1 review-t112zb1ec): Await здесь не годится — на совпавшем
        /// экране он возвращается истинным сразу, до обработки команды, и строка OK печаталась
        /// бы при любой реакции продукта. После подачи — VoiceSettleTicks уступок диспетчеру
        /// (команда доходит через очередь диспетчера), затем утверждение экрана. Экран
        /// сменился (дефект «Confirm с сценой открывает полную настройку») — FAIL, не OK;
        /// путь продолжается возвратом EnsureMenu у вызывающего.</summary>
        internal async Task<bool> VoiceStays(string phrase, PreGameScreen expected, string label,
            string? note = null)
        {
            var path = MainWindow.VoiceFixturePath(phrase);
            if (!window.voice.ModelPresent)
            {
                StepFact(expected, "голос", false, label, "нет модели голоса", note);
                return false;
            }

            if (path == null || !File.Exists(path))
            {
                SkipFact(expected, "голос", "нет фикстуры", note);
                return false;
            }

            try
            {
                var pcm = MainWindow.ReadWavPcm16(path);
                window.voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
            }
            catch (Exception ex)
            {
                StepFact(expected, "голос", false, label, "фикстура не прочитана (" + ex.GetType().Name + ")", note);
                return false;
            }

            for (var tick = 0; tick < VoiceSettleTicks; tick++)
            {
                await Task.Delay(50); // уступка диспетчеру: очередь команды обрабатывается
            }

            window.shell.UpdateLayout();
            var ok = window.preGame.CurrentScreen == expected;
            StepFact(expected, "голос", ok, label + " «" + phrase + "»",
                ok ? null : "команда сменила экран", note);
            return ok;
        }

        /// <summary>Подача фикстуры без утверждения перехода (связка N, бриф T112z-b1-b,
        /// пункт 2): команда подана всегда; исход не утверждается, шаг SKIP с причиной.
        /// Заметка 4 review-t112zb1b: возвращает экран, на который ушла команда, если она
        /// сменила экран (следующий шаг знает, что путь ушёл с места подачи), иначе null.</summary>
        internal async Task<PreGameScreen?> VoiceSkip(string phrase, PreGameScreen expected, string reason)
        {
            var path = MainWindow.VoiceFixturePath(phrase);
            if (!window.voice.ModelPresent)
            {
                StepFact(expected, "голос", false, "голос «" + phrase + "»", "нет модели голоса");
                return null;
            }

            if (path == null || !File.Exists(path))
            {
                SkipFact(expected, "голос", "нет фикстуры");
                return null;
            }

            var before = window.preGame.CurrentScreen;
            try
            {
                var pcm = MainWindow.ReadWavPcm16(path);
                window.voice.FeedFixture(pcm, pcm.Length);
                await Await(expected, null, 1.0); // команде даём дойти, исход не утверждаем
            }
            catch (Exception ex)
            {
                StepFact(expected, "голос", false, "голос «" + phrase + "»", "фикстура не прочитана (" + ex.GetType().Name + ")");
                return null;
            }

            SkipFact(expected, "голос", reason);
            var after = window.preGame.CurrentScreen;
            return after == before ? null : after;
        }

        /// <summary>Вкладка записей голосом (T112z-b1-e, пункт Г; замечание 3 review-t112zb1e;
        /// T112z-b1-e-c, пункт 7): вкладку класса с нулевым счётом продукт не строит
        /// (RecordTabsBuilder.cs:27-41); SKIP «нет данных нужного рода» — только по счёту
        /// карточек класса; счёт считает сам продукт тем же путём, каким строит полосу вкладок —
        /// SetClass, ShowLastPage, RecordsPageCount и CardTitles (вход к тому же BuildCards;
        /// правило набором не дублируется, выбранный класс восстанавливается). Класс вкладки
        /// не распознан — дефект набора: FAIL «класс вкладки не распознан», не SKIP; отказ по
        /// факту и по ожидаемому экрану различимы в строке шага (причина задана, фактический
        /// экран печатается). Счёт больше нуля, а вкладки нет — FAIL по факту (дефект
        /// продукта); вкладка есть, а команда не сработала — FAIL. Экран не «Записи» —
        /// обычный FAIL по факту, род SKIP не подменяет.</summary>
        internal async Task VoiceTab(CatalogUi ui, string word, string tab, string label)
        {
            window.shell.UpdateLayout();
            var onRecords = window.preGame.CurrentScreen == PreGameScreen.Records;
            var button = onRecords ? ui.FindButtonStartingWith(window.preGame.Root, tab) : null;
            int? count = onRecords && button == null ? ClassCardCount(ui, tab) : null;
            if (count < 0)
            {
                StepFact(PreGameScreen.Records, "голос", false, label,
                    "класс вкладки «" + tab + "» не распознан");
                return;
            }

            if (count == 0)
            {
                SkipFact(PreGameScreen.Records, "голос",
                    "карточек класса «" + tab + "» нет (нет данных нужного рода)", label);
                return;
            }

            var note = count == null ? null : "счёт класса " + count.Value.ToString(inv) + ", вкладки нет";
            await Voice(word, PreGameScreen.Records, label,
                () => ui.IsSelected(ui.FindButtonStartingWith(window.preGame.Root, tab)), note);
        }

        /// <summary>Счёт карточек класса вкладки публичным входом продукта: SetClass
        /// перестраивает тот же список карточек, из которого полоса вкладок берёт счёт
        /// (тот же BuildCards), страницы и заголовки карточек дают счёт; выбранный класс
        /// восстанавливается по выделенной вкладке. SetClass открывает первую страницу
        /// (RecordsLibrary.cs:124) — в месте вызова безвредно: страницы и счёт читаются
        /// после SetClass, от первой страницы (замечание 8 review-t112zb1eb). Имена классов —
        /// RecordTabsBuilder.ClassTabNames, тот же источник строк, что строит полосу вкладок
        /// (T112z-b1-e-c, пункт 6); размер страницы — вход продукта RecordsCardsPerPage.
        /// null — проверка неприменима (кнопка есть или экран не «Записи»), значение ставит
        /// вызывающий (замечание 4 review-t112zb1ec); −1 — класс вкладки не распознан
        /// (дефект набора, пункт 7); 0 и больше — счёт карточек класса.</summary>
        private int? ClassCardCount(CatalogUi ui, string tab)
        {
            var names = RecordTabsBuilder.ClassTabNames;
            var classes = new[] { (false, false), (true, false), (false, true) };
            var target = -1;
            var current = -1;
            for (var i = 0; i < names.Length; i++)
            {
                if (tab.StartsWith(names[i], StringComparison.Ordinal))
                {
                    target = i;
                }

                var b = ui.FindButtonStartingWith(window.preGame.Root, names[i]);
                if (b != null && ui.IsSelected(b))
                {
                    current = i;
                }
            }

            if (target < 0)
            {
                return -1; // класс вкладки не распознан — дефект набора (пункт 7), не SKIP
            }

            if (current < 0)
            {
                return 0; // вкладок на полосе нет вовсе: нет данных нужного рода
            }

            window.preGame.SetClass(classes[target].Item1, classes[target].Item2);
            var pages = window.preGame.RecordsPageCount;
            var count = 0;
            if (pages > 1)
            {
                window.preGame.ShowLastPage();
                count += window.preGame.RecordsCardsPerPage * (pages - 1);
                window.shell.UpdateLayout();
            }

            count += window.preGame.CardTitles.Count;
            window.preGame.SetClass(classes[current].Item1, classes[current].Item2); // класс как был
            window.shell.UpdateLayout();
            return count;
        }
    }
}
