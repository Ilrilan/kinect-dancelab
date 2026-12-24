# T111f5d2zC: чистка после перевода кнопок, часть 1

Статус: завершена.

## Подтверждено

- Поиск подъёмов: по ASCII-именам трёх событий в tools/player_trial и tests/DanceLab.View.Tests живых `?.Invoke` нет. Все прочие ссылки: только комментарии (MainWindow.Flow.Misc.cs:7,48,58; MainWindow.Flow.Scene.cs:56, файл не из задачи, не тронут), держатели PreGameChrome.Settings.cs:130-131, читатель PreGameChrome.SceneParams.cs:424, подписки FlowMiscButtonsTests.cs:55,134.
- tools/player_trial/PreGameChrome.cs:979-977: сняты объявления SceneParamsSaveRequested и SettingsHoldStepRequested с их комментариями (было около 1092 и 1100).
- tools/player_trial/PreGameChrome.Settings.cs: снято объявление SettingsMethodToggled (было 112-116), в RebuildSettings сняты комментарий «T111f5d2h: подписки...» и два пустых обращения `_ = ...`.
- tools/player_trial/PreGameChrome.SceneParams.cs: снят читатель SceneParamsSaveRequestedKeep (было 420-424).
- tests/DanceLab.View.Tests/FlowMiscButtonsTests.cs: в фактах StepButtons_DeclarePressCommands_NoClickNoGesture и ToggleButtons_DeclarePressCommands_NoClickNoGesture сняты подписки, списки steps/toggles и проверки пустоты; комментарии фактов поправлены (событий больше нет); остальные проверки не тронуты; число фактов файла не изменилось; using System.Collections.Generic стал мёртвым после снятия списков и снят (расширение сверх списка брифа, следствие правки того же файла).
- tools/player_trial/MainWindow.Flow.Misc.cs (было 89-92): комментарий RegisterMiscFlowActions переписан: имена это ключи целей таблицы, тела это методы вида, у мостов путь решает действие; комментарии над отдельными регистрациями не тронуты.
- Мёртвые using сняты: Program.cs (DanceLab.Core.Profiles; по файлу других типов пространства нет), DoubleList.cs (System.Globalization; CultureInfo/NumberStyles используются полными именами, DoubleList.cs:27), сборка прошла.
- tools/player_trial/Input/PointerInput.cs, OnMouseDown: перед VisualTreeHelper.GetParent проверка `node is Visual || node is System.Windows.Media.Media3D.Visual3D`, иначе сразу логический родитель; в комментарий метода добавлена одна фраза про текстовые элементы вроде Run.
- Тест: новый факт RunInside_TextBlockInElementWithPress_MouseDown_GivesCommandNoException в tests/DanceLab.View.Tests/PointerInputElementTests.cs (126 строк кода, до 200, тот же файл); Press-помощник переведён на object (Source события), прежние факты не менялись по поведению. Новых фактов: 1.
- Размеры (locfile.cjs, строки кода), до и после: PreGameChrome.cs 979/977, PreGameChrome.Settings.cs 199/196, PreGameChrome.SceneParams.cs 477/476, MainWindow.Flow.Misc.cs 73/73, Program.cs 111/110, DoubleList.cs 26/25, PointerInput.cs 81/83, FlowMiscButtonsTests.cs 136/129, PointerInputElementTests.cs 104/126. Ни один файл не превысил 200 и свой прежний размер.
- Проверка копии `bash /c/work/dancelab/.pm/copy_check.sh s52-zc f5d2zc`, второй прогон: build exit 0, test exit 0; Core 984 (982 passed, 2 skipped), Capture 93, Voice 23, View 1329, отказов 0. Совпало с ожиданием брифа, включая View 1329 = 1328 + 1 новый факт.
- Не тронуты: RecommendationOpened (PreGameChrome.cs около 934), запрещённые брифом файлы, спеки, git, личные данные.

## Неверно или неточно

- PointerInput.cs:82: Visual3D живёт в System.Windows.Media.Media3D, а не в System.Windows.Media; буквальная проверка `node is Visual3D` из брифа не собирается (CS0246, первый прогон copy_check упал: build exit 1). Переписано на полное имя `System.Windows.Media.Media3D.Visual3D`, после чего проверка зелёная.
- Первые замеры размеров locfile.cjs шли без cd и мерили основную папку; повторены в копии, в отчёте числа копии. Основная папка не менялась.

## Пропущено

- нет
