# T111f8sl38: GameChrome.cs, разбор остатка по частям класса

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/sl38-gamechrome-parts (ветка sl38-gamechrome-parts).
Частный бриф: .pm/briefs/split/T111f8sl38.md. Тип: механический перенос групп в partial-файлы,
новых типов и тестов нет. Цель: GameChrome.cs не больше 200 строк кода.

## План по брифу

- GameChrome.PauseMenu.cs: группа меню паузы.
- GameChrome.Layout.cs: размер окна и скрытие наложений.
- GameChrome.Overlays.cs: только если после двух файлов остаток больше 200 строк кода:
  пересылки к подвидам наложений (отсчёт, таблетки, индикатор позы).

## Ход работы

- Прочитан исходный GameChrome.cs (270 строк кода) и таблица остатка из отчёта T111f8sl34.
- Перенесены группы (слово в слово, только шапки файлов, using и объявления namespace/класса
  добавлены): PauseMenu (пауза и таблетка, планшет меню паузы, его открытие и подсказка,
  PauseMenuRoot; 25 строк кода), Layout (поля размера окна, SetWindowSize, HideAllOverlays;
  23 строки кода). Названных в брифе пересылок наложений (19 строк кода) не хватило до 200:
  остаток был бы 203, поэтому в Overlays.cs дополнительно перенесены пересылки к подвиду
  FinalResultsView (_finalCard, FinalShown, ShowFinal): тоже пересылки к подвидам наложений.
- split_check: первый прогон missing 4 (в Overlays.cs забыт ShowPrepare), после добавления
  missing 0; surplus 34: только шапки новых файлов, using, namespace и объявления класса.
- dead_fwd2.cjs по девяти партиал-файлам GameChrome: classes 1; unused forwarders 0.
- Сборка и тесты: copy_check sl38gcp нашёл 2 ошибки сборки в чужих файлах (DuoDemoMatchKind);
  проверка на предсуществование: все файлы с этим типом байт-в-байт равны основной папке
  (diff -q), в моих четырёх файлах имени нет; прямые dotnet build вне copy_check в этой
  среде не работают (не резолвит nuitrack), поэтому сравнение состояний сделано по
  источникам, а не прогоном.

## Проверка

- split_check (GameChrome.cs до правки против четырёх файлов после): missing 0; surplus 34: 
  только шапки новых файлов, строки using, namespace и объявления класса.
- dead_fwd2.cjs по девяти партиал-файлам GameChrome: classes 1; unused forwarders 0
  (снимать строк не пришлось).
- copy_check (bash /c/work/dancelab/.pm/copy_check.sh sl38-gamechrome-parts sl38gcp):
  сборка решения exit 1: ровно 2 ошибки, обе в файлах вне задачи (см. «Неверно»), 0 предупреждений.
  Тесты: Voice.Tests Passed! 22 (skipped 1), Core.Tests Passed! 1081 (skipped 2),
  Capture.Tests Passed! 93; View.Tests не запускался: PlayerTrial не собрался (test exit 1).

## Сделано

Перенос по частям класса, слово в слово; имена, сигнатуры и доступность не менялись;
код других файлов не менялся; csproj не тронут (новые .cs подхватываются глоабом).

| Файл | Содержимое (группа, члены) | Строк кода |
|---|---|---|
| tools/player_trial/GameChrome.cs | фасад, корень сборки, полосы, зоны, ракурсы, ожидание позы | было 270, стало 195 |
| tools/player_trial/GameChrome.PauseMenu.cs | меню паузы: pauseMenu, _pausePaused, _pauseMenuRequested, PauseMenuRoot, SetPaused, UpdatePausePill, SetPauseMenu, SetPauseMenuHint (25 строк) | 37 |
| tools/player_trial/GameChrome.Layout.cs | размер окна и скрытие наложений: _windowWidth/_windowHeight, SetWindowSize, HideAllOverlays (23 строки) | 29 |
| tools/player_trial/GameChrome.Overlays.cs | пересылки к подвидам наложений: _finalCard, PrepareTextElement, ShowPrepare, StopPoseHoldVisible/Seconds/Root, PreviewRoot, ShowVoicePhrase, StopPoseSecondsLeft, SetStopPoseHold, ShowCountdown, ShowFinal, FinalShown (23 строки) | 31 |

Новых типов и новых тестов нет (перенос без сущностей, по брифу); числа тестов задачей
не менялись. Имена файлов проверены поиском до создания: GameChrome.PauseMenu/Layout/Overlays
в проекте не встречались. Копия: C:/work/dancelab-wt/sl38-gamechrome-parts.

## Неверно или неточно

- «Сборка без ошибок и все тесты зелёные» не подтверждено: ветка sl38-gamechrome-parts
  не собирается до и независимо от моих правок. Ровно 2 ошибки: MainWindow.cs(345,35)
  CS0052 и Regression/DuoLoginHeadAnswersRegression.cs(210,31) CS0246 на типе
  DuoDemoMatchKind: enum объявлен private в MainWindow (строка 336), поле
  duoDemoMatchKind internal (строка 345, комментарий «internal: Regression/
  DuoLoginProfilesRegression (T111f8sr)»): чужой недоведённый шаг T111f8sr в базе ветки.
  Правка чужого файла брифом запрещена. Нужно ведущему: private enum → internal enum
  (и проверка Regression-ссылок), после чего прогнать View.Tests.
- Из-за этого DanceLab.View.Tests не прогнан: «прежние числа тестов» не сняты
  (Core 1081 и Voice 22 отличаются от отчёта sl34: в базе ветки есть чужие более новые
  тесты; моей задачей тесты не добавлялись).
- В названный брифом список Overlays.cs (отсчёт, таблетки, индикатор позы) добавлены
  4 строки пересылок к FinalResultsView (_finalCard, FinalShown, ShowFinal): названных
  19 строк кода не хватало (остаток был бы 203 > 200); это тоже пересылки к подвидам
  наложений, текст не менялся. С ними остаток 195.

## Пропущено

- Прогон DanceLab.View.Tests (заблокирован чужой ошибкой сборки, см. выше). Остальное: нет.

## Итог ведущего (первый контур)

- Сравнение строк: старый файл (снимок 20249f08, 270 строк кода) против четырёх файлов, не найдено 0; лишних 34, это шапки файлов и объявления класса. Неиспользуемых пересылок по проекту 0. Размеры: GameChrome.cs 195, PauseMenu 37, Layout 29, Overlays 31.
- Чужие файлы не менялись: в разнице копии только GameChrome.cs и три новых файла.
- Сборка и тесты вида в копии не подтверждены из-за поломки базы (перечисление DuoDemoMatchKind осталось закрытым при открытом поле, задача T111f8sr10). Починка выделена в задачу T111f8fx1, общая проверка всей сборки после неё.
