# T112z-b1-e-i — отчёт задачи

## Сделано

1. Фикстура «дальше»: data/voice-fixtures/dalshe.wav синтезирован проектным рецептом
   (System.Speech, ru-RU voice Microsoft Irina, WAV 16 кГц моно 16 бит — как
   tools/voice_probe/FixtureSynthesizer.cs:91-111), запись добавлена в
   data/voice-fixtures/manifest.json (ровно одна, файл вне гита). Проба
   voice_probe --wav: «дальше», уверенность 1.00, действие Resume. В словаре
   «дальше» — вариант «продолжить» (src/DanceLab.Voice/VoicePhraseTable.cs:205,
   Resume), листанием страниц не является: шаги листания набора переведены на
   фразу листания «следующая страница» (PageNext, VoicePhraseTable.cs:243;
   фикстура sleduyuschaya_stranica.wav была в манифесте): Regression/E2eComboCard.cs
   TurnPage и Regression/E2ePreGameCard.cs (страница «Ракурса» вперёд). Правило
   «нет фикстуры: отказ» в E2eComboCard сохранено. Тест Fixtures_RecognizedAsTheirPhrases
   сравнивает действия Parse(фразы) с распознанной командой — с «дальше»→Resume зелёный.
2. Гонка B (решение 2): Regression/E2eWalkVoice.cs — Voice больше не завершается
   на совпавшем экране до обработки команды: если Await вернулся быстрее 1 с на
   уже совпавшем экране, шаг дожидается прихода команды (VoiceSettleTicks 6→50
   тиков = 2,5 с; задержка распознавания ~1,8 с по журналу data/preview/sessions/
   20270101-052659, seq 372-374) и утверждает исход после неё; отложенный ввод
   не уходит в следующие шаги. E2ePreGameCard.cs RunViewsAndPreview: перед
   голосовым «старт» — факт открытого экрана карточки (StepFact «карточка записи
   открыта перед «стартом»»), не тишина; карточки нет — отказ без подачи.
   VoiceStays тем же счётчиком тиков теперь утверждает экран после реальной
   задержки, а не мгновенно.
3. Предложение показа C (решение 3): E2ePreGameCard.cs RunViewsAndPreview отвечает
   на предложение как пользователь: «Посмотреть» жестом для --views 1 (дальше
   показ, путь без изменений), «Сразу танцевать» жестом для --views 2 — суррогат
   сессии, GesturePressGame в start-gate, показ пропускается (SKIP-строки);
   попытку продолжает часть «игра» с открытой карточкой: Regression/E2eGame.cs
   RunPlayPhase/HoldThroughGate и Regression/E2eGameDuo.cs RunPlayPhase/
   HoldThroughGate — ветка carried (window.startGate && window.paused &&
   walk.CardCarry != null) без EnsureMenu и повторного поиска карточки; карточку
   несёт walk.CardCarry (E2eWalkVoice.cs, ставит E2ePreGameCard.OpenCard).
   Порядок шагов: карточка, «Старт», предложение, ответ, ожидание начальной позы.
4. Замечания review-t112zb1eh: 11 — результат шага голоса листания проверяется,
   отказ с именем шага печатает Voice (E2ePreGameCard.cs, страница «Ракурса»
   вперёд). Не сделаны (бюджет 40 вызовов исчерпан): 3 (комментарий у очистки
   %TEMP%/player_e2e_regress, E2eRegression.cs:137-141), 4 (подпись «play» в
   списке пропуска, E2eWalkChecks.cs:128, :159 против E2eGame.cs RunPlayStep),
   5 (мёртвая ветка combo == null, E2eComboCard.cs FindAsync), 6 (отступы
   OpenCard, E2ePreGameCard.cs). Замечание 10 (preGame.SetClass в
   E2eWalkVoice.cs ClassCardCount, :224/:235) — обоснование без правки: счёт
   карточек класса читается продуктовыми входами SetClass/ShowLastPage/
   RecordsPageCount/CardTitles с восстановлением выбранного класса (комментарий
   на месте, замечание 8 review-t112zb1eb), вводом это не является, голосовой
   подачи счёт не требует.

## Ответы на предложение показа по сочетаниям

- «Посмотреть» (дальше показ): p1-v1-video, p1-v1-novideo, p2-v1-video,
  p2-v1-novideo (--views 1) — 4 сочетания.
- «Сразу танцевать» (попытка прямо с предложения, путь успеха): p1-v2-video,
  p1-v2-novideo, p2-v2-video, p2-v2-novideo (--views 2) — 4 сочетания; шаг на
  пути успеха в 4 сочетаниях (требование ≥2 выполнено).

## Не подтверждено

- «дальше» листает страницы — не подтвердилось: в словаре «дальше» вариант
  «продолжить» (Resume); --tts-new синтезирует только основные фразы без WAV
  (манифест 57/57), поэтому dalshe.wav синтезирован тем же рецептом отдельно.
  Фикстура распознаётся (Resume), набором для листания не используется.
- Закрытие классов F/A/C прогоном e2e не проверено — прогон на main делает
  ведущий после слияния (копию не запускать, бриф).
- Классы D/E («два ракурса» на паузе и карточке в duo) — вне задачи.

## Тесты

- bash .pm/copy_test.sh t112zb1ei t112zb1ei-v voice Tests → COPY TEST RESULT: OK
  (exit 0; сборка 0 ошибок 0 предупреждений; фикстурный тест в копии с
  data/voice-fixtures + модель через junction data/models).
- bash .pm/copy_test.sh t112zb1ei t112zb1ei view Tests → COPY TEST RESULT: OK
  (exit 0; собирает tools/player с правками набора).
- Число тестов — строки Passed! в .pm/out/t112zb1ei-v_one.out и
  .pm/out/t112zb1ei_one.out; прогон e2e — ведущий на main после слияния.

## Правки первого контура

1. Ожидание команды по факту, не по тикам (T112z-b1-e-i-b, пункт 1; замечание 1
   review-t112zb1eij): E2eWalkVoice.cs:48-83 AwaitApplied ждёт в журнале регрессии
   строку поданной команды (строка Press с целью или голосовая строка с фразой;
   отметка JournalMark :33-39: число строк файла до подачи; чтение по образцу
   CheckE2eFlowJournal, E2eRegression.cs:179-190) с пределом VoiceAppliedLimit 5 с
   (:22); не дождались: отказ с текстом, чего ждали (AwaitAppliedReason :87-92;
   вызовы: Voice :129-134, VoiceStays :176-180, VoiceSkip :223-227). Тики сняты
   (VoiceSettleTicks удалены), фиксированных пауз нет.
2. VoiceSkip (E2eWalkVoice.cs:195-230): SKIP по отсутствию фикстуры сохранён
   (:204-208); фикстура подана: команда ждётся тем же фактом AwaitApplied (:223-227),
   не дождались: отказ (T112z-b1-e-i-b, пункт 2).
3. Жест «Сразу танцевать» (E2ePreGameCard.cs:193-219): печатается одна строка шага
   (строку печатает GesturePressGame, :201-204, лишний StepFact снят); SKIP-строки
   перенесены после проверки gate (:212-217, проверка :205-210) (замечания 3 и 4
   review-t112zb1eij).
4. Замечания review-t112zb1eh внесены: 3: у каждого прогона свой подкаталог
   %TEMP%/player_e2e_regress, чистится только он (E2eRegression.cs:135-149);
   4: подпись «play» соло «отсчёт попытки кончился, танец идёт» (E2eWalkChecks.cs:128,
   :159); 5: мёрттая ветка combo == null и комментарий про прямой путь сняты,
   First вместо FirstOrDefault (E2eComboCard.cs:45-52, First :51); 6: отступы
   OpenCard выправлены (E2ePreGameCard.cs:74-116).
