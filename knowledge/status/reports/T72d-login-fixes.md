# T72d-login-fixes

Задача: исправления входа по разбору менеджера (спека specs/player/trial-pre-game.md, S58-S63, S71).
Файлы: tools/player_trial/MainWindow.cs, tools/player_trial/PreGameChrome.cs, tools/player_trial/Program.cs.

- [x] A. поля
- [x] B. OnTick
- [x] C. ApplyStartup
- [x] D. ShowLogin
- [x] E. StepRitual
- [x] F. профили и помощник
- [x] G. регрессия — файл появился в процессе работы, блок 1b-0..1e заменён дословно из t72d_regress.txt
- [x] H. PreGameChrome
- [x] I. Program.cs
- [x] J. сборка — dotnet build DanceLab.sln: 0 предупреждений, 0 ошибок
- [x] K. тесты — Core 130, View 56, Capture 45 пройдено, 0 не пройдено
- [x] L. регрессии — pregame: RESULT PASS, 40 PASS / 0 FAIL этого запуска; media: RESULT PASS; ui: RESULT FAIL (воспроизводимо, 2 из 2; см. проблему в отчёте: первый F4 переводит окно из стартового Game в Debug, регрессия ждёт наоборот; прежний PASS 16:42 был с сенсором и при «потерянном» первом F4; путь ui-регрессии правками T72d не исполняется)
- [x] M. снимки — все 6 сняты, exit 0: login.png 92555, login-count.png 105825, login-known.png 99754, login-new.png 103205, login-timeout.png 104097, login-timeout-new.png 104778 байт
- [x] N. data/profiles — каталога data/profiles нет (файл profiles.json не создан); DefaultPath = <repo>/data/profiles/profiles.json


## T72e: тексты входа и старт регрессии оформления
- [x] A. PreGameChrome
- [x] B. MainWindow
- [x] C. сборка
- [x] D. тесты
- [x] E. регрессии
- [x] F. снимки

## T72f: по критике
- [x] A. тесты (1.81 буквально)
- [x] B. PreGameChrome
- [x] C. MainWindow
- [x] D. Program.cs
- [x] E. сборка (запущена)
- [x] F. тесты — Core 130, View 56, Capture 45, 0 не пройдено
- [x] G. регрессии — pregame RESULT PASS (17 PASS / 0 FAIL после последнего «старт»; перезапись/отмена: 6 строк PASS), ui RESULT PASS, media RESULT PASS
- [x] H. снимки — login-remeasure.png 1265x714 (103656 б), login-timeout-new.png 1265x714 (107773 б), exit 0; data/profiles: каталога нет

## T72g: вид выключенных кнопок
- [x] A. MakePrimaryButton
- [x] B. MakeSecondaryButton
- [x] C. сборка — dotnet build DanceLab.sln: 0 предупреждений, 0 ошибок
- [x] D. тесты — Core 130, View 56, Capture 45, 0 не пройдено
- [x] E. регрессии — pregame RESULT PASS, ui RESULT PASS, media RESULT PASS (все exit 0)
- [x] F. снимки — pre-game/profile.png 1265x714 (99182 б), pre-game/login.png 1265x714 (88824 б), оба exit 0
