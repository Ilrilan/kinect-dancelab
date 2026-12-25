// TutorialCursorAnimator.cs — учебный курсор обучения (кольцо и линия у кисти наставника).
// Вынесено из PreGameChrome.Tutorial.cs (T111f8sl14): видимость слоя и положение кольца
// с линией по шагу и времени. Код перенесён без изменений.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>
    /// Учебный курсор обучения (T111f8sl14, S81; S157, T157): кольцо на высоте кисти
    /// наставника, 151 пиксель от верха сцены, с отступом от центра; на шагах покачивания
    /// и остановки курсора нет. Код перенесён из PreGameChrome.Tutorial.cs без изменений.
    /// </summary>
    internal sealed class TutorialCursorAnimator
    {
        private readonly Canvas layer;
        private readonly Ellipse ring;
        private readonly Line line;

        internal TutorialCursorAnimator(Canvas layer, Ellipse ring, Line line)
        {
            this.layer = layer;
            this.ring = ring;
            this.line = line;
        }

        /// <summary>Видимость и положение курсора по шагу и времени (S81; S157, T157 —
        /// на всех шагах «да»); вызывается каждым вызовом ShowTutorial.</summary>
        internal void Update(TutorialStep step, double tSec)
        {
            var cursorStep = step == TutorialStep.Point || TutorialPlanSteps.IsYesStep(step);
            layer.Visibility = cursorStep ? Visibility.Visible : Visibility.Collapsed;
            if (cursorStep)
            {
                var offset = step == TutorialStep.Point
                    ? 90.0 * Math.Sin((2.0 * Math.PI * tSec) / GestureLeader.PointPeriodSec)
                    : 15.0;
                var x = 210.0 + offset;
                Canvas.SetLeft(ring, x - 12.0);
                Canvas.SetTop(ring, 151.0 - 12.0);
                line.X1 = 210.0;
                line.Y1 = 151.0;
                line.X2 = x;
                line.Y2 = 151.0;
            }
        }
    }
}
