// BandFrameScreens.cs — перечень экранов с полосой-рамкой снизу (T110y1, T110y2, T110y3a, T110y3b):
// чистый предикат «экран -> есть рамка». Вынесено из PreGameChrome.Navigation.cs, решение о рамке
// в методе Show (T111f8sl4, specs/player/trial-architecture.md); перечень условий перенесён
// слово в слово, поведение прежнее.

using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>
    /// Экраны с полосой-рамкой снизу (T110y1..T110y3c): предикат для решения показа экрана
    /// (specs/player/trial-pre-game.md). Вынесено из PreGameChrome.Show (T111f8sl4).
    /// </summary>
    internal static class BandFrameScreens
    {
        /// <summary>Есть ли полоса-рамка на экране: меню, стиль, библиотека и карточка записи,
        /// ракурсы, поддерево профилей, экраны сцены, настройки, листаемые списки, обучение и
        /// экраны показа; вход (и неоткрытая более заглушка, T110y3c) — без рамки.</summary>
        public static bool Includes(PreGameScreen screen)
        {
            return screen == PreGameScreen.Menu || screen == PreGameScreen.Styles
                || screen == PreGameScreen.Record || screen == PreGameScreen.Camera
                || screen == PreGameScreen.Views || screen == PreGameScreen.Profiles
                || screen == PreGameScreen.Profile || screen == PreGameScreen.ProfileEdit
                || screen == PreGameScreen.ProfileColours || screen == PreGameScreen.ProfileDelete
                || screen == PreGameScreen.SceneCheck || screen == PreGameScreen.SceneParams
                || screen == PreGameScreen.SceneSetup || screen == PreGameScreen.Scene3d
                || screen == PreGameScreen.Settings
                || screen == PreGameScreen.Records
                || screen == PreGameScreen.History
                || screen == PreGameScreen.NextUp
                || screen == PreGameScreen.Measures
                || screen == PreGameScreen.Tutorial
                || screen == PreGameScreen.PreviewOffer
                || screen == PreGameScreen.PreviewDone;
        }
    }
}
