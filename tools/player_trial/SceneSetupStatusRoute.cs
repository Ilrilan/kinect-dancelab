// SceneSetupStatusRoute.cs — маршрут строки состояния шагов полной настройки сцены.
// Вынесено из PreGameChrome.SceneSetup.cs (T111f8sl30, правило о размерах файлов,
// specs/player/trial-architecture.md): решение, куда идёт текст состояния, состояние
// остаётся в PreGameChrome.

namespace PlayerTrial
{
    /// <summary>
    /// Маршрут строки состояния шагов полной настройки (S112, S113, T109t2; правка
    /// первого контура T110s2, T110y3b): на шаге показов в границах экрана настройки
    /// текст становится подписью «Точка N из 5» колонки текста верхней полосы, иначе
    /// идёт в строку подсказки. Чистая функция без состояния.
    /// </summary>
    internal static class SceneSetupStatusRoute
    {
        /// <summary>Текст состояния идёт в подпись шага показов: только на экране полной
        /// настройки и на её шаге показов; прочие шаги и экраны — строка подсказки.</summary>
        public static bool ToPointLine(bool onSceneSetupScreen, PreGameChrome.SceneSetupStep step)
        {
            return onSceneSetupScreen && step == PreGameChrome.SceneSetupStep.Points;
        }
    }
}
