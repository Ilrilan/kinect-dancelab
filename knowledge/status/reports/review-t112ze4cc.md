# Ревью t112ze4cc (первый контур)

Вердикт: блокирующего нет

Диапазон dbffde89..HEAD в копии C:/work/dancelab-wt/t112ze4cc: коммиты 23d6954a (код) и c4b968f0 (отчёт), 4 файла, 266 вставок, 112 удалений (git diff --stat dbffde89 HEAD). Пути ниже от корня копии, T значит tests/DanceLab.View.Tests. Ничего не собирал и не запускал.

## Стоит поправить

1. Отчёт задачи в двух местах разошёлся с фактом. knowledge/status/reports/T112z-e4-c-c.md:3 «Статус: готово.», а бриф спрашивает статус «сделано» (в прошлом отчёте T112z-e4-c-b.md:3 было «Статус: сделано»). Там же :59-60 «Не закоммичено намеренно: commit-msg.txt и этот отчёт», но отчёт закоммичен: git diff --name-status dbffde89 HEAD даёт «A knowledge/status/reports/T112z-e4-c-c.md» (коммит c4b968f0), а git status в копии показывает только «?? commit-msg.txt» и «?? commit-msg-2.txt». Поправить две строки отчёта; второй файл commit-msg-2.txt в отчёте не назван.

## Подтверждено

Вопрос 1.
- Члены сохранены. В старом файле 18 объявлений (git show dbffde89:T/LayoutFitsCatalogData.cs, поиск по модификаторам доступа): класс, CardSeq, RecordCardInto, CameraScreenInto, ViewsScreenInto, AllNinePositions, NarrowScreens, TutorialInto, SecondCameraRowInto, BandScreensExtra, PreviewOfferInto, PreviewDoneInto, VoiceScreensExtra, GameCatalogInto, DemoScene, CatalogIntoStyles, CatalogIntoRecords, TakesOf. После разбивки часть 1 (T/LayoutFitsCatalogData.cs:26-149) держит 11 из них, часть 2 (T/LayoutFitsCatalogData.Screens.cs:32-132) держит 7: NarrowScreens :37, TutorialInto :82, SecondCameraRowInto :93, BandScreensExtra :102, PreviewOfferInto :114, PreviewDoneInto :123, VoiceScreensExtra :32 → :132, плюс вторую строку объявления класса. Сигнатуры совпадают текстуально.
- Перенос без правок кода. Сравнение отсортированных строк (удалённые из части 1 против всего файла части 2) дало различия только в прежней сводке класса, в строке объявления («internal static class LayoutFitsCatalogData» против «internal static partial class LayoutFitsCatalogData», Screens.cs:32), в трёх строках комментариев PreviewOfferInto и PreviewDoneInto и в одной пустой строке.
- Имена и пространство имён: Screens.cs:26 «namespace DanceLab.View.Tests», :32 «internal static partial class LayoutFitsCatalogData»; в части 1 та же строка объявления на :26.
- Вызовы не менялись: в диапазоне 4 файла (два тестовых, новый файл и отчёт), tools/player и src в списке нет. Потребители читают перенесённые члены через «using static DanceLab.View.Tests.LayoutFitsCatalogData;» (26 файлов, например HintAboveBandZoneTests.cs:9, LayoutFitsNarrowTests.cs:21): NarrowScreens() в GestureTargetsTree.cs:80, LayoutFitsNarrowTests.cs:51, HintAboveBandZoneTests.cs:29 и :35; BandScreensExtra() в HintAboveBandZoneTests.cs:29, :35, :43, :49.
- Длина: мой подсчёт (непустые строки, не начинающиеся с //) дал 123 и 100 строк кода, у HeaderVoiceHalosTests.cs 196; совпало с отчётом (:32-36), лимит 200. Самый длинный член 40 строк (NarrowScreens). Инструмент code_size не запускал.
- Разбивка по смыслу, не механическая: часть 1 это данные-фабрики и вход на экраны каталога (RecordCardInto, CameraScreenInto, ViewsScreenInto, GameCatalogInto, DemoScene, CatalogIntoStyles, CatalogIntoRecords, TakesOf), часть 2 это три перечня экранов и вход на экраны вне каталога (обучение, второй ряд ракурса, предложение показа, «Показ закончен»).

Вопрос 2.
- Источник данных не тронут: HeaderVoiceHalosTests.cs:84 «[MemberData(nameof(VoiceScreens))]»; VoiceScreens (:34-47) идёт по «LayoutFitsCatalogData.NarrowScreens()» с «.Concat(LayoutFitsCatalogData.VoiceScreensExtra())» (:36-37), пропускает «Главное меню» (:39) и выдаёт две строки на экран, { label, false } и { label, true } (:44-45). Эти строки вне хунков диффа.
- Число кейсов: 37 записей NarrowScreens (Screens.cs:39-76, счёт yield return) плюс 4 записи VoiceScreensExtra (:134-137), минус «Главное меню» равно 40 экранов, на две ширины 80 кейсов. Ширины: :87 «var width = narrow ? NarrowRootWidth : RootWidth;», комментарий :32-33 «обычная 1320 и узкая 990 на 780». Константы объявлены в другом файле, значения 1320 и 990 по коду не подтвердил.
- Проверки не ослаблены и не удалены: среди удалённых строк диффа этого файла нет ни одного Assert. Удалены две строки комментария, «var capture = new VoiceCapture();» (теперь :88, создаётся в основном методе) и «foreach (var halo in halos)» (теперь :152 «foreach (var halo in capture.HeaderZones)», список тот же: :136 «var halos = capture.HeaderZones;»). Все строки Assert в диффе контекстные.
- Длина: основной метод :85-95, 11 строк кода вместе с сигнатурой и скобками; помощники BuildVoiceScreen 24, AssertMicAndCaptionFound 5, AssertHeaderPlateCount 13, AssertMicAndCaptionOutsideHalos 10, AssertHalosDoNotOverlap 12, AssertPlateCentersMatchZones 10 (awk, сигнатура и скобки включены, то есть верхняя оценка). Все меньше 80.

Вопрос 3.
- Поимённый список: HeaderVoiceHalosTests.cs:58 «private static readonly string[] NoHeaderPlateScreens =», единственная метка «Полная настройка: показы точек» на :60, закрытие на :61.
- Отказ для прочих экранов: :144 «Assert.True(halos.Count >= 2, "«" + label + "»: целей шапки меньше двух: " + halos.Count);», имя экрана в сообщении, порог «не меньше двух» сильнее «хотя бы одной».
- Экран в списках: метка есть в каталоге (Screens.cs:72), значит попадает в теорию (пропускается только «Главное меню»).
- Ложного исключения нет. Для экрана из списка проверяется ровно ноль: :139 «Assert.True(halos.Count == 0, "«" + label + "»: ожидался экран без плашек шапки (целей шапки 0), найдено "», то есть если плашки на нём есть, кейс падает, а не проходит молча. Продукт согласен: tools/player/PreGameChrome.Header.cs:74 «var hide = CurrentScreen == PreGameScreen.SceneSetup && sceneSetupStep == SceneSetupStep.Points;», :75-77 ставят Tag «no-gesture» трём кнопкам шапки, Features/GestureTargetScanner.cs:107 такие элементы пропускает. Четыре новых экрана (Views, PreviewOffer, PreviewDone, Tutorial) в списке отсутствуют, при нуле плашек падают на :144 с именем экрана.
- Эти строки в диффе не менялись (код main), добавлены только комментарии :55-57 и :131-133.

Вопрос 4. HeaderVoiceHalosTests.cs:66-77, «VoiceScreenCatalog_Labels_WithoutDuplicates»: запрос :69-74 «LayoutFitsCatalogData.NarrowScreens()» с «.Concat(LayoutFitsCatalogData.VoiceScreensExtra())», группировка по s.Label, отбор Count() > 1; сообщение :75 «повторы меток экранов каталога NarrowScreens/VoiceScreensExtra: » и перечень «метка» × число. Оба каталога покрыты, отказ называет экран. На текущих данных повторов в этих двух перечнях нет (37 + 4, все метки разные).

Вопрос 5. Screens.cs:112-113 «(tools/player/Features/RecordCardStart.cs:91). Новый помощник T112z-e4-c-b, читается HeaderVoiceHalosTests (T112z-e4-c-c).», :120-122 то же для PreviewDoneInto. Потребитель реальный: оба помощника вызваны только из VoiceScreensExtra (:135 и :136), которую читает HeaderVoiceHalosTests.cs:36-37; других вызовов поиск по tests (с учётом using static) не нашёл. Имени HintAboveBandZoneTests в этих двух комментариях больше нет.

Вопрос 6.
- Код продукта не тронут: git diff --name-status dbffde89 HEAD, 4 строки: A отчёт, M HeaderVoiceHalosTests.cs, A LayoutFitsCatalogData.Screens.cs, M LayoutFitsCatalogData.cs.
- Запрещённого ввода нет: поиск в добавленных строках диффа по tests/ на Console.Read, ReadKey, ReadLine, File., Directory., Path. дал пусто.
- Отчёт: раздел «Не подтверждено» есть (:38-43, два пункта). Тесты по отчёту :47-49 «COPY TEST RESULT: OK; error lines in build: 0; тесты DanceLab.View.Tests: Passed 2741, Failed 0, Skipped 0, Total 2741». Счёт сходится: 2740 в прошлом отчёте плюс один новый факт. Прогон не повторял. Статус «сделано» не подтвердил, стоит «готово» (замечание 1).

## Заметки

1. Ссылка на строку сдвинута на одну: в отчёте (:17, :55) и в брифе отказа «>= 2» стоит :145, фактически :144.
2. Screens.cs:7-24: 18 using перенесены целиком из части 1. Поиск по токенам не нашёл в файле использования System.Linq (.Select, .Where, .ToList, .Concat, .First, .Any: 0), System.IO (0), System.Globalization (0), System.Windows.Controls.Primitives (0), Xunit (0). Безвредно. Шапка файла :1-5 повторяет сводку класса :28-31.
3. Указатели «замечание N» в коде следуют нумерации брифа задачи (.pm/briefs/t112ze4cc.md:5 «замечания 1-4 первого контура»): HeaderVoiceHalosTests.cs:9 «(замечание 4)» это разбивка метода, Screens.cs:3 «замечание 5» это разбивка файла. В прошлом отзыве review-t112ze4cb.md пункты 4 и 5 другие (текст отказа в HeaderZones.cs:55 и арифметика набора), длина метода там пункт 6, длина файла заметка 3. Читающий по отзыву найдёт не то.
4. Совпадающие метки есть только между BandScreensExtra и VoiceScreensExtra: «Ракурсы эталона: два ракурса» (Screens.cs:104 и :134) и «Обучение: наведение» (:106 и :137). В зону нового факта они не входят, перечни питают разные тесты.
5. Вне диапазона: LayoutBandRecordsTests.MeasuresTutorial.cs:212 объявляет свой «private static void TutorialInto(PreGameChrome chrome, TutorialStep step)» с той же сигнатурой, что у помощника каталога (Screens.cs:82); вызовы в этом файле (:55, :65, :103, :147, :178) идут в локальный метод, using static там нет. Дубликат ли это по телу, не подтвердил.
6. Порог «не меньше двух» строже требования «хотя бы одна»: экран с одной законной плашкой упадёт на :144. Код main, в этом диффе не менялся.
7. В копии остались незакоммиченными commit-msg.txt и commit-msg-2.txt (git status).

Просмотрено: .pm/briefs/audit/review-t112ze4cc.md; git log, diff --stat, diff --name-status dbffde89 HEAD; дифф dbffde89 HEAD по T/HeaderVoiceHalosTests.cs и T/LayoutFitsCatalogData.cs; T/LayoutFitsCatalogData.Screens.cs целиком; T/HeaderVoiceHalosTests.cs (:28-47, :126-148, ключевые строки, счёт строк кода); knowledge/status/reports/T112z-e4-c-c.md и review-t112ze4cb.md; .pm/briefs/t112ze4cc.md (строки со словом «замечани»); tools/player/PreGameChrome.Header.cs:70-78; поиск no-gesture по tools/player; поиск потребителей LayoutFitsCatalogData по tests. Вызовов инструментов: 10
