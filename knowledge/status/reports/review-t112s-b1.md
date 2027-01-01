# Ревью T112s-b1 (первый контур)

Вердикт: блокирующего нет. Дифф ec708a7f читается как перенос трёх знаний в адаптер без изменения поведения: во всех пяти местах подмены кода камеры выражение то же, пути собираются в те же строки, корень по-прежнему приходит от host.RepoRoot(). Замечания ниже не блокируют; пункты 2 и 3 про остатки вне шести файлов решает ПМ.

## Блокирует

Ничего.

## Стоит поправить

1. Внутри адаптера знания объявлены не по одному разу (вопрос 1 брифа буквально не выполнен, принцип 7, architecture.md:22 «Каждое знание живёт один раз»). Шаблон дважды: CarrierFiles.cs:18 `var m = Regex.Match(fileName, "c\\d\\d");` и CarrierFiles.cs:26 та же строка в WithCameraCode. Каталог проб дважды: CarrierFiles.cs:64 `Path.Combine(repoRoot, "data", "derived", "trial", seq + ".canonical.json")` и CarrierFiles.cs:70 `Path.Combine(repoRoot, "data", "derived", "trial", seq + ".cams.json")`. Правка мелкая: одно частное поле с шаблоном и один частный метод корня проб.

2. За пределами шести файлов осталась шестая копия правила подмены, в отчёте исполнителя она не названа. Shots/TourSteps.cs:37 `if (videoName != null && Regex.IsMatch(videoName, "c\\d\\d"))`; Shots/TourSteps.cs:70-71 `var camMatch = Regex.Match(videoName, "c\\d\\d");` и `return videoName.Remove(camMatch.Index, camMatch.Length).Insert(camMatch.Index, cam);`. Комментарии TourSteps.cs:31 и :64-65 «(как в SwitchAngle)» теперь указывают на место, где правила больше нет. Копия не вполне эквивалентна адаптеру: без совпадения она вставила бы код в начало имени, адаптер возвращает имя без изменений (у TourSteps случая нет из-за проверки :37). Вне области брифа, потому не блокирует; формулировка в шапке адаптера «единственный владелец» верна в пределах Features.

3. Литералы путей носителей вне шести файлов: FrameScan.cs:57 `Path.Combine(root, "data", "derived", "trial", seq + ".cams.json")`; RecordEntry.cs:81 `Path.Combine(Root, "data", "aist", "video", "10M", name + ".mp4")`; RecordTrackLoader.cs:55 `Path.Combine(root, "data", "derived", "trial", entry.Seq + ".canonical.json")`; Shots/TourRunner.cs:80 `Path.Combine(MainWindow.RepoRoot(), "data", "derived", "trial", window.opts.Seq + ".canonical.json")`. Первые три исполнитель в отчёте назвал (неточно обозвав их файлами Features, они лежат в корне tools/player), TourRunner.cs:80 не назван. Вне области брифа.

4. Прогоном не закрыт файл с наибольшей правкой. 6 из 7 тестов RecordCardLoaderTests (единственных, кто идёт через изменённые LoadReference и ChooseMedia) падают. В отчёте исполнителя названы 4 имени (LoadRecord_SendsEmptyUserFrame_ToGameView, LoadRecord_SetsGameTrackTitle_FromName, LoadRecord_NoVideoNoMusic_DefaultCamera_AndNoMusicOpened, LoadRecord_MissingCanonical_TrackStaysNull_VideoNotFoundStatus; все есть в классе: RecordCardLoaderTests.cs:189, 178, 146, 133), про остальные 2 написано, что повторный прогон не дал вывода. До приёмки нужен чистый прогон класса в рабочей среде; это действие ПМ, ревьюер тесты не запускает.

## Заметки

1. RecordCardLoader.cs:175: в тексте статуса остался литерал «не найдено в data/aist/video: призраки идут по реальным часам, без звука.». Это сообщение, а не сборка пути; исполнитель объявил его намеренно сохранённым. Формально grep из вопроса 1 даёт здесь одно вхождение.
2. MediaFiles.cs:54 `var m = Regex.Match(seq, "(?:^|_)(m[A-Z]{2}\\d)(?:_|$)")`: регулярка токена mXXN осталась, это не знание ракурсов (заявлено исполнителем). Та же регулярка продублирована в SpeedSoundController.cs:232, так было до задачи.
3. File.Exists остался в MediaFiles.cs:32, :61, :76 рядом с вызовами адаптера (видео записи, музыка mXXN, музыка каталога): членов «существует» у адаптера нет, проверка осталась у вызывающего. Составу членов из брифа соответствует.
4. Крайний случай стал мягче. Раньше ChooseMedia при videoPath без каталога упал бы на Path.Combine с null (нынешние RecordCardLoader.cs:136, ViewsFeature.cs:219, SecondViewController.cs:213), теперь CarrierFiles.ViewFileExists возвращает false и ракурс не подменяется. На практике недостижимо: FindVideo возвращает пути от корня. В достижимых случаях поведение продукта то же.
5. В диапазоне main..t112sb1 два коммита, а не один: ec708a7f (8 файлов задачи) и e2713cdd docs(status), только knowledge/status/reports/T112s-b1.md. commit-msg*.txt нет ни в одном; в рабочем дереве копии лежат нескоммиченные commit-msg-1.txt и commit-msg-lead.txt.
6. architecture.md:247 и в main, и в копии это «Часы: тик окна вызывает `Tick(dt)` у фич, которым он нужен; исходы подаются командами `Program`.», к файлам носителей отношения не имеет. Какое правило бриф имел в виду, не подтвердил; проверял по принципу 7 (architecture.md:22).
7. Отчёт исполнителя: «MediaFiles.cs переписан инструментом Write» побочных изменений в диффе не дало (13 строк, все по делу); номера строк в отчёте даны по старому файлу (сообщение «строка 176» в новом файле на строке 175).

## Ответы по вопросам 1-6

1. Частично. По шести файлам grep Regex, File.Exists, data/aist, data/derived, data\aist, data\derived, Path.Combine: копий «c\d\d» нет; File.Exists по файлам ракурсов нет (остались только MediaFiles.cs:32, :61, :76 про видео записи и музыку, заметка 3); Path.Combine с литералами data нет. Одно вхождение data/aist в тексте сообщения, RecordCardLoader.cs:175 (заметка 1). Внутри адаптера шаблон и каталог проб объявлены дважды (стоит поправить 1).
2. Да, буквально. Пять мест: CameraCodes.cs:82-93 (AngleAvailable), AngleRing.cs:82-93 (PopulateAngles), RecordCardLoader.cs:130-136 (ChooseMedia), SecondViewController.cs:210-214 (ApplySecondViewSource), ViewsFeature.cs:200-219 (SwitchAngle). Везде `Regex.Match(name, "c\\d\\d")` и `name.Remove(m.Index, m.Length).Insert(m.Index, X)` заменены на CarrierFiles.CameraCode и WithCameraCode, а внутри адаптера стоит то же выражение (CarrierFiles.cs:18, :26, :32). Охрана «код совпал» сохранена (CameraCodes.cs:88, ViewsFeature.cs:206), в AngleRing охрана пустого каталога сохранена (AngleRing.cs:83). CameraCodes.CameraNumber (CameraCodes.cs:39) и его тест CameraCodesTests.cs:43-49 в дифф не входят. Using System.Text.RegularExpressions снят в пяти файлах и оставлен в MediaFiles (ещё нужен на :54), мёртвых using нет.
3. Да. MediaFiles.cs:30 VideoPath даёт data/aist/video/10M/<файл>, :36 VideoRoot даёт data/aist/video, далее Directory.Exists и EnumerateFiles с AllDirectories не тронуты; :60 MusicWavPath даёт data/aist/audio/wav/<код>.wav; :75 музыка каталога Path.Combine(host.RepoRoot(), entry.Music) не тронута. RecordCardLoader.cs:80 TrialJsonPath, :113 TrialCamsPath дают ту же строку, что раньше давал Path.GetDirectoryName(canonicalPath). MainWindow.Media.cs:48, MainWindow.Other.cs:37, IRecordCardLoaderHost.cs:58-59, MainWindow.Card.cs:112-114, MainWindow.Startup.cs:186 в дифф не входят.
4. Да. SecondViewController.cs:213-220: сначала файл в каталоге текущего видео (ViewFileExists), иначе FindVideo(name2); порядок прежний. Поведение продукта не меняется, кроме недостижимого края из заметки 4.
5. Да, с оговоркой. CarrierFilesTests.cs: WithCameraCode_ReplacesCode_AtMatchPositionOnly (c01 даёт c03, «video.mp4» без изменений, «xc01c02.mp4» даёт «xc03c02.mp4»), CameraCode_ExtractsCode_OrNullWithoutMatch, ViewFileExists_FindsFileInDirectoryOfCurrentVideo (временный каталог: файл есть, файла нет, у текущего файла нет каталога), MediaPaths_AreBuiltFromRepoRoot (все пять путей). Под tests в коммите только новый файл; в добавленных строках нет Skip, pragma, SuppressMessage. Оговорка: 2 из 6 падающих имён RecordCardLoaderTests в отчёте отсутствуют (стоит поправить 4). Все 7 тестов класса идут через StaRunner (RecordCardLoaderTests.cs:33-39, InSta), объяснение средой правдоподобно, но не доказано. Арифметика сходится, если прочие 10 тестов фильтра прошли: 15 = 4 новых + 10 прочих + 1 из RecordCardLoaderTests; их число не сверял.
6. Да. В ec708a7f только 8 файлов задачи, src и Regression не тронуты, commit-msg*.txt в коммитах нет (см. заметку 5 про второй коммит). code_size 200 из корня копии: сверх лимита один файл, tests/DanceLab.View.Tests/PlayerSessionFaceTests.cs (206, вне коммита); SecondViewController.cs 190, ViewsFeature.cs 184, RecordCardLoader.cs 154 строк кода; остальные четыре изменённых файла ниже 150.

## Не подтверждено

- Сборка 0 ошибок и 0 предупреждений: не запускал (запрет брифа).
- Прохождение тестов (15 из 21, 4 новых): не запускал.
- Имена и причины 2 из 6 падающих тестов RecordCardLoaderTests.
- Правило на architecture.md:247: в указанной строке правило про часы.
- Содержимое длинных файлов вне затронутых диапазонов: по брифу не читал.
- Кодировка CarrierFilesTests.cs: в одном выводе комментарии выглядели искажёнными из-за моего обрезания строк по байтам; повторный вывод без обрезания показал русский текст нормально, дефекта файла не увидел.

## Дополнение по c8d5012d

Вердикт по правке: блокирующего нет, все четыре пункта выполнены. Статус замечаний основного отчёта: пункты 1, 2 и 3 закрыты по существу (остаток мелкий, замечания 1 и 2 ниже), пункт 4 закрыт по перечню имён, чистый прогон класса по-прежнему за ПМ.

Проверено по пункту:

1. Выполнено. Шаблон один раз: CarrierFiles.cs:16 `private const string CameraCodePattern = "c\\d\\d";`, используется на :21 (CameraCode) и :29 (WithCameraCode). Каталог проб один раз: CarrierFiles.cs:65-68 `private static string TrialRoot(string repoRoot)` с `return Path.Combine(repoRoot, "data", "derived", "trial");` на :67, на него ссылаются TrialJsonPath (:73) и TrialCamsPath (:79). По tools/player выражение Remove(...Index...) осталось только в CarrierFiles.cs:35. Префикс «data», «aist» стоит в двух методах (:49 видео, :61 музыка): это два разных пути, дублем не считаю.

2. Выполнено. Shots/TourSteps.cs:37 `if (videoName != null && CarrierFiles.CameraCode(videoName) != null)` вместо Regex.IsMatch с тем же шаблоном; CameraCode даёт непустое совпадение либо null, условие эквивалентно. Shots/TourSteps.cs:68-71 BuildCameraVideoName стало `return CarrierFiles.WithCameraCode(videoName, cam);`. Поведение прежнее в достижимых случаях: единственный вызывающий TourSteps.cs:42 стоит под охраной :37, четыре теста TourStepsTests.cs:18, 26, 34, 42 дают имена с кодом камеры. Разница только в недостижимом случае «кода нет»: раньше имя получало код в начале, теперь возвращается без изменений, как у адаптера.

3. Выполнено, буквально эквивалентно. FrameScan.cs:57 `var camsPath = CarrierFiles.TrialCamsPath(root, seq);`; RecordEntry.cs:81 `if (File.Exists(CarrierFiles.VideoPath(Root, name + ".mp4")))`; RecordTrackLoader.cs:55 `var path = CarrierFiles.TrialJsonPath(root, entry.Seq);`; Shots/TourRunner.cs:80 `var canonicalPath = CarrierFiles.TrialJsonPath(MainWindow.RepoRoot(), window.opts.Seq);`. Корни те же (root, Root, root, MainWindow.RepoRoot()), относительные части те же; Path.Combine(root, a, b, c, x) и Path.Combine(Path.Combine(root, a, b, c), x) дают одну строку. RecordEntry.cs:72 `Regex.Match(Seq, "^g.._s.._cAll_")` вне диффа, using на RecordEntry.cs:7 по-прежнему нужен. Все пять файлов в namespace DanceLab.Player, адаптер internal в той же сборке. По tools/player литералы "aist" и "derived", "trial" остались только в адаптере (:49, :61, :67) и в двух сборках stats.tsv (Regression/E2eRegression.cs:132, Startup/WindowStartupGame.cs:42), это другой носитель вне пунктов правки.

4. Выполнено. В отчёте задачи перечислены шесть имён, все есть в классе: LoadRecord_ClearsPendingRestoreAndResume_ForNewRecord (RecordCardLoaderTests.cs:103), LoadRecord_MissingCanonical_TrackStaysNull_VideoNotFoundStatus (:133), LoadRecord_NoVideoNoMusic_DefaultCamera_AndNoMusicOpened (:146), LoadRecord_ResetsCarrierAndState_ForNewRecord (:42), LoadRecord_SendsEmptyUserFrame_ToGameView (:189), LoadRecord_SetsGameTrackTitle_FromName (:178); седьмой тест класса LoadRecord_NoVideo_WithMusic_OpensMusicFile (:161) в список падающих не входит. Второй прогон по отчёту: 16 всего, 10 прошло, 6 не прошло; 16 = 4 CarrierFilesTests + 5 MediaFilesTests + 7 RecordCardLoaderTests, 10 = 4 + 5 + 1, сходится.

Состав коммита: 7 файлов (адаптер, пять вызывающих, отчёт задачи), родитель e2713cdd; src, Regression и тесты не тронуты, commit-msg*.txt нет.

Замечания по правке:

1. Стоит поправить: мёртвый using. Shots/TourSteps.cs:11 `using System.Text.RegularExpressions;` остался, хотя использований Regex в файле больше нет (grep `Regex\.` по файлу пуст). В первом коммите такие using снимались в пяти файлах, здесь не снят.
2. Стоит поправить: устаревшие комментарии Shots/TourSteps.cs:32 «(как в SwitchAngle)» и :66 «на новый (как в SwitchAngle)»: SwitchAngle больше не содержит правила подмены, оно в CarrierFiles. Уже отмечались в основном отчёте (стоит поправить 2), правкой не тронуты.
3. Заметка: Startup/WindowStartupGame.cs:42 и Regression/E2eRegression.cs:132 собирают вручную путь data/derived/trial/stats.tsv; каталог проб теперь знает адаптер (TrialRoot), но члена для stats.tsv у него нет. Вне пунктов правки, решает ПМ.

Не подтверждено по правке:

- Сборка 0 предупреждений и 0 ошибок и прогон 16/10/6: не запускал (запрет).
- Прохождение TourStepsTests после правки: класс не входил в фильтр второго прогона; по чтению четыре теста должны пройти (имена с кодом, выражение то же).
- Причина падений шести тестов (Win32Exception в StaRunner.cs:34): взята из отчёта исполнителя, своим прогоном не проверена.

Просмотрено: CarrierFiles.cs, CameraCodes.cs, MediaFiles.cs, AngleRing.cs, RecordCardLoader.cs, SecondViewController.cs, ViewsFeature.cs, CarrierFilesTests.cs (диффы), explore-views.md:4-34, architecture.md:22 и :243-248, T112s-b1.md, RecordCardLoaderTests.cs:28-40, Shots/TourSteps.cs:30-45 и :64-80, 12 вызовов; по правке c8d5012d: те же CarrierFiles.cs и T112s-b1.md, Shots/TourSteps.cs, FrameScan.cs, RecordEntry.cs, RecordTrackLoader.cs, Shots/TourRunner.cs (диффы), TourStepsTests.cs (выборка), ещё 5 вызовов; всего 17.
