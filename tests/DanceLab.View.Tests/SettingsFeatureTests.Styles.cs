using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SettingsFeatureTests
    {

        /// <summary>Тёмный стиль кнопки (S23): фон и подпись из поданных кистей — статический
        /// способ SettingsStyles.CreateDarkButtonStyle, единое место сборки стиля (T112s-c6g);
        /// шаблон с тремя триггерами — наведение и нажатие светят вуаль на «hover»,
        /// отключение тускнит «bg».</summary>
        [Fact]
        public void CreateDarkButtonStyle_BuildsTemplateWithTriggers()
        {
            StaRunner.Run(() =>
            {
                var ringIdle = Frozen(new SolidColorBrush(Color.FromRgb(0x2a, 0x2c, 0x34)));
                var text = Frozen(new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea)));

                var style = SettingsStyles.CreateDarkButtonStyle(ringIdle, text);

                Assert.Equal(typeof(Button), style.TargetType);
                Assert.Same(ringIdle, ValueOf(style, Control.BackgroundProperty));
                Assert.Same(text, ValueOf(style, Control.ForegroundProperty));
                var template = (ControlTemplate)ValueOf(style, Control.TemplateProperty)!;
                Assert.Equal(3, template.Triggers.Count);
                AssertTrigger(template, UIElement.IsMouseOverProperty, UIElement.OpacityProperty, 0.12, "hover");
                AssertTrigger(template, Button.IsPressedProperty, UIElement.OpacityProperty, 0.24, "hover");
                AssertTrigger(template, UIElement.IsEnabledProperty, UIElement.OpacityProperty, 0.4, "bg");
            });
        }

        /// <summary>Тёмные ComboBox и ComboBoxItem (E32): полные шаблоны из XAML-строк
        /// разбираются в стили нужных типов.</summary>
        [Fact]
        public void CreateDarkComboBoxStyles_ParseToStyles()
        {
            StaRunner.Run(() =>
            {
                Assert.Equal(typeof(ComboBox), SettingsFeature.CreateDarkComboBoxStyle().TargetType);
                Assert.Equal(typeof(ComboBoxItem), SettingsFeature.CreateDarkComboBoxItemStyle().TargetType);
            });
        }

        private static object? ValueOf(Style style, DependencyProperty property)
        {
            var setter = style.Setters.Cast<Setter>().Single(s => s.Property == property);
            return setter.Value;
        }

        private static void AssertTrigger(ControlTemplate template, DependencyProperty triggerProperty,
            DependencyProperty setterProperty, double value, string targetName)
        {
            var trigger = template.Triggers.Cast<Trigger>().Single(t => t.Property == triggerProperty);
            var setter = trigger.Setters.Cast<Setter>().Single(s => s.Property == setterProperty);
            Assert.Equal(value, setter.Value);
            Assert.Equal(targetName, setter.TargetName);
        }

        private static Brush Frozen(Brush brush)
        {
            brush.Freeze();
            return brush;
        }
    }
}
