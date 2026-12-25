using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Settings;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SettingsSwitchesScreenTests
    {
        /// <summary>Кнопки в дереве корня с границами в координатах корня (рекурсивно).</summary>
        private static List<(Button Button, Rect Bounds)> CollectButtons(DependencyObject node, DependencyObject root)
        {
            var found = new List<(Button, Rect)>();
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is Button button)
                {
                    var bounds = button.TransformToAncestor((Visual)root).TransformBounds(new Rect(button.RenderSize));
                    found.Add((button, bounds));
                }

                found.AddRange(CollectButtons(child, root));
            }

            return found;
        }

        /// <summary>Текстовые блоки в дереве корня с границами в координатах корня (рекурсивно).</summary>
        private static List<(TextBlock Block, Rect Bounds)> CollectTexts(DependencyObject node, DependencyObject root)
        {
            var found = new List<(TextBlock, Rect)>();
            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(node, i);
                if (child is TextBlock block)
                {
                    var bounds = block.TransformToAncestor((Visual)root).TransformBounds(new Rect(block.RenderSize));
                    found.Add((block, bounds));
                }

                found.AddRange(CollectTexts(child, root));
            }

            return found;
        }

        /// <summary>Компоновка экрана настроек помещается на обеих страницах (S156, T156):
        /// страница удержания — значение в поле содержания 0,154-0,733 H, кнопки «−»/«+»/«›»
        /// в полосе; страница способов — все шесть строк-переключателей в поле содержания
        /// (шесть строк в один экран не помещаются, потому вторая страница), «‹» в полосе;
        /// целей жеста (видимые кнопки без «no-gesture») не больше 13 — поле + шапка с «Нет»
        /// (specs/player/trial-gesture-targets.md).</summary>
        [Fact]
        public void SettingsScreen_BothPages_FitContentField_AndTargetLimit()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.SetTuning(new TuningSettings(2.5));
                chrome.Show(PreGameScreen.Settings);
                chrome.Root.UpdateLayout();

                var fieldTop = 0.154 * RootHeight;
                var fieldBottom = 0.733 * RootHeight;
                var bandTop = 0.75 * RootHeight;

                // страница 1: значение удержания в поле, три кнопки полосы
                var value = CollectTexts(chrome.Root, chrome.Root).Single(t => t.Block.Text == "2,5 с");
                Assert.True(value.Bounds.Top >= fieldTop - 1.0 && value.Bounds.Bottom <= fieldBottom + 2.0,
                    "значение удержания вне поля содержания: " + value.Bounds.ToString());
                Assert.Equal(3, CollectButtons(chrome.Root, chrome.Root)
                    .Count(b => b.Button.Visibility == Visibility.Visible && b.Bounds.Top >= bandTop));

                // страница 2: шесть строк-переключателей в поле содержания, «‹» в полосе
                chrome.ShowMethodsPage(); // действие таблицы: страница способов (T111f5d2h)
                chrome.Root.UpdateLayout();
                var buttons = CollectButtons(chrome.Root, chrome.Root);
                var visible = buttons.Where(b => b.Button.Visibility == Visibility.Visible).ToList();
                foreach (var (method, label) in PreGameChrome.MethodRows)
                {
                    var button = chrome.SettingsMethodButton(method);
                    Assert.NotNull(button);
                    var bounds = visible.Single(b => ReferenceEquals(b.Button, button)).Bounds;
                    Assert.True(bounds.Top >= fieldTop - 1.0 && bounds.Bottom <= fieldBottom + 2.0,
                        "строка «" + label + "» вне поля содержания: " + bounds.ToString());
                }

                // подписи шести строк — тексты экрана (рядом с кнопками-переключателями)
                var texts = CollectTexts(chrome.Root, chrome.Root).Select(t => t.Block.Text).ToList();
                foreach (var (_, label) in PreGameChrome.MethodRows)
                {
                    Assert.Contains(label, texts);
                }

                var bandButtons = visible.Count(b => b.Bounds.Top >= bandTop);
                Assert.Equal(1, bandButtons); // «‹» — единственная кнопка полосы страницы способов
                var targets = visible.Count(b => (b.Button.Tag as string) != "no-gesture");
                Assert.True(targets <= 13, "целей на странице способов " + targets + " больше 13");
            });
        }

        /// <summary>Таблица включателей (правка первого контура T157b): кнопки «вкл»/«выкл»
        /// в одном столбце — левые края всех шести равны и ширины равны; подписи выровнены
        /// по правому краю первого столбца — правые края подписей равны.</summary>
        [Fact]
        public void SettingsMethodsPage_ButtonsOneColumn_LabelsRightEdge()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.SetTuning(new TuningSettings(2.5));
                chrome.Show(PreGameScreen.Settings);
                chrome.ShowMethodsPage(); // действие таблицы: страница способов (T111f5d2h)
                chrome.Root.UpdateLayout();

                var visible = CollectButtons(chrome.Root, chrome.Root)
                    .Where(b => b.Button.Visibility == Visibility.Visible).ToList();
                var switchBounds = PreGameChrome.MethodRows.Select(row => visible.Single(b =>
                    ReferenceEquals(b.Button, chrome.SettingsMethodButton(row.Method))).Bounds).ToList();
                Assert.Equal(6, switchBounds.Count);

                foreach (var bounds in switchBounds.Skip(1))
                {
                    Assert.True(Math.Abs(bounds.Left - switchBounds[0].Left) < 0.5,
                        "левые края кнопок не равны: " + switchBounds[0].Left.ToString("0.0")
                        + " против " + bounds.Left.ToString("0.0"));
                    Assert.True(Math.Abs(bounds.Width - switchBounds[0].Width) < 0.5,
                        "ширины кнопок не равны: " + switchBounds[0].Width.ToString("0.0")
                        + " против " + bounds.Width.ToString("0.0"));
                }

                var texts = CollectTexts(chrome.Root, chrome.Root).ToList();
                var labelRights = PreGameChrome.MethodRows.Select(row =>
                    texts.Single(t => t.Block.Text == row.Label).Bounds.Right).ToList();
                foreach (var right in labelRights.Skip(1))
                {
                    Assert.True(Math.Abs(right - labelRights[0]) < 0.5,
                        "правые края подписей не равны: " + labelRights[0].ToString("0.0")
                        + " против " + right.ToString("0.0"));
                }
            });
        }
    }
}
