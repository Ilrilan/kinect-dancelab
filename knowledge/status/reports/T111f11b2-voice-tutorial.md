# T111f11b2: обучение жестам остаётся вне слушания микрофона, скобки в условии шагов входа

Дата: 2026-12-26

## Ход работы

Все три правки внесены, проверка пройдена.

## Сделано

- tools/player/Features/VoiceGate.cs: в UpdateVoice экран Tutorial исключён из слушания на
  ступени PreGame (строка с комментарием S84); докстринг метода и шапка файла дополнены
  (все экраны до игры, кроме входа, главного меню и обучения жестам).
- tools/player/MainWindow.VoiceAnswers.cs: в VoiceQuestionStep скобки вокруг шаблона у `is`,
  смысл не менялся, компилятор принял форму из брифа.
- tests/DanceLab.View.Tests/VoiceGateTests.cs: Tutorial добавлен к исключениям, факт переименован
  в PreGame_ListensOnAllScreensExceptLoginAndMenuAndTutorial, докстринг поправлен. Вместо массива
  имён с Contains (потребовал бы using System.Linq и новую строку при лимите 200) условие в той же
  строке заменено на `screen is PreGameScreen.Login or PreGameScreen.Menu or PreGameScreen.Tutorial`.
- Проверка: `bash /c/work/dancelab/.pm/copy_test.sh f11b2 f11b21 view Voice`: error lines in
  build: 0, build exit 0, строка `Passed!  - Failed:     0, Passed:    83, Skipped:     0,
  Total:    83`, test exit 0.
- Строки кода: VoiceGate.cs 68, MainWindow.VoiceAnswers.cs 13, VoiceGateTests.cs 200 (лимит
  соблюдён, строки не добавлялись).
- `git status --short`: ровно три изменённых файла и этот отчёт (untracked).

## Неверно или неточно

- Замечаний нет: форма `is ("..." or ...)` из брифа скомпилировалась как есть.

## Пропущено

- Ничего не пропущено.

## Первый контур (ведущий, 26.12.2026 07:55)

Дифф против 38de5e3a прочитан целиком: три файла, правило слушания в `VoiceGate.UpdateVoice` получило исключение Tutorial, докстринги дополнены, `VoiceQuestionStep` со скобками вокруг шаблона, тест `VoiceGateTests` дополнен без роста файла (ровно 200 строк кода). Прогон тестов окна с именем `Voice`: 83 из 83.

Замечаний нет.
