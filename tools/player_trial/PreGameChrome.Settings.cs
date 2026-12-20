// PreGameChrome.Settings.cs — настройки.
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Settings» в partial-класс, без изменения кода.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: настройки (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome
    {
        /// <summary>Текст значения удержания экрана «Настройки» (specs/player/trial-settings.md,
        /// S2, T110ae3) — для проверок; экрана нет — текст последнего показа.</summary>
        public string SettingsHoldValueText => settingsHoldValueText;
        /// <summary>Кнопка «−» полосы экрана настроек (S2, T110ae3) — для проверок;
        /// другого экрана — null.</summary>
        public Button? SettingsMinusButton => settingsMinusButton;
        /// <summary>Кнопка «+» полосы экрана настроек (S2, T110ae3) — для проверок;
        /// другого экрана — null.</summary>
        public Button? SettingsPlusButton => settingsPlusButton;
        /// <summary>Экран «Настройки» (specs/player/trial-settings.md, S2, T110ae3): название,
        /// строка «Удержание позы и жеста», значение крупно («2,5 с» — запятая, один знак),
        /// полоса из кнопок «−» и «+» — обе цели жеста. Кнопка на границе остаётся видимой
        /// и ничего не делает: границы решает окно (SettingsHoldStepRequested).</summary>
        private void RebuildSettings()
        {
            // кивка без выбранного элемента на этом экране нет; «нет» головой (покачивание)
            // ведёт в главное меню (specs/player/trial-settings.md, S2, T110ae3)
            void GoToMenu()
            {
                Show(PreGameScreen.Menu);
            }

            HeadAnswer = (null, (Action)GoToMenu);
            contentPanel.Children.Clear();

            var box = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            box.Children.Add(GameStyle.MakeText("Удержание позы и жеста", 18, GameStyle.Solid(GameStyle.DimColor)));
            var value = GameStyle.MakeText(FormatHoldSec(holdSec), 44, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            value.HorizontalAlignment = HorizontalAlignment.Center;
            value.Margin = new Thickness(0, 12, 0, 0);
            box.Children.Add(value);
            contentPanel.Children.Add(box);
            settingsHoldValueText = FormatHoldSec(holdSec);

            void Minus()
            {
                SettingsHoldStepRequested?.Invoke(-1); // границы решает окно (S2, T110ae2)
            }

            void Plus()
            {
                SettingsHoldStepRequested?.Invoke(+1);
            }

            SetBand(false, new BandItem("−", (Action)Minus), new BandItem("+", (Action)Plus));
            settingsMinusButton = FindBandButton("−");
            settingsPlusButton = FindBandButton("+");
        }
        /// <summary>Значение удержания для экрана: «2,5 с» — запятая, один знак после запятой (S2).</summary>
        private static string FormatHoldSec(double value)
        {
            return value.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " с";
        }
        /// <summary>Окно подаёт значение удержания (specs/player/trial-settings.md, S3, T110ae2):
        /// текст значения обновляется; экран настроек открыт — перестраивается сразу.</summary>
        public void SetTuning(TuningSettings tuning)
        {
            holdSec = tuning.HoldSec;
            settingsHoldValueText = FormatHoldSec(holdSec);
            if (CurrentScreen == PreGameScreen.Settings)
            {
                RebuildSettings();
            }
        }
    }
}
