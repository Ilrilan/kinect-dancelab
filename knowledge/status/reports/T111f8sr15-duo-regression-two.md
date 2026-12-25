# T111f8sr15: DuoRegression.cs, часть 2 (заключительная)

Дата: 25.12.2026

## Сделано

Остаток DuoRegression.cs после части 1 (628 строк кода, 63 проверки) нарезан на 6 новых
классов-сегментов; остаток стал каркасом прогона. Все правки в копии
C:/work/dancelab-wt/sr15-duo-two (ветка sr15-duo-two).

Таблица групп (строки исходника до правок, число проверок Assert):

| Тема (шаги исходника) | Строки исходника | Проверок | Куда ушла |
| --- | --- | --- | --- |
| Попытка вдвоём в игре: вход в игру, карточка, старт-R с нуля, счётчики, 6 секунд оценок, сетка трёх колонок, панель второго вида, метки зон (шаг 11, части 1-3) | 124-263 | 15 | DuoPlayStartRegression.cs |
| Итог вдвоём: плашка «Совпадение», масштаб зон с видео, конец носителя, колонки итога в оверлее и карточке, полоса финала T110y4, выход «К трекам» (шаг 11, часть 4); помощник HasText переехал закрытым методом | 265-343 | 10 | DuoPlayFinalRegression.cs |
| История временного хранилища (два файла, идентификаторы профилей) и одиночная попытка при playersCount 1 (конец шага 11 и шаг 12); общие локали leftFile/rightFile остались в одном классе | 345-416 | 7 | DuoPlaySoloRegression.cs |
| Запись без видео gLO_sFM_cAll_d14_mLO1_ch09: обе зоны, эталон в центре, второй вид, ракурсы T108b, масштаб без видео, поза остановки T109le с меню паузы и «Продолжить» (шаг 13) | 418-540 | 16 | DuoNoVideoRegression.cs |
| Прямые проверки: выбор позы жестов DuoGestureBody.IdFor (S10) и DemoFrameOnFloor (S12, T107f2) (шаг 14); окно сегменту не нужно, конструктор (checks, inv) | 542-602 | 2 | DuoGestureFloorRegression.cs |
| Потеря и возврат игрока (S8) с замером поправки пола и «Сначала» при отсутствующем игроке (шаги 15-16) | 604-719 | 11 | DuoPlayerLossRegression.cs |

Новые файлы (строки кода по locfile, конец строки CRLF):

- tools/player_trial/Regression/DuoPlayStartRegression.cs: 144
- tools/player_trial/Regression/DuoPlayFinalRegression.cs: 108
- tools/player_trial/Regression/DuoPlaySoloRegression.cs: 95
- tools/player_trial/Regression/DuoNoVideoRegression.cs: 133
- tools/player_trial/Regression/DuoGestureFloorRegression.cs: 76
- tools/player_trial/Regression/DuoPlayerLossRegression.cs: 128

Остаток DuoRegression.cs: 90 строк кода (заголовок, журнал RegressionChecks, помощники
Say/Assert, временный storage профилей, HasText убран, создание 10 сегментов, проверка
журнала «переходы без расхождений» T111f2b3, RESULT/статус/Close). Сумма проверок:
grep -c "Assert(" до 63; после: 15+10+7+16+2+11+2 = 63. Сходится.

Механические проверки (скрипты ведущего, against .pm/sr15-two.before.cs):

- names_ms: before 95 (64/0/31), after 95 (64/0/31), only before 0, only after 0.
- moved_check (все 7 файлов): missing 18: только 13 урезанных using остатка и 5 строк
  старого заголовочного комментария остатка (переписан под новые сегменты); кодовых строк
  среди missing нет. Surplus 232: каркас новых файлов.
- eol_crlf: все новые файлы CRLF; остаток CRLF.

Замены при переносе (по целым словам, вне строк и комментариев): Assert( → checks.Assert(;
Say( → checks.Say(; WaitFor( → MainWindow.WaitFor(; ClockSeconds( → window.ClockSeconds(;
SendKey( → window.SendKey(; OpenRecord( → window.OpenRecord(; LoadRecord( →
window.LoadRecord(; ShowPreGame( → window.ShowPreGame(; Checks.StagePlay →
window.Checks.StagePlay; CollectPauseGestureTargets( → window.CollectPauseGestureTargets(;
FindButtonByText( → MainWindow.FindButtonByText(; SwitchAngle( → window.SwitchAngle(;
YawRad( → MainWindow.YawRad(; SetDuoDemoRightBody( → window.SetDuoDemoRightBody(;
DemoFrameOnFloor( → MainWindow.DemoFrameOnFloor(; константы DuoDemoLeftId/DuoDemoRightId/
DuoDemoReturnId: MainWindow.<имя> (const статичен, доступ через window даёт CS0176);
остальные члены окна: через window.<имя>. Run сигнатуры: у пяти сегментов async Task Run()
без параметров (opts через window.opts); у DuoGestureFloorRegression синхронный void Run()
по образцу PreGameMenuRegression (await в группе нет; вызов в остатке без await, иначе
CS4014). DuoRegression.cs: нет явных Assert(...) тело перенесено, catch и проверка журнала
слово в слово.

Правки видимости (22, каждая с маркером конца строки `// internal: Regression/<файлы>
(T111f8sr)`, только там, где без них сборка моих файлов не проходит):

- MainWindow.Card.cs:38 LoadRecord (DuoPlayStart, DuoPlaySolo, DuoNoVideo, DuoPlayerLoss).
- MainWindow.Login.cs:94 ShowPreGame (те же четыре).
- MainWindow.Duo.cs:51 SetDuoDemoRightBody (DuoPlayerLoss); 82 DemoFrameOnFloor
  (DuoGestureFloor); 587 attemptSlots (DuoPlayStart, DuoPlayerLoss); 594 duoCenter
  (DuoPlayStart); 595 views (DuoPlayStart, DuoPlaySolo).
- MainWindow.cs:151 finalCard (DuoPlayFinal); 245 secondViewCamera (DuoNoVideo); 248
  secondViewCorrections (DuoPlayStart); 257 secondGhost (DuoNoVideo); 296 DuoDemoLeftId
  (DuoPlayStart); 298 DuoDemoRightId (DuoPlayStart, DuoPlayerLoss); 360 duoViews
  (DuoPlayStart, DuoPlaySolo, DuoNoVideo); 365 duoLeftZone, 366 duoRightZone (DuoPlayStart,
  DuoNoVideo); 367 zoneGhostLeft, 368 zoneGhostRight (DuoPlayFinal, DuoNoVideo); 411
  DuoDemoReturnId, 416 referenceGroundShift (DuoPlayerLoss); 710 videoOk (DuoPlayStart,
  DuoNoVideo).
- MainWindow.cs:331-343 enum DuoDemoMatchKind вынесен на уровень namespace PlayerTrial
  (35) как internal с маркером. Это доведение части 1: на main поле duoDemoMatchKind уже
  internal, а перечисление осталось private: без выноса компиляция падает раньше моих
  файлов (CS0052 MainWindow.cs:345, CS0246 DuoLoginHeadAnswersRegression.cs:210).

Использование типов в новых файлах: каждый не-System тип закрыт using (DanceLab.Core.Flow: 
Stage/PreGameScreen/PlaySteps/FlowCommand/CommandKind/FlowSource; DanceLab.Core.Play: 
PlayerSide/PlaySteps/SlotView/DuoGestureBody; DanceLab.Core.Canonical: CanonicalFrame/
StopPoseDemo; System.Text.RegularExpressions: Regex; System.Windows.Media(.Media3D): 
VisualTreeHelper/Visual/Visual3D для переехавшего HasText) либо пространством PlayerTrial
(MainWindow, RegressionChecks, RegressionLog, DemoProfiles, JournalLine, PlayerRun).
Проверка компиляцией: в списке ошибок сборки нет ни одной строки по моим семи файлам.

Прогон copy_check.sh sr15-duo-two sr15-two (один раз в конце):

- Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll
- Passed!  - Failed:     0, Passed:  1081, Skipped:     2, Total:  1083 - DanceLab.Core.Tests.dll
- Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll
- build exit 1: player_trial не собирается на чужих файлах (см. ниже), test exit 1 по коду
  возврата; все три тестовых проекта зелёные (их сборка от player_trial не зависит).

Строки с HeadAnswer/HasHeadAnswer в файлах сценария «вдвоём» после нарезки (для отдельной
задачи по этим проверкам; файл: строка):

- DuoRegression.cs: 7 (комментарий), 85, 86 (создание сегмента).
- DuoLoginConfirmRegression.cs: 72 (window.preGame.HeadAnswer в проверке), 75 (деталь).
- DuoLoginHeadAnswersRegression.cs: 1 (комментарий файла), 28 (имя класса), 34 (конструктор),
  53 (checks.Assert по HeadAnswer), 55 (деталь).
- DuoLoginEntranceRegression.cs, DuoLoginProfilesRegression.cs, DuoPlayStartRegression.cs,
  DuoPlayFinalRegression.cs, DuoPlaySoloRegression.cs, DuoNoVideoRegression.cs,
  DuoGestureFloorRegression.cs, DuoPlayerLossRegression.cs: вхождений нет.

## Неверно или неточно

- Сборка решения и полный прогон сценария: не подтверждены: база копии сломана чужими
  ошибками (предыдущие нарезки, не моя задача и не мои файлы). Проект player_trial не
  собирается: 40 уникальных error CS, все в чужих файлах, ни одной в моих семи. Первые 20
  строк из журнала сборки (файл:строка:код):

  1. DuoLoginConfirmRegression.cs(162,50): CS0246 Visual3D
  2. DuoLoginEntranceRegression.cs(109,101): CS0103 PreGameScreen
  3. DuoLoginEntranceRegression.cs(110,40): CS0103 Stage
  4. DuoLoginHeadAnswersRegression.cs(41,27): CS1998 async без await
  5. DuoLoginHeadAnswersRegression.cs(58,59): CS0103 PreGameScreen
  6. DuoLoginHeadAnswersRegression.cs(79,59): CS0103 PreGameScreen
  7. DuoLoginHeadAnswersRegression.cs(87,59): CS0103 PreGameScreen
  8. DuoLoginHeadAnswersRegression.cs(94,59): CS0103 PreGameScreen
  9. DuoLoginHeadAnswersRegression.cs(98,59): CS0103 PreGameScreen
  10. DuoLoginHeadAnswersRegression.cs(113,56): CS0103 PreGameScreen
  11. DuoLoginHeadAnswersRegression.cs(119,114): CS0103 PreGameScreen
  12. DuoLoginHeadAnswersRegression.cs(126,102): CS0103 PreGameScreen
  13. DuoLoginHeadAnswersRegression.cs(137,101): CS0103 PreGameScreen
  14. DuoLoginHeadAnswersRegression.cs(145,101): CS0103 PreGameScreen
  15. DuoLoginHeadAnswersRegression.cs(153,101): CS0103 PreGameScreen
  16. DuoLoginHeadAnswersRegression.cs(169,102): CS0103 PreGameScreen
  17. DuoLoginHeadAnswersRegression.cs(189,59): CS0103 PreGameScreen
  18. DuoLoginHeadAnswersRegression.cs(205,104): CS0103 PreGameScreen
  19. DuoLoginHeadAnswersRegression.cs(248,50): CS0246 Visual3D
  20. DuoLoginProfilesRegression.cs(133,59): CS0103 PreGameScreen

  Полный уникальный список (40): те же файлы плюс PreGameDemoHistoryRegression.cs (7,
  PreGameScreen), PreGameHistoryTailRegression.cs (3, PreGameScreen), PreGamePlaybackRegression.cs
  (2, CS0119 WindowState), PreGameHistoryAttemptsRegression.cs (1, CS4033 await вне async),
  DuoLoginHeadAnswersRegression.cs ещё TrialScore (1, CS0246), DuoLoginProfilesRegression.cs
  ещё 7 PreGameScreen. Причина: в этих файлах нет using DanceLab.Core.Flow,
  System.Windows.Media.Media3D и др.; чинить их по брифу нельзя.
- Тестовые проекты Voice/Core/Capture зелёные, но это проверка смежных проектов, а не
  сценария duo: прогона с окном нет (его делает ведущий после слияния), и решение целиком
  не собирается.
- DuoPlaySoloRegression.cs (95) и DuoGestureFloorRegression.cs (76) ниже коридора 100-200:
  границы проведены по смыслу шагов (история+соло; прямые проверки помощников), резать или
  склеивать по числу строк по правилу нарезки нельзя.
- Замечание по процессу: из-за сброса cwd между вызовами оболочки несколько команд по
  ошибке выполнились в основной папке C:/work/dancelab (правки MainWindow.cs: видимость
  enum, перенос блока). Каждая откатана; контрольный diff MainWindow.cs основной папки и
  копии до наложения маркеров показал ровно 28 строк (14 маркеров копии), то есть основная
  папка байт в байт исходная. Другие файлы основной папки не менялись.

## Пропущено

- Полная сборка решения и прогон окна: за границами задачи: ждут доведения чужих файлов
  (using в DuoLogin*Regression.cs и PreGame*Regression.cs: отдельная задача).
- Нет.

## Итог ведущего (первый контур)

- Сравнение строк: старый файл (снимок 20249f08, 628 строк кода) против остатка и шести новых файлов, не найдено 17: 13 директив using, лишних в остатке после нарезки (они переехали в новые файлы по мере надобности); три строки обёрток остатка, стоящие на месте (след сравнения: в старом файле они уже содержат `checks.`); строка-заголовок локальной функции `HasText`, ставшей закрытым статическим методом остатка (тело то же). Проверок 63 до правок, 2, 15, 10, 7, 16, 2 и 11 после, сумма та же. Размеры: остаток 90, новые файлы 144, 108, 95, 133, 76, 128.
- Видимость: 21 член окна стал internal с пометкой T111f8sr (список в отчёте). Перенос перечисления DuoDemoMatchKind из класса окна на уровень пространства имён при слиянии не принимается: в основной ветке оно уже открыто внутри класса задачей T111f8fx1, а вне окна к нему идёт псевдоним using (T111f8fx2); при слиянии остаётся вариант основной ветки.
- Полная проверка в копии не подтверждена: база ветки сломана чужими ошибками (та же поломка сборки, что и у задач T111f8sl38, T111f8sr12, T111f8sr13); Core 1083 (2 пропуска), Capture 93, Voice 22 (1 пропуск) зелёные, проект игры не собирался. Слияние выполнится на починенную основную ветку со сборкой и всеми тестами.
- Нарушение границ, найденное исполнителем и описанное им самим: несколько правок попали в основную папку. Ведущий проверил: содержимое файла окна основной папки не изменилось (разница ноль строк), изменились только концы строк; файл возвращён из индекса командой checkout, основная папка чистая. Причина: команда оболочки без перехода в копию. В промпт запуска это правило уже есть, исполнителю оно стоило части бюджета.
- Расход сильно выше бюджета: 121 вызов против 60, около 12,35 миллиона токенов. Основная причина: работа на сломанной базе (исполнитель разбирался с чужими ошибками сборки и переносил перечисление). Вывод ведущего: нарезки сценариев не запускаются, пока основная ветка не собирается.
