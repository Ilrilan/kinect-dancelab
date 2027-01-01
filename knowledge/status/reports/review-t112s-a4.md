# Ревью T112s-a4 (первый контур, задача: один конвертер записи даты)

Копия: C:/work/dancelab-wt/t112sa4 (ветка t112sa4), коммит f2e6d816, родитель 1483e7d1.
Ревьюер: reviewer, 2027-01-01. Сборку и тесты не запускал (запрет брифа), опирался на дифф, поиск по тексту и чтение файлов.

Вердикт: блокирующего нет. Вызовов инструментов: 7. Токенов: не измерено, у роли нет счётчика.

Статус: готово

## Блокирует

1. Ничего: код конвертера и регистрации дословно совпадают с убранными копиями, отклонений от контракта в коде нет.

## Стоит поправить

1. Тест Read слабее контракта: проверяет тип исключения, но не его текст, а бриф (требование 1) держит именно текст («Read бросает то же исключение с тем же текстом»). tests/DanceLab.Core.Tests/UtcSecondsConverterTests.cs:43-44: `Assert.Throws<NotSupportedException>(` и `() => JsonSerializer.Deserialize<DateTime>("\"2026-01-02T03:04:05Z\"", options));`. Сам текст в коде верный (UtcSecondsConverter.cs:17), но его смену тест не заметит. Поправка: взять исключение из Assert.Throws и сравнить Message с дословной строкой.

2. Отчёт задачи указывает неверные строки двух регистраций. knowledge/status/reports/T112s-a4.md:14: «(AttemptHistoryStore.cs:23, ProfileStoreWriter.cs:21, SceneFileWriter.cs:23)». В ProfileStoreWriter.cs и SceneFileWriter.cs выше убрано по два using, строка сдвинулась на 2. Вывод `grep -rn "UtcSeconds" src/DanceLab.Core`: `Profiles\AttemptHistoryStore.cs:23`, `Profiles\ProfileStoreWriter.cs:19`, `Scene\SceneFileWriter.cs:21`.

3. Отчёт задачи ошибается про отсутствие старых тестов формата. T112s-a4.md:22: «прежних тестов на точный формат даты по grep не было». Они есть у всех трёх хранилищ: AttemptHistoryStoreTests.cs:53 `Assert.Contains("\"t\":\"2026-12-17T14:03:00Z\"", line, StringComparison.Ordinal);`, ProfileStoreTests.SaveLoad.cs:28 `Assert.Contains("\"tutorialDoneUtc\": \"2026-12-15T11:00:00Z\"", File.ReadAllText(path), StringComparison.Ordinal);`, SceneFileWriterTests.cs:94 `Assert.Contains("\"calibratedUtc\": \"2026-12-18T10:00:00Z\"", text, StringComparison.Ordinal);`. Новый тест не лишний (он проверяет сам конвертер, доли секунды и Read), но обоснование в отчёте надо исправить.

## Заметки

1. Остаток находки L3: дословный текст исключения Read теперь живёт в двух местах, UtcSecondsConverter.cs:17 и AttemptHistoryStore.cs:159 (RoundedDoubleConverter, :155). В рамках контракта задачи (только даты) это допустимо; выносить ли общий «только запись» Read, решает ПМ отдельной задачей.

2. Ветка не-UTC в Write (`value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime()`, UtcSecondsConverter.cs:22) тестом не покрыта: оба теста записи дают DateTimeKind.Utc (:19, :31). Поведение старое, не менялось.

3. Комментарий класса несёт номер задачи и историю правки: «Общий конвертер записи даты для файлов ядра (T112s-a4, вместо копий в хранилищах):» (UtcSecondsConverter.cs:9); номер задачи есть и в комментарии теста (UtcSecondsConverterTests.cs:9). После закрытия задачи фраза «вместо копий в хранилищах» будет указывать на несуществующий код. Конвенцию проекта про номера задач в комментариях не проверял.

4. За рамками задачи (поиск шёл и по tools): tools/player/SceneCheck.cs:72 и :74 печатают даты с тем же шаблоном `"yyyy-MM-dd'T'HH:mm:ss'Z'"` (свой экземпляр строки формата, для лога). На файлы не влияет.

5. В отчёте задачи HTML-сущности вместо угловых скобок: «JsonConverter&lt;DateTime&gt;» (T112s-a4.md:5, :19); в Markdown достаточно обратных кавычек.

## Ответы на вопросы 1-5

1. Подтверждено. src/DanceLab.Core/UtcSecondsConverter.cs:23: `writer.WriteStringValue(utc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));`, дословно та же строка, что в убранных копиях (по диффу старые AttemptHistoryStore.cs:161, ProfileStoreWriter.cs:156, SceneFileWriter.cs:193); нормализация к UTC та же (:22). Read, :17: `throw new NotSupportedException("Чтение идёт вручную через JsonDocument, конвертер нужен только для записи.");`, тексты всех трёх копий в диффе одинаковы и совпадают с новым.

2. Подтверждено. Команда: `grep -rn --include=*.cs --exclude-dir=obj --exclude-dir=bin "JsonConverter" C:/work/dancelab-wt/t112sa4/src C:/work/dancelab-wt/t112sa4/tests C:/work/dancelab-wt/t112sa4/tools`. Вывод, две строки: `src\DanceLab.Core\Profiles\AttemptHistoryStore.cs:155: private sealed class RoundedDoubleConverter : JsonConverter<double>` и `src\DanceLab.Core\UtcSecondsConverter.cs:13: internal sealed class UtcSecondsConverter : JsonConverter<DateTime>`. Копий JsonConverter<DateTime> не осталось ни в ядре, ни в src, tests, tools. Регистрации: AttemptHistoryStore.cs:23 `Converters = { new UtcSecondsConverter(), new RoundedDoubleConverter() }`, ProfileStoreWriter.cs:19 и SceneFileWriter.cs:21 `Converters = { new UtcSecondsConverter() }`.

3. Частично. Формат записи проверен по литералу через JsonDocument: UtcSecondsConverterTests.cs:21-23, `JsonDocument.Parse(json)` и `Assert.Equal("2026-01-02T03:04:05Z", doc.RootElement.GetString());`, своей копии формата тест не подставляет; усечение долей секунды тоже (:28-37). Read: проверен только тип исключения, текст нет («Стоит поправить», п. 1). Доступ теста к internal классу законный: src/DanceLab.Core/CoreTestsVisibility.cs:2 `[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("DanceLab.Core.Tests")]`.

4. Частично. Путь соответствует брифу, но «папки общего назначения» в ядре нет: в корне src/DanceLab.Core до этого коммита лежал только CoreTestsVisibility.cs (атрибут сборки), весь остальной код разложен по папкам признака (Canonical, Flow, Gestures, Play, Profiles, Reconstruction, Scene, Settings). Конвертер стал первым кодовым файлом в корне. Место приемлемое и переезжать не требует: им пользуются два признака (Profiles и Scene), ни к одному из них он не относится, а папка ради одного файла не нужна. Если появятся другие сквозные помощники, тогда завести для них отдельную папку.

5. Подтверждено. Поведение файлов: код Write и Read дословно тот же (п. 1), строки списков Converters дифф не трогает, три старых теста формата («Стоит поправить», п. 3) в коммите не менялись. Состав коммита: 5 файлов, все файлы задачи; commit-msg-1.txt не в коммите (`?? commit-msg-1.txt` в `git status --short`), служебных строк в сообщении коммита нет. Размер: `node tools/code_size/code_size.ts 200` из копии даёт «files: 1859; over 200 code lines: 0» (в отчёте задачи 1857 файлов; расхождение в 2 файла не выяснял, нарушений нет в обоих случаях). Тире: `grep -n "—" knowledge/status/reports/T112s-a4.md` пусто (код выхода 1), длинных тире в отчёте нет.

## Не подтверждено

1. Прогон тестов (1097 прошло, 0 отказов) и сборка: не запускал по запрету брифа, это измерение исполнителя.
2. Расход токенов: счётчика у роли нет.
3. Причина расхождения числа файлов счётчика (1859 против 1857 в отчёте задачи): не выяснял, берёг бюджет.

Просмотрено: дифф f2e6d816 целиком (src/DanceLab.Core/Profiles/AttemptHistoryStore.cs, src/DanceLab.Core/Profiles/ProfileStoreWriter.cs, src/DanceLab.Core/Scene/SceneFileWriter.cs, src/DanceLab.Core/UtcSecondsConverter.cs, tests/DanceLab.Core.Tests/UtcSecondsConverterTests.cs); контекст tests/DanceLab.Core.Tests/AttemptHistoryStoreTests.cs:46-55, SceneFileWriterTests.cs:83-94, ProfileStoreTests.SaveLoad.cs:22-36; src/DanceLab.Core/CoreTestsVisibility.cs:2; дерево src/DanceLab.Core; бриф C:/work/dancelab/.pm/briefs/t112s-a4.md; отчёт C:/work/dancelab-wt/t112sa4/knowledge/status/reports/T112s-a4.md; вызовов инструментов: 7
