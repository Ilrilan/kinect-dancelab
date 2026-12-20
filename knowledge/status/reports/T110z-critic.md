# T110z2. Критик: вход вдвоём только после явного подтверждения (второй контур)

## Ход работы

- [11:57] Старт: независимая проверка чек-листа 1-18 по копии C:/work/dancelab-wt/t110duo (коммит 868e483). Запущены сборка и тесты решения.
- [12:02] Прочитаны UpdateLoginMode/ApplyLoginPeople/SwitchLoginMode/ResetDuoLogin, NearestPoseForGestures (+версия cf1c808), StepRitual, ApplyStartup, RunDuoRegression, PreGameChrome (SetDuoConfirmOffer, UpdateLoginState, RebuildLoginButtons, конструктор, свойства), Program.cs, LoginDuoConfirmTests.cs, спека trial-duel-change.md, диф 868e483 целиком.
- [12:02] Независимый прогон: dotnet build — 0 ошибок, 0 предупреждений; dotnet test — Core 377, Capture 55, View 257 (0 failed), Voice 9 passed + 1 SKIP (0 failed).
- [12:02] Журналы ведущего: duo последний прогон 102 PASS / 0 FAIL, все семь новых проверок в последнем прогоне; pregame последний прогон 444 PASS / 0 FAIL.

## Итог

1: подтверждено — MainWindow.cs:1721-1722 единственные SwitchLoginMode(toDuo: true) (остальные вызовы toDuo: false: 6320, 16392, 16453, 16496, 16626); в UpdateLoginMode (4850-4864) и ApplyLoginPeople (4871-4898) вызова нет; в дифе видна вырезка старого SwitchLoginMode(toDuo: true) из прежнего UpdateLoginMode.
2: подтверждено — MainWindow.cs:4873-4876 выход при LoginDuoMode; 4881-4885 SetDuoJoinOffer(true)+SetDuoConfirmOffer(false); 4886-4890 SetDuoJoinOffer(false)+SetDuoConfirmOffer(remeasureProfileId == null); 4892-4897 duoConfirmDeclined=false и оба скрыты.
3: подтверждено — MainWindow.cs:4852-4857 (return при LoginDemoPeople < 0), 4859, 4863 (session?.Latest?.Users.Count ?? 0); свойство MainWindow.cs:6775 = -1.
4: подтверждено — MainWindow.cs:6122-6131: hint "В кадре двое, пусть останется один" (6126), pose остаётся null; иначе поза как прежде (6130).
5: подтверждено — MainWindow.cs:1723-1727 (decline: duoConfirmDeclined = true + SetDuoConfirmOffer(false)); 4798-4799 (ResetDuoLogin); 4915-4916 (SwitchLoginMode).
6: подтверждено — MainWindow.cs:5271-5275 новая ветка (Login + LoginDuoConfirmOffer, NearestUserId); против cf1c808 (mw_old.cs:5208-5232) остальные ветки идентичны, диф трогает метод двумя кусками (summary + вставка ветки).
7: подтверждено — PreGameChrome.cs:3326-3329 (то же значение — return), 3332-3335 (обновление на Login && !duoLoginOn); LoginDuoConfirmOffer 2028: && !duoLoginOn && !remeasureMode.
8: подтверждено — PreGameChrome.cs:3477-3498: заголовок 3487, подсказка 3488, цифра/подпись пустые 3489-3490, полоса скрыта 3485 (+width 0, 3491-3494), RebuildLoginButtons(false, false) 3496, return 3497.
9: подтверждено — PreGameChrome.cs:3601/3617 HeadAnswer=(Confirm, Decline), в ряду ровно две кнопки 3618-3621, return 3622; кнопки созданы один раз в конструкторе (2117, границ методов до 2530 нет): 2509 primary «Да, вдвоём» 200, 2512 secondary «Нет, один» 200, по одной подписке 2511/2514.
10: подтверждено — PreGameChrome.cs:1099 DuoConfirmRequested, 1103 DuoDeclineRequested; 2001-2018 свойства LoginDuoConfirmButton/LoginDuoDeclineButton/LoginDuoConfirmHeading/LoginDuoConfirmNote.
11: подтверждено — Program.cs:416 в PreGameShotStates (403-420); в InGameShotStates (424-429) нет.
12: подтверждено — MainWindow.cs:3533-3538 ровно ritualDemo=true; LoginDemoPeople=2; ShowLogin(); UpdateLoginMode(0.0); StepRitual(1/30); ritualFrozen=true; ShowPreGame/UpdateRitual нет; состояние в перечне входа MainWindow.cs:3293 с DemoProfiles.Build(withDemo: false, demoCurrent: false).
13: подтверждено — диф RunDuoRegression — чистая вставка (@@ -16310,6 +16384,117 @@); имена шагов 1-7 совпадают со спекой (trial-duel-change.md, «Регрессия» 1-7) и кодом 16410-16491; голос OnVoiceCommand VoiceAction.Yes 16444 / VoiceAction.No 16456, фикстур нет; после шагов 16494-16496 LoginDemoPeople=-1, duoLoginDemo=true, SwitchLoginMode(false); прежние шаги не изменены.
14: подтверждено — LoginDuoConfirmTests.cs три [Fact] (155, 200, 229), строки 186-187 дословно из спеки (строка 88); независимый прогон View.Tests = 257 passed, 0 failed.
15: подтверждено — git show --stat 868e483: ровно 4 файла (LoginDuoConfirmTests.cs +254, MainWindow.cs +213, PreGameChrome.cs +114, Program.cs +2/-...); src/ и specs/ не тронуты.
16: подтверждено — src/ в дифе отсутствует (голос не менялся); GestureRoot PreGameChrome.cs:1582: Login → null всегда; перезапись: вопрос подавлен в ApplyLoginPeople 4889, UpdateLoginState 3482, RebuildLoginButtons 3605, свойстве 2028.
17: подтверждено — summary 4845-4849 («самопереключения больше нет»), 4866-4870, 5250-5258, поле 403-405; «переключаемся» в новом MainWindow.cs — 0 вхождений (в cf1c808 было 1, вырезка в дифе).
18: подтверждено — trial-regress-duo.log: последний RESULT PASS (13:44:30, строка 7400), в последнем прогоне 102 PASS / 0 FAIL, все семь новых проверок присутствуют по 1 разу; trial-regress-pregame.log: последний RESULT PASS (13:40:16, строка 25720), 444 PASS / 0 FAIL.

Полный прогон: dotnet build DanceLab.sln (0 ошибок, 0 предупреждений); dotnet test DanceLab.sln — Core 377 passed, Capture 55 passed, View 257 passed, Voice 9 passed + 1 skipped (Fixtures_RecognizedAsTheirPhrases), 0 failed во всех проектах.

Вне чек-листа (без правок): (1) условие вопроса «loginDuoConfirmOffer && !remeasureMode && !duoLoginOn» повторено трижды (PreGameChrome.cs:2028, 3482, 3605) — при изменении правила править в трёх местах; (2) в RunDuoRegression шаге 4 результат WaitFor(() => !LoginDuoConfirmOffer) не проверяется сам (MainWindow.cs:16457), но дальше есть Assert; (3) заметного мёртвого кода и устаревших комментариев в затронутых местах нет.
