// T112s-c6h: проверки настоящих операций окна PreGameChrome (ClearContent, ShowProfileCard,
// ShowNameEditor, HighlightRecordSpeed, MarkCameraButtonSelected, SetStatusHintText,
// ClearStatusHintInlines) на настоящих элементах WPF без создания окна (StaRunner.Run).

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Операции PreGameChrome для IProfileContentHost и IPreGameCardHost (T112s-c6h):
    /// настоящие элементы WPF в STA-потоке без окна.</summary>
    public class PreGameChromeContentTests
    {
        private static List<T> Descendants<T>(DependencyObject root) where T : DependencyObject
        {
            var items = new List<T>();
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is T item)
                {
                    items.Add(item);
                }

                items.AddRange(Descendants<T>(child));
            }

            return items;
        }

        private static Color SolidColor(Color color) => Assert.IsType<SolidColorBrush>(GameStyle.Solid(color)).Color;

        /// <summary>(a) Два вызова ShowProfileCard дают в ContentPanel один элемент: Border,
        /// внутри StackPanel и TextBlock с именем, цвет кисти равен цвету из hex.</summary>
        [Fact]
        public void ShowProfileCard_CalledTwice_KeepsSingleCardWithNameColorAndSummary()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.ClearContent();
                chrome.ShowProfileCard("Алиса", "#7FD3FF", "Мерки: первый");
                chrome.ShowProfileCard("Борис", "#FFC24A", "Мерки: второй");
                var border = Assert.IsType<Border>(Assert.Single(chrome.ContentPanel.Children));
                var column = Assert.IsType<StackPanel>(border.Child);
                Assert.Equal(2, column.Children.Count);
                var nameBlock = Assert.IsType<TextBlock>(column.Children[0]);
                Assert.Equal("Борис", nameBlock.Text);
                var brush = Assert.IsType<SolidColorBrush>(nameBlock.Foreground);
                Assert.Equal((Color)ColorConverter.ConvertFromString("#FFC24A"), brush.Color);
                var summaryBlock = Assert.IsType<TextBlock>(column.Children[1]);
                Assert.Equal("Мерки: второй", summaryBlock.Text);
            });
        }

        /// <summary>(b) Два вызова ShowNameEditor с очисткой между ними дают одну колонку в
        /// ContentPanel, поле редактора ровно в одной рамке (отвязано от прежней), MinWidth
        /// равен 0.6 * LayoutHeight.</summary>
        [Fact]
        public void ShowNameEditor_CalledTwice_SingleColumnAndBorderWithExpectedMinWidth()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.ClearContent();
                chrome.ShowNameEditor("Первый");
                var firstBorder = Assert.Single(Descendants<Border>(chrome.ContentPanel), b => b.Child is TextBox);
                chrome.ClearContent();
                chrome.ShowNameEditor("Второй");
                var column = Assert.IsType<StackPanel>(Assert.Single(chrome.ContentPanel.Children));
                Assert.Null(firstBorder.Child);
                var fieldBorder = Assert.Single(Descendants<Border>(column), b => b.Child is TextBox);
                Assert.Same(chrome.editorNameField, fieldBorder.Child);
                Assert.Equal(0.6 * chrome.LayoutHeight, chrome.editorNameField!.MinWidth);
                Assert.Equal(HorizontalAlignment.Stretch, chrome.editorNameField.HorizontalAlignment);
                var measures = Assert.IsType<TextBlock>(column.Children[2]);
                Assert.Equal("Второй", measures.Text);
            });
        }

        /// <summary>(b2) Без поля редактора ShowNameEditor выходит без исключения и не добавляет колонку.</summary>
        [Fact]
        public void ShowNameEditor_WithoutEditorNameField_DoesNothing()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.editorNameField = null;
                chrome.ShowNameEditor("Мерок появятся после входа");
                Assert.Empty(chrome.ContentPanel.Children);
            });
        }

        /// <summary>(c) ClearContent очищает Children, списки строк и подпись строки.</summary>
        [Fact]
        public void ClearContent_ClearsChildrenRowsAndRowLabel()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.ContentPanel.Children.Add(new TextBlock { Text = "x" });
                chrome.contentRowElements.Add(new TextBlock { Text = "r" });
                chrome.contentRowButtons.Add(new Button());
                chrome.contentRowLabel = new TextBlock { Text = "Исполнение 1 из 2" };
                chrome.ClearContent();
                Assert.Empty(chrome.ContentPanel.Children);
                Assert.Empty(chrome.contentRowElements);
                Assert.Empty(chrome.contentRowButtons);
                Assert.Null(chrome.contentRowLabel);
            });
        }

        /// <summary>(d) HighlightRecordSpeed(1.5) выделяет только кнопку со ступенью 1.5.</summary>
        [Fact]
        public void HighlightRecordSpeed_HighlightsOnlyMatchingStep()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.SetRecord(new RecordEntry("gLO_sBM_cAll_d14", "LO", advanced: false, typeNo: "14", source: "smpl"));
                chrome.SetSpeed(1.0);
                chrome.Show(PreGameScreen.Record);
                chrome.HighlightRecordSpeed(1.5);
                var accent = SolidColor(GameStyle.AccentColor);
                var idle = SolidColor(GameStyle.ButtonColor);
                Assert.Equal(PreGameTargetTables.RecordSpeedSteps.Length + 2, chrome.bandButtons.Count);
                for (var i = 0; i < PreGameTargetTables.RecordSpeedSteps.Length; i++)
                {
                    var actual = Assert.IsType<SolidColorBrush>(chrome.bandButtons[i].Background).Color;
                    var expected = Math.Abs(PreGameTargetTables.RecordSpeedSteps[i].Speed - 1.5) <= 0.01 ? accent : idle;
                    Assert.Equal(expected, actual);
                }
            });
        }

        /// <summary>(e) MarkCameraButtonSelected(n) выделяет только кнопку с номером n.</summary>
        [Fact]
        public void MarkCameraButtonSelected_HighlightsOnlyMatchingNumber()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.SetViewCamera("c02", 9, gameForm: true);
                chrome.Show(PreGameScreen.Camera);
                chrome.MarkCameraButtonSelected(4);
                var accent = SolidColor(GameStyle.AccentColor);
                var idle = SolidColor(GameStyle.ButtonColor);
                Assert.Equal(5, chrome.bandButtons.Count);
                for (var n = 1; n <= 5; n++)
                {
                    var actual = Assert.IsType<SolidColorBrush>(chrome.bandButtons[n - 1].Background).Color;
                    Assert.Equal(n == 4 ? accent : idle, actual);
                }
            });
        }

        /// <summary>(f) SetStatusHintText пишет текст и заполняет Inlines; ClearStatusHintInlines
        /// очищает Inlines (в WPF .NET 4.8 без окна чтение hint.Text сразу после Inlines.Clear
        /// возвращает повреждённую строку, поэтому очистку проверяем по пустоте Inlines).</summary>
        [Fact]
        public void StatusHint_SetTextAndClearInlines_UpdatesTextBlock()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.SetStatusHintText("проба");
                var hint = Assert.Single(Assert.IsAssignableFrom<Grid>(chrome.Root).Children.OfType<TextBlock>(), tb => tb.Text == "проба");
                Assert.Equal("проба", chrome.StatusLineText);
                chrome.SetStatusHintText("Ракурс 1 из 2");
                Assert.Equal("Ракурс 1 из 2", hint.Text);
                Assert.Equal("Ракурс 1 из 2", chrome.StatusLineText);
                Assert.True(hint.Inlines.Count >= 1);
                hint.Inlines.Add(new Run(" доп."));
                Assert.True(hint.Inlines.Count >= 2);
                chrome.ClearStatusHintInlines();
                Assert.Empty(hint.Inlines);
            });
        }
    }
}
