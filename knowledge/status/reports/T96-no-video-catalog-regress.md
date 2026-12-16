# T96 — раскладка без видео, голос без «все», регрессия каталога, снимки

статус: начато

## Ход

- Прочитан бриф. Прочитаны все места из брифа: LoadRecord (MainWindow 1152-1261), views-сетка (629-634), GameChrome (_camera 371, cameraButton 550-560, SetCamera 687, SetCameraMenu 831), MainWindow.SetCameraMenu (2162), ApplyStartup (1302-1453), RunPreGameRegression/RunMediaRegression (образцы сценария), PreGameChrome (SetRecords/SetClass/RecordOfType/SetTakes/RebuildLibrary/RebuildTakesRow/TakeTitle), VoicePhraseTable (FilterAll, «все», 28 фраз, 32 варианта), VoiceTests, Program (--regress 331-339), voice_probe --tts (SAPI ru-RU, 27 фраз), каталог игры (LO basic 6 связок, advanced 6 связок; связка advanced 1 = d15+d13+d14), stats.tsv (d14: 42.6167, 3 звезды; d15: 42.6167, 2 звезды). Модель Vosk на месте (data/models/vosk-model-ru-0.42).
- План: (1) ApplyVideoLayout в LoadRecord; (2) GameChrome.SetVideoAvailable + поле _cameraButton + защита SetCameraMenu(true) по videoOk; (3) словарь без «все», тесты 27/32, пересборка фикстур; (4) --regress catalog + RunCatalogRegression с 11 Assert + свойства PreGameChrome (жанры/шапка/исполнения).
- Правки сделаны: GameChrome (поле _cameraButton, SetVideoAvailable, CameraButtonElement/CameraTextElement), MainWindow (ApplyVideoLayout + вызов в LoadRecord, защита SetCameraMenu, catalog в ApplyStartup: playDirectly/библиотека/вызов сценария, RunCatalogRegression с 11 Assert + хелперы CountCardTitles/FindTextBlockByText/FindTextBlockStartingWith/FindCardByTitle/EntryTypeNo), PreGameChrome (GenreButtonTitles, SelectedGenreButtonTitle, HeaderText, TakeButtonTitles + заполнение в RebuildLibrary/RebuildTakesRow), Program (--regress catalog), VoicePhraseTable (FilterAll и «все» удалены, комментарий 27), VoiceTests (строка «все» удалена, 27/27, PhraseTable_CountIs27). Variants остаются 32 («все» вариантов не имела).
- Дальше: dotnet build DanceLab.sln, пересборка фикстур, dotnet test, пять регрессий, снимки.
- Сборка 1: 0 ошибок, 0 предупреждений. Фикстуры: удалены 28 WAV и manifest.json, voice_probe --tts пересобрал 27 WAV + manifest (27 пар, «все»/vse.wav нет). Тесты: 56 View + 151 Core + 45 Capture + 7 Voice, 0 не прошло, 0 пропущено (фикстурный тест отработал на модели, 27/27).
- Регрессии: pregame 81 PASS (RESULT: PASS), ui 30 PASS, media 13 PASS, music 8 PASS.
- catalog, прогон 1: 10 из 11 — проверка 10 упала: у TextBlock звёзд, собранного Inlines (Run), свойство Text пустое; перевёл проверку на подсчёт Run с «★» через Inlines.
- Сборка 2 (только тело проверки 10 в RunCatalogRegression): 0 ошибок, 0 предупреждений. catalog, прогон 2: 11 PASS, RESULT: PASS (data/preview/trial-regress-catalog.log).
- Тесты повторены на финальной сборке: 259 прошло, 0 не прошло.
- Снимки: data/preview/pre-game/record.png (d15, карточка с видео), record-no-video.png (d14), game-no-video.png (d14, пауза). Снимки не читал (их читает ведущий).
- В дереве также есть изменения других задач (RecordCatalog.cs, StatsTable.cs, specs/*, tools/aist_import/canonical_export.py, game-catalog*.txt) — не мои, не тронуты.

## Итог

Сделано по пунктам 1-4 брифа; все проверки прошли: сборка 0/0, тесты 259/259, pregame 81, ui 30, media 13, music 8, catalog 11 PASS RESULT: PASS. Изменённые файлы: tools/player_trial/MainWindow.cs, GameChrome.cs, PreGameChrome.cs, Program.cs, src/DanceLab.Voice/VoicePhraseTable.cs, tests/DanceLab.Voice.Tests/VoiceTests.cs, data/voice-fixtures/ (вне git, пересобраны). Не подтвердил: ничего. Единственная поправка по ходу: проверка 10 каталога читает звёзды через Inlines (Run), потому что TextBlock.Text у такого блока пустой.

