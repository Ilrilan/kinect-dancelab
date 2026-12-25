# T111f8cl2: зачистка со стороны экрана до игры (неточные комментарии, мёртвые обёртки)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/cl2-pregame (ветка cl2-pregame, от main)

## Сделано

1. Пункт 1. C:/work/dancelab-wt/cl2-pregame/tools/player_trial/LoginRitualState.cs: в шапке
   (бывшая строка 6) предложение заменено на "состояние ритуала живёт в самом типе, элементы
   экрана остаются в PreGameChrome и приходят через chrome."; в док-комментарии типа (бывшие
   строки 18-19) слова заменены на "состояние, которое читают другие типы, открыто
   свойствами; установщики двух свойств внутренние, их пишет свойство-переходник класса для
   тестов (FlowLoginSoloStepsTests)". Факт проверен: internal set у RitualState (строка 48) и
   RitualMatch (строка 52), их пишут переходники ritualState/ritualMatch
   (tools/player_trial/PreGameChrome.Login.cs, строки 377-388) из тестов FlowLoginSoloStepsTests.
2. Пункт 2, три исправленных комментария (все со ссылкой на ChromeGridMetrics.cs, размеры по
   окну, T111f8pg6):
   - tools/player_trial/PreGameChrome.SceneCheck.cs, строки 111-112 (UpdateSceneCheckMockSize):
     "зовут PreGameChrome.cs (SizeChanged хоста, стр. 1128, и построение экрана, стр. 1311)"
     заменено на "зовут ChromeGridMetrics.cs (размеры по окну, T111f8pg6) и конструктор класса"
     (факт: ChromeGridMetrics.cs:55; PreGameChrome.cs:380, SizeChanged в конструкторе).
   - tools/player_trial/PreGameChrome.Tutorial.cs, строка 198 (PlaceTutorialColumn): "метод
     читают PreGameChrome.cs и RebuildTutorial" заменено на "метод читают ChromeGridMetrics.cs
     (размеры по окну, T111f8pg6) и RebuildTutorial" (факт: ChromeGridMetrics.cs:80; строка 149).
   - tools/player_trial/PreGameChrome.Tutorial.cs, строка 204 (MentorPanelGeometry): "метод
     читает PreGameChrome.cs" заменено на "метод читает ChromeGridMetrics.cs (размеры по окну,
     T111f8pg6)" (факт: ChromeGridMetrics.cs:74).
3. Пункт 3. tools/player_trial/PreGameChrome.Card.cs: обе обёртки сняты вместе с
   док-комментариями (бывшие строки 187-190). Читателей голым именем нет: поиск
   MakeStars/FormatDuration по tools/player_trial и tests находит только определения
   (RecordCardStars.cs:20, 42), сами обёртки и тесты RecordCardStarsTests.cs через имя класса.
   Минус две строки кода.
4. Пункт 4 (обёртки сняты, пункт выполнен):
   - tools/player_trial/RecordCardStars.cs, бывшая строка 3: предложение про вызовы через
     прежние обёртки снято (конец предыдущего предложения переведён с ";" на ".").
   - tools/player_trial/RecordsCardFactory.cs, строка 4: скобки заменены на
     "RecordCardStars.FormatDuration и RecordCardStars.MakeStars через RecordsLibrary".
   - tools/player_trial/RecordsLibrary.cs, строка 53: имена приведены к коду строки 54:
     "RecordCardStars.FormatDuration и RecordCardStars.MakeStars".
5. Пункт 5. Из 16 имён семь не встречаются вовсе (voiceLevelTrack, sceneParamsView, BandCount,
   PageIndicatorVisible, PageRingForwardElement, PageRingBackwardElement, RefreshBandFrame).
   Исправлено одно ложное сказание: tools/player_trial/PreGameChrome.Styles.cs, строки 9-10:
   "карточка RecordCard приватно вложена в PreGameChrome.cs" заменено на "карточка RecordCard: 
   внутренний тип RecordsLibrary.cs" (факт: RecordsLibrary.cs:168, T111f8pg5a; то же утверждают
   строки 5-6 и 45 самого RecordsLibrary.cs). Остальные совпадения - только код либо верные и
   исторические комментарии (проверены чтением Styles.cs:1-10, RecordsLibrary.cs:1-6,
   Profiles.cs:264-274).
6. Самопроверка отступов (git diff + pairs_norm, требование wsonly 0):
   LoginRitualState: pairs 4, same 2, wsonly 0, differs 0, unpaired 2;
   PreGameChrome.Card: pairs 4, same 0, wsonly 0, differs 0, unpaired 4;
   PreGameChrome.SceneCheck: pairs 2, same 2, wsonly 0, differs 0, unpaired 0;
   PreGameChrome.Tutorial: pairs 2, same 2, wsonly 0, differs 0, unpaired 0;
   PreGameChrome.Styles: pairs 2, same 2, wsonly 0, differs 0, unpaired 0;
   RecordCardStars: pairs 2, same 1, wsonly 0, differs 0, unpaired 1;
   RecordsCardFactory: pairs 1, same 1, wsonly 0, differs 0, unpaired 0;
   RecordsLibrary: pairs 1, same 1, wsonly 0, differs 0, unpaired 0
   (unpaired - добавленные и снятые строки, не пары замен).
7. Полная проверка: bash /c/work/dancelab/.pm/copy_check.sh cl2-pregame cl2 - сборка без
   ошибок и предупреждений (build exit 0), четыре строки Passed!, отказов 0:
   Core: Passed 1085, Skipped 2; Capture: Passed 93; Voice: Passed 22, Skipped 1;
   View: Passed 2475. Числа тестов до правок (бриф) и после: Core 1085 (2 пропуска),
   Capture 93, Voice 22 (1 пропуск) - без изменений; View 2475.
8. Размеры изменённых файлов (locfile, строки кода), до и после:
   LoginRitualState.cs 81 / 81; PreGameChrome.Card.cs 140 / 138 (минус две);
   PreGameChrome.SceneCheck.cs 158 / 158; PreGameChrome.Tutorial.cs 145 / 145;
   PreGameChrome.Styles.cs 164 / 164; RecordCardStars.cs 37 / 37;
   RecordsCardFactory.cs 62 / 62; RecordsLibrary.cs 105 / 105. Как и ожидал бриф, строки кода
   изменились только в PreGameChrome.Card.cs, минус две.

## Неверно или неточно

1. Пункт 2, ожидаемое место "часть SceneParams, около строк 52-53" не подтвердилось: в
   tools/player_trial/PreGameChrome.SceneParams.cs поиск "PreGameChrome.cs" находит только
   строки 2, 31 (шапка, история переноса) и 308 (разделитель T111f8pg); возле строк 52-53
   комментария, называющего читателем главный файл, нет - править нечего.
2. Пункт 2, ожидаемое место "часть SceneCheck, около строк 196-197" (второе): строка 196 -
   разделитель "// --- T111f8pg: члены перенесены сюда из PreGameChrome.cs ..." (история
   переноса, бриф велит такие не трогать); соседний док-комментарий sceneCheckScreen
   (строки 197-199) читателя не называет. Исправлено только место у строк 109-112.
3. Наблюдение к mandated формулировке пункта 1: internal set в LoginRitualState.cs имеют
   четыре свойства (RitualState 48, RitualMatch 52, LeaderCount 57, LeaderCaption 59);
   формулировка брифа говорит о двух - RitualState и RitualMatch, которые пишут тест-переходники
   (PreGameChrome.Login.cs:377-388). Формулировка применена дословно, как велит бриф; для
   LeaderCount/LeaderCaption она неверно не является - их установщики пишет сам держатель.

## Пропущено

Нет. Все пять пунктов брифа выполнены, проверки пройдены, бюджет не исчерпан.


## Первый контур ведущего (20:34 мск)

Проверено по копии cl2-pregame против базы 1f471cc4.

- Порог по журналам копии: сборка без ошибок и предупреждений, четыре строки прохождений, отказов 0, вида 2475.
- Дифф прочитан целиком: восемь файлов, 13 добавленных и 16 снятых строк. Снятые строки кода: две мёртвые обёртки MakeStars и FormatDuration с их док-комментариями; всё остальное комментарии.
- Парность строк: 18 пар, изменившихся только пробелами 0.
- Размеры: PreGameChrome.Card.cs 140 -> 138, остальные без изменения числа строк кода.

Принятые отклонения

- Два ожидаемых места правки комментариев из брифа не подтвердились (в части SceneParams нужной строки нет, в части SceneCheck соседняя строка относится к истории переноса); исправлены три комментария по факту.
- Найдено и поправлено одно устаревшее сказание после задачи T111f8pg5a (шапка части стиля о вложенной карточке RecordCard).
- Замечание исполнителя: внутренние установщики в LoginRitualState имеют четыре свойства, формулировка брифа говорила о двух; применена формулировка брифа. Уточнение оставлено следующей зачистке.
