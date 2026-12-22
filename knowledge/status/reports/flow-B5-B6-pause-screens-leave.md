# flow-B5-B6: экраны паузы и выход из попытки

Статус: готово

## Что сделано

### 1. Ядро (src/DanceLab.Core/Flow)

- PlayGuards.cs: добавлены три условия по тексту брифа: GameUi, CameraScreensOnPlay, AngleAvailable (с summary).
- PlayerFlow.Play.cs: после StopPoseCell добавлены клетки-помощники PlayingPauseCameraCell (Press:PauseCameraScreen на Playing, условие CameraScreensOnPlay, действие PauseAndOpenPauseCamera, цель PauseCamera) и PauseAngleCell (условие AngleAvailable ведёт в PauseMenu, безусловный вариант остаётся на шаге экрана).
- PlayerFlow.PlayStart.cs: строки 27 и 28 (SwitchAngle и PauseViewsCount в ожидании позы) получили явную цель PlaySteps.WaitStartPose; клетка Playing PauseCameraScreen заменена на PlayingPauseCameraCell(); в шапку дописано предложение про B5.
- PlayerFlow.PlayPause.cs: клетки PauseCameraOpen на Paused и PauseMenu стали Choice с условием GameUi (действие PauseCameraOpen, цель PauseCamera с вариантом суффикса); SwitchAngle и PauseViewsCount получили явные цели (Paused или PauseMenu с вариантом суффикса); шапка дополнена.
- PlayerFlow.PlayScreens.cs: на PauseCamera цели PauseMainRow, PauseSecondView, PauseViewsCount, PageNext, PagePrev стали PlaySteps.PauseCamera + "*"; клетки SwitchAngle (PauseCameraPrefix и CameraPrefix) заменены на PauseAngleCell(..., PlaySteps.PauseCamera); на PauseViews PauseViewsCount стала PauseViews + "*", клетка CameraPrefix заменена на PauseAngleCell(..., PlaySteps.PauseViews); шапка дополнена.
- После замен в ступени Play не осталось ни одной строки со списком исходов и ни одного SameStep на строках паузы; SameStep остался только на Final и Preview (задача B4).
- PlayerFlow.Guards собирается из таблицы автоматически: имён стало двенадцать (в первой записи отчёта стояло «одиннадцать»; поправка ведущего 22.12.2026 по журналу запусков и коду: двенадцать констант, двенадцать регистраций).

### 2. Вид (tools/player_trial)

- AttemptFeature.cs: строки входа (SetPauseCameraScreens + OpenPauseCamera) перенесены слово в слово в новое ядро OpenPauseCameraCore(); на их месте в OpenPauseCameraScreens вызов ядра; охранные возвраты, TogglePlay() и StepTo(PlaySteps.PauseCamera) остались (совместимый вход до B7). Добавлены действия PauseCameraOpen, PauseAndOpenPauseCamera (сначала playback.Pause(), потом ядро) и PauseCameraClose (зовёт ClosePauseCameraScreensCore), условия GameUi и CameraScreensOnPlay. Summary OpenPauseCameraScreens и ClosePauseCameraScreens дополнены пометкой про совместимый вход до B7. У OpenPauseViewsScreen и ClosePauseViewsToCamera сняты StepTo, summary переведены на «шаг пишет автомат» (их зовут только регистрации действий таблицы, прямых callers нет).
- ViewsFeature.cs: перед SwitchAngle добавлен чистый предикат AngleAvailable(string cam), дословно по брифу (зеркалит охранные возвраты SwitchAngle).
- MainWindow.Views.cs: добавлена пересылка private bool AngleAvailable(string cam).
- MainWindow.Input.cs: CancelRow("PauseCameraClose") зовёт attemptFeature.PauseCameraClose(); действие PauseCameraOpen зовёт attemptFeature.PauseCameraOpen(); добавлена регистрация PauseAndOpenPauseCamera; тело LeaveFinal заменено на FinalToTracks() (ядро без записи шага); в RegisterFlowGuards добавлены три условия, AngleAvailable получает цель через Targets.AfterColon(step).

### 3. Тесты

- PlayTableContract.cs: пять строк меняются (Playing с CameraScreensOnPlay и четыре строки Paused/Paused.Stop/PauseMenu/PauseMenu.Stop с GameUi), шесть добавляются (пары вариантов SwitchAngle на PauseCamera, PauseCamera.Stop, PauseViews, PauseViews.Stop, PauseCameraPrefix и на PauseCamera.Stop); итог 234 строки, строк с «(+ » не осталось.
- PlayTableTests.cs: факт Guards_NamedByStageB держит двенадцать имён; добавлены факты AngleChoiceCells_TwoVariantsOnBothSuffixRows (три клетки выбора ракурса, по два варианта на обеих строках суффикса, три исхода: PauseMenu, PauseCamera, PauseViews, AlsoTo null) и PlayStage_NoAlsoToRows (во всей ступени Play нет AlsoTo).
- FlowMachineRowsFindTests.cs: StageB_RealTable_VariantAndGuardCounts: 283 варианта (49 + 234), 56 ключей с несколькими вариантами, двенадцать имён условий.
- AttemptStepTests.cs: факт переименован в PauseScreens_ViewsOpen_And_Close_DontWriteStep, оба вызова дают Assert.Empty(flow.Jumps).
- AttemptPauseScreensTests.cs: Run получил вариант с двойником потока; добавлены факты PauseCameraOpen (две операции вида), PauseCameraClose (ClosePauseCameraScreens), PauseAndOpenPauseCamera (сначала SetPauseMenu True, потом OpenPauseCamera), у всех Assert.Empty(flow.Jumps).
- AttemptFeatureTests.cs: рядом с фактом OpenPauseCameraScreens_CallsViewsSurfaces (остался) добавлен CameraScreensOnPlay_GamePlayMediaOk_True_Otherwise_False (три случая).
- ViewsFeatureTests.cs: добавлен AngleAvailable_MirrorsSwitchAngleGuards на готовой заготовке с временными файлами: пустой код, запись без видео, нет текущего файла, текущий ракурс, файла другого ракурса нет и есть; условие ничего не меняет (вид и экраны не тронуты).
- FlowCoordinatorOutcomeTests.cs: факт (б) переведён на маленькую собственную таблицу (одна строка Playing | Press PlayPause → PauseMenu с AlsoTo = [Playing]), проверка координатора живёт до задачи B8.
- MainWindowPlayWiringTests.cs: 228 → 234 с расшифровкой (+6 вариантов выбора ракурса, B5).
- MainWindowFlowWiringTests.cs: в список видов добавлены PageNext и PagePrev; явно проверены регистрации PauseAndOpenPauseCamera, PauseCameraClose и всех двенадцати условий.
- Новый FlowCoordinatorPauseScreensFamilyTests.cs (по образцу FlowCoordinatorPlayPauseFamilyTests.cs, стенд с настоящей таблицей, реестрами и журналом): 7 фактов: Playing Press PauseCameraScreen → PauseCamera со строкой «Play.Playing → Play.PauseCamera» без «окно осталось»; PauseMenu.Stop → PauseCamera.Stop; Cancel с PauseCamera.Stop → PauseMenu.Stop; PauseViewsClose с PauseViews.Stop → PauseCamera.Stop; PageNext оставляет PauseCamera без «окно осталось»; недоступный ракурс оставляет экран (безусловный SwitchAngle, отказа и «окно осталось» нет); ToTracks с Final ведёт в PreGame.Menu действием LeaveFinal, в журнале одна строка flow (без записи шага).

## Таблица действий по эффекту

| Действие | Цель строки | Что читает | Что пишет | Пишет ли шаг |
| --- | --- | --- | --- | --- |
| PauseCameraOpen | Press:PauseCameraScreen на Paused и PauseMenu | GameUi (до вызова) | SetPauseCameraScreens + OpenPauseCamera | нет, пишет автомат |
| PauseAndOpenPauseCamera | Press:PauseCameraScreen на Playing | CameraScreensOnPlay (до вызова) | пауза носителя + SetPauseCameraScreens + OpenPauseCamera | нет, пишет автомат |
| PauseCameraClose | Cancel и Press:PauseScreensClose шага PauseCamera | ничего | ClosePauseCameraScreens (вид) | нет, пишет автомат |
| SwitchAngle | Press:PauseCamera:cNN и Press:Camera:cNN на PauseCamera и PauseViews | AngleAvailable (до вызова) | прежнее SwitchAngle без изменений | нет, пишет автомат |
| PauseViewsOpen | Press:PauseViewsScreen шага PauseCamera | ничего | OpenPauseViews (вид) | нет, StepTo снят |
| PauseViewsClose | Cancel и Press:PauseViewsClose шага PauseViews | ничего | ClosePauseViewsToCamera (вид) | нет, StepTo снят |
| LeaveFinal | ToTracks на Final | ничего | HideFinalOverlayCore + BackToLibrary (FinalToTracks) | нет, пишет автомат |

## Совместимые входы, которые остались

- OpenPauseCameraScreens(): окно (снимки, GameShots, UiRegression), охраны и TogglePlay и StepTo на месте.
- ClosePauseCameraScreens(): смена ракурса, ошибка носителя, смена оформления; ядро плюс шаг по полям (StepByFlags).
- HideFinalOverlay(), BackToLibrary(), FinalToTracks() без изменений.
- SwitchAngle(string cam) в ViewsFeature со своими охранными возвратами.
- Остальные семейства (плей/пауза, рестарт, показ, конец носителя) не тронуты.

## Числа таблицы (до и после)

- Строк ступени Play: 228 → 234.
- Вариантов в таблице: 277 → 283 (49 строк экранов до игры + 234).
- Ключей с несколькими вариантами: 50 → 56.
- Имен PlayerFlow.Guards: 9 → 11.
- Клеток с AlsoTo на ступени Play: 3 → 0; клеток с =same на строках паузы: 12 → 0 (итог 16 токенов =same: 13 клеток и 3 в списке AlsoTo до задачи; после B5 остались только Final и Preview, задача B4).

## Числа сборки и тестов

- Сборка: Build succeeded, 0 Warning(s), 0 Error(s).
- Core: Passed 613, Skipped 2, Total 615 (было Total 613: два новых факта).
- View: Passed 862, Total 862 (было 850: двенадцать новых фактов).
- Capture: 57; Voice: Passed 9, Skipped 1, Total 10; Failed 0.

## Правки вне списка брифа

- PlayerFlow.PlayScreens.cs: клетка PauseSecondView (PauseCameraPrefix строки PauseCamera) переведена с SameStep на PlaySteps.PauseCamera + "*": брифт её не называл, но инвариант «ни одного SameStep на строках паузы» требует; семантика совпадает (тот же шаг с тем же вариантом суффикса).
- PlayTableContract.cs и PlayTableTests.cs: в шапках обновлено число строк (228 → 234) и хроника дополнена B5.
- AttemptPauseScreensTests.cs: добавлен using System.Windows.Controls и host.MediaValue.LoadedBehavior = MediaState.Manual в подготовке Run: факту паузы носитель нужен ручной (как в AttemptStepTests, S102).
- AttemptPauseScreensTests.cs: view.Calls[^1] заменено на view.Calls[view.Calls.Count - 1]: проект не поддерживает System.Index (CS0518 при первой сборке).

## Не подтвердил

- Ожидание брифа «Core 613 → больше» сверено по Total: 613 → 615 (по Passed 611 → 613): два новых факта Core.
- Ожидание брифа «View 850 → больше»: 850 → 862, двенадцать новых фактов: выполнено.
- Все факты нового семейства экранов паузы построены (7 из 7), пропускать не пришлось.
- Прогоны с окном не делал: их делает ведущий после слияния (по брифу).
