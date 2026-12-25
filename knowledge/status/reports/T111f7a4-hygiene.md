# T111f7a4: гигиена после второй волны

Дата: 2026-12-26. Копия: `C:/work/dancelab-wt/hg1`, ветка `hg1`.

## Ход работы

- Пункт 2 (псевдонимы): пробный прогон alias_strip: 25 файлов, пропущено 0; применён: 25 файлов, пропущено 0.
- Пункт 3: GameStyle.cs: пустая строка перед закрывающей скобкой класса снята.
- Пункт 4: ITutorialView.cs, строка 12: «зовут» исправлено на «зовёт».
- Пункт 5: LoginBuild.Helpers.cs: сняты `using DanceLab.Core.Profiles;` и `using DanceLab.Core.Settings;` (подтверждается полной сборкой).
- Пункт 6: UiModeSwitcher.cs: заголовочный комментарий (6 строк) заменён на текст из брифа.
- Пункт 7: code_size.ts: добавлена `export function bandStart(limit: number): number`, используется в `summarize` и `formatSummary`.
- Пункт 8: code_size.test.ts: дублировавшаяся локальная функция записи вынесена в `writeInto(root, rel, text)` (18 мест вызова), добавлен факт про предел 150; тестов стало 14.
- Пункт 9 (быстрые проверки): `node --test tools/code_size/code_size.test.ts`: pass 14, fail 0. Сводка при пределе 200: `files: 1768; over 200 code lines: 0; 151-200: 216; total code lines: 144878`. При 150: `files: 1768; over 150 code lines: 216; 113-150: 235; total code lines: 144878`.
- Пункт 9 (полная проверка): `bash /c/work/dancelab/.pm/copy_check.sh hg1 hg1`: сборка Build succeeded, 0 предупреждений, 0 ошибок (build exit 0); четыре строки `Passed!`, test exit 0:
  - `Passed!  - Failed:     0, Passed:  1085, Skipped:     2, Total:  1087 - DanceLab.Core.Tests.dll`
  - `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll`
  - `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll`
  - `Passed!  - Failed:     0, Passed:  2490, Skipped:     0, Total:  2490 - DanceLab.View.Tests.dll`
  Отказов 0. Снятие двух using в LoginBuild.Helpers.cs сборку не сломало, директивы не возвращались.

## Итог

Все семь пунктов брифа выполнены, требования проверок совпали с ожиданиями. Коммит не делался, git не трогался.

## Добор после первого контура

Цель: убрать отказ `prettier --check` по двум файлам `tools/code_size` (форматирование, смысл кода не меняется).

### Форматирование

`prettier --write tools/code_size/code_size.ts tools/code_size/code_size.test.ts` (бинарник из основной папки): оба файла переоформлены. Ожидаемые три изменения подтвердились по содержимому:

- `code_size.test.ts`, прежние строки 15 и 94: пары операторов в одной строке разошлись по своим строкам (в текущем файле на этих позициях по одному оператору, вызовы `writeInto` идут по одному на строку).
- `code_size.ts`, тело `bandStart`: появились скобки, `return Math.floor((limit * 3) / 4) + 1;`.

Вывод `git diff --stat` (внимание: правки первого контура не закоммичены, поэтому stat показывает все изменения рабочей копии против HEAD, 31 файл; форматирование затронуло только два файла `tools/code_size`, по ним `code_size.test.ts | 69` и `code_size.ts | 8`):

```
 tests/DanceLab.View.Tests/LoginBuild.Helpers.cs    |  2 -
 .../LoginFeatureTests.ApplyLoginPeople.cs          |  1 -
 .../LoginFeatureTests.DuoAnswer.cs                 |  1 -
 .../LoginFeatureTests.EnterSolo.cs                 |  1 -
 .../DanceLab.View.Tests/LoginFeatureTests.Reset.cs |  1 -
 .../LoginFeatureTests.Surface.cs                   |  1 -
 tools/code_size/code_size.test.ts                  | 69 +++++++++++++---------
 tools/code_size/code_size.ts                       |  8 ++-
 tools/player/Features/ITutorialView.cs             |  2 +-
 tools/player/Features/LoginFeature.cs              |  1 -
 tools/player/Features/RecordCardFeature.cs         |  1 -
 tools/player/Features/UiModeSwitcher.cs            | 11 ++--
 tools/player/GameStyle.cs                          |  1 -
 tools/player/MainWindow.Capture.cs                 |  1 -
 tools/player/MainWindow.Duo.cs                     |  1 -
 tools/player/MainWindow.Input.cs                   |  1 -
 tools/player/MainWindow.Journal.cs                 |  1 -
 tools/player/MainWindow.Login.cs                   |  1 -
 tools/player/MainWindow.Other.cs                   |  1 -
 tools/player/MainWindow.Play.cs                    |  1 -
 tools/player/MainWindow.PlayGate.cs                |  1 -
 tools/player/MainWindow.Ritual.cs                  |  1 -
 tools/player/MainWindow.Startup.cs                 |  1 -
 tools/player/MainWindow.Views.cs                   |  1 -
 tools/player/MainWindow.cs                         |  1 -
 tools/player/Regression/CaptureRegression.cs       |  1 -
 tools/player/Regression/CatalogRegression.cs       |  1 -
 tools/player/Regression/MediaRegression.cs         |  1 -
 tools/player/Regression/MusicRegression.cs         |  1 -
 tools/player/Regression/PreGameRegression.cs       |  1 -
 tools/player/Regression/UiRegression.cs            |  1 -
 31 files changed, 52 insertions(+), 66 deletions(-)
```

### Проверки

- `prettier --check "tools/**/*.ts"`: exit 0. Последние строки вывода: `Checking formatting...` / `All matched files use Prettier code style!`.
- `node --test tools/code_size/code_size.test.ts`: exit 0. Последние строки вывода: `ℹ tests 14` / `ℹ pass 14` / `ℹ fail 0` / `ℹ cancelled 0` / `ℹ skipped 0` / `ℹ todo 0`.

Временные логи прогонов оставлены в `C:/work/dancelab-wt/hg1/.pm/` (`check_out.txt`, `test_out.txt`). Коммит не делался, git не трогался (кроме `git diff --stat` и `git diff`).


## Первый контур (ведущий, 01:40 мск)

- Сверка с брифом: семь пунктов выполнены. Псевдоним `using DuoSlotButtons = ...` снят в 25 файлах (по одной строке в файле, список совпал с пробным прогоном сценария ведущего); `tools/player/GameStyle.cs` без пустой строки перед скобкой класса; опечатка «зовут сегодня» исправлена в `tools/player/Features/ITutorialView.cs`; в `tests/DanceLab.View.Tests/LoginBuild.Helpers.cs` сняты две лишние директивы `using` (сборка это подтвердила); заголовочный комментарий `tools/player/Features/UiModeSwitcher.cs` описывает нынешнее разделение (порядок операций в сущности, тела в `MainWindow.ModeView.cs`).
- Счётчик строк: `tools/code_size/code_size.ts` считает нижнюю границу полосы от предела (`bandStart`: три четверти предела плюс один), при пределе 200 первая строка прежняя, при пределе 150 полоса «113-150»; в `code_size.test.ts` повторённая функция записи вынесена в `writeInto`, добавлен факт для предела 150, всего 14 фактов. Сводка по копии при пределе 200: файлов 1768, сверх предела ноль, в полосе 151-200 файлов 216, всего строк кода 144878.
- Находка первого контура: проверка оформления проекта не проходила по двум файлам счётчика (два оператора в одной строке дважды, скобки в теле `bandStart`). Добор T111f7a4b: инструмент оформления применил ровно три изменения, проверка оформления по всем сценариям папки tools проходит, 14 фактов зелёные.
- Проверки в копии: сборка без ошибок и предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2490, отказов 0. После добора менялись только файлы сценариев, в сборку они не входят.
- Поведение игры не менялось. Расход: два исполнителя, 45 вызовов (38 и 7), около 0,88 миллиона токенов (0,75 и 0,13); первый исполнитель превысил бюджет по вызовам (38 против 26).
