// TutorialDotsTrack.cs — точки шагов обучения (полоса прогресса по плану).
// Вынесено из PreGameChrome.Tutorial.cs (T111f8sl14): построение точек по числу шагов
// плана и раскраска пройдено-текущая-будущее. Код перенесён без изменений.

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>
    /// Точки шагов обучения (T111f8sl14, S157, T157): держит панель и список точек, строит
    /// точки по числу шагов плана и красит состояния (0 пройдено, 1 текущая, 2 будущее).
    /// Код перенесён из PreGameChrome.Tutorial.cs без изменений.
    /// </summary>
    internal sealed class TutorialDotsTrack
    {
        private readonly Panel dotsPanel;
        private readonly List<Ellipse> dots;

        internal TutorialDotsTrack(Panel dotsPanel, List<Ellipse> dots)
        {
            this.dotsPanel = dotsPanel;
            this.dots = dots;
        }

        /// <summary>Точки шагов по плану (S157, T157): число точек равно числу шагов плана;
        /// при другом числе прежние точки перестраиваются.</summary>
        internal void Rebuild(IReadOnlyList<TutorialStep> plan)
        {
            if (dots.Count == plan.Count)
            {
                return;
            }

            dotsPanel.Children.Clear();
            dots.Clear();
            for (var i = 0; i < plan.Count; i++)
            {
                var dot = new Ellipse { Width = 10, Height = 10, Margin = new Thickness(4) };
                dots.Add(dot);
                dotsPanel.Children.Add(dot);
            }
        }
        /// <summary>Состояния точек шагов (S157): 0 пройдено, 1 текущая, 2 будущее.</summary>
        internal void Mark(int stepIndex)
        {
            for (var i = 0; i < dots.Count; i++)
            {
                var state = i < stepIndex ? 0 : i == stepIndex ? 1 : 2;
                var dot = dots[i];
                dot.Fill = state == 0 ? GameStyle.Solid(GameStyle.AccentColor) : null;
                dot.StrokeThickness = state == 0 ? 0.0 : 2.0;
                dot.Stroke = state == 1
                    ? GameStyle.Solid(GameStyle.AccentColor)
                    : state == 2 ? GameStyle.Solid(GameStyle.PanelBorder) : null;
            }
        }
    }
}
