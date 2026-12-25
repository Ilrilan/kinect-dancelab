# T111f8pgn1: PreGameChrome.Navigation «навигация», шаг 1 (листание страниц)

Дата: 25.12.2026. Исполнитель: implementer (GLM-5.3-Flash).

## Ход работы

- Прочитаны брифы (общий и частный). Создан этот файл.

## Сделано (черновик по ходу)

- Новый тип ScreenPaging в tools/player_trial/ScreenPaging.cs (150 строк кода): HasPages, CanTurnForward, CanTurnBackward, TurnPage (тела слово в слово, обращения к членам класса заменены на host.*), ResetOnShow (шесть блоков сброса в прежнем порядке). Там же интерфейс IScreenPagingHost.
- Способ передачи состояния: поверхность-интерфейс с явной реализацией в классе (21 член). Делегатов было бы 26 параметров конструктора (1 экран + 6 чтений счётчиков + 6 записей + 4 числа страниц + 2 списка + ListRowsPerPage + 6 переворотов); интерфейс даёт 22 строки в классе против ~30 строк вызова конструктора и группирует общее данное двух типов в одном месте (образец ILoginRitualCount).
- PreGameChrome.Navigation.cs: класс реализует IScreenPagingHost явно, ленивое pagingField + paging => pagingField ??= new ScreenPaging(this); переходники HasPages/CanTurnForward/CanTurnBackward/TurnPage с прежними именами, сигнатурами и доступностью; в Show шесть блоков заменены одной строкой paging.ResetOnShow(screen) с комментарием про первую страницу (S142). HeadAnswer = (null, null) не тронута.
- Проверка рефлексии: grep GetField("HasPages"/"CanTurnForward"/"CanTurnBackward"/"TurnPage") - пусто, полей-переходников не появилось (счётчики страниц остались полями класса).
- LOC: Navigation.cs 259 -> 174 (лимит 200 выполнен), ScreenPaging.cs 150.
- Тесты tests/DanceLab.View.Tests/ScreenPagingTests.cs: 8 фактов, все зелёные локально (8/8).

## Сделано

Новый тип: internal sealed class ScreenPaging в tools/player_trial/ScreenPaging.cs (150 строк кода), там же интерфейс IScreenPagingHost.

Таблица членов:
| Член | Где был | Что стало |
|---|---|---|
| HasPages | Navigation.cs 212-229 | уехал в ScreenPaging.HasPages; в классе переходник public bool HasPages => paging.HasPages |
| CanTurnForward | Navigation.cs 231-253 | уехал; переходник public bool CanTurnForward => paging.CanTurnForward |
| CanTurnBackward | Navigation.cs 255-277 | уехал; переходник public bool CanTurnBackward => paging.CanTurnBackward |
| TurnPage(int delta) | Navigation.cs 281-304 | уехал; переходник public void TurnPage(int delta) => paging.TurnPage(delta) |
| шесть блоков сброса в Show | Navigation.cs 126-154 | уехали в ScreenPaging.ResetOnShow(PreGameScreen) в прежнем порядке; в Show одна строка paging.ResetOnShow(screen) с прежним комментарием про первую страницу (S142, контракт «Листание») |
| stylesPage, recordsPage, cameraPage, profilesPage, historyPage, nextUpPage | Styles.cs 296/299, Camera.cs 200, Profiles.cs 773/775/777 | остались полями класса; тип читает и пишет через явную реализацию IScreenPagingHost |
| CountStylesPages, CountCameraPages, CountProfilesPages, PageCount, history, recommendations, ListRowsPerPage, TurnStylesPage, TurnRecordsPage, TurnProfilesPage, TurnCameraPage, TurnHistoryPage, TurnNextUpPage | класс | остались в классе; тип зовёт через IScreenPagingHost |
| CurrentScreen | PreGameChrome.cs 257 | осталось в классе; тип читает через IScreenPagingHost |

Способ передачи: поверхность-интерфейс IScreenPagingHost, класс реализует явно. Счёт: делегатов было бы 26 параметров конструктора (около 30 строк вызова в классе), интерфейс - 20 членов и 22 строки в классе (поле, ленивое свойство, 20 явных реализаций); плюс общее данное двух типов объявлено в одном месте, как ILoginRitualCount в T111f8lf1.

Рефлексия: grep GetField("HasPages"/"CanTurnForward"/"CanTurnBackward"/"TurnPage") в tests и tools - 0 вхождений; полей-переходников задача не создавала (счётчики остались полями), правки чужих файлов не потребовались.

Мёртвые члены: снятых нет - все перенесённые члены имели внешних читателей и оставлены переходниками; закрытые члены, потерявшие читателей, не обнаружены (Count*, history, recommendations, ListRowsPerPage читаются своими секциями). dead_fwd2: 3 unused-строки чужие (LoginFeature 1, MainWindow 2), моих нет.

Размеры: PreGameChrome.Navigation.cs 259 -> 174 строк кода (лимит 200). ScreenPaging.cs 150 строк кода.

Тесты: tests/DanceLab.View.Tests/ScreenPagingTests.cs, 8 фактов (HasPages на шести листаемых и на нелистаемых; CanTurnForward на последней/до последней у «Записей» и «Истории»; CanTurnForward на нелистаемом; CanTurnBackward на первой/после на всех шести; TurnPage своему экрану; TurnPage никому на нелистаемом; ResetOnShow обнуляет показанный и бережёт остальные; ResetOnShow на нелистаемом).

Числа тестов: View 2290 -> 2298 (+8, рост ровно на новые факты; до = 2298 - 8, других правок тестов View на ветке нет). Проверка copy_check pgn1-paging pgn1: build exit 0, 0 Warning(s); строки Passed!:
- DanceLab.Core.Tests: Passed! - Failed: 0, Passed: 1088, Skipped: 2, Total: 1090
- DanceLab.Capture.Tests: Passed! - Failed: 0, Passed: 93, Skipped: 0, Total: 93
- DanceLab.Voice.Tests: Passed! - Failed: 0, Passed: 22, Skipped: 1, Total: 23
- DanceLab.View.Tests: Passed! - Failed: 0, Passed: 2298, Skipped: 0, Total: 2298
- test exit 0

## Неверно или неточно

- Прямой dotnet build tools/player_trial/PlayerTrial.csproj без -p:NuitrackNet давал 19 чужих ошибок CS0246 в DanceLab.Capture.Nuitrack (скрипту проверки путь к SDK даёт свойство; в main-папку не писал). Полная проверка с этим свойством собирает решение без ошибок и предупреждений, на задачу не влияет.
- Первый прогон новых тестов: 1 факт из 8 падал по ошибке в самом тесте (ScreenPaging хранит host с конструктора, а тест в цикле подменял заглушку у старого экземпляра); исправлено в тесте, код задачи не менялся. Повторный прогон 8/8.

## Пропущено

нет

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pgn1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2298 (2290 и 8 новых фактов), отказов 0.
- `ScreenPaging.cs` прочитан целиком, дифф `PreGameChrome.Navigation.cs` и переходники прочитаны: свойства и метод листания перенесены слово в слово; шесть блоков сброса страниц из `Show` собраны в `ResetOnShow` в прежнем порядке; класс реализует поверхность `IScreenPagingHost` явно, по одной строке на член; четыре переходника с прежними именами и доступностью.
- Выбор исполнителя принят: поверхность-интерфейс (22 строки в классе) вместо 26 делегатов конструктора.
- Строка `HeadAnswer = (null, null);` в `Show` не тронута, как требовал бриф: её снимает задача T111f4k3a.
- Размеры: `PreGameChrome.Navigation.cs` 259 → 174 (минус 85), `ScreenPaging.cs` 150. Часть в норме.
- Расход: 33 вызова, около 1,12 миллиона токенов.
