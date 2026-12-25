# T111f8sl19: дробление tools/player_trial/Features/TutorialFeature.cs

Дата: 25.12.2026
Исполнитель: implementer (sl19-tutorial)
Статус: в работе

## Разбор исходного файла (293 строки кода, счётчик locfile)

| Сущность | Обязанность | Члены, строки исходника | Строк кода | Зависимости | Решение |
|---|---|---|---|---|---|
| ITutorialView | поверхность показа обучения | 8 членов, 20-50 | 11 | PreGameScreen, TutorialStep, CanonicalFrame, ProfileStoreState, Button, ConfirmMethods | следующий шаг цепочки: Features/TutorialView.cs |
| ITutorialHost | члены окна вне области обучения | 9 членов, 54-79 | 11 | UiMode, Stage, PlayerSession, ProfileStoreState, Options, TuningSettings, ReconstructedPose | следующий шаг цепочки: Features/TutorialHost.cs |
| ITutorialActions | узкая поверхность для чужих фич | 2 члена, 84-91 | 4 | нет | следующий шаг цепочки: Features/TutorialActions.cs |
| поля и конструктор | состояние области, устройства | 99-159 | ~50 | все партнёры | остаётся в исходном файле |
| TutorialDue / OpenTutorial / OpenTutorialFromHeader | открытие обучения | 163-203 | ~24 | host, profiles | остаётся |
| StartTutorialStep | начало шага | 208-227 | 20 | почти все партнёры | остаётся |
| RestoreMethodsMask / ShowTutorialStep / StepDone / ToggleTutorialSpeaker | показ и мелкие процедуры | 253-270, 372-375, 436-445 | ~28 | партнёры фичи | остаётся |
| StepMethodsMask + NextPlannedTutorialStep | план шагов: маска шага и следующий шаг плана | 234-248, 350-365 | 31 | маска включателей, план, текущий шаг | выношу: Features/TutorialStepPlan.cs, тип TutorialStepPlan |
| TutorialUserFrame | кадр человека обучения (силуэт) | 274-295 | 22 | host (ближайший человек, пол сцены), демо-кадр регрессии | выношу: Features/TutorialUserFrameSource.cs, тип TutorialUserFrameSource |
| TutorialDt + StepTutorial | шаг часов обучения: тик, часы, зачёт наведения и позы остановки, уход | 176-182, 299-344 | 53 | host, вид, курсор, трекер позы, наставник, поток, журнал | выношу: Features/TutorialStepTicker.cs, тип TutorialStepTicker |
| OnTutorialMethodActivated | зачёт нажатия учебной кнопки шагов «да» | 384-405 | 22 | шаг, флаг, источник нажатия, учебная кнопка | выношу: Features/TutorialActivationRule.cs, тип TutorialActivationRule |
| FinishTutorial | завершение обучения | 410-432 | 23 | profiles, наставник, вид, sceneCheck | остаётся, кандидат следующего шага цепочки |

Новые типы (лимит 4 на задачу): TutorialStepPlan, TutorialUserFrameSource, TutorialStepTicker, TutorialActivationRule.
На следующий шаг цепочки: интерфейсы ITutorialView, ITutorialHost, ITutorialActions в свои файлы, FinishTutorial.
Ограничение поверхности соблюдено: внутренние члены фичи (tutorialOn, tutorialStep, tutorialPlan, tutorialFrozen,
tutorialDemoFrame, TutorialDt, StepTutorial, StepMethodsMask, NextPlannedTutorialStep и остальные методы)
сохраняют имена и сигнатуры, ведут к новым типам однострочными вызовами.

## Прогресс

- Созданы: tools/player_trial/Features/TutorialStepPlan.cs, TutorialUserFrameSource.cs,
  TutorialActivationRule.cs, TutorialStepTicker.cs.
- Созданы тесты: tests/DanceLab.View.Tests/TutorialStepPlanTests.cs (7 фактов),
  TutorialUserFrameSourceTests.cs (4), TutorialActivationRuleTests.cs (6),
  TutorialStepTickerTests.cs (5). Итого 22 новых факта.
- TutorialFeature.cs переписан: тела вынесены, внутренние члены сохранены как переходники.
- Запущена проверка copy_check (сборка решения и все тесты).

## Итог

### Сделано

Сущности и файлы (см. таблицу разбора выше): TutorialStepPlan, TutorialUserFrameSource,
TutorialStepTicker, TutorialActivationRule в tools/player_trial/Features/, TutorialFeature.cs
переписан (интерфейсы ITutorialView, ITutorialHost, ITutorialActions и четыре однострочных
переходника MethodsMask/NearestPoseForGestures/SaveProfiles/OpenSceneCheckAfterLogin не тронуты).

Таблица размеров (строки кода счётчиком locfile, до и после):

| Файл | До | После |
|---|---|---|
| tools/player_trial/Features/TutorialFeature.cs | 293 | 198 |
| tools/player_trial/Features/TutorialStepPlan.cs | новый | 36 |
| tools/player_trial/Features/TutorialUserFrameSource.cs | новый | 34 |
| tools/player_trial/Features/TutorialActivationRule.cs | новый | 25 |
| tools/player_trial/Features/TutorialStepTicker.cs | новый | 91 |
| tests/DanceLab.View.Tests/TutorialStepPlanTests.cs | новый | 76 |
| tests/DanceLab.View.Tests/TutorialUserFrameSourceTests.cs | новый | 71 |
| tests/DanceLab.View.Tests/TutorialActivationRuleTests.cs | новый | 65 |
| tests/DanceLab.View.Tests/TutorialStepTickerTests.cs | новый | 58 |

Новые тесты: TutorialStepPlanTests (7 фактов), TutorialUserFrameSourceTests (4),
TutorialActivationRuleTests (6), TutorialStepTickerTests (5), всего 22 факта.
Число тестов DanceLab.View.Tests: до 1787, после 1809 (рост ровно на 22).
Проверка copy_check: build exit 0; строки Passed!:
Passed!  - Failed:     0, Passed:  1065, Skipped:     2, Total:  1067 - DanceLab.Core.Tests.dll
Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93 - DanceLab.Capture.Tests.dll
Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23 - DanceLab.Voice.Tests.dll
Passed!  - Failed:     0, Passed:  1809, Skipped:     0, Total:  1809 - DanceLab.View.Tests.dll

### Неверно или неточно

- Первый прогон copy_check: ошибка сборки CS0117 (UiMode.Menu не существует; заменил на UiMode.Debug)
  и 7 падений тестов: кнопка Button создавалась вне STA-потока (обернул факты в StaRunner.Run,
  как в GestureSelectionTests), а факт «несводимая поза даёт null» был неверным: канонизация
  позы из одного сустава не падает; факт заменил на «демо-кадр сильнее ближайшего человека».
- Ссылку на copy_check передавал сначала полным путём, скрипт ждёт имя копии; повторил с именем.

### Пропущено

- Исходный файл после задачи 198 строк кода (лимит 200, идеал 80-180): осталось 95 строк
  интерфейсов (три интерфейса, лимит 4 новых типа на задачу исчерпан), поля и конструктор,
  открытие (TutorialDue, OpenTutorial), начало шага (StartTutorialStep), завершение
  (FinishTutorial), показ и мелкие процедуры. Ответ на «необходимо ли?»: оставшееся: либо
  вынесено на следующий шаг цепочки (интерфейсы, FinishTutorial), либо связано со всеми
  партнёрами фичи (StartTutorialStep) и выносом раздробил бы одну обязанность без изоляции.
