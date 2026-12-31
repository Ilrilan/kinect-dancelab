# T112z-e3-a-b: довесок по ревью T112z-e3-a

Исполнитель: implementer. Копия: C:/work/dancelab-wt/t112ze3a (HEAD 9727dfab).
Бриф: .pm/briefs/t112ze3ab.md. Ревью: knowledge/status/reports/review-t112ze3a.md.

## Прогресс

- [старт] Прочитаны бриф и отчёт ревью; 8 пунктов к исправлению.
- [факты] Пункт 7: строка состояния — statusHint (PreGameChrome.cs:354-355: NoWrap + CharacterEllipsis, «одна строка, обрезка многоточием»), строка рамки 0,033 H (PreGameChrome.cs:341, BandFrame.cs:192: шрифт 0,023 H) — в строку помещается одна строка текста, две (~48 px при 780 против 25,7 px строки) не помещаются. Сообщения на «Истории»: HistoryScreen.cs:97 «Попыток N [· страница P из T]»; на «Что потренировать»: NextUpScreen.cs:139 «Пока нечего посоветовать…» / :141 совет модели. По правилу брифа ветку :42-46 (две строки) убираю.
- [правки] Пункт 6: пауза — PreGameChrome.Menu.MenuHintText => WithVoice(GestureHintPause, true); шаг места — WithVoice(ArmOnly) в StatusTexts. Пункт 1: PanelHeading удаляется, проверки заголовка — в LoginDuoStepTests через UpdateDuoLoginPanel. Пункты 2, 3, 4, 5 — по плану.
- [готово] Все 8 пунктов внесены: DuoLoginText.cs (убран PanelHeading), LoginDuoStepTests.cs (+тест итогового заголовка, 190 код-строк), DuoLoginTextTests.cs (тест PanelHeading убран), GestureHints.cs (устаревший summary убран), SettingsSwitchesScreenTests.Hints.cs (литералы полосы/итогов + тест паузы/меню), LoginBlockUpdaterTests.cs (+2 теста веток заметки, 90), StatusTexts.cs (summary по факту, голос на шаге места, ветка двух строк убрана, 30), PreGameChrome.Menu.cs (MenuHintText с голосом), PreGameTextsT112ze3Tests.cs (строка одной строкой + голос шага места). Grep по PanelHeading/CaptionAndHintOnTwoLines чист. Прогон copy_test.sh запущен.
- [прогон 1] Failed 3, Passed 2599 (Total 2602): три старых ожидания против изменённых текстов — StatusTextsTests.Resolve_BandHintAndPassThrough (ArmOnly на шаге места без голоса), LayoutBandTests.PauseMenu (MenuHintText == GestureHintPause), LayoutBandSceneTests.SceneSetup (литерал «Рука: наведите на кнопку» на шаге места). Ожидания приведены к новым финальным текстам (литералы, не ослабление). Прогон 2 запущен.
- [итог] Прогон 2: Passed 2602 из 2602, Failed 0 (требовалось не меньше 2598). Коммит 32f2d756 в копии (12 файлов, +137/−50), push не делался. Пункт 7: ветка двух строк убрана по правилу брифа (сообщения: «Истории» — HistoryScreen.cs:97 «Попыток N [· страница P из T]»; «Что потренировать» — NextUpScreen.cs:139/:141 «Пока нечего посоветовать…» / совет модели + примечание; подсказка 89 символов; строка рамки 0,033 H при шрифте 0,023 H, NoWrap — одна строка, две не помещаются). Пункт 8 закрыт удалением ветки. Задача завершена.

