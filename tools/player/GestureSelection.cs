using System;
using System.Collections.Generic;
using System.Windows;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>
    /// Выбор цели жеста и её ореол (S74, S95): выбранный элемент по индексу ореола, ореол
    /// выбранного элемента и ореолы всех целей в порядке targets. Вынесено из GestureController
    /// при дроблении файла (T111f8, задача T111f8sk3).
    /// </summary>
    internal sealed class GestureSelection
    {
        private int selectedIndex;
        private FrameworkElement? activeElement;
        private Rect activeBounds;
        private readonly List<Rect> haloBounds = new List<Rect>();

        /// <summary>Выбранный элемент или null.</summary>
        public FrameworkElement? Element => activeElement;

        /// <summary>Ореол выбранного элемента (S74).</summary>
        public Rect Bounds => activeBounds;

        /// <summary>Ореолы всех целей, в порядке targets (S95).</summary>
        public IReadOnlyList<Rect> HaloBounds => haloBounds;

        /// <summary>Индекс выбранного ореола; вне ореолов — -1.</summary>
        public int Index => selectedIndex;

        /// <summary>Число ореолов (число целей последнего SetHalos).</summary>
        public int HaloCount => haloBounds.Count;

        /// <summary>Выбор цели по индексу ореола.</summary>
        public void Select(int index, IReadOnlyList<GestureTarget> targets)
        {
            selectedIndex = index;
            activeElement = index >= 0 && index < targets.Count ? targets[index].Element : null;
            activeBounds = index >= 0 && index < haloBounds.Count ? haloBounds[index] : default;
        }

        /// <summary>Сброс выбора (пропажа курсора, Reset): индекс -1, элемент null.</summary>
        public void SelectNone()
        {
            Select(-1, Array.Empty<GestureTarget>());
        }

        /// <summary>Снять ореолы (пропажа курсора, Reset).</summary>
        public void ClearHalos()
        {
            haloBounds.Clear();
        }

        /// <summary>Ореолы всех целей по построенным зонам (S95): предыдущие сняты, зоны переведены в пиксели окна.</summary>
        public void SetHalos(Zone[] zones)
        {
            haloBounds.Clear();
            for (var i = 0; i < zones.Length; i++)
            {
                haloBounds.Add(new Rect(zones[i].X, zones[i].Y, zones[i].Width, zones[i].Height));
            }
        }
    }
}
