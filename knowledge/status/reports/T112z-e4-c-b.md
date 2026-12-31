# T112z-e4-c-b: микрофон и подпись на четырёх экранах вне перечня; мелочи

Статус: сделано

Копия: C:/work/dancelab-wt/t112ze4cb (ветка t112ze4cb из main 7348718b). Бриф: C:/work/dancelab/.pm/briefs/t112ze4cb.md

## Сделал

1. tests/DanceLab.View.Tests/HeaderVoiceHalosTests.cs — проверка «значок микрофона и подпись вне ореолов шапки» распространена на четыре экрана вне перечня NarrowScreens («Ракурсы эталона: два ракурса», «Показ: предложение», «Показ: закончен», «Обучение: наведение») в тех же двух ширинах 1320 и 990 на 780: VoiceScreens() конкатенирует NarrowScreens и новый общий каталог VoiceScreensExtra, блок проверок один, без копирования на каждый экран; поиск экрана по подписи идёт по обоим каталогам. Плашки шапки на всех четырёх ожидается не ноль (в строках флоу есть Cancel: src/DanceLab.Core/Flow/PlayerFlow.Screens.cs:112-118, кнопки «Нет» и «‹ Назад»), поэтому NoHeaderPlateScreens не пополнялся: ноль плашек на этих экранах остаётся отказом.
2. tests/DanceLab.View.Tests/LayoutFitsCatalogData.cs — помощники экранов вне перечня в стиле существующих: PreviewOfferInto и PreviewDoneInto (карточка записи + Show PreviewOffer/PreviewDone; путь окна — tools/player/Features/RecordCardStart.cs:91 и tools/player/MainWindow.Media.cs:50) и каталог VoiceScreensExtra (Views — ViewsScreenInto, обучение — TutorialInto); повторно используют HintAboveBandZoneTests.
3. tests/DanceLab.View.Tests/LayoutFitsAsserts.cs — порог зазора зон плашек шапки стоит на литерале спеки S141 «не меньше 0,10 H» с комментарием-источником (specs/player/layout-gesture.md, S141; в продукте то же число — GestureTargetsMath.GapFrac, src/DanceLab.Core/Gestures/GestureTargetsMath.cs:20). Текст отказа в LayoutFitsAsserts.HeaderZones.cs:55 («ореолы шапки ближе 0,10 H») с числом согласован, правка не потребовалась.
4. tests/DanceLab.View.Tests/LayoutFitsAsserts.cs — headerHeight (полоса шапки 0,17 H) вынесен из цикла по плашкам, считается один раз.
5. knowledge/status/reports/T112z-e4-c.md — числа исправлены: на момент T112z-e4-c 36 экранов голоса (37 записей каталога минус главное меню) и 72 кейса: набор 2656 → 2728, отказ прогона 1 равен 72 кейсам.

Код продукта (tools/player, src) не менялся; спеки не тронуты; внутренний ввод не добавлялся; существующие проверки не ослаблялись.

## Прогон (bash C:/work/dancelab/.pm/copy_test.sh t112ze4cb t112ze4cb view Tests)

Лимиты строк (locfile.cjs, первое число — строки кода) и итог прогона дописаны ниже автоматически.

## Не подтверждено

- Наличие не нулевого числа плашек шапки на четырёх новых экранах заранее выведено из строк флоу и существующих проверок, а не запуском: подтверждается только финальным прогоном ниже.
- Полная сборка решения без свойства NuitrackNet не гонялась (SDK Nuitrack на машине отсутствует, как в T112z-e4-c): прогон шёл через copy_test.sh view Tests, как в брифе.

Лимиты строк (locfile.cjs):
== tests/DanceLab.View.Tests/HeaderVoiceHalosTests.cs
   159  tests/DanceLab.View.Tests/HeaderVoiceHalosTests.cs
== tests/DanceLab.View.Tests/LayoutFitsAsserts.cs
   174  tests/DanceLab.View.Tests/LayoutFitsAsserts.cs
== tests/DanceLab.View.Tests/LayoutFitsCatalogData.cs
   199  tests/DanceLab.View.Tests/LayoutFitsCatalogData.cs

Итог прогона:
Passed!  - Failed:     0, Passed:  2740, Skipped:     0, Total:  2740, Duration: 40 s - DanceLab.View.Tests.dll (net48)
COPY TEST RESULT: OK
