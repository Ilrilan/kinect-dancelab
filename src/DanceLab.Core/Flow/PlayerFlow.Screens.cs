// T111f2c1: часть таблицы PlayerFlow — строки экранов до игры (specs/player/architecture.md,
// Contract «Ядро: автомат состояний»). Ключ строки — FlowKey: вид команды, для Press — цель.
// Строки Back приведены к кнопке «‹ Назад» шапки (GoBack(), PreGameChrome.cs:4404-4456):
// экраны с безусловным выходом — Show(...) одного экрана, действие HeaderBack; условные
// выходы — строки Cancel и Back шагов: «Профили» ведут строки шагов (закрытие туда,
// откуда открыт, ProfileReturnScreen), «Изменить» — строки шагов (путь решают editBack
// и editBackCloses), «Ракурс» — строки его шагов (T111f4c, T111f4k3a: регистрации
// мостов Legacy сняты). Строки Confirm не менялись с T111f2b2; Cancel «Ракурсов
// эталона» стал двухвариантным в T111f4.
// T111f11a: листание экранов до игры (specs/player/commands-change.md) — клетки PageNext
// и PagePrev (действие PreGamePage) в строках Styles, Records, History, NextUp; у Camera
// и Profiles заведены строки экрана из клеток листания, их строки Back и Cancel объявлены
// на шагах (T111f4c).

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки экранов до игры (Login, Menu и ProfileEdit строк экрана
    /// не имеют; Camera и Profiles имеют строку экрана из клеток листания, T111f11a, их строки
    /// Back и Cancel объявлены на шагах, T111f4c).</summary>
    public static partial class PlayerFlow
    {
        private static readonly IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> ScreensRows =
            new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
        {
            // Строка экрана Login снята (T111f4k2): мосты LegacyHeadYes и LegacyHeadNo
            // удалены, кивок и покачивание на входе ведут строки шагов Counting и Question
            // (PlayerFlow.PreGame.Login.cs, условие DuoConfirmOffer)
            [S(PreGameScreen.Styles)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack"),
                (CommandKind.PageNext, S(PreGameScreen.Styles), Targets.PreGamePage), // T111f11a: листание
                (CommandKind.PagePrev, S(PreGameScreen.Styles), Targets.PreGamePage)),
            [S(PreGameScreen.Records)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Styles), "ShowStyles"),
                (CommandKind.Back, S(PreGameScreen.Styles), "HeaderBack"),
                (CommandKind.PageNext, S(PreGameScreen.Records), Targets.PreGamePage), // T111f11a: листание
                (CommandKind.PagePrev, S(PreGameScreen.Records), Targets.PreGamePage)),
            [S(PreGameScreen.Record)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Records), "ShowRecords"),
                (CommandKind.Back, S(PreGameScreen.Records), "HeaderBack")),
            // Camera: строка экрана из клеток листания (T111f11a); строки Back и Cancel
            // объявлены на шагах Camera.Main и Camera.Second
            // (PlayerFlow.PreGame.Record.cs, «Настройки, ряд ракурса»); строку экрана
            // Camera семейства Record сборщик вливает сюда без повтора ключей.
            [S(PreGameScreen.Camera)] = Row(
                (CommandKind.PageNext, S(PreGameScreen.Camera), Targets.PreGamePage),
                (CommandKind.PagePrev, S(PreGameScreen.Camera), Targets.PreGamePage)),
            [S(PreGameScreen.Views)] = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>
            {
                // T111f4 (поправка 25.12.2026): «Отмена» ряд второго ракурса не сбрасывает —
                // ведёт в тот ряд, который был открыт (specs/player/pregame-states.md,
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
                // T111f4 (часть e): кивок и покачивание ведут строки шагов быстрой проверки
                // (PlayerFlow.PreGame.Scene.cs); «Позже» ушла на строку экрана
                // Press-клеткой (там же); Back остаётся на всех шагах
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.SceneParams)] = Row(
                // T111f4c: кивок на «Сцена не настроена» ведёт строкой шага NoScene
                // (PlayerFlow.PreGame.Scene.cs); Cancel и Back остаются в строке экрана,
                // сборщик копирует их в шаги (ExpandStepRows)
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.Scene3d)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.Settings)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            // Profiles: строка экрана из клеток листания (T111f11a); Cancel и Back
            // «Профилей» ведут строки шагов (закрытие туда, откуда открыт).
            [S(PreGameScreen.Profiles)] = Row(
                (CommandKind.PageNext, S(PreGameScreen.Profiles), Targets.PreGamePage),
                (CommandKind.PagePrev, S(PreGameScreen.Profiles), Targets.PreGamePage)),
            [S(PreGameScreen.Profile)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profiles), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profiles), "HeaderBack")),
            // ProfileEdit строку экрана не имеет (T111f4): Cancel и Back «Изменить»
            // объявлены на его шагах (PlayerFlow.PreGame.Profiles.cs)
            [S(PreGameScreen.ProfileColours)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.ProfileEdit), "ShowProfileEdit"),
                (CommandKind.Back, S(PreGameScreen.ProfileEdit), "HeaderBack")),
            [S(PreGameScreen.ProfileDelete)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "HeaderBack")),
            [S(PreGameScreen.History)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "HeaderBack"),
                (CommandKind.PageNext, S(PreGameScreen.History), Targets.PreGamePage), // T111f11a: листание
                (CommandKind.PagePrev, S(PreGameScreen.History), Targets.PreGamePage)),
            [S(PreGameScreen.NextUp)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Profile), "ProfileBack"),
                (CommandKind.Back, S(PreGameScreen.Profile), "HeaderBack"),
                (CommandKind.PageNext, S(PreGameScreen.NextUp), Targets.PreGamePage), // T111f11a: листание
                (CommandKind.PagePrev, S(PreGameScreen.NextUp), Targets.PreGamePage)),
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
                // T111f4f: клетка Cancel снята — покачивание ведёт строка шага Shake
                // (PlayerFlow.PreGame.Misc.cs); Back остаётся на всех шагах
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.SceneSetup)] = Row(
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
            [S(PreGameScreen.Stub)] = Row(
                (CommandKind.Cancel, S(PreGameScreen.Menu), "ShowMenu"),
                (CommandKind.Back, S(PreGameScreen.Menu), "HeaderBack")),
        };
    }
}
