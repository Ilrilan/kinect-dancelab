# Ревью t112ze4cb (первый контур)

Вердикт: блокирующего нет

Диапазон 7348718b..6dc8a278: 5 файлов, 90 вставок, 10 удалений; три файла тестов и два отчёта в knowledge/status/reports.

## Стоит поправить

1. Неточный комментарий. C:/work/dancelab-wt/t112ze4cb/tests/DanceLab.View.Tests/LayoutFitsCatalogData.cs:187 и :197: «Повторно используют HeaderVoiceHalosTests и HintAboveBandZoneTests.» В этом диапазоне HintAboveBandZoneTests.cs не тронут (git diff --stat 7348718b HEAD: 5 файлов, его нет), а помощники PreviewOfferInto и PreviewDoneInto новые, до этого коммита их никто вызывать не мог. Убрать имя теста из комментария или пометить как задел на будущее.

2. Наличие плашек шапки на четырёх новых экранах кодом не подтверждено. tools/player/PreGameChrome.Navigation.cs:238: «var voiceScreen = CurrentScreen != PreGameScreen.Login && CurrentScreen != PreGameScreen.Menu;», :239: «headerView.VoiceButton.Visibility = voiceScreen ? Visibility.Visible : Visibility.Collapsed;», :240 то же для VoiceBox. Это индикатор голоса, о плашках (цели ряда 0) на Views, PreviewOffer, PreviewDone, Tutorial эти строки не говорят. Правило плашек при пустом списке, судя по условию, молчит: LayoutFitsAsserts.cs:145 «if (plates.Count == 0)» (тело условия не прочитано). Требует ли HeaderVoiceHalosTests ненулевого числа плашек, не подтвердил. Если нет, 8 новых кейсов на экране без плашек проходят впустую.

3. Поиск экрана по строке метки без защиты от повтора. tests/DanceLab.View.Tests/HeaderVoiceHalosTests.cs:69-70: «LayoutFitsCatalogData.NarrowScreens().Concat(LayoutFitsCatalogData.VoiceScreensExtra()).First(s => s.Label == label)». При совпадении метки First берёт запись NarrowScreens, запись VoiceScreensExtra не сработает, а кейс останется в счёте. Есть ли четыре новые метки (LayoutFitsCatalogData.cs:209-212) в NarrowScreens (:112-156), не подтвердил.

4. Текст отказа в LayoutFitsAsserts.HeaderZones.cs:55. Файл в диапазон не входит (git diff --stat: 5 файлов, его нет), то есть в этой задаче его не правили. Содержимое строки 55 не подтвердил. Утверждение исполнителя и брифа «согласован с числом» диффом не подкреплено: либо правка не сделана, либо формулировка лишняя.

5. Арифметика набора. knowledge/status/reports/T112z-e4-c-b.md:13: на момент T112z-e4-c набор «2656 → 2728»; там же прогон этой задачи 2740 (:35). Разница 12, а дифф добавляет 4 записи каталога на 2 ширины, то есть 8 кейсов. Откуда ещё 4, не подтвердил (возможно, промежуточные коммиты между отчётом e4-c и базой 7348718b).

6. Длина метода. VoiceScreen_MicAndCaption_OutsideHeaderHalos занимает строки 66-179 (114 физических строк), дифф удлинил его на строку (HeaderVoiceHalosTests.cs:69-70). В отчёте только пофайловые числа, по методам измерения нет. Не больше ли в методе 80 строк кода, не подтвердил.

## Подтверждено

Вопрос 1.
- Перечень голоса: HeaderVoiceHalosTests.cs:35-36 «foreach (var (label, _, _) in LayoutFitsCatalogData.NarrowScreens().Concat(LayoutFitsCatalogData.VoiceScreensExtra()))» с пропуском «Главное меню» (:38-40); поиск источника в тесте тот же (:69-70). Две ширины заявлены в комментарии :27-32 (обычная 1320 и узкая 990 на 780, T109lf).
- Каталог и помощники: VoiceScreensExtra, 4 записи (LayoutFitsCatalogData.cs:209-212): «Ракурсы эталона: два ракурса» через ViewsScreenInto(chrome, 2), «Показ: предложение» и «Показ: закончен» через новые помощники, «Обучение: наведение» через TutorialInto(chrome, TutorialStep.Point). PreviewOfferInto (:189-193) и PreviewDoneInto (:198-202): RecordCardInto(chrome, false, false) и chrome.Show(PreGameScreen.PreviewOffer / PreviewDone), то есть существующие помощники вызваны, а не скопированы. Членов с такими именами раньше не было (список членов :34-:252). Сигнатура кортежа та же, что у соседних каталогов (:112, :177).
- Прямоугольники из раскладки: тело теста (:71-179) диффом не тронуто, заменена только строка поиска источника. Само тело в этом контуре не перечитывал.
- Индикатор голоса на четырёх экранах кодом: Navigation.cs:238-240, ни один из четырёх экранов не Login и не Menu.

Вопрос 2.
- Литерал: LayoutFitsAsserts.cs:139 «var gap = 0.10 * layout.Height;», источник в комментарии :136-138 (S141, specs/player/layout-gesture.md; в продукте GestureTargetsMath.GapFrac). Прежняя строка «var gap = GestureTargetsMath.GapFrac * layout.Height;» удалена, значит изменение константы продукта на порог проверки не повлияет.
- headerHeight: LayoutFitsAsserts.cs:142 «var headerHeight = 0.17 * layout.Height;» до цикла, строка внутри цикла удалена. Величина от плашки не зависит, поведение то же.
- Проверки не удалены и не ослаблены: в диффе нет удалённых Assert и удалённых условий; каталог вырос ровно на 4 записи, при 2 ширинах это 8 кейсов, что сходится с 72 → 80. Сами числа 72 и 80 по коду не считал.
- Не подтвердил: число 0,10 H в тексте самого S141 (заголовок найден в layout-gesture.md:151, строка 153 обрезана, повторный поиск по литералу упал с ошибкой grep); ссылку на GestureTargetsMath.cs:20; остались ли в тестах другие места с GestureTargetsMath.GapFrac.

Вопрос 3.
- Код продукта не тронут: git diff --stat 7348718b HEAD, 5 файлов: knowledge/status/reports/T112z-e4-c-b.md, knowledge/status/reports/T112z-e4-c.md, tests/DanceLab.View.Tests/HeaderVoiceHalosTests.cs, LayoutFitsAsserts.cs, LayoutFitsCatalogData.cs. tools/player и src в списке нет.
- Запрещённого ввода нет: в добавленных строках нет Console.ReadLine, ReadKey, работы с файлами.
- Длина файлов (строки кода; мой подсчёт совпал с locfile.cjs в отчёте :27-32): LayoutFitsCatalogData.cs 199, HeaderVoiceHalosTests.cs 159, LayoutFitsAsserts.cs 174, лимит 200.
- Длина методов: в LayoutFitsCatalogData.cs подтверждена по расстояниям между объявлениями членов (:34-:252), самый длинный отрезок 45 строк (112 → 157) вместе с комментариями. В двух других файлах не подтвердил.
- Отчёт T112z-e4-c-b.md: «Статус: сделано» (:3), раздел «Не подтверждено» (:21, два пункта :23-24), «Passed: 2740 ... Total: 2740» (:35), «COPY TEST RESULT: OK» (:36). Прогон не повторял.
- Числа в T112z-e4-c.md исправлены: было «с 2658 до 2728 кейсов (+70: 35 экранов ...)», стало «с 2656 до 2728 кейсов (+72: 36 экранов × 2 ширины окна ...)».

## Заметки

1. Соседние пороги разного происхождения: LayoutFitsAsserts.cs:135 «var minSide = GestureTargetsMath.MinZoneFrac * layout.Height;» из продукта, а зазор на :139 литералом. Стоит решить одним правилом.
2. Ссылки в комментариях HeaderVoiceHalosTests.cs:7 и :28 ведут на Navigation.cs:237, это строка комментария; сам код на :238.
3. LayoutFitsCatalogData.cs стоит на 199 строках кода из 200, следующее пополнение каталога упрётся в лимит.
4. Три из пяти моих выборок в bash превысили лимит вывода и остались не прочитанными (перечни записей каталогов, тела существующих помощников, HeaderZones.cs:46-62, поиск GapFrac, GestureTargetsMath.cs:16-24, тело теста). Все «не подтвердил» выше связаны с этим; материал для второго контура, если он будет.
5. specs/player/gesture-targets.md: сценарии S96-S100 найдены на строках 12-20, сам дифф их не касается, проверка осталась в нетронутом теле теста.

Просмотрено: .pm/briefs/audit/review-t112ze4cb.md; git diff 7348718b HEAD (5 файлов целиком); tests/DanceLab.View.Tests/HeaderVoiceHalosTests.cs (дифф, объявления членов), LayoutFitsAsserts.cs (дифф, счёт строк), LayoutFitsCatalogData.cs (дифф, объявления членов), LayoutFitsAsserts.HeaderZones.cs (счёт строк); tools/player/PreGameChrome.Navigation.cs:232-242; specs/player/layout-gesture.md:151-163; specs/player/gesture-targets.md:12-20; knowledge/status/reports/T112z-e4-c-b.md, T112z-e4-c.md (дифф). Вызовов инструментов: 8
