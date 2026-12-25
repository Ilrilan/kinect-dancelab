# T111f7h: поверхность переключения оформления отдаёт операции, а не элементы экрана

Дата: 2026-12-26

## План

1. Прочитать файлы из брифа.
2. Новый файл `tools/player/MainWindow.ModeView.cs`.
3. Интерфейс `IUiModeSwitchHost` и тело `SetUiMode` (UiModeSwitcher.cs).
4. Переходник `InputWindowHost.cs`.
5. Тесты `UiModeSwitcherTests.cs`.
6. Проверки: git grep, полный прогон copy_check.sh.

## Прогресс

- Создан отчёт.
- Прочитаны: UiModeSwitcher.cs, InputWindowHost.cs, UiModeSwitcherTests.cs, MainWindow.Settings.cs.
- Замечание к брифу: в код-блоке контракта 14 членов интерфейса (проза говорит «пятнадцать»);
  разбор п. 4 («3 как было + 2 как были + остальные девять») и списки вызовов тестов сходятся
  к 14. У окна 10 членов (проза говорит «одиннадцать»). Идём по код-блокам контракта.
- Создан tools/player/MainWindow.ModeView.cs: 10 членов (ApplyInputMode, ShowModeShell,
  ResetModeBox, ApplyModeLayout, ModePauseScreensOpen, HideGameOverlays, SetModeTrackTitle,
  SetModeCamera, RelabelModeRing, RefreshModeForms).
- UiModeSwitcher.cs: интерфейс заменён на 14 членов, тело SetUiMode переведено на операции,
  прежние комментарии у тех же операций, убраны опустевшие using (WPF-типы из файла ушли).
- InputWindowHost.cs: явная реализация IUiModeSwitchHost заменена на 14 однострочников,
  остальные интерфейсы переходника не тронуты.
- UiModeSwitcherTests.cs: HostStub заменён записывающим (Calls, ModesSeenByInput), шесть
  тестов вместо прежних шести; InputWindowHostTests.cs не тронут.
- Дальше: git grep проверки, полный прогон copy_check.sh.

## Итог (2026-12-26)

### Сделано
- Поверхность IUiModeSwitchHost: 29 членов до (элементы экрана, классы видов, переходник ввода)
  после 14 членов (только значения и операции; код-блок контракта, в прозе брифа «пятнадцать»).
- Новый файл tools/player/MainWindow.ModeView.cs, 10 членов окна: ApplyInputMode, ShowModeShell,
  ResetModeBox, ApplyModeLayout, ModePauseScreensOpen, HideGameOverlays, SetModeTrackTitle,
  SetModeCamera, RelabelModeRing, RefreshModeForms (в прозе брифа «одиннадцать»). Тела слово
  в слово из прежнего SetUiMode, прежние комментарии при перенесённых строках сохранены.
- InputWindowHost.cs: секция IUiModeSwitchHost заменена на 14 однострочников; UiMode, ModeScene,
  ClosePauseCameraScreens, PauseScreensClosedByWindow как были, остальные девять пересылают
  в методы окна; другие интерфейсы переходника не тронуты.
- Порядок операций в SetUiMode прежний, поведение не изменилось.
- Поиск 1 (элементы экрана в UiModeSwitcher.cs): пусто.
- Поиск 2 (IUiModeSwitchHost): 4 файла, как ожидалось: UiModeSwitcher.cs 4, InputWindowHost.cs 17,
  UiModeSwitcherTests.cs 15, InputWindowHostTests.cs 2.
- Шесть тестов вместо прежних шести: SameMode_DoesNothing, GameMode_AppliesOperationsInOrder,
  SceneMode_InGame_ResetsModeBoxAfterShell, PauseScreensClosedByWindow_OnlyWhenScreensWereOpen,
  DebugMode_AppliesOperationsInOrder, InputMode_SeesNewModeBeforeFirstOperation.
  InputWindowHostTests.cs не менялся.
- Полный прогон copy_check.sh: build exit 0, 0 Warning(s), 0 ошибок; Passed! четыре раза:
  Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480; Failed: 0 везде;
  test exit 0.

### Неверно или неточно
- Проза брифа называет числа «пятнадцать членов» интерфейса, «пятнадцать однострочных
  реализаций», «одиннадцать членов» окна; код-блок контракта содержит 14 членов, разбор п. 4
  («3 + 2 + остальные девять») и списки вызовов тестов сходятся к 14, у окна 10 членов
  по 10 пунктам п. 3. Реализовано по код-блокам контракта.
- Пункт 4 говорит «остальные девять пересылают в одноимённые методы окна»; у пяти из девяти
  имена методов окна отличаются (ShowModeShell, HideGameOverlays, SetModeTrackTitle,
  SetModeCamera, RelabelModeRing, как и задано в п. 3 брифа), пересылка идёт в них.
- Бриф указывает строки 99-127 InputWindowHost.cs; секция реализации фактически 99-128,
  заменена целиком.

### Пропущено
- Нет.


## Первый контур (ведущий, 00:49 мск; время поправлено 26.12.2026 по часам, сначала было написано наугад)

- Сверка с брифом: поверхность `IUiModeSwitchHost` сжата с 29 членов до 14 (три значения: `UiMode`, `ModeScene`, `PauseScreensOpen`; одиннадцать операций); новый `tools/player/MainWindow.ModeView.cs` с десятью членами окна; `InputWindowHost.cs` содержит 14 однострочных реализаций; порядок операций в `SetUiMode` прежний.
- Дифф трёх изменённых файлов и новый файл прочитаны целиком: тела десяти операций совпадают с прежними операторами переключателя слово в слово (проверено построчно: видимость полос и табло, поля трёх панелей, подписи кольца, скорость, масштаб, сброс кадра, строка состояния); решения (какое оформление, сброс списка режимов, шаг после закрытия экранов паузы) остались в переключателе.
- Проверки в копии: сборка 0 предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0.
- Цена решения: прежние шесть тестов переключателя проверяли настоящие элементы экрана (видимость, поля, подпись кольца, округление масштаба, выбранный режим списка); новые шесть проверяют только порядок операций на записывающей заглушке. Действия на настоящих элементах окна возвращаются задачей T111f7h2 (окно без показа, как в остальных проверках строк), до её слияния задача не считается закрытой.
- Неточности брифа: в прозе «пятнадцать членов» и «одиннадцать членов окна», в блоке кода четырнадцать; фраза «одноимённые методы окна» неверна для пяти операций (имена заданы списком пункта 3). Исполнитель пошёл по блоку кода верно.
- Расход: один исполнитель, 19 вызовов, около 0,70 миллиона токенов.
