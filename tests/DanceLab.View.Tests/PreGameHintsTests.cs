// PreGameHintsTests.cs — проверки первого контура T112z-e3-b-b (ревью T112z-e3-b, п. 4):
// строка подсказки «Записей» с индикатором страницы, подсказка «Ракурсов эталона» по общему
// правилу голоса (S84), видимость услышанной фразы в шапке, скрытие точки показа на вопросе
// без сцены, порядок «результат над инструкцией» на шаге низкой точности, титул «Ракурса»
// на голосовом пути, индикатор страницы «Ракурса» после листания, влезание стрелок
// исполнений в слоты. Без окна, как в LayoutFitsTests: BuildScreen в потоке STA, тексты
// и видимости снимаются внутри него.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;
using static DanceLab.View.Tests.LayoutFitsScreen;
using static DanceLab.View.Tests.LayoutFitsProfilesData;

namespace DanceLab.View.Tests
{
    /// <summary>Строки подсказки и шаги экранов сцены (ревью T112z-e3-b, п. 4).</summary>
    public class PreGameHintsTests
    {
        /// <summary>Строка подсказки «Записей» (ux-menu, замечание 2, T112z-e3-b): индикатор
        /// страницы «1 из N», точный литерал подсказки жестов и слово про голос по общему
        /// правилу (S84, T112z-e3-b-b); после переворота — «2 из N». Одной страницы
        /// индикатора нет — строку занимает стандартная подсказка.</summary>
        [Fact]
        public void RecordsScreen_StatusHint_ShowsPageIndicatorAndGestureHint()
        {
            var gestureHint = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду";
            var texts = new List<string>();
            BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetRecords(LoadCatalog(), "LO");
                chrome.Show(PreGameScreen.Records);
                texts.Add(chrome.StatusLineText);
                chrome.TurnPage(1);
                texts.Add(chrome.StatusLineText);
            });

            Assert.StartsWith("1 из ", texts[0]);
            Assert.EndsWith(" · " + gestureHint, texts[0]);
            Assert.StartsWith("2 из ", texts[1]);
            Assert.EndsWith(" · " + gestureHint, texts[1]);
        }

        /// <summary>Строка подсказки «Ракурсов эталона» (ux-scene, замечание 10, T112z-e3-b;
        /// ревью T112z-e3-b, п. 7): точный литерал по общему правилу — подсказка жестов и
        /// слово про голос со шлюзом S84 (HintTextFor), отдельной безусловной сборки нет.</summary>
        [Fact]
        public void ViewsScreen_StatusHint_GestureHintWithVoice()
        {
            string? hint = null;
            BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.SetViewsState(1, "c03");
                chrome.Show(PreGameScreen.Views);
                hint = chrome.StatusLineText;
            });

            Assert.Equal("Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду", hint);
        }

        /// <summary>Услышанная фраза в шапке (ux-login, замечание 7, T112z-e3-b): непустая
        /// фраза видима и показана целиком, пустая скрыта (ревью T112z-e3-b, п. 4d).</summary>
        [Fact]
        public void SetVoice_HeardPhrase_VisibleOnlyWithText()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                chrome.SetVoice(VoiceStatus.Listening, 0.5, "один ракурс");
                Assert.Equal(Visibility.Visible, chrome.headerView.HeardPhrase.Visibility);
                Assert.Equal("один ракурс", chrome.headerView.HeardPhrase.Text);
                chrome.SetVoice(VoiceStatus.Listening, 0.5, string.Empty);
                Assert.Equal(Visibility.Collapsed, chrome.headerView.HeardPhrase.Visibility);
            });
        }

        /// <summary>Точка показа на вопросе без сцены (ux-scene, замечание 4, T112z-e3-b):
        /// подсвеченная точка и контур кольца скрыты; при настроенной сцене видны, как прежде
        /// (ревью T112z-e3-b, п. 4c).</summary>
        [Fact]
        public void SceneCheckWithoutScene_HidesPointAndRing()
        {
            var pointNoScene = Visibility.Visible;
            var ringNoScene = Visibility.Visible;
            var pointWithScene = Visibility.Hidden;
            var ringWithScene = Visibility.Hidden;
            BuildScreen(chrome =>
            {
                chrome.Show(PreGameScreen.SceneCheck);
                chrome.SetSceneCheckNoScreen(); // сцены нет: вопрос «настроить сцену?»
                pointNoScene = chrome.SceneCheckPointVisibility;
                ringNoScene = chrome.SceneCheckRingTrackVisibility;
                chrome.SetSceneCheckNoScreen(false); // экран сцены настроен
                pointWithScene = chrome.SceneCheckPointVisibility;
                ringWithScene = chrome.SceneCheckRingTrackVisibility;
            });

            Assert.Equal(Visibility.Hidden, pointNoScene);
            Assert.Equal(Visibility.Hidden, ringNoScene);
            Assert.Equal(Visibility.Visible, pointWithScene);
            Assert.Equal(Visibility.Visible, ringWithScene);
        }

        /// <summary>Порядок текстов шага низкой точности (ux-scene, замечание 1, T112z-e3-b):
        /// результат стоит над инструкцией «Точность низка» — инструкция последняя в колонке,
        /// результат прямо над ней, в том числе после возврата из шага показов
        /// (ревью T112z-e3-b, п. 4b; снимок scene-setup-low, T112z-e3-b-b).</summary>
        [Fact]
        public void SceneSetupAccuracyLow_ResultAboveInstructions()
        {
            var lowIsLast = false;
            string? resultAbove = null;
            BuildScreen(chrome =>
            {
                DemoProfilesInto(chrome);
                chrome.Show(PreGameScreen.SceneSetup);
                chrome.SetSceneSetupResult("Принято");
                chrome.SetSceneSetupStep(SceneSetupStep.Points); // шаг показов: тексты уходят в полосу
                chrome.SetSceneSetupStep(SceneSetupStep.AccuracyLow); // возврат: прежний порядок
                var texts = chrome.SceneSetupScreenView.Texts.Children;
                lowIsLast = ReferenceEquals(chrome.SceneSetupScreenView.LowInstructions, texts[texts.Count - 1]);
                resultAbove = (texts[texts.Count - 2] as TextBlock)?.Text;
            });

            Assert.True(lowIsLast, "инструкция «Точность низка» не последняя в колонке текстов");
            Assert.Equal("Принято", resultAbove);
        }

        /// <summary>Титул «Ракурса» на голосовом пути (ux-scene, замечание 9, T112z-e3-b;
        /// ревью T112z-e3-b, п. 1): «один ракурс» закрывает ряд, титул «Ракурс»; «два ракурса»
        /// с «Второй ›» открывают ряд, титул «Второй ракурс». Титул обновляет сеттер
        /// secondRowOpen одним местом (T112z-e3-b-b).</summary>
        [Fact]
        public void CameraScreen_VoiceViewsChange_UpdatesTitle()
        {
            var titles = new List<string>();
            var rowsOpen = new List<bool>();
            BuildScreen(chrome =>
            {
                CameraScreenInto(chrome);
                chrome.SetViewsState(2, "c03");
                chrome.OpenSecondRow(); // «Второй ›»
                titles.Add(chrome.HeaderText);
                chrome.SetViewsState(1, "c09"); // голос «один ракурс»
                titles.Add(chrome.HeaderText);
                rowsOpen.Add(chrome.SecondRowOpen);
                chrome.SetViewsState(2, "c03"); // голос «два ракурса»
                chrome.OpenSecondRow();
                titles.Add(chrome.HeaderText);
                rowsOpen.Add(chrome.SecondRowOpen);
            });

            Assert.Equal(new[] { "Второй ракурс", "Ракурс", "Второй ракурс" }, titles);
            Assert.Equal(new[] { false, true }, rowsOpen);
        }

        /// <summary>Индикатор страницы «Ракурса» — расчёт CameraPageLabel и смена после
        /// TurnCameraPage (ux-scene, замечание 8, T112z-e3-b; ревью T112z-e3-b, п. 3):
        /// две страницы, переход вперёд и назад меняет «1 из 2» и «2 из 2» в строке
        /// подсказки; подсказка жестов со словом про голос (S84) следует за индикатором
        /// (T112z-e3-b-b).</summary>
        [Fact]
        public void CameraScreen_PageIndicator_TurnsForwardAndBack()
        {
            var hint = "Рука: наведите на кнопку · Кивок: да · Покачивание: нет и назад · Голос: назовите команду";
            var texts = new List<string>();
            BuildScreen(chrome =>
            {
                CameraScreenInto(chrome);
                texts.Add(chrome.StatusLineText);
                chrome.TurnCameraPage(1);
                texts.Add(chrome.StatusLineText);
                chrome.TurnCameraPage(-1);
                texts.Add(chrome.StatusLineText);
            });

            Assert.Equal(new[] { "1 из 2 · " + hint, "2 из 2 · " + hint, "1 из 2 · " + hint }, texts);
        }

        /// <summary>Стрелки исполнений влезают в прежние слоты ряда (ux-menu, замечание 3,
        /// T112z-e3-b; ревью T112z-e3-b, п. 8): желаемая ширина текста «‹ Предыдущее» и
        /// «Следующее ›» не больше ширины кнопки слота на окнах 1265 и 1320.</summary>
        [Fact]
        public void RecordScreen_ArrowLabelsFitRowButtons()
        {
            var measured = new List<(string Label, double TextWidth, double ButtonWidth)>();
            foreach (var width in new[] { 1265.0, RootWidth })
            {
                BuildScreen(width, chrome => RecordCardWithTakes(chrome), (chrome, root) =>
                {
                    foreach (var label in new[] { "‹ Предыдущее", "Следующее ›" })
                    {
                        var button = Descendants(root).OfType<Button>()
                            .FirstOrDefault(b => b.Content is TextBlock text && text.Text == label);
                        if (button == null)
                        {
                            measured.Add((label, -1.0, 0.0));
                            continue;
                        }

                        var text = (TextBlock)button.Content;
                        text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                        measured.Add((label, text.DesiredSize.Width, button.ActualWidth));
                    }
                });
            }

            foreach (var (label, textWidth, buttonWidth) in measured)
            {
                Assert.True(textWidth >= 0.0, "кнопка «" + label + "» не найдена в ряду карточки");
                Assert.True(textWidth <= buttonWidth - 4.0,
                    "«" + label + "» не влезает в слот: текст " + textWidth.ToString("0.0")
                    + ", кнопка " + buttonWidth.ToString("0.0"));
            }
        }

        // --- помощники: путь окна к экранам «Записи», «Ракурс», карточке с исполнениями ---

        /// <summary>Каталог записей из спеки, как в проверках карточки (LayoutBandTests).</summary>
        private static List<RecordEntry> LoadCatalog()
        {
            return RecordCatalog.LoadGame(
                Path.Combine(RecordCatalog.RepoRoot(), "specs", "player"),
                Path.Combine(Path.GetTempPath(), "dancelab-tests-no-data"));
        }

        /// <summary>Девять положений ракурса 1-9 (без видео, S146).</summary>
        private static List<int> NinePositions()
        {
            var list = new List<int>();
            for (var i = 1; i <= 9; i++)
            {
                list.Add(i);
            }

            return list;
        }

        /// <summary>Путь окна к «Ракурсу» (S146): карточка, «Ракурс ›»; положения и ракурс
        /// окно передаёт SetCameraPositions и SetViewCamera.</summary>
        private static void CameraScreenInto(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = LoadCatalog();
            chrome.SetRecords(catalog, "LO");
            var entry = catalog.FirstOrDefault(e => e.Full && e.GenreCode == "LO") ?? catalog.First(e => e.Full);
            chrome.SetRecord(entry);
            chrome.Show(PreGameScreen.Camera);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(NinePositions());
            chrome.SetViewCamera("c01", 9, true);
        }

        /// <summary>Карточка записи с несколькими исполнениями (S145): связка d13 трём
        /// танцорам, как в CatalogTakes проверок карточки; ряд исполнений с «‹»/«›».</summary>
        private static void RecordCardWithTakes(PreGameChrome chrome)
        {
            DemoProfilesInto(chrome);
            var catalog = LoadCatalog();
            chrome.SetRecords(catalog, "LO");
            var entry = catalog.First(e => e.Seq == "gLO_sFM_cAll_d13_mLO0_ch01");
            var takes = catalog.Where(e => !e.Full && e.GenreCode == entry.GenreCode
                && e.Advanced == entry.Advanced && e.TypeNo == entry.TypeNo).ToList();
            takes.Sort(PreGameChrome.CompareTakes);
            var current = takes.Count > 2 ? takes[1] : entry;
            chrome.SetRecord(current);
            chrome.SetTakes(takes, current);
            chrome.Show(PreGameScreen.Record);
            chrome.SetSpeed(1.0);
            chrome.SetCameraPositions(NinePositions());
            chrome.SetViewCamera("c01", 9, true);
        }
    }
}
