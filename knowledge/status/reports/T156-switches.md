# T156. Включатели способов в «Настройках»

## Ход работы

- 05:09 — начато: прочитан бриф, создан отчётный файл. Читаю спеки и код.
- 05:25 — прочитаны: контракт S156 (trial-gesture-menu-confirmation.md), trial-settings.md,
  принципы архитектуры, факты (разделы C-F), TuningSettings/TuningStore, GestureController
  (удержание T154a на месте), PreGameChrome.Settings/Header, VoiceController, wiring окна,
  подсказки, тесты-образцы (GestureHoldTests, GestureHeadTests, SettingsScreenTests,
  LayoutFitsTests), регрессия ui (точка вставки — после блока показа, до F4-отладки).
- 05:50 — код готов, сборка решения 0 ошибок 0 предупреждений.
- 06:00-06:50 — написаны тесты ядра, маски, экрана; прогон решения: 9 падений, все разобраны.
- 07:00-08:05 — исправления: статическая инициализация констант подсказок (GestureHintArmOnly
  читался до присвоения — строки словаря начинались с « · »); тайминги демо-поз в тесте маски
  (стойка перед первым кивком: база головы трекера равна первому кадру; нога 0,30 м против
  порога FootOutMinM 0,25 м; паузы стойкой 60 кадров = 2 с против CooldownSec 0,8); подпись
  строки на экране — отдельный TextBlock, не текст кнопки; ожидание подсказки в контексте меню.
- 08:07 — полный прогон тестов решения: все зелёные. Отчёт составлен.

## Итог

### Сделал (по пунктам брифа)

1. Ядро. `src/DanceLab.Core/Settings/TuningSettings.cs`: шесть логических свойств `Nod`,
   `Shake`, `SideArm`, `Foot`, `CursorHold`, `Voice` (все true по умолчанию — новый полный
   конструктор, одноаргументный сохранил прежний вид), `HasConfirmMethod` (Nod, SideArm,
   CursorHold, Foot или Voice; покачивание не входит); `WithHoldSec` и `StepHold` переносят
   шесть полей. `TuningStore.cs`: чтение и запись в том же JSON camelCase (`nod`, `shake`,
   `sideArm`, `foot`, `cursorHold`, `voice`), отсутствующее поле читается как true, поле не
   логического типа — файл повреждён (Load даёт умолчание, как для holdSec — выбор по букве
   контракта «строгость как у holdSec»), `formatVersion` не меняется (1).
2. Новый `src/DanceLab.Core/Gestures/ConfirmMethods.cs`: маска из пяти логических свойств
   `Nod`, `Shake`, `SideArm`, `Foot`, `CursorHold`, статическое `All` (все включены), `Clone`.
   Один тип для контроллера и проверок.
3. `tools/player_trial/GestureController.cs`: свойство `Methods` (по умолчанию `All`,
   :120). Выключенный способ молчит целиком: кивок — ни нажатия цели, ни FreeNod (сигнал
   nodWasOn ведётся и при выключенном — включение не даёт фантомного нажатия); покачивание —
   без события; вторая рука — без события, без нажатия, без строки side-arm, публичный
   счётчик SideArmConfirmCount не растёт; нога — трекер ноги не обновляется (ни события, ни
   нажатия, ни строки foot); удержание курсора — цель не читается, накопления и нажатия нет,
   строки hold нет.
4. Раздача в окне (все места ниже). При старте и в `ApplyTuning`: `gestures.Methods` собирается
   из пяти полей `tuning`, `voice.VoiceAllowed = tuning.Voice`, `inputOptions.Microphone =
   tuning.Voice && voice.Enabled`, вид получает `SetConfirmMethods` и `SetTuning`.
5. Вид, `tools/player_trial/PreGameChrome.Settings.cs`: блок «Способы подтверждения» — вторая
   страница экрана «Настройки» (по контракту спеки шесть строк в один экран не помещаются;
   проверка компоновки подтверждает), кнопки страниц «›» (страница 1, рядом «−»/«+») и «‹»
   (страница 2); состояние страницы в chrome, экран открывается на первой. Шесть строк
   «подпись + одна кнопка-переключатель вида полосы»; событие `SettingsMethodToggled`
   (метод-enum `SettingsMethod` и новое значение); `SetTuning` обновляет значения на месте
   (открытая страница сохраняется); `ShowSettingsError(string)` показывает ошибку вместо
   сообщения о сохранении, сбрасывается при следующем нажатии (перестройкой экрана);
   аксессоры для проверок: `SettingsPage`, `SettingsMethodsForwardButton`,
   `SettingsHoldBackButton`, `SettingsMethodButton(method)`, `SettingsErrorText`,
   `MethodRows` (подписи), константа ошибки. Проверка компоновки: обе страницы проходят поле
   содержания (0,154-0,733 H) и предел 13 целей — в `SettingsSwitchesScreenTests`
   (в `LayoutFitsTests`/`LayoutBandSceneTests` правок не делал: файлы вне списка брифа).
6. Голос: `VoiceController.cs` — `VoiceAllowed` (по умолчанию true, :107): выключен —
   `ToggleVoice` не действует (одна проверка в `MainWindow.Input.cs`:724; клавиша V и кнопка
   идут через него), слушатель остановлен, статус «выключен» (Off) независимо от модели и
   микрофона; `PreGameChrome.Header.cs` — кнопка микрофона скрывается в `SetVoice` (:78-81)
   и в `UpdateVoiceButtonVisibility` (:50, зовётся из UpdatePlateOffsets после расстановки
   видимости шапки, :222 — иначе Navigation.cs:450 снова показывал бы её при смене экрана;
   Navigation.cs не трогал — файл вне списка), аксессор `VoiceButtonVisibility` (:84).
7. Подсказки: `PreGameChrome.cs` — единственный сборщик `GestureHint(pause, nod, shake)`
   (:147) и `HintTextFor(screen, mask)` (:167); прежние константы стали производными:
   `GestureHintArmOnly` — базовая строка, `GestureHintBand`/`GestureHintPause`/
   `GestureHintFinal`/`GestureHintMenu` — сборки при всех включённых (тексты не изменились,
   тесты на прежние тексты проходят). Селектор `ResolveStatusText` зовёт `HintTextFor`
   (:2671). Вид получает включатели методом `SetConfirmMethods(ConfirmMethods)` — если игроку
   видна подсказка жестов, она пересобирается сразу, особое сообщение экрана не трогается.
8. «Нельзя выключить всё»: в окне, `ApplyMethodToggle` (MainWindow.Settings.cs:343, подписка
   MainWindow.cs:1916): если после переключения `HasConfirmMethod` ложь — настройки не
   меняются и не сохраняются, виду `ShowSettingsError` с константой ошибки; иначе
   `ApplyTuning`, как теперь.
9. Тесты: `tests/DanceLab.Core.Tests/TuningSwitchesTests.cs` (176 строк: круглый проход
   шести полей, имена полей в файле, старый файл без полей — все true, умолчание, таблица
   HasConfirmMethod из 6 случаев, перенос полей копиями, поле неверного типа — умолчание);
   `tests/DanceLab.View.Tests/ConfirmMethodsMaskTests.cs` (450 строк: реальный
   GestureController с демо-позами — выключенные кивок/покачивание/вторая рука/нога/
   удержание не дают ни нажатия, ни события, ни строки ввода, без фантома после включения;
   все включены — как прежде, включая строки журнала);
   `tests/DanceLab.View.Tests/SettingsSwitchesScreenTests.cs` (299 строк: шесть строк
   с текущими значениями, «›»/«‹», событие с методом и значением, SetTuning на месте,
   ошибка и её сброс, компоновка обеих страниц, подсказки — три случая, скрытие кнопки
   микрофона).
10. Регрессия `--regress ui` (`Regression/UiRegression.cs:1138-1225`): экран «Настройки»
    открыт на странице удержания, «›» открывает шесть строк «вкл» с прежней подсказкой;
    нажатие выключает кивок — `gestures.Methods.Nod` ложь, демо-файл пишет `nod:false`,
    подсказка без «Кивок: да»; обратное нажатие — истина; последовательное выключение кивка,
    второй руки, ноги, удержания применяется, на последнем (голос) экран показывает ошибку
    контракта, `tuning.Voice` и голос в файле остаются включёнными; возвращение включателей
    и сброс ошибки. Демонстрационный `data/preview/tuning-demo.json` новых полей не имеет —
    «читается как все включены» покрыто тестом ядра `OldFileWithoutFields_ReadsAllEnabled`
    (в копии каталога `data/` нет — проверено).

### Список мест раздачи включателей в окне (file:line)

- `tools/player_trial/MainWindow.cs:1327` — `gestures.Methods = MethodsMask()` при старте;
- `tools/player_trial/MainWindow.cs:1328` — `preGame.SetConfirmMethods(gestures.Methods)` при старте;
- `tools/player_trial/MainWindow.cs:1329` — `preGame.SetTuning(tuning)` при старте (значения
  экрана настроек и включатели вида из файла; прежде SetTuning при старте не звался вовсе);
- `tools/player_trial/MainWindow.cs:1821` — `inputOptions.Microphone = tuning.Voice` при старте;
- `tools/player_trial/MainWindow.cs:1852` — `voice.VoiceAllowed = tuning.Voice` при старте
  (после подписки StatusChanged — статус дойдёт до шапки);
- `tools/player_trial/MainWindow.cs:1916` — подписка `preGame.SettingsMethodToggled += ApplyMethodToggle`;
- `tools/player_trial/MainWindow.Settings.cs:290` — `gestures.Methods = MethodsMask()` в ApplyTuning;
- `tools/player_trial/MainWindow.Settings.cs:291` — `voice.VoiceAllowed = tuning.Voice` в ApplyTuning;
- `tools/player_trial/MainWindow.Settings.cs:292` — `inputOptions.Microphone = tuning.Voice && voice.Enabled`;
- `tools/player_trial/MainWindow.Settings.cs:309-310` — `SetConfirmMethods` и `SetTuning` в ApplyTuning;
- `tools/player_trial/MainWindow.Settings.cs:326` — `MethodsMask()` (пять полей настройки);
- `tools/player_trial/MainWindow.Settings.cs:343` — `ApplyMethodToggle` (правило «нельзя выключить всё»).

### Тексты на экране

- Страница 1: «Удержание позы и жеста», значение «2,5 с», полоса «−» «+» «›».
- Страница 2: заголовок «Способы подтверждения»; строки (подпись + кнопка «вкл»/«выкл»):
  «Кивок», «Покачивание головой», «Вторая рука в сторону», «Нога», «Удержание курсора»,
  «Голос»; полоса «‹». Ошибка (вместо сообщения о сохранении): «Должен остаться включённым
  хотя бы один способ сказать „да“» — по словарю контракта S156.
- Подсказки: все включены — прежние («Рука: наведите на кнопку · Кивок: да · Покачивание:
  нет и назад», в меню и паузе — «… · Покачивание: нет»); выключен кивок — без «Кивок: да»;
  выключены кивок и покачивание — «Рука: наведите на кнопку». Новые способы в подсказках
  не называются, как прежде.

### Прогнал

- Сборка: `dotnet build C:/work/dancelab-wt/t156/DanceLab.sln -v q -nologo
  -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`
  — 0 ошибок, 0 предупреждений.
- Тесты: `dotnet test C:/work/dancelab-wt/t156/DanceLab.sln --no-build -p:NuitrackNet=…` —
  одним вызовом: DanceLab.Core.Tests 503 пройдено / 2 пропущено; DanceLab.View.Tests
  469 пройдено / 0 не пройдено; DanceLab.Capture.Tests 57 пройдено; DanceLab.Voice.Tests
  9 пройдено / 1 пропущено. Не пройденных 0.
- Промежуточные прогоны по ходу правок: 9 падений (статические константы подсказок,
  тайминги демо-поз, подпись строки, контекст подсказки) — все устранены, финальный прогон
  зелёный.

### Не подтвердил / проблемы

- Регрессии с окном не запускал по брифу (`--regress ui` правлен, но не гонялся) — набор
  прогонит ведущий проект; шаги написаны по образцам существующих шагов той же регрессии.
- Правку видимости кнопки микрофона нельзя было сделать только в `SetVoice`: расстановку
  видимости шапки ведёт `PreGameChrome.Navigation.cs:450` (файл вне списка брифа) и она
  перебивала бы скрытие при каждой смене экрана. Сделано в разрешённых файлах: `SetVoice`
  скрывает кнопку и `UpdateVoiceButtonVisibility` (PreGameChrome.Header.cs) повторяет скрытие
  в том же проходе разметки сразу после SetBreadcrumbs. Поведение Navigation.cs не менялось.
- `SetTuning` при старте прежде не вызывался окном вовсе (значение из файла попадало на
  экран настроек только после первого «−»/«+»). По брифу (п. 4: «при старте … голос получает
  выключатель», п. 5: «SetTuning обновляет значения») добавил вызов в блок начального чтения
  — это же устраняет прежний пробел показа удержания на экране настроек.
- Имя выключателя голоса в брифе названо «(`Allowed` по умолчанию true)» — в
  `VoiceController` уже есть `SetAllowed` (список экранов S84). По букве контракта имя
  свойству не предписано; назвал `VoiceAllowed`, чтобы не путать с allowed-экранов.
- Проверку компоновки вписал в новый тест экрана, а не в `LayoutFitsTests`/
  `LayoutBandSceneTests` (файлы не входят в список правок брифа).
