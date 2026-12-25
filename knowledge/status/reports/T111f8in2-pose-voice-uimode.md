# T111f8in2: часть окна «ввод», шаг 2 (поза для жеста, голос, режим экрана)

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/in2-voice-ui (ветка in2-voice-ui).
План: замерLOC, разбор MainWindow.Input.cs, вынос GesturePosePicker, VoiceGate, UiModeSwitcher,
переходники в окне, тесты, самопроверки, полная проверка.

## Сделано

- Замер до: MainWindow.Input.cs 577 строк кода (locfile.cjs).
- Прочитаны: исходник целиком, facts-input-members.md (G1, G4, G5), образцы EdgePagerDriver.cs
  и GestureTargetScannerTests.cs.

Сущности (разведка facts-input-members, строки там старые; имена актуальные):

| Сущность | Обязанность | Члены | Зависит | Файл | Тип |
|---|---|---|---|---|---|
| GesturePosePicker | поза человека для жестов: ближайший, место, пикер | NearestPoseForGestures, GestureDuoSlotViews, поле gestureMenuSec | session, preGame (вход), duoSlotChoosing/Creating, loginSlots, attemptSlots, gestureMenuSlots, duo, gesturePersonId, stage, статики NearestUserId, CollectBodySpots | Features/GesturePosePicker.cs | internal sealed |
| VoiceGate | голосовой канал: разрешение, индикатор, переключение, команда | UpdateVoice, OnVoiceStatusChanged, ToggleVoice, OnVoiceCommand | voiceFrozen, uiMode, stage, preGame (экран, SetVoice), paused, countdownRemaining, journal, inputOptions.Microphone, voice, voiceInput | Features/VoiceGate.cs | internal sealed |
| UiModeSwitcher | переключение оформления | SetUiMode | uiMode, inputOptions.Mode, mode, modeBox, bars, hudPlate, game, ghost, views, duoViews, videoPanel, ghostPanel, ringButtons, currentCamera, speedFactor, zoomSlider, opts, preGame.Root, playRoot, ApplyStage, ClosePauseCameraScreens, PauseScreensClosedByWindow, UpdatePlayButton, UpdateCardViewCamera, статике GameTrackTitle, TitleEntry, AngleButtonLabel, follower, SetStatus | Features/UiModeSwitcher.cs | internal sealed |

Остаётся в исходном файле: UpdateGestures (склейка, следующий шаг), мосты LegacyVoiceCommand и
StepSpeedVoice (T111f4k), регистрация действий и условий, ReadFlowState, AnswerHead,
OnGestureActivated, CollectPauseGestureTargets/CollectGestureTargets (переходники шага 1),
AnswerHead, поля окна и явные реализации поверхностей.

- Три типа созданы: Features/GesturePosePicker.cs (78 строк кода), Features/VoiceGate.cs (69),
  Features/UiModeSwitcher.cs (105). Тела перенесены слово в слово, менялись только обращения
  к членам окна (host.-члены) и строки using/заголовки. Поверхности: IGesturePoseHost (14),
  IVoiceGateHost (13), IUiModeSwitchHost (29 членов). Запись фона окна осталась в окне одной
  строкой после вызова типа, как в брифе.
- Окно: класс реализует три новые поверхности явно; переходники с прежними именами и
  доступностью: NearestPoseForGestures, GestureDuoSlotViews (закрытые), UpdateVoice,
  OnVoiceStatusChanged, ToggleVoice (закрытые), OnVoiceCommand, SetUiMode (internal);
  ленивые экземпляры трёх типов. Поле gestureMenuSec переехало в GesturePosePicker.
  Члены окна под новые типы не открывал: все явные реализации внутри partial-класса,
  private/internal у членов окна не менялись (список открывать не потребовалось).
- Рефлексия по полям (шаг 5 брифа): grep GetField по gestureMenuSec/voice/uiMode/gesturePersonId
  в tests и tools пуст, правок чужих тестовых файлов не потребовалось.
- Тесты: GesturePosePickerTests 6 фактов, VoiceGateTests 6, UiModeSwitcherTests 6 (18 новых;
  прицельный прогон: 18 пройдено, 0 не пройдено).
- dead_fwd2 до: 3 unused (мой файл: UpdatePauseEdgePager, шаг 1; чужие: PreGameChrome.Card.cs
  MakeStars, FormatDuration). После: мой файл чист; чужие 2 не тронуты (вне брифа).
- Самопроверка отступов MainWindow.Input.cs: pairs 275, same 8, wsonly 0, differs 9, unpaired 258.
- Размеры после: MainWindow.Input.cs 515 (было 577), новые файлы см. выше; тесты 140/168/158.

Таблица «до и после»:

| Файл | До | После |
|---|---|---|
| tools/player_trial/MainWindow.Input.cs | 577 | 515 |
| tools/player_trial/Features/GesturePosePicker.cs | нет | 78 |
| tools/player_trial/Features/VoiceGate.cs | нет | 69 |
| tools/player_trial/Features/UiModeSwitcher.cs | нет | 105 |
| tests/DanceLab.View.Tests/GesturePosePickerTests.cs | нет | 140 |
| tests/DanceLab.View.Tests/VoiceGateTests.cs | нет | 168 |
| tests/DanceLab.View.Tests/UiModeSwitcherTests.cs | нет | 158 |

MainWindow.Input.cs после задачи 515 строк кода, больше ориентира 380-430: осталось
UpdateGestures (около 120 строк, следующий шаг цепочки), LegacyVoiceCommand (76) и
StepSpeedVoice (26) до T111f4k, регистрация действий и условий (около 130), линза и
журнал нажатий; плюс 66 строк явных реализаций трёх поверхностей, цена явной
реализации окна, как в шаге 1 (EdgePagerDriver и дальше). Полный ответ «необходимо ли?»:
остаток выносится следующими шагами цепочки, внутри этой задачи лимит четыре типа не
достигнут, но три названных брифом типа вынесены, остальное ведёт брифы следующих шагов.

Числа тестов: Core 1085 до и после (2 пропуска, совпадает с брифом), Capture 93 (совпадает),
Voice 22 (1 пропуск, совпадает), View 2395 до (расчёт: 2413 после минус 18 новых фактов)
и 2413 после. Рост View ровно на 18 новых фактов.

Полная проверка copy_check.sh in2-voice-ui in2: build exit 0, строк error 0, четыре строки
Passed! (Core 1085/2 skip, Capture 93, Voice 22/1 skip, View 2413), test exit 0. Отказов нет.

## Неверно или неточно

- Ориентир брифа «MainWindow.Input.cs после задачи около 380-430 строк кода»: фактически 515.
  Причины: в окне остаются UpdateGestures (следующий шаг), LegacyVoiceCommand и StepSpeedVoice
  (до T111f4k), регистрация действий и условий; плюс блок явных реализаций поверхностей (66 строк),
  который бриф требует оставить в окне.
- Факт брифа «разрешение голоса по паузе и отсчёту» в тестах VoiceGate напрямую не наблюдаем:
  настоящий VoiceController без модели и устройства прячет признак allowed за статусом NoModel
  (VoiceStateResolver.Resolve проверяет модель раньше allowed). Проверено смежное: разрешение
  по экранам (Disabled переходит в NoModel), заморозка индикатора, ветка показа фразы на паузе.
- Факт брифа «пауза меняет видимость полос и табло» в UiModeSwitcherTests проверен в части
  нижней полосы (Chrome.Bottom виден в игре, скрыт в отладке, T110y1b): сам метод SetUiMode
  паузу не читает, полосы и табло переключаются по признаку игрового оформления.
- Самопроверка отступов: wsonly 0 (пробельных различий нет); differs 9 это перенесённые
  и заменённые строки тел по смыслу брифа, не пробельные различия.

## Пропущено

- Чужие unused-переходники PreGameChrome.Card.cs (MakeStars, FormatDuration) не тронуты: файл вне
  перечня брифа, замечены dead_fwd2, отмечены для следующих задач.
- Число тестов View «до» взято расчётом (2413 после минус 18 новых), отдельного прогона до правок
  не делала: проверка копии одна, как требует бриф.

## Неверно или неточно

(пополняется)

## Пропущено

(пополняется)

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка in2): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2413 (2395 и 18 новых фактов), отказов 0.
- Тела трёх типов прочитаны (поверхности прочитаны по именам членов и явным реализациям окна). Сверка строк (split_norm.cjs, префикс `host.`): 61 строка старого файла, которых нет в новых, это объявление класса, снятый мёртвый переходник `UpdatePauseEdgePager` и строки тел, где обращения к членам окна прошли через поверхность. Сверка отступов (pairs_norm.cjs): 0 пар, изменившихся только пробелами.
- Отступления исполнителя приняты: ориентир 380-430 строк кода не достигнут (факт 515): в окне остались UpdateGestures, старый маршрут голосовых команд, регистрации и 66 строк явных реализаций трёх новых поверхностей; два факта брифа заменены смежными (разрешение голоса по паузе напрямую не наблюдаемо без модели и устройства; видимость полос при паузе ведёт правило вида, а не переключение оформления).
- Замечание ведущего: каждая новая поверхность добавляет окну по строке на член; следующим шагам этой части выбирать способ с меньшим числом членов поверхности либо переводить читателей.
- Расход: 71 вызов, около 4,37 миллиона токенов.
