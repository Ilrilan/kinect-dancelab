// T111f5d2zD: тест обхода дерева (specs/player/architecture.md, T111f5d2z, пункт zD):
// на каждом экране до игры (все 24 значения PreGameScreen) и на вариантах полосы и рядов,
// а также в игровом оформлении, которое строится без сенсора, у каждой цели жеста объявлена
// команда (FlowDecl.GetKind), кроме явных исключений пункта d: кнопка отладки, сегменты
// скорости (игровой экран и ступени скорости карточки записи, дополнение по решению ведущего
// 25.12.2026), ползунок кадра, клик по подложке затемнения, учебная кнопка «Нажмите жестом»
// шагов «да» обучения (T111f4f: команда таблицы у неё нет, шаг ведёт жест, S82).
// Исключения проверяются в обе
// стороны: цель без команды вне перечня — отказ; у исключения объявлена команда — отказ
// (исключение больше не исключение). Цели собираются дублем правила окна
// CollectGestureTargets (LayoutFitsTargets.CollectTargets): отличие от окна — видимость по
// свойству Visibility вдоль предков до корня (окно не показано, IsVisible недоступен) и без
// проверки границ к окну; правило дубля уже покрывало некнопочные элементы с командой
// (T111f5d2i) и Tag «no-gesture».

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;
using static DanceLab.View.Tests.GestureTargetsTree;
using static DanceLab.View.Tests.LayoutFitsScreen;

namespace DanceLab.View.Tests
{
    /// <summary>Обход дерева экранов: у каждой цели жеста есть объявленная команда (T111f5d2zD).</summary>
    public class GestureTargetsHaveCommandsTests
    {
        /// <summary>(а) Все 24 значения PreGameScreen: у каждой цели жеста объявлена команда.</summary>
        [Fact]
        public void EveryPreGameScreen_EveryTargetHasCommand()
        {
            var states = SingleStates().ToList();
            var covered = states.Select(s => s.Screen).ToHashSet();
            foreach (var screen in Enum.GetValues(typeof(PreGameScreen)).Cast<PreGameScreen>())
            {
                Assert.True(covered.Contains(screen), "экран не обойдён: " + screen);
            }

            Assert.Equal(Enum.GetValues(typeof(PreGameScreen)).Length, states.Count); // по одному состоянию на значение
            var failures = states.SelectMany(CheckState).ToList();
            Assert.True(failures.Count == 0, "цели без команды:\n" + string.Join("\n", failures));
        }

        /// <summary>(б) Варианты полосы и рядов (каталог NarrowScreens и дополнения zD): у каждой
        /// цели жеста объявлена команда.</summary>
        [Fact]
        public void VariantStates_EveryTargetHasCommand()
        {
            var failures = VariantStates().SelectMany(CheckState).ToList();
            Assert.True(failures.Count == 0, "цели без команды:\n" + string.Join("\n", failures));
        }

        /// <summary>(в) Игровое оформление без сенсора (образец GameChromeCommandsTests): полосы,
        /// меню паузы, полоса итогов, страницы положений паузы, «Ракурсы эталона» и ряд второго
        /// ракурса: у каждой цели есть команда, кроме явных исключений пункта d; у каждого
        /// исключения команды нет.</summary>
        [Fact]
        public void GameChromeLayers_EveryTargetHasCommand_ExceptExplicit()
        {
            var failures = new List<string>();
            StaRunner.Run(() =>
            {
                var chrome = new GameChrome();
                chrome.SetWindowSize(1320.0, 780.0);
                chrome.SetPlaying(true); // игровой режим: нижняя полоса HUD показана, как в танце

                // явные исключения пункта d, объявление команды у них — отказ факта
                var topStack = (StackPanel)((Grid)chrome.Top).Children[1];
                var debugButton = (Button)topStack.Children[2]; // «⚙» отладка
                var rightStack = (StackPanel)((Grid)chrome.Bottom).Children[2];
                var segments = ((StackPanel)((Border)rightStack.Children[0]).Child!).Children.OfType<Button>().ToList();
                var frameSlider = rightStack.Children[1]; // «Кадр» (ZoomControl), ползунок
                Assert.Null(FlowDecl.GetKind(debugButton));
                Assert.All(segments, segment => Assert.Equal(CommandKind.Press, FlowDecl.GetKind(segment))); // ступени скорости несут команду (T111f11c)
                Assert.Null(FlowDecl.GetKind(frameSlider));
                Assert.Null(FlowDecl.GetKind(chrome.Overlay)); // клик по подложке затемнения
                var allowed = new HashSet<DependencyObject> { debugButton, frameSlider };

                WalkLayer(chrome.Top, "верхняя полоса", allowed, failures);
                WalkLayer(chrome.Bottom, "нижняя полоса", allowed, failures);
                chrome.SetPauseMenu(true);
                WalkLayer(chrome.PauseMenuRoot, "меню паузы", allowed, failures);
                chrome.ShowFinal("Итоги", "1:23", string.Empty);
                WalkLayer(chrome.FinalBandRoot, "полоса итогов", allowed, failures);
                chrome.SetPauseCameraScreens(NinePositions(), 1, 2, 3);
                chrome.OpenPauseCamera();
                WalkLayer(chrome.PauseCameraRoot, "положения паузы, страница 1", allowed, failures);
                chrome.TurnPauseCameraPage(1);
                WalkLayer(chrome.PauseCameraRoot, "положения паузы, страница 2", allowed, failures);
                chrome.OpenPauseViews();
                WalkLayer(chrome.PauseViewsRoot, "ракурсы эталона паузы", allowed, failures);
                chrome.OpenPauseSecondRow();
                WalkLayer(chrome.PauseCameraRoot, "ряд второго ракурса, страница 1", allowed, failures);
                chrome.TurnPauseCameraPage(1);
                WalkLayer(chrome.PauseCameraRoot, "ряд второго ракурса, страница 2", allowed, failures);
            });
            Assert.True(failures.Count == 0, "цели без команды:\n" + string.Join("\n", failures));
        }

        /// <summary>Положения камер 1-9 (без видео).</summary>
        private static List<int> NinePositions()
        {
            var list = new List<int>();
            for (var i = 1; i <= 9; i++)
            {
                list.Add(i);
            }

            return list;
        }

        /// <summary>Обход слоя игрового оформления дублем правила окна: в слое есть цели, у
        /// каждой объявлена команда, кроме элементов из явных исключений.</summary>
        private static void WalkLayer(DependencyObject root, string label, HashSet<DependencyObject> allowed, List<string> failures)
        {
            var targets = LayoutFitsTargets.CollectTargets(root, root);
            if (targets.Count == 0)
            {
                failures.Add(label + ": целей жеста не нашлось");
            }

            foreach (var element in targets)
            {
                if (FlowDecl.GetKind(element) == null && !allowed.Contains(element))
                {
                    failures.Add(label + ": цель без команды: " + Describe(element));
                }
            }
        }
    }
}
