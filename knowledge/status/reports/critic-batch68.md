# Критик, партия 68: второй контур задач дробления и первых шагов контракта T111f5d2

Смысл проверки: правило размеров владельца (T111f8) применён к оценке попытки (sg2: TrialScorer), к точке входа программы игры (sg3: Program.cs), ко вторым шагам цепочек большого полотна (ea2: GhostCanvas, ea5: SceneCanvas), к сцене выравнивания (sg4: scene.ts) и к чистке после выносов (sg5); проверены первые три шага контракта T111f5d2: каркас ядра (a), полоса кнопок несёт команду (b), подписки окна по семействам (c). Каждую задачу проверял свой критик. Для задач дробления: восемь пунктов (размеры, поверхность исходного типа, перенос по отчёту ведущего о несовпавших строках, логика по парам методов, новые тесты, мёртвый код, прогон основной ветки, особый пункт задачи). Для ea2 и ea5 пункт размеров к исходному файлу не применялся: это не последние шаги цепочек, остаток файла заявлен. Для шагов контракта пункты взяты из текста контракта.

Как проверяли: только чтение кода и отчётов, поиск по ASCII-шаблонам, счётчик строк кода ведущего, разбор дерева коммита; сборку и тесты критики не запускали. Прогон ведущего в основной ветке после слияния (31fb5b8, туда же вошёл sg6): сборка 0 ошибок и 0 предупреждений, Core 950, View 1203, Capture 93, Voice 23, отказов 0; полный прогон с окном 133 по шести наборам: отказов 0, проходов 1143, строк переходов 184, расхождений с базелью 0. Расход критиков: сумма по партии не считалась; проверка f5d2c 0,43 млн токенов, 18 вызовов.

Разбор различий ведущего (24.12.2026): замечаний к переносу кода нет, все девять задач приняты. sg4: фасад `tools/capture_report/scene.ts` стал отдавать наружу помощник `cross`, прежде закрытый (строка 15, переэкспорт из geometry.ts); это расширение множества имён фасада, поведение прежнее; нужен ли этот экспорт снаружи, не проверялось, отмечено для следующего разбора архитектуры. Неточности брифов ведущего: f5d2a, пункт о положении вливания строк до игры был написан неточно, в коде вливание стоит между строками экранов и строками ступени Play, что соответствует контракту; f5d2c, пункт 3 называл методы семейств внутренними (internal), в коде они закрытые (private), по смыслу (члены класса окна) соответствует; пункт 5 (независимый прогон) критик не подтвердил, потому что бриф запрещает сборку и тесты, прогон сделан ведущим в основной ветке; числа в брифе (Core 950, View 1168) взяты из основной ветки после слияния остальных задач партии и потому расходятся с числами отчёта исполнителя в копии (Core 924, View 1133), это объяснение, а не проверка.

## Отчёт критика, партия 68, часть sg2

Проверка завершена. Отчёт по брифу `C:\work\dancelab\.pm\briefs\crit-sg2.md`.

Подтверждено: 1, 2, 3, 4, 5, 6, 7, 8.

1: подтверждено. `node .pm/locfile.cjs`: TrialScorer.cs 87, SpeedTrack.cs 104, TrialScoreAccumulator.cs 59, TrialFrameScore.cs 18, SpeedTrackTests.cs 101, TrialScoreAccumulatorTests.cs 67, TrialFrameScoreTests.cs 42. Все не больше 200.

2: подтверждено. Публичная поверхность прежняя: `public sealed class TrialScorer` (старый файл из `git show fe1cf4c^`, строка 31 / `src/DanceLab.Core/Canonical/TrialScorer.cs:30`), конструктор `TrialScorer(CanonicalTrack reference, TrialParams? parameters = null)` (старый 64 / новый 49), `Update(double, CanonicalFrame): TrialScore` (старый 70 / новый 56), текст сигнатур совпадает. Вложенный `private sealed class SpeedTrack` (старый 202) стал отдельным `internal` (`SpeedTrack.cs:15`): не часть публичной поверхности, доступность наружу от сборки не раскрыта.

3: подтверждено. В отчёте ведущего (`C:/work/dancelab/.pm/out/c3/_mc_s39-trialscorer.txt:17-24`) 8 несовпавших удалённых строк; пары нашёл для всех 8, логика не отличается нигде. 7 строк совпадают с точностью до механических замен: `comparison.MeanDeviationRad` переименован в параметр `meanDeviationRad` (старый 118 -> `TrialFrameScore.cs:16`); `var frameScore = score * (...)` стал `return` (старый 142 -> `TrialFrameScore.cs:25`); условие ошибок из `if` переехало аргументом в `accumulator.CountError(...)` (старый 166 -> `TrialScorer.cs:139`); три строки аргументов `TrialScore` стали `return`/expression-bodied/свойством `Errors` (старые 186, 187, 188, 191 -> `TrialScoreAccumulator.cs:70, 74, 80, 77` и `TrialScorer.cs:141-147`). 8-я строка `private sealed class SpeedTrack` (старый 202) это сам перенос типа с законной сменой модификатора на `internal` (`SpeedTrack.cs:15`). Строк с другим поведением нет.

4: подтверждено, все четыре пары «та же логика»:
- SpeedTrack: тела `Update`, `WindowFpsBelowMin`, `PairSpeed`, `BoneVec` и константы `SmoothFrames/MinSmoothFps/MaxSmoothGapSec` идентичны слово в слово (старые 202-315 -> `SpeedTrack.cs:15-137`).
- TrialScoreAccumulator: бегущее окно, итог, доля движения, счёт ошибок совпадают (старые 150-161, 166-177, 179-191 -> `TrialScoreAccumulator.cs:28-42, 45-59, 62-80`).
- TrialFrameScore: `FromDeviation` повторяет старые строки 118-120 в том же порядке (мёртвая зона, span, score), `ApplyMotion` повторяет строку 142 (`TrialFrameScore.cs:14-26`).
- Остаток TrialScorer: сдвиг с сеточным поиском (старые 77-109 -> новые 63-95), гейт покрытия (старые 144-162 -> новые 128-135), сборка `TrialScore` (старые 185-191 -> новые 141-147) совпадают; вместо локальных вычислений вызовы вынесенных типов с теми же аргументами.

5: подтверждено. Три файла существуют; `grep -c "\[Fact|\[Theory"`: SpeedTrackTests 7, TrialScoreAccumulatorTests 6, TrialFrameScoreTests 6, сумма 19, Theory 0; grep по `Thread|Dispatcher|Application|Window(` в тестах не дал совпадений; размеры из п.1 все до 200; тесты зовут поверхность новых типов, код не копируют: `new SpeedTrack()` и `Update` (`SpeedTrackTests.cs:32-34`), конструктор, `Add`, `CountError`, `RunningMean`, `TotalMean`, `MotionRatio`, `Errors` (`TrialScoreAccumulatorTests.cs:15-19, 26`), `FromDeviation`, `ApplyMotion` (`TrialFrameScoreTests.cs:16, 38, 45`).

6: подтверждено. В `src/DanceLab.Core/Canonical/TrialScorer.cs` grep по именам перенесённых членов (`SmoothFrames|MinSmoothFps|MaxSmoothGap|history|totalSum|totalN|motionFrames|errorEpisode|PairSpeed|BoneVec`) дал 0 совпадений; `using System.Collections.Generic` удалён, остался `using System` (строка 1), он используется (Math, ArgumentNullException, double.IsNaN); все поля и `ShiftSteps` задействованы (строки 51-53, 63-64, 68-73, 100-103, 114, 120, 130-147).

7: подтверждено (строки готовые, прогон не повторял по запрету брифа). Строка Core: «Core 950, Capture 93, Voice 23, View 1168, отказов 0» (24.12.2026, main cd56961, после слияния; для ea5 в копии View 1148). Сборка 0 ошибок и 0 предупреждений; npm run check проходит целиком, тестов 35 (было 14). Коррелирует с сообщением коммита a0e035e в выводе git log: «main cd56961: Core 950, View 1168, Capture 93, Voice 23, отказов 0».

8: подтверждено. Порядок и условие сохранены: в старом файле сначала блок `if (covered)` с добавлением кадра и итогами (150-162), затем дебаунс ошибок (166-177); в новом `if (covered) { accumulator.Add(tSec, frameScore, referenceMoves); }` (`TrialScorer.cs:132-135`), затем `accumulator.CountError(comparison.MeanDeviationRad > p.ErrorThreshold && covered)` (`TrialScorer.cs:139`) с тем же условием, что в старой строке 166; тело `Add` и `CountError` повторяет старый порядок операторов (`TrialScoreAccumulator.cs:28-59`).

Неверно или неточно: нет.

Пропущено: нет. Сборку, тесты и npm run check не запускал (запрет брифа, п.7 принят как готовые строки ведущего); старая версия читалась через `git show fe1cf4c^` во временный файл вне репозитория, репозиторий не менялся.

Полный прогон: по запрету брифа не выполнялся; использованы locfile.cjs, grep-проверки и построчное сравнение с `git show fe1cf4c^`.

## Отчёт критика, партия 68, часть sg3

Все пункты проверены. Итоговый отчёт.

Отчёт критика, партия 68, sg3 (дробление Program.cs, коммит ca3a15e, HEAD 1a963b1)

Подтверждено:
- 1: подтверждено, locfile.cjs: Program.cs 250, Options.cs 324 (оба вне лимита по пункту 8, числа совпали с заявкой); SceneCheck.cs 66, JournalPrint.cs 29, OptionsTests.cs 96, SceneCheckTests.cs 62, JournalPrintTests.cs 56, все шесть не больше 200.
- 2: подтверждено, Program остался `internal static class Program`, все оставшиеся члены private с прежними сигнатурами (Main, RunTourSet, RunScan, RunStats, RunAdvisorCheck, RunAdvisorCheckAsync, Sec, RepoRoot; старый файл строки 18-431, новый Program.cs строки 16-330); два удалённых метода были private, внешняя поверхность не менялась. Options перенесён целиком: const DefaultSeq, два `internal static readonly` массива, все 39 свойств с теми же доступностью и умолчаниями, WithSeq (тот же порядок 36 полей), Parse, ParseDoubleList, имя в имя (старый файл 434-982, Options.cs 12-559).
- 3: подтверждено, у ведущего 8 несовпавших удалённых строк, все 8 нашёл пары, 0 строк с другой логикой. Переименования одни и те же: RunSceneCheck(Options) → SceneCheck.Run(string root, string? sceneCheckPath) (SceneCheck.cs:19), RunJournalPrint(Options) → JournalPrint.Run(string root, string journalPrint) (JournalPrint.cs:18), opts.SceneCheckPath → sceneCheckPath (SceneCheck.cs:30), opts.JournalPrint! → journalPrint (JournalPrint.cs:33), внутренние RepoRoot()/Path.Combine(RepoRoot(), raw) → параметр root (JournalPrint.cs:34, SceneCheck.cs:30-31); вызовы в Main: старый `return RunSceneCheck(opts);` → `return SceneCheck.Run(RepoRoot(), opts.SceneCheckPath);` (Program.cs:69), старый `return RunJournalPrint(opts);` → `return JournalPrint.Run(RepoRoot(), opts.JournalPrint!);` (Program.cs:31). Прочие 635 добавленных строк без пары, новые файлы тестов и бойлерплейт новых файлов, кода перенесённых методов не касается.
- 4: подтверждено, все четыре пары «та же логика», тела совпадают построчно (условия, порядок вывода, коды возврата 0/1/2): Options.cs 219-558 против старого 642-981 идентичны; SceneCheck.cs 19-77 против старого 192-251 идентичны; JournalPrint.cs 18-43 против старого 394-419 идентичны; Program.cs против старого: изменились только строки 31 и 69 (вызовы), остальное, включая RunTourSet, RunScan, RunStats, RunAdvisorCheck(+Async), Sec, RepoRoot, идентично. Единственная нюанс-разница: RepoRoot() теперь вычисляется в Main до вызова, а не внутри метода после подмены кодировки, у RepoRoot() нет побочных эффектов, поведение то же.
- 5: подтверждено, три файла существуют; [Fact] 8 + 3 + 4 = 15, [Theory] нет (OptionsTests.cs:12-92, SceneCheckTests.cs:16-36, JournalPrintTests.cs:16-40); окна и потоков UI нет, только Options.Parse, Console.SetOut и временные каталоги; тесты зовут поверхность нового типа (Options.Parse, Options.DefaultSeq, свойства; JournalPrint.Run; SceneCheck.Run; SceneStore.Save как фикстура), копий кода нет; размеры 96/62/56.
- 6: подтверждено, в Program.cs все 9 using живые, включая DanceLab.Core.Profiles: используется AdvisorPrompts (Program.cs:295; класс в src/DanceLab.Core/Profiles/AdvisorPrompts.cs:4, namespace DanceLab.Core.Profiles); убраны только System.Text.RegularExpressions (ушёл с Regex в Options.cs) и DanceLab.Core.Scene (ушёл со SceneStore в SceneCheck.cs). Неиспользуемых методов и полей нет: RunScan (Program.cs:37), RunStats (43), RunAdvisorCheck (49), RunTourSet (77), RunAdvisorCheckAsync (223), Sec (271, 285), RepoRoot (31, 69, 95, 157, 192, 209), все вызваны; ссылок на старые имена RunSceneCheck/RunJournalPrint в коде нет (только в комментариях-истории SceneCheck.cs:2, JournalPrint.cs:2).
- 8: подтверждено, Program.cs 250 и Options.cs 324 совпали с заявкой; раньше RunSceneCheck/RunJournalPrint брали RepoRoot() внутри (старый файл 203 и 410), теперь корень передан параметром (SceneCheck.cs:19, JournalPrint.cs:18); вызовы в Main в тех же ветках и на тех же местах: `if (opts.JournalPrint != null)` → return (Program.cs:29-32, старый 31-34), `if (opts.SceneCheck)` → return (Program.cs:67-70, старый 69-72); код возврата Run возвращается как код процесса, как раньше.
- 7: строка ведущего (не сверял по запрету брифа): Core 950, Capture 93, Voice 23, View 1168, отказов 0 (24.12.2026, main cd56961, после слияния всех задач партии; для ea5 в копии View 1148 до слияния остальных); сборка 0 ошибок, 0 предупреждений; npm run check в основной ветке проходит, тестов 35 (было 14).

Неверно или неточно: нет.

Пропущено: нет. Полный прогон: dotnet build, dotnet test, npm run check не запускались (запрет брифа, ветка main только чтение; проверка кодом и цифрами locfile).

## Отчёт критика, партия 68, часть ea2

Проверка завершена. Все данные собраны из чтения файлов и одного запуска locfile; сборку и тесты не запускал (запрет брифа). Отчёт:

Подтверждено:

1: подтверждено. locfile.cjs: GhostCanvas.cs 386 (исключён по п.8, заявлено столько же), GhostSceneView.cs 163, GhostRenderHelpers.cs 77, GhostSceneViewTests.cs 99, GhostRenderHelpersTests.cs 61. Все новые файлы и тесты не больше 200 строк кода.

2: подтверждено. Публичная поверхность прежняя, все члены на месте с теми же именами, сигнатурами и доступностью (старый файл / новый GhostCanvas.cs): CameraYawRad 60/62, ShowLabels 71/74, ShowFloor 74/77, ShowDirectionArrow 77/80, ScalePxPerM 84/87, FloorScreenY 96/90, ReferenceOpacity 99/93, UserAtReferenceRoot 107/101, UserAnchorResetSec 114/108, HeadShiftXM 121/115, HeadShiftYM 132/126; методы SetLengths 183/171, SetReference 188/176, SetUser 194/182, SetFrame с теми же 15 параметрами 219/207, SetStaticView 242/223, ReferencePoseHeightM 255/234, ReferencePoseWidthM 265/244, SetGroundShift 284/263, ResetFrame 291/270, ReferenceBounds 303/281, ReferenceRootX 446/299, ReferenceRootY 456/306, static ComputeGroundShift 468/315; internal AnchorUtcNow 153/147, UserAnchor 160/154, RootOf 614/442, DisplayRoot 623/448. Новых публичных членов у холста нет.

3: подтверждено. В отчёте ведущего (`C:\work\dancelab\.pm\out\c3\_mc_s32-ghostcanvas.txt`, строки 15-62) 48 несовпавших удалённых строк, все 48 нашли пару в новых файлах. Переименования механические: RootOf, Solve, ComputeGroundShift стали прямыми вызовами GhostPoseSolver (GhostSceneView.cs:80, 165, 260; GhostCanvas.cs:315, 442, 458); ReferencePoseSize развернут в GhostPoseSolver.PoseSize с тем же списком аргументов (GhostSceneView.cs:83 против старого 280); guard масштаба NaN/Infinity/<=0 свёрнут в EffectiveScale(fallbackScale) (GhostSceneView.cs:60-64 против старых 329-333 и 428-432); lengths и ActualHeight / 3.2 превратились в параметры lengths/fallbackScale (GhostSceneView.cs:154, 244); VisualTreeHelper.GetDpi(this).PixelsPerDip стал параметром pixelsPerDip (GhostCanvas.cs:665, GhostRenderHelpers.cs:83-86); семь методов переписаны в expression-body без смены тела (ReferenceBounds, UserBounds, ReferenceRootX/Y, ComputeGroundShift, DrawnUserFrame, RootOf, DisplayRoot). Строк с отличающейся логикой не найдено.

4: подтверждено, по каждой паре «та же логика»:
- SetFrame: старый 219-234 против GhostCanvas.cs:207-215 + GhostSceneView.cs:73-88. Порядок тот же: lastRoot, PoseSize, sceneFollower.Update с теми же аргументами, framed = true, InvalidateVisual остался на холсте; cameraYawRad синхронизируется сеттером (GhostCanvas.cs:68).
- SetStaticView: старый 242-249 против GhostCanvas.cs:223-228 + GhostSceneView.cs:96-101. Корень считается на холсте как прежде (GhostCanvas.cs:225), порядок кадр, framed, UpdateCameraTarget, InvalidateVisual сохранён.
- ResetFrame: старый 291-296 против GhostCanvas.cs:270-274 + GhostSceneView.cs:104-108. scene.Reset() это framed=false и sceneFollower.Reset(), затем userAnchor.Reset() в том же порядке.
- UpdateCameraTarget: старый 525-529 против GhostSceneView.cs:111-115 идентичны; холст зеркалит targetXm/targetZm для DrawFloor/DrawLabels (GhostCanvas.cs:369-374).
- Project: старый 537-548 против GhostSceneView.cs:123-134 построчно идентичны.
- DepthFactor: старый 551-559 против GhostSceneView.cs:137-145 идентичны.
- EffectiveScale: условие идентично старым inline-проверкам (старые 88-92, 329-333, 428-432).
- BoundsOf: старый 324-410 против GhostSceneView.cs:154-236. UpdateCameraTarget первым оператором в обоих, константы совпадают (1.06, 1.15, 0.85, 0.2, 0.55, радиусы 0.17/0.12/0.14), те же 8 костей в том же порядке.
- ReferenceRootPoint: старый 417-439 против GhostSceneView.cs:244-262. Null-проверка, UpdateCameraTarget, guard масштаба, Solve с -groundShiftU, Project: порядок и условия те же.
- Quad: старый 838-850 против GhostRenderHelpers.cs:20-32 идентичны.
- ConeGeometry: старый 858-898 против GhostRenderHelpers.cs:40-80 идентичны.
- MakeText: старый 900-903 против GhostRenderHelpers.cs:83-86 + GhostCanvas.cs:665. Те же аргументы конструктора, pixelsPerDip холст передаёт как прежде GetDpi(this).
- TextOnPill: старый 910-914 против GhostRenderHelpers.cs:93-97 идентичны; LabelPillBrush с тем же значением (старый 28, GhostRenderHelpers.cs:17).
- Остаток холста: OnRender старый 473-522 против нового 317-366 идентичен (включая inline-guard h / 3.2 и ранний возврат w<50||h<50), DrawFloor 562-582 / 390-410, DrawLabels 588-604 / 416-432, DrawGhost 652-835 / 468-651, FloorLine 607-610 / 435-438 идентичны.

5: подтверждено. GhostSceneViewTests.cs: 8 [Fact] (строки 32, 39, 53, 64, 74, 83, 96, 109), Theory нет; GhostRenderHelpersTests.cs: 6 [Fact] (18, 25, 32, 39, 46, 54), Theory нет; суммарно ровно 14. Окна и UI-потоков нет: GhostSceneViewTests работает с чистым объектом без WPF-элементов; единственный WPF-тест TextOnPill (GhostRenderHelpersTests.cs:60) идёт через StaRunner, тот создаёт STA-поток без окна и без Dispatcher (StaRunner.cs:16-29). Тесты зовут поверхность новых типов (scene.EffectiveScale, SetStaticView, Framed, Frame, UpdateCameraTarget, TargetXm/Z, Project, DepthFactor, Reset, BoundsOf, ReferenceRootPoint; GhostRenderHelpers.Quad/ConeGeometry/MakeText/TextOnPill), копий кода нет. Размеры 99 и 61.

6: подтверждено. Полный Read GhostCanvas.cs: все using заняты (System: Math, DateTime, Func; System.Windows.Media включает VisualTreeHelper, используется на 665); неиспользуемых полей и методов нет: SceneCenterYm на 347, targetXm/targetZm на 409 и 424, cameraYawRad на 259, 406, 429; обёртки Quad, ConeGeometry, MakeText, TextOnPill, Project, DepthFactor, Solve, DrawnUserFrame, UpdateCameraTarget все вызываются; константа CameraDistanceM из холста ушла без остатка.

7: подтверждено как готовая строка ведущего (без прогона, по запрету брифа). Строка Core: Core 950 (полный ряд: Capture 93, Voice 23, View 1168, отказов 0; 24.12.2026, основная ветка cd56961 после слияния; npm run check целиком, тестов 35).

8: подтверждено. GhostCanvas.cs 386 строк кода по locfile, совпадает с заявленным. UpdateCameraTarget: в BoundsOf первым оператором в обеих версиях (старый 326 / GhostSceneView.cs:156), в ReferenceRootPoint после null-проверки в обеих (старый 425 / GhostSceneView.cs:252); порядок вызовов прежний. Запасной масштаб ActualHeight / 3.2 на всех пяти вызовах один и тот же: GhostCanvas.cs:87, 282, 290, 300, 307.

Неверно или неточно: нет.

Пропущено: нет. Единственное непроверяемое в моём режиме: пункты 7 (сборка/тесты в основной ветке) приняты как готовые строки ведущего без самостоятельного прогона, что прямо предписано брифом.

## Отчёт критика, партия 68, часть ea5

Отчёт по брифу crit-ea5 (партия 68, часть ea5, SceneCanvas.cs, коммит 1a963b1 в main, ветка main, только чтение).

Подтверждено: 1, 2, 3, 4, 5, 6, 7, 8.

1: подтверждено, locfile (node C:/work/dancelab/.pm/locfile.cjs): AxonSceneShapes.cs 168, SceneViews.cs 95, SceneTextStack.cs 28, AxonSceneShapesTests.cs 117, SceneViewsTests.cs 147, SceneTextStackTests.cs 89, все новые файлы и тесты не больше 200. SceneCanvas.cs 227 (больше 200, но пункт 8 снимает лимит: предел задачи 230, выполнен).

2: подтверждено, публичная поверхность прежняя: свойства HintFontSize/LabelFontSize/TrackerId (старый файл строки 60, 65, 71; новый C:/work/dancelab/tools/player_trial/SceneCanvas.cs:62, 67, 73, те же типы и значения по умолчанию), оба конструктора (старый 73, 84; новый 75, 87), девять публичных методов SetAxonScene, RotateAxon, AxonViewYawDegrees, AxonViewPitchDegrees, AxonSummary, AxonDrawBounds, AxonLabelsClearOfDrawing, SetFloor, SetUsers (старый 96-167; новый 100-171), имена, сигнатуры, доступность и тела совпадают; вложенных типов нет ни там, ни там; единственное добавление, приватное поле textStack и его инициализация в обоих конструкторах (SceneCanvas.cs:32, 77, 89).

3: подтверждено, отчёт ведущего C:/work/dancelab/.pm/out/c3/_mc_s33-scenecanvas.txt, раздел «removed lines with no matching added line»: ровно 52 строки (строки 17-68 файла), все 52 нашли пару в новых файлах. Совпадение с точностью до переименований: MakeText/Caption/Text → textStack.MakeText/textStack.Caption/textStack.Text; DrawFront/DrawTop → SceneViews.DrawFront/SceneViews.DrawTop (перевод в статические методы: пол, ready, users, trackerId, перья и drawText в параметрах); CollectAxonShapes → AxonSceneShapes.Collect (статический вход плюс конструктор: w/h, yaw/pitch, cos/sin, cx/cy в поля из параметров, локальные функции Project/Line/Dot/Label в методы экземпляра, GridPen→gridPen, LabelBrush→labelBrush, TrackerId→trackerId); приватная обёртка DrawUser удалена, её единственная строка SkeletonBones.Draw вписана в три места вызова (SceneViews.cs:79, 117; AxonSceneShapes.cs:198) с sink/drawText явно; VisualTreeHelper.GetDpi(this) → GetDpi(owner) (SceneTextStack.cs:26, owner это сам холст, SceneCanvas.cs:77, 89). Строк, где логика отличается: не нашёл. Все 52 расхождения механические и объявлены в отчёте исполнителя.

4: подтверждено, по парам построчно:
- сбор фигур: старый CollectAxonShapes (255-363) против AxonSceneShapes.cs: порядок секций Build (81-89: пол → экран → сенсоры → игрок → пользователи) совпадает с порядком старого тела (282-360), тела секций совпадают строка в строку (AddFloorGrid 106-118 против 281-291, AddScreen 121-135 против 293-305, AddSensors 138-169 против 307-336, AddPlayer 172-191 против 338-354, AddUsers 194-200 против 356-360), Project (91-97 против 269-275) и Line/Dot/Label (99-103 против 277-279) без изменений;
- виды: SceneViews.cs DrawFront (24-81 против старого 442-489) и DrawTop (84-119 против 492-519), те же масштабы (h/3.2; Math.Min((h-40)/5.0, w/5.0)), те же циклы, условия пропуска меток (63-72 против 468-483), та же точка сенсора (112 против 512), порядок вычислений прежний;
- текстовый стек: SceneTextStack.cs MakeText/Caption/Text (24-39 против старого 527-542) совпадают, разница только this→owner;
- остаток: OnRender (новый 173-204 против старого 169-200), DrawAxon (211-228 против 207-224), BuildAxonShapes (236-252 против 236-250, тот же порядок Collect при масштабе 1 → FitToCanvas → Place), обработчики ввода (256-328 против 367-439), совпадают.

5: подтверждено, файлы существуют, grep -c: [Fact] 6 + 5 + 4 = 15, [Theory] 0 (всего ровно 15, как заявлено: AxonSceneShapesTests.cs:47, 58, 70, 82, 94, 108; SceneViewsTests.cs:84, 98, 113, 127, 147; SceneTextStackTests.cs:51, 63, 75, 89); окна нет: grep «new Window|Application|Dispatcher» по трём файлам пуст, рисование в DrawingVisual.RenderOpen (SceneViewsTests.cs:36-37, SceneTextStackTests.cs:18-19); поток один, STA через существующий хелпер StaRunner (tests/DanceLab.View.Tests/StaRunner.cs:16-29, обычный Thread с ApartmentState.STA без диспетчера, хелпер остался от задачи T109lt, новых потоков интерфейса нет); размеры 117/147/89; тесты обращаются к поверхности: AxonSceneShapes.Collect (AxonSceneShapesTests.cs:41), SceneViews.DrawFront/DrawTop (SceneViewsTests.cs:90, 104, 119, 136, 156), SceneTextStack MakeText/Caption/Text (SceneTextStackTests.cs:57, 69, 82, 95), копии кода проверяемой логики в тестах нет.

6: подтверждено, в новом SceneCanvas.cs перенесённых членов не осталось: grep по именам MakeText/Caption/Text/DrawUser/CollectAxonShapes/DrawFront/DrawTop/FloorPen/CaptionPillBrush/AxonScreenPen/AxonSensorPen/AxonPlayerPen без префикса textStack./SceneViews. пуст; все 8 using используются (Globalization исчезла вместе с переносом форматирования строк), все поля читаются (проверено по полному тексту файла, 331 строка).

7: подтверждено (приведено, сверка по брифу не требуется), строка Core: Core 950, Capture 93, Voice 23, View 1168, отказов 0 (24.12.2026, main cd56961, после слияния всех задач партии); для ea5 в копии View 1148 (1133 → 1148, +15), совпадает с коммит-сообщением 1a963b1 и отчётом исполнителя. Сборку и тесты не запускал (запрет брифа).

8: подтверждено, SceneCanvas.cs 227 строк кода (locfile), пункт 1 к нему не применён, предел 230 выполнен; floorY продублирован в AddPlayer: AxonSceneShapes.cs:108 и AxonSceneShapes.cs:179, оба раза одно выражение -(axonFloor?.SensorHeightM ?? 0.0) по одному и тому же readonly-полю axonFloor (задаётся в конструкторе, строка 72), значения одинаковы, поведение старого единого вычисления (старый файл, строка 282) сохранено; обёртка DrawUser в SceneCanvas.cs отсутствует; порядок секций сбора фигур против старого единого метода совпадает (см. пункт 4).

Неверно или неточно: нет.

Пропущено: нет.

Полный прогон: не запускался (бриф запрещает сборку и тесты в основной папке); проверки, locfile, git show 1a963b1^ (чтение в temp), построчное сравнение старого и новых файлов, grep-подсчёты Fact/Theory и остатков имён: расхождений не найдено.

## Отчёт критика, партия 68, часть sg4

Проверка завершена. Отчёт по брифу crit-sg4.

Подтверждено:

1: подтверждено. locfile.cjs (node C:/work/dancelab/.pm/locfile.cjs, все файлы tools/capture_report): scene.ts 55, run_io.ts 40, noise.ts 59, geometry.ts 78, planes.ts 68, cloud.ts 39, analyze.ts 135; тесты: analyze.test 48, cloud.test 47, geometry.test 22, noise.test 49, planes.test 35, run_io.test 37. Каждый не больше 200.

3: подтверждено. Единственная несовпавшая строка из отчёта ведущего (_mc_s41-scenereport.txt:24): старый scene.ts:122 `function cross(a: number[], b: number[]): [number, number, number] {`, новый geometry.ts:14 `export function cross(...)`. Различие только в ключевом слове export (видимость, не логика); тело old:123 совпадает с geometry.ts:15 посимвольно. Причина: cross импортируют planes.ts:2 и cloud.ts:2.

4: подтверждено, все пары «та же логика», тела совпадают построчно: analyzeScene old 335-445 = analyze.ts 36-146; readDepth old 28-37 = run_io.ts 21-30; readSceneHints old 39-53 = run_io.ts 32-46; noiseByDistance old 96-115 = noise.ts 45-64; pixelStats old 61-86 = noise.ts 10-35; backproject old 117-120 = geometry.ts 9-12; cross old 122-124 = geometry.ts 14-16; smallestEigenvector old 127-168 = geometry.ts 19-60 (приватный в обоих); fitPlane old 170-193 = geometry.ts 62-85; rng old 196-205 = planes.ts 5-14; distanceTolerance old 216 = planes.ts 25; findPlanes old 218-267 = planes.ts 27-76; meanCloud old 269-282 = cloud.ts 7-20; planeExtent old 285-305 = cloud.ts 23-43; formatScene old 447-478 = scene.ts 23-54; CLI-блок old 480-488 = scene.ts 56-64. Также совпали типы и константы: Intrinsics/DepthCube/DEFAULT_INTRINSICS old 7-21 = run_io.ts 5-19; Plane old 23-26 = geometry.ts 4-7; PixelStats/NoiseBin = noise.ts 4-8, 37-43; FoundPlane old 207-213 = planes.ts 16-22; MIN_EXTENT_M/dot/angleDeg old 307-309 = analyze.ts 8-10; SceneReport old 311-333 = analyze.ts 12-34.

5: подтверждено. git diff-tree 49dd8df: в списке изменений scene.test.ts и drift.ts отсутствуют (изменены только scene.ts, package.json, 12 новых файлов, отчёт). Импорты читателей работают через фасад: drift.ts:6 (analyzeScene, readDepth, readSceneHints, type SceneReport) и scene.test.ts:3 (analyzeScene, backproject, DEFAULT_INTRINSICS, findPlanes, fitPlane, noiseByDistance, pixelStats, rng, type DepthCube, type Plane) покрываются реэкспортами scene.ts:11-21.

6: подтверждено. Шесть файлов существуют (вывод locfile). Сумма test(: 3+4+3+3+4+4 = 21 (grep -c "test(" по шести файлам). grep "data/|readdirSync|readFileSync" по шести новым тестам: 0 совпадений; run_io.test.ts:8-9 создаёт синтетику через mkdtempSync во временной папке ОС, данные не читает. Импорты из поверхности своих модулей: run_io.test.ts:6 из './run_io.ts'; остальные по диффу ведущего (строки 38, 109-113, 162, 181, 221 отчёта): analyze.test из './analyze.ts', cloud.test из './cloud.ts', geometry.test из './geometry.ts', noise.test из './noise.ts', planes.test из './planes.ts', копий кода нет. package.json:11: скрипт test содержит все шесть новых файлов.

7: подтверждено. В scene.ts нет неиспользуемых импортов: analyzeScene, readDepth, readSceneHints использованы в CLI (scene.ts:62), SceneReport в formatScene (scene.ts:23). Функция нигде не объявлена дважды: readDepth/readSceneHints только в run_io, pixelStats/noiseByDistance в noise, backproject/cross/smallestEigenvector/fitPlane в geometry, rng/distanceTolerance/findPlanes в planes, meanCloud/planeExtent в cloud, analyzeScene в analyze, formatScene в scene.

8: подтверждено по условию брифа (готовые строки ведущего, повторный прогон запрещён: npm не запускался). Проверяемая часть: .gitattributes существует, добавлен коммитом 894c524 (git diff-tree: A .gitattributes), правило `tools//*.ts text eol=lf`.

Неверно или неточно:

2: неточно в части полного паритета экспортов. Все 22 прежних экспорта сохранены с теми же именами, типами и сигнатурами (попарная сверка старого scene.ts:7-447 с модулями и scene.ts:11-21), но фасад добавил один новый экспорт cross (scene.ts:15), которого в старом файле не было: старый scene.ts:122 объявлял его приватным. Читателям не вредит (расширение множества), поведение отчёта не меняет.

Пропущено:

Фактический запуск npm run check не выполнялся (запрещён брифом), поэтому прохождение проверки в main принято по готовым строкам ведущего без независимого прогона. Сверка вывода formatScene на настоящих записях не делалась (данные владельца читать запрещено); поведенческая эквивалентность подтверждена только попарным сравнением кода и неизменностью читателей.

Полный прогон: dotnet build/test не требовались, npm run check не запускался (запрещено брифом) - прогонов 0.

Вне чек-листа замечаний нет. Останавливаюсь.

## Отчёт критика, партия 68, часть sg5

Проверка завершена, 13 вызовов инструментов. Отчёт по брифу crit-sg5.

Подтверждено:

1: подтверждено. Старая версия (git show be9cf53^:tools/player_trial/Regression/Drivers.cs) имела 27 директив using и псевдоним DuoSlotButtons; новая (C:\work\dancelab\tools\player_trial\Regression\Drivers.cs:9-15) имеет 7 using (System, System.Threading.Tasks, System.Windows, System.Windows.Controls, System.Windows.Input, DanceLab.Core.Gestures, DanceLab.Core.Reconstruction): удалено ровно 20 using плюс псевдоним, что совпадает со stat коммита (21 удалённая строка, 0 вставок). Каждый оставшийся using используется: System (Math.Ceiling Drivers.cs:99, Func и TimeSpan :120), System.Threading.Tasks (Task<bool> :120), System.Windows (Window :19, DependencyObject :34, Rect :49), System.Windows.Controls (Button :34, TextBox :43, TextBlock :112, Border :116), System.Windows.Input (Key :124), DanceLab.Core.Gestures (GestureDemo :57; класс объявлен в src/DanceLab.Core/Gestures/GestureDemo.cs:6 в namespace DanceLab.Core.Gestures), DanceLab.Core.Reconstruction (ReconstructedPose :55; src/DanceLab.Core/Reconstruction/Types.cs:4). VoiceFixtures лежит в namespace PlayerTrial (tools/player_trial/Regression/VoiceFixtures.cs:8), using DanceLab.Voice для него не нужен. Поиск по новой версии: LINQ-вызовы (.Select, .Where, .Any и ещё около 30 имён), DuoSlotButtons, CultureInfo, Regex, JsonSerializer, Bitmap, Brush, Pen, FontFamily, Dispatcher, List<, Dictionary<, IReadOnlyList, IEnumerable и типы-представители удалённых пространств DanceLab (SensorFrame, CanonicalPose, AdvisorHttp, TrialSettings, ProfileStore, SceneState, TrackPlayer, VoiceEngine и др.): 0 вхождений.

2: подтверждено. В старой версии была строка using System.Windows.Media; в новой (C:\work\dancelab\tools\player_trial\PauseCameraScreens.cs:10-14) её нет; stat коммита по файлу: 1 удаление, 0 вставок, то есть код не менялся, изменена только эта строка. Поиск по новой версии типов Brush, Pen, Color, Colors, SolidColorBrush, FontFamily, ColorConverter, ImageSource, GradientStop, Brushes, Pens: 0 вхождений.

3: подтверждено. git diff be9cf53^ be9cf53 по трём файлам tests/DanceLab.View.Tests/: все изменённые строки начинаются с "//" (комментарии о расположении помощников и ссылке System.Net.Http); ни одна строка кода, имени или сигнатуры не изменилась.

4: подтверждено. git show --stat be9cf53: ровно 6 файлов: Regression/Drivers.cs, PauseCameraScreens.cs, три тестовых файла и knowledge/status/reports/T111f8sg5-cleanup.md; 38 вставок, 35 удалений, сходится по файлам.

Неверно или неточно:

5: не подтвердил. Бриф запрещает запуск сборки и тестов, независимый прогон невозможен. Числа брифа (Core 950, View 1168) расходятся с зафиксированными: отчёт C:\work\dancelab\knowledge\status\reports\T111f8sg5-cleanup.md, строки 11 и 25, и сообщение коммита be9cf53 дают Core 924, Capture 93, Voice 23, View 1133 (прогон в копии). Числа 950/1168 ни в отчёте, ни в коммите не встречаются; подтвердить их нечем.

Пропущено:

нет.

Полный прогон: не выполнялся, запуск сборки и тестов запрещён брифом.

## Отчёт критика, партия 68, часть f5d2a

Отчёт по партии 68, часть f5d2a, коммит 27379ed в main.

Подтверждено:
- 2: подтверждено. `C:\work\dancelab\src\DanceLab.Core\Flow\Targets.cs:15` теперь `public static partial class Targets` (старая версия, строка 15: без `partial`); остальной файл идентичен старому построчно (сравнил полные тексты 27379ed^ и рабочего дерева). Пять частей `Targets.PreGame.Record.cs`, `Login.cs`, `Profiles.cs`, `Scene.cs`, `Misc.cs` (все в `src/DanceLab.Core/Flow/`): тело класса пустое (строки 11-13), констант и членов нет, в шапке каждой правило имени цели (строки 2-5).
- 3: подтверждено. `C:\work\dancelab\src\DanceLab.Core\Flow\PlayerFlow.PreGame.cs`: при слиянии экрана из двух семейств создаётся копия через CopyRow и подменяется ссылка, входные словари только читаются (строки 83, 93, 97); повтор ключа даёт InvalidOperationException с именем экрана, ключа и обоих семейств (строки 89-90); MergeScreenRow копирует существующую строку (строка 114) и бросает при повторе ключа (строки 117-121); PressCell строит ключ `new FlowKey(CommandKind.Press, target)` (строка 139) с одним вариантом `new FlowEdge(guard, to, action)` (строка 138).
- 4: подтверждено. Все пять функций возвращают пустой словарь: `PlayerFlow.PreGame.Record.cs:15`, `Login.cs:15`, `Profiles.cs:15`, `Scene.cs:15`, `Misc.cs:15`; все пять вызываются в PreGameFamilies (PlayerFlow.PreGame.cs:31-41).
- 5: подтверждено. `C:\work\dancelab\tests\DanceLab.Core.Tests\PlayerFlowPreGameTests.cs`: ровно 7 атрибутов Fact (строки 47, 70, 89, 116, 131, 148, 162), Theory нет; Window не упоминается (файл 171 строка, прочитан целиком); наборы выдуманные («Test.A», семейства Test1/Test2/TestScreens/TestFamily), проверяют MergePreGameFamilies (строки 57, 78, 122), MergeScreenRow (строки 104, 138) и PressCell (строки 152, 165), а не копию кода.
- 6: подтверждено. `git show --stat 27379ed`: 15 файлов, 518 вставок, 1 удаление; из них 11 в `src/DanceLab.Core/Flow/`, один файл тестов `tests/DanceLab.Core.Tests/PlayerFlowPreGameTests.cs`, один отчёт `knowledge/status/reports/T111f5d2a-pre-game-skeleton.md`; файлов вне этих трёх групп нет.

Неверно или неточно:
- 1: неточно в одной детали. Заявлено «сначала собирает ScreensRows и PlayRows как раньше, затем вливает», фактически вливание стоит между ними: цикл ScreensRows (PlayerFlow.cs:67-70), затем MergePreGameFamilies(PreGameFamilies()) (строки 76-86), затем PlayRows (строки 88-91); в старой версии PlayRows шёл сразу после ScreensRows (старый PlayerFlow.cs:72-75). Остальное по пункту подтверждено: с пустыми наборами MergePreGameFamilies возвращает пустой словарь (PlayerFlow.PreGame.cs:62-101) и в таблицу не добавляется ни ключа, ни состояния; RowlessStates прежний (старый:104, новый PlayerFlow.cs:120); публичная поверхность Table, Actions, Guards, States построчно та же (новые строки 101, 107, 112, 117 против старых 85, 91, 96, 101).

Пропущено:
- 7: не подтвердил: бриф запрещает запуск сборки и тестов, поэтому числа (Core 950, Capture 93, Voice 23, View 1168, отказов 0, 0 ошибок и предупреждений) независимым прогоном не проверены; они существуют только как заявление (в том числе в сообщении коммита a0e035e в main).

Полный прогон: не выполнялся (запрет брифа на сборку и тесты); проверка выполнена чтением кода и git show.

## Отчёт критика, партия 68, часть f5d2b

Проверка завершена, все семь пунктов разобраны по коду и коммиту. Отчёт:

Подтверждено:

1: подтверждено. Старые конструкторы дословно прежние (C:\work\dancelab\tools\player_trial\BandItem.cs:17-26 и 30-39 против git show 52e623f^:tools/player_trial/BandItem.cs); в обоих Kind = null и Target = null (BandItem.cs:24-25, 37-38); свойства Text, Click, Selected, IsTarget, View не менялись (BandItem.cs:69-81).
2: подтверждено. BandItem.cs:44: `BandItem(string text, CommandKind kind, string target, bool selected = false, bool isTarget = true)`; BandItem.cs:57: `BandItem(string text, CommandKind kind, string target, FrameworkElement? view, bool selected = false)`; Click = null в обоих (BandItem.cs:47, 60).
3: подтверждено. Band.cs (C:\work\dancelab\tools\player_trial\Band.cs): ветка команды 134-141 ставит FlowDecl.SetKind (139) и FlowDecl.SetTarget (140), ни button.Click +=, ни Gesture.SetAction в ней нет; ветка действия 142-150 содержит обе прежние строки (147, 148) без изменений; button.Tag общая строка до ветки (Band.cs:133); порядок прежний: MakeBandButton (132), Tag (133), ветка, MarkTargetSelected (152), добавления (153-155), как в старой версии файла.
4: подтверждено. git show --stat 52e623f: ровно 4 файла, BandItem.cs, Band.cs, новый tests/DanceLab.View.Tests/BandCommandTests.cs (+162), отчёт knowledge/status/reports/T111f5d2b-band-command.md (+38); файлов экранов в коммите нет, существующие вызовы new BandItem не тронуты.
5: подтверждено. C:\work\dancelab\tests\DanceLab.View.Tests\BandCommandTests.cs: атрибуты [Fact] на строках 46, 64, 80, 95, 112, 127, итого ровно 6, [Theory] нет; каждый тест через StaRunner.Run (49, 67, 83, 98, 115, 130); окно не создаётся (RootGrid с Measure/Arrange, 37-39), читаются Band.SetBand, BandButtons и конструкторы BandItem.
7: подтверждено. C:\work\dancelab\tools\player_trial\Input\PointerInput.cs:35-52: при объявленном виде подаёт команду один раз (Press на 44 или Submit на 48), e.Handled нигде не присваивается; кнопка без команды не получает ничего (40-51). C:\work\dancelab\tools\player_trial\GestureController.cs:755-771: при FlowDecl.GetKind != null возврат на строке 760, до RaiseEvent(Click) (765) и Gesture.GetAction (769) не доходит. У командной кнопки нет ни своего обработчика Click, ни Gesture.SetAction (Band.cs:134-141), поэтому второго вызова действия нет: мышь идёт только через PointerInput, жест подаёт команду отдельным источником, Activate ранний возврат делает.

Неверно или нетично: нет.

Пропущено:

6: не подтвердил. Сборку и тесты запускать запрещено брифом, независимого прогона нет. Числа Core 950, Capture 93, Voice 23, View 1168, отказов 0 дословно совпадают с записью в сообщении коммита cd56961 (git log -6, «main cd56961: Core 950, View 1168, Capture 93, Voice 23, отказов 0»), но это зафиксированные строки ведущего, а не моя проверка.

Полный прогон: не выполнялся, запрет брифа (только чтение); вне чек-листа замечаний нет. Останавливаюсь.

## Отчёт критика, партия 68, часть f5d2c

Проверка завершена, все evidence собраны. Отчёт.

## Подтверждено

1: подтверждено, в старом диапазоне ровно 54 строки подписок (`sub_lines_old=54`); построчная реконструкция (вызовы методов развёрнуты в тела из файлов семейств) совпала со старым текстом 134 строки, 0 расхождений байт-в-байт, включая лямбды и комментарии; глобально по всем событиям: старый MainWindow.cs 106 подписок против новых файлов + нового MainWindow.cs 106, симметрическая разность пуста (нет потерь и дублей); четыре оставшиеся подписки (preGame.DebugRequested, gestures.Activated, voice.StatusChanged, preGame.VoiceToggled) встречаются ровно по одному разу.

2: подтверждено, порядок подписок совпадает (последовательность 54 событий идентична, `order equal: True`); прочие операторы (inputOptions/machine/actions/guards/coordinator/userInput, attemptFlow, gestureInput/pointerInput/keyboardInput, voice 1650, voiceInput 1652, voice.VoiceAllowed 1654, profilesPath 1673-1675, advisor 1739) воспроизведены на тех же позициях относительно подписок, 0 построчных расхождений; вызовы стоят на местах первых строк блоков (hunk'и: @@ -1645,4 +1645,2 @@, @@ -1655,16 +1653,3 @@, @@ -1676,60 +1661,8 @@, @@ -1740,3 +1673,2 @@).

3: подтверждено, 14 методов `private void Subscribe...()` (MainWindow.Flow.Login.cs:12,33,50; MainWindow.Flow.Misc.cs:12,19; MainWindow.Flow.Scene.cs:12,17,29; MainWindow.Flow.Profiles.cs:11,17,25; MainWindow.Flow.Record.cs:12,20,35), ничего не возвращают, каждый определён один раз и вызван один раз (14 вызовов в MainWindow.cs:1645-1674, дублей нет). Все имена из лямбд, поля класса: scene (MainWindow.cs:592), remeasureProfileId (MainWindow.cs:381), tuning, preGame, voice, voiceInput, advisor, ritualMatch, ritualMeasures, duoConfirmDeclined, sceneSetupActive, sceneSetupStage, speedSlider (поля в частичных файлах player_trial); единственные типизированные объявления этих имён в старом файле, строки 140, 375, 376, 669, все до начала конструктора (конструктор со строки 1038), var-объявлений нет; GhostSceneView scene в GhostCanvas.cs:59, поле другого класса. Уточнение: модификатор `private`, а не ключевое слово `internal`; по смыслу пункта (члены класса, не публичный API), соответствует.

4: подтверждено, `git show --stat 591d015`: ровно 7 файлов: отчёт knowledge/status/reports/T111f5d2c-flow-families.md, пять новых MainWindow.Flow.*.cs, MainWindow.cs. Дополнительно: `git diff --stat 591d015 HEAD` по этим шести файлам кода пуст, рабочее дерево соответствует коммиту.

6: подтверждено, все hunk'и диффа MainWindow.cs лежат в старых строках 1645-1742, вне диапазона файл не менялся; глобальный счётчик подписок подтверждает сохранность и game.* событий (симметрическая разность пуста).

## Неверно или неточно

3 (частность): в брифе «методы семейств внутренние», в коде модификатор `private` (MainWindow.Flow.Login.cs:12 и далее), не `internal`. Поведение не меняет, отмечаю как расхождение формулировки.

## Пропущено

5: не подтвердил, бриф запрещает запускать сборку и тесты, независимый прогон невозможен. Наблюдение: числа брифа (Core 950, View 1168) не совпадают с числами отчёта исполнителя (knowledge/status/reports/T111f5d2c-flow-families.md:104-108: Core 924 из них 922 passed + 2 skipped, View 1133); правдоподобная причина, другие коммиты, вошедшие в main позже (HEAD 1a963b1 упоминает View 1133 → 1148), но это не проверка. Проверку окна ведущий делает отдельно, как указано в брифе.

Полный прогон: запрещён брифом (сборка и тесты не запускались); выполнены: python-реконструкция развёрнутой последовательности (0 расхождений на 134 строки), подсчёт подписок старый/новый (54/54, 106/106, разность пуста), git show --stat и git diff -U0 591d015^ 591d015, все пройдены.
