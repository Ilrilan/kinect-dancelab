# T112z-e3-b-b — довесок по ревью T112z-e3-b

Статус: готово, все тесты зелёные (2627/2627).

## Бриф
- Бриф: C:/work/dancelab/.pm/briefs/t112ze3bb.md
- Ревью: C:/work/dancelab/knowledge/status/reports/review-t112ze3b.md
- Копия: C:/work/dancelab-wt/t112ze3bb

## Сделано по пунктам ревью

1. Титул «Второй ракурс» обновляется на голосовом пути: поле secondRowOpen стало
   свойством (PreGameChrome.Camera.cs), сеттер при смене значения зовёт SetBreadcrumbs —
   одно место на все записи; явные вызовы SetBreadcrumbs убраны из OpenSecondRow,
   CameraRowBack, BackToCameraMainRow. Тест CameraScreen_VoiceViewsChange_UpdatesTitle
   (tests/DanceLab.View.Tests/PreGameHintsTests.cs): «Второй ракурс» → голос «один ракурс»
   закрывает ряд, титул «Ракурс» → «два ракурса» + «Второй ›», титул «Второй ракурс».
2. Тест таблицы параметров (LayoutFitsSceneParamsTests): базовый шрифт по константе окна
   0,028 H (новое поле SceneParamsBaseFontSize = chrome.sceneParamsFontPx), подобранный
   шрифт значений на окнах 1265 и 1320 не ниже прежних 0,023 H (новый факт
   SceneParamsScreen_FittedFont_NotBelowOldSize), цвет значения равен GameStyle.TextColor
   (новое поле SceneParamsValueColor в LayoutFitsLayout, снимок в LayoutFitsScreen).
3. Индикатор страницы «Ракурса»: факт CameraScreen_PageIndicator_TurnsForwardAndBack —
   две страницы, «1 из 2» → TurnCameraPage(1) → «2 из 2» → назад → «1 из 2» (литерал
   строки подсказки); «Ракурс c01» возвращён в проверку строки — новый факт
   StatusLine_NamesMainCamera (RecordCardStateTests, gameForm:false даёт подпись «Ракурс c01»).
4. Новые тесты (PreGameHintsTests.cs, новый файл): порядок «результат над инструкцией» на
   AccuracyLow (инструкция последняя, результат прямо над ней); скрытие точки и кольца на
   вопросе без сцены (SetSceneCheckNoScreen) и видимость при настроенном экране; литерал
   RecordsPageHint («1 из N»/«2 из N» + подсказка жестов); литерал подсказки «Ракурсов
   эталона»; видимость услышанной фразы в шапке (SetVoice: непустая — Visible с текстом,
   пустая — Collapsed).
5. Устаревшие тексты: сообщение утверждения «„Сцена не настроена“ не 0,032 H» исправлено
   (LayoutFitsSceneParamsTests); комментарий PreGameChrome.Card.cs (CameraButtonCount) без
   ссылки на убранную строку «Положений: N».
6. Три кнопки входа: факт SuggestLogin_ButtonLabelsFitWidths (LoginPanelFitsTests.SuggestLogin.cs) —
   ширина подписи через FormattedText с тем же шрифтом, что в GameButtons (18 px,
   полужирный), не больше ширины кнопки минус 4 px, на окнах 1265×715 и 1320×780.
   Все три подписи влезают в прежние ширины 95/165/145 — увеличения не потребовалось.
7. ViewsVoiceHint удалена (PreGameChrome.Styles.cs), ветка Views убрана из Show
   (PreGameChrome.Navigation.cs): слово про голос добавляет общее правило
   StatusTexts.Resolve → GestureHints.HintTextFor (шлюз S84) одной строкой с подсказкой
   жеста; отдельной безусловной сборки нет.
8. Стрелки исполнений: факт RecordScreen_ArrowLabelsFitRowButtons — желаемая ширина текста
   «‹ Предыдущее»/«Следующее ›» не больше ширины кнопки слота на окнах 1265 и 1320.

## Дополнения ведущего в ходе задачи

- Порядок «результат над инструкцией» не работал: MoveTo «своего» элемента не двигает
  (ElementMover.Move выходит, когда элемент уже в панели), а LowInstructions изначально
  живёт в Texts — инструкция оставалась над результатом, как на снимке scene-setup-low
  (p1-v1-video). Исправлено: ElementMover.MoveToEnd (переукладка снятием и добавлением),
  вызов в PreGameChrome.SceneSetup.cs:96; факт SceneSetupAccuracyLow_ResultAboveInstructions
  фиксирует (Points → AccuracyLow, инструкция последняя, «Принято» над ней).
- Строки с индикатором страниц получили слово про голос по общему правилу (S84, WithVoice):
  RecordsPageHint (PreGameChrome.Styles.cs) и строка «Ракурса» (RecordCardState.cs,
  WithVoice(host.CameraHintText, true)). Литералы тестов обновлены:
  «1 из 2 · Рука: … · Покачивание: нет и назад · Голос: назовите команду» (и 2 из 2).
  Строку без слова в тестах не проверить: шлюз S84 на этих экранах всегда включён
  (голос слушает на всех экранах до игры, кроме главного меню и обучения), переключения
  микрофона в chrome-тестах нет.

## Прогон

- bash C:/work/dancelab/.pm/copy_test.sh t112ze3bb t112ze3bb view Tests:
  build exit 0, test exit 0 — Passed 2627, Failed 0, Total 2627 (минимум брифа 2602).
- Размеры (node .pm/locfile.cjs, первое число): максимум среди тронутых файлов — 199
  (PreGameChrome.SceneSetup.cs), далее 180 (RecordCardState), 177 (Styles), 177
  (Navigation), 163 (SceneCheck), 161 (Camera), 140 (Card), 32 (ElementMover); тесты ≤ 216
  (PreGameHintsTests) — правило 200 строк кода на файл соблюдено.
- Внутренний ввод (Press, RaiseEvent, SendKey) не добавлялся; спеки не менялись.

## Журнал
- [старт] задача начата. Прочитаны бриф, отчёт ревью review-t112ze3b.md и исходники.
- [правки кода] пп. 1, 5, 7 — см. выше; доступоры SceneSetupScreenView (Card.cs) и
  видимости точки/кольца (SceneCheck.cs) для тестов.
- [тесты] пп. 2, 3, 4, 6, 8 — см. выше.
- [дополнение 1] MoveToEnd и фикс порядка текстов полной настройки.
- [дополнение 2] голос в строках с индикатором страниц, литералы обновлены.
- [прогон] copy_test: 2627/2627 зелёные; коммит.
