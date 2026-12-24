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
    /// <summary>
    /// Включатели способов на экране «Настройки» без окна (specs/player/
    /// trial-gesture-menu-confirmation.md, S156, T156): блок «Способы подтверждения» — шесть
    /// строк «подпись + кнопка-переключатель „вкл“/„выкл“» на второй странице (кнопки «‹»
    /// и «›», экран открывается на первой — удержание); включатели несут команды Press
    /// с методом и новым значением (T111f5d2h); SetTuning обновляет тексты кнопок на открытой странице;
    /// ошибка последнего нажатия (ShowSettingsError) показывается и сбрасывается следующим
    /// нажатием; компоновка обеих страниц проходит поле содержания и предел целей; подсказки
    /// собираются по включателям (один сборщик GestureHint, три случая). Окно не создаётся
    /// (StaRunner), как в SettingsScreenTests.
    /// </summary>
    public class SettingsSwitchesScreenTests
    {
        /// <summary>Размер окна тестов: как в раскладке (окно по умолчанию 1320 на 780).</summary>
        private const double RootWidth = 1320.0;

        private const double RootHeight = 780.0;

        /// <summary>Хром на сетке корневого размера: Show и перестройки работают без окна.</summary>
        private static PreGameChrome BuildChrome()
        {
            var chrome = new PreGameChrome();
            var area = new Grid { Width = RootWidth, Height = RootHeight };
            area.Children.Add(chrome.Root);
            area.Measure(new Size(RootWidth, RootHeight));
            area.Arrange(new Rect(0, 0, RootWidth, RootHeight));
            area.UpdateLayout();
            return chrome;
        }

        /// <summary>Надпись кнопки: Content-TextBlock или пусто.</summary>
        private static string ButtonText(Button button)
        {
            return button.Content is TextBlock label ? label.Text : string.Empty;
        }

        /// <summary>Нажатие кнопки мышью (тот же путь, что жест: Gesture.SetAction зовёт одно).</summary>
        private static void Click(FrameworkElement button)
        {
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        }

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

        [Fact]
        public void SettingsMethodsPage_SixRows_Values_ToggleCommands_AndBack()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.SetTuning(new TuningSettings(2.5)); // все способы включены по умолчанию (S156)

                // экран открывается на первой странице: удержание, включателей нет (S156, T156)
                chrome.Show(PreGameScreen.Settings);
                Assert.Equal(1, chrome.SettingsPage);
                Assert.Null(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod));
                Assert.NotNull(chrome.SettingsMinusButton);
                Assert.NotNull(chrome.SettingsPlusButton);

                // «›» открывает страницу способов: шесть строк-переключателей, все «вкл»
                Assert.NotNull(chrome.SettingsMethodsForwardButton);
                chrome.ShowMethodsPage(); // действие таблицы: страница способов (T111f5d2h)
                Assert.Equal(2, chrome.SettingsPage);
                Assert.Null(chrome.SettingsMinusButton);
                Assert.Null(chrome.SettingsPlusButton);
                Assert.NotNull(chrome.SettingsHoldBackButton);
                foreach (var (method, _) in PreGameChrome.MethodRows)
                {
                    var button = chrome.SettingsMethodButton(method);
                    Assert.NotNull(button);
                    Assert.Equal("вкл", ButtonText(button!));
                }

                // включатели несут команды Press с методом и новым значением (S156, T156,
                // T111f5d2h): как их читает PointerInput (FlowDecl.GetKind/GetTarget); все
                // способы включены, обе цели «Off»
                Assert.Equal(CommandKind.Press,
                    FlowDecl.GetKind(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!));
                Assert.Equal(Targets.SettingsMethodToggle("NodOff"),
                    FlowDecl.GetTarget(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!));
                Assert.Equal(CommandKind.Press,
                    FlowDecl.GetKind(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Voice)!));
                Assert.Equal(Targets.SettingsMethodToggle("VoiceOff"),
                    FlowDecl.GetTarget(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Voice)!));

                // окно применяет (SetTuning): тексты кнопок обновляются, страница сохраняется
                chrome.SetTuning(new TuningSettings(2.5, nod: false, shake: true, sideArm: true, foot: true, cursorHold: true, voice: false));
                Assert.Equal(2, chrome.SettingsPage);
                Assert.Equal("выкл", ButtonText(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod)!));
                Assert.Equal("вкл", ButtonText(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Shake)!));
                Assert.Equal("выкл", ButtonText(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Voice)!));

                // «‹» возвращает страницу удержания: включателей нет, «−»/«+» на месте
                chrome.ShowHoldPage(); // действие таблицы: страница удержания (T111f5d2h)
                Assert.Equal(1, chrome.SettingsPage);
                Assert.Null(chrome.SettingsMethodButton(PreGameChrome.SettingsMethod.Nod));
                Assert.NotNull(chrome.SettingsMinusButton);
                Assert.NotNull(chrome.SettingsPlusButton);

                // повторное открытие экрана начинается с первой страницы (S156, T156)
                chrome.Show(PreGameScreen.Settings);
                Assert.Equal(1, chrome.SettingsPage);
            });
        }

        /// <summary>Ошибка последнего нажатия (S156, T156): показывается на экране настроек
        /// вместо сообщения о сохранении и сбрасывается следующим успешным нажатием
        /// (перестройкой экрана).</summary>
        [Fact]
        public void SettingsError_ShownUntilNextPress()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Settings);
                Click(chrome.SettingsMethodsForwardButton!);
                Assert.Equal(string.Empty, chrome.SettingsErrorText);

                chrome.ShowSettingsError(PreGameChrome.SettingsConfirmMethodsError);
                Assert.Equal(PreGameChrome.SettingsConfirmMethodsError, chrome.SettingsErrorText);
                Assert.Equal(PreGameChrome.SettingsConfirmMethodsError, chrome.SettingsErrorText); // держится до следующего нажатия

                // успешное нажатие (окно применило): ошибка сброшена
                chrome.SetTuning(new TuningSettings(2.5));
                Assert.Equal(string.Empty, chrome.SettingsErrorText);
            });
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

        /// <summary>Подсказки по включателям (S156, T156), три случая: все включены — прежние
        /// тексты; выключен кивок — слова про кивок нет; выключены кивок и покачивание — одна
        /// строка про руку. Оба контекста: «нет и назад» на экранах рамки и «нет» в главном
        /// меню; подсказка на открытом экране пересобирается сразу.</summary>
        [Fact]
        public void Hints_AssembledBySwitches_ThreeCases()
        {
            StaRunner.Run(() =>
            {
                // сборщик — единственный источник текста; прежние константы ему равны
                Assert.Equal("Рука: наведите на кнопку", GestureHints.GestureHint(false, false, false));
                Assert.Equal("Рука: наведите на кнопку · Покачивание: нет и назад", GestureHints.GestureHint(false, false, true));
                Assert.Equal("Рука: наведите на кнопку · Кивок: да", GestureHints.GestureHint(false, true, false));
                Assert.Equal(GestureHints.GestureHintBand, GestureHints.GestureHint(false, true, true));
                Assert.Equal(GestureHints.GestureHintPause, GestureHints.GestureHint(true, true, true));
                Assert.Equal(GestureHints.GestureHintFinal, GestureHints.GestureHint(false, true, false));
                Assert.Equal(GestureHints.GestureHintMenu, GestureHints.GestureHintPause);

                var chrome = BuildChrome();

                // случай 1: все включены — прежняя подсказка
                chrome.SetConfirmMethods(ConfirmMethods.All);
                chrome.Show(PreGameScreen.Menu);
                Assert.Equal(GestureHints.GestureHintMenu, chrome.StatusLineText);

                // случай 2: кивок выключен — «Кивок: да» пропадает, покачивание остаётся
                var nodOff = new ConfirmMethods { Nod = false, Shake = true, SideArm = true, Foot = true, CursorHold = true };
                chrome.SetConfirmMethods(nodOff);
                Assert.Equal(GestureHints.GestureHint(true, false, true), chrome.StatusLineText); // пересборка без смены экрана (текущий экран — меню)
                chrome.Show(PreGameScreen.Settings);
                Assert.Equal(GestureHints.GestureHint(false, false, true), chrome.StatusLineText);
                chrome.Show(PreGameScreen.Menu);
                Assert.Equal(GestureHints.GestureHint(true, false, true), chrome.StatusLineText); // в меню покачивание только «нет»

                // случай 3: выключены кивок и покачивание — одна строка про руку
                var onlyArm = new ConfirmMethods { Nod = false, Shake = false, SideArm = true, Foot = true, CursorHold = true };
                chrome.SetConfirmMethods(onlyArm);
                chrome.Show(PreGameScreen.Settings);
                Assert.Equal(GestureHints.GestureHintArmOnly, chrome.StatusLineText);
                chrome.Show(PreGameScreen.Menu);
                Assert.Equal(GestureHints.GestureHintArmOnly, chrome.StatusLineText);
            });
        }

        /// <summary>Шапка при голосе, выключенном в настройках (S156, T156): SetTuning с
        /// voice false и статус «выключен» — кнопки микрофона нет; с включённым голосом
        /// статус «выключен» кнопку не прячет (выключен клавишей V).</summary>
        [Fact]
        public void VoiceSwitch_HidesMicrophoneButton_InHeader()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Styles); // экран голоса: кнопка микрофона видна
                chrome.SetVoice(VoiceStatus.Listening, 0.2, string.Empty);
                Assert.Equal(Visibility.Visible, chrome.VoiceButtonVisibility);

                chrome.SetTuning(new TuningSettings(2.5, nod: true, shake: true, sideArm: true, foot: true, cursorHold: true, voice: false));
                chrome.SetVoice(VoiceStatus.Off, 0.0, string.Empty);
                Assert.Equal(Visibility.Collapsed, chrome.VoiceButtonVisibility); // выключен в «Настройках»: кнопки нет
            });
        }
    }
}
