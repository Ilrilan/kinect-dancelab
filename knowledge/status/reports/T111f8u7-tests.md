# T111f8u7: разборка длинных файлов тестов по границам сущностей

Дата: 25.12.2026
Статус: в работе

## План

- LayoutBandRecordsTests.cs (621 строка): группы -> новые файлы
- LayoutBandSceneTests.cs (579 строк): группы -> новые файлы
- Проверка: copy_check.sh, лок-файлы <= 200 строк, суммы Fact/Theory

## Группы исходных файлов

LayoutBandRecordsTests.cs: 14 Fact, 0 Theory.

- Группа «Записи» (вкладки класса в полосе, ряд карточек, листание): строки 106-211, 3 Fact.
- Группа «История» и «Что потренировать»: строки 213-285, 3 Fact.
- Группа «Мерки», обучение, экраны показа: строки 287-518, 7 Fact (больше 200 строк кода,
  поделена по сценариям: «Мерки и обучение» 5 Fact, «Экраны показа» 2 Fact).
- Группа «Повторный вход»: строки 520-574, 1 Fact.
- Помощники: константы строки 33-45, класс BandLayout строки 47-104, построение и измерение
  строки 576-821.

LayoutBandSceneTests.cs: 14 Fact, 0 Theory.

- Группа «Проверка сцена» (баннеры 1-2): строки 119-190, 2 Fact.
- Группа «Параметры сцены» (баннеры 3-4): строки 192-260, 2 Fact.
- Группа «Полная настройка, входные шаги» (баннеры 5, 6, 6b, 6c): строки 262-407, 4 Fact.
- Группа «Полная настройка, „Точность низка“ и шаг показов» (баннеры 7-8): строки 409-531,
  3 Fact (вся «Полная настройка» больше 200 строк кода, поделена по сценариям на два файла).
- Группа «3D сцена» (баннер 9): строки 533-555, 1 Fact.
- Группа «Узкий корень» (баннер 10): строки 557-603, 1 Fact.
- Группа «Повторный вход» (баннер 11): строки 605-647, 1 Fact.
- Помощники: константы строки 40-48, класс SceneLayout строки 50-117, построение и измерение
  строки 649-793.

## План файлов

Записи: LayoutBandRecordsTests.{Records,History,MeasuresTutorial,Preview,Reentry,Helpers}.cs.
Сцена: LayoutBandSceneTests.{SceneCheck,SceneParams,SceneSetup,SceneSetupAccuracyPoints,Scene3d,Narrow,ReEntry,Helpers}.cs.
Общие помощники: внутренние типы верхнего уровня (internal static классы LayoutBandRecordsHelpers
и LayoutBandSceneHelpers, внутренние классы BandLayout и SceneLayout), подключение через
using static; помощники одной группы (TutorialInto, DemoHistoryInto, ManyRecommendationsInto,
узкие константы) едут с группой. Сумма Fact: до 28, после 28.

## Результат разбиения (25.12.2026)

Исходники удалены; сверка переноса программная (по непустым строкам без using, с нормализацией
private/internal и public/partial): lost=0, ни одной строки исходников в новых файлах нет.

LayoutBandRecordsTests.cs (14 Fact) -> 7 файлов:

- LayoutBandRecordsTests.Records.cs: 100 строк кода, 3 Fact («Записи»).
- LayoutBandRecordsTests.History.cs: 103, 3 Fact («История» и «Что потренировать»).
- LayoutBandRecordsTests.MeasuresTutorial.cs: 183, 5 Fact («Мерки» и обучение).
- LayoutBandRecordsTests.Preview.cs: 59, 2 Fact (экраны показа).
- LayoutBandRecordsTests.Reentry.cs: 66, 1 Fact (повторный вход).
- LayoutBandRecordsTests.Helpers.cs: 187, 0 (построение, измерение, данные).
- LayoutBandRecordsTests.BandLayout.cs: 30, 0 (тип снимка раскладки).

LayoutBandSceneTests.cs (14 Fact) -> 8 файлов:

- LayoutBandSceneTests.SceneCheck.cs: 75, 2 Fact (проверка сцены).
- LayoutBandSceneTests.SceneParams.cs: 72, 2 Fact (параметры сцены).
- LayoutBandSceneTests.SceneSetup.cs: 129, 4 Fact (диагональ, готовность, шаг места).
- LayoutBandSceneTests.SceneSetupAccuracyPoints.cs: 110, 3 Fact («Точность низка», шаг показов).
- LayoutBandSceneTests.Scene3d.cs: 34, 1 Fact.
- LayoutBandSceneTests.Narrow.cs: 62, 1 Fact (узкий корень).
- LayoutBandSceneTests.ReEntry.cs: 54, 1 Fact (повторный вход).
- LayoutBandSceneTests.Helpers.cs: 176, 0 (построение, измерение, SceneLayout).

Сумма Fact: до задачи 14 + 14 = 28, после 3+3+5+2+1 + 2+2+4+3+1+1+1 = 28. Theory не было.
Все новые файлы не больше 200 строк кода (максимум 187).

Отступления от «одного файла помощников»: Helpers записей сначала вышел 210 строк кода,
класс BandLayout вынесен в LayoutBandRecordsTests.BandLayout.cs (правило «каждый новый файл
не больше 200 строк кода»).

## Прогон (25.12.2026)

bash /c/work/dancelab/.pm/copy_check.sh u7 T111f8u7:

- сборка: build exit 0, ошибок 0, предупреждений 0;
- DanceLab.View.Tests: Passed! - Failed: 0, Passed: 1373, Skipped: 0, Total: 1373 (ровно 1373);
- DanceLab.Core.Tests: Passed 994, Failed 0; DanceLab.Capture.Tests: Passed 93, Failed 0;
  DanceLab.Voice.Tests: Passed 22, Failed 1 skipped; test exit 0.

Статус: готово. Первый прогон поймал error CS0246 (Zone) в BandLayout.cs: using
DanceLab.Core.Canonical заменён на DanceLab.Core.Gestures (по положению src/DanceLab.Core/Gestures/Zone.cs);
после правки прогон зелёный полностью.
