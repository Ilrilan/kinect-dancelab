# T112z-e3-c-b: довесок по первому контуру T112z-e3-c

сделано

## Ход работы
- Прочитаны бриф, отчёт первого контура, файлы: GestureHints, VoiceGate, StatusTexts, NextUpScreen, ProfileScreens, ProfilesLibrary, PreGameChrome.Navigation/Profiles, тесты PreGameTextsT112ze3, NextUpExplainFits, LayoutFitsHistory, NextUpScreenTests.
- Пункт 1: GestureHints.GestureHintShakeOnly — обе ветки со словом про голос (S84); тест MeasuresHint_ShakeOnly заменён (обе ветки), комментарии StatusTexts уточнены.
- Пункт 2: новый факт SetHistory_OnOpenScreen_UpdatesHeadingAndIndicator (LayoutFitsHistoryTests): показ «Истории», затем SetHistory 3 → 22 попытки, заголовок «История: попыток 22» и индикатор листания.
- Пункт 3: тест ExplainFits_AdviceSavedBeforeShow_Window1320: SetAdvice + SetRecommendations до Show, затем Show — пояснение над рядом, целиком. Путь RebuildNextUp проверен: текст ставит updateStatus в Rebuild (UpdateNextUpStatusLine → UpdateStatusLine), правки кода не потребовалось.
- Пункт 4: PlaceExplanation — MaxHeight = 0,295H − 0,165H (свободное место до ряда), TextTrimming.CharacterEllipsis; тесты ExplainTrims_LongAdvice_Window1320/1265 (совет ~400 знаков): блок в пределах, текст обрезан, ряд не перекрыт; прежние факты ExplainFits адаптированы (проверка «целиком» — по высоте полного текста, не по свойству trimming).
- Пункт 5: комментарии ProfilesLibrary «Пояснение под вариантами» → «Пояснение над рядом карточек» (оба места, строки 99 и 210).
- Пункт 6: отчёт T112z-e3-c.md — статус «сделано», один раздел «Ход работы», строка про ProfilesLibrary.HistoryCount убрана.

## Итог
- Прогон: bash C:/work/dancelab/.pm/copy_test.sh t112ze3cb t112ze3cb view Tests — 2623 из 2623 (было 2619, +4 факта), error lines in build: 0, build exit 0.
- Коммит: f24da862 в копии, git status чист. Пересъёмка history, history-page2, next-up, measures — за ведущим в основной папке.
