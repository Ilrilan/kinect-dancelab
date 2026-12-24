// T111f5d2a2: семейство Misc — строки Press до игры: обучение и настройка
// (specs/player/trial-architecture.md, пункт T111f5d2a2; факты facts-t111f5d2-raise.md,
// разделы 1 и 3). Клетка на каждом экране, где кнопка показана; экран после действия
// указан, только если переход один и безусловный, иначе строка-мост: тот же экран,
// путь решает действие. Имя действия равно ключу цели, у строителя — приставка
// с двоеточием (образец: строки ступени Play, PlayerFlow.PlayScreens.cs).

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Misc (обучение и настройка) в виде
    /// «экран → (ключ строки → варианты строк)».</summary>
    public static partial class PlayerFlow
    {
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameMiscRows()
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>();
            void AddRow(FlowState screen, params KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>>[] cells)
            {
                var row = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>(cells.Length);
                foreach (var cell in cells)
                {
                    row.Add(cell.Key, cell.Value);
                }

                rows.Add(screen, row);
            }

            // Главное меню: «Обучение» — после действия экран обучения (один безусловный
            // Show(PreGameScreen.Tutorial): TutorialFeature.OpenTutorial -> StartTutorialStep,
            // TutorialFeature.cs:215; ранний выход OpenTutorial — инвариант режима и ступени,
            // у видимой кнопки они всегда выполнены); «Настройки» — подписка прямо зовёт
            // Show(PreGameScreen.Settings) (MainWindow.Flow.Misc.cs:21).
            AddRow(S(PreGameScreen.Menu),
                PressCell(Targets.TutorialOpen, S(PreGameScreen.Tutorial), Targets.TutorialOpen),
                PressCell(Targets.SettingsOpen, S(PreGameScreen.Settings), Targets.SettingsOpen));

            // Экран обучения: «Пропустить» — мост пути (тот же экран): в FinishTutorial после
            // безусловного Show(PreGameScreen.Menu) (TutorialFeature.cs:423) тот же метод
            // зовёт OpenSceneCheckAfterLogin, и тот при сессии и экране Menu открывает
            // SceneCheck (SceneCheckFeature.cs:362-378): переход не один, путь решает действие.
            AddRow(S(PreGameScreen.Tutorial),
                BridgeCell(Targets.TutorialSkip, PreGameScreen.Tutorial, Targets.TutorialSkip));

            // Экран настроек: «‹» и «›» перестраивают страницу внутри вида без Show
            // (PreGameChrome.Settings.cs:148-158, BandItem 179 и 188); «−»/«+» шага удержания
            // и включатель способа показа не делают (ApplyTuning, ApplyMethodToggle) —
            // все четыре строки мосты (тот же экран).
            AddRow(S(PreGameScreen.Settings),
                PressCell(Targets.SettingsHoldPage, S(PreGameScreen.Settings), Targets.SettingsHoldPage),
                PressCell(Targets.SettingsMethodsPage, S(PreGameScreen.Settings), Targets.SettingsMethodsPage),
                PressCell(Targets.SettingsHoldStepPrefix, S(PreGameScreen.Settings), Targets.SettingsHoldStepPrefix),
                PressCell(Targets.SettingsMethodTogglePrefix, S(PreGameScreen.Settings), Targets.SettingsMethodTogglePrefix));

            return rows;
        }
    }
}
