# Второй контур, партия 79d

Проверка по брифу crit-79d. Копия C:/work/dancelab-wt/c79d, HEAD c79d = 17aa083, дерево чистое.
Особенность топологии: коммиты mw (aa6c120) и pg (ec00650) лежат на отдельной ветке
(29720f1 -> aa6c120 -> ec00650) и в HEAD копии не влиты, рабочее дерево их не содержит
(git log --oneline -13 не показывает их; git status чистый). Поэтому для пунктов 10-11,
кроме прогона по рецепту брифа (рабочее дерево), выполнен контрольный прогон против дерева
самого коммита; он и является решающим свидетельством переноса.

## Пункты 1-9: разборки sl15-sl23 (а перенос слово в слово, б поверхность, в размеры, г имена типов, д тесты)

1: sl15 AttemptFeature (bcc579f): а подтверждено; б подтверждено; в подтверждено; г подтверждено; д подтверждено.
   а: split_check missing 18 (8 комментариев), 10 кодовых строк, все механические (см. классификацию ниже).
   б: имена и сигнатуры прежние; 19 пар строк отличаются только стрелками-пересылками (известные пересылки);
      поле ghostLen стало свойством с тем же именем (дифф поверхности sb_sl15).
   в: новые файлы 52-82 строк кода (лимит 200); исходник 591, перечень остатка в отчёте,
      раздел "Итог ведущего": около 200 строк однострочных пересылок и явных реализаций интерфейсов.
   г: FinalOverlay, PauseScreensOps, UserBodyDisplay, VideoFrameStep: grep по tools/src/tests даёт 1 вхождение каждый.
   д: 4 файла, фактов 5/8/6/6, сумма 25; отчёт: 25 новых фактов, View 1787 -> 1812.

2: sl16 GameChrome (1b99104): а подтверждено; б подтверждено; в подтверждено; г подтверждено; д подтверждено.
   а: missing 107, после split_check2 (12 префиксов) осталось 46 кодовых, все механические (ниже).
   б: 7 членов поверхности переписаны в пересылки с теми же именами и сигнатурами
      (StartGateRoot => startGate.Root и др., дифф sb_sl16).
   в: новые файлы 75-116; исходник 489; отчёт: "GameChrome.cs остался 489 строк кода (>200). Ответ на необходимо ли..."
   г: FinalBand, FinalCard, PauseMenuBand, StartGate: по 1 вхождению.
   д: 4 файла, фактов 5/4/5/5, сумма 19; отчёт: 19 фактов, View 1787 -> 1806.

3: sl17 GameShots (308e23d): а подтверждено; б подтверждено; в подтверждено; г подтверждено; д подтверждено.
   а: missing 26 (2 комментария), 24 кодовых: вызовы получили квалификаторы новых классов, объявления
      стали internal static, MinSceneOpaquePx и BuildTourRow получили параметры вместо полей; тела слово в слово
      (сравнены old_sl17.cs:595-640 и TourTsvRow.cs:25-62; old_sl17.cs:710-727 и TourSheetWriter.cs:22-45).
   б: строк public/internal с отступом 8 у исходного типа нет ни до, ни после (0 = 0).
   в: новые файлы 24-94; исходник 416; отчёт перечисляет остаток ("остаются ApplyGestureShot, ...").
   г: CanonicalSourceReader, TourBitmapChecks, TourSheetWriter, TourTsvRow: по 1.
   д: 4 файла, фактов 5/8/4/5, сумма 22; отчёт: 1787 -> 1809 (+22, ровно число новых фактов).

4: sl18 SceneSetupFeature (a94eed5): а подтверждено; б подтверждено; в подтверждено; г подтверждено; д подтверждено.
   а: missing 105, после split_check2 осталось 20, все механические: поля хода стали свойствами roundState
      (SceneSetupRoundState.cs:18,21,25,29), часы и константы через host (host.SceneSetupClock и др.).
   б: 15 членов исходника стали однострочными пересылками с теми же именами и сигнатурами (дифф sb_sl18).
   в: новые файлы 36-105; исходник 309; отчёт: "Исходный файл остался 309 строк кода... Остаток перечислен ниже".
   г: SceneSetupPlaceStep, SceneSetupPointsStep, SceneSetupRoundState, SceneSetupRoundSteps: по 1.
   д: 4 файла, фактов 4/4/6/8, сумма 22; отчёт: 1787 -> 1809, +22.

5: sl19 TutorialFeature (38adc9a): а подтверждено; б подтверждено; в подтверждено; г подтверждено; д подтверждено.
   а: missing 35, осталось 18, все механические: пересылки TutorialDt/StepMethodsMask/NextPlannedTutorialStep/
      TutorialUserFrame (TutorialFeature.cs:181,231,257,274), план и шаг в параметры (TutorialStepPlan.cs:37-52),
      кнопка и источник в параметры Counts (TutorialActivationRule.cs:19-35), демо-кадр в параметр
      (TutorialUserFrameSource.cs:25-27), tutorialT -> tutorialTicker.T, tuning -> host.Tuning.
   б: 3 члена стали пересылками, имена и сигнатуры прежние.
   в: новые файлы 25-91; исходник 198, в пределах лимита.
   г: TutorialActivationRule, TutorialStepPlan, TutorialStepTicker, TutorialUserFrameSource: по 1.
   д: 4 файла, фактов 6/7/5/4, сумма 22; отчёт: 1787 -> 1809, рост 22.

6: sl20 SceneCheckFeature (07618e6): а подтверждено; б подтверждено; в подтверждено; г подтверждено; д подтверждено.
   а: missing 28, осталось 20, все механические: ритуал -> SceneRitualCalibration.Apply с параметрами
      (SceneRitualCalibration.cs:18-47; пересылочные свойства SceneCheckFeature.cs:53,54), выбор параметров сцены ->
      SceneParamsCalc.Apply с параметрами и делегатом write (SceneParamsCalc.cs:35-67), метрика точки ->
      SceneCheckAimError.Residual/Mean с параметрами (SceneCheckAimError.cs:18-44), DemoSceneParams => SceneParamsCalc.Demo().
   б: 1 член (DemoSceneParams) стал пересылкой, сигнатура прежняя.
   в: новые файлы 12-48; исходник 272; отчёт: "| Остаток в исходном файле | состояние и шаг проверки | поля (155-212)...".
   г: ISceneCheckActions, ISceneCheckHost, ISceneCheckView, SceneCheckAimError, SceneParamsCalc, SceneRitualCalibration: по 1.
   д: 3 файла, фактов 4/5/4, сумма 13; отчёт: 1787 -> 1800, рост 13.

7: sl21 PreGameChrome.Profiles (3338c7a): а подтверждено; б подтверждено; в подтверждено; г подтверждено; д не подтвердил.
   а: missing 28, осталось 27: вызовы helper получили квалификаторы ProfileTexts./HistoryTexts./MeasureRows./
      PlayerCardFactory. (Profiles.cs:324,357,376,428,480,570,583-588,592,691), RecommendRowText получила параметр
      танца вместо закрытого FindDanceRef (HistoryTexts.cs:47; Profiles.cs:480), объявления стали internal static.
   б: поверхность 30 членов совпала множеством (diff пустой).
   в: новые файлы 30-61; исходник 720; отчёт: таблица "| Остаток | Члены (строки) | Предлагаемый тип |",
      "остаток разбивается на следующие шаги цепочки".
   г: HistoryTexts, MeasureRows, PlayerCardFactory, ProfileTexts: по 1.
   д: НЕ ПОДТВЕРДИЛ по границе 3-8: MeasureRowsTests.cs содержит 2 атрибута [Fact] (строки 13, 30), ниже границы;
      дельта при этом сходится: 4 файла, 7/2/4/4 факта, сумма 17; отчёт: 1787 -> 1804, +17.

8: sl22 PreGameChrome.SceneParams (8e5f8ec): а подтверждено; б подтверждено; в подтверждено; г подтверждено; д подтверждено.
   а: missing 26, осталось 14, все механические: литералы кнопок переехали в SceneParamsBandItems.Build
      (BandItems.cs:32-36,48-49; SceneParams.cs:218), зажим высоты в SceneParamStepMath.NextSensorHeight
      (StepMath.cs:44; SceneParams.cs:255,256), подбор шрифта в SceneParamsFontFit с параметрами и делегатом
      applyFonts (FontFit.cs:20-29,35-58; SceneParams.cs:451,466,467), chosen -> selected (SceneParams.cs:292).
   б: поверхность 19 членов совпала множеством (diff пустой).
   в: новые файлы 35-99; исходник 338; отчёт: "остаток 338 строк описан в отчёте для следующих шагов" + таблица частей.
   г: SceneParamRowTexts, SceneParamStepMath, SceneParamsBandItems, SceneParamsFontFit: по 1.
   д: 4 файла, фактов 5/4/4/4, сумма 17; отчёт: 1787 -> 1804, дельта 17.

   б: НЕ ПОДТВЕРДИЛ по букве правила: из internal-поверхности исходного типа удалено поле gameCatalog
      (строка internal List<RecordEntry>? gameCatalog); остальные 10 членов с прежними именами и сигнатурами.
      Внешних обращений к gameCatalog нет (grep tools/src/tests вне RecordCard-файлов: 0), поведение не меняется.
   в: новые файлы 31-94; исходник 141, в пределах лимита.
   г: 8 новых типов (6 интерфейсов IRecordCard* + RecordCardSpeed, RecordCardTitleLookup): по 1.
   д: НЕ ПОДТВЕРДИЛ формально: RecordCardSpeedTests.Fakes.cs, новый файл под tests/, не содержит
      ни [Fact], ни [Theory] (0); основные файлы в границах (7 и 4); дельта сходится: отчёт 1787 -> 1798, +11.

## Пункты 10-11: переносы членов

10: mw aa6c120: ж не подтвердил (1 строка); з подтверждено; и подтверждено. Перенос самих 89 членов слово в слово.
   ж: НЕ ПОДТВЕРДИЛ по букве правила: missing = 1 строка, не являющаяся заменой доступа к членам:
      private LoginFeature login => _login ??= new LoginFeature(this, preGame, journal, () => Profiles,
      sceneCheckFeature); заменена той же строкой с дополнительным аргументом preGameFlow (раковина событий
      передана фиче, T111f4): расширение конструктора из работы T111f4i, попавшее в коммит mw. Прогон: old
      aa6c120~1 против рабочего дерева: missing 1, surplus 43; контроль против дерева самого коммита: те же 1/43.
      Surplus 43 = 8 строк-разделителей // --- T111f8mw + 34 строки блока входа (члены ILoginFlowNode,
      stepReaders/guards/actions.Register, пересылки ILoginFlowNode) + 1 изменённая строка конструктора.
      Кроме этой строки перенос членов слово в слово.
   з: 89 членов записаны (отчёт T111f8mw-window-members.md, STATUS.md, сообщение коммита); числа
      missing/surplus (1 и 43) записаны и объяснены здесь.
   и: новых файлов в коммите нет (9 изменённых MainWindow-файлов + отчёт, git show --name-status),
      файлов под tests/ нет, новых типов нет.

11: pg ec00650: ж подтверждено (по контрольному прогону); з подтверждено; и подтверждено.
   ж: рецепт брифа (old ec00650~1 против рабочего дерева) даёт missing 331, surplus 64: эти строки принадлежат
      не переносу pg, а другой линии (sl21/sl22 вынесли тела в отдельные файлы вне набора PreGameChrome.*:
      контрольный прогон с добавлением 8 файлов sl21/sl22 снижает missing до 57; остаток: переработки входа
      T111f4i и квалифицированные вызовы sl21/sl22). Контроль против дерева самого коммита: missing 0,
      surplus 13 (только 13 строк-разделителей // --- T111f8pg): перенос 167 членов слово в слово.
   з: в отчёте и сообщении коммита: 167 членов перенесены, 2 статических (DiagonalSteps, ProfilePalette)
      остались на месте; 167 + 2 = 169, как в брифе (числа 89 и 169 есть в STATUS.md и
      specs/player/trial-architecture.md); missing/surplus (0 и 13; рецептовые 331 и 64) записаны и объяснены здесь.
   и: новых файлов в коммите нет (14 изменённых PreGameChrome-файлов + отчёт), файлов под tests/ нет,
      новых типов нет.

## Классификация строк MISSING (только кодовые, по заменам)

sl15 (10): поле ghostLen -> private в UserBodyDisplay.cs:26 (на фиче свойство ghostLen с тем же именем);
  StepVideoFrame -> пересылка => videoFrame.Step(t) (AttemptFeature.cs:228), тело в VideoFrameStep.cs;
  FollowSoloCalibration -> пересылка (AttemptFeature.cs:326), тело UserBodyDisplay.cs:50;
  livePose01/livePoseValid = 0/false -> state.LivePose01/state.LivePoseValid (UserBodyDisplay.cs:67,68);
  Close/OpenPauseCameraCore -> пересылки (AttemptFeature.cs:396,400), тела PauseScreensOps.cs:77,84;
  Show/HideFinalOverlay и ядра -> пересылки (AttemptFeature.cs:632,637,654,658), тела FinalOverlay.cs:51,106.
  Все: механическая замена.
sl16 (46): построение меню паузы, полосы удержания и полосы итогов переехало в подвиды, ссылки на поля
  заменены на pauseMenu.Root / startGate.Root / Hint.Text (GameChrome.cs:238,239,441,442,447,448,563,566,583,608,622,630,643,646,650,651,655);
  DuoColumnName/DuoColumnBig -> finalCard.ColumnName/ColumnBig (GameChrome.cs:782,785; FinalCard.cs:156,159);
  Update*Layout() с полями окна -> Layout(width, height) с параметрами (GameChrome.cs:671,672,674);
  поля элементов (_pauseMenuHint и др.) -> члены подвидов (PauseMenuBand.cs:25,26,62-64; StartGate.cs:20-26,52-75,82).
  Все: механическая.
sl17 (24): вызовы получили квалификаторы CanonicalSourceReader./TourBitmapChecks./TourSheetWriter./TourTsvRow.
  (GameShots.cs:311,323,400,437,477,478,485,486,526,527,530,550); объявления private static -> internal static
  (TourBitmapChecks.cs:23,55,80,104; CanonicalSourceReader.cs:15; TourSheetWriter.cs:22,101; TourTsvRow.cs:25);
  MinSceneOpaquePx(rows) -> (rows, TourTsvColumns): поле -> параметр; BuildTourRow: 9 полей -> 9 параметров
  (TourTsvRow.cs:25-28; вызов GameShots.cs:550). Все: механическая.
sl18 (20): поля хода -> свойства roundState (SceneSetupRoundState.cs:18,21,25,29); присваивания roundState.X
  (SceneSetupFeature.cs:159,161,369,373,376,480; PlaceStep.cs:44,65,68,72,76; PointsStep.cs:71,118; RoundSteps.cs:67,75);
  часы и константы -> host.SceneSetupClock, host.SetupPlaceSettleSec, host.SceneSetupDoneSec (PlaceStep.cs:68,76;
  RoundSteps.cs:67; PointsStep.cs:118); SaveScene() -> sceneCheck.SaveScene() (Feature.cs:107; RoundSteps.cs:47);
  BeginSceneSetupPlace -> placeStep (Feature.cs:243; RoundSteps.cs:82,109); PauseOver -> roundState (Feature.cs:414).
  Все: механическая.
sl19 (18): TutorialDt/StepMethodsMask/NextPlannedTutorialStep/TutorialUserFrame -> пересылки с телами в новых
  классах (TutorialFeature.cs:181,231,257,274; StepPlan.cs:19-52; UserFrameSource.cs:23-44); tutorialT ->
  tutorialTicker.T (248,251,252); tuning -> host.Tuning (Ticker.cs:102); TutorialUserFrame() -> делегат userFrame
  (Ticker.cs:112); tutorialPlan/tutorialStep -> параметры plan/current (StepPlan.cs:40-51); источник и кнопка ->
  параметры Counts (ActivationRule.cs:19-35); tutorialDemoFrame -> параметр demoFrame. Все: механическая.
sl20 (20): ritualFacingRad/ritualRootPos -> пересылочные свойства host (Feature.cs:53,54), расчёт в Apply с
  параметрами (RitualCalibration.cs:23-25,36,38); SetMeasuredSensorHeight(measuredFloor.SensorHeightM) -> measured
  из Apply (Feature.cs:139); выбор диагонали/высоты -> SceneParamsCalc.Apply с параметрами и write
  (Feature.cs:182-187; ParamsCalc.cs:42-63); DemoSceneParams -> SceneParamsCalc.Demo() (Feature.cs:201);
  plane -> параметр Residual (Feature.cs:309,310; AimError.cs:18-30); foreach/mean -> Mean(sceneCheckErrors)
  (Feature.cs:352,371; AimError.cs:34-44): поле -> параметр. Все: механическая.
sl21 (27): вызовы -> квалификаторы ProfileTexts./HistoryTexts./MeasureRows./PlayerCardFactory. (Profiles.cs:324,357,
  376,428,480,570,583-588,592,691); объявления -> internal static (ProfileTexts.cs:18,33,49; HistoryTexts.cs:18,29,39,47;
  MeasureRows.cs:18,32; PlayerCardFactory.cs:22,53); RecommendRowText(pick) -> (pick, FindDanceRef(pick.Seq)):
  закрытый поиск -> параметр (Profiles.cs:480; HistoryTexts.cs:47). Все: механическая.
sl22 (14): литералы кнопок -> heightTitles из BandItems.Build (SceneParams.cs:218; BandItems.cs:32-36,48,49);
  зажим -> NextSensorHeight (SceneParams.cs:255,256; StepMath.cs:44); floor.SensorHeightM -> параметр floor
  (StepMath.cs:37); width/height/minFont/font -> параметры BlockWidth/Fit, ApplyTableFonts -> делегат applyFonts
  (SceneParams.cs:451,466,467; FontFit.cs:20-29,35-58); chosen -> selected (SceneParams.cs:292). Все: механическая.
sl23 (11): fallbackClock/musicTailClock: поля и присваивания удалены, доступ через host.FallbackClock/
  host.MusicTailClock (RecordCardSpeed.cs:104,108); gameCatalog -> private поле TitleLookup (TitleLookup.cs:23);
  catalog -> делегат catalog() (TitleLookup.cs:21,38); RepoRoot -> делегат repoRoot() (TitleLookup.cs:46);
  TitleEntry/OnSpeedChanged -> пересылки (sb_sl23). Все: механическая.
mw (1): строка конструктора LoginFeature получила аргумент preGameFlow: НЕ механическая замена доступа:
  изменение поверхности конструктора, довесок работы T111f4i в коммите переноса.
pg (0): нет.

## Сторонние находки

1. Коммиты mw (aa6c120) и pg (ec00650) лежат на ветке 29720f1 -> aa6c120 -> ec00650, в HEAD копии c79d
   (17aa083) не влиты; слияние в момент проверки не выполнено. Проверка пунктов 10-11 выполнена против
   деревьев самих коммитов.
2. В коммит mw, помимо переноса 89 членов, попала строка конструктора LoginFeature с новым аргументом
   preGameFlow (работа T111f4i); коммит чуть шире собственно переноса.

## Независимый прогон (пункт 12)

bash C:/work/dancelab/.pm/copy_check.sh c79d t79d: сборка 0 Warning(s), 0 Error(s);
DanceLab.Core.Tests: Passed 1075, Skipped 2, Total 1077; DanceLab.Capture.Tests: 93, пропусков 0;
DanceLab.Voice.Tests: Passed 22, Skipped 1, Total 23; DanceLab.View.Tests: 1963; Failed 0.
Совпадает с ожиданием брифа полностью.

## Итог

Подтверждено: пункты 1-6 и 8 полностью; 7 (а,б,в,г); 9 (а,в,г); 10 (з,и); 11 (ж,з,и); пункт 12.
Неверно или неточно: 7д (MeasureRowsTests 2 факта, ниже границы 3 из брифа); 9б (поле gameCatalog удалено
с internal-поверхности исходного типа, внешних пользователей нет); 9д (RecordCardSpeedTests.Fakes.cs
без фактов); 10ж (1 строка LoginFeature с новым аргументом preGameFlow; сам перенос 89 членов слово в слово).
Пропущено: нет (все 12 пунктов выполнены).
Счёт по подпунктам: 47 подтверждено, 4 не подтвердил, 0 неверно; пункт 12 совпал с ожиданием.

## Итог ведущего (второй контур принят)

Из 51 подпункта подтверждены 47, отклонений от буквы брифа четыре, неверных нет. Разбор четырёх отклонений ведущим:

- sl21, пункт д: `MeasureRowsTests` держит два факта, ниже границы три: хвост, третий факт добавляется отдельной микрозадачей вместе с прочими хвостами разборок.
- sl23, пункт б: поле `gameCatalog` было внутренним полем фичи, стало закрытым полем нового типа `RecordCardTitleLookup`: внешних читателей не было (сборка без правок других файлов), сужение мёртвой внутренней поверхности принято.
- sl23, пункт д: `RecordCardSpeedTests.Fakes.cs` без фактов: это файл заглушек для тестов сущности, правило трёх-восьми фактов к нему не относится; принято.
- mw, пункт ж: строка конструктора `LoginFeature` с аргументом `preGameFlow`: находка не подтвердилась, коммит переноса `aa6c120` этот файл не трогает (десять других файлов), строка относится к задаче входа соло. Замечание критика, что коммиты mw и pg не влиты в основную ветку, неточно: оба коммита суть предки основной ветки (проверено `git merge-base --is-ancestor`).

Независимый прогон критика совпал с ожиданием. Стоимость: один критик, 89 вызовов, около 9,03 миллиона токенов, 31 минута (бюджет 85 вызовов превышен на четыре; партия из одиннадцати строк оказалась велика, следующие партии не больше семи строк).
