// T111f5d2a2: семейство Record — строки Press до игры: запись, ракурсы, показ записи
// (specs/player/architecture.md, пункт T111f5d2a2; факты — knowledge/status/reports/
// facts-t111f5d2-raise.md, разделы 1 и 3). Клетка на каждом экране, где кнопка показана
// (колонка «Экран» фактов). Экран после действия указан при одном безусловном переходе
// (Show в подписке или в методе фичи без условий); у клеток, чей дальнейший экран решает
// действие окна, строка ведёт строками с условиями (T111f4h, T111f4k1: клетки-мосты
// сняты); остальные клетки с тем же экраном остаются PressCell — сверка координатора их
// проверяет. Имя действия равно ключу
// цели; у строителя ключ и действие — приставка с двоеточием.
// T111f4c: шаги «Ракурса» (specs/player/pregame-states.md, «Настройки, ряд ракурса»):
// клетки Camera.Second: и Camera.Main целятся в свои шаги (ряд второго открыт / закрыт),
// «Второй ›» экрана Views ведёт на шаг Camera.Second; строки Back и Cancel шагов
// Camera.Main и Camera.Second объявлены ниже (StepCell + AddStepRow), клетки Cancel и Back
// строки экрана Camera сняты (PlayerFlow.Screens.cs).
// T111f4h: «Старт» карточки, «Посмотреть», «Сразу танцевать» и «Танцевать» после показа
// ведут строками с условиями (specs/player/pregame-states.md, «Записи и показ
// (старт попытки)»); клетки-мосты сняты. Имена действий строк не равны целям кнопок:
// у «Танцевать» меню действие Record.OpenStyles («Record.Dance» отдано строкам попытки),
// у «Посмотреть» — Record.Watch, у предложения показа «Старта» — Record.OfferPreview.
// T111f11a: голосовые команды карточки записи и «Записей» идут строками таблицы
// (specs/player/commands-change.md): «связка N» (Record.OpenType:), ступени скорости,
// «ракурс N» (Camera:) и «два/один ракурс» (PauseViewsCount:) карточки.

namespace DanceLab.Core.Flow
{
    using System.Collections.Generic;

    /// <summary>Часть таблицы: строки Press семейства Record (запись, ракурсы, показ записи)
    /// и строки шагов «Ракурса» (T111f5d2a2, T111f5d2z1, T111f4c, T111f11a).</summary>
    public static partial class PlayerFlow
    {
        internal static IReadOnlyDictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>> PreGameRecordRows()
        {
            var rows = new Dictionary<FlowState, IReadOnlyDictionary<FlowKey, IReadOnlyList<FlowEdge>>>
            {
                // Menu: «Танцевать» — безусловный Show(Styles) (PreGameChrome.Menu.cs:45);
                // T111f4h: имя действия Record.OpenStyles, не цель кнопки.
                [S(PreGameScreen.Menu)] = RecordPressRow(
                    PressCell(Targets.RecordDance, S(PreGameScreen.Styles), Targets.RecordOpenStyles)),

                // Styles: полоса стилей — ведёт на «Записи» (T111f5d2z1).
                [S(PreGameScreen.Styles)] = RecordPressRow(
                    PressCell(Targets.RecordGenrePrefix, S(PreGameScreen.Records), Targets.RecordGenrePrefix)),

                // Records: вкладки класса — список записей класса, экран тот же
                // (T111f5d2z1). History: карточка записи (ПК.Styles.cs:309-327,
                // ПК.Profiles.cs:624-638); OpenRecord безусловно зовёт Show(Record)
                // (RecordCardFeature.cs:324). T111f11a: голосовая «связка N»
                // (Record.OpenType:) — клетка-выбор: вкладка класса с исполнением связки
                // ведёт на «Запись», без условия остаётся на «Записях».
                [S(PreGameScreen.Records)] = RecordPressRow(
                    PressCell(Targets.RecordClassBasic, S(PreGameScreen.Records), Targets.RecordClassBasic),
                    PressCell(Targets.RecordClassAdvanced, S(PreGameScreen.Records), Targets.RecordClassAdvanced),
                    PressCell(Targets.RecordClassFull, S(PreGameScreen.Records), Targets.RecordClassFull),
                    PressCell(Targets.RecordOpenPrefix, S(PreGameScreen.Record), Targets.RecordOpenPrefix),
                    StepCell(CommandKind.Press, Targets.RecordOpenTypePrefix,
                        (PreGameGuards.RecordTypeAvailable, S(PreGameScreen.Record), Targets.RecordOpenTypePrefix),
                        (null, S(PreGameScreen.Records), Targets.RecordOpenTypePrefix))),
                [S(PreGameScreen.History)] = RecordPressRow(
                    PressCell(Targets.RecordOpenPrefix, S(PreGameScreen.Record), Targets.RecordOpenPrefix)),

                // Record: выбор исполнения — тот же OpenRecord (Show(Record)); «Старт» —
                // строки с условиями (T111f4h): предложение показа, ожидание начальной позы
                // (GateWanted ступени Play) и отсчёт; T111f11a: голосовые команды карточки
                // записи идут строками таблицы (specs/player/commands-change.md): старт
                // попытки, ступени скорости, «ракурс N» (Camera:) и «два/один ракурс»
                // (PauseViewsCount:); попытку из окна начинает StartAttempt,
                // он же пишет шаг до тела, тот же, что цель строки; «Ракурс ›» — Show(Camera)
                // (PreGameChrome.Card.cs:247-257) строкой с условиями ряда второго (T111f4):
                // ряд открыт ведёт на шаг Camera.Second, без условия на Camera.Main; тело
                // действия ряд не сбрасывает, ряд остаётся данным вида.
                [S(PreGameScreen.Record)] = RecordPressRow(
                    PressCell(Targets.RecordTakePrefix, S(PreGameScreen.Record), Targets.RecordTakePrefix),
                    StepCell(CommandKind.Start, null,
                        (PreGameGuards.PreviewOfferWanted, S(PreGameScreen.PreviewOffer), Targets.RecordOfferPreview),
                        (PlayGuards.GateWanted, PlaySteps.State(PlaySteps.WaitStartPose), Targets.RecordStart),
                        (null, PlaySteps.State(PlaySteps.Countdown), Targets.RecordStart)),
                    PressCell(Targets.SpeedDown, S(PreGameScreen.Record), Targets.SpeedDown),
                    PressCell(Targets.SpeedUp, S(PreGameScreen.Record), Targets.SpeedUp),
                    PressCell(Targets.SpeedNormal, S(PreGameScreen.Record), Targets.SpeedNormal),
                    PressCell(Targets.SpeedPrefix, S(PreGameScreen.Record), Targets.SpeedPrefix),
                    PressCell(Targets.CameraPrefix, S(PreGameScreen.Record), Targets.RecordViewAngle),
                    PressCell(Targets.PauseViewsCountPrefix, S(PreGameScreen.Record), Targets.RecordViewsCount),
                    StepCell(CommandKind.Press, Targets.RecordStart,
                        (PreGameGuards.PreviewOfferWanted, S(PreGameScreen.PreviewOffer), Targets.RecordOfferPreview),
                        (PlayGuards.GateWanted, PlaySteps.State(PlaySteps.WaitStartPose), Targets.RecordStart),
                        (null, PlaySteps.State(PlaySteps.Countdown), Targets.RecordStart)),
                    StepCell(CommandKind.Press, Targets.RecordCamera,
                        (PreGameGuards.CameraSecondRowOpen, PreGameSteps.State(PreGameScreen.Camera, "Second"), Targets.RecordCamera),
                        (null, PreGameSteps.State(PreGameScreen.Camera, "Main"), Targets.RecordCamera))),

                // PreviewOffer: «Посмотреть» начинает показ и скрывает экраны до игры, окно
                // уходит на игровой экран показа (Attempt.BeginPreview, ShowPreGame(false)):
                // строка без условия ведёт на Play.Preview (T111f4h); «Сразу танцевать» —
                // попытка из окна (ShowPreGame(false) и StartAttempt) строками с условиями:
                // ожидание начальной позы (GateWanted) или отсчёт.
                [S(PreGameScreen.PreviewOffer)] = RecordPressRow(
                    PressCell(Targets.PreviewWatch, PlaySteps.State(PlaySteps.Preview), Targets.RecordWatch),
                    StepCell(CommandKind.Press, Targets.PreviewDance,
                        (PlayGuards.GateWanted, PlaySteps.State(PlaySteps.WaitStartPose), Targets.RecordDance),
                        (null, PlaySteps.State(PlaySteps.Countdown), Targets.RecordDance))),

                // PreviewDone: «Танцевать» — попытка из окна строками с условиями
                // (T111f4h): ожидание начальной позы (GateWanted) или отсчёт; «К трекам» —
                // безусловный Show(Menu) (RecordCardFeature.cs:431); голосовое «к трекам»
                // (ToTracks без цели, VoiceInput.cs:101) ведёт в меню тем же действием,
                // что кнопка (T112z-r1, specs/player/pregame-states.md, «Записи и показ»).
                [S(PreGameScreen.PreviewDone)] = RecordPressRow(
                    StepCell(CommandKind.Press, Targets.PreviewDoneDance,
                        (PlayGuards.GateWanted, PlaySteps.State(PlaySteps.WaitStartPose), Targets.RecordDance),
                        (null, PlaySteps.State(PlaySteps.Countdown), Targets.RecordDance)),
                    PressCell(Targets.PreviewDoneLibrary, S(PreGameScreen.Menu), Targets.PreviewDoneLibrary),
                    StepCell(CommandKind.ToTracks, null,
                        (null, S(PreGameScreen.Menu), Targets.PreviewDoneLibrary))),

                // Camera: выбор положения — PickCardViewAndClose безусловно зовёт Show(Record)
                // (PreGameChrome.Camera.cs, T111f5d2a4), явный экран Record, не мост; клетка
                // действует на обоих шагах (строка экрана, T111f4c); положение второго
                // ракурса — экран ведёт панель сам, без Show (ViewsFeature.cs:759), ряд
                // остаётся открытым, цель — шаг ряда второго; «Ракурсы ›» — безусловный
                // Show(Views) (PreGameChrome.Camera.cs:129), ряд второго её не показывает;
                // «Основной ›» — возврат в основной ряд того же экрана
                // (PreGameChrome.Camera.cs:130, 168-173), цель — шаг основного ряда
                // (T111f4c: строка «Press Camera.MainRow» шага не заводится, команду ведёт
                // клетка строки экрана).
                [S(PreGameScreen.Camera)] = RecordPressRow(
                    PressCell(Targets.CameraPickPrefix, S(PreGameScreen.Record), Targets.CameraPickPrefix),
                    PressCell(Targets.CameraSecondPrefix, PreGameSteps.State(PreGameScreen.Camera, "Second"), Targets.CameraSecondPrefix),
                    PressCell(Targets.CameraViews, S(PreGameScreen.Views), Targets.CameraViews),
                    PressCell(Targets.CameraMain, PreGameSteps.State(PreGameScreen.Camera, "Main"), Targets.CameraMain)),

                // Views: «Один ракурс»/«Два ракурса» — число ведёт панель, без Show, мост
                // (ViewsFeature.cs:748); «Второй ›» открывает ряд второго ракурса и ведёт
                // на шаг Camera.Second (T111f5d2z1, T111f4c).
                [S(PreGameScreen.Views)] = RecordPressRow(
                    PressCell(Targets.ViewsCountPrefix, S(PreGameScreen.Views), Targets.ViewsCountPrefix),
                    PressCell(Targets.CameraSecondRow, PreGameSteps.State(PreGameScreen.Camera, "Second"), Targets.CameraSecondRow)),

                // NextUp: строка-карточка рекомендации — тот же OpenRecord (Show(Record)).
                [S(PreGameScreen.NextUp)] = RecordPressRow(
                    PressCell(Targets.RecommendOpenPrefix, S(PreGameScreen.Record), Targets.RecommendOpenPrefix)),
            };

            // Строки шагов «Ракурса» (T111f4c, specs/player/pregame-states.md,
            // «Настройки, ряд ракурса»): Back («‹ Назад» шапки) и Cancel («Нет» шапки и
            // покачивание) из ряда второго ракурса ведут в основной ряд, из основного —
            // на карточку записи; действие одно, путь различает тело по step.To
            // (MainWindow.Flow.Record.cs, Camera.RowBack).
            var cameraMain = PreGameSteps.State(PreGameScreen.Camera, "Main");
            var cameraSecond = PreGameSteps.State(PreGameScreen.Camera, "Second");
            AddStepRow(rows, cameraMain,
                StepCell(CommandKind.Cancel, null, (null, S(PreGameScreen.Record), Targets.CameraRowBack)),
                StepCell(CommandKind.Back, null, (null, S(PreGameScreen.Record), Targets.CameraRowBack)));
            AddStepRow(rows, cameraSecond,
                StepCell(CommandKind.Cancel, null, (null, cameraMain, Targets.CameraRowBack)),
                StepCell(CommandKind.Back, null, (null, cameraMain, Targets.CameraRowBack)));
            return rows;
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
