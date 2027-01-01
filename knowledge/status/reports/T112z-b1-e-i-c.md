# T112z-b1-e-i-c: ожидание голоса по журналу роняет прогон e2e

Статус: выполнено, коммит скриптом commit_copy.sh, проверка copy_test.sh запущена из C:/work/dancelab в фоне.

## Сделано
- tools/player/Regression/E2eWalkVoice.cs:35-51: JournalMark читает журнал новым способом, отметка 0 также при неудаче чтения.
- tools/player/Regression/E2eWalkVoice.cs:53-72: новый частный статический ReadJournalLines: FileStream с FileAccess.Read и FileShare.ReadWrite | FileShare.Delete, чтение StreamReader'ом, разбор на строки; IOException возвращает null, вызывающий повторяет. Нового публичного члена продукта нет: SessionJournal и JournalFile буфера строк, события добавления строки или метода чтения не имеют (проверено чтением обоих файлов), поэтому применён запасной путь пункта 1 брифа; регрессии уже пользуются journal.Path.
- tools/player/Regression/E2eWalkVoice.cs:88-91 и 119-127: AwaitApplied читает через ReadJournalLines; не читалось: повтор на следующей уступке (Task.Delay 30, прежний) в пределах VoiceAppliedLimit; IOException сценарий больше не роняет.
- tools/player/Regression/E2eWalkVoice.cs:74-87 и 128-134: предикат по фактической строке: Kind == "input" и What == "voice", Details содержит фразу без учёта регистра (OrdinalIgnoreCase); мёртвые условия (Kind press, Kind voice, «Press [») убраны; комментарий и AwaitAppliedReason говорят про голосовую строку.
- Код продукта не тронут; фиксированных пауз не добавлено; прямых Press, RaiseEvent и внутреннего ввода не добавлено.

## Что печатается в details для варианта произношения
- VoiceInput.cs:61 (Command): journal.Input("voice", "«" + command.Text + "»: " + command.Action).
- VoicePhraseTable.cs:277-294 (Parse): VoiceCommand.Text равен основной фразе записи словаря, не услышанному тексту; услышанный вариант («два курсе») нормализуется и совпадает с формой записи, в команду идёт каноническая фраза. Поэтому в details печатается «два ракурса»: ViewsTwo; сравнения с вариантами из таблицы фраз не требуется, достаточно канонической фразы, регистр не учитывается (Normalize сам сравнивает в нижнем регистре, предикат через OrdinalIgnoreCase).

## Не подтверждено
- Локальная сборка решения в копии падает: 19 ошибок в DanceLab.Capture.Nuitrack (NuitrackFrames.cs, CS0246 ColorFrame и другие), то же при сборке проекта player; ошибки в слое захвата, к правке E2eWalkVoice.cs не относятся (файл правки в списке ошибок не назван). Сборку и тесты делает copy_test.sh (набор view Tests) как в брифе; прогона e2e нет до слияния, его делает ведущий на main.

## Тесты
- bash .pm/copy_test.sh t112zb1eic t112zb1eic view Tests из C:/work/dancelab, фоном, после коммита; результат в строке COPY TEST RESULT (ожидалась OK).
