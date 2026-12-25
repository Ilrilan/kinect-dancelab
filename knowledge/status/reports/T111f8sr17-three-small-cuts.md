# T111f8sr17: три разреза на границе нормы (по одной маленькой группе в новый файл)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/sr17-three-small (ветка sr17-three-small, от main)

## Сделано

Три независимых разреза в tools/player_trial/Regression/. Код перенесён слово в слово,
порядок шагов, тексты строк протокола и число проверок не менялись. Файлы:

- tools/player_trial/Regression/PreGameStylesExitRegression.cs (новый)
- tools/player_trial/Regression/PreGameVoiceOpenCardRegression.cs (новый)
- tools/player_trial/Regression/PreGameSceneParamsEmptyRegression.cs (новый)
- остатки: PreGameStylesRecordsRegression.cs, PreGameVoiceSpeedAngleRegression.cs,
  PreGameMenuRegression.cs

| Исходный файл | Вынесенная группа (тема, строки файла) | Строк кода исходника до | Проверок до | Остаток (код / проверок) | Новый файл (код / проверок) |
|---|---|---|---|---|---|
| PreGameStylesRecordsRegression.cs | «‹ Стили» и «‹ Главное» шапки (S142), строки 202-212; «нет» головой: записи, стиль, меню (S142), строки 214-224 | 203 | 35 | 185 / 28 | PreGameStylesExitRegression: 39 / 7 |
| PreGameVoiceSpeedAngleRegression.cs | «1g-голос: фикстура „связка пять“ открывает карточку» (T87, T82), строки 42-60 | 203 | 24 | 190 / 23 | PreGameVoiceOpenCardRegression: 35 / 1 |
| PreGameMenuRegression.cs | «1c-пусто: „Параметры сцены“ без сцены» (S117, T109t1, T109t4), строки 201-232 | 202 | 34 | 176 / 28 | PreGameSceneParamsEmptyRegression: 53 / 6 |

Каркас новых классов по образцам папки: поля только реально нужные (styles exit и
voice open: window, checks; scene params empty: window, checks, ui, inv); Run синхронный
у styles exit и scene params empty (await в теле нет), async Task у voice open (есть
await WaitFor). Вызов в остатке: именованная локальная переменная и вызов Run(), как в
драйвере-образце PreGameRegression.cs; await для voice open. Имена классов проверены на
уникальность grep до создания.

Правки видимости: не потребовались (все члены окна и статические помощники MainWindow
уже доступны).

Механические проверки (скрипты ведущего):

- locfile: 185/39, 190/35, 176/53, все файлы ниже 200 строк кода
- число проверок: 35=28+7, 24=23+1, 34=28+6 (сумма остатка и нового файла равна исходной)
- moved_check по всем трём разрезам: missing 0; surplus только каркас (using, скобки,
  поля, конструктор, строки вызова Run, новые шапки-комментарии)
- names_ms по всем трём разрезам: only before 0, only after 0
- eol_crlf по всем трём новым файлам: CRLF выставлен
- полная проверка copy_check: сборка без ошибок и предупреждений (warnings 0, build
  exit 0, test exit 0), строки Passed! по всем четырём проектам:
  - Voice: Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23
  - Core: Passed! - Failed: 0, Passed: 1081, Skipped: 2, Total: 1083
  - Capture: Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93
  - View: Passed! - Failed: 0, Passed: 2185, Skipped: 0, Total: 2185
  Числа Voice/Core/Capture совпадают с прогоном той же копии до правки using
  (они тогда уже собирались и гонялись зелёными).

## Неверно или неточно

- Первый полный прогон упал: error CS0103 «PreGameScreen does not exist» в трёх новых
  файлах. Причина: PreGameScreen объявлен не в namespace PlayerTrial, а в
  DanceLab.Core.Flow (src/DanceLab.Core/Flow/Screens.cs), и в новые файлы не попал
  using DanceLab.Core.Flow. Исправлено добавлением using во все три файла (других правок
  нет), второй прогон полностью зелёный.
- Отступ вызова в остатке 12 пробелов, а не 16 из общего брифа: в этих трёх файлах тело
  Run лежит на 12 пробелах (16 у образца-драйвера из-за вложенного try). Отступ следует
  окружению остатка.
- Оценка частного брифа по строкам кода новых файлов (около 20/15/28) отличается от
  фактической (39/35/53): locfile считает каркас целиком (using, поля, конструктор,
  Run, скобки). Перенос слово в слово и суммы проверок сходятся точно.
- Прогон с окном не выполнялся (запрещён брифом), его делает ведущий после слияния.

## Пропущено

нет

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка sr17): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2185, отказов 0.
- Сравнение строк (split_norm.cjs): по всем трём файлам каждая строка старого файла найдена (203, 203 и 202; не найдено 0); лишние строки только каркас новых классов (21, 22 и 27) и по две строки вызова в остатке. Числа проверок сошлись: 35 = 28 + 7, 24 = 23 + 1, 34 = 28 + 6.
- Проверка с окном (набор «экраны до игры») выполняется ведущим после слияния вместе с разбором отказов прогона 167.
