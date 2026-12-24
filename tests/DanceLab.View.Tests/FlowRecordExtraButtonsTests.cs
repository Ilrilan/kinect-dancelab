// T111f5d2z1 (цели жеста вне a2): безоконные проверки кнопок-выборов семейства записи,
// ставших командами таблицы (specs/player/trial-architecture.md, T111f5d2z1): кнопка стиля
// объявляет Record.Genre:<код>, вкладки класса — Record.ClassBasic/Advanced/Full,
// «Второй ›» — Camera.SecondRow, «Один»/«Вдвоём» — Players.Count:1/2; у всех переведённых
// кнопок нет жест-действия и своего обработчика; «‹»/«›» без соседа — выключенные кнопки
// без команды и без действия. Помощники те же, что в FlowRecordButtonsTests; экраны
// строятся в потоке STA без окна (StaRunner).

using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Кнопки-выборы семейства записи (T111f5d2z1): команда FlowDecl вместо
    /// локального обработчика и действия жеста; стрелки без соседа без команды.</summary>
    public class FlowRecordExtraButtonsTests
    {
        /// <summary>Запись каталога для карточки (S145): конструктор без носителя.</summary>
        private static RecordEntry Entry(string seq, string typeNo = "14")
        {
            return new RecordEntry(seq, "LO", advanced: false, typeNo: typeNo, source: "smpl");
        }

        /// <summary>Кнопки-цели под корнем вида: Tag «band-target», в порядке дерева.</summary>
        private static IEnumerable<Button> BandButtons(DependencyObject root)
        {
            var count = VisualTreeHelper.GetChildrenCount(root);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is Button button && (button.Tag as string) == "band-target")
                {
                    yield return button;
                }

                foreach (var nested in BandButtons(child))
                {
                    yield return nested;
                }
            }
        }

        /// <summary>Надпись кнопки: содержимое-надпись или первая строка содержимого-колонки.</summary>
        private static string? TextOf(Button button)
        {
            if (button.Content is TextBlock label)
            {
                return label.Text;
            }

            return button.Content is System.Windows.Controls.Panel panel
                ? panel.Children.OfType<TextBlock>().FirstOrDefault()?.Text
                : null;
        }

        /// <summary>Кнопка полосы по надписи; отсутствие — отказ факта.</summary>
        private static Button ButtonByText(PreGameChrome chrome, string text)
        {
            var found = BandButtons(chrome.GestureRoot!).FirstOrDefault(b => TextOf(b) == text);
            Assert.True(found != null, "Кнопка полосы не найдена: " + text);
            return found!;
        }

        /// <summary>Кнопка несёт команду Press с целью target и не имеет жест-действия.</summary>
        private static void AssertCommand(Button button, string target)
        {
            Assert.Equal(CommandKind.Press, FlowDecl.GetKind(button));
            Assert.Equal(target, FlowDecl.GetTarget(button));
            Assert.Null(Gesture.GetAction(button));
        }

        /// <summary>Кнопка без команды и без жест-действия (T111f5d2z1: стрелка без соседа).</summary>
        private static void AssertNoCommandAndAction(Button button)
        {
            Assert.Null(FlowDecl.GetKind(button));
            Assert.Null(FlowDecl.GetTarget(button));
            Assert.Null(Gesture.GetAction(button));
        }

        /// <summary>1. «Стиль»: кнопка стиля объявляет Record.Genre:<код> этого стиля.</summary>
        [Fact]
        public void StylesScreen_GenreButtons_Commands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Styles);
                var codes = RecordCatalog.GenreOrder;
                var titles = chrome.StyleButtonTitles;
                Assert.True(titles.Count > 0, "кнопки стилей показаны");
                for (var i = 0; i < titles.Count; i++)
                {
                    AssertCommand(ButtonByText(chrome, titles[i]), Targets.RecordGenre(codes[i]));
                }
            });
        }

        /// <summary>2. «Записи»: три непустые вкладки класса объявляют Record.ClassBasic,
        /// Record.ClassAdvanced и Record.ClassFull.</summary>
        [Fact]
        public void RecordsScreen_ClassTabs_Commands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Records);
                chrome.SetRecords(new List<RecordEntry>
                {
                    Entry("gLO_sBM_cAll_d14", "14"),
                    Entry("gLO_sBM_cAll_d15", "15"),
                    new RecordEntry("gLO_sFM_cAll_d30", "LO", advanced: true, typeNo: "30", source: "smpl"),
                    new RecordEntry("fLO052", "LO", advanced: false, typeNo: "052", source: "fd", full: true),
                }, "LO");
                AssertCommand(ButtonByText(chrome, "Базовые 2"), Targets.RecordClassBasic);
                AssertCommand(ButtonByText(chrome, "Продвинутые 1"), Targets.RecordClassAdvanced);
                AssertCommand(ButtonByText(chrome, "Полные 1"), Targets.RecordClassFull);
            });
        }

        /// <summary>3. «Ракурсы эталона» (экран Views): «Второй ›» объявляет Camera.SecondRow.</summary>
        [Fact]
        public void ViewsScreen_SecondRowButton_Command()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.SetViewsState(2, "c03");
                chrome.Show(PreGameScreen.Views);
                AssertCommand(ButtonByText(chrome, "Второй ›"), Targets.CameraSecondRow);
            });
        }

        /// <summary>4. Карточка записи парного танца: «Один» и «Вдвоём» объявляют
        /// Players.Count:1 и Players.Count:2.</summary>
        [Fact]
        public void RecordScreen_PlayersCountButtons_Commands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Record);
                chrome.SetRecord(Entry("gLO_sBM_cAll_d14"));
                chrome.SetPlayersSwitch(true, 1);
                AssertCommand(ButtonByText(chrome, "Один"), Targets.PlayersCount(1));
                AssertCommand(ButtonByText(chrome, "Вдвоём"), Targets.PlayersCount(2));
            });
        }

        /// <summary>5. «‹» без предыдущего: выключена, без команды и без действия.</summary>
        [Fact]
        public void TakeRow_WithoutPrev_PrevNoCommandNoAction()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Record);
                chrome.SetRecord(Entry("gLO_sBM_cAll_d14"));
                chrome.SetTakes(
                    new List<RecordEntry> { Entry("gLO_sBM_cAll_d14"), Entry("gLO_sBM_cAll_d15") },
                    Entry("gLO_sBM_cAll_d14"));
                var prev = ButtonByText(chrome, "‹");
                AssertNoCommandAndAction(prev);
                Assert.False(prev.IsEnabled, "«‹» без соседа выключена");
                AssertCommand(ButtonByText(chrome, "›"), Targets.RecordTake("gLO_sBM_cAll_d15"));
            });
        }

        /// <summary>6. «›» без следующего: выключена, без команды и без действия.</summary>
        [Fact]
        public void TakeRow_WithoutNext_NextNoCommandNoAction()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Record);
                chrome.SetRecord(Entry("gLO_sBM_cAll_d14"));
                chrome.SetTakes(
                    new List<RecordEntry> { Entry("gLO_sBM_cAll_d14"), Entry("gLO_sBM_cAll_d15") },
                    Entry("gLO_sBM_cAll_d15"));
                var next = ButtonByText(chrome, "›");
                AssertNoCommandAndAction(next);
                Assert.False(next.IsEnabled, "«›» без соседа выключена");
                AssertCommand(ButtonByText(chrome, "‹"), Targets.RecordTake("gLO_sBM_cAll_d14"));
            });
        }
    }
}
