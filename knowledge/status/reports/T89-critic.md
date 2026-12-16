# T89/T89b — отчёт критика (второй контур)

Дата: 2026-12-16. Только чтение. Бриф: C:/Users/ilril/AppData/Local/Temp/pg_longdance/critic_t89.txt

Работа идёт, пункты чек-листа дописываются ниже.

## Кодовые проверки (до прогонов)

3: подтверждено — MainWindow.cs:1975-2012 GameTrackTitle(seq, gameForm): игра = RecordCatalog.GenreName(parts[0].TrimStart('g')) + «базовая связка N»/«продвинутая связка N», номер Regex \d+ из parts[4] (mLO5 -> 5); чужой класс (не sBM/sFM, MainWindow.cs:1997-2001) и номер без цифр (2003-2007) -> seq как есть; отладка «LO · базовый · mLO5» (1993-1996). RecordCatalog.cs:58 ["LO"]="Локинг". Форма ставится: LoadRecord MainWindow.cs:1124, SetUiMode MainWindow.cs:2839.

4: подтверждено — GameChrome.cs:676-682 SetCamera(camera, gameForm): игра «Ракурс 5» (int.TryParse после TrimStart('c')), отладка «Ракурс c05». AngleButtonLabel MainWindow.cs:3014-3024: игра — число без ведущего нуля («5»), отладка — cam («c05»); кнопки кольца обновляются в SetUiMode (MainWindow.cs:2841-2845), новые кнопки PopulateAngles MainWindow.cs:3061, SwitchCamera 3128, SwitchAngle 3045 передают форму.

5: подтверждено — PreGameChrome.cs:1626-1649: слова по def.Level(entry.Stats, i) из таблиц words[4][3] («спокойный/средний/быстрый», «мало/умеренно/много» x2, «редко/иногда/часто»); столбик остался (MakeMetricRow, PreGameChrome.cs:1690+, дорожка с заполнением); «рад/с», «об/мин», проценты из карточки удалены (git diff: ToString("0.0")+« рад/с» и ToString("0 %") убраны; grep «рад/с», «об/мин» по tools/player_trial/*.cs — 0).

6: подтверждено — PreGameChrome.cs:1802-1812 MakeRecordCard: column StackPanel: заголовок «Связка N» (24), вторая строка слово уровня («базовая»/«продвинутая», 13), третья длительность; слово на отдельной строке — обрез краем миниатюры (дефект из T88) устранён конструктивно; снимки просмотрены ведущим проекта (бриф).

7: подтверждено, все литералы дословно (grep -F):
- PreGameChrome.cs:764 «Похоже, вы здесь впервые» (heading, phase==Done); :795 «Создайте профиль или выберите из списка» (final, без совпадения); :790 known||suggest -> пусто (строка 789-791, string.Empty); :799 «Повторите движение за призраком или выберите профиль из списка» (final, TimedOut); :787 «Выберите профиль, чтобы смотреть треки без оценки. Для оценки подключите сенсор и запустите окно заново» (!final, без сенсора).
- MainWindow.cs:2968 «Подключите сенсор, чтобы получить оценку» (finalTotal, игра, score null); :2970 ««Старт» запускает попытку с отсчётом, «К трекам» ведёт в библиотеку.»; :2965 «Трек закончен»; :2974-2977 отладка прежняя («без оценки», «Сенсор не видел танцора, итог не накоплен.» + ««Старт» или Space: попытка заново.»).
- PreGameChrome.cs:1311 «Мерки измеряются при входе: встаньте перед сенсором и повторите три движения за призраком»; :1317-1322 MeasuresText без «образцов» (хвост «... торс N см»); :1042 «голос недоступен» (VoiceStatus.NoModel).
- MainWindow.cs:1174-1176: игра «Видео танцора недоступно: показан только призрак.», отладка прежняя строка с путём.

8: подтверждено — grep -F «Сходство» по tools/player_trial/*.cs: 0 вхождений (литералов нет). MainWindow.cs:2693 saySink?.Invoke("сходство " + Similarity.ToString("0.00", InvariantCulture)) — внутри блока if((Done||TimedOut) && !ritualFinished) (2677), т.е. один раз на итог ритуала; saySink = line => Say(line) в регрессии pregame MainWindow.cs:4531, сброс 4928.

12: подтверждено — grep -F по tools/player_trial/*.cs: «Ещё раз», «Закрыть», «Готово», «Дальше», «Другой профиль», «Тип 5», «Не узнал», «рад/с», «об/мин», «Сходство» — 0 вхождений (и в литералах, и в комментариях). Найдено:
- «без оценки» в литерале: MainWindow.cs:2974 — отладочная форма итога (брифом разрешена); PreGameChrome.cs:787 — подстрока нового текста спеки («...смотреть треки без оценки.»), не старая надпись. Комментарии: MainWindow.cs:145, 584 («без оценки»).
- «нет модели» в литерале: MainWindow.cs:4825 — сообщение регрессии Say("шаг=голос пропущен: нет модели или фикстуры ..."), не текст интерфейса (замечание, не дефект контракта).
- «образцов»: PreGameChrome.cs:1305 — комментарий doc (литералов нет).
- Строки-подсказки «Выберите профиль или создайте новый» — ровно две: PreGameChrome.cs:440, 1285 (брифом не дефект).

13: подтверждено — git status --short: M = 5 файлов задачи (TrackStats.cs, DifficultyScaleTests.cs, GameChrome.cs, MainWindow.cs, PreGameChrome.cs) + STATUS.md (ведущий); ?? = 3 файла отчётов + specs/player/trial-catalog.md (работа ведущего в specs).


## Независимые прогоны (по очереди, 2026-12-16)

1: подтверждено — TrackStats.cs:211 enum MetricLevel { Low, Mid, High }; :286-307 Ratio(stats, metric): metric 0/1/2/3 = TempoRadPerSec/LowPoseFrac/TurnsPerMin/ArmsUpFrac, зажим Math.Min(1.0, value/reference) в Fraction (:321-324), опорное <=0 -> 1.0 (:323), NaN -> 0.0 (:304-305), stats null -> ArgumentNullException (:288), metric вне 0..3 -> ArgumentOutOfRangeException (:292); :310-313 Level: <0.5 Low, <0.9 Mid, иначе High. Score пользуется той же Fraction (:266-269), прежние тесты прошли (Core 151, в т.ч. DifficultyScaleTests: DefaultRefsAndWeights, AllAtRefsScoreOneDifficultyFive, AllZeroScoreZeroDifficultyOne, TenTimesRefsScoreOne, PartialScoresAndStars, NullStatsThrow).

2: подтверждено — git diff --numstat: 75 добавлено, 0 удалено (ни один прежний тест не тронут). Новые 5 тестов с буквальными числами (DifficultyScaleTests.cs:131-198): RatioAndLevelPerMetricOnDefaultThresholds — 16 литералов (2.61*0.49=1.2789, 2.61*0.5=1.305, 2.61*0.89=2.3229, 2.61*0.9=2.349; 0.125: 0.06125/0.0625/0.11125/0.1125; 9.6: 4.704/4.8/8.544/8.64; 0.35: 0.1715/0.175/0.3115/0.315) на всех четырёх показателях; RatioClampedToOneAboveReference (опорное*10 -> Ratio 1.0, High); NonPositiveRefRatioOneLevelHigh (TurnsRef=0 -> Ratio 1, High); NaNValueRatioZeroLevelLow; RatioNullAndBadMetricThrow (null -> ArgumentNullException, metric 4 -> ArgumentOutOfRangeException).

9: подтверждено — проверка добавлена: MainWindow.cs:4655-4657 Assert(preGame.LoginNoteText == "Создайте профиль или выберите из списка", ...); свойство PreGameChrome.cs:330 LoginNoteText. Независимый прогон tools/player_trial/bin/x64/Debug/net48/player_trial.exe --ui game --regress pregame --seq gLO_sBM_cAll_d14_mLO5_ch01 --no-sensor (exit 0): последний сегмент data/preview/trial-regress-pregame.log после строки 20:14:36.997 «regress pregame: старт» — ASSERT PASS 75, FAIL 0, «RESULT: PASS»; в сегменте есть «ASSERT вход без совпадения зовёт создать или выбрать профиль: PASS (note=«Создайте профиль или выберите из списка»)» и 4 строки «сходство N» (1.00, 1.00, 0.00, 0.10).

10: подтверждено — dotnet build DanceLab.sln: «Предупреждений: 0, Ошибок: 0»; dotnet test DanceLab.sln: Core 151, View 56, Capture 45, Voice 7 — «не пройдено 0» во всех четырёх.

11: подтверждено — оба прогона exit 0; последний сегмент data/preview/trial-regress-ui.log (старт 20:15:13.997): ASSERT PASS 30, FAIL 0, RESULT: PASS; data/preview/trial-regress-media.log (старт 20:15:30.923): ASSERT PASS 12, FAIL 0, RESULT: PASS.

## Итог

Из 13 подтверждено 13. Дефектов против контракта нет.

Замечания вне контракта:
- MainWindow.cs:4825 — в строке регрессии «шаг=голос пропущен: нет модели или фикстуры (...)» осталось «нет модели» (литерал, но это диагностическое сообщение журнала, не текст интерфейса; брифом искался ноль — зафиксировано).
- «без оценки» встречается в литерале отладочной формы итога (MainWindow.cs:2974, разрешено брифом), в подстроке нового текста спеки «...смотреть треки без оценки.» (PreGameChrome.cs:787) и в комментариях MainWindow.cs:145, 584; «образцов» — в комментарии PreGameChrome.cs:1305.
