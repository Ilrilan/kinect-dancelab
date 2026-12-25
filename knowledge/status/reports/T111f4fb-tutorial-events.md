# T111f4f (часть b): обучение, переходы между шагами идут событиями

Статус: выполнено (код и тесты, полный прогон без отказов). Работа в копии C:/work/dancelab-wt/m2, git не трогался.

## Лог

- Прочитаны ядро, фича, окна, тесты; отчёт части a (50 строк). CommandKind.TutorialStepDone и StopPoseFired уже есть в FlowModel.cs, не дублировались.
- Код: PreGameGuards.Misc.cs (+4 условия TutorialNext*), строки шагов в PlayerFlow.PreGame.Misc.cs (StepCell: Point Elapsed 5, Nod/SideArm/Foot/Hold TutorialStepDone, Stop StopPoseFired), TutorialFeature.cs (ctor с IPreGameFlow + null-проверка, NextPlannedTutorialStep, StepDone, Emit вместо NextTutorialStep, метод удалён), MainWindow.Tutorial.cs (создание с preGameFlow, обёртка NextTutorialStep -> StepDone с комментарием), MainWindow.Flow.Misc.cs (регистрации TutorialNext* на фиче в SubscribeMiscTutorialFlow), HasDeclaredStepRows public -> internal, PreGameStepRowsTests (шаг без числа).
- Поправка ведущего принята: у «Пропустить» (все 7 шагов) и StopPoseFired шага Stop по 3 варианта (без TutorialDue -> Point); тела SceneCheckNoScreen/SceneCheckWanted без требования экрана меню; тесты ядра и окна поправлены по схеме; снимок Tutorial 45/7 -> 56/12 (сумма 808/74).
- Тесты: Helpers (MakeFeature с RecordingPreGameFlow, TickUntilEmit, CursorAlwaysVisible), Lifecycle (StepEvent_AtPoint через таймер, StepEvent_AtStop через трекер позы), Plan (StepByRow), Practice, StepMask переведены; новые PlayerFlowPreGameTutorialEventRowsTests.cs (7 фактов) и FlowTutorialEventsTests.cs (3 факта).

## Код готов

Сборка без ошибок и предупреждений. Быстрые прогоны (после исправлений):
- core TutorialStep: Passed 8, Failed 0.
- view TutorialFeature: Passed 20, Failed 0.
- view TutorialSteps: Passed 4, Failed 0.
- view TutorialEvents (новые оконные тесты): Passed 3, Failed 0.
- view SceneSetupClock (базовая линия, файл не тронут): Passed 6, Failed 0.

Упавшие на промежуточных прогонах и исправленные:
- TutorialFeatureTests (5 фактов): события сетапа копились в RecordingPreGameFlow (проверки переведены на счётчики), Tutorials рос от тиков (проверка переведена на последний показ), NextPlannedTutorialStep после Shake даёт Stop (была неверная правка).
- Сборка тестов падала: index-from-end [^1] (System.Index) недоступен на net48: заменён на Count-1.
- Тесты окна (TutorialSteps, TutorialEvents) проходили, но testhost падал при выгрузке (AppDomainUnloadedException, test exit 1): речевой поток SpeechSynthesizer после Speak в StartTutorialStep; наставник в оконных тестах приглушён (MuteSpeaker, S6): прогон чистый. Базовая линия SceneSetupClock (MainWindow без обучения) и до этого была чистой.

## Прогон полный (copy_check m2 T111f4fb)

- Сборка DanceLab.sln: ошибок 0, предупреждений 0.
- Core: Passed 1036, Failed 0, Skipped 2 (2 ручных фикстуры владельца).
- Capture: Passed 93, Failed 0 (ожидание 93 сошлось).
- Voice: Passed 22, Skipped 1, Failed 0 (всего 23).
- View: Passed 1426, Failed 0.
- test exit 0, build exit 0.

Промежуточные отказы полного прогона и их исправление:
- PlayTableTests.Guards_NamedByStageB: инвариант «каждая константа условий использована таблицей»: после снятия варианта TutorialDue константа PreGameGuards.TutorialDue осталась без использования в таблице. Константа удалена (PreGameGuards.Misc.cs), с ней регистрация guards.Register(TutorialDue, ...) в MainWindow.Flow.Misc.cs; у фичи метод TutorialDue() (S80) и член IMiscFlowNode остались. Fact (3) FlowTutorialStepsTests переписан: два условия сцены по данным, у клеток «Пропустить» варианты только сцена/меню; ставший ненужным помощник ProfileInto удалён.

## Числа

| Показатель | Было | Стало |
|---|---|---|
| Снимок, группа Tutorial: вариантов | 45 | 56 |
| Снимок, группа Tutorial: ключей с несколькими вариантами | 7 | 12 |
| Сумма вариантов по снимку | 797 | 808 |
| Сумма ключей с несколькими вариантами | 69 | 74 |
| Клетка Skip на каждом из 7 шагов: вариантов | 4 | 3 |
| Клетки событий шагов (Point Elapsed, Nod/SideArm/Foot/Hold TutorialStepDone, Stop StopPoseFired) | 0 | 18 (5+4+3+2+1+3) |

Ожидание брифа (64 и 12, сумма 816) пересчитано поправкой ведущего (минус 7 у «Пропустить», минус 1 у StopPoseFired): фактически 56 и 12, сумма 808 и 74; снимок и инварианты Core это подтвердили (0 отказов).

## Пропущено

- tests/DanceLab.View.Tests/FlowPreGameActionsStubNode.Misc.cs и член IMiscFlowNode.TutorialDue не менялись: удаление члена заглушки вне задачи, оставшийся член не мешает.
- «Не подтвердил» нет: все пункты брифа и поправки исполнены и подтверждены прогонами.

## Итог

- Подтверждено: переходы шагов обучения идут событиями (Elapsed на Point, TutorialStepDone на шагах «да», StopPoseFired на Stop); фича подаёт события и сама шаг не меняет; окно и фича не читают machine.State; внешнее поведение сохранено (полный прогон 0 отказов); хвост T111f4b4 (шагless-правило без числа, HasDeclaredStepRows internal).
- Неверно или неточно в брифе: числа снимка 64/816 заменены поправкой на 56/808; CommandKind.TutorialStepDone и StopPoseFired уже были в FlowModel.cs (не добавлялись); новый оконный тест создан отдельным файлом (FlowTutorialEventsTests.cs), так как FlowTutorialStepsTests после добавления фактов превысил бы 220 строк.
- Пропущено: ничего из области задачи.
