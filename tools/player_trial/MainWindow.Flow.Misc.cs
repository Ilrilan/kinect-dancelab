// MainWindow.Flow.Misc.cs — окно: подписки на события вида семейства Misc (T111f5d2,
// specs/player/trial-architecture.md): обучение (TutorialFeature) и настройки
// (SettingsFeature); «Настройки» главного меню по экрану кнопки. Строки подписок
// перенесены из MainWindow.cs слово в слово; порядок подписок прежний: вызовы методов
// стоят в MainWindow.cs на местах первых строк блока.
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    internal sealed partial class MainWindow
    {
        private void SubscribeMiscTutorialFlow()
        {
            preGame.TutorialRequested += OpenTutorialFromHeader; // «✋ Обучение» в шапке (S80, T78)
            preGame.TutorialSkipRequested += FinishTutorial; // «Пропустить» (S80, T78)
            preGame.TutorialSpeakerToggled += ToggleTutorialSpeaker; // кнопка звука (S81, T78)
        }

        private void SubscribeMiscSettingsFlow()
        {
            preGame.SettingsRequested += () => preGame.Show(PreGameScreen.Settings); // «Настройки» главного меню (S2, T110ae2)
            preGame.SettingsHoldStepRequested += steps => ApplyTuning(tuning.StepHold(steps)); // «−»/«+» экрана настроек (S2, T110ae2)
            preGame.SettingsMethodToggled += ApplyMethodToggle; // включатели способов экрана настроек (S156, T156)
        }
    }
}
