# T91 — музыка файлом для записей без видео

статус: начато

Бриф: C:\Users\ilril\AppData\Local\Temp\pg_longdance\t91_brief.md
Область: tools/player_trial/MainWindow.cs, tools/player_trial/Program.cs
Ход:
- [ ] прочитан контракт specs/player/trial-sound.md (разделы 1-6)
- [ ] правки MainWindow.cs (пункты 1-4 брифа)
- [ ] регрессия media: +1 проверка (13 всего)
- [ ] регрессия music (8 проверок) в MainWindow.cs + Program.cs
- [ ] проверки: build, test, pregame, ui, media, music
- [ ] снимок data/preview/pre-game/music-play.png

Прогресс 1: прочитан контракт specs/player/trial-sound.md и оба файла кода. План: mediaOpened
переименовывается в mediaOk (значение то же — «в MediaElement открыт файл»; все места «носитель
есть» переводятся на mediaOk, иначе поле осталось бы неиспользуемым и дало предупреждение
компилятора, а 0 предупреждений обязательно). videoOk остаётся только на видео-местах: рисование,
StepVideoFrame, SwitchAngle, кольцо ракурсов, hasVideo тура. Музыка ищется FindMusic по токену
mXXN из имени записи. Конец записи без видео — FinishPlayback (общий с MediaEnded) по условию
времени трека >= последнего кадра эталона в OnTick. Пишу правки.
