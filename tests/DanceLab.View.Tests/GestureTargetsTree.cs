// T111f5d2zD: каталог состояний обхода дерева для GestureTargetsHaveCommandsTests
// (specs/player/architecture.md, T111f5d2z): экраны до игры по одному на каждое
// значение PreGameScreen (24) и варианты полосы и рядов; варианты взяты из каталога
// NarrowScreens (LayoutFitsCatalogData) и дополнены состояниями брифа zD.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Settings;
using DanceLab.Player;
using static DanceLab.View.Tests.LayoutFitsCatalogData;
using static DanceLab.View.Tests.LayoutFitsPages;
using static DanceLab.View.Tests.LayoutFitsProfilesData;
using static DanceLab.View.Tests.LayoutFitsScreen;

namespace DanceLab.View.Tests
{
    /// <summary>Состояния обхода и описание цели для сообщений об отказе (T111f5d2zD);
    /// частичный: состояния шагов семей живут в частях GestureTargetsTree.<семейство>.cs
    /// (T111f4b2, T111f4c-j).</summary>
    internal static partial class GestureTargetsTree
    {
        /// <summary>Состояние обхода: подпись, экран, кормление вида, взаимодействие после разметки.</summary>
        internal sealed class State
        {
            public State(string label, PreGameScreen screen, Action<PreGameChrome> feed, Action<PreGameChrome, Grid>? interact)
            {
                Label = label;
                Screen = screen;
                Feed = feed;
                Interact = interact;
            }

            public string Label { get; }
            public PreGameScreen Screen { get; }
            public Action<PreGameChrome> Feed { get; }
            public Action<PreGameChrome, Grid>? Interact { get; }
        }

        /// <summary>По одному состоянию на каждое значение PreGameScreen (24, T111f5d2zD).</summary>
        internal static IEnumerable<State> SingleStates()
        {
            yield return new State("Вход", PreGameScreen.Login, c => c.Show(PreGameScreen.Login), null);
            yield return new State("Главное меню", PreGameScreen.Menu, c => { DemoProfilesInto(c); c.Show(PreGameScreen.Menu); }, null);
            yield return new State("Стиль", PreGameScreen.Styles, c => CatalogIntoStyles(c), null);
            yield return new State("Записи", PreGameScreen.Records, c => CatalogIntoRecords(c), null);
            yield return new State("Карточка записи", PreGameScreen.Record, c => RecordCardInto(c, false, false), null);
            yield return new State("Ракурс", PreGameScreen.Camera, c => CameraScreenInto(c, AllNinePositions()), null);
            yield return new State("Ракурсы эталона", PreGameScreen.Views, c => ViewsScreenInto(c, 2), null);
            yield return new State("Кто играет", PreGameScreen.Profiles, c => { DemoProfilesInto(c); c.Show(PreGameScreen.Profiles); }, null);
            yield return new State("Профиль", PreGameScreen.Profile, c => { DemoProfilesInto(c); c.Show(PreGameScreen.Profile); }, null);
            yield return new State("Изменить", PreGameScreen.ProfileEdit, c => { DemoProfilesInto(c); c.Show(PreGameScreen.Profile); c.SetSensor(true); c.OpenProfileEdit(); }, null);
            yield return new State("Цвет", PreGameScreen.ProfileColours, c => { DemoProfilesInto(c); c.Show(PreGameScreen.Profile); c.OpenProfileEdit(); c.Show(PreGameScreen.ProfileColours); }, null);
            yield return new State("Удалить", PreGameScreen.ProfileDelete, c => { DemoProfilesInto(c); c.Show(PreGameScreen.Profile); c.Show(PreGameScreen.ProfileDelete); }, null);
            yield return new State("История", PreGameScreen.History, c => DemoHistoryInto(c), null);
            yield return new State("Что потренировать", PreGameScreen.NextUp, c => RecommendationsInto(c), null);
            yield return new State("Мерки", PreGameScreen.Measures, c => { DemoProfilesInto(c); c.Show(PreGameScreen.Measures); }, null);
            yield return new State("Предложение показа", PreGameScreen.PreviewOffer, c => { GameCatalogInto(c); c.Show(PreGameScreen.PreviewOffer); }, null);
            yield return new State("Показ закончен", PreGameScreen.PreviewDone, c => { GameCatalogInto(c); c.Show(PreGameScreen.PreviewDone); }, null);
            yield return new State("Обучение", PreGameScreen.Tutorial, c => c.Show(PreGameScreen.Tutorial), null);
            yield return new State("Проверка сцены", PreGameScreen.SceneCheck, c => { DemoProfilesInto(c); c.Show(PreGameScreen.SceneCheck); c.SetSceneCheck(1, 3, string.Empty); }, null);
            yield return new State("Параметры сцены со сценой", PreGameScreen.SceneParams, c => { DemoProfilesInto(c); c.SetScene(DemoScene()); c.Show(PreGameScreen.SceneParams); }, null);
            yield return new State("Полная настройка сцены", PreGameScreen.SceneSetup, c => { DemoProfilesInto(c); c.Show(PreGameScreen.SceneSetup); }, null);
            yield return new State("3D сцена", PreGameScreen.Scene3d, c => { DemoProfilesInto(c); c.SetScene(DemoScene()); c.Show(PreGameScreen.Scene3d); }, null);
            yield return new State("Настройки, страница удержания", PreGameScreen.Settings, c => { c.SetTuning(new TuningSettings(2.5)); c.Show(PreGameScreen.Settings); }, null);
            yield return new State("Заглушка", PreGameScreen.Stub, c => c.Show(PreGameScreen.Stub), null);
        }

        /// <summary>Варианты полосы и рядов: каталог NarrowScreens (37 состояний) и шесть
        /// дополнений брифа zD: ряд исполнений с соседом вне парного, «Кто играет» без профилей,
        /// ряд второго ракурса «Ракурса», вкладка продвинутых «Записей», страница способов
        /// настроек, полоса высоты «Параметров сцены»; после них — состояния шагов семей
        /// по частям GestureTargetsTree.<семейство>.cs (T111f4c-j).</summary>
        internal static IEnumerable<State> VariantStates()
        {
            foreach (var (label, feed, interact) in NarrowScreens())
            {
                yield return new State(label, ScreenUnknown, feed, interact);
            }

            yield return new State("Карточка записи: три исполнения, вне парного", PreGameScreen.Record, c => RecordCardInto(c, false, true), null);
            yield return new State("Кто играет: профилей нет", PreGameScreen.Profiles, c => c.Show(PreGameScreen.Profiles), null);
            yield return new State("Ракурс: ряд второго ракурса", PreGameScreen.Camera, c => CameraScreenInto(c, AllNinePositions()), (c, r) => { c.SetViewsState(2, "c03"); c.OpenSecondRow(); });
            yield return new State("Записи: продвинутые", PreGameScreen.Records, c => CatalogIntoRecords(c), (c, r) => c.SetClass(true, false));
            yield return new State("Настройки: страница способов", PreGameScreen.Settings, c => { c.SetTuning(new TuningSettings(2.5)); c.Show(PreGameScreen.Settings); }, (c, r) => c.ShowMethodsPage());
            yield return new State("Параметры сцены: полоса высоты", PreGameScreen.SceneParams, c => { DemoProfilesInto(c); c.SetScene(DemoScene()); c.Show(PreGameScreen.SceneParams); }, (c, r) => c.OpenHeightBand());

            foreach (var state in SceneVariants())
            {
                yield return state;
            }

            foreach (var state in MiscVariants())
            {
                yield return state;
            }

            foreach (var state in RecordVariants())
            {
                yield return state;
            }

            foreach (var state in ProfilesVariants())
            {
                yield return state;
            }

            foreach (var state in LoginVariants())
            {
                yield return state;
            }
        }

        /// <summary>Вариантам каталога экран не приписан: они проверяются только на команды.</summary>
        internal const PreGameScreen ScreenUnknown = (PreGameScreen)(-1);

        /// <summary>Число ступеней скорости карточки записи: RecordSpeedSteps.Length
        /// (PreGameChrome.cs, массив приватный, тестам не виден); при изменении ряда в
        /// production тест упадёт на новой ступени и перечень поправят вместе с ним.</summary>
        internal const int RecordSpeedStepCount = 4;

        /// <summary>Элементы исключений на экранах до игры (дополнение по решению ведущего
        /// 25.12.2026): ступени скорости карточки записи, пункт d «сегменты скорости» — тот же
        /// переключатель скорости, что на игровом экране, командой таблицы не становится.
        /// Находятся структурно, без подписей: панель полосы — прямой потомок корневой сетки
        /// chrome в строке 3 (ряд полосы, T110y2), берутся первые RecordSpeedStepCount кнопки
        /// полосы; полоса карточки всегда несёт ступени, «Ракурс ›» и «Старт».</summary>
        internal static List<FrameworkElement> RecordSpeedExceptions(PreGameChrome chrome)
        {
            var exceptions = new List<FrameworkElement>();
            if (chrome.GestureRoot == null || chrome.CurrentScreen != PreGameScreen.Record)
            {
                return exceptions;
            }

            var chromeRoot = (Grid)chrome.Root;
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(chromeRoot); i++)
            {
                if (VisualTreeHelper.GetChild(chromeRoot, i) is Panel panel && Grid.GetRow(panel) == 3)
                {
                    var bandButtons = panel.Children.OfType<Button>().ToList();
                    for (var button = 0; button < bandButtons.Count && button < RecordSpeedStepCount; button++)
                    {
                        exceptions.Add(bandButtons[button]);
                    }

                    break;
                }
            }

            return exceptions;
        }

        /// <summary>Строит состояние в потоке STA и там же проверяет команды целей: чтение
        /// FlowDecl.GetKind (DependencyObject.GetValue) требует поток элемента. Обход цели
        /// ведётся дублем правила окна (LayoutFitsTargets.CollectTargets) по chrome.GestureRoot
        /// с видимой площадью-обёрткой, как в MeasureTargets; проверка границ к окну из правила
/// окна не повторяется. Исключения (ступени скорости карточки, учебная кнопка «Нажмите
/// жестом» шагов «да» обучения, T111f4f) разрешены без команды, но команда на исключении —
/// отказ.</summary>
        internal static List<string> CheckState(State state)
        {
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                var chrome = new PreGameChrome();
                var chromeRoot = (Grid)chrome.Root;
                var (areaWidth, areaHeight, top) = PlayArea.Layout(RootWidth, RootHeight);
                var window = new Grid { Width = RootWidth, Height = RootHeight };
                var area = new Grid();
                window.Children.Add(area);
                area.Children.Add(chrome.Root);
                area.Width = areaWidth;
                area.Height = areaHeight;
                area.VerticalAlignment = VerticalAlignment.Top; // сдвиг сверху, полосы поровну
                area.Margin = new Thickness(0, top, 0, 0);
                state.Feed(chrome);
                Arrange(window, RootWidth, RootHeight);
                state.Interact?.Invoke(chrome, chromeRoot);
                Arrange(window, RootWidth, RootHeight);
                var gestureRoot = chrome.GestureRoot;
                if (gestureRoot == null)
                {
                    return; // экран Login: у окна целей жеста на входе тоже нет (MainWindow.Input)
                }

                var targets = LayoutFitsTargets.CollectTargets(gestureRoot, area);
                if (targets.Count == 0 && chrome.CurrentScreen != PreGameScreen.SceneSetup)
                {
                    // «Полная настройка» в активных шагах (шаг места, показы точек, повтор,
                    // точность низка) прячет все кнопки вида: целей нет — это штатно
                    failures.Add(state.Screen + " (" + state.Label + ", shows " + chrome.CurrentScreen + "): целей жеста не нашлось, состояние не построилось");
                }

                var allowed = new List<FrameworkElement>(); // ступени скорости карточки несут команду Press (T111f11c): исключений скорости нет
                if (chrome.CurrentScreen == PreGameScreen.Tutorial
                    && chrome.TutorialPracticeButton.Visibility == Visibility.Visible)
                {
                    // учебная кнопка «Нажмите жестом» шагов «да» обучения (T111f4f, S82):
                    // команды таблицы у неё нет — шаг ведёт жест, кнопка только цель сверки
                    allowed.Add(chrome.TutorialPracticeButton);
                }

                foreach (var element in targets)
                {
                    if (FlowDecl.GetKind(element) == null && !allowed.Contains(element))
                    {
                        failures.Add(state.Screen + " (" + state.Label + ", shows " + chrome.CurrentScreen + "): цель без команды: " + Describe(element));
                    }
                }

                // проверка исключения в обратную сторону: у исключения объявлена команда —
                // исключение больше не исключение, перечень надо чистить
                foreach (var exception in allowed)
                {
                    if (FlowDecl.GetKind(exception) != null)
                    {
                        failures.Add(state.Screen + " (" + state.Label + ", shows " + chrome.CurrentScreen + "): у исключения «сегменты скорости» объявлена команда: " + Describe(exception));
                    }
                }
            });
            return failures;
        }

        /// <summary>Описание цели для сообщения об отказе: тип и надпись кнопки.</summary>
        internal static string Describe(FrameworkElement element)
        {
            var text = element is Button button
                ? button.Content switch
                {
                    string s => s,
                    TextBlock block => block.Text,
                    _ => string.Empty,
                }
                : string.Empty;
            return element.GetType().Name + (text.Length > 0 ? " «" + text + "»" : string.Empty);
        }
    }
}
