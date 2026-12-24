// T111f5d2a2: семейство Record — строки Press до игры: запись, ракурсы, показ записи
// (specs/player/trial-architecture.md, пункт T111f5d2a2; факты — knowledge/status/reports/
// facts-t111f5d2-raise.md, разделы 1 и 3). Клетка на каждом экране, где кнопка показана
// (колонка «Экран» фактов). Экран после действия указан при одном безусловном переходе
// (Show в подписке или в методе фичи без условий); у клеток, чей дальнейший экран решает
// действие окна, строка — мост пути (BridgeCell, T111f5d2a4); остальные клетки с тем же
// экраном остаются PressCell — сверка координатора их проверяет. Имя действия равно ключу
// цели; у строителя ключ и действие — приставка с двоеточием.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Record (запись, ракурсы, показ записи):
    /// 20 целей, 21 клетка на 10 экранах (T111f5d2a2, T111f5d2z1).</summary>
    public static partial class PlayerFlow
    {
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameRecordRows()
        {
            return new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                // Menu: «Танцевать» — безусловный Show(Styles) (PreGameChrome.Menu.cs:45).
                [S(PreGameScreen.Menu)] = RecordPressRow(
                    PressCell(Targets.RecordDance, S(PreGameScreen.Styles), Targets.RecordDance)),

                // Styles: полоса стилей — ведёт на «Записи» (T111f5d2z1).
                [S(PreGameScreen.Styles)] = RecordPressRow(
                    PressCell(Targets.RecordGenrePrefix, S(PreGameScreen.Records), Targets.RecordGenrePrefix)),

                // Records: вкладки класса — список записей класса, экран тот же
                // (T111f5d2z1). History: карточка записи (ПК.Styles.cs:309-327,
                // ПК.Profiles.cs:624-638); OpenRecord безусловно зовёт Show(Record)
                // (RecordCardFeature.cs:324).
                [S(PreGameScreen.Records)] = RecordPressRow(
                    PressCell(Targets.RecordClassBasic, S(PreGameScreen.Records), Targets.RecordClassBasic),
                    PressCell(Targets.RecordClassAdvanced, S(PreGameScreen.Records), Targets.RecordClassAdvanced),
                    PressCell(Targets.RecordClassFull, S(PreGameScreen.Records), Targets.RecordClassFull),
                    PressCell(Targets.RecordOpenPrefix, S(PreGameScreen.Record), Targets.RecordOpenPrefix)),
                [S(PreGameScreen.History)] = RecordPressRow(
                    PressCell(Targets.RecordOpenPrefix, S(PreGameScreen.Record), Targets.RecordOpenPrefix)),

                // Record: выбор исполнения — тот же OpenRecord (Show(Record)); «Старт» — мост
                // пути (BridgeCell): StartFromCard ведёт под условием на показ или в попытку
                // (RecordCardFeature.cs:367-388); «Ракурс ›» — безусловный Show(Camera)
                // (PreGameChrome.Card.cs:247-257).
                [S(PreGameScreen.Record)] = RecordPressRow(
                    PressCell(Targets.RecordTakePrefix, S(PreGameScreen.Record), Targets.RecordTakePrefix),
                    BridgeCell(Targets.RecordStart, PreGameScreen.Record, Targets.RecordStart),
                    PressCell(Targets.RecordCamera, S(PreGameScreen.Camera), Targets.RecordCamera)),

                // PreviewOffer: «Посмотреть» начинает показ и скрывает экраны до игры, окно
                // уходит на игровой экран показа (Attempt.BeginPreview, ShowPreGame(false)):
                // мост пути (T111f5d2a5); «Сразу танцевать» — попытка из окна
                // (ShowPreGame(false) и StartAttempt), мост пути.
                [S(PreGameScreen.PreviewOffer)] = RecordPressRow(
                    BridgeCell(Targets.PreviewWatch, PreGameScreen.PreviewOffer, Targets.PreviewWatch),
                    BridgeCell(Targets.PreviewDance, PreGameScreen.PreviewOffer, Targets.PreviewDance)),

                // PreviewDone: «Танцевать» — попытка из окна, мост пути; «К трекам» —
                // безусловный Show(Menu) (RecordCardFeature.cs:431).
                [S(PreGameScreen.PreviewDone)] = RecordPressRow(
                    BridgeCell(Targets.PreviewDoneDance, PreGameScreen.PreviewDone, Targets.PreviewDoneDance),
                    PressCell(Targets.PreviewDoneLibrary, S(PreGameScreen.Menu), Targets.PreviewDoneLibrary)),

                // Camera: выбор положения — PickCardViewAndClose безусловно зовёт Show(Record)
                // (PreGameChrome.Camera.cs, T111f5d2a4), явный экран Record, не мост;
                // положение второго ракурса — экран ведёт панель сам, без Show
                // (ViewsFeature.cs:759); «Ракурсы ›» — безусловный Show(Views)
                // (PreGameChrome.Camera.cs:129); «Основной ›» — возврат в основной
                // ряд того же экрана (PreGameChrome.Camera.cs:130, 168-173).
                [S(PreGameScreen.Camera)] = RecordPressRow(
                    PressCell(Targets.CameraPickPrefix, S(PreGameScreen.Record), Targets.CameraPickPrefix),
                    PressCell(Targets.CameraSecondPrefix, S(PreGameScreen.Camera), Targets.CameraSecondPrefix),
                    PressCell(Targets.CameraViews, S(PreGameScreen.Views), Targets.CameraViews),
                    PressCell(Targets.CameraMain, S(PreGameScreen.Camera), Targets.CameraMain)),

                // Views: «Один ракурс»/«Два ракурса» — число ведёт панель, без Show, мост
                // (ViewsFeature.cs:748); «Второй ›» открывает ряд второго ракурса и ведёт
                // на «Ракурс» (T111f5d2z1).
                [S(PreGameScreen.Views)] = RecordPressRow(
                    PressCell(Targets.ViewsCountPrefix, S(PreGameScreen.Views), Targets.ViewsCountPrefix),
                    PressCell(Targets.CameraSecondRow, S(PreGameScreen.Camera), Targets.CameraSecondRow)),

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
