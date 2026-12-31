# T112z-b1-e-c: отказы прогона 240 и замечания первого контура T112z-b1-e-b

готово

- Пункт 1: GestureShake зовёт DriveSilence перед DriveShake (E2eWalk.cs); вызовы
  GestureShake/GesturePressButton дают одну тишину перед каждым жестом.
- Пункт 2: E2ePreGameScene — ожидание по HasScene (источник продукта,
  MainWindow.Flow.Scene.cs:126); сцена есть: обе команды остаются на SceneParams
  («сцена настроена: остаётся SceneParams»), затем «Настройка сцена» меню ведёт в
  SceneSetup; без сцены — как прежде; сегмент с сцены добавлен подменой среды
  (покрывает вдвоём, где ритуал сцены не ведёт). Расхождение с брифом: кнопки
  полосы «Настроить сцену» при наличии сцены нет — она только в ветке без сцены
  (PreGameChrome.SceneParams.cs:116), полное описание в отчёте агента.
- Пункт 3: прямая загрузка проверяется по состоянию без экрана, шаг «Record
  загрузка напрямую» (E2eWalkChecks.StepDirectLoad); исправлены все три места
  с тем же дефектом: E2ePreGameCard.cs, E2eGame.cs, E2eGameDuoGame.cs.
- Пункт 4: общая проверка RequireButton в новом частичном файле E2eWalkChecks.cs;
  отсутствие безусловной кнопки — FAIL с именем кнопки и экраном; заменены пять
  мест: E2ePreGameCard.cs, E2eGame.cs, E2eGameDuoGame.cs, E2ePreGameProfiles.cs,
  E2ePreGameStyles.cs; GesturePressButton идёт через ту же проверку.
- Пункт 5: SilenceTicks = ceil(GraceSec × 30) + 1 (E2eWalk.cs), комментарии к факту:
  сброс требует строго больше GraceSec (GestureTracker.cs:362, :365), одной тишины
  достаточно.
- Пункт 6: имена классов — RecordTabsBuilder.ClassTabNames (используется в Build),
  размер страницы — PreGameChrome.RecordsCardsPerPage (тот же const CardsPerPage);
  поведение продукта не менялось.
- Пункт 7: нераспознанное имя вкладки — FAIL «класс вкладки не распознан»
  (E2eWalkVoice.VoiceTab/ClassCardCount), SKIP только по счёту карточек; отказ по
  факту и по экрану различимы (причина задана, фактический экран печатается).
- Пункт 8: комментарий ClassCardCount к факту: SetClass открывает первую страницу
  (RecordsLibrary.cs:124), в месте вызова безвредно.
- Пределы: все тронутые файлы в пределах 200 строк кода (E2ePreGameStyles.cs 198,
  E2eWalk.cs 193), методы короче 80.
- Тесты: bash copy_test.sh t112zb1ec t112zb1ec view Tests — build exit 0, Passed
  2616, Failed 0, Skipped 0 (COPY TEST RESULT: OK).
- Коммит: сделан, см. git status в журнале агента.
