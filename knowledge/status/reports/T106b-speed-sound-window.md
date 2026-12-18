# T106b: подготовленный звук на игровой ступени скорости

Статус: в работе
Начало (МСК): ~04:30 2026-12-18

## План
1. Прочитать спеку trial-sound-change.md (S7-S12, Contract 1, 3, 4), sound-speed-code-facts.md, отчёты duo.
2. Проверить наличие файлов вариантов data/derived/music-speed/{0.5,1.5,2}/{mLO1,mLO5}.wav; недостающее — render --only mLO1,mLO5.
3. Реализация в tools/player_trial/MainWindow.cs: второй MediaElement (speedMedia), ApplyOrRemoveSpeedSound одним методом, строка состояния в отладочной полосе.
4. Регрессии music/media: новые проверки + устойчивость шага «музыка короче движения» (условное ожидание до 12 с).
5. Проверки: build, test, регрессии music/media/ui/pregame/duo.

## Журнал

- ~05:00 МСК: прочитаны спека trial-sound-change.md (S7-S13, Contract 1, 3, 4), trial-sound.md,
  sound-speed-code-facts.md, отчёт T107d-duo-attempt.md. Номера строк в фактах сместились —
  привязываюсь по именам методов (точные позиции найдены grep).
- ~05:27 МСК: проверка вариантов: mLO1 есть на 0.5/1.5/2, mLO5 нигде. Запущен render --only
  mLO1,mLO5 --jobs 4 из корня; завершён с кодом 0: готово 3 (mLO5 на 0.5/1.5/2), не удалось 0.
  Все 6 нужных файлов на месте: data/derived/music-speed/{0.5,1.5,2}/{mLO1,mLO5}.wav.
- Дальше: чтение методов окна (SwitchAngle, OnSpeedChanged, RestartFromZero, StopNow,
  ApplyGameStateForShot, SeekTourMomentAsync, регрессии music/media, хелперы), потом правки.
- ~05:40 МСК. НАХОДКА (важно): формула позиции второго элемента в брифе и в спеке
  («время трека, умноженное на ступень») противоречит направлению файлов вариантов,
  и твёрдо, и коду инструмента. Файл ступени s длится srcDur/s (растяжение 1/s; на
  0.5 — вдвое длиннее: 31.4 с -> 62.8 с в render, подтверждено sizes и
  music_speed.py:382-385). Позиция v файла вариантов содержит исходник в точке v·s
  (растяжение 1/s размазывает исходник), поэтому слышимый момент совпадает со
  временем трека t при v = t/s (проверка темпа: t идёт со скоростью s, v со
  скоростью 1, dv/dt = 1/s — нулевой дрейф; оба файла кончаются одновременно:
  t = srcDur и v = srcDur/s = длительность варианта). Формула t·s даёт слышимый
  момент t·s² (на 0.5 — музыка отстаёт в 4 раза и летит к отставанию ~квадратично),
  а естественный темп файла (1 с/с) расходится с навязанным (0.25 с/с) — правка
  позиции каждым тиком постоянно отматывает файл, звук с пустотами. Поэтому
  реализую инвариант S9 в лоб: |v·ступень − t| ≤ 0,1 с, то есть позиция второго =
  ClockSeconds()/ступень; проверки регрессий — против ClockSeconds()/ступень с
  допуском 0,1 с (форма и числа брифа сохранены, «умноженным» заменено на
  «делённым»). Сценарий S9 спеки («звук не отстаёт и не опережает время трека
  больше чем на 0,1 секунды») выполняется буквально.
- План правок: поля speedMedia/soundValue; ApplySpeedSound/RemoveSpeedSound — один
  метод переходов (краткий вызов ApplySpeedSound снимает при не-ступени/нет файла/
  не открылся); TrackSpeedSound на тике (позиция, пуск/пауза за носителем);
  SpeedSoundName (music-файл -> имя без расширения, видео -> mXXN регэкспом
  FindMusic); SpeedStepDir (инвариантные имена каталогов с точкой); LoadRecord
  снимает при закрытии носителя и применяет после currentMusicFile; explicit точки:
  TogglePlay, RestartFromZero, OnSpeedChanged, FinishPlayback, StartAttempt,
  BackToLibrary, StopNow, тур; регрессии music/media — новые проверки + шаг 9
  музыки с условным ожиданием до 12 с.
- ~06:00 МСК: правки внесены в tools/player_trial/MainWindow.cs (единственный файл кода):
  поля soundValue (подпись в отладочной полосе), speedMedia + speedSoundFile/Step/Opened/
  OpenFailed/AppliedUtc + SpeedSoundOpenTimeoutSec=3; обработчики speedMedia MediaOpened
  (позиция на время трека, скорость 1) и MediaFailed (ApplySpeedSound снимает); конструктор
  добавляет soundValue рядом со speedValue; LoadRecord — RemoveSpeedSound при закрытии
  носителя и ApplySpeedSound после установки currentMusicFile; BackToLibrary/StartAttempt/
  FinishPlayback/тур — пауза второго; TogglePlay — пауза/пуск с позицией t/ступень;
  RestartFromZero — второй с нуля; OnSpeedChanged — ApplySpeedSound; StopNow —
  RemoveSpeedSound; OnTick — TrackSpeedSound. Новые методы: ApplySpeedSound (применяет И
  снимает — один метод переходов), RemoveSpeedSound (идемпотентен), TrackSpeedSound (тик:
  позиция = ClockSeconds()/ступень, дрейф > 0,1 с — правка; пуск/пауза за носителем),
  SpeedSoundStep (допуск 0,001 против GameChrome.SpeedSteps; ступень 1 и ползунок — null),
  SpeedStepDir (инвариантные имена каталогов), SpeedSoundName (music-файл -> имя без
  расширения, иначе mXXN регэкспом FindMusic), UpdateSoundStatusLine. Регрессия music:
  блок после шага 8 (файл вариантов готов + ступень 0.5: файл/скорость носителя/беззвучность/
  скорость 1/следование/пауза/продолжение/«Сначала»; ступень 2: файл/следование; ползунок
  0.7 и ступень 1: второй закрыт, носитель звучит) и шаг 9 с ожиданием «часы переросли файл»
  до 12 с (не дождался — отказ с числами, измерения пропускаются). Регрессия media: блок в
  конце (файл готов + ступень 0.5: файл/беззвучность/следование; ступень 1: второй закрыт,
  звук видео вернулся). Сборка.
