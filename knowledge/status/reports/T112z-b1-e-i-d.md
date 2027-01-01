# T112z-b1-e-i-d: правки первого контура T112z-b1-e-i-c

Статус: готово (01.01.2027). Бриф: C:/work/dancelab/.pm/briefs/t112zb1eid.md. Исполнитель израсходовал бюджет (16 вызовов), итог ниже дописан ведущим по ответу исполнителя и отчёту ревьюера review-t112zb1eid.md.

План:
1. Деление E2eWalkVoice.cs (237 строк кода): чтение журнала (ReadJournalLines, JournalMark и связанное) выносится в tools/player/Regression/E2eWalkVoice.Journal.cs (partial), оба файла <= 200 строк кода, вызовы не меняются.
2. Позиция журнала при ошибке чтения не сбрасывается в ноль (E2eWalkVoice.cs:43, :91): хранится последняя успешная позиция, при ошибке - нет новых строк и повтор на следующей уступке; комментарий :31-32 приводится к коду.
3. Тест на ReadJournalLines в tests/DanceLab.View.Tests, если помощник достижим из тестов.
4. Отчёт T112z-b1-e-i-c.md дописывается разделом «Правки первого контура».

Проверка: bash .pm/copy_test.sh t112zb1eic t112zb1eid view Tests (фон, из C:/work/dancelab). Коммит только через .pm/commit_copy.sh с commit-msg-2.txt.

Итог:
1. E2eWalkVoice.cs разделён: помощники чтения журнала (JournalMark, ReadJournalLines, AwaitApplied, VoiceAppliedLimit) вынесены в tools/player/Regression/E2eWalkVoice.Journal.cs; по счётчику строк (предел 200 строк кода) сверх предела ни одного файла.
2. При неудачном чтении JournalMark возвращает последнюю успешную позицию, а не ноль; повтор на уступке в пределах VoiceAppliedLimit без изменений; комментарий приведён к коду.
3. Тест tests/DanceLab.View.Tests/E2eWalkJournalReadTests.cs: файл, открытый писателем, читается помощником; ошибка чтения даёт пусто без исключения. Для теста ReadJournalLines переведён из private в internal static (InternalsVisibleTo для тестов был уже).
4. Раздел «Правки первого контура» дописан в отчёте T112z-b1-e-i-c.md.
Проверка: bash .pm/copy_test.sh t112zb1eic t112zb1eid view Tests, COPY TEST RESULT: OK, прошло 2745, не прошло 0, пропущено 0. Ревью первого контура на правках: review-t112zb1eid.md, блокирующего нет.
