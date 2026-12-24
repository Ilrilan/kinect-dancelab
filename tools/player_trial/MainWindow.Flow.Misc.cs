// MainWindow.Flow.Misc.cs — окно: подписки на события вида семейства Misc (T111f5d2,
// specs/player/trial-architecture.md): обучение (TutorialFeature) и настройки
// (SettingsFeature); «Настройки» главного меню по экрану кнопки. Строки подписок
// перенесены из MainWindow.cs слово в слово; порядок подписок прежний: вызовы методов
// стоят в MainWindow.cs на местах первых строк блока. T111f5d2a3: те же тела зовут
// регистрации действий таблицы (RegisterMiscFlowActions); подписки и события не сняты.
using System;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность узла семейства Misc для регистраций действий таблицы
    /// (T111f5d2a3): подписка и регистрация зовут один метод; окно реализует явно.</summary>
    internal interface IMiscFlowNode
    {
        void OpenTutorialFromHeader();
        void FinishTutorial();
        void ShowSettingsScreen();
        void ShowSettingsMethodsPage();
        void ShowSettingsHoldPage();
        void ApplyHoldStep(int steps);
        void ToggleSettingsMethod(string methodState);
    }

    internal sealed partial class MainWindow : IMiscFlowNode
    {
        private void SubscribeMiscTutorialFlow()
        {
            preGame.TutorialRequested += OpenTutorialFromHeader; // «✋ Обучение» в шапке (S80, T78)
            preGame.TutorialSkipRequested += FinishTutorial; // «Пропустить» (S80, T78)
            preGame.TutorialSpeakerToggled += ToggleTutorialSpeaker; // кнопка звука (S81, T78)
        }

        private void SubscribeMiscSettingsFlow()
        {
            preGame.SettingsRequested += ShowSettingsScreen; // «Настройки» главного меню (S2, T110ae2)
            preGame.SettingsHoldStepRequested += ApplyHoldStep; // «−»/«+» экрана настроек (S2, T110ae2)
            preGame.SettingsMethodToggled += ApplyMethodToggle; // включатели способов экрана настроек (S156, T156)
        }

        /// <summary>Тело подписки SettingsRequested (T111f5d2a3).</summary>
        private void ShowSettingsScreen()
        {
            preGame.Show(PreGameScreen.Settings);
        }

        /// <summary>Тело подписки SettingsHoldStepRequested (T111f5d2a3).</summary>
        private void ApplyHoldStep(int steps)
        {
            ApplyTuning(tuning.StepHold(steps));
        }

        /// <summary>Аргумент цели Settings.MethodToggle:&lt;метод&gt;On|Off (например NodOn) —
        /// способ и новое значение одним куском (T111f5d2a2): разбор в пару для
        /// ApplyMethodToggle.</summary>
        private static void ParseMethodState(string methodState, out PreGameChrome.SettingsMethod method, out bool value)
        {
            foreach (PreGameChrome.SettingsMethod candidate in Enum.GetValues(typeof(PreGameChrome.SettingsMethod)))
            {
                if (methodState == candidate + "On")
                {
                    method = candidate;
                    value = true;
                    return;
                }

                if (methodState == candidate + "Off")
                {
                    method = candidate;
                    value = false;
                    return;
                }
            }

            throw new ArgumentException("неизвестный способ или значение: " + methodState, nameof(methodState));
        }

        /// <summary>Регистрации действий строк Press целей до игры семейства Misc
        /// (T111f5d2a3, specs/player/trial-architecture.md:341): имена — ключи целей таблицы,
        /// тела — те же методы узла, что зовут подписки. Регистрации никто не зовёт:
        /// поведение игры не меняется (перевод кнопок — следующие задачи семейств).</summary>
        internal static void RegisterMiscFlowActions(FlowActions actions, IMiscFlowNode node)
        {
            actions.Register(Targets.TutorialOpen, step => node.OpenTutorialFromHeader());
            actions.Register(Targets.TutorialSkip, step => node.FinishTutorial()); // мост: Show(Menu), путь решает действие (TutorialFeature.cs:423)
            actions.Register(Targets.SettingsOpen, step => node.ShowSettingsScreen());
            actions.Register(Targets.SettingsMethodsPage, step => node.ShowSettingsMethodsPage());
            actions.Register(Targets.SettingsHoldPage, step => node.ShowSettingsHoldPage());
            actions.Register(Targets.SettingsHoldStepPrefix, step => node.ApplyHoldStep(Targets.Number(step)));
            actions.Register(Targets.SettingsMethodTogglePrefix, step => node.ToggleSettingsMethod(Targets.AfterColon(step)));
        }

        // Явные реализации узла семейства Misc (T111f5d2a3): переход к методам окна.
        void IMiscFlowNode.OpenTutorialFromHeader() => OpenTutorialFromHeader();
        void IMiscFlowNode.ShowSettingsScreen() => ShowSettingsScreen();
        void IMiscFlowNode.FinishTutorial() => FinishTutorial();
        void IMiscFlowNode.ShowSettingsMethodsPage() => preGame.Show(PreGameScreen.Settings); // вид показывал страницу способов; Show строит страницу удержания (PreGameChrome.Settings.cs:121) — расходится, тело переведёт вид (T111f5d2c)
        void IMiscFlowNode.ShowSettingsHoldPage() => preGame.Show(PreGameScreen.Settings); // равноценно: экран строится на странице удержания (ShowHoldPage вёл туда же, PreGameChrome.Settings.cs:154)
        void IMiscFlowNode.ApplyHoldStep(int steps) => ApplyHoldStep(steps);
        void IMiscFlowNode.ToggleSettingsMethod(string methodState)
        {
            ParseMethodState(methodState, out var method, out var value);
            ApplyMethodToggle(method, value);
        }
    }
}
