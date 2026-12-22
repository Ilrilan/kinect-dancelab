# T111f8aj, шаг С-2: чистые правила зоны места и тексты настройки сцены (копия s2, HEAD cd2001c)

Статус: выполнено.

## План

- SceneSetup/SceneSetupZoneRule.cs (новый): константы SetupPlaceShiftM, SetupPlaceHysteresisM, методы Enter, Accept, RemainingM.
- SceneSetup/SceneSetupTexts.cs (новый): константы текстов из фичи и окна, методы PlaceName, PassLine, PlaceTitle, ZoneReturnText, PlaceRemainingText.
- Features/SceneSetupFeature.cs: снять блок констант и четыре shim-свойства, методы — пересылки в одну строку.
- SceneSetup/ISceneSetupHost.cs, MainWindow.SceneSetup.cs, MainWindow.cs: снять четыре члена хоста и их реализации; оконные константы — по результатам поиска читателей.
- Тесты: новые SceneSetupZoneRuleTests.cs, SceneSetupTextsTests.cs в tests/DanceLab.View.Tests.
- Проверки: сборка решения с ключом NuitrackNet (0 ошибок, 0 предупреждений), тесты View и Core (не пройдено 0), скрипт сверки переноса, CRLF/UTF-8 без BOM.

## Факты до правки

- HEAD cd2001c, дерево чистое.
- Читатели оконных констант: Regression/PreGameRegression.cs (partial MainWindow) читает напрямую
  SceneSetupPlaceTitleLeft (1080), SceneSetupZoneReturnLeft (1142), SceneSetupPlaceTitleRight (1177),
  SceneSetupPlaceTitleCenter (1277, 1346). У SceneSetupZoneReturnCenter (MainWindow.cs:1825) читателей нет.
- Заглушка RecordingHost в tests/DanceLab.View.Tests/SceneSetupFeatureTests.cs реализует четыре члена
  ISceneSetupHost неявно (строки 568-571); тест на строке 457 читает host.SceneSetupPlaceTitleLeft.

## Ход работы

- База (до задачи): сборка решения — предупреждений 0, ошибок 0; тесты: View 765/765
  (failed 0), Core 588 passed, failed 0, 2 не выполнялись (SKIP).
- Созданы SceneSetup/SceneSetupZoneRule.cs и SceneSetup/SceneSetupTexts.cs (константы
  public, тела восьми методов слово в слово, XML-комментарии прежние).
- Features/SceneSetupFeature.cs: снят блок констант (включая осиротевший XML-комментарий
  «Сколько секунд итог быстрой проверки…» — остался от прежнего шага переноса) и четыре
  shim-свойства; восемь методов — пересылки в одну строку с фразой «Тело — в … (T111f8aj)»;
  ссылки SceneSetupHintPoints / SceneSetupPlaceStay / SetupPlaceShiftM переведены на
  SceneSetupTexts / SceneSetupZoneRule.
- SceneSetup/ISceneSetupHost.cs и MainWindow.SceneSetup.cs: сняты четыре члена
  (SceneSetupPlaceTitleLeft/Right/Center, SceneSetupZoneReturnLeft) и их явные реализации.
- MainWindow.cs: снята только константа SceneSetupZoneReturnCenter (читателей нет).
- Тесты: новые SceneSetupZoneRuleTests.cs (9 фактов), SceneSetupTextsTests.cs (6 фактов).
- Скрипт .pm/verify.cjs: тела 47/47 «снято — найдено», пересылки на месте, снятия
  подтверждены, все 9 файлов CRLF / UTF-8 без BOM / с переводом строки в конце.
- Числа строк: SceneSetupFeature.cs 853 → 765; SceneSetupZoneRule.cs 65; SceneSetupTexts.cs 84;
  SceneSetupZoneRuleTests.cs 97; SceneSetupTextsTests.cs 66.

## Решения и отклонения

- Оконные константы SceneSetupPlaceTitleLeft/Right/Center и SceneSetupZoneReturnLeft НЕ сняты:
  их читает напрямую Regression/PreGameRegression.cs (partial MainWindow, строки 1080, 1142,
  1177, 1277, 1346) — по брифу при других читателях константа не снимается. В SceneSetupTexts
  они заведены; короткое дублирование литералов до переноса регрессии.
- Заглушка RecordingHost в SceneSetupFeatureTests.cs не тронута: члены она реализует неявно,
  компилятор на неё не указывает, тест на строке 457 читает host.SceneSetupPlaceTitleLeft —
  реализация в заглушке остаётся (уже не реализация члена интерфейса).

## Итог (числа проверок)

- Сборка решения (с ключом NuitrackNet), до задачи: предупреждений 0, ошибок 0;
  после задачи: предупреждений 0, ошибок 0.
- Тесты DanceLab.View.Tests, до задачи: 765 всего, 765 passed, failed 0;
  после задачи: 780 всего (+15 новых фактов: 9 ZoneRule + 6 Texts), 780 passed, failed 0.
  Первый послеправочный прогон с --no-build показал устаревшие 765 без новых тестов —
  валидные числа только у прогона со сборкой (TRX .pm/trx/view-final2.trx).
- Тесты DanceLab.Core.Tests, до задачи и после: 590 всего, 588 executed/passed,
  failed 0 (2 теста помечены SKIP) — проект не менялся.
- Сверка переноса (.pm/verify.cjs): тела восьми методов 47/47 строк «снято — найдено»
  (после названных замен имён); восемь пересылок в фиче на месте; снятия (константы фичи,
  shim-свойства, члены хоста, их реализации, оконная SceneSetupZoneReturnCenter)
  подтверждены отсутствием; CRLF / UTF-8 без BOM / перевод строки в конце — у всех
  4 изменённых и 5 новых файлов, включая отчёт.
- Числа строк (после): SceneSetupFeature.cs 765 (было 853); SceneSetupZoneRule.cs 65;
  SceneSetupTexts.cs 84; SceneSetupZoneRuleTests.cs 97 (9 фактов); SceneSetupTextsTests.cs 66 (6 фактов).
- git-диф: 4 изменённых файла (24 вставки, 121 удаление), 5 новых файлов. Коммиты не делались.

## Поправка после первого контура

- Замечание ведущего: четыре оставшиеся константы окна в MainWindow.cs держали свои литералы,
  дублируя SceneSetupTexts — два источника одного текста (AGENTS.md, п. 7).
- Снято: литералы «Сместитесь на шаг влево», «Сместитесь на шаг вправо», «Вернитесь в центр»,
  «Вернитесь на шаг влево» из MainWindow.cs — по проверке по именам литеральная форма всех
  четырёх констант удалена, подстрок «Сместитесь на шаг…» и «Вернитесь на шаг влево» в файле 0.
- Добавлено: константы окна ссылаются на единый источник
  (`private const string SceneSetupPlaceTitleLeft = SceneSetupTexts.SceneSetupPlaceTitleLeft;`
  и три соседних); комментарий над ними сохранён, в конце второй строки дописано
  «; значения — в SceneSetupTexts (T111f8aj)». PreGameRegression.cs не тронут, константы окна
  остались на месте (их читает регрессия).
- Прогон после поправки: сборка решения — предупреждений 0, ошибок 0; тесты
  DanceLab.View.Tests — 780 всего, 780 passed, failed 0 (TRX .pm/trx/view-fix.trx,
  прогон со сборкой, новые тесты в прогоне). Скрипт .pm/verify.cjs — VERIFY OK,
  тела 47/47; MainWindow.cs — CRLF, UTF-8 без BOM, перевод строки в конце.
- Больше в MainWindow.cs ничего не менялось; отчёт дополнен, концы строк CRLF.
