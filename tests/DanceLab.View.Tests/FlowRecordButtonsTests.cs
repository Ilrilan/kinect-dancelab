// T111f5d2d (семейство Record): безоконные проверки кнопок, ставших командами таблицы
// (specs/player/trial-architecture.md, T111f5d2d, пункт d): у переведённой кнопки объявлена
// команда Press с целью из Targets.PreGame.Record и нет ни жест-действия (Gesture.SetAction),
// ни своего обработчика. Командами стали только внутри-видовые переходы без событий:
// «Ракурс ›» (Record.Camera), «Ракурсы ›» (Camera.Views), «Основной ›» (Camera.Main).
// Событийные кнопки остались действиями: подъёмы событий живы, иначе объявления в
// PreGameChrome.cs остались бы без использования (CS0067 при TreatWarningsAsErrors),
// снимать объявления запрещено брифом. Факты 4-7 фиксируют состояние «осталась действием»,
// чтобы случайное появление команды без снятия подъёма ловилось тестом. Экраны строятся
// в потоке STA без окна (StaRunner), как в BandCommandTests и LayoutBandRecordsTests.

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
    /// <summary>Кнопки семейства Record (T111f5d2d): внутри-видовые переходы несут команды
    /// FlowDecl, событийные кнопки несут действия, как прежде.</summary>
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

        /// <summary>1. Карточка записи: «Ракурс ›» — команда Record.Camera без жест-действия;
        /// «Старт» осталась действием (StartRequested жив).</summary>
        [Fact]
        public void RecordScreen_CameraButton_Command_StartStaysAction()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Record);
                chrome.SetRecord(Entry("gLO_sBM_cAll_d14"));
                AssertCommand(ButtonByText(chrome, "Ракурс ›"), Targets.RecordCamera);
                AssertAction(ButtonByText(chrome, "Старт"));
            });
        }

        /// <summary>2. «Ракурс», страница 2 основного ряда: «Ракурсы ›» — команда Camera.Views;
        /// положение основного ряда остаётся действием (выбор закрывает экран на карточку,
        /// действие регистрации Show не зовёт).</summary>
        [Fact]
        public void CameraScreen_ViewsCorner_Command_MainRowPosition_StaysAction()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.SetCameraPositions(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 });
                chrome.Show(PreGameScreen.Camera);
                chrome.TurnCameraPage(1);
                AssertCommand(ButtonByText(chrome, "Ракурсы ›"), Targets.CameraViews);
                AssertAction(ButtonByText(chrome, "6"));
            });
        }

        /// <summary>3. «Ракурс», ряд второго ракурса: «Основной ›» — команда Camera.Main;
        /// положения второго ряда остаются действиями (SecondViewSelected жив).</summary>
        [Fact]
        public void CameraSecondRow_MainCorner_Command_PositionsStayActions()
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
                AssertAction(ButtonByText(chrome, "6"));
            });
        }

        /// <summary>4. Предложение показа: «Посмотреть» и «Сразу танцевать» остались
        /// действиями (подъёмы PreviewWatchSelected и PreviewDanceSelected живы).</summary>
        [Fact]
        public void PreviewOffer_Buttons_StayActions()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.PreviewOffer);
                AssertAction(ButtonByText(chrome, "Посмотреть"));
                AssertAction(ButtonByText(chrome, "Сразу танцевать"));
            });
        }

        /// <summary>5. «Показ закончен»: «Танцевать» и «К трекам» остались действиями
        /// (подъёмы PreviewDoneDanceSelected и PreviewDoneLibrarySelected живы).</summary>
        [Fact]
        public void PreviewDone_Buttons_StayActions()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.PreviewDone);
                AssertAction(ButtonByText(chrome, "Танцевать"));
                AssertAction(ButtonByText(chrome, "К трекам"));
            });
        }

        /// <summary>6. «Ракурсы эталона»: «Один ракурс» и «Два ракурса» остались действиями
        /// (подъём ViewsCountSelected жив); «Второй ›» — действие, цели в таблице нет.</summary>
        [Fact]
        public void ViewsScreen_CountButtons_StayActions()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Views);
                AssertAction(ButtonByText(chrome, "Один ракурс"));
                AssertAction(ButtonByText(chrome, "Два ракурса"));
            });
        }

        /// <summary>7. Кнопки исполнений «‹»/«›» ряда карточки остаются действиями (T111f5d2d):
        /// ряд строит SetContentRow, команд на элементах ряда он не ставит.</summary>
        [Fact]
        public void TakeButtons_ContentRow_StayActions()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.Show(PreGameScreen.Record);
                chrome.SetRecord(Entry("gLO_sBM_cAll_d14"));
                chrome.SetTakes(new List<RecordEntry> { Entry("gLO_sBM_cAll_d14"), Entry("gLO_sBM_cAll_d15") },
                    Entry("gLO_sBM_cAll_d14"));
                AssertAction(ButtonByText(chrome, "‹"));
                AssertAction(ButtonByText(chrome, "›"));
            });
        }
    }
}
