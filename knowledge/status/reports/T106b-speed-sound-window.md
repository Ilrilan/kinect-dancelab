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
