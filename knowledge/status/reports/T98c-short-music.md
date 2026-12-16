# T98c — музыка короче движения, заголовок игрового экрана полного танца, варианты голоса

статус: начато

## Ход работы

- 16.12.2026 23:39 MSK — старт. Читаю спеки и код.
- 16.12.2026 23:46 MSK — прочитаны: trial-sound.md (S4, контракт 1-8, T98c), trial-catalog.md (разделы 1-12),
  trial-labels.md (раздел 3), trial-voice-menu.md (контракт, правило «Полные танцы»), отчёты T98a и T98b;
  код MainWindow.cs (MediaEnded, ClockSeconds, тик, FinishPlayback, TogglePlay, RestartFromZero,
  OnSpeedChanged, StopwatchLike — только Restart/SetRate/TotalSeconds, остановки нет; GameTrackTitle,
  LoadRecord, OpenRecord, RunMusicRegression, RunCatalogRegression), GameChrome.cs (CameraTextElement,
  SetTrack), VoicePhraseTable.cs (35 вариантов), VoiceTests.cs. Замечено: LoadRecord при снимке
  (--game-state pause --seq fd052) идёт мимо каталога (catalog пуст) — для заголовка «Брейк · AlphaTeam»
  на снимке запись ищется в каталоге игры лениво, одним чтением. TypeNo в RecordEntry хранится уже без
  буквы m (парсер срезает «m»). Титул полного танца строю независимо от формы оформления (trial-labels,
  раздел 3: в отладке «то же»).
- 16.12.2026 23:48 MSK — правки готовы. Часть A (MainWindow.cs): поля musicEnded/musicEndSeconds/
  musicTailClock/mediaEndedCount; MediaEnded раздваивает путь (музыка: конец файла пускает резервные часы
  от точки конца с текущей скоростью, счётчик событий; видео: FinishPlayback как раньше); ClockSeconds —
  ветка musicEnded; TogglePlay — продолжение после конца файла пускает часы без Play() (носитель остаётся
  на конце, иначе повторный MediaEnded сбросил бы часы; на итоговом экране Space ведёт в IsAtEnd — рестарт),
  пауза ставит SetRate(0); FinishPlayback замораживает часы на итоге; RestartFromZero сбрасывает musicEnded;
  OnSpeedChanged — скорость действует на часы после конца файла (на паузе стоят); LoadRecord сбрасывает
  musicEnded. TryWriteShortWav — разбор RIFF, fmt целиком, data 3 секунды, размеры пересчитаны. Девятая
  проверка RunMusicRegression: один Assert (шаги «файл/носитель/конец файла/итога нет/время переросло/
  растёт/призрак/итога нет до конца движения/пауза/продолжение» списком в детали). Часть B: GameChrome.
  TrackTextElement; TitleEntry (каталог окна, нет — ленивый каталог игры одним чтением); GameTrackTitle
  получил параметр entry: полный танец «стиль · песня» или «стиль · Танец N» (TrimStart('m')), обе формы
  оформления; вызовы в LoadRecord и SetUiMode. RunCatalogRegression: проверка 16 сразу после 14 (заголовок
  «Брейк · AlphaTeam»), порядок проверок в журнале 14, 16, 15. Часть C: 4 варианта в VoicePhraseTable
  (39), комментарий; тест — счётчик 39 и 4 новых пары. Сборка DanceLab.sln: 0 ошибок, 0 предупреждений.
- 16.12.2026 23:52 MSK — проверки: dotnet test DanceLab.sln — Core 151, View 56, Capture 45, Voice 7 из 7
  (фикстуры узнают все 37: услышанные формы сошлись с новыми вариантами, фикстуры не пересобирались);
  music 9 из 9 три прогона подряд (23:49:45, 23:50:11, 23:50:24 — RESULT: PASS, девятая проверка около 5 с);
  media 13 из 13; pregame 83 из 83; ui 30 из 30; catalog 16 из 16 RESULT: PASS (проверка 16: заголовок
  «Брейк · AlphaTeam», cardSeq=fd052, stage=Play). Снимок game-full.png переснят (23:52, не читал).
  В дереве остаются незакоммиченные правки других задач (T98a/T98b, music_pick, INDEX, спеки) — не трогал.

## Итог

статус: выполнено

Сделано:
1. Конец файла музыки не завершает попытку (S4): MediaEnded для источника «музыка» (videoOk=false) пускает
   резервные часы от точки конца файла и не показывает итог; для видео FinishPlayback без изменений.
2. Часы трека после конца музыки: ClockSeconds при musicEnded возвращает musicEndSeconds (позиция носителя
   в момент MediaEnded) плюс musicTailClock (StopwatchLike, Restart+SetRate(скорости) при конце файла).
   Пауза — SetRate(0) (TogglePlay, FinishPlayback на итоге), продолжение — SetRate(speedFactor) (TogglePlay
   без Play(): носитель остаётся на конце, повторный MediaEnded не сбрасывает часы), смена скорости —
   OnSpeedChanged ставит SetRate(paused ? 0 : v). Призрак идёт по времени трека. Итог показывает только
   существующий тик на последнем кадре эталона (тик не менялся), постановка законченного носителя на паузу
   ошибкой не является. «Сначала»/«Старт» — RestartFromZero сбрасывает musicEnded и играет музыку с нуля.
   На итоговом экране Space уходит в ветку IsAtEnd (рестарт), часы не отпускает.
3. Девятая проверка регрессии music: TryWriteShortWav готовит data/preview/music-short.wav из пьесы записи
   (RIFF: fmt целиком, data — первые 3 секунды кратно blockAlign, размеры пересчитаны, новых зависимостей
   нет); носитель переоткрывается с тестовым файлом; один Assert на шаги: файл, носитель открылся, конец
   файла пришёл (счётчик mediaEndedCount), итога нет, время трека переросло файл и растёт, призрак идёт,
   итога нет до конца движения, пауза остановила часы, продолжение пустило. Прежние восемь проверок без
   изменений.
4. Заголовок игрового экрана полного танца: GameTrackTitle(seq, gameForm, entry) — у полного танца из
   каталога «стиль · песня», без песни «стиль · Танец N» (TypeNo без m), в обеих формах оформления; связки
   и записи мимо каталога — как раньше. Запись ищет TitleEntry: каталог окна, иначе ленивый каталог игры
   (одно чтение game-catalog*.txt) — снимки --game-state и отладка --seq получают титул по записи.
   GameChrome.TrackTextElement для регрессии. Каталог: проверка 16 сразу после 14 («Брейк · AlphaTeam»
   после её «Старта»), в журнале порядок 14, 16, 15.
5. Варианты голоса: «полная» → «полные», «корейский по» → «корейский поп», «китайские классический» →
   «китайский классический», «китайские народной» → «китайский народный»; всего 39 вариантов; фикстуры не
   пересобирались — услышанные формы сошлись с вариантами.

Проверки: сборка 0 ошибок / 0 предупреждений; dotnet test — 259 из 259 (Voice 7, Core 151, View 56,
Capture 45); music 9 из 9 (три прогона, RESULT: PASS, проверка 9 около 5 с при лимите 10); media 13 из 13;
pregame 83 из 83; ui 30 из 30; catalog 16 из 16, RESULT: PASS. Снимок data/preview/pre-game/game-full.png
переснят по команде брифа (не читал — смотрит ведущий); титул «Брейк · AlphaTeam» подтверждён кодом и
проверкой 16 каталога (тот же путь LoadRecord → SetTrack).

Файлы: tools/player_trial/MainWindow.cs, tools/player_trial/GameChrome.cs,
src/DanceLab.Voice/VoicePhraseTable.cs, tests/DanceLab.Voice.Tests/VoiceTests.cs;
данные вне git: data/preview/music-short.wav (готовит регрессия, 864 044 байта), снимок game-full.png.

Не подтвердил: вид окна на снимке game-full.png (снимок не читал — его читает ведущий проекта); путь
снимка опирается на код: LoadRecord вызывает game.SetTrack(GameTrackTitle(..., TitleEntry(seq))), а
TitleEntry находит fd052 в лениво загруженном каталоге игры (строка `fd052 BR full m1 finedance
music=... AlphaTeam` в specs/player/game-catalog-finedance.txt) — тот же код, что у прошедшей проверки 16
каталога, только поиск по ленивому каталогу вместо текущего. Ленивая ветка TitleEntry самой регрессией не
покрыта (в регрессии catalog fd052 лежит в текущем каталоге).

