# T106e — приёмка слышимостью музыки на ступенях скорости 0,5 и 2

Статус: в работе
Начало (МСК): 2026-12-18 (часы машины — минус 2 часа от МСК уточняются по ходу)

## План

1. Прочитать спеки (trial-sound-change.md: S7, S9, Contract п.5-7; trial-sound.md раздел 8) и отчёт T106b.
2. Аргумент `--speed` в Program.cs / MainWindow.cs.
3. Записи петли на 0,5 и 2 (loopcheck.ps1).
4. Анализ Python-скриптом (%TEMP%\t106e\).
5. Проверки: build, test, регрессии.
6. Отчёт.

## Ход работы

- 06:23 по машине: прочитаны trial-sound-change.md (S7, S9, Contract 5-7), trial-sound.md
  (раздел 8), отчёт T106b, loopcheck.ps1. Файлы вариантов на месте:
  data/derived/music-speed/{0.5,2}/mLO1.wav.
- 06:23 по машине: правки внесены — Program.cs: свойство Options.Speed, разбор --speed
  (double, >0, InvariantCulture; нечисловое — игнор, диапазон зажмёт слайдер), копирование
  в WithSeq. MainWindow.cs: в конструкторе после блока --zoom установка
  speedSlider.Value = opts.Speed.Value (ValueChanged ведёт OnSpeedChanged: speedFactor,
  подсветка ступени на карточке и в игре; LoadRecord идёт позже, по Loaded — скорость
  применена до открытия записи).
- 06:24 по машине: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок.
