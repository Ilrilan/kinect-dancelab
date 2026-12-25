# Второй контур, партия 79b

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/c79b, HEAD aa6c120. Проверены разборки sl1-sl7 (коммиты b0353a4, 4c060a7, 08be8e7, fc6fb25, 20c3af3, 166c362, 7cd3b2e) по пунктам a-e брифа crit-79b.md. Инструменты: node C:/work/dancelab/.pm/split_check.cjs, surface-сравнение по строкам с 8 пробелами и public/internal (для сравнения сигнатур тела выражений после => обрезались), размеры node locfile.cjs, уникальность grep по tools src tests. Все выводы сделаны по собственным прогонам, не по отчётам исполнителей.

## 1. sl1, b0353a4, Features/ViewsFeature.cs

a: подтверждено. missing 23: 11 комментариев, 12 код-строк. Каждая код-строка и её замена:
- FindVideo шим => Media.FindVideo(fileName); -> Features/SecondViewController.cs:43, mediaFactory().FindVideo(fileName) (делегат вместо члена Media), механическая.
- ApplyVideoLayout шим => Media.ApplyVideoLayout(); -> SecondViewController.cs:44, mediaFactory().ApplyVideoLayout(), механическая.
- private string? currentCamera; -> Features/AngleRing.cs:35 auto-property CurrentCamera и шим с тем же именем currentCamera (AngleRing.cs:39); во ViewsFeature.cs:135 шим через ring.CurrentCamera, механическая.
- internal string? CurrentCamera { get => currentCamera; set => currentCamera = value; } -> AngleRing.cs:35 auto-property, сигнатура та же, механическая.
- string? IViewsState.CurrentCamera => currentCamera; -> ViewsFeature.cs:113, ring.CurrentCamera, механическая.
- int IViewsState.ViewCount => viewCount; -> ViewsFeature.cs:114, secondView.ViewCount (поле viewCount в SecondViewController.cs:32), механическая.
- string IViewsState.SecondViewCamera => secondViewCamera; -> ViewsFeature.cs:115, secondView.SecondViewCamera (SecondViewController.cs:33), механическая.
- internal string AngleButtonLabel(string cam) -> пересыльщик во ViewsFeature, тело в Features/CameraCodes.cs:49-59 слово в слово, uiMode параметром, механическая.
- button.Click += (s, e) => SwitchAngle(cam); -> AngleRing.cs:125, anglePicked(cam); проводка ViewsFeature.cs:81 new AngleRing(host, game, SwitchAngle), то же поведение, механическая.
- private void StyleRingButton(Button, bool) -> AngleRing.cs:131-135 (стал internal для вызова подсветки, тело слово в слово), механическая.
- internal bool AngleAvailable(string cam) -> CameraCodes.cs:66-102 слово в слово, videoOk и currentVideoFile параметрами, механическая.
- SwitchAngle(cam); // недоступное положение... -> Features/CardViewController.cs:169, switchAngle(cam), делегат; проводка ViewsFeature.cs:83, механическая.
b: подтверждено. Старых строк поверхности 20, новых 20, сигнатуры 1:1 (имена, модификаторы и параметры совпадают, тела стали пересыльщиками, конструктор прежний).
c: подтверждено. locfile: CameraCodes 64, AngleRing 101, SecondViewController 183, CardViewController 120, IViewsHost 46, IViewsPreGameView 10, IViewsView 8, ViewsFeature 179; все не длиннее 200.
d: подтверждено. grep class CameraCodes / AngleRing / SecondViewController / CardViewController по tools src tests: по 1 вхождению.
e: подтверждено. AngleRingTests 4, CameraCodesTests 5, SecondViewControllerTests 5, CardViewControllerTests 6 атрибутов (в каждом 3-8, теорий нет); сумма 20 равна приросту +20 из отчёта (View.Tests 1511 -> 1531).

## 2. sl2, 4c060a7, Features/SceneSetupFeature.cs

a: подтверждено. missing 21: 1 комментарий, 20 код-строк. Проверка эквивалентности построчно:
- StepOfCurrentSceneDiagonal: old 213-224 -> Features/SceneSetupDiagonal.cs:147-158 StepOf(double diagonalIn), тело слово в слово, scene.DiagonalIn параметром; пересыльщик SceneSetupFeature.cs:214. Эквивалентно.
- UpdateSceneSetupPlaceHint: old 321-328 -> Features/SceneSetupPlaceHint.cs:175-181 Lines(place, offsetM); прежние обёртки (PlaceTitle, ZoneEnter, PlaceRemainingText, RemainingM, их выражения видны в старой поверхности) развёрнуты в те же вызовы SceneSetupTexts и SceneSetupZoneRule; врапер SceneSetupFeature.cs:312-317 зовёт Lines и SetSceneSetupPlaceHint(title, line). Эквивалентно.
- SceneSetupPlayerPosition и SceneSetupPlayerOffset: old 372-392 и 397-411 -> Features/SceneSetupPoseMath.cs:202-221 и 226-240 слово в слово; gestureDemoPose ?? NearestPoseForGestures() и sceneSetupCenterX/Z подставлены на месте вызова (SceneSetupFeature.cs:359-360, 364-366). Эквивалентно.
- Блок отчёта в StepSceneSetupPoints: old 712-727 -> Features/SceneSetupPointReport.cs:261-279, обе строки (отладка и журнал) совпадают слово в слово (те же литералы, форматы 0.0, InvariantCulture); в новом теле (SceneSetupFeature.cs:669-673) offsetM вычислен на строку раньше SayDebug, ScreenSolver.ResidualM чистая, входы (sceneSetupActing, aim) связаны в тех же точках, порядок SayDebug -> journal?.Note сохранён (672-673). Эквивалентно.
b: подтверждено. Нормализованное сравнение сигнатур (без тел выражений) пусто: SURFACE_NORM_OK.
c: подтверждено. Новые файлы 19, 13, 28, 39; исходник остался 518, перечень остатка с причинами в отчёте исполнителя есть (раздел про 518 LOC, три группы).
d: подтверждено. SceneSetupPoseMath, SceneSetupDiagonal, SceneSetupPlaceHint, SceneSetupPointReport: по 1.
e: подтверждено. PoseMathTests 8, PlaceHintTests 6, PointReportTests 6, DiagonalTests 5 атрибутов и 4 строки InlineData = 28 кейсов; прирост +28 из отчёта (1511 -> 1539) совпадает.

## 3. sl3, 08be8e7, Features/RecordCardFeature.cs

a: подтверждено. missing 15: 5 комментариев, 10 код-строк:
- ApplyVideoLayout (шим и место вызова) -> Features/RecordCardLoader.cs:232 Media.ApplyVideoLayout(), механическая.
- LoadCamRoot (шим и вызов) -> RecordCardLoader.cs:166 host.LoadCamRoot(...), механическая.
- RepoRoot() -> RecordCardLoader.cs:142 host.RepoRoot(), механическая.
- UpdatePlayButton() -> RecordCardLoader.cs:243 Attempt.UpdatePlayButton(), механическая.
- game.SetTrack(GameTrackTitle(seq, uiMode == UiMode.Game, TitleEntry(seq))); -> RecordCardLoader.cs:141 RecordCardTitles.GameTrackTitle(seq, uiMode == UiMode.Game, titleEntry(seq)), механическая.
- var takes = catalog.Where(...) и var entry = catalog.FirstOrDefault(...) -> Features/RecordCardTakes.cs:40 и 63, catalog() (каталог приходит Func-ом), механические.
- LoadRecord(opts.Seq); -> Features/RecordCardStart.cs:95, loadRecord(opts.Seq), делегат (поле 26, параметр конструктора 34), механическая.
b: подтверждено с оговоркой. Единственная разница множеств поверхности: внутреннее поле takeSelection. Оно перенесено в RecordCardTakes.cs:22 с той же строкой объявления; потребителей вне RecordCardFeature.cs нет (git grep takeSelection 08be8e7~1 -- tools tests пуст вне исходника). Поверхность типа для других файлов не изменилась.
c: подтверждено. Новые файлы 46, 104, 198, 38; исходник 276, перечень остатка в отчёте есть (интерфейсы около 90 строк, конструктор с фабриками около 30, адаптер около 65, шесть методов около 90).
d: подтверждено. RecordCardTakes, RecordCardStart, RecordCardLoader, RecordCardTitles: по 1.
e: подтверждено. RecordCardTitlesTests 8, RecordCardTakesTests 5, RecordCardStartTests 7, RecordCardLoaderTests 5 = 25, прирост +25 из отчёта (1511 -> 1536). Файлы *.Fakes.cs не содержат фактов (заглушки, тестов в них нет), тестовые файлы в границах 3-8.

## 4. sl4, fc6fb25, PreGameChrome.Navigation.cs

a: подтверждено. missing 81: 6 комментариев, 75 код-строк. Преобразования проверены построчно:
- Предикат рамки: old 72-86 -> tools/player_trial/BandFrameScreens.cs:249-263, перечень 22 экранов идентичен слово в слово и в том же порядке; вызов UseBandFrame(BandFrameScreens.Includes(screen)) Navigation.cs:73.
- GoBack: old 264-316 -> tools/player_trial/BackRoutes.cs:289-342, порядок кейсов и комментарии идентичны; Show -> show, LibraryRequested?.Invoke() -> libraryRequested(), CameraRowBack() -> cameraRowBack(), secondRowOpen = false -> closeSecondRow(), ProfileClosed?.Invoke() -> profileClosed(), CancelEditor() -> cancelEditor(); вызов Navigation.cs:252-256 (лямбды screen => Show(screen), () => secondRowOpen = false и т.п., поведение то же).
- SetBreadcrumbs: old 458-539 -> tools/player_trial/ScreenTitles.cs:365-421, все кейсы в том же порядке с теми же строками; ветка Record: old currentRecord == null ? Записи : RecordTitle(currentRecord) заменена параметром recordTitle (Navigation.cs:402-403 передаёт currentRecord == null ? null : RecordTitle(currentRecord)) и return recordTitle ?? Записи (ScreenTitles.cs:380), эквивалент.
- BackButtonText: old 542-587 -> tools/player_trial/BackButtonLabels.cs:446-490, кейсы и тексты идентичны, ProfileReturnScreen / editBack / editBackCloses параметрами; вызов Navigation.cs:397-399.
Классификация: механические замены доступа к членам на делегаты и параметры, плюс эквивалентный вынос чистых таблиц-переключателей (та же категория, что разрешена брифом для sl2/sl7).
b: подтверждено. SURFACE_NORM_OK (публичные Show, GoBack, HeaderText, листание прежние; BackButtonText была приватной).
c: подтверждено. Новые файлы 25, 52, 62, 63; исходник 326, таблица остатка с путями продолжения в отчёте есть.
d: подтверждено. BandFrameScreens, BackButtonLabels, BackRoutes, ScreenTitles: по 1.
e: подтверждено. ScreenTitlesTests 6, BackButtonLabelsTests 6, BackRoutesTests 8, BandFrameScreensTests 4 = 24, прирост +24 из отчёта (1567 -> 1591).

## 5. sl5, 20c3af3, MainWindow.Capture.cs

a: подтверждено. missing 6: 0 комментариев, 6 код-строк:
- NearestUserId: old 56-74 -> tools/player_trial/CapturePeople.cs:129-147, тело слово в слово; форвардер с прежней сигнатурой MainWindow.Capture.cs:56, механическая.
- CollectPeople: old 153-180 -> CapturePeople.cs:154-181 слово в слово; форвардер :135, механическая.
- KnownBuilds: old 195-215 -> tools/player_trial/PlayerKnownBuilds.cs:200-220 Collect, тело слово в слово; форвардер MainWindow.Capture.cs:150, механическая.
- IndexOfTracker: old 219 -> tools/player_trial/TrackerKeys.cs:233 IndexOf, то же выражение; форвардер :154, механическая.
- SetStatus(запись: + Path.GetFileName(opts.Replay) и продолжение строки -> MainWindow.Capture.cs:370 SetStatus(ReplayDebugText.Format(Path.GetFileName(opts.Replay), sec, duration, people)); tools/player_trial/ReplayDebugText.cs:251-256 собирает ту же строку (те же литералы, форматы 0.0, InvariantCulture), аргументы вычислены в тех же точках выше (sec, duration, people, old 431-434), механическая.
b: подтверждено. SURFACE_NORM_OK.
c: подтверждено. Новые файлы 7, 14, 28, 56; исходник 420, остаток по группам с номерами полей MainWindow.cs в отчёте есть.
d: подтверждено. CapturePeople, PlayerKnownBuilds, TrackerKeys, ReplayDebugText: по 1.
e: подтверждено. CapturePeopleTests 5, PlayerKnownBuildsTests 5, ReplayDebugTextTests 3, TrackerKeysTests 4 = 17, прирост +17 из отчёта (1567 -> 1584).

## 6. sl6, 166c362, PreGameChrome.Card.cs

a: подтверждено. missing 23: 1 комментарий, 22 код-строки:
- ViewCameraNumber: old 31-36 -> tools/player_trial/ViewCameraLabels.cs:139-144, тело слово в слово, параметр string -> string? (аннотация nullable, поведение не меняет); врапер с прежней сигнатурой Card.cs:33, механическая.
- ViewLabelText: old 184-189 -> ViewCameraLabels.cs:147-152 слово в слово; три места вызова прямо ViewCameraLabels.ViewLabelText (Card.cs:379, 381, 399), механические.
- CompareTakes: old 192-207 -> tools/player_trial/TakesOrder.cs:174-189 Compare слово в слово; врапер Card.cs:181, механическая.
- TakeIndex: old 335-351 -> TakesOrder.cs:192-208 IndexOf(takes, current), тело слово в слово (поле takeCurrent стало параметром current); четыре вызова заменены TakesOrder.IndexOf(takes, takeCurrent) (Card.cs:257, 283, 295, 400), механические.
- RecordTitle, DanceTitle, TakeTitle: old 533-554 -> tools/player_trial/RecordCardTexts.cs:227-248 слово в слово; враперы Card.cs:489-491, прямые вызовы 287, 395, 404, 406, механические.
- MakeStars, FormatDuration: old 556-586 -> tools/player_trial/RecordCardStars.cs:272-302 слово в слово; враперы Card.cs:493, 495, механические.
b: подтверждено. SURFACE_NORM_OK (враперы сохранили прежние сигнатуры для чужих частей и тестов).
c: подтверждено. Новые файлы 18, 23, 36, 37; исходник 367, остаток описан в отчёте (группы из таблицы сущностей, со строками кода).
d: подтверждено. ViewCameraLabels, TakesOrder, RecordCardTexts, RecordCardStars: по 1; коллизия имён с sl3 устранена переименованием в RecordCardTexts (grep class RecordCardTitles = 1, имя остаётся за sl3).
e: подтверждено. ViewCameraLabelsTests 4, TakesOrderTests 5, RecordCardTextsTests 5, RecordCardStarsTests 5 = 19, прирост +19 из отчёта (1567 -> 1586).

## 7. sl7, 7cd3b2e, PreGameChrome.SceneSetup.cs

a: подтверждено. missing 63: 0 комментариев, 63 код-строки. Проверка эквивалентности построчно:
- ApplySceneSetupStepVisuals: old 107-123 -> tools/player_trial/SceneSetupStepPanels.cs:213-230, условия и порядок идентичны, члены параметрами; вызов SceneSetup.cs:109-110.
- SceneSetupMockRect и SceneSetupTextRect: old 165-190 -> tools/player_trial/SceneSetupRects.cs:253-264 Of(element, root), общее тело, try/catch идентичен; вызовы SceneSetup.cs:155 и 161.
- UpdateSceneSetupMetrics: old 368-416 -> tools/player_trial/SceneSetupMetrics.cs:289-328 Apply, все константы и порядок присваиваний идентичны (0.20, 16.0/9.0, 0.34, 0.03, 0.023, 0.026, 0.012, 0.006, 0.12, 0.154, 0.02); охранный if остался в обёртке (его нет в MISSING), sceneSetupAreaWidth/Height пишутся до Apply (SceneSetup.cs:349-350), вызовы Dots и Point после Apply (354-355), как в old 413-415.
- ApplySceneSetupDots: old 419-437 -> tools/player_trial/SceneSetupPointMarkers.cs:357-376 ApplyDots, тело слово в слово; вызов SceneSetup.cs:362-363.
- ApplySceneSetupPoint: old 440-452 -> PointMarkers.cs:379-391 ApplyPoint; вызов ApplySceneSetupRing из конца тела перенесён в обёртку (SceneSetup.cs:371), при нулевой площади ApplyRing выходит по собственному предохранителю (PointMarkers.cs:397-400) без побочных эффектов, наблюдаемое поведение то же; нюанс раскрыт в отчёте исполнителя.
- ApplySceneSetupRing: old 455-494 -> PointMarkers.cs:394-434, тело слово в слово; выражение sceneSetupPointsLayer.Visibility == Visibility.Visible вычисляется на месте вызова (SceneSetup.cs:378) и подаётся параметром bool, чтение свойства чистое, эквивалент.
b: подтверждено. SURFACE_NORM_OK (публичные SceneSetupMockRect, SceneSetupTextRect и Set-методы на месте).
c: подтверждено. Новые файлы 20, 25, 40, 81; исходник 263, остаток и ответ на вопрос «необходимо ли» в отчёте есть (таблица сущностей следующего шага).
d: подтверждено. SceneSetupPointMarkers, SceneSetupMetrics, SceneSetupRects, SceneSetupStepPanels: по 1.
e: подтверждено. SceneSetupPointMarkersTests 6, SceneSetupMetricsTests 6, SceneSetupRectsTests 3, SceneSetupStepPanelsTests 5 = 20, прирост +20 из отчёта (1567 -> 1587).

## 8. Независимый прогон

подтверждено. bash /c/work/dancelab/.pm/copy_check.sh c79b t79b: build exit 0, error 0, 0 Warning(s); test exit 0; строки Passed!: DanceLab.Core.Tests Passed 1065, Skipped 2, Total 1067; DanceLab.Capture.Tests 93; DanceLab.Voice.Tests Passed 22, Skipped 1, Total 23; DanceLab.View.Tests 1787; Failed: 0 везде. Совпадает с ожиданием брифа (Core 1067 всего, 2 пропуска; View 1787; Capture 93; Voice 23 всего, 1 пропуск; отказов 0).

## Классификация MISSING (сводно)

Всего missing 232: 24 комментария, 208 код-строк. Классы: 206 механических (замена доступа к члену класса на параметр метода, конструктора, делегата или вызов нового статического типа с тем же выражением); 2 допущенных преобразования, проверены построчно и признаны эквивалентными: сдвиг вычисления offsetM на одну строку в sl2 (ResidualM чистая) и перенос вызова Ring из ApplyPoint в обёртку в sl7 (предохранитель делает лишний вызов пустым). Строк с изменением поведения нет.

## Сторонние находки

Нет.

## Итог

Подтверждено: 36 (все a-e по семи разборкам и пункт 8).
Неверно или неточно: нет.
Пропущено: нет.

Полный прогон: bash copy_check.sh c79b t79b (dotnet build DanceLab.sln + dotnet test), pass: 0 ошибок, 0 предупреждений, отказов 0; Core 1067 (2 пропуска), View 1787, Capture 93, Voice 23 (1 пропуск).

