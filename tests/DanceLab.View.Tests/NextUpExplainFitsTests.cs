// T112z-e3-c: пояснение «Что потренировать» в поле содержания над рядом карточек:
// перенос строк, целиком, без многоточия при узком окне 1265 и обычном 1320; строка
// состояния остаётся подсказке жеста и голоса. Новый файл задачи (правило параллельных
// задач). Окно строится без окна приложения (StaRunner, как LayoutFits*Tests).

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;
using static DanceLab.View.Tests.LayoutFitsTargets;

namespace DanceLab.View.Tests
{
    /// <summary>Пояснение «Что потренировать» (ux-profiles 2, T112z-e3-c): длинный совет
    /// модели с примечанием переносится строками и целиком помещается над рядом карточек.</summary>
    public class NextUpExplainFitsTests
    {
        /// <summary>Подсказка по общему правилу с голосом (S84): литерал строки состояния
        /// при включённых способах (T112z-e3-a-b).</summary>
        private const string Hint = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду";

        /// <summary>Длинный совет модели с примечанием произвольной длины (T112z-e3-c).</summary>
        private const string Advice = "Танцуй «Локинг · базовая связка 3»: последняя попытка была вчера, и связка ещё не закрепилась. " +
            "Затем повтори «Локинг · продвинутая связка 3» и вернись к базовой: повторение через день держит процент точности.";
        private const string Note = "Модель загружается…";

        /// <summary>Экран «Что потренировать» с тремя вариантами и длинным советом:
        /// путь окна Show → SetRecommendations → SetAdvice (T103d2b).</summary>
        private static void Feed(PreGameChrome chrome)
        {
            chrome.Show(PreGameScreen.NextUp);
            var catalog = new List<DanceRef>
            {
                new DanceRef("seq-a", "lock", "Локинг", advanced: false, full: false, "3", 95.0, "Локинг · базовая связка 3"),
            };
            var picks = new List<Recommendation>
            {
                new Recommendation("seq-a", RecommendationReason.NextStep, 0.5, 3),
            };
            chrome.SetRecommendations(picks, catalog);
            chrome.SetAdvice(Advice, Note);
        }

        /// <summary>«Что потренировать» при ширине окна (T112z-e3-c): пояснение с переносом
        /// строк целиком (высота блока не меньше высоты полного текста), над рядом карточек,
        /// внутри площади; строка состояния — подсказка жеста и голоса.</summary>
        private static void ExplainFits(double width)
        {
            var status = string.Empty;
            var wrapsAndNotTrimmed = false; // перенос строк есть, многоточия нет
            var blockHeight = 0.0;
            var textHeight = 0.0;
            var blockRect = Rect.Empty;
            var cardRect = Rect.Empty;
            var rootSize = Size.Empty;
            var layout = BuildScreen(width, Feed, (chrome, root) =>
            {
                var block = Descendants(root).OfType<TextBlock>().First(b => b.Text == Advice + " · " + Note);
                status = chrome.StatusLineText; // внутри STA: свойства WPF
                wrapsAndNotTrimmed = block.TextWrapping == TextWrapping.Wrap && block.TextTrimming == TextTrimming.None;
                rootSize = new Size(root.ActualWidth, root.ActualHeight);
                // высота полного текста при той же ширине и шрифте: отдельное измерение
                var measure = new TextBlock
                {
                    Text = block.Text,
                    FontSize = block.FontSize,
                    FontFamily = block.FontFamily,
                    FontWeight = block.FontWeight,
                    TextWrapping = TextWrapping.Wrap,
                    Width = block.ActualWidth,
                };
                measure.Measure(new Size(block.ActualWidth, double.PositiveInfinity));
                textHeight = measure.DesiredSize.Height;
                blockHeight = block.ActualHeight;
                blockRect = block.TransformToAncestor(root).TransformBounds(new Rect(block.RenderSize));
                var card = chrome.profilesLibrary.NextUpRowButtons[0];
                cardRect = card.TransformToAncestor(root).TransformBounds(new Rect(card.RenderSize));
            });

            Assert.NotEmpty(status);
            Assert.Equal(Hint, status);
            Assert.True(wrapsAndNotTrimmed, "пояснение без переноса строк или с многоточием"); // T112z-e3-c
            Assert.True(blockHeight >= textHeight - 0.5, "блок ниже полного текста: блок "
                + blockHeight.ToString("0.0") + ", текст " + textHeight.ToString("0.0"));
            Assert.False(blockRect.IsEmpty, "пояснение не размечено");
            Assert.True(blockRect.Left >= -0.5 && blockRect.Right <= rootSize.Width + 0.5,
                "пояснение шире площади: " + blockRect.ToString() + " при " + rootSize.Width.ToString("0"));
            Assert.True(blockRect.Bottom <= cardRect.Top + 0.5, "пояснение налегает на ряд карточек: блок "
                + blockRect.ToString() + ", карточка " + cardRect.ToString());
        }

        /// <summary>Обычное окно 1320 на 780 (T112z-e3-c).</summary>
        [Fact]
        public void ExplainFits_Window1320()
        {
            ExplainFits(1320.0);
        }

        /// <summary>Узкое окно 1265 на 780 (T112z-e3-c): пояснение переносится строками
        /// и целиком помещается.</summary>
        [Fact]
        public void ExplainFits_Window1265()
        {
            ExplainFits(1265.0);
        }
    }
}
