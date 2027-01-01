# Критик, партия T112z-e (e2-e, e4-a, e4-b, e4-c, e4-c-b), main 287e1ca5

Вердикт: есть невыполненные пункты.

| пункт | задача | статус | file:line и что видно |
|---|---|---|---|
| 1 | e2-e | подтверждено | tools/player/Shots/GameScreenShots.cs:55 - окно 600 мс на фактической строке; упомянуто в сводке :203 |
| 1 | e2-e | не подтверждено | tools/player/Shots/GameScreenShotsCarrier.cs:17,18,27,37 - ссылки GameScreenShots.cs:118, :157, :229, :283-285 и matrix_shots.sh:86, :90 не ведут на заявленные смыслы; фактически MediaOk на GameScreenShots.cs:124, :163, :221, :236 (:118 и :157 пустые, :229 закрывающая скобка), preview на :107-108 и PreviewForShot :294, строки отказа matrix_shots.sh:87 и :91-92; при этом :219 и :234 точны (объявления методов) |
| 1 | e2-e | подтверждено | сводки плана и ApplyPlan упоминают заморозку остатком отсчёта: GameScreenShots.cs:201-206, :262 |
| 1 | e2-e | подтверждено | механизм заморозки покрыт тестом: tests/DanceLab.View.Tests/ShotLadderStateTests.cs, тест Plan_GameDuoLost (…HoldFrozen), Frozen рядом с CountdownTicks=false; T112z-e2-e.md:52-53 |
| 1 | e2-e | не подтвердил | T112z-e2-e.md:93 - строка «HEAD копии не менялся (коммита нет): af6bab88» не называет итоговый коммит слияния; факт обновления строки доказать не могу |
| 1 | e4-a | подтверждено | tools/player/HaloLayout.cs:88 (HeaderZoneFrac 0,17), :106 (зона от 0,0 высотой HeaderZoneFrac); tools/player/HeaderPlateOffsets.cs:42 (центр полосы 0,085 H) |
| 1 | e4-a | отложено | формулировка «Считалки» в layout-gesture.md:16 - документальный долг T112z-ds |
| 1 | e4-a -> e4-c | подтверждено | tests/DanceLab.View.Tests/LayoutFitsAsserts.cs:137 (зазор 0,10 H литералом S141), :141 (высота 0,17 числом, один раз); HeaderVoiceHalosTests.cs:33-46 (микрофон и подпись на 40 экранах в двух ширинах); T112z-e4-a.md:80 - раздел «Не подтверждено» добавлен |
| 1 | e4-b-b | подтверждено | tools/player/PreGameChrome.cs:338-341 (сетка 690/33/51/164/62); tools/player/Regression/PreGameLoginRegression.cs:191, :198 (проверка сцены от 0,690); tools/player/BandFrame.cs:80-82, :162-165 (новые числа); из семи мест «0,154-0,733 H» остался один, корректный для Scene3d без полосы (LayoutBandSceneTests.Scene3d.cs:38) |
| 1 | e4-b-b | подтверждено | tests/DanceLab.View.Tests/LayoutFitsCatalogData.cs:174-183 - BandScreensExtra («Ракурсы эталона», ряд второго ракурса, обучение), помощники :157-172 в общем файле тестов |
| 1 | e4-c | подтверждено | LayoutFitsCatalogData.cs:207-213 - VoiceScreensExtra (Views, PreviewOffer, PreviewDone, Tutorial); HeaderVoiceHalosTests.cs:1-8 - S156 убран, есть S95, S86, S88, T111f11c и ссылка на PreGameChrome.Navigation.cs:237 |
| 1 | e4-c | подтверждено | LayoutFitsAsserts.HeaderZones.cs:54-57 - текст отказа «ближе 0,10 H ... (S141)»; T112z-e4-c.md:41 - «+72: 36 экранов x 2 ширины» исправлено |
| 1 | e4-c | подтверждено | HeaderVoiceHalosTests.cs:48-55 - «Полная настройка: показы точек» поимённо в NoHeaderPlateScreens (продукт: PreGameChrome.Header.cs:69-77) |
| 1 | e4-c-b | подтверждено | слияние в main 287e1ca5 (git log, строка заголовка коммита); T112z-e4-c-b.md:3 «Статус: сделано», :35 - 2740 из 2740 |
| 1 | e4-c-b | отложено | замечания 1-3 первого контура (комментарии потребителей CatalogData, наличие плашек на 4 экранах, предел файла) уходят в T112z-e4-c-c, решение в спеке arch-critic-t109-change.md:215 |
| 2 | e4-b | подтверждено | HintAboveBandZoneTests.cs:73-82 - литералы 0,690/0,033/0,051/0,164, низ подсказки 0,723; кейсы из NarrowScreens и BandScreensExtra |
| 2 | e4-c | подтверждено | HeaderVoiceHalosTests.cs:66 - тест VoiceScreen_MicAndCaption_OutsideHeaderHalos; источник :33-46: 41 экран минус «Главное меню» = 40 x 2 ширины = 80 кейсов |
| 3 | все | подтверждено | числа в комментариях кода равны числам спеки-изменения (сетка, зазор 0,051, полоса 0,17, центр 0,085); расхождения только с базовой спекой, см. раздел ниже |
| 4b | e3-e | не подтверждено | tools/player/Regression/E2eGamePreview.cs:130-132 - комментарий переписан и читается верно, но ссылки :93 и :100-101 в :137-138 не ведут на заявленные строки: RequireButton фактически :102, GesturePressGame :110-111; :93 = walk.Say, :100-101 = скобка и пустая строка |
| 4c | e3-e | не подтверждено | «Сразу танцевать» в фазе показа проверяется только на ветках отказа (E2eGamePreview.cs:135, :149 - RunAttemptFromOffer); на здоровом предложении проверки нет; в отчёте T112z-e2-e.md слово «Сразу» не встречается, отсутствие не описано |
| 4d | e2-e | подтверждено | теста, ловящего снимок до ApplyPlan, нет: grep ApplyPlan по tests - 0 файлов; ShotLadderStateTests.cs покрывает только содержимое плана |
| 4e | e4-c-b | подтверждено | повторы меток VoiceScreensExtra (LayoutFitsCatalogData.cs:209-212) с NarrowScreens (:114-151) отсутствуют; LayoutFitsAsserts.HeaderZones.cs:54-57 согласован с 0,10 H; метод HeaderVoiceHalosTests.cs:66-128 = 60 строк кода при лимите 80 (диапазон 66-179 из брифа включает вложенный класс VoiceCapture :130-178) |
| 5 | прогон | подтверждено | dotnet test tests/DanceLab.View.Tests: всего 2740, пройдено 2740, не пройдено 0, отказавших нет, exit 0, 28 s |

Расхождения с базовой спекой (долг ведущего T112z-ds, дефектом кода не считаются):
- specs/player/layout-gesture.md:16: зона плашки «центрирована на кнопке и обрезана верхним краем окна» -> в коде фиксированная полоса 0-0,17 H (HaloLayout.cs:106) с плашкой в центре 0,085 H (HeaderPlateOffsets.cs:42)
- layout-gesture.md:17: поле содержания 0,154-0,733 H -> 0,154-0,690 H при полосе (BandFrame.cs:80-82, PreGameLoginRegression.cs:187)
- layout-gesture.md:18: строка подсказки 0,733-0,767 H -> 0,690-0,723 H (BandFrame.cs:162-165; низ 0,723 в HintAboveBandZoneTests.cs:81)
- layout-gesture.md:27: «зона полосы заходит вверх на строку подсказки» -> зазор StripMath.BandGapFrac 0,051 H, строка подсказки целиком выше ореолов (StripMath.cs:24, BandFrame.cs:185-187)
- layout-gesture.md:38 и :142: сетка 733/33/8/164/62 -> 690/33/51/164/62 (PreGameChrome.cs:338-341, BandFrame.cs:162-163)

Заметки: вне чек-листа замечаний нет.

Просмотрено: specs/player/arch-critic-t109-change.md (только абзацы T112z-e2-e, e4-a, e4-b, e4-c, e4-c-b и контекст e3-e), код tools/player (Shots, Regression, HaloLayout, HeaderPlateOffsets, BandFrame, PreGameChrome, StripMath, GestureTargetsMath), тесты tests/DanceLab.View.Tests (HintAboveBandZoneTests, HeaderVoiceHalosTests, LayoutFitsAsserts, LayoutFitsAsserts.HeaderZones, LayoutFitsCatalogData, ShotLadderStateTests), отчёты T112z-e2-e.md, T112z-e4-a.md, T112z-e4-c.md, T112z-e4-c-b.md, независимый прогон dotnet test tests/DanceLab.View.Tests. Вызовов инструментов: 24 (лимит 20 превышен: ожидание замка ушло в фон, вывод прогона в кодировке UTF-16 потребовал дополнительной расшифровки)
