# T109cc — ядро: правки по критику и уборка

## Ход работы

- 20:43 — старт. Копия `C:\work\dancelab-wt\t109cc` на месте. Читаю целевые файлы: StopPoseTracker.cs, StopPoseTests.cs, ScreenPlane.cs, Vec3.cs, GestureLeader.cs, спеку `specs/player/trial-dance-flow.md`; проверяю использование `Dwell` и `Normal`/унарного минуса по всему репо и в `tools/`.
- 20:46 — факты собраны: `Dwell` в `tools/` не используется (там TutorialOrder Point, Nod, Shake); `ScreenPlane.Normal` вызовов не имеет; унарный минус Vec3 — только скалярные минусы в других файлах. Спека `trial-dance-flow.md` строка 69: StillRootM 0,18 доли длины ноги с полным текстом комментария; спека `trial-gesture-menu.md` строки 166 и 168: рука на учебную кнопку теперь у шага Nod (по «то же с боковым отклонением 0.05 радиана»), тексты наставника заданы дословно.
- 20:49 — правки внесены: StillRootM 0,15 → 0,18 с комментарием по строке контракта; тест корня раздвоен (0,16 не ломает — новый RootShiftWithinStillRootMKeepsHold, 0,20 ломает — RootShiftBeyondStillRootMPreventsFiring с новыми числами); удалены ScreenPlane.Normal и унарный минус Vec3; в GestureLeader удалён TutorialStep.Dwell (enum, Title, Caption, RightArmDir), ветка руки на кнопку переехала в Nod по спеке, подписи трёх шагов переписаны по строке 168 спеки; в GestureTests цикл Point+Dwell → Point+Nod, добавлен тест текстов наставника. Дальше: прогон тестов ядра, затем сборка и тесты всего решения.

## Итог

Поправлено (копия `C:\work\dancelab-wt\t109cc`, только ядро и его тесты; `tools/` не тронуты, спеки не тронуты).

1. `src/DanceLab.Core/Canonical/StopPoseTracker.cs`, строка 20: `StillRootM` 0,15 → 0,18; комментарий переписан по строке контракта `specs/player/trial-dance-flow.md:69`: «перемещение корня за время удержания не больше, доли длины ноги (около 0,15 метра; корень канонического кадра хранится в долях длины ноги, CanonicalFrame; на глаз; правка 18.12.2026 по критику ядра)».
2. `tests/DanceLab.Core.Tests/StopPoseTests.cs`, строки 238-278: тест корня раздвоен по брифу. Новый `RootShiftWithinStillRootMKeepsHold`: корень уходит в сторону 0,04 доли в секунду, к моменту HoldSec сдвиг 0,16 доли (меньше 0,18) — неподвижность не нарушена, Fired ровно один кадр на 4,0 с. `RootShiftBeyondStillRootMPreventsFiring` переведён на новые числа: 0,05 доли в секунду, порог 0,18 проходится на 3,6 с (сдвиг 0,20 — на 4 с), раньше HoldSec — попытка перезапускается, Fired нет.
3. Мёртвый код удалён: `src/DanceLab.Core/Scene/ScreenPlane.cs` — свойство `Normal` (было строки 96-97, вызовов не было ни в коде, ни в тестах — grep по src/tests/tools); `src/DanceLab.Core/Scene/Vec3.cs` — унарный минус `operator -(Vec3)` (была строка 18; найденные минусы в других файлах — скалярные). После удаления сборка и тесты прошли: скрытых вызовов не вскрылось.
4. `src/DanceLab.Core/Gestures/GestureLeader.cs`: `TutorialStep.Dwell` удалён из перечисления вместе с ветками `Title` («Нажатие») и `Caption`. Подписи (`Caption`) трёх шагов переписаны дословно по спеке `specs/player/trial-gesture-menu.md:168`:
   - Point: «Поднимите руку в сторону экрана: появится курсор. Ведите рукой: курсор идёт за рукой, кнопка под курсором подсвечивается.»
   - Nod: «Доведите курсор до кнопки и кивните: кивок нажимает выбранную кнопку.»
   - Shake: «Покачайте головой в стороны: это „нет“ и „назад“.» (не менялась, совпадает со спекой).
   - `RightArmDir`: ветка руки на учебную кнопку (`Dir(0.05 - TurnRad, ArmUpRad)`), бывшая у Dwell, переехала на шаг Nod — не по инициативе, а по контракту свежей спеки (строка 166: «Nod: рука направлена на учебную кнопку (то же с боковым отклонением 0.05 радиана)»; строка 171: в Point и Nod рука в мире к зрителю с компонентом не меньше 0.9). Просто удалить ветку — Nod остался бы в стойке и разошёлся бы со спекой. Обновлены doc-комментарии класса и метода.
5. `tests/DanceLab.Core.Tests/GestureTests.cs`: `Leader_Point_RightArmTowardViewer` ведёт цикл по `Point, Nod` (было `Point, Dwell` — по спеке жест в Nod проверяется тем же числом 0.9, проверка не ослаблена); `Leader_PoseAt_BonesUnitValidAndHeadingThreeQuarter` идёт по всем значениям перечисления и после удаления Dwell. Прежних тестов текстов подписей в GestureTests не было (проверено grep) — добавлен `Leader_TitlesAndCaptions_MatchSpec`: три заголовка и три подсказки сравниваются с текстами строки 168 спеки, плюс проверка, что слова «кольц…», «Удержите», «удержива…» в подписях не встречаются.

Числа.

- Быстрый прогон `dotnet test …tests/DanceLab.Core.Tests/DanceLab.Core.Tests.csproj`: пройдено 298, не пройдено 0 (было 296: +2 новых теста).
- `dotnet build C:/work/dancelab-wt/t109cc/DanceLab.sln -v q -nologo -p:NuitrackNet=…`: Предупреждений: 0, Ошибок: 0.
- `dotnet test C:/work/dancelab-wt/t109cc/DanceLab.sln -p:NuitrackNet=…`: Core 298, View 87, Capture 45, Voice 6 пройдено и 1 пропуск (VoiceTests.Fixtures_RecognizedAsTheirPhrases по фикстурам — был и раньше, отмечен ещё в отчёте критика), всего не пройдено 0.
- Остатков `Dwell` и `.Normal` в src и tests нет (grep пуст). В `tools/` `Dwell` не использовался и до правки (TutorialOrder Point, Nod, Shake), поэтому значение удалено без оговорки из брифа.

20:50 — задача выполнена.
