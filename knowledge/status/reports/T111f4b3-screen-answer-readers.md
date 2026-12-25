# T111f4b3: читатели ответов экрана (кнопка «Нет» шапки и голос)

## Ход работы

- Старт: читаю бриф и спеку, начал разбор.
- Спека прочитана («Механизм» п.7, «Контракт/Окно», «Требования» п.5); код ядра, шапки и голоса разобран: читателей шага сегодня ни один экран не регистрирует, клетки ответов лежат в строках экранов (в шагах их копии).
- Правки сделаны: ScreenHasCancel в PlayerFlow.PreGameSteps.cs; NoButtonShown зовёт её; новый MainWindow.VoiceAnswers.cs с VoiceQuestionStep; UpdateVoice держит HasHeadAnswer (экран входа) плюс VoiceQuestionStep по шагу из линзы.
- Тесты написаны: PlayerFlowScreenHasCancelTests (ядро, 24 факта), VoiceQuestionStepTests (вид, 20 фактов). Запускаю проверки.
- Быстрая проверка зелёная: ядро ScreenHasCancel 2 факта, вид VoiceQuestionStep 20 фактов, вид NoButton 8 фактов (существующие не менялись).
- Полная проверка (copy_check f4z t111f4b3): сборка 0 ошибок 0 предупреждений; Core 1000 (998 пройдено, 2 пропущено как и раньше, +2 новых факта); View 1396 (1376 + 20 новых); Capture 93; Voice 23; отказов 0.

## Итог

Подтверждено:
- Ядро: `public static bool ScreenHasCancel(PreGameScreen)` в src/DanceLab.Core/Flow/PlayerFlow.PreGameSteps.cs, клетка (Cancel, null) ищется в строке экрана и в строках его шагов.
- Вид: NoButtonShown в tools/player_trial/PreGameChrome.Header.cs зовёт ScreenHasCancel, сигнатура прежняя.
- Голос: новый tools/player_trial/MainWindow.VoiceAnswers.cs (VoiceQuestionStep, 31 строка); UpdateVoice в MainWindow.Input.cs держит HasHeadAnswer (экран входа, пару ставит вид) плюс VoiceQuestionStep по шагу из линзы; остальные строки метода не тронуты.
- Тесты: tests/DanceLab.Core.Tests/PlayerFlowScreenHasCancelTests.cs (2 факта: равенство старому правилу на всех экранах, 23 явные истины), tests/DanceLab.View.Tests/VoiceQuestionStepTests.cs (20 фактов: 11 истин построчно, ложь для шага вне перечня и чужих экранов).
- Числа: сборка 0/0; Core 998 до, 1000 после; View 1376 до, 1396 после; Capture 93 до и после; Voice 23 до и после; отказов 0.

Неверно или неточно:
- В брифе «по одному ложному на каждый из четырёх экранов»: у настроек ложного шага не существует, контракт пункта 3 даёт истину для любого шага; ложные случаи даны для трёх остальных экранов плюс три чужих экрана, отклонение записано здесь.

Пропущено:
- Ничего из объёма брифа; существующие NoButtonTests, тесты голоса и шапки не менялись и прошли без падений.


