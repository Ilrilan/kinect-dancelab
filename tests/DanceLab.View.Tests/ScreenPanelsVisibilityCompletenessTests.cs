// T112s-c2: безоконная проверка полноты словаря панелей в конструкторе ScreenPanelsVisibility:
// без одного ключа бросает ArgumentException с именем панели, полный набор ключей проходит.
// Значения null допустимы (UIElement — ссылочный тип), элементы WPF не создаются — тест
// идёт в сбойной среде без окон.

using System;
using System.Collections.Generic;
using System.Windows;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Полнота словаря панелей (T112s-c2): ключи обязаны покрывать все члены PanelId.</summary>
    public class ScreenPanelsVisibilityCompletenessTests
    {
        /// <summary>Полный набор ключей PanelId со значениями null: без создания элементов WPF.</summary>
        private static Dictionary<PanelId, UIElement> FullDictionary()
        {
            var panels = new Dictionary<PanelId, UIElement>();
            foreach (PanelId id in Enum.GetValues(typeof(PanelId)))
            {
                panels[id] = null!;
            }

            return panels;
        }

        /// <summary>(а) Без одного ключа конструктор бросает ArgumentException с именем панели.</summary>
        [Fact]
        public void Constructor_MissingKey_ThrowsWithPanelName()
        {
            Dictionary<PanelId, UIElement> panels = FullDictionary();
            panels.Remove(PanelId.SceneParamsTable);

            ArgumentException error = Assert.Throws<ArgumentException>(
                () => new ScreenPanelsVisibility(panels, null!));

            Assert.Contains(PanelId.SceneParamsTable.ToString(), error.Message);
        }

        /// <summary>(б) Полный набор ключей конструктор проходит; значения null не мешают.</summary>
        [Fact]
        public void Constructor_FullKeySet_Passes()
        {
            Dictionary<PanelId, UIElement> panels = FullDictionary();

            var visibility = new ScreenPanelsVisibility(panels, null!);

            Assert.NotNull(visibility);
        }

        /// <summary>(в) Null-словарь — ArgumentNullException с именем параметра, а не
        /// NullReferenceException (ревью T112s-c2, замечание 1).</summary>
        [Fact]
        public void Constructor_NullDictionary_ThrowsArgumentNull()
        {
            ArgumentNullException error = Assert.Throws<ArgumentNullException>(
                () => new ScreenPanelsVisibility(null!, null!));

            Assert.Equal("panels", error.ParamName);
        }

        /// <summary>(г) Две недостающие панели: оба имени в тексте ошибки (ревью T112s-c2, замечание 5).</summary>
        [Fact]
        public void Constructor_TwoMissingKeys_NamesBothPanels()
        {
            Dictionary<PanelId, UIElement> panels = FullDictionary();
            panels.Remove(PanelId.Login);
            panels.Remove(PanelId.TopStrip);

            ArgumentException error = Assert.Throws<ArgumentException>(
                () => new ScreenPanelsVisibility(panels, null!));

            Assert.Contains(PanelId.Login.ToString(), error.Message);
            Assert.Contains(PanelId.TopStrip.ToString(), error.Message);
        }
    }
}
