# T111f8sl13: разбор tools/player_trial/VoiceController.cs

Дата: 2026-12-25. Копия: C:/work/dancelab-wt/sl13-voicecontroller. Бюджет: 70 вызовов, 40 минут.

## Порядок работы (лог)

- Брифы прочитаны (общий + частный).
- Отчёт создан.

## Перечень сущностей (по коду VoiceController.cs, 202 строк кода)

Замечание по кандидатам из брифа (слушание, распознавание команд, синтез речи): эти обязанности
в коде уже живут в других типах (слушание и распознавание: `DanceLab.Voice.VoiceListener`,
синтез: другие типы окна). Сам VoiceController держит: определение устройства/модели,
пересчёт статуса, окно последней фразы, маршалинг событий слушателя в поток окна, жизненный
цикл слушателя. Дроблю по этим фактическим сущностям.

| Сущность | Обязанность | Члены (строки исходника) | LOC | Зависимости | Новый файл / тип |
|---|---|---|---|---|---|
| VoiceStatus | Статус для индикатора шапки | enum, 5 значений (10-27) | 7 | нет | VoiceStatus.cs / VoiceStatus (перенос существующего типа, не новый тип) |
| Определение устройства и модели | Найти микрофонный массив сенсора, проверить модель Vosk | FindDevice static (253-272), вызовы в конструкторе (56-57) | 13 | VoiceListener.Devices, ModelPresent, DefaultDevicePart | VoiceDeviceProbe.cs / VoiceDeviceProbe (новый, internal static) |
| Расчёт статуса | Чистая функция: факты -> VoiceStatus | тело UpdateState (166-170) | 5 | VoiceStatus | VoiceStateResolver.cs / VoiceStateResolver (новый, internal static) |
| Окно последней фразы | Фраза видна PhraseShowSec секунд, потом пусто | поля lastPhrase/lastPhraseUtc (49-50), LastPhrase (82-84), запись в Subscribe (240-241) | 6 | VoiceController.PhraseShowSec | VoicePhraseWindow.cs / VoicePhraseWindow (новый, internal sealed) |
| Остаётся в VoiceController | Публичная поверхность (события, свойства, Enabled/VoiceAllowed/SetAllowed/FeedFixture/Dispose), UpdateState (старт/стоп слушателя, обработка пропажи устройства), LoadListener (фоновая загрузка модели), Subscribe/Post (маршалинг событий в поток окна) | 34-251 | ~171 | VoiceListener, Dispatcher | исходный файл |

Четвёртый кандидат (не вынесено, описано для следующего шага цепочки): фоновая загрузка модели
LoadListener (197-234, ~25 строк кода): связана с dispatcher, флагом loading, полем listener и
рекурсивным вызовом UpdateState; вынос потребует колбэков и меняет не слово в слово. Публичные
имена и сигнатуры VoiceController не меняются.

## Размеры (LOC без комментариев и пустых строк, до -> после)

| Файл | До | После |
|---|---|---|
| tools/player_trial/VoiceController.cs | 202 | 168 |
| tools/player_trial/VoiceStatus.cs | - | 11 (перенос enum) |
| tools/player_trial/VoiceDeviceProbe.cs | - | 30 |
| tools/player_trial/VoiceStateResolver.cs | - | 14 |
| tools/player_trial/VoicePhraseWindow.cs | - | 21 |
| tests/DanceLab.View.Tests/VoiceStateResolverTests.cs | - | 38, 6 фактов |
| tests/DanceLab.View.Tests/VoicePhraseWindowTests.cs | - | 43, 5 фактов |
| tests/DanceLab.View.Tests/VoiceDeviceProbeTests.cs | - | 55, 4 факта |

Новые факты: 15. Число строк с [Fact] в tests/DanceLab.View.Tests: 1620 до -> 1635 после
(строк с [Theory] 15, не менялось). Публичная поверхность VoiceController не менялась:
события Command/Heard/StatusChanged, свойства ModelPresent/HasDevice/DeviceName/Status/
Level01/LastPhrase/Enabled/VoiceAllowed, константы ModelDir/PhraseShowSec, методы
SetAllowed/FeedFixture/Dispose: прежние.

## Проверка

`bash /c/work/dancelab/.pm/copy_check.sh sl13-voicecontroller sl13`: один прогон, без повторов:
build exit 0, test exit 0, все строки Passed!:

- `Passed!  - Failed:     0, Passed:  1065, Skipped:     2, Total:  1067, Duration: 3 s - DanceLab.Core.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:    93, Skipped:     0, Total:    93, Duration: 8 s - DanceLab.Capture.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:    22, Skipped:     1, Total:    23, Duration: 2 s - DanceLab.Voice.Tests.dll (net48)`
- `Passed!  - Failed:     0, Passed:  1715, Skipped:     0, Total:  1715, Duration: 39 s - DanceLab.View.Tests.dll (net48)`

DanceLab.View.Tests: 1700 до -> 1715 после, рост ровно 15 = число новых фактов.

## Сделано

- Вынесены сущности: VoiceStatus (перенос enum в свой файл), VoiceDeviceProbe (устройство и модель),
  VoiceStateResolver (чистый расчёт статуса), VoicePhraseWindow (окно последней фразы). Код перенесён
  слово в слово, менялись только обращения к членам и шапки новых файлов. Новых типов: 3.
- Публичная поверхность VoiceController не менялась; другие файлы не правились.
- Новые тесты: VoiceStateResolverTests (6 фактов), VoicePhraseWindowTests (5), VoiceDeviceProbeTests (4).
- Исходный файл 168 строк кода (было 202), в пределах 80-180.
- git не трогался, временных файлов вне .pm не создавалось, личные данные владельца не читались.

## Неверно или неточно

- Число «до» для тестов снято подсчётом строк с [Fact]/[Theory] по этой ветке и по выводу проверки
  (1715 после, минус 15 новых = 1700 до); прямого прогона тестов до правок не было, git не использовался.

## Пропущено

- Нет. Четвёртый кандидат на вынос (LoadListener, ~25 строк кода) описан в таблице сущностей
  для следующего шага цепочки; без него исходный файл уже в пределах лимита.
