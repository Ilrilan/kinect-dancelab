# T111f8sd5: дробление tools/player_trial/GameStyle.cs

Дата: 24.12.2026. Копия: C:/work/dancelab-wt/s30-gamestyle.

## Ход работы

- Прочитан бриф общий и частный; исходный файл GameStyle.cs (263 строки, 209 кода).
- Примечание: частный бриф указывает копию s29-gamestyle, сообщение задачи — s30-gamestyle;
  работаю в s30-gamestyle (указание задачи), имя отчёта из частного брифа сохранено.

## Перечень сущностей по коду

| N | Обязанность | Члены (строки исходника) | LOC кода | Зависимости | Решение |
|---|---|---|---|---|---|
| 1 | Палитра | Radius (16), 15 цветов (18-32) | 17 | Media | остаётся в GameStyle: ядро типа, имена читают другие файлы |
| 2 | Примитивы HUD | Solid (35-40), StageBrush (43-54), MakePlate (57-66), MakeText (69-83) | 41 | палитра | остаётся в GameStyle (тонкий слой поверх палитры) |
| 3 | Фабрики кнопок | MakeRoundButton (86-130), MakePrimaryButton (133-175), MakeSecondaryButton (178-222), MakeSegmentButton (225-250), SetSegmentSelected (253-260) | 167 | палитра, Solid | выносится: internal static class GameButtons, GameButtons.cs; в GameStyle одноимённые члены-делегаты с прежними именами и сигнатурами |

Остаётся в исходном файле: сущности 1 и 2 плюс 5 делегатов (по одному на член сущности 3).

План: новый файл tools/player_trial/GameButtons.cs; тест tests/DanceLab.View.Tests/GameButtonsTests.cs.

## Реализация

- Записаны GameButtons.cs (код перенесён слово в слово, обращения к палитре и Solid — через GameStyle.*),
  переписан GameStyle.cs (палитра и примитивы на месте, 5 членов кнопок стали делегатами с прежними
  именами и сигнатурами), создан тест GameButtonsTests.cs (6 фактов, StaRunner).
- Запущена общая проверка copy_check (сборка решения и все тесты).

Размеры (счётчик locfile, код без комментариев):

| Файл | До | После |
|---|---|---|
| tools/player_trial/GameStyle.cs | 209 | 87 |
| tools/player_trial/GameButtons.cs | нет | 150 |
| tests/DanceLab.View.Tests/GameButtonsTests.cs | нет | 99 |

База тестов DanceLab.View.Tests до правки: 891 Fact + 33 InlineData (после: +6 фактов).

## Проверки

- Прогон 1 copy_check: сборка упала, error xUnit2013 в GameButtonsTests.cs(97)
  (Assert.Equal(0, ...Triggers.Count) - анализатор требует Assert.Empty). Прогон 2 перезапущен
  с правкой Assert.Empty. Остальные проекты в прогоне 1: Voice.Tests Passed! 22, Core.Tests
  Passed! 922, Capture.Tests Passed! 93; View.Tests не добрался до прогона из-за сборки.

- Прогон 2 copy_check (итог): build exit 0, ошибок 0; строки Passed! по всем проектам:
  Core.Tests Passed! 0 failed / 922 passed; Voice.Tests Passed! 22; Capture.Tests Passed! 93;
  View.Tests Passed! 0 failed / 948 passed; test exit 0.
- Число тестов View.Tests: было 942 (948 минус 6 новых фактов; остальные файлы не менялись),
  стало 948, разница ровно 6 новых фактов. Замер по grep ([Fact]/[InlineData]) неточен
  (MemberData), в отчёте взяты числа прогона.

## Итог

- Готово: GameStyle.cs 209 -> 87 кода; новый internal static class GameButtons (150 кода)
  с фабриками кнопок; публичная/внутренняя поверхность GameStyle не менялась (члены-делегаты);
  поведение не менялось. Тест GameButtonsTests.cs, 6 фактов, все зелёные.
- Пропущено: нет.
