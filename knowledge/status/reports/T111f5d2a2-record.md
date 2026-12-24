# T111f5d2a2, часть record: имена целей и строки Press семейства Record

Дата: 2026-12-24. Бриф: `C:\work\dancelab\.pm\briefs\task-t111f5d2a2-record.md`.
Копия: `C:/work/dancelab-wt/s46-record`, ветка `s46-record`.

## Ход работы

- Прочитаны бриф, контракт (T111f5d2a2, specs/player/trial-architecture.md:338), факты
  facts-t111f5d2-raise.md (разделы 1 и 3).
- Образцы изучены: Targets.cs (PauseCameraPrefix, PauseCamera, Number, AfterColon),
  PlayerFlow.Screens.cs, PlayerFlow.PlayScreens.cs (PauseAngleCell), PlayerFlowPreGameTests.cs,
  PlayerFlow.PreGame.cs (сборщик, PressCell), PlayerFlow.cs (S, Row, Table), FlowModel.cs.
- Подписки окна MainWindow.Flow.Record.cs: OpenRecord, StartFromCard, StartPreview,
  BackToLibrary, PickCardView, SetViewsCount, PickSecondView идут в фичи
  (RecordCardFeature.cs:311,367,420; PreviewFlow.cs:51; ViewsFeature.cs:736,748,759).
  Внутри фич: OpenRecord безусловно Show(Record); StartFromCard зовёт Show(PreviewOffer)
  под условием PreviewOfferWanted, иначе попытка; BackToLibrary безусловно Show(Menu);
  StartPreview без Show; PickCardView/SetViewsCount/PickSecondView без Show.
- Файлы написаны: Targets.PreGame.Record.cs (61 строка кода), PlayerFlow.PreGame.Record.cs
  (48), новый тест PlayerFlowPreGameRecordRowsTests.cs (144, 6 фактов).
- Сборка DanceLab.Core и DanceLab.Core.Tests: 0 ошибок, 0 предупреждений (в тесте
  EndsWith(char) заменён на строковую перегрузку: целевой фреймворк net48).
- Точечный прогон нового класса: 6 из 6 пройдено, 0 не пройдено.
- Полная проверка копии: bash /c/work/dancelab/.pm/copy_check.sh s46-record a2record.

## Подтверждено

Все 11 событий из списка брифа поднимаются кнопками по разделу 1 фактов (ни одно не только
кивком или голосом; DuoAnswerRequested из фактов голосовой, но в список брифа не входит).
LibraryRequested и SpeedSelected не входят: LibraryRequested поднимается возвратом с карточки
(факты, строка 15), SpeedSelected — ползунок (строка 14).

Таблица целей (15 целей, 16 клеток, 9 экранов):

| Цель | Экран(ы) | Экран после действия |
|---|---|---|
| Record.Dance | Menu | Styles |
| Record.Open: | Records, History | Record |
| Record.Take: | Record | Record |
| Record.Start | Record | мост: Record |
| Record.Camera | Record | Camera |
| Preview.Watch | PreviewOffer | мост: PreviewOffer |
| Preview.Dance | PreviewOffer | мост: PreviewOffer |
| PreviewDone.Dance | PreviewDone | мост: PreviewDone |
| PreviewDone.Library | PreviewDone | Menu |
| Camera.Pick: | Camera | мост: Camera |
| Camera.Second: | Camera | мост: Camera |
| Camera.Views | Camera | Views |
| Camera.Main | Camera | мост: Camera |
| Views.Count: | Views | мост: Views |
| Recommend.Open: | NextUp | Record |

Мосты (8) и почему:

| Цель | Причина моста |
|---|---|
| Record.Start | StartFromCard: Show(PreviewOffer) под условием PreviewOfferWanted, иначе попытка (RecordCardFeature.cs:367-388) |
| Preview.Watch | StartPreview включает режим показа, Show(PreGameScreen.X) нет (PreviewFlow.cs:51) |
| Preview.Dance | лямбда окна: ShowPreGame(false) и StartAttempt (MainWindow.Flow.Record.cs:26) |
| PreviewDone.Dance | та же лямбда окна (MainWindow.Flow.Record.cs:27) |
| Camera.Pick: | PickCardView запоминает ракурс, без Show (ViewsFeature.cs:736) |
| Camera.Second: | PickSecondView, экран ведёт панель сам, без Show (ViewsFeature.cs:759) |
| Camera.Main | BackToCameraMainRow: возврат в основной ряд того же экрана (PreGameChrome.Camera.cs:130, 168-173) |
| Views.Count: | SetViewsCount меняет число ракурсов, без Show (ViewsFeature.cs:748) |

Новых фактов тестов: 6 (класс PlayerFlowPreGameRecordRowsTests, точечный прогон 6/6).
Размеры файлов (строк кода, locfile.cjs): Targets.PreGame.Record.cs 61,
PlayerFlow.PreGame.Record.cs 48, тест 144. PlayerFlow.PreGame.cs не менялся: семейство
влезло в один файл, разбиение по областям не потребовалось.

Итоги проверки копии (build exit 0):
- Core: всего 956 (950 прежних плюс 6 новых), пройдено 951, отказов 3, пропущено 2
  (пропуски прежние: SceneHeightTests.OwnerFixture_Height_ManualAddsExactly13_3CmOverOldWay,
  PointingRayTests.OwnerRecording_PointingRay_SolverConverges);
- Capture: 93, отказов 0; Voice: 22 пройдено и 1 пропущен, как в брифе;
- View: всего 1203, пройдено 1202, отказов 1.

## Неверно или неточно

Ожидание брифа «отказов 0» не сошлось: 4 отказа существующих тестов из-за роста таблицы;
по брифу существующие тесты не правились, привожу имя и причину:

| Тест | Причина |
|---|---|
| DanceLab.Core.Tests.PlayTableTests.Counts_38States_37TableKeys_14StepsPresent (PlayTableTests.cs:62) | ждал 37 строк таблицы, стало 38: у Menu, прежде экрана без строк, появилась строка с «Танцевать» |
| DanceLab.Core.Tests.FlowMachineRowsFindTests.StageB_RealTable_VariantAndGuardCounts (FlowMachineRowsFindTests.cs:215) | ждал 288 вариантов строк, стало 304: плюс 16 клеток Press семейства Record |
| DanceLab.Core.Tests.FlowTests.Counts_And_ColumnsMatchSpec (FlowTests.cs:251) | ждал 37, стало 38: та же строка Menu |
| DanceLab.View.Tests.MainWindowFlowWiringTests.Window_Created_AllGuardsAndRestartFamilyActionsRegistered (MainWindowFlowWiringTests.cs:145) | требует регистрацию в окне каждого действия Press-строк всей таблицы; новые действия ещё не зарегистрированы (первое: PreGame.Records, Press, Record.Open:), регистрация идёт задачами семейств T111f5d2c/d и z |

Замечание не по существу брифа: у строителей с числовым аргументом (CameraPick,
CameraSecond, ViewsCount) проверки на двоеточие и пустоту нет и быть не может, она стоит
в трёх строителях кода записи (RecordOpen, RecordTake, RecommendOpen).

## Пропущено

Нет.
