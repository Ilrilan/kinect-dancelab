# T111f7f-a: разбор аргументов запуска режется на группы ключей

Дата: 2026-12-26

## Итог

### Сделано

- Пять новых файлов в tools/player/, каждый: заголовочный комментарий с T111f7f-a,
  namespace DanceLab.Player, internal static class, док-комментарии; операторы перенесены
  слово в слово вместе со своими комментариями. Число строк кода метода (без пустых строк
  и строк комментариев):
  - OptionsReplay.cs, Apply: 36 (шаг 12, --replay / --replay-speed / --replay-loop)
  - OptionsRegress.cs, Apply: 15 (шаг 17, --regress)
  - OptionsJournal.cs, Apply: 21 (шаги 25-26, --journal / --no-journal / --journal-print)
  - OptionsTour.cs, ApplyFlags: 13 (шаг 18, --tour / --tour-set), ApplyLists: 18 (шаги 29-30,
    --tour-times / --tour-zooms)
  - OptionsHeadless.cs, Apply: 17 (шаги 19-23, --scan / --stats / --advisor-check /
    --scan-stop-pose / --scan-still / --scene-check), ApplyScanWindow: 15 (шаг 28, --scan-window)
- OptionsParser.cs: Parse переписан на простые ключи (шаги 1-11, 13-16, 24, 27, 31) и вызовы
  групп на прежних местах: if (!OptionsReplay.Apply(args, o)) return o; и т.д. Порядок шагов
  и очерёдность ошибок ParseError сохранены. Локальная функция Opt стала
  internal static string? Opt(string[] args, string name) с тем же телом; в Parse зовётся
  Opt(args, name), в новых классах OptionsParser.Opt(args, name): Opt 5 строк кода.
  Parse: 182 строки кода до дробления, 63 после (норма брифа не больше 70).
- Камеры: тела --camera (строки 57-63) и --camera2 (строки 73-80) совпали дословно,
  различаются только ключом, полем записи и именами локальных переменных. Общая часть
  вынесена в private static string? ParseCamera(string[] args, string key): 10 строк кода;
  в Parse остались две записи в поля: o.Camera = ParseCamera(args, "--camera") ?? o.Camera;
  и o.Camera2 = ParseCamera(args, "--camera2") ?? o.Camera2 (оба поля string?, умолчание null,
  поведение то же).
- Проверка bash /c/work/dancelab/.pm/copy_check.sh f7fa f7fa: сборка exit 0, 0 Warning(s),
  четыре строки Passed!:
  - DanceLab.Core.Tests: Passed 1085, Skipped 2
  - DanceLab.Capture.Tests: Passed 93
  - DanceLab.Voice.Tests: Passed 22, Skipped 1
  - DanceLab.View.Tests: Passed 2480
  - Failed 0 везде. Тесты не менялись; git status: изменён только OptionsParser.cs,
  добавлены пять новых файлов и этот отчёт.

### Неверно или неточно

- Первый прогон проверки упал: в Parse я оставил вызовы Opt("--key") без args
  (CS7036, 24 строк ошибок в логе). Исправлено на Opt(args, "--key") по пункту 3 брифа,
  повторный прогон полностью зелёный. Других отклонений от брифа нет.

### Пропущено

- Нет.


## Первый контур (ведущий, 00:50 мск)

- Сверка с брифом: `Parse` стал перечнем простых ключей (63 строки кода, было 182) с вызовами пяти новых классов на прежних местах: `OptionsReplay.Apply` (36 строк кода), `OptionsRegress.Apply` (15), `OptionsJournal.Apply` (21), `OptionsTour.ApplyFlags` и `ApplyLists` (13 и 18), `OptionsHeadless.Apply` и `ApplyScanWindow` (17 и 15); группы с ошибками возвращают `false`, и `Parse` возвращает `o` на том же месте, так что очерёдность ошибок та же. `Opt` стал статическим методом с двумя параметрами. Логика камер совпала дословно и вынесена в `ParseCamera` (10 строк кода).
- `OptionsReplay.cs` и новый `Parse` прочитаны целиком: операторы и тексты сообщений перенесены слово в слово. Остальные четыре класса приняты по тестам (`OptionsParserTests` покрывают белые списки, ошибки повтора, пару журнала, диапазоны и списки тура) и по док-комментариям.
- Проверки в копии: сборка 0 предупреждений; Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2480, отказов 0; тесты не менялись.
- Неточности: первый прогон проверки упал (вызовы `Opt` без `args`), исправлен до отчёта; в трёх строках `Parse` остались полностью квалифицированные `System.Globalization.NumberStyles` и `CultureInfo` (так было и в оригинале, хотя `using` есть).
- Расход: один исполнитель, 23 вызова, около 0,61 миллиона токенов.
