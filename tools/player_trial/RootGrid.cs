// Корень экранов до трека: следит за родителем-площадью (T110y3d2) — подписка на смену
// размера площади переклеивается при смене родителя, при изменении размера площади
// поднимается AreaResized. Вынесен из PreGameChrome.cs, задача T111f8a, правило
// о размерах файлов (specs/player/trial-architecture.md, «Размеры и размещение»).

using System;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>Корень экранов до игры: следит за родителем-площадью (T110y3d2) — при
    /// смене родителя подписка на SizeChanged площади переклеивается, при изменении
    /// размера площади поднимается AreaResized. Сумма абсолютных строк держит высоту
    /// корня прежней, поэтому SizeChanged у самого корня при уменьшении площади не
    /// приходит — сигнал берут у родителя.</summary>
    internal sealed class RootGrid : Grid
    {
        /// <summary>Площадь (родитель корня) сменила размер (T110y3d2).</summary>
        public event EventHandler? AreaResized;

        /// <summary>Родитель сменился: отписаться от прежней площади, подписаться на
        /// новую (корень без родителя — безоконные проверки — молча остаётся без подписки).</summary>
        protected override void OnVisualParentChanged(DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);
            if (oldParent is FrameworkElement oldArea)
            {
                oldArea.SizeChanged -= OnAreaSizeChanged;
            }

            if (Parent is FrameworkElement newArea)
            {
                newArea.SizeChanged += OnAreaSizeChanged;
            }
        }

        private void OnAreaSizeChanged(object sender, SizeChangedEventArgs e)
        {
            AreaResized?.Invoke(this, EventArgs.Empty);
        }
    }
}
