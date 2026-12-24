# T111f4b2, поправка: убрать лишнее отражение в общей проверке строк шагов

Статус: готово.

Сделал (копия C:/work/dancelab-wt/f4y):
- tests/DanceLab.View.Tests/PreGameStepRowsCoverage.cs, метод Check: чтение поля preGame
  через typeof(MainWindow).GetField(...) заменено на прямое `var preGame = window.preGame;`;
  using System.Reflection; удалён (больше не нужен). Комментарии не менял (про отражение
  в них не сказано).
- tests/DanceLab.View.Tests/PreGameStepRowsCoverageTests.cs, WindowInGame: то же отражение
  заменено на `preGame = window.preGame;`. using System.Reflection; оставлен: он нужен для
  GetMethod/BindingFlags у SetUiMode и ShowPreGame (частные методы, не входит в задачу).
  В двух комментариях, где было «вид ... preGame отражением», слово заменено на «напрямую»
  (по правилу из брифа для комментариев первого файла: менять только места про отражение).
  Тесты, их имена и проверки не менял. Другие файлы не трогал.

Прогнал:
- bash /c/work/dancelab/.pm/copy_test.sh f4y fixpre view PreGameStepRowsCoverage:
  error lines in build: 0, build exit 0; тесты Passed! Failed: 0, Passed: 3, Skipped: 0,
  Total: 3 (DanceLab.View.Tests.dll, net48), test exit 0.
- Поиск GetField( в обоих файлах: 0 строк.
