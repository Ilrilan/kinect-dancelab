# T111f8sr14: UiRegression.cs, часть 4 (предложение показа, экран «Настройки»)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/sr14-ui-four
Исходник: tools/player_trial/Regression/UiRegression.cs

## Ход работы

- Прочитаны исходник (571 строка файла, 429 кода, 65 Assert) и разведка (таблицы UiRegression.cs).
- Скриптом .pm/sr14_apply.cjs (метка sr14) из остатка удалены группа «Предложение показа» (L203-410),
  группа «Настройки» (L412-501) и локальная функция AssertScreenFits (L89-94, осталась без зовущих);
  на их месте в остатке стоят вызовы двух новых сегментов (await previewOffer.Run(); settingsScreen.Run();).
- Созданы tools/player_trial/Regression/UiPreviewOfferRegression.cs (255 строк файла, 208 кода) и
  tools/player_trial/Regression/UiSettingsRegression.cs (128 строк файла, 97 кода); CRLF прогнан
  eol_crlf.cjs.
- Правки видимости (6): MainWindow.Card.cs previewOfferShownSeq, MainWindow.Startup.cs catalog,
  MainWindow.Play.cs previewMode и TogglePlay, MainWindow.Other.cs RepoRoot (все: 
  Regression/UiPreviewOfferRegression.cs), MainWindow.cs tuningPath (Regression/UiSettingsRegression.cs).
- Механические проверки: locfile 176/208/97 кода; Assert 65 = 21 (остаток) + 35 (A) + 9 (B);
  moved_check missing 4 (тело удалённой локальной функции AssertScreenFits), surplus 81 (каркасы,
  using, заголовки, вызовы сегментов); names_ms only after 0, only before 2 (сигнатура и внутренний
  вызов удалённой локальной функции AssertScreenFits; именованные проверки «показ закончен» x2
  сохранены в файле A). Имена классов уникальны (grep по tools src tests).
- Первый прогон copy_check: сборка упала на CS0103 (StopPoseDemo не найден): в файле A не хватало
  using DanceLab.Core.Canonical; добавлен, прогон повторён.

## Сделано

| Группа | Строки исходника до правок | Проверок Assert |
|---|---|---|
| Предложение показа и режим показа (T109o2) | 203-410 (179 кода) | 35 |
| Экран «Настройки» (T156) | 412-501 (72 кода) | 9 |

- Новый файл: tools/player_trial/Regression/UiPreviewOfferRegression.cs, 208 строк кода (255 строк файла),
  фикстура временного профиля и блок try/finally переехали целиком; поля window, checks, ui, inv.
- Новый файл: tools/player_trial/Regression/UiSettingsRegression.cs, 97 строк кода (128 строк файла),
  синхронный void Run() (await в группе нет); поля window, checks, inv.
- Остаток UiRegression.cs: 176 строк кода, 21 проверка (65 = 21 + 35 + 9). Группы «Итоговая карточка
  с полосой» и «F4 возвращает отладку» не тронуты. В остатке удалена локальная функция AssertScreenFits
  (L89-94): её звали только перенесённые строки (CS8321); uiChecks остался, передаётся в
  UiPreviewOfferRegression.
- Прогон copy_check (sr14), все четыре проекта Passed!:
  - Voice.Tests: Passed! 22 passed, 1 skipped (23)
  - Core.Tests: Passed! 1081 passed, 2 skipped (1083)
  - Capture.Tests: Passed! 93 passed (93)
  - View.Tests: Passed! 2185 passed (2185)
  - build exit 0, 0 Warning(s), 0 Error(s); test exit 0.
- Правки видимости (private -> internal, комментарий в конце строки):
  - MainWindow.Card.cs:166 previewOfferShownSeq // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
  - MainWindow.Startup.cs:1018 catalog // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
  - MainWindow.Play.cs:60 previewMode // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
  - MainWindow.Play.cs:188 TogglePlay // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
  - MainWindow.Other.cs:38 RepoRoot // internal: Regression/UiPreviewOfferRegression.cs (T111f8sr)
  - MainWindow.cs:234 tuningPath // internal: Regression/UiSettingsRegression.cs (T111f8sr)
- Механические проверки: moved_check missing 4 (тело удалённой локальной функции AssertScreenFits),
  surplus 81 (каркасы двух классов, using, заголовки, вызовы сегментов); names_ms only after 0,
  only before 2 (сигнатура и внутренний вызов той же локальной функции); eol_crlf прогнан на обоих
  новых файлах.

## Неверно или неточно

- UiPreviewOfferRegression.cs: 208 строк кода, на 8 выше коридора 100-200 и предела 200 из общего
  брифа. Причина: группа (179 строк кода) переносится целиком по частному брифу, каркас по образцам
  добавляет 20 строк кода, блок using: 9; меньше не получается без разрезания группы или отступления
  от каркаса. В папке уже есть принятые образцы выше 200 (PreGameStylesRecordsRegression.cs, 203 кода;
  PreGameSceneCheckRegression.cs, 274 кода).
- Первый прогон сборки не прошёл (CS0103 StopPoseDemo в файле A): пропущенный using
  DanceLab.Core.Canonical найден сборкой и добавлен; остальных ошибок сборка не показала.

## Пропущено

- Нет.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка sr14): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2185, отказов 0.
- Сравнение строк (split_norm.cjs, со снятием обращений `window.`, `checks.`, `ui.`): не найдено 27, все объяснены: 22 строки получили уточнение `MainWindow.` у статических помощников (`RepoRoot`, `WaitFor`, `FindButtonByText`), разрешённое общим брифом; 4 строки снятой локальной функции `AssertScreenFits` (её вызовы в новом файле идут прямо в помощник `ui.AssertScreenFits`, отказы помощника остаток сливает в список прогона в конце, как у сегментов нарезки sr1); 1 строка имени журнала `trial-regress-ui.log` пострадала от снятия приставки в самой утилите сравнения (в коде имя прежнее). Лишние строки: каркасы двух классов, вызовы в остатке и те же 22 строки с уточнением.
- Числа проверок сошлись: 65 = 21 + 35 + 9. Правки видимости: шесть членов, каждая с комментарием читателя.
- Новый файл `UiPreviewOfferRegression.cs` вышел в 208 строк кода, выше предела 200 (группа 179 строк плюс каркас); ведущий назначает дочерний разрез этого файла на две группы (предложение показа и режим показа), задача T111f8sr18.
- Прогон с окном (набор «вид окна») выполняется ведущим после слияния.
