# Разведка кода для задачи T106b «звук на ступени скорости из подготовленного файла»

Статус: ГОТОВО (2026-12-17, 20:30 МСК). Только чтение, код не менялся, сборки и окно не запускались. Спека: `specs/player/trial-sound-change.md` (контракт, пункт «Окно»), исходная `specs/player/trial-sound.md`. Дополняет `duel-code-facts.md`, пункт 8. Номера строк `MainWindow.cs` примерные (файл правил исполнитель T103d2a): привязка по именам методов и полей.

## 1. Носитель (`tools/player_trial/MainWindow.cs`)

- Поле `media` (около `:188`): `MediaElement { LoadedBehavior = Manual, UnloadedBehavior = Close, ScrubbingEnabled = true }`, в визуальном дереве: `videoPanel.Children.Add(media)` (около `:644`).
- `Volume`, `IsMuted`, `Balance`: нигде не устанавливаются (0 вхождений по всем файлам player_trial). Беззвучность носителя (S9) придётся добавлять с нуля.
- `SpeedRatio`: `MediaOpened` (около `:577`) `media.SpeedRatio = speedFactor;`, `OnSpeedChanged` (около `:3722`) `media.SpeedRatio = v;`. Других мест нет.
- Установка `Source`: `LoadRecord` (видео около `:1415-1416`, музыка около `:1429-1430`), сторож `EnsureMusicOpenedAsync` (около `:1506-1508`: `Close()`, `Source`, `Play()`), `SwitchAngle` (около `:3693`), регрессия music шаг 9 (около `:5180-5181`).
- `Play()`: около `:598`, `:1416`, `:1430`, `:1508`, `:3418` (`TogglePlay`), `:3696`, `:3777` (`RestartFromZero`), `:5181`. `Pause()`: около `:602`, `:1116` (`BackToLibrary`), `:3423` (`TogglePlay`), `:3453` (`FinishPlayback`), `:3481` (`StartAttempt`), `:4198`, `:4212`, `:4222` (`ApplyGameStateForShot`), `:4307` (тур). `Stop()`: только `RestartFromZero` (около `:3775`, комментарий «после MediaEnded рестарт требует Stop перед сбросом позиции»). `media.Close()`: `LoadRecord` (около `:1348`), сторож (около `:1506`).
- Чтение `Position`: `ClockSeconds` (около `:3386`), `MediaEnded` (около `:625`), `SwitchAngle` (около `:3680`), регрессии напрямую `media.Position.TotalSeconds` (хелпер `Pos()` около `:6785`). Установка `Position`: около `:590` (восстановление), `:3776` (ноль), `:4481` (`SeekTourMomentAsync`, тур), `:5138` (регрессия к концу эталона), `:6049` (тур-регрессия).
- `NaturalDuration`: длительность трека для HUD (около `:2135-2150`), `TogglePlay` (около `:3412`, `IsAtEnd`), `Dur()` (около `:6788`).
- `MediaOpened` (около `:574-611`): `mediaOk = true`, `media.SpeedRatio = speedFactor`, проверка `videoOk && !media.HasAudio` (строка состояния), восстановление `pendingRestore`/`pendingResume` (переключение ракурса), иначе `paused = false`.
- `MediaFailed` (около `:612-616`): `switchingCamera = false; SetStatus("Видео не открылось: " + ...)`.
- `MediaEnded` (около `:617-633`): `mediaEndedCount++`; если `!videoOk`: `musicEndSeconds = media.Position.TotalSeconds; musicTailClock.Restart(); musicTailClock.SetRate(speedFactor); musicEnded = true; return;` иначе `FinishPlayback()` (около `:3449-3466`: `Pause`, `finalDurationSec = ClockSeconds()`, `AppendAttempt`, `ShowFinalOverlay()`).

## 2. Часы трека

- `ClockSeconds()` (около `:3369-3388`): `if (!mediaOk) return fallbackClock.TotalSeconds;` → `if (switchingCamera) return lastVideoSeconds;` → `if (musicEnded) return musicEndSeconds + musicTailClock.TotalSeconds;` → `lastVideoSeconds = media.Position.TotalSeconds; return lastVideoSeconds;`. Читатели: `OnTick` (около `:1822`; конец движения около `:1826-1830`: `t >= track.Frames[...].TSec` → `FinishPlayback()`), `UpdateVideoFrame` (около `:1778`), `AppendAttempt`, `UpdateGameChrome` (около `:4243`), регрессии.
- `fallbackClock` (около `:331`) и `musicTailClock` (около `:425`): `StopwatchLike` (около `:447-470`): `TotalSeconds => accumulated + ((sw.Elapsed.TotalSeconds - lastMark) * rate)`; `SetRate` фиксирует накопление и меняет скорость без скачка; `Restart` обнуляет. `musicEnded` (около `:423`).
- `SetRate(speedFactor)`: `MediaEnded` (около `:627`), продолжение в `TogglePlay` (около `:3404`). `SetRate(0)`: пауза (около `:3427`), итог (около `:3458`). Смена скорости: `OnSpeedChanged` (около `:3726-3729`).

## 3. Управление

- `TogglePlay` (около `:3390-3432`): без `mediaOk` выход; ветка `musicEnded && !finalShown` → `musicTailClock.SetRate(speedFactor)`; ветка `MediaQuirks.IsAtEnd` → `RestartFromZero()`; иначе `media.Play()` или `media.Pause()` и `paused`.
- `RestartFromZero` (около `:3755-3794`): `AppendAttempt`, `musicEnded = false`, сброс оценки, при `mediaOk`: `media.Stop(); media.Position = TimeSpan.Zero; media.Play();`, иначе `fallbackClock.Restart()` (`mediaGeneration++`, строка «Музыка не открылась», если `currentMusicFile != null`).
- Seek пользовательского нет: позицию устанавливает только код (тур около `:4481`, регрессии около `:5138`, `:6049`).
- `OnSpeedChanged` (около `:3703-3731`), порядок: округление слайдера, границы 0,2-2,0 → `speedFactor = v` → `speedValue.Text`, `game.SetSpeed(v)`, `preGame.SetSpeed(v)` → если `mediaOk`: `media.SpeedRatio = v` → `fallbackClock.SetRate(v)` → если `musicEnded`: `musicTailClock.SetRate(paused ? 0 : v)`.
- `StopNow` (около `:4076-4103`, закрытие окна около `:812`): `AppendAttempt`, `timer.Stop()`, `countdownTimer.Stop()`, `StopRecorder()`, dispose сессии. Носитель не трогает.

## 4. Запись с видео и музыка файлом

- `LoadRecord(string seq)` (около `:1345`): видео `FindVideo(track?.Video)` (около `:1393`: `data/aist/video/10M/<имя>`, затем рекурсивно `data/aist/video`); если нет, `musicPath = FindMusic(seq) ?? MusicFromCatalog(seq)` (около `:1426`); иначе резервные часы и строка «без музыки».
- `FindMusic` (около `:4134-4144`): `Regex.Match(seq, "(?:^|_)(m[A-Z]{2}\\d)(?:_|$)")` → `data/aist/audio/wav/<mXXN>.wav`: имя пьесы `mXXN` уже базовое имя без каталога и расширения.
- `MusicFromCatalog` (около `:4149-4159`): `entry.Music` (путь от корня), `File.Exists`.
- `RecordEntry` (`tools/player_trial/RecordCatalog.cs`, около `:12-57`): `public string Music { get; }` («путь музыки от корня репозитория из токена `music=`»), разбор около `:233-241`.
- Путь музыки хранится в `currentMusicFile` (около `:1451`); базовое имя: `Path.GetFileNameWithoutExtension(currentMusicFile)` (в коде пока не применяется).

## 5. Игровые ступени скорости

- `tools/player_trial/GameChrome.cs` (около `:286-292`): `public static (string Text, double Speed)[] SpeedSteps { get; } = { ("0.5×",0.5), ("1×",1.0), ("1.5×",1.5), ("2×",2.0) };` один источник для игрового экрана и карточки.
- Кнопки игрового экрана (около `:515-524`): `SpeedSelected?.Invoke(this, segmentSpeed)`; событие (около `:353`). Подсветка `SetSpeed` (около `:752-758`, допуск 0,01). Карточка: событие (около `:290`), ряд `RebuildSpeedRow` (около `:911-933`), `SetSpeed` (около `:902-906`).
- Различения «ступень или ползунок» в коде нет: оба пути сходятся в `MainWindow` (около `:729` `preGame.SpeedSelected += v => speedSlider.Value = v;`, около `:768` `game.SpeedSelected += (s, v) => speedSlider.Value = v;`), дальше общий `OnSpeedChanged`. Единственное состояние: `speedFactor` (около `:430`). Для T106b ступень отличают допуском против `GameChrome.SpeedSteps` (спека: 0,001).

## 6. Строка состояния

- `SetStatus` (около `:1036-1040`): `status.Text = text; status.ToolTip = text;`. Панель `status` в отладочной полосе `bars` (около `:561-585`); `SetUiMode` (около `:3320`): `bars.Visibility` скрыт в игре, то есть строка видна только в отладочном оформлении. `SayDebug` (около `:1229-1233`): `saySink?.Invoke(line); SetStatus(line);`. `Say` — локальная функция каждой регрессии, пишет только в лог.
- Отладка или игра: поле `uiMode` (около `:284`, `UiMode.Debug`/`UiMode.Game`), переключение F4 (около `:789-792`), кнопки (около `:553`, `:765`, `:715`).

## 7. Регрессии `--regress music` и `--regress media`

- Диспетчер: `ApplyStartup` (около `:1728-1739`). Допустимые значения парсит `Program.cs` (около `:475-482`: `media|ui|pregame|music|catalog`).
- `RunMediaRegression` (около `:4893`): `WaitFor(() => mediaOk, 15 с)` (около `:4912`), `Assert(media.HasAudio, ...)` (около `:4914`), клавиши `SendKey(Key.R/Space)`, замеры `media.Position` до и после `Task.Delay`, лог и снимок `data/preview/trial-regress-media.{log,png}` (около `:4995-4996`). Строки `Assert` для образца: около `:4919`, `:4928`, `:4934`, `:4949`, `:4966`, `:4971`, `:4977`.
- `RunMusicRegression` (около `:5011`): шаги 1-8 (около `:5052-5145`: открытие, `HasAudio && !HasVideo`, часы равны позиции в пределах 0,05, призрак, пауза, продолжение, скорость 0,5 с выдержкой 700 мс и рядом позиций каждые 100 мс около `:5102-5130`, конец движения около `:5134-5145`), шаг 9 (около `:5147-5222`): `Check9` и один `Assert(ok9, ...)` (около `:5221`), переоткрытие носителя коротким wav (около `:5175-5181`). Лог `data/preview/trial-regress-music.log` (около `:5234`).
- `WaitFor` (около `:6761-6775`): опрос раз в 100 мс. Проверки времени: пары `Task.Delay` и `Assert` по разности.
- Замера громкости и петли записи вывода в коде нет (поиск `Volume|IsMuted|WASAPI|loopback|Peak` по player_trial находит только `TutorialSpeaker`). Раздел 8 спеки trial-sound 16.12.2026 был ручной приёмкой (петля WASAPI, пик −11 дБ). Точка добавления: конец `RunMusicRegression` перед `Say("RESULT: ...")` (около `:5230`) или новый метод.

## 8. Корень репозитория

- `RepoRoot()` (около `:4161-4170`): подъём от `AppDomain.CurrentDomain.BaseDirectory` до каталога с `DanceLab.sln`. `RepoPath(rel)` (около `:6793`, путь и создание каталога). Примеры: `Path.Combine(RepoRoot(), "data", "derived", "trial", seq + ".canonical.json")` (около `:1373`).

## 9. `MediaQuirks`

- Файл `tools/player_trial/MediaQuirks.cs` (в `src/DanceLab.View` его нет): `EndThresholdMs = 200`, `IsAtEnd(position, duration)`.
- Учтённые ловушки: конец в последних 200 мс → рестарт с нуля; после `MediaEnded` рестарт требует `Stop`; `Play()` с конца сразу даёт `MediaEnded`; `Duration` без `TimeSpan` — конец не определяется; задержка применения `SpeedRatio` звуковым трактом Windows 0,2-0,5 с (замер начинается через 700 мс); нестабильное открытие музыки без видео: сторож `EnsureMusicOpenedAsync` (около `:1489-1525`, до 5 попыток по 3 с, поколение `mediaGeneration` около `:427`).

## Попутно

- `TrialScorer` лежит в `src/DanceLab.Core/Canonical/TrialScorer.cs`, сигнатура `TrialScore Update(double tSec, CanonicalFrame user)`: оценка получает время трека от `ClockSeconds()` и масштабируется скоростью согласованно.

## Выводы ведущего проекта для брифа T106b

1. Второй элемент воспроизведения создаётся с нуля: `Volume` и `IsMuted` в коде не использовались.
2. Ступень от ползунка отличает допуск 0,001 против `GameChrome.SpeedSteps` (отдельного флага нет).
3. Места, где управляется носитель, чтобы дублировать на второй элемент: `LoadRecord`, `EnsureMusicOpenedAsync`, `MediaOpened`, `MediaEnded` (ветка музыки: хвост часов), `FinishPlayback`, `StartAttempt`, `TogglePlay`, `RestartFromZero`, `OnSpeedChanged`, `BackToLibrary`, `StopNow`, `ApplyGameStateForShot`.
4. Имя файла варианта: для записи с музыкой файлом `Path.GetFileNameWithoutExtension(currentMusicFile)`, для записи с видео имя пьесы из `FindMusic` (регулярное выражение `mXXN`).
5. Приёмка слышимостью (T106e) кодом не автоматизирована: нужна временная петля записи вывода вне репозитория.
