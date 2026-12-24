using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Scene;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Экран «Параметры сцены», строка «Высота сенсора от пола» (specs/player/trial-scene-height.md,
    /// S133, раздел Contract «Тесты»): без окна, в потоке STA (как LayoutFitsTests). Строка
    /// показывает внесённую и измеренную величины и отметку; ступени по сантиметру от 0,80 до
    /// 2,00 м в режиме полосы «Высота сенсора ›» и ступень «по сенсору»; выбор пишется только
    /// «Сохранить»: кнопка подаёт команду таблицы SceneParams.Save, без выбранной ступени
    /// действие ничего не делает (T111f5d2g).
    /// </summary>
    public class SceneParamsHeightScreenTests
    {
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Сцена с измеренным полом 1,067 м, без внесённой высоты (S133).</summary>
        private static SceneSettings MeasuredScene() => SceneSettings.Empty
            .WithScreen(new ScreenPlane(new Vec3(0.0, -0.07, 2.5), 0.0, 0.0, 1.439, 0.809), DateTime.UtcNow)
            .WithFloor(new FloorInfo(1.067, 0.0, 0.0))
            .WithFacing(0.0, new Vec3(0.0, 0.95, 0.0));

        /// <summary>Снимок экрана, всё снято внутри STA-потока.</summary>
        private sealed class Screen
        {
            public PreGameChrome Chrome = null!;

            public Grid Root = null!;

            /// <summary>Тексты таблицы в порядке строк: имя, значение, пометка.</summary>
            public List<string> TableTexts = new List<string>();

            public List<string> DiagonalTitles = new List<string>();

            public List<string> HeightTitles = new List<string>();

            public string ParamsText = string.Empty;

            public double? SelectedHeightStep;

            public bool SelectedHeightBySensor;
        }

        private static Screen Capture(PreGameChrome chrome, Grid root)
        {
            var shot = new Screen
            {
                Chrome = chrome,
                Root = root,
                ParamsText = chrome.SceneParamsText,
                SelectedHeightStep = chrome.SelectedSensorHeightStep,
                SelectedHeightBySensor = chrome.SelectedSensorHeightBySensor,
            };
            foreach (var title in chrome.DiagonalButtonTitles)
            {
                shot.DiagonalTitles.Add(title);
            }

            foreach (var title in chrome.HeightButtonTitles)
            {
                shot.HeightTitles.Add(title);
            }

            foreach (var element in Descendants(chrome.SceneParamsTableVisual))
            {
                if (element is TextBlock text)
                {
                    shot.TableTexts.Add(text.Text);
                }
            }

            return shot;
        }

        /// <summary>Строит экран «Параметры сцены» без окна: feed задаёт сцену и экран,
        /// interact — нажатия кнопок полосы между двумя разметками.</summary>
        private static Screen Build(Action<PreGameChrome> feed, Action<PreGameChrome>? interact = null)
        {
            Screen? result = null;
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                window.Children.Add(chrome.Root);
                feed(chrome);
                Arrange(window);
                interact?.Invoke(chrome);
                Arrange(window);
                result = Capture(chrome, chromeRoot);
            });
            return result!;
        }

        private static void Arrange(Grid window)
        {
            window.Measure(new Size(RootWidth, RootHeight));
            window.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            window.UpdateLayout();
        }

        /// <summary>Нажатие кнопки полосы идёт по объявленной команде тем же методом вида,
        /// который зовёт действие таблицы (T111f5d2ze).</summary>
        private static void ClickBandButton(Screen screen, string title, string what)
        {
            var button = FindBandButton(screen, title);
            Assert.True(button != null, what + ": кнопки «" + title + "» нет в полосе");
            var target = FlowDecl.GetTarget(button!);
            if (target == Targets.SceneParamsHeightDown)
            {
                screen.Chrome.StepSensorHeightDown();
            }
            else if (target == Targets.SceneParamsHeightUp)
            {
                screen.Chrome.StepSensorHeightUp();
            }
            else if (target == Targets.SceneParamsHeightBySensor)
            {
                screen.Chrome.SelectHeightBySensor();
            }
            else if (target == Targets.SceneParamsDiagonalMode)
            {
                screen.Chrome.ShowDiagonalBand();
            }
            else
            {
                Assert.Fail(what + ": у кнопки «" + title + "» неожиданная команда " + target);
            }
        }

        private static Button? FindBandButton(Screen screen, string title)
        {
            foreach (var element in Descendants(screen.Root))
            {
                if (element is Button button && button.Content is TextBlock label && label.Text == title)
                {
                    return button;
                }
            }

            return null;
        }

        private static IEnumerable<DependencyObject> ChildrenOf(DependencyObject node)
        {
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                yield return VisualTreeHelper.GetChild(node, i);
            }
        }

        private static IEnumerable<DependencyObject> Descendants(DependencyObject node)
        {
            foreach (var child in ChildrenOf(node))
            {
                yield return child;
                foreach (var descendant in Descendants(child))
                {
                    yield return descendant;
                }
            }
        }

        /// <summary>Строки таблицы снимком: имя, значение, пометка одной строки высоты сенсора.</summary>
        private static (string Value, string Mark) HeightRow(IReadOnlyList<string> texts)
        {
            for (var i = 0; i + 2 < texts.Count; i++)
            {
                if (texts[i] == "Высота сенсора от пола")
                {
                    return (texts[i + 1], texts[i + 2]);
                }
            }

            return (string.Empty, string.Empty);
        }

        /// <summary>Строка «Высота сенсора от пола» показывает внесённую величину, измеренную
        /// «рядом» и отметку «внесено руками» (S133).</summary>
        [Fact]
        public void HeightRow_ShowsManualWithMeasuredAsideAndManualMark()
        {
            var shot = Build(chrome =>
            {
                chrome.SetMeasuredSensorHeight(1.067);
                chrome.SetScene(MeasuredScene().WithSensorHeightManual(1.13));
                chrome.Show(PreGameScreen.SceneParams);
            });

            Assert.Equal("1.13 м (сенсор 1.07 м)", HeightRow(shot.TableTexts).Value);
            Assert.Equal("внесено руками", HeightRow(shot.TableTexts).Mark);
            Assert.Contains("Высота сенсора от пола 1.13 м (сенсор 1.07 м) внесено руками", shot.ParamsText);
        }

        /// <summary>Без внесённой высоты строка показывает измеренную величину с отметкой
        /// «измерено» (S133).</summary>
        [Fact]
        public void HeightRow_WithoutManual_ShowsMeasuredAndMeasuredMark()
        {
            var shot = Build(chrome =>
            {
                chrome.SetMeasuredSensorHeight(1.067);
                chrome.SetScene(MeasuredScene());
                chrome.Show(PreGameScreen.SceneParams);
            });

            Assert.Equal("1.07 м", HeightRow(shot.TableTexts).Value);
            Assert.Equal("измерено", HeightRow(shot.TableTexts).Mark);
            Assert.DoesNotContain("внесено руками", shot.TableTexts);
        }

        /// <summary>Ступени высоты (S133): режим полосы «Высота сенсора ›» с «− 1 см», «+ 1 см»
        /// и «по сенсору»; шаг по сантиметру от измеренной вниз до сантиметра; границы
        /// 0,80-2,00 м; выбор пишется только «Сохранить»: без выбора у действия таблицы
        /// сохранять нечего (HasSceneParamsChoice, T111f5d2g).</summary>
        [Fact]
        public void HeightSteps_OneCentimetreFromMeasured_ClampedAndCommittedBySave()
        {
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var root = (Grid)chrome.Root;
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                window.Children.Add(chrome.Root);
                chrome.SetMeasuredSensorHeight(1.067);
                chrome.SetScene(MeasuredScene());
                chrome.Show(PreGameScreen.SceneParams);

                var screen = Capture(chrome, root);

                // из режима диагонали открывается режим высоты теми же кнопками полосы;
                // кнопка подаёт команду (объявление проверяет FlowSceneButtonsTests), нажатие
                // ведёт тем же действием, которое теперь исполняет таблица (T111f5d2g)
                Assert.Equal(new[] { "43", "50", "55", "65" }, Titles(screen.DiagonalTitles));
                Assert.NotNull(FindBandButton(screen, "Высота сенсора ›"));
                chrome.OpenHeightBand();
                screen = Capture(chrome, root); // полоса перестроена: подписи снимаются заново
                Assert.Empty(screen.DiagonalTitles);
                Assert.Equal(new[] { "− 1 см", "+ 1 см", "по сенсору", "‹ Диагональ" }, Titles(screen.HeightTitles));

                // без выбора «Сохранить» ничего не пишет: кнопка подаёт команду, но у действия
                // таблицы сохранять нечего (прежнее условие кнопки теперь в HasSceneParamsChoice)
                Assert.NotNull(FindBandButton(screen, "Сохранить"));
                Assert.False(chrome.HasSceneParamsChoice);

                // старт от измеренной 1,067 по ближайшему сантиметру: 1,07; шесть шагов вверх — 1,13
                for (var i = 0; i < 6; i++)
                {
                    ClickBandButton(screen, "+ 1 см", "шаг вверх " + i);
                }

                Assert.Equal(1.13, chrome.SelectedSensorHeightStep);
                Assert.Equal(("1.13 м (сенсор 1.07 м)", "внесено руками"), HeightRow(TableTextsOf(root)));

                // граница 2,00 м: дальнейшие шаги вверх не меняют выбор
                for (var i = 0; i < 120; i++)
                {
                    ClickBandButton(screen, "+ 1 см", "шаг вверх до границы " + i);
                }

                Assert.Equal(2.00, chrome.SelectedSensorHeightStep);

                // граница 0,80 м: шаги вниз ниже границы не меняют выбор
                for (var i = 0; i < 200; i++)
                {
                    ClickBandButton(screen, "− 1 см", "шаг вниз до границы " + i);
                }

                Assert.Equal(0.80, chrome.SelectedSensorHeightStep);

                // с выбранной ступенью действие таблицы сохранит: прежнее условие кнопки выполнено
                Assert.True(chrome.HasSceneParamsChoice);

                // «по сенсору»: выбор высоты снимается, строка показывает измеренную и «измерено»
                ClickBandButton(screen, "по сенсору", "ступень по сенсору");
                Assert.Null(chrome.SelectedSensorHeightStep);
                Assert.True(chrome.SelectedSensorHeightBySensor, "ступень «по сенсору» не выбрана");
                Assert.Equal(("1.07 м", "измерено"), HeightRow(TableTextsOf(root)));

                // назад к диагонали: ступени на месте
                ClickBandButton(screen, "‹ Диагональ", "возврат к диагонали");
                screen = Capture(chrome, root); // полоса перестроена: подписи снимаются заново
                Assert.Equal(new[] { "43", "50", "55", "65" }, Titles(screen.DiagonalTitles));
            });

            static List<string> TableTextsOf(Grid root)
            {
                var texts = new List<string>();
                foreach (var element in Descendants(root))
                {
                    if (element is TextBlock text)
                    {
                        texts.Add(text.Text);
                    }
                }

                return texts;
            }

            static string[] Titles(IReadOnlyList<string> titles)
            {
                var copy = new string[titles.Count];
                for (var i = 0; i < titles.Count; i++)
                {
                    copy[i] = titles[i];
                }

                return copy;
            }
        }

        /// <summary>Ступень «по сенсору» (S133): выбор высоты снимается, строка показывает
        /// измеренную величину и пометку «измерено».</summary>
        [Fact]
        public void HeightSteps_BySensor_ResetsSelection()
        {
            var shot = Build(chrome =>
            {
                chrome.SetMeasuredSensorHeight(1.067);
                chrome.SetScene(MeasuredScene());
                chrome.Show(PreGameScreen.SceneParams);
            }, chrome =>
            {
                var screen = new Screen { Chrome = chrome, Root = (Grid)chrome.Root };
                Assert.NotNull(FindBandButton(screen, "Высота сенсора ›")); // команду проверяет FlowSceneButtonsTests
                chrome.OpenHeightBand(); // то же действие, что теперь исполняет таблица (T111f5d2g)
                ClickBandButton(screen, "+ 1 см", "шаг вверх");
                ClickBandButton(screen, "по сенсору", "ступень по сенсору");
            });

            Assert.Null(shot.SelectedHeightStep);
            Assert.True(shot.SelectedHeightBySensor, "выбор «по сенсору» не дошёл до свойства");
            Assert.Equal(("1.07 м", "измерено"), HeightRow(shot.TableTexts));
        }
    }
}
