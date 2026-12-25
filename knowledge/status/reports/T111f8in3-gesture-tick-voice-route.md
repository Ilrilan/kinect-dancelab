# T111f8in3: вынос тика жестов, маршрута голоса и регистраций действий/условий из MainWindow.Input.cs

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/in3-tick (ветка in3-tick)
Статус: в работе

## План

- WindowGestureTick.Update(window) <= UpdateGestures()
- WindowVoiceRoute.OnVoiceCommand / LegacyVoiceCommand / StepSpeedVoice <= одноимённые методы окна
- WindowFlowActions.RegisterActions / RegisterGuards <= RegisterFlowActions / RegisterFlowGuards
- В окне переходники с прежними именами; закрытые члены окна -> internal с пометкой.

## Факты до правок

- MainWindow.Input.cs: 468 строк кода (совпало с брифом).
- Рефлексия по шести именам (GetMethod): совпадений нет, имена в окне сохраняются.
- Ожидание брифа по тестам: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск); после правок числа прежние.

## Перечень сущностей (шаг 2)

| Сущность | Обязанность | Члены исходника (строки) | Код, строк | Зависит от членов окна | Файл, тип |
|---|---|---|---|---|---|
| Тик жестов | курсор, цели, удержания, вызовы фич за тик | UpdateGestures (38-163) | ~70 | gesturesFrozen, stage, preGame, gestureScreen, gestures, edgePager, paused, countdownRemaining, uiMode, gestureDemoPose, stepReaders, VoiceQuestionStep (static), NoGestureTargets (static), NearestPoseForGestures, shell, gestureOverlay, CollectGestureTargets, CollectPauseGestureTargets, sceneSetupStage, sceneSetupSolved, GestureScreenPlane, status, SetStatus, GestureSceneMissingText, UpdateEdgePager, opts, gestureFitsNote | Startup/WindowGestureTick.cs, WindowGestureTick |
| Маршрут голоса | команда текущего экрана, временный маршрут, ступень скорости | OnVoiceCommand (374-376), LegacyVoiceCommand (379-465), StepSpeedVoice (468-497) | ~60 | voiceGate, stage, preGame, OpenRecord, OpenProfiles, StepSpeedVoice (внутри типа), speedSlider, VoiceViewAngle, SetViewsCount, speedFactor | Startup/WindowVoiceRoute.cs, WindowVoiceRoute |
| Регистрации действий и условий строк | мосты таблицы переходов | RegisterFlowActions (224-315), RegisterFlowGuards (318-335) | ~60 | actions, guards, attemptFeature, preGame, StopPreviewByButton, BackToLibrary, FinalToTracks, SwitchAngle, PickSecondView, SetViewsCount, RefreshPauseCameraScreens, AngleAvailable | Startup/WindowFlowActions.cs, WindowFlowActions |

Остаётся в исходном файле: переходники UpdateEdgePager, CollectPauseGestureTargets, NearestPoseForGestures,
GestureDuoSlotViews, CollectGestureTargets, OnGestureShake, ReadFlowState, OnGestureActivated,
UpdateVoice, OnVoiceStatusChanged, ToggleVoice, GestureScreenPlane, SetUiMode, шесть явных
реализаций поверхностей (IEdgePagerHost, IGestureScanHost, IGesturePlaneHost, IGesturePoseHost,
IVoiceGateHost, IUiModeSwitchHost; по брифу не трогать) и поля окна.

Новых типов 3 (лимит 4). Тестов с новыми фактами не требуется (п. 7 брифа).

## Сделано (промежуточно, 25.12.2026)

- Созданы Startup/WindowGestureTick.cs (107 строк кода), Startup/WindowVoiceRoute.cs (97),
  Startup/WindowFlowActions.cs (77); тела перенесены слово в слово, обращения к членам окна
  через window., статические члены окна через MainWindow (VoiceQuestionStep, NoGestureTargets,
  GestureSceneMissingText).
- В окне переходники с прежними именами и доступностью: UpdateGestures, OnVoiceCommand,
  LegacyVoiceCommand, StepSpeedVoice (остался private), RegisterFlowActions, RegisterFlowGuards;
  в док-комментарии добавка «Тело в <Тип> (T111f8in3)».
- Открыты internal 14 закрытых членов окна (точечные правки одной строки каждая):
  - WindowGestureTick: UpdateEdgePager, NearestPoseForGestures, gestureScreen, gestureFitsNote
    (все MainWindow.Input.cs); sceneSetupStage, sceneSetupSolved, NoGestureTargets (static;
    MainWindow.cs).
  - WindowVoiceRoute: voiceGate (MainWindow.Input.cs); VoiceViewAngle (MainWindow.Views.cs).
  - WindowFlowActions: StopPreviewByButton (MainWindow.Media.cs); FinalToTracks,
    RefreshPauseCameraScreens (MainWindow.Play.cs); PickSecondView, AngleAvailable
    (MainWindow.Views.cs).
  Остальные прочитанные члены окна были internal с прежних задач, правки не требовали.
- dead_fwd2 по MainWindow.Input.cs: classes 1; unused forwarders 0.
- Самопроверка отступов (pairs_norm, wsonly): MainWindow.Input 0, MainWindow 0, MainWindow.Play 0,
  MainWindow.Media 0, MainWindow.Views 0.
- Рефлексия по шести именам: совпадений нет (см. «Факты до правок»).

## Проверка в копии (copy_check in3-tick in3)

- build exit 0 (без ошибок и предупреждений), test exit 0.
- `Passed! - Failed: 0, Passed: 1085, Skipped: 2, Total: 1087 - DanceLab.Core.Tests.dll`
- `Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93 - DanceLab.Capture.Tests.dll`
- `Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23 - DanceLab.Voice.Tests.dll`
- `Passed! - Failed: 0, Passed: 2454, Skipped: 0, Total: 2454 - DanceLab.View.Tests.dll`
- Число тестов до правок по брифу: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск): 
  совпало с прогоном; после правок числа прежние, новых фактов не добавлялось.

## Размеры (строк кода, счётчик locfile)

| Файл | До | После |
|---|---|---|
| tools/player_trial/MainWindow.Input.cs | 468 | 224 |
| tools/player_trial/Startup/WindowGestureTick.cs | новый | 107 |
| tools/player_trial/Startup/WindowVoiceRoute.cs | новый | 97 |
| tools/player_trial/Startup/WindowFlowActions.cs | новый | 77 |
| tools/player_trial/MainWindow.cs | 467 | 467 |
| tools/player_trial/MainWindow.Play.cs | 154 | 154 |
| tools/player_trial/MainWindow.Media.cs | 69 | 69 |
| tools/player_trial/MainWindow.Views.cs | 85 | 85 |

MainWindow.Input.cs: 224 строк кода, больше оценки брифа (150-175) и лимита 200.
Осталось: около 80 строк кода занимают явные реализации поверхностей шести типов
(IEdgePagerHost, IGestureScanHost, IGesturePlaneHost, IGesturePoseHost, IVoiceGateHost,
IUiModeSwitchHost), которые бриф прямо запрещает трогать («на их заглушках построены тесты
этих типов»); ещё около 40 строк кода это поля окна, которые по задаче остаются полями окна
(состояние тика и др.); около 35 строк это переходники, которые нужны новым типам и чужим
вызывающим (UpdateEdgePager, NearestPoseForGestures, CollectGestureTargets, ReadFlowState,
OnGestureActivated, голосовые переходники, SetUiMode). Вынести блок реализаций поверхностей
в отдельный файл может только отдельная задача ведущего.

## Неверно или неточно

- MainWindow.Input.cs после задачи 224 строки кода, а не 150-175 из брифа: причина и состав
  остатка перечислены в секции размеров; уменьшить дальше без нарушения запрета брифа на
  реализаций поверхностей нельзя.
- dead_fwd2 (общий бриф, шаг 3) прогнан только по своему исходному файлу
  (MainWindow.Input.cs), не по всей папке tools/player_trial: файл фичи можно сканировать
  один; в самом файле неиспользуемых пересылок не нашлось (unused forwarders 0).

## Пропущено

- Нет. Тесты с новыми фактами не требовались (п. 7 брифа); гит не трогал, файлы вне списка
  разрешённых не менялись.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка in3): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2454 (2374 факта и 80 строк проверок с данными; новых фактов нет), отказов 0.
- Три новых типа прочитаны целиком. Сверка строк (split_norm.cjs, префикс `window.`): из 468 строк кода старого файла не найдено в новых 16, и все объяснены: заголовки шести методов, ставших переходниками, четыре строки со статическими членами окна (`VoiceQuestionStep`, `NoGestureTargets`, `GestureSceneMissingText`) и с двумя вызовами `StepSpeedVoice`, три строки с открытой доступностью.
- Сверка отступов (pairs_norm.cjs) по пяти файлам: 0 пар, изменившихся только пробелами; в четырёх частях окна правки только сменой модификатора в девяти строках.
- Размеры новых файлов в норме: 107, 97 и 77 строк кода.
- Ожидание ведущего 150-175 строк кода в части ввода не сбылось: факт 224, норма не достигнута. Остаток: около 80 строк явных реализаций шести поверхностей (запрещены брифом: на их заглушках построены тесты типов), около 40 строк полей окна, остальные переходники. Нужно отдельное решение ведущего: поверхности переходником отдельного типа.
- Состояние тика жестов осталось полями окна (в одном процессе тесты создают несколько окон), подтверждено чтением.
- Расход: один исполнитель, 43 вызова, около 1,22 миллиона токенов.
