// T112z-e3-c: пояснение «Что потренировать» в поле содержания над рядом карточек:
// перенос строк; целиком, если влезает в место над рядом, иначе обрезка с многоточием; строка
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
    /// <summary>Пояснение «Что потренировать» (ux-profiles 2, T112z-e3-c): показывается
    /// целиком, если влезает в место над рядом карточек, иначе обрезка с многоточием.</summary>
    public class NextUpExplainFitsTests
    {
        /// <summary>Подсказка по общему правилу с голосом (S84): литерал строки состояния
        /// при включённых способах (T112z-e3-a-b).</summary>
        private const string Hint = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду";

        /// <summary>Длинный совет модели с примечанием произвольной длины (T112z-e3-c).</summary>
        private const string Advice = "Танцуй «Локинг · базовая связка 3»: последняя попытка была вчера, и связка ещё не закрепилась. " +
            "Затем повтори «Локинг · продвинутая связка 3» и вернись к базовой: повторение через день держит процент точности.";
        private const string Note = "Модель загружается…";

        /// <summary>Совет длиннее тестового, около 400 знаков (довесок T112z-e3-c-b):
        /// не помещается в свободное место над рядом — обрезка с многоточием.</summary>
        private const string LongAdvice = "Танцуй «Локинг · базовая связка 3»: последняя попытка была вчера, и связка ещё не закрепилась. " +
            "Затем повтори «Локинг · продвинутая связка 3» и вернись к базовой: повторение через день держит процент точности. " +
            "После связки потанцуй полный танец в среднем темпе: он показывает, что из связки уже живёт в танце целиком. " +
            "Заверши круг повторением первой связки на следующий день, чтобы закрепить её в мышечной памяти тела.";

        /// <summary>Варианты и совет в chrome без показа экрана (T103d2b): общий корм двух путей.</summary>
        private static void FeedContent(PreGameChrome chrome, string advice)
        {
            var catalog = new List<DanceRef>
            {
                new DanceRef("seq-a", "lock", "Локинг", advanced: false, full: false, "3", 95.0, "Локинг · базовая связка 3"),
            };
            var picks = new List<Recommendation>
            {
                new Recommendation("seq-a", RecommendationReason.NextStep, 0.5, 3),
            };
            chrome.SetRecommendations(picks, catalog);
            chrome.SetAdvice(advice, Note);
        }

        /// <summary>Экран «Что потренировать» с длинным советом: путь окна
        /// Show → SetRecommendations → SetAdvice (T103d2b).</summary>
        private static void Feed(PreGameChrome chrome)
        {
            chrome.Show(PreGameScreen.NextUp);
            FeedContent(chrome, Advice);
        }

        /// <summary>Экран с длинным советом (довесок T112z-e3-c-b): тот же путь окна.</summary>
        private static void FeedLong(PreGameChrome chrome)
        {
            chrome.Show(PreGameScreen.NextUp);
            FeedContent(chrome, LongAdvice);
        }

        /// <summary>Вход с уже сохранённым советом (довесок T112z-e3-c-b): совет и варианты
        /// заданы до Show, затем Show — путь RebuildNextUp, текст ставит сборка экрана.</summary>
        private static void FeedBeforeShow(PreGameChrome chrome)
        {
            FeedContent(chrome, Advice);
            chrome.Show(PreGameScreen.NextUp);
        }

        /// <summary>«Что потренировать» при ширине окна (T112z-e3-c): пояснение с переносом
        /// строк целиком (высота блока не меньше высоты полного текста), над рядом карточек,
        /// внутри площади; строка состояния — подсказка жеста и голоса. Длинный совет
        /// (довесок T112z-e3-c-b): блок ограничен свободным местом над рядом, текст обрезан
        /// с многоточием в последней видимой строке, ряд карточек не сдвигается.</summary>
        private static void ExplainFits(double width, string advice, Action<PreGameChrome> feed, bool trimmed)
        {
            var status = string.Empty;
            var wraps = false; // перенос строк есть
            var trimming = TextTrimming.None;
            var maxHeight = 0.0;
            var blockHeight = 0.0;
            var textHeight = 0.0;
            var cards = 0;
            var blockRect = Rect.Empty;
            var cardRect = Rect.Empty;
            var rootSize = Size.Empty;
            BuildScreen(width, feed, (chrome, root) =>
            {
                var block = Descendants(root).OfType<TextBlock>().First(b => b.Text == advice + " · " + Note);
                status = chrome.StatusLineText; // внутри STA: свойства WPF
                wraps = block.TextWrapping == TextWrapping.Wrap;
                trimming = block.TextTrimming;
                maxHeight = block.MaxHeight;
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
                cards = chrome.profilesLibrary.NextUpRowButtons.Count;
            });

            Assert.NotEmpty(status);
            Assert.Equal(Hint, status);
            Assert.True(wraps, "пояснение без переноса строк"); // T112z-e3-c
            Assert.False(blockRect.IsEmpty, "пояснение не размечено");
            Assert.True(blockRect.Left >= -0.5 && blockRect.Right <= rootSize.Width + 0.5,
                "пояснение шире площади: " + blockRect.ToString() + " при " + rootSize.Width.ToString("0"));
            Assert.True(blockRect.Bottom <= cardRect.Top + 0.5, "пояснение налегает на ряд карточек: блок "
                + blockRect.ToString() + ", карточка " + cardRect.ToString());
            if (trimmed) // довесок T112z-e3-c-b: длинный совет обрезан, ряд на месте
            {
                Assert.Equal(TextTrimming.CharacterEllipsis, trimming);
                Assert.True(maxHeight > 0 && blockHeight <= maxHeight + 0.5, "блок выше свободного места над рядом: блок "
                    + blockHeight.ToString("0.0") + ", предел " + maxHeight.ToString("0.0"));
                Assert.True(textHeight > blockHeight + 0.5, "текст не обрезан: блок "
                    + blockHeight.ToString("0.0") + ", полный текст " + textHeight.ToString("0.0"));
                Assert.Equal(1, cards); // ряд карточек собран
                // ряд не сдвинут и не перекрыт (T112z-e3-d): положение и размер ряда при
                // совете LongAdvice равны положению и размеру при базовом совете Advice
                Assert.Equal(BaseAdviceCardRect(width), cardRect);
            }
            else
            {
                Assert.True(blockHeight >= textHeight - 0.5, "блок ниже полного текста: блок "
                    + blockHeight.ToString("0.0") + ", текст " + textHeight.ToString("0.0"));
            }
        }

        /// <summary>Границы ряда карточек при базовом совете Advice (T112z-e3-d): эталон для
        /// сравнения с длинным советом LongAdvice — ряд не сдвигается и не перекрывается.</summary>
        private static Rect BaseAdviceCardRect(double width)
        {
            var rect = Rect.Empty;
            BuildScreen(width, Feed, (chrome, root) =>
            {
                var card = chrome.profilesLibrary.NextUpRowButtons[0];
                rect = card.TransformToAncestor(root).TransformBounds(new Rect(card.RenderSize));
            });

            return rect;
        }

        /// <summary>Обычное окно 1320 на 780 (T112z-e3-c).</summary>
        [Fact]
        public void ExplainFits_Window1320()
        {
            ExplainFits(1320.0, Advice, Feed, trimmed: false);
        }

        /// <summary>Узкое окно 1265 на 780 (T112z-e3-c): пояснение переносится строками
        /// и целиком помещается.</summary>
        [Fact]
        public void ExplainFits_Window1265()
        {
            ExplainFits(1265.0, Advice, Feed, trimmed: false);
        }

        /// <summary>Вход с уже сохранённым советом (довесок T112z-e3-c-b): совет задан до
        /// Show, затем Show — пояснение стоит над рядом карточек и видно целиком.</summary>
        [Fact]
        public void ExplainFits_AdviceSavedBeforeShow_Window1320()
        {
            ExplainFits(1320.0, Advice, FeedBeforeShow, trimmed: false);
        }

        /// <summary>Длинный совет (около 400 знаков) при обычном окне 1320 на 780
        /// (довесок T112z-e3-c-b): блок ограничен свободным местом над рядом, текст
        /// обрезан с многоточием в последней видимой строке, ряд карточек на месте.</summary>
        [Fact]
        public void ExplainTrims_LongAdvice_Window1320()
        {
            ExplainFits(1320.0, LongAdvice, FeedLong, trimmed: true);
        }

        /// <summary>Длинный совет (около 400 знаков) при узком окне 1265 на 780
        /// (довесок T112z-e3-c-b): то же.</summary>
        [Fact]
        public void ExplainTrims_LongAdvice_Window1265()
        {
            ExplainFits(1265.0, LongAdvice, FeedLong, trimmed: true);
        }
    }
}
