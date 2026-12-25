// MainWindow.Flow.Misc.cs — окно: подписки на события вида семейства Misc (T111f5d2,
// specs/player/trial-architecture.md): обучение (TutorialFeature) и настройки
// (SettingsFeature); «Настройки» главного меню по экрану кнопки. Строки подписок
// перенесены из MainWindow.cs слово в слово; порядок подписок прежний: вызовы методов
// стоят в MainWindow.cs на местах первых строк блока. T111f5d2a3: те же тела зовут
// регистрации действий таблицы (RegisterMiscFlowActions). T111f5d2h: подписки
// SettingsHoldStepRequested и SettingsMethodToggled сняты, кнопки экрана настроек подают
// команды; тела страниц способов и удержания зовут методы вида. T111f5d2m: подписки
// TutorialRequested и SettingsRequested сняты — единственные подъёмы были на кнопках
// главного меню, те подают команды таблицы; объявления событий сняты вместе с последними
// подъёмами (читателей не осталось), тела действий остались для регистраций. T111f5d2e:
// подписка TutorialSkipRequested снята: единственный подъём был на кнопке «Пропустить»,
// она объявляет команду Tutorial.Skip; действие то же (FinishTutorial).
using System;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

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
        bool TutorialDue();
        bool SceneCheckNoScreen();
        bool SceneCheckWanted();
        void StartTutorialStep(string step);
    }

    internal sealed partial class MainWindow : IMiscFlowNode
    {
        internal void SubscribeMiscTutorialFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // подписка TutorialRequested снята (T111f5d2m): единственный подъём был на кнопке
            // «Обучение» главного меню, та подаёт команду таблицы
            // подписка TutorialSkipRequested снята (T111f5d2e): единственный подъём был на
            // кнопке «Пропустить», она подаёт команду Tutorial.Skip (реестр ниже)
            preGame.TutorialSpeakerToggled += ToggleTutorialSpeaker; // кнопка звука (S81, T78)
            // Условия следующего включённого шага плана (T111f4f, часть b, правило связки):
            // события шага ведут строками шагов обучения, строка выбирает следующий включённый
            // шаг условием на фиче; без новых членов IMiscFlowNode
            guards.Register(PreGameGuards.TutorialNextNod, step => tutorial.NextPlannedTutorialStep() == TutorialStep.Nod);
            guards.Register(PreGameGuards.TutorialNextSideArm, step => tutorial.NextPlannedTutorialStep() == TutorialStep.SideArm);
            guards.Register(PreGameGuards.TutorialNextFoot, step => tutorial.NextPlannedTutorialStep() == TutorialStep.Foot);
            guards.Register(PreGameGuards.TutorialNextHold, step => tutorial.NextPlannedTutorialStep() == TutorialStep.Hold);
            // читатель шага экрана обучения (T111f4f): линза берёт шаг из фичи — семь значений
            // TutorialStep по имени равны семи шагам экрана (PreGameSteps.TutorialSteps)
            stepReaders.Register(PreGameScreen.Tutorial, () => tutorialStep.ToString());
        }

        internal void SubscribeMiscSettingsFlow() // internal: WindowCommandInput (T111f8mw2)
        {
            // подписка SettingsRequested снята (T111f5d2m): единственный подъём был на кнопке
            // «Настройки» главного меню, та подаёт команду таблицы; вызовы регистраций
            // (RegisterMiscFlowActions) остались, тела действий живут в методах ниже;
            // SettingsHoldStepRequested и SettingsMethodToggled сняты раньше (T111f5d2h):
            // единственные подъёмы были на кнопках «−»/«+» и включателях, те подают команды таблицы
            // читатель шага экрана (T111f4c): линза берёт страницу настроек из вида —
            // SettingsPage даёт 1 на странице удержания и 2 на странице способов
            stepReaders.Register(PreGameScreen.Settings, () => preGame.SettingsPage == 2 ? "Methods" : "Hold");
        }

        /// <summary>Тело подписки SettingsRequested (T111f5d2a3).</summary>
        private void ShowSettingsScreen()
        {
            preGame.Show(PreGameScreen.Settings);
        }

        /// <summary>Тело подписки SettingsHoldStepRequested (T111f5d2a3).</summary>
        private void ApplyHoldStep(int steps)
        {
            ApplyTuning(settingsState.Tuning.StepHold(steps));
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

        /// <summary>Условия строк шагов семейства Misc до игры (T111f4f) регистрируются здесь:
        /// условия цели «Вход» общие для нескольких семейств, имена — PreGameGuards.Misc.cs;
        /// регистрирует их только это семейство, один раз. Поправка T111f4f: TutorialDue
        /// снято с таблицы (у фичи остался метод TutorialDue, S80).</summary>
        internal static void RegisterMiscFlowGuards(FlowGuards guards, IMiscFlowNode node)
        {
            guards.Register(PreGameGuards.SceneCheckNoScreen, step => node.SceneCheckNoScreen());
            guards.Register(PreGameGuards.SceneCheckWanted, step => node.SceneCheckWanted());
        }

        /// <summary>Регистрации действий строк Press целей до игры семейства Misc
        /// (T111f5d2a3, specs/player/trial-architecture.md:341): имена — ключи целей таблицы,
        /// тела — методы вида; у мостов путь решает действие.</summary>
        internal static void RegisterMiscFlowActions(FlowActions actions, IMiscFlowNode node)
        {
            actions.Register(Targets.TutorialOpen, step => node.OpenTutorialFromHeader());
            // T111f4f: «Пропустить» и покачивание шага Shake ведут строками шагов обучения
            actions.Register(Targets.TutorialStep, step => node.StartTutorialStep(step.To.Step)); // Shake -> Stop: тот же переход, что NextTutorialStep с шага Shake
            actions.Register(Targets.TutorialFinish, step => node.FinishTutorial()); // «Пропустить»: Show(Menu), путь решает действие (TutorialFeature.cs:423)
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
        bool IMiscFlowNode.TutorialDue() => TutorialDue();
        // Условия сцены читаются до действия строки, экран ещё прежний, требования меню нет
        // (поправка T111f4f: вариант TutorialDue у «Пропустить» и StopPoseFired снят)
        bool IMiscFlowNode.SceneCheckNoScreen() => session != null && scene.Screen == null;
        bool IMiscFlowNode.SceneCheckWanted() => session != null && scene.Screen != null;
        void IMiscFlowNode.StartTutorialStep(string step) => tutorial.StartTutorialStep((TutorialStep)Enum.Parse(typeof(TutorialStep), step));
        void IMiscFlowNode.ShowSettingsMethodsPage() => preGame.ShowMethodsPage(); // страница способов внутри экрана, без Show (T111f5d2h)
        void IMiscFlowNode.ShowSettingsHoldPage() => preGame.ShowHoldPage(); // страница удержания внутри экрана, без Show (T111f5d2h)
        void IMiscFlowNode.ApplyHoldStep(int steps) => ApplyHoldStep(steps);
        void IMiscFlowNode.ToggleSettingsMethod(string methodState)
        {
            ParseMethodState(methodState, out var method, out var value);
            ApplyMethodToggle(method, value);
        }
    }
}
