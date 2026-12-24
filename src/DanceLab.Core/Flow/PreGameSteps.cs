// T111f4a: имена шагов экранов до игры (specs/player/trial-pregame-states.md, «Шаги экранов»):
// шаг — строка FlowState.Step при Stage.PreGame, в журнале состояние пишется
// PreGame.<Экран>.<Шаг>, экран без шагов пишется как прежде. Массивы имён разложены по
// частям PreGameSteps.<семейство>.cs (как строки семейств разложены по
// PlayerFlow.PreGame.*.cs); этот файл собирает из них поверхность класса.

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Имена шагов экранов до игры (T111f4a): шаг — строка FlowState.Step при Stage.PreGame.
    /// Экраны без шагов (Menu, Styles и остальные) дают пустой список и ложь в Has.
    /// </summary>
    public static partial class PreGameSteps
    {
        /// <summary>Шаги по экранам: 10 экранов с шагами; собирается один раз из массивов
        /// частей. Строки шагов объявляют задачи семейств таблицы (T111f4b и далее).</summary>
        public static readonly IReadOnlyDictionary<PreGameScreen, IReadOnlyList<string>> All;

        /// <summary>Экраны с шагами — ключи All.</summary>
        public static readonly IReadOnlyList<PreGameScreen> Screens;

        private static readonly IReadOnlyList<string> NoSteps = Array.Empty<string>();

        /// <summary>Сборка из массивов частей в статическом конструкторе: он выполняется
        /// после инициализации статических полей всех частей частичного класса.</summary>
        static PreGameSteps()
        {
            All = BuildAll();
            Screens = BuildScreens();
        }

        private static IReadOnlyDictionary<PreGameScreen, IReadOnlyList<string>> BuildAll()
        {
            return new Dictionary<PreGameScreen, IReadOnlyList<string>>
            {
                [PreGameScreen.Camera] = CameraSteps,
                [PreGameScreen.Login] = LoginSteps,
                [PreGameScreen.Profiles] = ProfilesSteps,
                [PreGameScreen.Profile] = ProfileSteps,
                [PreGameScreen.ProfileEdit] = ProfileEditSteps,
                [PreGameScreen.SceneSetup] = SceneSetupSteps,
                [PreGameScreen.SceneCheck] = SceneCheckSteps,
                [PreGameScreen.SceneParams] = SceneParamsSteps,
                [PreGameScreen.Tutorial] = TutorialSteps,
                [PreGameScreen.Settings] = SettingsSteps,
            };
        }

        private static IReadOnlyList<PreGameScreen> BuildScreens()
        {
            var screens = new List<PreGameScreen>();
            foreach (var screen in All.Keys)
            {
                screens.Add(screen);
            }

            return screens;
        }

        /// <summary>Шаги экрана; у экрана без шагов — пустой список.</summary>
        public static IReadOnlyList<string> Of(PreGameScreen screen)
        {
            return All.TryGetValue(screen, out var steps) ? steps : NoSteps;
        }

        /// <summary>Шаг принадлежит экрану: имя названо в Of(экрана). Пустое и чужое имя — ложь.</summary>
        public static bool Has(PreGameScreen screen, string step)
        {
            if (string.IsNullOrEmpty(step))
            {
                return false;
            }

            foreach (var name in Of(screen))
            {
                if (string.Equals(name, step, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Состояние ступени PreGame с шагом step на экране screen.</summary>
        public static FlowState State(PreGameScreen screen, string step)
        {
            return FlowState.PreGame(screen, step);
        }
    }
}
