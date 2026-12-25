// T111f8r: проверка текстов итоговой карточки FinalCardTexts (вынесены из
// Features/AttemptFeature.cs, T111f8 «Размеры файлов») без окна: карточка соло без оценки
// в игре и в отладке, с оценкой — итог, грубые ошибки, среднее покрытие и длительность;
// вдвоём — две колонки, игрок без оценки, длительность общая. Чистые функции — STA не нужен.

using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тексты итоговой карточки (T111f8r): таблица FinalCardTexts.Solo и
    /// FinalCardTexts.Duo по оценке, накопителям покрытия и длительности.</summary>
    public class FinalCardTextsTests
    {
        /// <summary>Оценка для фактов: итог 45,6% (формат «0» → «46%»), 3 грубые ошибки,
        /// покрытие последнего кадра 83,2%.</summary>
        private static AttemptScore Score() => new AttemptScore(0.9, 0.456, 3, 0.832, 0);

        /// <summary>Соло, без оценки, в игре: «Трек закончен», подсказка про сенсор, размер 32,
        /// пояснение про «Старт» и «К трекам».</summary>
        [Fact]
        public void Solo_NoScore_Game_ShowsSensorHint()
        {
            var card = FinalCardTexts.Solo(true, null, 0, 0, 125);
            Assert.Equal("Трек закончен", card.Title);
            Assert.Equal("Подключите сенсор, чтобы получить оценку", card.Total);
            Assert.Equal(32, card.TotalFontSize);
            Assert.Contains("«Старт»", card.Stats);
            Assert.Contains("«К трекам»", card.Stats);
        }

        /// <summary>Соло, без оценки, в отладке: «без оценки», размер 40, две строки статистики.</summary>
        [Fact]
        public void Solo_NoScore_Debug_ShowsNoScore()
        {
            var card = FinalCardTexts.Solo(false, null, 0, 0, 125);
            Assert.Equal("Трек закончен", card.Title);
            Assert.Equal("без оценки", card.Total);
            Assert.Equal(40, card.TotalFontSize);
            Assert.Equal(2, card.Stats.Split(new[] { Environment.NewLine }, StringSplitOptions.None).Length);
            Assert.Contains("Сенсор не видел танцора", card.Stats);
        }

        /// <summary>Соло с оценкой: «Трек пройден», итог с округлением «0», размер 72, грубые
        /// ошибки, среднее покрытие по накопителям (1,5 / 2 = 75%), длительность mm:ss.</summary>
        [Fact]
        public void Solo_WithScore_ShowsResult()
        {
            var card = FinalCardTexts.Solo(true, Score(), 1.5, 2, 125);
            Assert.Equal("Трек пройден", card.Title);
            Assert.Equal("46%", card.Total);
            Assert.Equal(72, card.TotalFontSize);
            Assert.Equal("Грубые ошибки: 3" + Environment.NewLine
                + "Покрытие: 75%" + Environment.NewLine
                + "Длительность: 02:05", card.Stats);
        }

        /// <summary>Среднее покрытие: при накопителях — coverageSum / coverageCount.</summary>
        [Fact]
        public void Solo_Coverage_MeanFromAccumulators()
        {
            var card = FinalCardTexts.Solo(false, Score(), 1.5, 2, 125);
            Assert.Contains("Покрытие: 75%", card.Stats);
        }

        /// <summary>Накопителей нет — покрытие последнего кадра (AttemptScore.Coverage).</summary>
        [Fact]
        public void Solo_Coverage_ZeroCount_FallsBackToScoreCoverage()
        {
            var card = FinalCardTexts.Solo(false, Score(), 0, 0, 125);
            Assert.Contains("Покрытие: 83%", card.Stats);
        }

        /// <summary>Вдвоём: две колонки — имена игроков, заголовки, итог в процентах,
        /// статистика (грубые ошибки и среднее покрытие).</summary>
        [Fact]
        public void Duo_TwoColumns_WithNamesAndPercents()
        {
            var runs = new List<IAttemptDuoRun>
            {
                new StubAttemptDuoRun { Name = "Аня", LastScore = Score(), CoverageSum = 1.5, CoverageCount = 2 },
                new StubAttemptDuoRun { Name = "Оля", LastScore = new AttemptScore(0.8, 0.72, 1, 0.5, 0), CoverageSum = 0.5, CoverageCount = 1 }
            };
            var card = FinalCardTexts.Duo(runs, 75);
            Assert.Equal(2, card.Columns.Count);
            Assert.Equal("Аня", card.Columns[0].Name);
            Assert.Equal("Оля", card.Columns[1].Name);
            Assert.Equal("Трек пройден", card.Columns[0].Title);
            Assert.Equal("Трек пройден", card.Columns[1].Title);
            Assert.Equal("46%", card.Columns[0].Big);
            Assert.Equal("72%", card.Columns[1].Big);
            Assert.Equal("Грубые ошибки: 3" + Environment.NewLine + "Покрытие: 75%", card.Columns[0].Stats);
            Assert.Equal("Грубые ошибки: 1" + Environment.NewLine + "Покрытие: 50%", card.Columns[1].Stats);
        }

        /// <summary>Игрок пары без оценки — «Трек закончен» и «Игрока не видели».</summary>
        [Fact]
        public void Duo_NoScorePlayer_ShowsNotSeen()
        {
            var runs = new List<IAttemptDuoRun>
            {
                new StubAttemptDuoRun { Name = "Аня" },
                new StubAttemptDuoRun { Name = "Оля" }
            };
            var card = FinalCardTexts.Duo(runs, 75);
            Assert.Equal("Трек закончен", card.Columns[0].Title);
            Assert.Equal("Игрока не видели", card.Columns[0].Big);
            Assert.Equal("Трек закончен", card.Columns[1].Title);
            Assert.Equal("Игрока не видели", card.Columns[1].Big);
        }

        /// <summary>Длительность вдвоём общая: одна строка на карточку, формат mm:ss.</summary>
        [Fact]
        public void Duo_Duration_Common()
        {
            var runs = new List<IAttemptDuoRun>
            {
                new StubAttemptDuoRun { Name = "Аня" },
                new StubAttemptDuoRun { Name = "Оля" }
            };
            var card = FinalCardTexts.Duo(runs, 75);
            Assert.Equal("Длительность: 01:15", card.Duration);
        }
    }
}
