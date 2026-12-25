# T111f8sl8: дробление tools/player_trial/Features/SettingsFeature.cs

Дата: 2026-12-25. Копия: C:/work/dancelab-wt/sl8-settingsfeature. Бюджет: 70 вызовов, 40 минут.

## Ход работы

- Брифы прочитаны (общий и частный). Отчёт создан.
- Исходный файл прочитан целиком: 362 строк кода (счётчик подтверждает).
- Выяснено: обёртки в MainWindow.Settings.cs зовут Frozen, CreateDarkButtonStyle,
  CreateDarkComboBoxStyle, CreateDarkComboBoxItemStyle, ApplyPlayArea, ApplyFullScreen,
  ApplyTuning, MethodsMask, ApplyMethodToggle; TutorialFeature зовёт MethodsMask через
  ISettingsActions. Публичная и внутренняя поверхность SettingsFeature сохраняется,
  тела переносятся в новые типы, методы остаются обёртками.

## Перечень сущностей (по коду исходного файла)

| Сущность | Обязанность | Члены (строки) | LOC | Зависимости | Новый файл / тип |
|---|---|---|---|---|---|
| Тёмные стили WPF | заморозка кисти, тёмная кнопка, тёмные ComboBox и ComboBoxItem из XAML-строк | Frozen (174-178), CreateDarkButtonStyle (223-271), CreateDarkComboBoxStyle (283-363), CreateDarkComboBoxItemStyle (372-405) | ~166 | WPF; кисти RingIdle/Text для кнопки (в новый тип параметрами) | Features/SettingsStyles.cs, internal static SettingsStyles |
| Оформление окна | размеры игровой площади по PlayArea.Layout, полный экран | ApplyPlayArea (183-189), ApplyFullScreen (196-214) | ~26 | ISettingsHost (чтение в момент вызова), PlayArea.Layout | Features/SettingsWindowChrome.cs, internal sealed SettingsWindowChrome(ISettingsHost) |
| Остаток в исходном файле | интерфейсы ISettingsView/ISettingsHost/ISettingsActions, маппинг членов host, применение настройки к ходам | ApplyTuning (415-452), MethodsMask (455-465), ApplyMethodToggle (471-491), поля и маппинг (108-160), конструктор (166-171), обёртки над вынесенными методами | ~165 | ISettingsHost, ISettingsView, TuningStore, cardFactory | остаётся Features/SettingsFeature.cs |

- Не выносится: ApplyTuning/MethodsMask/ApplyMethodToggle связаны взаимно (ApplyMethodToggle
  зовёт ApplyTuning, ApplyTuning зовёт MethodsMask) и раздают настройку всем устройствам
  через host: это ядро фичи, отдельного узкого куска внутри нет.
- Новых типов два (лимит четыре соблюдён).

## Что сделано

- Features/SettingsStyles.cs (новый, internal static SettingsStyles): Frozen,
  CreateDarkButtonStyle(Brush ringIdle, Brush text), CreateDarkComboBoxStyle(),
  CreateDarkComboBoxItemStyle(). Тела перенесены слово в слово; у кнопки кисти подаются
  параметрами (раньше фича читала RingIdle/Text через ISettingsHost), DependencyProperty-алиасы
  развёрнуты в Control.BackgroundProperty и т.п. (разрешённая смена доступа к приватным членам).
- Features/SettingsWindowChrome.cs (новый, internal sealed SettingsWindowChrome(ISettingsHost)):
  ApplyPlayArea(), ApplyFullScreen(bool on). Тела слово в слово; члены окна читаются через
  ISettingsHost в момент вызова, как раньше.
- Features/SettingsFeature.cs переписан: интерфейсы ISettingsView/ISettingsHost/ISettingsActions
  и ApplyTuning/MethodsMask/ApplyMethodToggle без изменений; бывшие методы стали обёртками
  прежних имён и сигнатур (Frozen, ApplyPlayArea, ApplyFullScreen, CreateDarkButtonStyle,
  CreateDarkComboBoxStyle, CreateDarkComboBoxItemStyle); убраны ставшиеся невостребованными
  приватные маппинги (normalMaxWidth, playArea, MaxWidth/MaxHeight/WindowStyle/ResizeMode/
  WindowState, DependencyProperty-алиасы). Конструктор прежний, добавлена инициализация поля
  windowChrome. Методы длиннее 80 строк нет (ApplyTuning 38).
- Тесты: tests/DanceLab.View.Tests/SettingsStylesTests.cs (4 факта),
  tests/DanceLab.View.Tests/SettingsWindowChromeTests.cs (4 факта). Прежние тесты не тронуты.
- Размеры (счётчик locfile.cjs, до -> после): SettingsFeature.cs 362 -> 168; SettingsStyles.cs
  0 -> 167; SettingsWindowChrome.cs 0 -> 48; SettingsStylesTests.cs 0 -> 75;
  SettingsWindowChromeTests.cs 0 -> 73.
- Запущена проверка copy_check.sh sl8-settingsfeature T111f8sl8 (полная сборка и все тесты).

## Проверка

- copy_check.sh sl8-settingsfeature T111f8sl8: build exit 0, test exit 0, все Passed!:
  - DanceLab.Core.Tests: Passed 1053, Failed 0
  - DanceLab.Capture.Tests: Passed 93, Failed 0
  - DanceLab.Voice.Tests: Passed 22, Failed 0
  - DanceLab.View.Tests: Passed 1627, Failed 0
- Число тестов DanceLab.View.Tests: до 1619, после 1627, рост +8 равен числу новых фактов
  (4 в SettingsStylesTests, 4 в SettingsWindowChromeTests; прежние тесты не менялись).

## Сделано

- Вынесены две сущности из SettingsFeature.cs: тёмные стили WPF -> Features/SettingsStyles.cs
  (internal static SettingsStyles), оформление окна (площадь, полный экран) ->
  Features/SettingsWindowChrome.cs (internal sealed, ISettingsHost в конструкторе).
- SettingsFeature.cs: 362 -> 168 строк кода; публичные и внутренние имена и сигнатуры не
  менялись, методы остались обёртками, поведение не менялось, методы длиннее 80 строк нет.
- Новые тесты: SettingsStylesTests.cs (4 факта), SettingsWindowChromeTests.cs (4 факта).
- Таблица размеров выше; проверка зелёная (см. выше).

## Неверно или неточно

- Нет. Единственное отступление от формы: у SettingsStyles.CreateDarkButtonStyle кисти подаются
  параметрами (в брифе разрешено: смена доступа к приватным членам), поэтому новый метод имеет
  сигнатуру (Brush, Brush); обёртка в SettingsFeature сохранила прежнюю сигнатуру без параметров.

## Пропущено

- Нет.
