using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Тесты SettingsStyles (T111f8sl8): заморозка кистей, тёмная кнопка строится
    /// из поданных кистей, тёмные ComboBox и ComboBoxItem разбираются из XAML-строк.</summary>
    public class SettingsStylesTests
    {
        /// <summary>Frozen замораживает кисть и возвращает её же.</summary>
        [Fact]
        public void Frozen_ReturnsSameBrushFrozen()
        {
            StaRunner.Run(() =>
            {
                var brush = new SolidColorBrush(Color.FromRgb(0x2a, 0x2c, 0x34));

                var frozen = SettingsStyles.Frozen(brush);

                Assert.Same(brush, frozen);
                Assert.True(frozen.IsFrozen);
            });
        }

        /// <summary>Тёмный стиль кнопки (S23): TargetType Button, фон и подпись — поданные
        /// кисти, шаблон с тремя триггерами: наведение, нажатие (вуаль на «hover»),
        /// отключение (тускнеет «bg»).</summary>
        [Fact]
        public void CreateDarkButtonStyle_UsesPassedBrushes_BuildsTemplateWithTriggers()
        {
            StaRunner.Run(() =>
            {
                var ringIdle = new SolidColorBrush(Color.FromRgb(0x2a, 0x2c, 0x34));
                var text = new SolidColorBrush(Color.FromRgb(0xe6, 0xe6, 0xea));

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

        /// <summary>Тёмный ComboBox (E32): XAML-строка разбирается в стиль ComboBox с шаблоном.</summary>
        [Fact]
        public void CreateDarkComboBoxStyle_ParsesToComboBoxStyle()
        {
            StaRunner.Run(() =>
            {
                var style = SettingsStyles.CreateDarkComboBoxStyle();

                Assert.Equal(typeof(ComboBox), style.TargetType);
                Assert.NotNull(ValueOf(style, Control.TemplateProperty));
            });
        }

        /// <summary>Тёмный ComboBoxItem (E32): XAML-строка разбирается в стиль ComboBoxItem
        /// с шаблоном.</summary>
        [Fact]
        public void CreateDarkComboBoxItemStyle_ParsesToComboBoxItemStyle()
        {
            StaRunner.Run(() =>
            {
                var style = SettingsStyles.CreateDarkComboBoxItemStyle();

                Assert.Equal(typeof(ComboBoxItem), style.TargetType);
                Assert.NotNull(ValueOf(style, Control.TemplateProperty));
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
    }
}
