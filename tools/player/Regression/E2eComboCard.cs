// Regression/E2eComboCard.cs — общий помощник поиска карточки записи сочетания на
// «Записях» (T112z-b1-e-h, пункт 2) для соло (E2eGame.OpenCard), вдвоём
// (E2eGameDuoGame.OpenCardDuo) и сегмента «до игры» (E2ePreGameCard.OpenCard):
// как пользователь — вкладка класса записи жестом по цели Record.Class* (цели полосы,
// RecordTabsBuilder.cs:29-39), страницы голосом «дальше» (CommandKind.PageNext,
// VoiceInput.cs:89-90) не больше их числа, до заголовка «Связка N» в CardTitles, затем
// жест по цели карточки. Страницы жестом недостижимы: «›»/«‹» «Записей» — индикатор
// SetPageIndicator (PreGameChrome.Styles.cs:194), целей Press у полосы нет — разрыв
// достижимости владельцу (не чинится набором). Команды продукта напрямую не зовутся
// (TurnRecordsPage, SetClass, OpenRecord — только жест и голос). Карточка не найдена
// после всех страниц вкладки: FAIL с именем вкладки, числом просмотренных страниц и
// списком заголовков; SKIP здесь запрещён (бриф T112z-b1-e-h, пункт 2).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Найденная карточка записи сочетания: элемент с целью Record.Open и первый
    /// дубль связки — его запись грузит «Старт» (RecordCardStart.cs:72-78).</summary>
    internal sealed class E2eComboCard
    {
        internal FrameworkElement Element { get; }

        /// <summary>Первый дубль связки после сортировки продукта: имя загруженной записи
        /// для шага признака видео (T112z-b1-e-h, пункт 4).</summary>
        internal RecordEntry First { get; }

        private E2eComboCard(FrameworkElement element, RecordEntry first)
        {
            Element = element;
            First = first;
        }

        /// <summary>Поиск карточки записи --seq на открытом экране «Записи» (T112z-b1-e-h,
        /// пункт 2): вкладка класса записи жестом, страницы голосом «дальше» до заголовка
        /// «Связка N» (PreGameChrome.Styles.cs:184); цель карточки — цель Record.Open на
        /// странице, запись которой того же стиля, класса и номера типа (первый дубль после
        /// сортировки «с видео сначала, номер танцора, имя» ставит сам продукт,
        /// RecordsCardFactory.cs:77-78, набор сортировку не повторяет). Карточки нет: строка
        /// отказа помощника и null. Записи сочетания в каталоге нет: null без строки —
        /// вызывающий ведёт прямой путь.</summary>
        internal static async Task<E2eComboCard?> FindAsync(MainWindow window, E2eWalk walk,
            CultureInfo inv, string label)
        {
            var combo = window.catalog.FirstOrDefault(e => e.Seq == window.opts.Seq);
            if (combo == null)
            {
                return null;
            }

            if (combo.Full)
            {
                walk.StepFact(PreGameScreen.Record, "жест", false, label,
                    "запись «" + combo.Seq + "» полного танца: заголовок карточки набором не вычисляется");
                return null;
            }

            var title = "Связка " + combo.TypeNo;
            var tabIndex = combo.Advanced ? 1 : 0;
            var tabTarget = tabIndex == 0 ? Targets.RecordClassBasic : Targets.RecordClassAdvanced;
            var tabName = RecordTabsBuilder.ClassTabNames[tabIndex];
            var ui = new CatalogUi(window);
            if (!await walk.GesturePressTarget(tabTarget, PreGameScreen.Records,
                    label + ": вкладка «" + tabName + "» записи сочетания",
                    () => ui.IsSelected(ui.FindButtonStartingWith(window.preGame.Root, tabName))))
            {
                return null; // строку отказа печатает шагомер (GesturePressTarget, цель полосы)
            }

            var pages = Math.Max(1, window.preGame.RecordsPageCount);
            var seen = new List<string>();
            var cause = string.Empty;
            var viewed = 0;
            E2eComboCard? found = null;
            for (var page = 0; page < pages && found == null && cause.Length == 0; page++)
            {
                window.shell.UpdateLayout();
                viewed = page + 1;
                var titles = window.preGame.CardTitles;
                seen.AddRange(titles.Where(t => !seen.Contains(t)));
                if (titles.Any(t => t == title))
                {
                    var hit = FindCardTarget(window, combo);
                    if (hit != null)
                    {
                        found = new E2eComboCard(hit.Value.Element, hit.Value.First);
                        break;
                    }

                    cause = "заголовок «" + title + "» на странице есть, цели Record.Open записи на ней нет";
                    break;
                }

                if (page == pages - 1)
                {
                    break; // все страницы вкладки просмотрены, заголовка нет
                }

                if (!await TurnPage(window, walk, pages, page + 2))
                {
                    cause = "страница " + (page + 2).ToString(inv) + " из " + pages.ToString(inv) + " не открылась";
                }
            }

            if (found != null)
            {
                return found;
            }

            walk.StepFact(PreGameScreen.Record, "жест", false, label,
                "вкладка «" + tabName + "», страниц просмотрено " + viewed.ToString(inv) + " из "
                + pages.ToString(inv) + (seen.Count == 0 ? string.Empty : ", заголовки: " + string.Join(", ", seen))
                + (cause.Length == 0 ? string.Empty : "; " + cause));
            return null;
        }

        /// <summary>Страница «Записей» вперёд голосом «следующая страница» — фраза листания
        /// словаря (PageNext, VoicePhraseTable.cs, T110x2a; «дальше» в словаре — вариант
        /// «продолжить», Resume, страниц не листает, T112z-b1-e-i), факт — смена заголовков
        /// страницы. Фикстуры голоса нет: отказ, не SKIP — пропуск карточки запрещён
        /// (бриф T112z-b1-e-h, пункт 2).</summary>
        private static async Task<bool> TurnPage(MainWindow window, E2eWalk walk, int pages, int next)
        {
            var before = window.preGame.CardTitles.ToList();
            var fixture = MainWindow.VoiceFixturePath("следующая страница");
            if (fixture == null || !File.Exists(fixture))
            {
                walk.StepFact(PreGameScreen.Records, "голос", false, "страница «Записей» вперёд ("
                    + next.ToString(CultureInfo.InvariantCulture) + " из "
                    + pages.ToString(CultureInfo.InvariantCulture) + ")", "нет фикстуры голоса «следующая страница»");
                return false;
            }

            return await walk.Voice("следующая страница", PreGameScreen.Records,
                "страница «Записей» вперёд (" + next.ToString(CultureInfo.InvariantCulture) + " из "
                + pages.ToString(CultureInfo.InvariantCulture) + ")",
                () => !window.preGame.CardTitles.SequenceEqual(before));
        }

        /// <summary>Цель карточки связки на текущей странице: Press Record.Open:&lt;seq&gt;,
        /// запись которой того же стиля, класса и номера типа, что запись сочетания.</summary>
        private static (FrameworkElement Element, RecordEntry First)? FindCardTarget(MainWindow window, RecordEntry combo)
        {
            foreach (var t in window.CollectGestureTargets(window.preGame.GestureRoot!))
            {
                var target = FlowDecl.GetTarget(t.Element);
                if (FlowDecl.GetKind(t.Element) != CommandKind.Press || target == null
                    || !target.StartsWith(Targets.RecordOpenPrefix, StringComparison.Ordinal))
                {
                    continue;
                }

                var first = window.catalog.FirstOrDefault(e =>
                    e.Seq == target.Substring(Targets.RecordOpenPrefix.Length));
                if (first != null && first.GenreCode == combo.GenreCode && first.Advanced == combo.Advanced
                    && first.Full == combo.Full && first.TypeNo == combo.TypeNo)
                {
                    return (t.Element, first);
                }
            }

            return null;
        }

        /// <summary>Шаг признака видео после старта (T112z-b1-e-h, пункт 4):
        /// carrierState.VideoOk равен (track.Video != null) и равен режиму сочетания по
        /// каталогу (HasVideo — файлы камер data/aist/video, RecordEntry.VideoCameras).
        /// Расхождение — FAIL с именем загруженной записи (первый дубль связки).</summary>
        internal static void CheckVideo(E2eWalk walk, MainWindow window, CultureInfo inv, RecordEntry first)
        {
            var expected = first.HasVideo;
            var trackVideo = window.track?.Video != null;
            var flag = window.carrierState.VideoOk;
            var ok = expected == trackVideo && expected == flag;
            walk.StepGame("start-gate", "среда", ok, "признак видео после старта совпал с записью «"
                + first.Seq + "» (видео " + (expected ? "есть" : "нет") + ", режим сочетания)",
                ok ? null : "видео по каталогу " + (expected ? "есть" : "нет") + ", у трека видео "
                    + (trackVideo ? "есть" : "нет") + ", признак " + (flag ? "выставлен" : "не выставлен"));
        }
    }
}
