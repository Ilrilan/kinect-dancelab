// T111f8sl25: проверка вынесенного экрана «История» (HistoryScreen) без окна: новые
// попытки сверху, зажим страницы, строка состояния, цели строк-карточек, листание.
// Поток STA (StaRunner), как в FlowProfilesButtonsTests.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Экран «История» (T111f8sl25): сортировка попыток, страницы по пять,
    /// строки-карточки с целями записи, листание.</summary>
    public class HistoryScreenTests
    {
        /// <summary>Запись вызовов рамки: строка состояния и цели строк-карточек.</summary>
        private sealed class Recorder
        {
            public int StatusCalls;
            public string StatusText = string.Empty;
            public readonly List<string> RowTexts = new List<string>();
            public readonly List<Button> RowButtons = new List<Button>();
            public readonly List<string> RowTargets = new List<string>();
        }

        private static HistoryScreen MakeScreen(Recorder rec)
        {
            return new HistoryScreen(
                new Grid(),
                new List<FrameworkElement?>(),
                new List<Button>(),
                _ => { },
                (_, _) => { },
                (_, _) => { },
                (_, _, _, _) => { },
                text => { rec.StatusCalls++; rec.StatusText = text; },
                (text, _, target) => { rec.RowTargets.Add(target); return new Button(); },
                rec.RowTexts,
                rec.RowButtons);
        }

        private static AttemptRecord Attempt(DateTime t, string seq)
        {
            return new AttemptRecord(t, seq, "Локинг", "базовая связка", "3", "Локинг · базовая связка 3",
                0.72, 4, 0.86, 95.0, 1.2, done: true);
        }

        private static List<AttemptRecord> SevenAttempts()
        {
            var attempts = new List<AttemptRecord>();
            for (var i = 0; i < 7; i++)
            {
                attempts.Add(Attempt(new DateTime(2026, 12, 1, 10, 0, 0).AddMinutes(i), "s" + i.ToString(CultureInfo.InvariantCulture)));
            }

            return attempts;
        }

        /// <summary>Новые попытки сверху (S5, T103d2b), независимо от порядка присылки.</summary>
        [Fact]
        public void Rebuild_SortsNewestFirst()
        {
            StaRunner.Run(() =>
            {
                var older = Attempt(new DateTime(2026, 12, 1, 10, 0, 0), "seq1");
                var newer = Attempt(new DateTime(2026, 12, 20, 10, 0, 0), "seq2");
                var rec = new Recorder();
                var page = MakeScreen(rec).Rebuild(new[] { older, newer }, 0, 5);
                Assert.Equal(0, page);
                Assert.Equal(2, rec.RowTexts.Count);
                Assert.Equal(HistoryTexts.HistoryRowText(newer), rec.RowTexts[0]);
                Assert.Equal(HistoryTexts.HistoryRowText(older), rec.RowTexts[1]);
                Assert.Equal(2, rec.RowButtons.Count);
            });
        }

        /// <summary>Страница за концом списка зажимается на последнюю; строка состояния
        /// считает попытки и страницы.</summary>
        [Fact]
        public void Rebuild_ClampsPageAndCountsInStatusLine()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var page = MakeScreen(rec).Rebuild(SevenAttempts(), 3, 5);
                Assert.Equal(1, page);
                Assert.Equal(2, rec.RowTexts.Count);
                Assert.Equal("Попыток 7 · страница 2 из 2", rec.StatusText);
            });
        }

        /// <summary>Каждая строка-карточка ведёт на карточку записи своей попытки.</summary>
        [Fact]
        public void Rebuild_DeclaresRowTargets()
        {
            StaRunner.Run(() =>
            {
                var older = Attempt(new DateTime(2026, 12, 1, 10, 0, 0), "seq1");
                var newer = Attempt(new DateTime(2026, 12, 20, 10, 0, 0), "seq2");
                var rec = new Recorder();
                MakeScreen(rec).Rebuild(new[] { older, newer }, 0, 5);
                Assert.Equal(new[] { Targets.RecordOpen("seq2"), Targets.RecordOpen("seq1") }, rec.RowTargets);
            });
        }

        /// <summary>Шаг внутри списка перестраивает экран.</summary>
        [Fact]
        public void Turn_WithinBoundsRebuilds()
        {
            StaRunner.Run(() =>
            {
                var rec = new Recorder();
                var screen = MakeScreen(rec);
                Assert.Equal(1, screen.Turn(SevenAttempts(), 0, 1, 5));
                Assert.Equal(1, rec.StatusCalls);
                Assert.Equal("Попыток 7 · страница 2 из 2", rec.StatusText);
            });
        }

        /// <summary>Шаг за границей списка не перестраивает экран.</summary>
        [Fact]
        public void Turn_OutOfBoundsKeepsPage()
        {
            StaRunner.Run(() =>
            {
                var attempts = SevenAttempts();
                var rec = new Recorder();
                var screen = MakeScreen(rec);
                Assert.Equal(0, screen.Turn(attempts, 0, -1, 5));
                Assert.Equal(1, screen.Turn(attempts, 1, 1, 5));
                Assert.Equal(0, rec.StatusCalls); // оба шага без перестройки
            });
        }

        /// <summary>Тексты и кнопки строк пересобираются при повторной перестройке.</summary>
        [Fact]
        public void Rebuild_ClearsRowListsBetweenBuilds()
        {
            StaRunner.Run(() =>
            {
                var older = Attempt(new DateTime(2026, 12, 1, 10, 0, 0), "seq1");
                var newer = Attempt(new DateTime(2026, 12, 20, 10, 0, 0), "seq2");
                var rec = new Recorder();
                var screen = MakeScreen(rec);
                screen.Rebuild(new[] { older, newer }, 0, 5);
                screen.Rebuild(new[] { older, newer }, 0, 5);
                Assert.Equal(2, rec.RowTexts.Count);
                Assert.Equal(2, rec.RowButtons.Count);
            });
        }
    }
}
