// T111f5d2a2: семейство Record — строки Press до игры: запись, ракурсы, показ записи
// (specs/player/trial-architecture.md, пункт T111f5d2a2; факты — knowledge/status/reports/
// facts-t111f5d2-raise.md, разделы 1 и 3). Клетка на каждом экране, где кнопка показана
// (колонка «Экран» фактов). Экран после действия указан только при одном безусловном
// переходе (Show в подписке или в методе фичи без условий), остальное — мосты: тот же
// экран, путь решает действие. Имя действия равно ключу цели; у строителя ключ и действие —
// приставка с двоеточием.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Record (запись, ракурсы, показ записи):
    /// 15 целей, 16 клеток на 9 экранах (T111f5d2a2).</summary>
    public static partial class PlayerFlow
    {
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameRecordRows()
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                // Menu: «Танцевать» — безусловный Show(Styles) (PreGameChrome.Menu.cs:45).
                [S(PreGameScreen.Menu)] = RecordPressRow(
                    PressCell(Targets.RecordDance, S(PreGameScreen.Styles), Targets.RecordDance)),

                // Records и History: карточка записи (ПК.Styles.cs:309-327, ПК.Profiles.cs:624-638);
                // OpenRecord безусловно зовёт Show(Record) (RecordCardFeature.cs:324).
                [S(PreGameScreen.Records)] = RecordPressRow(
                    PressCell(Targets.RecordOpenPrefix, S(PreGameScreen.Record), Targets.RecordOpenPrefix)),
                [S(PreGameScreen.History)] = RecordPressRow(
                    PressCell(Targets.RecordOpenPrefix, S(PreGameScreen.Record), Targets.RecordOpenPrefix)),

                // Record: выбор исполнения — тот же OpenRecord (Show(Record)); «Старт» — мост
                // (StartFromCard: предложение показа под условием или попытка,
                // RecordCardFeature.cs:367-388); «Ракурс ›» — безусловный Show(Camera)
                // (PreGameChrome.Card.cs:247-257).
                [S(PreGameScreen.Record)] = RecordPressRow(
                    PressCell(Targets.RecordTakePrefix, S(PreGameScreen.Record), Targets.RecordTakePrefix),
                    PressCell(Targets.RecordStart, S(PreGameScreen.Record), Targets.RecordStart),
                    PressCell(Targets.RecordCamera, S(PreGameScreen.Camera), Targets.RecordCamera)),

                // PreviewOffer: «Посмотреть» — режим показа без Show (PreviewFlow.cs:51), мост;
                // «Сразу танцевать» — попытка из окна (ShowPreGame(false) и StartAttempt), мост.
                [S(PreGameScreen.PreviewOffer)] = RecordPressRow(
                    PressCell(Targets.PreviewWatch, S(PreGameScreen.PreviewOffer), Targets.PreviewWatch),
                    PressCell(Targets.PreviewDance, S(PreGameScreen.PreviewOffer), Targets.PreviewDance)),

                // PreviewDone: «Танцевать» — попытка из окна, мост; «К трекам» — безусловный
                // Show(Menu) (RecordCardFeature.cs:431).
                [S(PreGameScreen.PreviewDone)] = RecordPressRow(
                    PressCell(Targets.PreviewDoneDance, S(PreGameScreen.PreviewDone), Targets.PreviewDoneDance),
                    PressCell(Targets.PreviewDoneLibrary, S(PreGameScreen.Menu), Targets.PreviewDoneLibrary)),

                // Camera: выбор положения и положения второго ракурса — экран ведёт панель сам,
                // без Show, мосты (ViewsFeature.cs:736, 759); «Ракурсы ›» — безусловный
                // Show(Views) (PreGameChrome.Camera.cs:129); «Основной ›» — возврат в основной
                // ряд того же экрана, мост (PreGameChrome.Camera.cs:130, 168-173).
                [S(PreGameScreen.Camera)] = RecordPressRow(
                    PressCell(Targets.CameraPickPrefix, S(PreGameScreen.Camera), Targets.CameraPickPrefix),
                    PressCell(Targets.CameraSecondPrefix, S(PreGameScreen.Camera), Targets.CameraSecondPrefix),
                    PressCell(Targets.CameraViews, S(PreGameScreen.Views), Targets.CameraViews),
                    PressCell(Targets.CameraMain, S(PreGameScreen.Camera), Targets.CameraMain)),

                // Views: «Один ракурс»/«Два ракурса» — число ведёт панель, без Show, мост
                // (ViewsFeature.cs:748).
                [S(PreGameScreen.Views)] = RecordPressRow(
                    PressCell(Targets.ViewsCountPrefix, S(PreGameScreen.Views), Targets.ViewsCountPrefix)),

                // NextUp: строка-карточка рекомендации — тот же OpenRecord (Show(Record)).
                [S(PreGameScreen.NextUp)] = RecordPressRow(
                    PressCell(Targets.RecommendOpenPrefix, S(PreGameScreen.Record), Targets.RecommendOpenPrefix)),
            };
        }

        /// <summary>Строка экрана из клеток Press: ключ каждой клетки строит PressCell.</summary>
        private static IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>> RecordPressRow(
            params KeyValuePair<FlowKey, IReadOnlyList<FlowEdge>>[] cells)
        {
            var row = new Dictionary<FlowKey, IReadOnlyList<FlowEdge>>(cells.Length);
            foreach (var cell in cells)
            {
                row.Add(cell.Key, cell.Value);
            }

            return row;
        }
    }
}
