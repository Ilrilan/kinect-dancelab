# T112z-b1-e-g: набор e2e: среда с каталогом записей; карточка записи жестом и старт кивком обычным путём пользователя

Статус: сделано (2027-01-01): тесты View в копии 2656 из 2656, COPY TEST RESULT: OK

## Факты (пункт 1) — до правок

1. Предикат PlayDirectly — tools/player/Startup/StartupPlan.cs:40-43: истина, если
   `opts.Tour != null`, или `opts.Regress != null` и регрессия не из списка
   `pregame | catalog | duo | capture`, или `opts.GameState != null` вне состояний
   PreGameShotStates. `--regress e2e` в список исключений не входит — набор стартует
   в прямой ветви WindowStartupDirect.RunAsync (WindowStartup.cs:31-37), где
   LoadRecord(--seq) грузит запись сразу, каталог не загружается и SetRecords не
   зовётся (WindowStartupDirect.cs:18-19). Игровая ветвь с каталогом
   (WindowStartupGame.cs:30-51): для pregame — RecordCatalog.Load(specs/player/set.txt),
   иначе RecordCatalog.LoadGame(RepoRoot()/specs/player) + EnsureStats из
   data/derived/trial/stats.tsv, затем preGame.SetRecords(catalog, entry?.GenreCode ?? "LO").
2. Вход продукта для каталога по заданным записям есть: RecordCatalog.LoadGame читает
   все game-catalog*.txt из specs/player (RecordCatalog.cs:49-74); обе записи сочетаний
   в нём есть — specs/player/game-catalog.txt:193 `gLO_sBM_cAll_d14_mLO5_ch01 LO basic m5 smpl`
   и :199 `gLO_sFM_cAll_d14_mLO1_ch09 LO advanced m1 coco` (обе вкладки LO, жанр совпадает
   с умолчанием WindowStartupGame.cs:50-51). Правка продукта не нужна: PrepareE2eRun
   зовёт тот же загрузчик и preGame.SetRecords (PreGameChrome.Styles.cs:74 →
   RecordsLibrary.cs:67), карточки строит RecordsCardFactory.cs:78 с целью
   Targets.RecordOpen(seq), вкладку классов с числом больше нуля строит
   RecordTabsBuilder.cs:23-43.
3. Открытие карточки с записью, загруженной напрямую по --seq: сам OpenRecord трек не
   трогает — только EnsureHistory, поиск записи в каталоге, cardSeq = seq,
   preGame.SetRecord(entry), SetTakes и Show(Record) (RecordCardFeature.cs:148-166).
   Трек и признак видео заменяет последующее «Старт» карточки: LoadCardRecord делает
   opts = opts.WithSeq(cardSeq) и колбэк loadRecord → LoadRecord (RecordCardStart.cs:69-80),
   где ResetPreviousRecord обнуляет track и videoOk, LoadReference перечитывает эталон
   data/derived/trial/&lt;seq&gt;.canonical.json, ChooseMedia ставит videoOk по найденному
   файлу (RecordCardLoader.cs:38-59, :124-153). Источник тот же, что у прямой загрузки —
   после «Старта» трек и признак видео пересозданы по записи карточки (той же записи).

## Правки

- tools/player/Regression/E2eRegression.cs — PrepareE2eRun (:119-142 после правки):
  каталог тем же входом, что игровая ветвь — LoadGame(RepoRoot()/specs/player),
  EnsureStats(catalog, RepoRoot(), StatsTable.Load(...stats.tsv)), SetRecords(catalog,
  entry?.GenreCode ?? "LO"); + using System.Linq (:11).
- tools/player/Regression/E2eWalkChecks.cs — SkipDirectLoadStart заменён на
  SkipDirectLoadSteps(duo, wholePart) (:95-105): каждый шаг части «игра» после прямой
  загрузки печатает свою строку SKIP с общей причиной и именем шага; список шагов по
  фазам — DirectLoadSteps (:107-160): соло 18 шагов (start-gate, countdown, play,
  stop-pose, camera, «ракурс пять», «два/один ракурс», «продолжить», «сначала»,
  «медленнее», «быстрее», «обычная скорость», предложение показа, «Посмотреть», показ,
  итоги, «к трекам»), duo 11 шагов (start-gate голос, countdown, play, game-duo,
  game-duo-lost, stop-pose, «два/один ракурс», «продолжить», итоги, «к трекам»),
  wholePart=false — 5 шагов фазы показа. 115 строк кода (лимит 200).
- tools/player/Regression/E2eGame.cs — RunPlayPhase: ветка Direct зовёт
  SkipDirectLoadSteps(duo: false, wholePart: true) (:66-73).
- tools/player/Regression/E2eGamePreview.cs — RunPreviewPhase обрабатывает Direct
  (:61-72): OpenCard возвращает путь, на Direct — SkipDirectLoadSteps(duo: false,
  wholePart: false) и false, в RunPreviewAndFinal без карточки не идёт (замечание 1
  review-t112zb1ef). 189 строк кода.
- tools/player/Regression/E2eGameDuo.cs — ветка Direct зовёт SkipDirectLoadSteps(duo:
  true, wholePart: true) (:62-70).
- tools/player/Regression/E2ePreGameScene.cs — RestoreScene (:202-221) сбрасывает
  walk.SceneSubstituted, когда сцена действительно снята (проверка !HasScene после
  SetScene(Empty)) и в раннем возврате (замечание 2 review-t112zb1ef).
- tools/player/Regression/E2ePreGameCard.cs — шаг «среда» (:56-67): «подмена не снята»
  печатается только при sceneSet && !solo && SceneSubstituted; в соло причина отказа
  всегда «состояние среды не соответствует режиму» (замечание 3 review-t112zb1ef).

Код продукта (Startup/, Features/, Flow, PreGameChrome) не менялся; тесты не менялись.

## Шаги части «игра» и ожидаемые статусы (пункт 3)

Среда даёт каталог с записью сочетания, ветка Card достижима во всех восьми сочетаниях.
По порядку (соло; вдвоём — те же шаги duo-вариантов):

1. «Танцевать» главного меню жестом — OK (E2eGame.cs:174-178).
2. Голос «лок» открывает «Записи» — OK (:180-183); карточки на «Записях» есть
   (каталог среды), карточек нет — FAIL «запись в каталоге есть, карточки жестом нет».
3. Карточка записи сочетания по --seq жестом — OK (:185-205).
4. «Старт» кивком через start-gate — OK (жест start-gate, :111-119); если вместо
   ожидания открылось предложение показа — «Сразу танцевать» (:120-129).
5. Отсчёт (демо-кадр начальной позы) — OK (:89-91, :136-139); предел HoldSec + 2 с —
   самое вероятное место отказа, если удержание не засчитается демо-кадром.
6. Игра — OK (:143-149), предел 7 с.
7. Поза остановки (демо-кадр) — OK (:153-161).
8. Фаза паузы: «Ракурс», «ракурс пять», «два ракурса» (two-views-no-video у novideo —
   основной вид призрак), «один ракурс», «продолжить», «сначала», скорость голосом —
   OK насколько идут (E2eGamePause.cs); SKIP при отсутствии фикстуры голоса — законный.
9. Фаза показа: «к трекам», карточка заново, «старт» — предложение, «Посмотреть», показ
   до конца записи, попытка до итогов, «к трекам» с итогов (E2eGamePreview.cs); у
   video-сочетания показ доигрывает запись (длинная — предел duration + 2 с).

## Не подтверждено

- Прогон e2e по восьми сочетаниям делает ведущий (бриф, пункт 3): фактические статусы
  шагов по журналам не снимались.
- Заполнение строки stats.tsv для записей сочетаний и длительность показа video-сочетания
  (предел duration + 2 с) не проверялись — data/ в репозиторий не входит.
- Достижимость «старт» → предложения показа в фазе показа зависит от пустой истории
  временного профиля (SwapPreviewProfile) — по коду должно открываться, в прогоне не
  проверено.
