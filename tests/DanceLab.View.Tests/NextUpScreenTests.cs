// T111f8sl25: проверка вынесенного экрана «Что потренировать» (NextUpScreen) без окна:
// названия строк по каталогу, запуск модели только с вариантами, зажим страницы,
// листание, строка состояния с советом модели. Поток STA (StaRunner).

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Экран «Что потренировать» (T111f8sl25): строки рекомендаций, раздел
    /// модели, страницы по пять; пояснение над рядом и строка состояния-подсказка
    /// (T112z-e3-c).</summary>
    public class NextUpScreenTests
    {
        /// <summary>Подсказка по общему правилу с голосом (S84): литерал строки состояния
        /// «Что потренировать» при включённых способах (T112z-e3-a-b).</summary>
        private const string Hint = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду";

        /// <summary>Запись вызовов рамки: строка состояния, раздел модели, цели строк.</summary>
        private sealed class Recorder
        {
            public int StatusCalls;
            public string StatusText = string.Empty;
            public int SectionShownCalls;
            public int UpdateCalls;
            public readonly Grid Panel = new Grid(); // поле содержания: пояснение читает Explanation
            public readonly List<string> RowTexts = new List<string>();
            public readonly List<Button> RowButtons = new List<Button>();
            public readonly List<string> RowTargets = new List<string>();
        }

        /// <summary>Текст пояснения над рядом из поля содержания; блока нет — пусто.</summary>
        private static string Explanation(Recorder rec)
        {
            return rec.Panel.Children.OfType<TextBlock>().FirstOrDefault()?.Text ?? string.Empty;
        }

        private static NextUpScreen MakeScreen(Recorder rec)
        {
            return new NextUpScreen(
                rec.Panel,
                new List<FrameworkElement?>(),
                new List<Button>(),
                _ => { },
                (_, _) => { },
                (_, _) => { },
                (_, _, _, _) => { },
                text => { rec.StatusCalls++; rec.StatusText = text; },
                () => Hint,
                (text, _, target) => { rec.RowTargets.Add(target); return new Button(); },
                () => 780.0,
                rec.RowButtons,
                rec.RowTexts,
                () => rec.SectionShownCalls++,
                () => rec.UpdateCalls++);
        }

        private static Recommendation Pick(string seq)
        {
            return new Recommendation(seq, RecommendationReason.NextStep, 0.5, 3);
        }

        private static DanceRef Dance(string seq)
        {
            return new DanceRef(seq, "lock", "Локинг", advanced: false, full: false, "3", 95.0, "Локинг · базовая связка 3");
        }

        private static List<Recommendation> SixPicks()
        {
            var picks = new List<Recommendation>();
            for (var i = 0; i < 6; i++)
            {
                picks.Add(Pick("p" + i.ToString(CultureInfo.InvariantCulture)));
            }

            return picks;
        }

        /// <summary>Названия строк: полный титул даёт танец каталога, без каталога — только выбор.</summary>
        [Fact]
        public void Rebuild_FillsRowTextsFromCatalog()
        {
            StaRunner.Run(() =>
            {
                var pickA = Pick("seq-a");
                var pickB = Pick("seq-b");
                var catalog = new List<DanceRef> { Dance("seq-b") };
                var rec = new Recorder();
                var page = MakeScreen(rec).Rebuild(new[] { pickA, pickB }, catalog, 0, 5);
                Assert.Equal(0, page);
                Assert.Equal(HistoryTexts.RecommendRowText(pickA, null), rec.RowTexts[0]);
                Assert.Equal(HistoryTexts.RecommendRowText(pickB, catalog[0]), rec.RowTexts[1]);
                Assert.Equal(new[] { Targets.RecommendOpen("seq-a"), Targets.RecommendOpen("seq-b") }, rec.RowTargets);
            });
        }

        /// <summary>Раздел модели запускается только при вариантах; строка состояния
        /// обновляется всегда.</summary>
        [Fact]
        public void Rebuild_RunsModelSectionOnlyWithPicks()
        {
            StaRunner.Run(() =>
            {
                var catalog = new List<DanceRef>();
                var withPicks = new Recorder();
                MakeScreen(withPicks).Rebuild(new[] { Pick("seq-a") }, catalog, 0, 5);
                Assert.Equal(1, withPicks.SectionShownCalls);
                Assert.Equal(1, withPicks.UpdateCalls);
                var empty = new Recorder();
                MakeScreen(empty).Rebuild(Array.Empty<Recommendation>(), catalog, 0, 5);
                Assert.Equal(0, empty.SectionShownCalls);
                Assert.Equal(1, empty.UpdateCalls);
            });
        }

        /// <summary>Страница за концом списка зажимается на последнюю.</summary>
        [Fact]
        public void Rebuild_ClampsPageBeyondEnd()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var page = MakeScreen(rec).Rebuild(SixPicks(), new List<DanceRef>(), 2, 5);
                Assert.Equal(1, page);
                Assert.Single(rec.RowTexts);
            });
        }

        /// <summary>Шаг внутри списка перестраивает экран.</summary>
        [Fact]
        public void Turn_WithinBoundsRebuilds()
        {
            StaRunner.Run(() =>
            {
                var picks = SixPicks();
                var catalog = new List<DanceRef>();
                var rec = new Recorder();
                var screen = MakeScreen(rec);
                Assert.Equal(1, screen.Turn(picks, catalog, 0, 1, 5));
                Assert.Equal(1, rec.UpdateCalls);
            });
        }

        /// <summary>Шаг за границей списка не перестраивает экран.</summary>
        [Fact]
        public void Turn_OutOfBoundsKeepsPage()
        {
            StaRunner.Run(() =>
            {
                var picks = SixPicks();
                var catalog = new List<DanceRef>();
                var rec = new Recorder();
                var screen = MakeScreen(rec);
                Assert.Equal(0, screen.Turn(picks, catalog, 0, -1, 5));
                Assert.Equal(1, screen.Turn(picks, catalog, 1, 1, 5)); // страниц 2, шаг за конец — страница осталась
                Assert.Equal(0, rec.UpdateCalls); // оба шага без перестройки
            });
        }

        /// <summary>Без вариантов пояснение зовёт станцевать любой танец в поле содержания;
        /// строка состояния — подсказка жеста и голоса (ux-profiles 2, T112z-e3-c).</summary>
        [Fact]
        public void UpdateStatusLine_FallbackWhenEmpty()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var screen = MakeScreen(rec);
                screen.Rebuild(Array.Empty<Recommendation>(), new List<DanceRef>(), 0, 5); // экран собран — пояснение на месте
                screen.UpdateStatusLine(Array.Empty<Recommendation>(), "Совет модели", "примечание");
                Assert.Equal("Пока нечего посоветовать: станцуйте любой танец", Explanation(rec));
                Assert.Equal(Hint, rec.StatusText);
            });
        }

        /// <summary>С вариантами пояснение показывает совет модели и примечание под ним;
        /// ответ модели обновляет текст на месте, строка состояния — подсказка (T112z-e3-c).</summary>
        [Fact]
        public void UpdateStatusLine_AdviceWithOptionalNote()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var screen = MakeScreen(rec);
                var picks = new[] { Pick("seq-a") };
                screen.Rebuild(picks, new List<DanceRef>(), 0, 5); // экран собран — пояснение на месте
                screen.UpdateStatusLine(picks, "Совет модели", null);
                Assert.Equal("Совет модели", Explanation(rec));
                screen.UpdateStatusLine(picks, "Совет модели", "Модель загружается…");
                Assert.Equal("Совет модели · Модель загружается…", Explanation(rec));
                Assert.Equal(Hint, rec.StatusText);
            });
        }
    }
}
