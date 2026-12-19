# # T110a, T110c: ядро, экран по предположению; голос, «да» и «нет»

## Ход работы

15:24 — прочитал бриф, копия `C:\work\dancelab-wt\t110lib` на месте. Читаю спеки и факты.

15:33 — прочитал спеки (trial-scene.md S120 и контракт, trial-voice-menu.md S87), T110-facts.md
(пункты 1 и 6), слова владельца. Прочитал SceneSettings.cs, ScreenPlane.cs, GestureDemo.cs,
SceneTests.cs, VoicePhraseTable.cs, VoiceTests.cs, VoiceListener.cs. Прикинул числа: центр и
азимуты из S120 сходятся (360→0, 270→−90); ширина 65" = 1,439, высота 0,809 сходятся; ширина
43" по формуле 0,9519 — у спеки 0,953, расхождение 0,0011 (в тест поставлю число формулы).
Голос: слушатель распознаёт без грамматики (комментарий в VoiceListener.EnsureRecognizer:
ANSI-маршалинг грамматики ломал кириллицу), фразы отбирает VoicePhraseTable.Parse — новые
фразы попадают в распознавание сами, правка слушателя не нужна.

15:32 — Код написан. T110a: `SceneSettings.cs` — константы AssumedDistanceM/AssumedCenterHeightM
и метод AssumedScreen(); `SceneTests.cs` — 7 тестов. T110c: `VoicePhraseTable.cs` — в конец enum
добавлены Yes, No, в таблицу «да», «готово» (Yes), «нет» (No), словарь 55 команд; `VoiceTests.cs` —
таблица фраз 55, CountIs55 вместо CountIs52, новый тест YesNoPhrasesGiveTheirActions.
Сборка решения: 0 предупреждений, 0 ошибок. Первый прогон тестов: Core 304/306 — два моих теста
упали: нормализация азимута 360→−180 и 270→+90 вместо 0 и −90 (формула `((v%360)+360)%360−180`
сдвигает, а не нормализует). Исправлено на `v − 360·floor((v+180)/360)`, v = FacingDeg+180.
Повторный прогон Core: 306 из 306 (было 299, +7 новых). View 144/144, Capture 45/45,
Voice 8 пройдено + 1 пропуск (фикстуры — папки data в копии нет).
Дальше: синтез wav инструментом voice_probe --tts, три файла в основную папку data/voice-fixtures.

15:36 — Фикстуры: `voice_probe --tts` синтезировал все 55 фраз во временный каталог
`t110-tts`; в основную папку `data/voice-fixtures/` скопированы только три: da.wav, gotovo.wav,
net.wav (36846/47886/41326 байт). Манифест до правки скопирован в
`C:\Users\ilril\AppData\Local\Temp\pg_longdance\t110-tts-backup\manifest.json`; в манифест
дописаны три пары тем же форматом, стало 53 пары. Тест фикстур прогнан реально: временный
junction `копия/data/voice-fixtures` → основная папка плюс `DANCELAB_VOSK_MODEL` на модель из
основной папки — Voice.Tests 9 из 9, 0 пропусков, 37 секунд (53 фикстуры, включая три новых,
услышаны своими фразами и действиями). После прогона junction и лог пробы из копии удалены,
состояние копии восстановлено. Финальная сборка после правки азимута: 0 предупреждений,
0 ошибок. Финальный прогон решения: Core 306, Voice 8+1 пропуск, Capture 45, View 144 —
все пройдено.


## Итог

Обе задачи сделаны, окно (tools/player_trial) не тронуто, спеки не тронуты, git не тронут, игра не запускалась.

### T110a. Экран по предположению (S120)

- `C:\work\dancelab-wt\t110lib\src\DanceLab.Core\Scene\SceneSettings.cs` — константы
  `AssumedDistanceM = 2.5`, `AssumedCenterHeightM = 1.0` и метод `AssumedScreen()`: null при
  Floor null / PlayerStart null / FacingDeg NaN; иначе центр `PlayerStart + 2,5·(sin F; 0; cos F)`
  по горизонтали, высота `−Floor.SensorHeightM + 1,0`; наклон 0; `YawDeg = FacingDeg + 180`,
  приведённое к [−180; 180); стороны из `DiagonalIn` и `ScreenSolver.Aspect`; `Screen` не меняется.
- `C:\work\dancelab-wt\t110lib\tests\DanceLab.Core.Tests\SceneTests.cs` — 7 тестов:
  AssumedScreen_EmptyScene_GivesNull, AssumedScreen_OwnerCase_GivesCenterYawPitchAndSize,
  AssumedScreen_Facing90_GivesCenterAndYawMinus90, AssumedScreen_DoesNotTouchScene,
  AssumedScreen_Diagonal43_GivesFormulaWidth, AssumedScreen_NanFacing_GivesNull,
  AssumedScreen_NoFloor_GivesNull.

### T110c. Голос: «да» и «нет» (S87)

- `C:\work\dancelab-wt\t110lib\src\DanceLab.Voice\VoicePhraseTable.cs` — в конец enum (после
  ViewsOne) добавлены `Yes`, `No`; в таблицу три записи без вариантов: «да»→Yes, «готово»→Yes,
  «нет»→No; словарь 55 команд.
- `C:\work\dancelab-wt\t110lib\tests\DanceLab.Voice.Tests\VoiceTests.cs` — таблица фраз 55,
  `PhraseTable_CountIs52` заменён на `PhraseTable_CountIs55`, новый
  `PhraseTable_YesNoPhrasesGiveTheirActions` (действия, регистр и пробелы).
- Фикстуры в основной папке `C:\work\dancelab\data\voice-fixtures\`: новые wav —
  `da.wav`, `gotovo.wav`, `net.wav`; `manifest.json` дополнен тремя парами (50 → 53 пары),
  бэкап прежнего: `C:\Users\ilril\AppData\Local\Temp\pg_longdance\t110-tts-backup\manifest.json`.
- Как новые фразы попадают в распознавание: слушатель НЕ строит грамматику из таблицы —
  `VoiceListener.EnsureRecognizer` создаёт `VoskRecognizer` без грамматики (строка грамматики
  уходит в библиотеку как ANSI, кириллица ломается, проверено 15.12.2026), речь распознаётся
  свободно, в `HandleResult` итоговый текст отдается в событие `Heard`, затем
  `VoicePhraseTable.Parse` сравнивает его со словарём и только фраза словаря вызывает
  `Command`. Правка слушателя не нужна: «да», «готово», «нет» попадают в распознавание сами
  через таблицу.

### Числа

- Сборка решения: 0 предупреждений, 0 ошибок (проверена дважды: после правок и после правки азимута).
- Тесты решения (финальный прогон): Core.Tests 306 из 306 (было 299, +7 новых), Voice.Tests
  8 пройдено + 1 пропуск (тест фикстур: в копии нет модели), Capture.Tests 45 из 45,
  View.Tests 144 из 144.
- Тест фикстур реально: Voice.Tests 9 из 9, 0 пропусков, 37 секунд — модель
  `DANCELAB_VOSK_MODEL=C:/work/dancelab/data/models/vosk-model-ru-0.42`, фикстуры основной
  папки через временный junction в копии; 53 фикстуры включая три новые услышаны своими
  действиями.

### Не подтвердил / расхождения

- Число спеки «диагональ 43 даёт ширину 0,953» с формулой не сходится: 43·0,0254 = 1,0922 м,
  ширина 1,0922·(16/9)/√((16/9)²+1) = 0,9519 м; расхождение 0,0011 больше допуска 0,001
  (похоже, в спеке аспект округлён до 1,78: 0,5354·1,78 = 0,953). В тесте и здесь верное число
  формулы 0,9519; спека не правилась (по брифу). Остальные числа S120 сходятся: центр
  (0; −0,07; −0,15), азимут 0 и −90, стороны 65" 1,439 и 0,809 (допуск 0,001).
- В работе: два сбоя нормализации азимута в AssumedScreen (360 давало −180, 270 давало +90),
  найдены тестами, исправлены на `v − 360·floor((v+180)/360)`, v = FacingDeg + 180.
- До задачи манифест фикстур покрывал 50 фраз из 52 словаря (нет wav «два ракурса» и
  «один ракурс»); после дополнения — 53 пары из 55 фраз. Прежняя неполнота не моя и в бриф
  не входила; полного покрытия фикстурами словаря не подтвердил (53 из 55).
