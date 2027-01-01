# Ревью T112s-c1 (первый контур)

Вердикт: не блокирует. Блокирующих замечаний нет. Замечаний 5: два «стоит поправить» и три заметки, все не блокирующие.

Объём: main...t112sc1, коммиты d8bd49fe (код) и cde097d4 (отчёт задачи). Код: 13 рабочих файлов tools/player (31 литерал заменён на константы, включая регрессию Regression/UiGameScreensRegression.cs), tools/player/BandItem.cs (+6: две константы с док-комментариями), tests/DanceLab.View.Tests/AttemptStageOpsTests.cs (+31: тест StagePlay_EveryDriverStep_NoDefault).

## Блокирует

Пусто.

## Стоит поправить

1. Не блокирующее. Исключения теста проверены только в одну сторону. Тест исключает из перебора 5 имён (tests/DanceLab.View.Tests/AttemptStageOpsTests.cs:160 `if (!PlaySteps.HasStopSuffix(name) && name != PlaySteps.Prepare)`), но не проверяет, что для них StagePlay бросает. Бросание закреплено лишь для части имён: tests/DanceLab.View.Tests/AttemptStageTests.cs:131-133 (PauseMenu.Stop, Paused.Stop, "чужой-шаг"); `grep -rn -E "StagePlay\(PlaySteps\.Prepare" tests tools --include=*.cs` даёт 0 строк. Следствие: если позже в switch добавят case PlaySteps.Prepare (или PauseCamera.Stop, PauseViews.Stop), ни один тест не покраснеет, а комментарий теста (:149) станет ложным. Поправка без изменения продукта: второй цикл в этом же тесте, Assert.Throws<ArgumentException> для исключённых имён (Prepare и четыре .Stop).

2. Не блокирующее. Обоснование места констант неверно. Отчёт задачи (knowledge/status/reports/T112s-c1.md:9-10: «BandItem - то место, на которое уже ссылается каждый строитель лент») и бриф ревью («на него уже ссылаются все пользователи») говорят, что ссылки на BandItem у пользователей уже были. Проверка `git show main:tools/player/<файл>.cs | grep -c BandItem`: Band.cs 6, ContentRows.cs 3, PauseBandLayout.cs 1; BottomBand.cs, FinalBand.cs, HeaderView.cs, PageIndicator.cs, PauseMenuBand.cs, PreGameChrome.Header.cs, TopBand.cs, Features/GestureTargetScanner.cs, HaloLayout.cs, Regression/UiGameScreensRegression.cs по 0. Итого 10 из 13 файлов-пользователей получили новую ссылку на тип BandItem, в том числе строители FinalBand.cs и PauseMenuBand.cs. На уровне сборки новой зависимости нет (та же сборка; тесты видят internal через tools/player/InternalsVisibleTo.cs:3), значения и поведение не затронуты. Поправка: исправить формулировку в отчёте задачи; переносить константы в нейтральный файл (рядом с GestureTargetScanner, читателем обоих тегов) не обязательно, на усмотрение ПМ.

## Заметки

3. Не блокирующее, требует решения ПМ. Требование 2 брифа в буквальном виде («для каждого имени из PlaySteps вызов StagePlay не бросает ArgumentException») не выполнимо для 5 имён из 14 без изменения поведения; исполнитель это честно описал в «Не подтверждено». Тест свою задачу выполняет (сигнализирует о новом имени, об убранном case и о сжатии All). В комментарии теста (:149) не сказано главное: Prepare ставит автомат по строкам таблицы, поэтому для него ArgumentException договорной, как и для .Stop.

4. Не блокирующее. Заголовочный комментарий tests/DanceLab.View.Tests/AttemptStageOpsTests.cs:5 («все факты в STA») устарел: новый тест ([Fact], :154) идёт без Run и без STA.

5. Не блокирующее. В tests/DanceLab.View.Tests осталось 27 литералов в 17 файлах (например BottomBandTests.cs:57, HaloLayoutTests.cs:49, TopBandTests.cs:29). Это правильно: тесты сверяют значение независимо от константы. Бриф замены в тестах не требовал; в отчёте задачи они не упомянуты, действий не нужно.

## Ответы на вопросы 1-5

1. Да, с оговоркой по обоснованию. `grep -rn -E '"band-target"|"no-gesture"' tools/player --include=*.cs` даёт только две строки: tools/player/BandItem.cs:20 `public const string BandTargetTag = "band-target";` и :23 `public const string NoGestureTag = "no-gesture";`. Значения прежние. Регрессия заменена (Regression/UiGameScreensRegression.cs:66, :69, :72), тексты её сообщений не тронуты. Потребителей тегов вне tools/player в коде нет (поиск по tools, src, tests в *.cs, *.xaml, *.json находит только тесты). Обоснование файла: см. замечание 2, для 10 из 13 пользователей ссылка на BandItem новая; зависимость на уровне сборки не появилась.

2. Да, поведение не изменилось. В 13 рабочих файлах изменены только строки с литералами, комментарии при них сохранены. Сравнения остались строковыми по значению: tools/player/HaloLayout.cs:31 `(targets[i].Element.Tag as string) == BandItem.BandTargetTag`, tools/player/Features/GestureTargetScanner.cs:107 `(element.Tag as string) != BandItem.NoGestureTag`, Regression/UiGameScreensRegression.cs:66-72 (три сравнения с BandItem.NoGestureTag): левый оператор приведён к string, применяются те же строковые операторы == и !=, что и с литералом. Присваивания `Tag = BandItem.NoGestureTag` и `Tag = BandItem.BandTargetTag` (BottomBand.cs:87, :155; TopBand.cs:71, :120; HeaderView.cs:123, :133, :144; PageIndicator.cs:36 и другие): свойство Tag типа object получает ту же интернированную строку, const встраивается компилятором. Тернарник PreGameChrome.Header.cs:75-77 `hide ? BandItem.NoGestureTag : null` сохранил тип string. Сравнений по ссылкам нет ни до, ни после.

3. Подсчёт. src/DanceLab.Core/Flow/PlaySteps.cs:50-66: All содержит 14 имён. Case в tools/player/Features/AttemptStageOps.cs:66-76 девять: Playing, Paused, WaitStartPose, PauseMenu, PauseCamera, PauseViews, Countdown, Final, Preview. Без case пять: Prepare, Paused.Stop, PauseMenu.Stop, PauseCamera.Stop, PauseViews.Stop. Для .Stop ArgumentException договорной: док-комментарий AttemptStageOps.cs:60-61 («их ставит только автомат по строке»), закреплено тестом AttemptStageTests.cs:131-132. Для Prepare: ArgumentError договорной по тому же док-комментарию («прочие имена»), автомат ведёт в Prepare по строкам таблицы: src/DanceLab.Core/Flow/PlayerFlow.Play.cs:142 `When(PlayGuards.Rollback, "ResumeWithRollback", PlaySteps.Prepare)`, :152 `When(PlayGuards.CountdownNotLastTick, "CountdownTickStep", PlaySteps.Prepare)`, PlayerFlow.PlayStart.cs:51 (клетка скорости ведёт в Prepare). До StagePlay Prepare дойти не может: все места вызова в tools/player передают константы (Paused, Playing, Final, PauseMenu, PauseCamera, WaitStartPose, Preview), единственный вызов с переменной tools/player/Shots/GameScreenShotsCarrier.cs:102 `window.Checks.StagePlay(plan.PlayStep)` берёт значения только из tools/player/Shots/ShotGameStatePlan.cs:88-90 (Playing, Countdown, Playing). Дыры продукта нет. Порог девяти: 14 минус 4 (.Stop по HasStopSuffix) минус 1 (Prepare); число 10 имён без суффикса уже закреплено в tests/DanceLab.Core.Tests/PlayStepsTests.cs:29 `Assert.Equal(10, PlaySteps.All.Count(name => !PlaySteps.HasStopSuffix(name)));`. Порог как сигнализация осмыслен: новое имя в All, убранный case или сжатие All дают красный. Принципиально одно: исключения не проверены в обратную сторону (замечание 1). Отбора «шагов водителя» отдельным списком нет: шаги водителя определены как остаток All после вычета шагов автомата.

4. По коду да: при убранном case любого из девяти имён вызов AttemptStageOpsTests.cs:171 `ops.StagePlay(name);` попадает в AttemptStageOps.cs:77 `default: throw new ArgumentException("шаг без постановки водителем: " + step, nameof(step));` и тест красный. Сам прогон не выполнял. Остальные пять тестов класса идут через Run (AttemptStageOpsTests.cs:39-59), который создаёт MediaElement (:47-49) и DispatcherTimer (:52-53) в STA; дифф эти строки и AttemptStageOps.cs не трогает, объяснение «среда» согласуется с кодом; прогоном не подтверждено.

5. Побочных правок нет: в 13 рабочих файлах изменены только 31 строка с литералами; BandItem.cs +6; тест +31; AttemptStageOps.cs в диффе отсутствует (снятый для красного case возвращён). `node tools/code_size/code_size.ts 200` (прогнал сам): «over 200 code lines: 0». Комментарии правдивы, кроме двух мест: AttemptStageOpsTests.cs:5 (замечание 4) и обоснование в отчёте задачи (замечание 2).

## Не подтверждено

- Сборка (0 ошибок, 0 предупреждений) и зелёный прогон StagePlay_EveryDriverStep_NoDefault: не прогонял, роль запрещает сборки и прогоны. По коду тест элементов WPF не создаёт: StubStageOpsHost (AttemptStageOpsTests.cs:19-29), StubAttemptFlow (tests/DanceLab.View.Tests/StubAttemptFlow.cs, создания WPF-объектов нет), у PlayState и CarrierState WPF-полей нет, три соседа переданы как null! и в StagePlay не читаются (AttemptStageOps.cs:62-84). Снято в «Дополнении после правок»: по указанию ведущего сборка и сольный прогон выполнены.
- Красный при убранном case и падение пяти соседних тестов по среде: прогоном не проверял.
- Номера сценариев (S95, S102, S104, S148) в комментариях с текстами спек не сверял: вне брифа.
- Отчёт критика O читал в MAIN (C:/work/dancelab/knowledge/status/reports/solid2-o.md, находки 1 и 3, строки 23 и 25): в копии t112sc1 этого файла нет. Бриф задачи C:/work/dancelab/.pm/briefs/t112s-c1.md читал как названный брифом контракт, хотя бриф ревью запрещает папку .pm: понял запрет как «не читать прочие файлы .pm».

Просмотрено: дифф main...t112sc1 целиком (16 файлов); tools/player/BandItem.cs, Features/AttemptStageOps.cs, Features/GestureTargetScanner.cs, HaloLayout.cs, Shots/ShotGameStatePlan.cs, InternalsVisibleTo.cs; src/DanceLab.Core/Flow/PlaySteps.cs, PlayerFlow.Play.cs, PlayerFlow.PlayStart.cs (поиск); tests/DanceLab.View.Tests/AttemptStageOpsTests.cs, AttemptStageTests.cs, StubAttemptFlow.cs (поиск), tests/DanceLab.Core.Tests/PlayStepsTests.cs (строка 29); отчёты T112s-c1.md и solid2-o.md; брифы review-t112s-c1.md и t112s-c1.md — 17 вызовов

## Дополнение после правок

Проверен коммит 7874515a (ветка t112sc1, поверх cde097d4): два файла, tests/DanceLab.View.Tests/AttemptStageOpsTests.cs и knowledge/status/reports/T112s-c1.md. Попутных правок нет: `git diff --stat cde097d4..7874515a -- tools/player/Features/AttemptStageOps.cs` пусто, то есть заявленный для красного case Prepare в коде отсутствует, как и должно быть по решению ведущего.

Замечание 1: снято. Тест проверяет обратную сторону. tests/DanceLab.View.Tests/AttemptStageOpsTests.cs:160 `var nonDriverNames = new List<string>();`, разбор имён :163 `if (PlaySteps.HasStopSuffix(name) || name == PlaySteps.Prepare)`, :174 `Assert.Equal(5, nonDriverNames.Count);`, второй цикл :182-185 с :184 `Assert.Throws<ArgumentException>(() => ops.StagePlay(name));`. Теперь добавление в StagePlay case Prepare или любого имени с .Stop даёт красный.

Замечание 2: снято. Отчёт задачи knowledge/status/reports/T112s-c1.md:9-11 приведён к фактам: «из 13 правившихся файлов на main на него уже ссылались три - Band.cs, ContentRows.cs, PauseBandLayout.cs; зависимости на уровне сборки не менялись». Совпадает с моей проверкой первого круга (6, 3 и 1 упоминание на main, в остальных десяти файлах 0). Старая фраза «каждый строитель лент» поиском в отчёте не находится.

Замечание 3: снято. Комментарий теста (AttemptStageOpsTests.cs:148-151) говорит, что Prepare ставит автомат по строкам ResumeWithRollback и CountdownTickStep (ссылки PlayerFlow.Play.cs:142 и :152 верны, сверены в первом круге) и что case Prepare не нужен по решению ведущего. Решение ведущего (case Prepare не добавляется) учтено: тест закрепляет бросание для Prepare, значит любое будущее изменение будет осознанным.

Замечание 4: снято. Шапка AttemptStageOpsTests.cs:5-6: «Факты — в STA, кроме теста полноты шагов: он без Run и без STA (T112s-c1)».

Замечание 5: правки не было, по решению ведущего; снятия не требовало.

Прогон (выполнен по указанию ведущего, роль его не предполагала). Сборка командой из брифа задачи: «Предупреждений: 0, Ошибок: 0». `dotnet test tests/DanceLab.View.Tests/DanceLab.View.Tests.csproj --no-build --filter "FullyQualifiedName~StagePlay_EveryDriverStep_NoDefault" -v n --nologo`: «Пройден! : не пройдено 0, пройдено 1, пропущено 0, всего 1». Это снимает пункт «Не подтверждено» о сборке и о зелёном сольном прогоне теста.

Новое замечание (не блокирующее, заметка). Неточность в новом комментарии теста, AttemptStageOpsTests.cs:149-150: «имена с суффиксом .Stop ставят только их владельцы (S102)». По коду имя с .Stop пишет только строка таблицы src/DanceLab.Core/Flow/PlayerFlow.Play.cs:162 `When(PlayGuards.CarrierOpen, "PauseByStopPose", PlaySteps.PauseMenu + PlaySteps.StopSuffix)`, то есть автомат по строке; `WithStop(` вызывающих в коде не имеет. Прежняя формулировка («их ставит автомат по строке») и док-комментарий AttemptStageOps.cs:60-61 точнее. Смысл верный, слово «владельцы» стоит заменить на «автомат по строке таблицы». Ту же формулировку исполнитель повторил в отчёте задачи (T112s-c1.md:67).

Не подтверждено в этом дополнении: красный при добавленном case Prepare (заявлен исполнителем, T112s-c1.md:67-68) мной не воспроизводился, правка кода запрещена; остальные пять тестов класса не гнались по указанию ведущего.

Итог дополнения: не блокирует. Замечания 1, 2, 3, 4 сняты, 5 закрыто решением ведущего, добавлена одна заметка о слове «владельцы».

Просмотрено (дополнение): коммит 7874515a целиком; tests/DanceLab.View.Tests/AttemptStageOpsTests.cs (строки 5-6, 144-186), knowledge/status/reports/T112s-c1.md (строки 9-11, 61-75), src/DanceLab.Core/Flow/PlayerFlow.Play.cs:162 (поиск); сборка и сольный прогон теста — 4 вызова
