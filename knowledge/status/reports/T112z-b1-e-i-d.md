# T112z-b1-e-i-d: правки первого контура T112z-b1-e-i-c

Статус: в работе. Бриф: C:/work/dancelab/.pm/briefs/t112zb1eid.md. Бюджет жёсткий (16 вызовов), файл дополняется по возможности.

План:
1. Деление E2eWalkVoice.cs (237 строк кода): чтение журнала (ReadJournalLines, JournalMark и связанное) выносится в tools/player/Regression/E2eWalkVoice.Journal.cs (partial), оба файла <= 200 строк кода, вызовы не меняются.
2. Позиция журнала при ошибке чтения не сбрасывается в ноль (E2eWalkVoice.cs:43, :91): хранится последняя успешная позиция, при ошибке - нет новых строк и повтор на следующей уступке; комментарий :31-32 приводится к коду.
3. Тест на ReadJournalLines в tests/DanceLab.View.Tests, если помощник достижим из тестов.
4. Отчёт T112z-b1-e-i-c.md дописывается разделом «Правки первого контура».

Проверка: bash .pm/copy_test.sh t112zb1eic t112zb1eid view Tests (фон, из C:/work/dancelab). Коммит только через .pm/commit_copy.sh с commit-msg-2.txt.
