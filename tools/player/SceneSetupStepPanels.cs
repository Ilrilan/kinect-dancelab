// SceneSetupStepPanels.cs — видимость панелей полной настройки сцены по шагу
// (правки первого контура T110s2, T110y3b; место S128 и инструкция S130, T110af3a;
// T111f8sl7). Вынесено из PreGameChrome.SceneSetup.cs: чистый перенос тела
// ApplySceneSetupStepVisuals, поведение прежнее.

using System.Windows;

namespace DanceLab.Player
{
    /// <summary>
    /// Видимость пары «макет + колонка», панели шага места и инструкции «Точность низка»
    /// по шагу полной настройки. T111f8sl7: вынесено из PreGameChrome.SceneSetup.cs
    /// без изменения поведения; зависимости подаются параметрами.
    /// </summary>
    internal static class SceneSetupStepPanels
    {
        /// <summary>Видимость пары «макет + колонка», панели шага места и инструкции «Точность
        /// низка» по шагу (правки первого контура T110s2, T110y3b; место S128 и инструкция
        /// S130, T110af3a): на шагах показов и места пара скрыта — макет телевизора не
        /// рисуется, на показах тексты стоят в верхней полосе, на месте — панель шага места;
        /// на диагонали — макет с колонкой текста; на готовности, повторе, «Точность низка»
        /// и итоге — колонка текста без макета, пустого серого прямоугольника слева нет;
        /// инструкция «Точность низка» видна только на этом шаге.</summary>
        public static void Apply(UIElement pair, UIElement placePanel, UIElement lowInstructions,
            UIElement frame, PreGameChrome.SceneSetupStep step)
        {
            var pairHidden = step == PreGameChrome.SceneSetupStep.Points
                || step == PreGameChrome.SceneSetupStep.Place;
            pair.Visibility = pairHidden
                ? Visibility.Collapsed
                : Visibility.Visible;
            placePanel.Visibility = step == PreGameChrome.SceneSetupStep.Place
                ? Visibility.Visible
                : Visibility.Collapsed;
            lowInstructions.Visibility = step == PreGameChrome.SceneSetupStep.AccuracyLow
                ? Visibility.Visible
                : Visibility.Collapsed;
            frame.Visibility = step == PreGameChrome.SceneSetupStep.Diagonal
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }
}
