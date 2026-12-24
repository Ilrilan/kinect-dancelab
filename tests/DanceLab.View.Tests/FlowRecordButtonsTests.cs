// T111f5d2d (семейство Record): безоконные проверки кнопок, ставших командами таблицы
// (specs/player/trial-architecture.md, T111f5d2d, пункт d): у переведённой кнопки объявлена
// команда Press с целью из Targets.PreGame.Record и нет ни жест-действия (Gesture.SetAction),
// ни своего обработчика. Команды несут «Старт», «Ракурс ›», кнопки показа, число ракурсов,
// положения «Ракурса» и угловые кнопки, «‹»/«›» исполнений с соседом (ряд строит
// SetContentRow, ветка команд по образцу PauseBandLayout.PlacePauseBand). Кнопка «‹» без
// соседа остаётся действием-заглушкой (факт 8). Карточку записи перевёл ввод T111f5d2i
// (RecordCardCommandTests, PointerInputElementTests). Экраны строятся в потоке STA без окна
// (StaRunner), как в BandCommandTests и LayoutBandRecordsTests.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Кнопки семейства Record (T111f5d2d): полоса, ряд исполнений и «Ракурс» несут
    /// команды FlowDecl; цели совпадают с таблицей владельцев.</summary>
    public class FlowRecordButtonsTests
    {
        /// <summary>Запись каталога для карточки (S145): конструктор без носителя.</summary>
        private static RecordEntry Entry(string seq)
        {
            return new RecordEntry(seq, "LO", advanced: false, typeNo: "14", source: "smpl");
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

        /// <summary>Надпись кнопки: содержимое-надпись или первая строка содержимого-колонки
        /// (положения «Ракурса» несут номер в первой строке).</summary>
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

        /// <summary>Кнопка несёт команду Press с целю target и не имеет жест-действия.</summary>
        private static void AssertCommand(Button button, string target)
        {
            Assert.Equal(CommandKind.Press, FlowDecl.GetKind(button));
            Assert.Equal(target, FlowDecl.GetTarget(button));
            Assert.Null(Gesture.GetAction(button));
        }

        /// <summary>Кнопка осталась действием: команды нет, жест-действие на месте.</summary>
        private static void AssertAction(Button button)
        {
            Assert.Null(FlowDecl.GetKind(button));
            Assert.Null(FlowDecl.GetTarget(button));
            Assert.NotNull(Gesture.GetAction(button));
        }

        /// <summary>1. Карточка записи: «Ракурс ›» — команда Record.Camera, «Старт» —
        /// команда Record.Start, обе без жест-действия и своего обработчика.</summary>
        [Fact]
        public void RecordScreen_CameraAndStartButtons_Commands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Record);
                chrome.SetRecord(Entry("gLO_sBM_cAll_d14"));
                AssertCommand(ButtonByText(chrome, "Ракурс ›"), Targets.RecordCamera);
                AssertCommand(ButtonByText(chrome, "Старт"), Targets.RecordStart);
            });
        }

        /// <summary>2. Предложение показа: «Посмотреть» и «Сразу танцевать» — команды
        /// Preview.Watch и Preview.Dance.</summary>
        [Fact]
        public void PreviewOffer_Buttons_Commands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.PreviewOffer);
                AssertCommand(ButtonByText(chrome, "Посмотреть"), Targets.PreviewWatch);
                AssertCommand(ButtonByText(chrome, "Сразу танцевать"), Targets.PreviewDance);
            });
        }

        /// <summary>3. «Показ закончен»: «Танцевать» и «К трекам» — команды PreviewDone.Dance
        /// и PreviewDone.Library.</summary>
        [Fact]
        public void PreviewDone_Buttons_Commands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.PreviewDone);
                AssertCommand(ButtonByText(chrome, "Танцевать"), Targets.PreviewDoneDance);
                AssertCommand(ButtonByText(chrome, "К трекам"), Targets.PreviewDoneLibrary);
            });
        }

        /// <summary>4. «Ракурсы эталона»: «Один ракурс» и «Два ракурса» — команды
        /// Views.Count:1 и Views.Count:2.</summary>
        [Fact]
        public void ViewsScreen_CountButtons_Commands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Views);
                AssertCommand(ButtonByText(chrome, "Один ракурс"), Targets.ViewsCount(1));
                AssertCommand(ButtonByText(chrome, "Два ракурса"), Targets.ViewsCount(2));
            });
        }

        /// <summary>5. «Ракурс», страница 2 основного ряда: «Ракурсы ›» — команда
        /// Camera.Views; положение основного ряда — команда Camera.Pick:6.</summary>
        [Fact]
        public void CameraScreen_ViewsCorner_AndPosition_Commands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.SetCameraPositions(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 });
                chrome.Show(PreGameScreen.Camera);
                chrome.TurnCameraPage(1);
                AssertCommand(ButtonByText(chrome, "Ракурсы ›"), Targets.CameraViews);
                AssertCommand(ButtonByText(chrome, "6"), Targets.CameraPick(6));
            });
        }

        /// <summary>6. «Ракурс», ряд второго ракурса: «Основной ›» — команда Camera.Main;
        /// положение второго ряда — команда Camera.Second:6.</summary>
        [Fact]
        public void CameraSecondRow_CornerAndPositions_Commands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.SetCameraPositions(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 });
                chrome.SetViewsState(2, "c03");
                chrome.Show(PreGameScreen.Camera);
                chrome.OpenSecondRow();
                chrome.TurnCameraPage(1);
                AssertCommand(ButtonByText(chrome, "Основной ›"), Targets.CameraMain);
                AssertCommand(ButtonByText(chrome, "6"), Targets.CameraSecond(6));
            });
        }

        /// <summary>7. Ряд исполнений с соседями с обеих сторон: «‹» и «›» — команды
        /// Record.Take:Seq соседа на момент сборки ряда.</summary>
        [Fact]
        public void TakeRow_WithNeighbors_Commands()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Record);
                chrome.SetRecord(Entry("gLO_sBM_cAll_d15"));
                chrome.SetTakes(
                    new List<RecordEntry> { Entry("gLO_sBM_cAll_d14"), Entry("gLO_sBM_cAll_d15"), Entry("gLO_sBM_cAll_d16") },
                    Entry("gLO_sBM_cAll_d15"));
                var prev = ButtonByText(chrome, "‹");
                var next = ButtonByText(chrome, "›");
                AssertCommand(prev, Targets.RecordTake("gLO_sBM_cAll_d14"));
                AssertCommand(next, Targets.RecordTake("gLO_sBM_cAll_d16"));
                Assert.True(prev.IsEnabled && next.IsEnabled, "кнопки с соседями включены");
            });
        }

        /// <summary>8. Ряд исполнений без предыдущего: «‹» выключена и остаётся действием
        /// (цели команды нет), «›» — команда Record.Take:Seq соседа.</summary>
        [Fact]
        public void TakeRow_WithoutPrev_PrevStaysAction_NextCommand()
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
                AssertAction(prev);
                Assert.False(prev.IsEnabled, "«‹» без соседа выключена");
                AssertCommand(ButtonByText(chrome, "›"), Targets.RecordTake("gLO_sBM_cAll_d15"));
            });
        }
    }
}
