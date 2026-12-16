# T93 — скорость голосом, окно

статус: начато

Бриф: `C:\Users\ilril\AppData\Local\Temp\pg_longdance\t93_brief.md`.
Задача: T93 спеки `specs/player/trial-voice-menu.md`; имена — `specs/player/trial-labels.md`.
Файлы: `tools/player_trial/PreGameChrome.cs`, `tools/player_trial/MainWindow.cs`, `tools/player_trial/GameChrome.cs` (только пункт 1).

## Ход работы

- (старт) читаю спеку и исходники.
- Спека и словарь прочитаны (S92, trial-labels раздел 1 и 6). Исходные факты брифа подтверждены:
  действия `SpeedDown/SpeedUp/SpeedNormal` в `src/DanceLab.Voice/VoicePhraseTable.cs` есть
  («медленнее», «быстрее», «обычная скорость»); фикстуры в `data/voice-fixtures`:
  `medlennee.wav`, `bystree.wav`, `obychnaya_skorost.wav`, `svyazka_pyat.wav` — все существуют.
- В `RunPreGameRegression` сейчас ровно 75 Assert (последний прогон в журнале: 75 PASS, 0 FAIL) —
  совпадает с брифом; новых проверок будет 5, станет 80.
- План: GameChrome — статическое свойство `SpeedSteps`; PreGameChrome — ряд «Скорость» над «Стартом»,
  событие `SpeedSelected`, метод `SetSpeed`; MainWindow — подписка, `SetSpeed` при построении карточки
  и в `OnSpeedChanged`, маршрутизация голоса, регрессия (метод «фраза → файл» + 5 проверок).
- Код написан по всем пяти пунктам брифа. В новой регрессии pregame 80 Assert (75 + 5), как в брифе.
  Замечание: в рабочем дереве есть чужие несcommitted правки (specs/player/trial-catalog.md,
  specs/studio/import-*.md, src/DanceLab.Voice/VoicePhraseTable.cs, tests/DanceLab.Voice.Tests/VoiceTests.cs) —
  я их не трогал и не читаю как свою область.
- `dotnet build DanceLab.sln` — 0 ошибок, 0 предупреждений.
- Запускаю `dotnet test DanceLab.sln`.
- Тесты: Core 151, View 56, Capture 45, Voice 7 — все прошли (0 не пройдено).
- Регрессия pregame, прогон 1: FAIL — мой дефект: `speedRow` было readonly-полем и при второй
  сборке карточки бросало InvalidOperationException («уже логический дочерний»). Сами новые
  проверки голоса прошли: «быстрее» 1.5 с подсвеченной 1.5× (фон #FF7FD3FF), «медленнее» 1.0,
  «медленнее» 0.5, «обычная скорость» 1.0.
- Исправлено: панель ряда строится заново в каждом RebuildRecord (поле не readonly), SetSpeed
  работает и без карточки (только запоминает скорость). Пересборка 0/0.
- Запускаю регрессию pregame, прогон 2.
- Регрессия pregame, прогон 2: ASSERT PASS 80, FAIL 0, RESULT: PASS. Новые проверки в журнале:
  «быстрее» даёт скорость 1.5 и подсвечивает 1.5× (кнопка=#FF7FD3FF) PASS; «медленнее» 1.0 PASS;
  ещё «медленнее» 0.5 PASS; «обычная скорость» 1.0 PASS; на паузе «быстрее» не меняет
  (speedFactor=1.0) PASS. Порядок прежних шагов и их проверки не менялись.
- Регрессия ui, прогон 1: FAIL на «видео прошло дальше за 1.2 с» (delta=0.281s) — проверка
  времени, в пяти прошлых прогонах delta стабильно около 2.3 s; правки воспроизведение не трогают.
  Прогон 2 (через паузу): 30 ASSERT PASS, RESULT: PASS, delta=2.330s — сбой среды, не дефект.
- Регрессия media: 13 ASSERT PASS, RESULT: PASS (прошлый прогон тоже 13 — совпадает с брифом).
- Снимок: `data/preview/pre-game/record.png` снят (--game-state record --shot-after 2), не читался.

## Итог

Сделано по пунктам 1-5 брифа, все обязательные проверки зелёные. Изменённые файлы:
`tools/player_trial/GameChrome.cs` (только пункт 1), `tools/player_trial/PreGameChrome.cs`,
`tools/player_trial/MainWindow.cs`. Не подтвердил: ничего; единственный прокол — дефект
повторного использования панели ряда (найден прогоном 1 pregame, исправлен, перепроверен).

