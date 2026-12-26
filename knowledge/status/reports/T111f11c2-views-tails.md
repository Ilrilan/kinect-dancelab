# T111f11c2: хвосты задачи видов (кнопка полосы, комментарии, лишний метод, факт индикатора)

Дата: 2026-12-26
Статус: готово

## Сделано

Копия: C:/work/dancelab-wt/f11c2, ветка f11c2. Не коммитила, git только status.

1. BandItem без мёртвого обработчика (tools/player/BandItem.cs): конструкторы заменены на
   BandItem(string text, bool selected = false, bool isTarget = true) и
   BandItem(string text, FrameworkElement? view, bool selected = false); свойство Click,
   все строки Click = (включая Click = null в командных конструкторах) и using System убраны.
   Докстринги структуры, обоих конструкторов и свойств Kind/Target переписаны: кнопка несёт
   команду (мышь и жест ведёт таблица переходов) либо не несёт ничего (пустой слот ряда,
   подпись, выключенная стрелка соседнего исполнения), своего обработчика нет с T111f11c.
   Докстринг SetBand в tools/player/Band.cs: упоминание Gesture.SetAction и «кнопка с
   действием работает как раньше» убраны, добавлено «кнопка без команды не получает ни
   команды, ни обработчика (T111f11c)».
2. Вызовы `new BandItem(..., null)` переведены: tools/player/RecordCardRow.cs (38, 51, 52, 54),
   тесты BandTests (56-58, 85-86, 93-94), BandFrameTests (94, 149), ContentRowsTests (85-87, 94),
   BandCommandTests (100, 116, 123); два утверждения Assert.Null(...Click) в BandCommandTests
   (132, 140) убраны, остальные проверки фактов на месте. Поиск `new BandItem(` по tools и
   tests: других вызовов со старыми конструкторами нет.
3. Устаревшие комментарии про снятый мост: tools/player/Input/GestureInput.cs (72),
   tools/player/GestureController.cs (361), шапки FlowLoginButtonsTests (3-5),
   FlowProfilesButtonsTests (3-4), FlowRecordButtonsTests (3), LayoutBandTests.Helpers (20),
   LayoutFitsScreen (26), FlowSceneButtonsTests (5-7), RecordCardCommandTests (3),
   SettingsSwitchesScreenTests.Pages (35), BandCommandTests (3-4). Смысл везде: у кнопки
   с командой нет ни жест-действия, ни своего обработчика, мышь и жест ведёт таблица
   переходов; «элементы с Gesture.Action» заменены на «кнопки без команды». Дополнительный
   поиск `Gesture\.` по tools и tests: других устаревших упоминаний Gesture.SetAction /
   Gesture.GetAction / Gesture.Action / Gesture.cs нет; остались только фразы «с источником
   Gesture» (FlowLoginButtonsTests 168, FlowProfilesButtonsTests 189, GestureInputPagingTests 47),
   это имя источника ввода, а не мост, оставлены.
4. Мёртвый метод: tests/DanceLab.View.Tests/GestureTargetsTree.cs, RecordSpeedExceptions и
   константа RecordSpeedStepCount убраны целиком (константа использовалась только внутри
   метода, вызовов RecordSpeedExceptions по grep нет).
5. Факт индикатора: tools/player/PreGameChrome.Header.cs добавлено
   internal Visibility VoiceBoxVisibility => headerView.VoiceBox.Visibility; с докстрингом
   по образцу соседнего. tests/DanceLab.View.Tests/SettingsSwitchesScreenTests.Voice.cs:
   факт переименован в MicrophoneButtonAndBox_VisibleOnAllPreGameScreensExceptLoginAndMenu,
   добавлена проверка chrome.VoiceBoxVisibility с тем же ожиданием, докстринг дописан.
6. Длина: tests/DanceLab.View.Tests/GameChromeCommandsTests.cs сокращён 201 -> 198 строк кода
   (три пары Assert.Equal вида/цели слиты в кортежные проверки по образцу строки 112, проверок
   не потеряно).

Прогоны:
- copy_test.sh f11c2 f11c21 view: сборка тестов без ошибок и предупреждений (0 Warning(s),
  0 Error(s)), но фильтр тестов в скрипте сломался («Invalid Condition 'FullyQualifiedName~'»)
  и выполнил 0 тестов, поэтому строку Passed!/Failed! скрипт не дал.
- dotnet test по csproj на этой машине падает на сборке DanceLab.Capture.Nuitrack
  (не находится nuitrack.net, окружение), поэтому прогнано напрямую:
  dotnet vstest tests/DanceLab.View.Tests/bin/Debug/net48/DanceLab.View.Tests.dll:
  «Пройден! : не пройдено 0, пройдено 2507, пропущено 0, всего 2507».
- Строки кода (locfile): GameChromeCommandsTests.cs 198, SettingsSwitchesScreenTests.Voice.cs 51,
  BandItem.cs 50 (предел 200 соблюдён).
- git status: изменены 22 файла (список выше) плюс этот отчёт.

## Неверно или неточно

- Сборка всего решения dotnet build DanceLab.sln: 19 ошибок и 1 предупреждение, все
  в src/DanceLab.Capture.Nuitrack: не резолвится ссылка nuitrack.net (MSB3245), дальше
  каскад CS0246 по типам nuitrack. Файлы задачи этого проекта не касаются; ожидание брифа
  «решение без ошибок и предупреждений» на этой машине не подтвердил, причина окружение
  (Nuitrack SDK), не правки.
- Бриф называл строкой 47 RecordSpeedBandTests.cs? Нет, этот файл в брифе не упомянут, но
  сборка нашла там Assert.Null(items[i].Click): тот же мёртвый доступ к снятому свойству,
  что и в BandCommandTests. Строку убрал (факт и его остальные проверки сохранены,
  смысл перенесён в комментарий к соседней строке). Это выход за перечисленный список
  файлов, вынужденный: без него тесты не собираются.

## Пропущено

- Ничего из пунктов брифа 1-5. За пределами отчёта код и спеки не трогала, окно игры
  не запускала, git не трогала.

## Первый контур (ведущий, 26.12.2026 08:38)

Дифф против e3da4672 прочитан целиком, 22 файла: у `BandItem` остались конструкторы кнопки без команды (с надписью и со своим содержимым) и два конструктора с командой, параметра-обработчика и свойства `Click` нет, `using System;` снят; вызывающие места в `RecordCardRow.cs` и пяти файлах тестов переведены; докстринги `Band.SetBand`, `GestureInput.Activated`, `GestureController.ActivateTarget` и шапки девяти файлов тестов говорят текущую правду; `RecordSpeedExceptions` с константой `RecordSpeedStepCount` сняты; доступ `VoiceBoxVisibility` добавлен, факт проверяет кнопку и блок по всем экранам; `GameChromeCommandsTests.cs` 198 строк кода. Прогон всех тестов окна исполнителем: 2507 из 2507. Исполнитель: 44 вызова, около 10 минут.

Замечания по комментариям (правка после второго контура, код не меняется):

1. `tools/player/PreGameChrome.Header.cs`, докстринг `VoiceBoxVisibility`: голос, выключенный в настройках, прячет только кнопку (`UpdateVoiceButtonVisibility`), блок индикатора остаётся; строка скопирована с соседнего доступа и говорит неверно.
2. `tests/DanceLab.View.Tests/LayoutBandTests.Helpers.cs` (строка 20) и `LayoutFitsScreen.cs` (26): вместо «элементы с Gesture.Action» написано «кнопки без команды», смысл искажён; правило сбора целей: видимые доступные кнопки без `Tag` «no-gesture» и некнопочные элементы с объявленной командой.
3. `tests/DanceLab.View.Tests/FlowSceneButtonsTests.cs`, шапка (строки 5-10): фраза «не даёт кнопке с командой ни команды вида, ни обработчика» читается неверно; там же устаревшее «кнопки полосы высоты остались действиями» (они объявляют команды с T111f5d2z2).

Сборка всего решения в копии не подтвердилась по причине окружения: в копии нет сборки nuitrack.net (проект `DanceLab.Capture.Nuitrack`, 19 ошибок разрешения ссылки), задача эти файлы не трогала; сборка решения в основной папке делается после влива.
