# T112z-vf: подача голосовых фикстур по замечаниям первого контура 9-14

Дата: 2027-01-01, ветка t112zvf
Статус: правки готовы, идёт коммит и прогон тестов

## Сделал по пунктам 1-8

1. Heard один раз на подачу: в ветке повторов HandleResult не зовёт Heard на каждом
   итоге, а запоминает последний непустой итог (src/DanceLab.Voice/VoiceListener.cs,
   HandleResult, ветка if (_utteranceRetryActive), около :228-235); FeedUtteranceCore
   после принятой попытки зовёт Heard один раз (src/DanceLab.Voice/VoiceListener.Utterance.cs:80-84,
   метод :63-87). Живой путь не меняется (ветка else в HandleResult, event как раньше).
2. Итог подачи: FeedUtteranceCore и Feed возвращают UtteranceFeedResult: команда словаря
   и число сделанных попыток (VoiceListener.Utterance.cs:36-45, возврат :86; Feed
   в VoiceListener.cs:91, фикстурная ветка :101, живая :105). VoiceController.FeedFixture
   при неудаче пишет Journal.Input("voice", "фикстура не распознана за N попыток")
   (tools/player/VoiceController.cs:141-147); журнал передаёт окно:
   tools/player/Startup/WindowCommandInput.cs:111-117 (MakeVoice ставит Journal).
3. Гонка живого куска: подписка CaptureResampler в конструкторе идёт на новый FeedLive
   (VoiceListener.cs:49); кусок, вошедший в подачу после _capture = null, отбрасывается
   сразу и в фикстурную ветку не идёт (VoiceListener.Utterance.cs:89-101).
4. Summary Feed переписан: без захвата подача всегда завершается Stop, следующий вызов
   идёт в новый распознаватель, поэтому файл подаётся целиком одним вызовом
   (VoiceListener.cs:79-90), без длинных тире.
5. Тесты tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs: комментарий последовательности
   DuoSequence приведён к тому, что тест проверяет (список команд, не финальный текст,
   :72-75); новый тест состояния без повторов FixtureFeed_WithoutRetry_RecognizedOnce
   (:97-117); новый тест одного Heard на подачу с повторами
   FixtureFeed_Retry_HeardFiresOncePerFeed (:119-140). Общий пропуск без модели и фикстур
   вынесен в SkipIfNoVoiceAssets (:171-183), прежние проверки не ослаблялись.
6. Лишний Stop после подачи в FeedFixture убран; страховочный Stop перед подачей
   пояснён комментарием (tools/player/VoiceController.cs:136-140).
7. Мелочи: у членов partial-типа VoiceListener по одному XML-summary, осиротевших нет;
   summary FixtureFeedRetry один, упоминает FeedFixture игры и тесты
   (VoiceListener.Utterance.cs:14-17); устаревший комментарий тестов поправлен (пункт 5);
   годы 01.01.2026 заменены на 01.01.2027 в src/DanceLab.Voice/VoicePhraseTable.cs:125,
   :233, :272 (replace_all, вхождений ровно 3).
8. Длина файлов: node tools/code_size/code_size.ts 200 из папки копии, итог строкой
   после прогона (VoiceListener.cs дорос бы до предела, новая часть FeedLive вынесена
   в существующий partial VoiceListener.Utterance.cs).

## Не подтвердил / проблемы

Первая сборка: 21 ошибка среды копии (не резолвится nuitrack.net, проект Capture.Nuitrack,
я его не трогал) и 2 мои ошибки CS0518 (record struct требует IsExternalInit) в
VoiceListener.Utterance.cs:38, заменены на readonly struct. Коммиты: 5ee85030 (правки,
закоммитил ведущий), 00fa0ed1 (возврат потерянных при разнесении на partial членов
Start, Devices, ModelPresent; проект Voice собирается без ошибок).

## Правка по ревью T112z-vf (третий коммит)

1. Результат подачи в тестах (tests/DanceLab.Voice.Tests/VoiceTests.Recognition.cs):
   Fixtures_RecognizedAsTheirPhrases проверяет итог каждой подачи (Matched,
   Command.Action, Attempts в границе 1..6); FixtureFeed_WithoutRetry_RecognizedOnce
   проверяет Matched и Attempts == 1; новый тест FixtureFeed_Silence_ReportsFailureWithAttempts:
   тишина даёт Matched false, Command null и ровно 6 попыток с повторами.
2. Тест Heard усилен (FixtureFeed_Retry_HeardFiresOncePerFeed): события собираются в
   порядке прихода, проверяются ровно один Heard, ровно два события на подачу и порядок
   Heard после Command. На старом коде (Heard внутри HandleResult до Command на каждом
   итоге) тест падает на порядке или числе событий при любой попытке, включая первую.
3. Флаг ветки повторов гасится в finally при любом исходе, включая исключение подачи
   (src/DanceLab.Voice/VoiceListener.Utterance.cs, FeedUtteranceCore).
4. Summary FeedFixture дополнен: строка журнала «фикстура не распознана за N попыток»
   и true при неудаче (tools/player/VoiceController.cs). Тест журнала без окна невозможен:
   SessionJournal и VoiceController живут в сборке плеера tools/player, тесты Voice её не
   подключают, а набор View, который умеет плеер, на машине не запускается (среда окон
   WPF сломана); причина записана здесь вместо теста.

Лимит длины соблюдён (node tools/code_size/code_size.ts 200: 0 файлов сверх), тестовый
проект собирается без ошибок. Прогон: bash .pm/copy_test.sh t112zvf t112zvfv3 voice Tests
(набор View не запускается: среда), итог строкой в чате.
