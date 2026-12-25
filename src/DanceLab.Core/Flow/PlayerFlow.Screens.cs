// T111f2c1: часть таблицы PlayerFlow — строки экранов до игры (specs/player/trial-architecture.md,
// Contract «Ядро: автомат состояний»). Ключ строки — FlowKey: вид команды, для Press — цель.
// Строки Back приведены к кнопке «‹ Назад» шапки (GoBack(), PreGameChrome.cs:4404-4456):
// экраны с безусловным выходом — Show(...) одного экрана, действие HeaderBack; условные
// выходы — мосты LegacyCloseProfiles (закрытие туда, откуда открыт, ProfileReturnScreen),
// LegacyCancelEditor (путь решают editBack и editBackCloses); мосты LegacyCameraRowBack
// сняты T111f4c: строки Back и Cancel «Ракурса» объявлены на его шагах. Строки Confirm
// не менялись с T111f2b2; Cancel «Ракурсов эталона» стал двухвариантным в T111f4.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки экранов до игры (22 экрана; Menu и Camera строк
    /// не имеют: у Camera строки Back и Cancel объявлены на шагах, T111f4c).</summary>
    public static partial class PlayerFlow
    {
        private static readonly IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> ScreensRows =
            new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
        {
            // Мосты (действие начинается с Legacy, цель — то же состояние): путь решает прежний код.
            [S(PreGameScreen.Login)] = Row(
                (CommandKind.Confirm, S(PreGameScreen.Login), "LegacyHeadYes"),
                (CommandKind.Cancel, S(PreGameScreen.Login), "LegacyHeadNo")),
            [S(PreGameScreen.Styles)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.Records)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Styles), "ShowStyles"),
                (CommandKind.Back, S(PreGameScreen.Styles), "HeaderBack")),
            [S(PreGameScreen.Record)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Records), "ShowRecords"),
                (CommandKind.Back, S(PreGameScreen.Records), "HeaderBack")),
            // Camera строк экрана не имеет (T111f4c): мосты LegacyCameraRowBack сняты,
            // строки Back и Cancel объявлены на шагах Camera.Main и Camera.Second
            // (PlayerFlow.PreGame.Record.cs, «Настройки, ряд ракурса»).
            [S(PreGameScreen.Views)] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
            {
                // T111f4 (поправка 25.12.2026): «Отмена» ряд второго ракурса не сбрасывает —
                // ведёт в тот ряд, который был открыт (specs/player/trial-pregame-states.md,
                // «Настройки, ряд ракурса»): ряд открыт — Second, закрыт — Main. Клетка
                // словарём, как клетки строк шагов: Row кладёт один вариант на ключ.
                [new FlowKey(CommandKind.Cancel, null)] = new[]
                {
                    new FlowEdge(PreGameGuards.CameraSecondRowOpen, PreGameSteps.State(PreGameScreen.Camera, "Second"), "ShowCamera"),
                    new FlowEdge(null, PreGameSteps.State(PreGameScreen.Camera, "Main"), "ShowCamera"),
                },
                [new FlowKey(CommandKind.Back, null)] = new[]
                {
                    new FlowEdge(null, PreGameSteps.State(PreGameScreen.Camera, "Main"), "HeaderBack"),
                },
            },
            [S(PreGameScreen.SceneCheck)] = Row(
                (CommandKind.Confirm, S(PreGameScreen.SceneCheck), "LegacyHeadYes"),
                (CommandKind.Cancel, S(PreGameScreen.SceneCheck), "LegacyHeadNo"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.SceneParams)] = Row(
                // T111f4c: мост Confirm (LegacyHeadYes) снят — кивок на «Сцена не настроена»
                // ведёт строкой шага NoScene (PlayerFlow.PreGame.Scene.cs); Cancel и Back
                // остаются в строке экрана, сборщик копирует их в шаги (ExpandStepRows)
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.Scene3d)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.Settings)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.Profiles)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profiles), "LegacyCloseProfiles"),
                (CommandKind.Back, S(PreGameScreen.Profiles), "LegacyCloseProfiles")),
            [S(PreGameScreen.Profile)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profiles), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profiles), "HeaderBack")),
            [S(PreGameScreen.ProfileEdit)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.ProfileEdit), "LegacyCancelEditor"),
                (CommandKind.Back, S(PreGameScreen.ProfileEdit), "LegacyCancelEditor")),
            [S(PreGameScreen.ProfileColours)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.ProfileEdit), "ShowProfileEdit"),
                (CommandKind.Back, S(PreGameScreen.ProfileEdit), "HeaderBack")),
            [S(PreGameScreen.ProfileDelete)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "HeaderBack")),
            [S(PreGameScreen.History)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "HeaderBack")),
            [S(PreGameScreen.NextUp)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "HeaderBack")),
            [S(PreGameScreen.Measures)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "HeaderBack")),
            [S(PreGameScreen.PreviewOffer)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Record), "CardBack"),
                (CommandKind.Back, S(PreGameScreen.Record), "HeaderBack")),
            [S(PreGameScreen.PreviewDone)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Record), "CardBack"),
                (CommandKind.Back, S(PreGameScreen.Record), "HeaderBack")),
            [S(PreGameScreen.Tutorial)] = Row(
                // T111f4f: клетка Cancel (мост LegacyTutorialShake) снята — покачивание ведёт
                // строка шага Shake (PlayerFlow.PreGame.Misc.cs); Back остаётся на всех шагах
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.SceneSetup)] = Row(
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.Stub)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
        };
    }
}
