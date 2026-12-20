# T111f5d1 — PreGameChrome по группам экранов (чистый перенос)

## Ход работы

- 00:00 — старт; создан отчёт.
- 00:01 — исходник: `tools/player_trial/PreGameChrome.cs`, 8282 строки; класс `PreGameChrome` объявлен в строке 59, тело 60-8051; после класса на уровне namespace идут отдельные классы `CameraRowsBuilder` (8053-8254) и `PlayArea` (8256-8281) — их не трогаю.
- 00:15 — скрипт-сканер (Node, во временной папке) разобрал класс на 655 членов: 260 полей, 218 методов, 117 свойств с телами, 3 автосвойства (`CurrentScreen`, `ProfileReturnScreen`, `HeadAnswer`), 51 событие, 1 конструктор, 5 вложенных типов (`BandItem`, `SceneSetupStep`, `DuoSlotButtons`, `RecordCard`, `RootGrid`). Диапазоны без перекрытий.
- Решения по правилам задачи: события (field-like) и автосвойства не переносятся (в списке переносимого только «методы, свойства с телами, вложенные типы без полей-инициализаторов»); `RecordCard` остаётся (вложенный класс с инициализаторами полей); `BandItem` и `RootGrid` остаются (общие для многих групп); `SceneSetupStep` → Scene, `DuoSlotButtons` → Login.
- 00:22 — разбиение выполнено скриптом (чистый перенос, текст членов слово в слово, порядок сохранён; поля/события/автосвойства/конструктор остались в `PreGameChrome.cs` в исходном порядке). Первый прогон дал `Scene.cs` 1243 строки (лимит 1200) — сцена разделена на подгруппы: `Scene` (остаток: SetScene, 3D, enum), `SceneParams`, `SceneSetup`, `SceneCheck`. Исходник перед перезапуском восстановлен из бэкапа, черновые файлы удалены.
- 00:24 — итог: 14 новых файлов, перенесено 297 членов; `PreGameChrome.cs` теперь 2943 строки (было 8282).
- 00:25 — проверка переноса: 7274 непустых строки исходника; не найдена ровно 1 строка — `internal sealed class PreGameChrome`, она заменена на `internal sealed partial class PreGameChrome` (единственное разрешённое изменение). Прочие расхождения — только служебные копии в новых файлах (usings ×14, обвязка namespace/класса, шапки-комментарии) — это ожидаемые добавления, не потери.
- 00:25 — проверка полей: все 260 полей класса найдены в `PreGameChrome.cs`, относительный порядок совпадает с исходным (последовательный поиск блоков от начала файла).


## Итог

### Что сделано

Класс `PreGameChrome` (было 8282 строки) разбит на partial-части по группам экранов.
Код перенесён скриптом из временной папки (в проект не добавлен) слово в слово: методы,
свойства с телами и вложенные типы без полей-инициализаторов; ничего не переименовано,
не переупорядочено и не переписано. Перенесено 297 членов, осталось 358
(поля, события, автосвойства, конструктор, общие помощники). Объявление класса стало
`internal sealed partial class PreGameChrome` — единственное изменение существующей строки.
Отдельные классы уровня namespace в том же файле (`CameraRowsBuilder`, `PlayArea`) не тронуты.

Решения по границам правил задачи:
- field-like события (51) не переносились: в закрытом списке переносимого — «методы,
  свойства с телами и вложенные типы без полей-инициализаторов»;
- автосвойства с инициализаторами `CurrentScreen`, `ProfileReturnScreen`, `HeadAnswer` остались
  в `PreGameChrome.cs` (правило «автосвойства с инициализаторами не переносятся» сильнее
  упоминания `ProfileReturnScreen` в группе Profiles);
- вложенный `RecordCard` остался (содержит инициализаторы полей); `BandItem` и `RootGrid`
  остались как общие для многих групп; `SceneSetupStep` → Scene, `DuoSlotButtons` → Login;
- первая попытка дала `PreGameChrome.Scene.cs` 1243 строки (лимит 1200) — сцена разделена
  на подгруппы `Scene` (SetScene, 3D, enum), `SceneParams`, `SceneSetup`, `SceneCheck`
  (имена из кратких имён задачи; состав — по именам членов). После деления максимальный
  новый файл — Profiles, 1026 строк.

### Инвентаризация членов (таблица «член, строки, группа»)

Строки — в исходном `PreGameChrome.cs` (8282 строки). Переносимые группы указаны конечным файлом.

| Строки (исходник) | Вид | Член | Группа |
| --- | --- | --- | --- |
| 64-100 | вложенный тип | BandItem | остаётся в PreGameChrome.cs |
| 106-106 | поле | root | остаётся в PreGameChrome.cs |
| 110-110 | поле | contentPanel | остаётся в PreGameChrome.cs |
| 114-114 | поле | bandPanel | остаётся в PreGameChrome.cs |
| 119-119 | поле | pageIndicator | остаётся в PreGameChrome.cs |
| 123-123 | поле | bandButtons | остаётся в PreGameChrome.cs |
| 126-126 | поле | bandTitles | остаётся в PreGameChrome.cs |
| 130-130 | поле | bandItems | остаётся в PreGameChrome.cs |
| 133-133 | поле | bandPaged | остаётся в PreGameChrome.cs |
| 138-138 | поле | bandFrame | остаётся в PreGameChrome.cs |
| 144-144 | поле | GestureHintBand | остаётся в PreGameChrome.cs |
| 145-145 | поле | GestureHintPause | остаётся в PreGameChrome.cs |
| 150-150 | поле | GestureHintArmOnly | остаётся в PreGameChrome.cs |
| 155-155 | поле | GestureHintFinal | остаётся в PreGameChrome.cs |
| 160-160 | поле | GestureHintMenu | остаётся в PreGameChrome.cs |
| 164-164 | поле | header | остаётся в PreGameChrome.cs |
| 167-167 | поле | statusHint, 15 | остаётся в PreGameChrome.cs |
| 172-172 | поле | sceneCheckScreen | остаётся в PreGameChrome.cs |
| 175-175 | поле | sceneCheckCounter | остаётся в PreGameChrome.cs |
| 178-178 | поле | sceneCheckResult | остаётся в PreGameChrome.cs |
| 182-182 | поле | sceneCheckHint | остаётся в PreGameChrome.cs |
| 186-186 | поле | sceneCheckView | остаётся в PreGameChrome.cs |
| 190-190 | поле | sceneCheckFrame | остаётся в PreGameChrome.cs |
| 194-194 | поле | sceneCheckViewHost | остаётся в PreGameChrome.cs |
| 197-197 | поле | sceneCheckPoint | остаётся в PreGameChrome.cs |
| 201-201 | поле | sceneCheckPointU | остаётся в PreGameChrome.cs |
| 203-203 | поле | sceneCheckPointV | остаётся в PreGameChrome.cs |
| 206-206 | поле | sceneCheckLaterButton | остаётся в PreGameChrome.cs |
| 210-210 | поле | sceneCheckSetupButton | остаётся в PreGameChrome.cs |
| 214-214 | поле | sceneCheckNoScreen | остаётся в PreGameChrome.cs |
| 219-219 | поле | sceneCheckOverTolerance | остаётся в PreGameChrome.cs |
| 224-230 | поле | sceneCheckRingTrack | остаётся в PreGameChrome.cs |
| 234-238 | поле | sceneCheckRing | остаётся в PreGameChrome.cs |
| 241-241 | поле | sceneCheckRingProgress | остаётся в PreGameChrome.cs |
| 245-245 | поле | sceneParamsTable | остаётся в PreGameChrome.cs |
| 248-248 | поле | sceneData | остаётся в PreGameChrome.cs |
| 254-254 | поле | DiagonalSteps | остаётся в PreGameChrome.cs |
| 257-257 | поле | diagonalButtons | остаётся в PreGameChrome.cs |
| 260-260 | поле | diagonalButtonTitles | остаётся в PreGameChrome.cs |
| 263-263 | поле | selectedDiagonalButtonTitle | остаётся в PreGameChrome.cs |
| 266-266 | поле | selectedDiagonal | остаётся в PreGameChrome.cs |
| 269-269 | поле | sceneParamsSaveButton | остаётся в PreGameChrome.cs |
| 272-272 | поле | sceneSetupDoneButton | остаётся в PreGameChrome.cs |
| 276-276 | поле | holdSec | остаётся в PreGameChrome.cs |
| 280-280 | поле | settingsMinusButton | остаётся в PreGameChrome.cs |
| 281-281 | поле | settingsPlusButton | остаётся в PreGameChrome.cs |
| 284-284 | поле | settingsHoldValueText | остаётся в PreGameChrome.cs |
| 288-288 | поле | sceneParamsText | остаётся в PreGameChrome.cs |
| 292-319 | вложенный тип | SceneSetupStep | → PreGameChrome.Scene.cs |
| 323-323 | поле | sceneSetupScreen | остаётся в PreGameChrome.cs |
| 327-327 | поле | sceneSetupView | остаётся в PreGameChrome.cs |
| 331-331 | поле | sceneSetupFrame | остаётся в PreGameChrome.cs |
| 335-335 | поле | sceneSetupTexts | остаётся в PreGameChrome.cs |
| 340-340 | поле | sceneSetupPair | остаётся в PreGameChrome.cs |
| 345-349 | поле | sceneSetupPointsLayer | остаётся в PreGameChrome.cs |
| 353-353 | поле | sceneSetupDots | остаётся в PreGameChrome.cs |
| 357-363 | поле | sceneSetupRingTrack | остаётся в PreGameChrome.cs |
| 367-371 | поле | sceneSetupRing | остаётся в PreGameChrome.cs |
| 376-379 | поле | SceneSetupTargetFractions | остаётся в PreGameChrome.cs |
| 382-382 | поле | sceneSetupPointIndex | остаётся в PreGameChrome.cs |
| 386-386 | поле | sceneSetupPointU | остаётся в PreGameChrome.cs |
| 388-388 | поле | sceneSetupPointV | остаётся в PreGameChrome.cs |
| 392-392 | поле | sceneSetupHint, 15 | остаётся в PreGameChrome.cs |
| 396-396 | поле | sceneSetupCounter, 15 | остаётся в PreGameChrome.cs |
| 400-400 | поле | sceneSetupPassLine, 15 | остаётся в PreGameChrome.cs |
| 405-405 | поле | sceneSetupResult, 16 | остаётся в PreGameChrome.cs |
| 410-410 | поле | sceneSetupPointLine, 15 | остаётся в PreGameChrome.cs |
| 412-412 | поле | sceneSetupPointLineText | остаётся в PreGameChrome.cs |
| 418-422 | поле | sceneSetupTopStrip | остаётся в PreGameChrome.cs |
| 425-425 | поле | sceneSetupRingProgress | остаётся в PreGameChrome.cs |
| 429-429 | поле | sceneSetupAreaWidth | остаётся в PreGameChrome.cs |
| 431-431 | поле | sceneSetupAreaHeight | остаётся в PreGameChrome.cs |
| 434-434 | поле | sceneSetupStep | остаётся в PreGameChrome.cs |
| 438-438 | поле | selectedSetupDiagonal | остаётся в PreGameChrome.cs |
| 441-441 | поле | sceneSetupHintText | остаётся в PreGameChrome.cs |
| 443-443 | поле | sceneSetupCounterText | остаётся в PreGameChrome.cs |
| 445-445 | поле | sceneSetupPassLineText | остаётся в PreGameChrome.cs |
| 447-447 | поле | sceneSetupResultText | остаётся в PreGameChrome.cs |
| 452-452 | поле | sceneSetupPlacePanel | остаётся в PreGameChrome.cs |
| 456-457 | поле | sceneSetupPlaceTitle, 15 | остаётся в PreGameChrome.cs |
| 461-462 | поле | sceneSetupPlaceRemaining, 16 | остаётся в PreGameChrome.cs |
| 465-465 | поле | sceneSetupPlaceTitleText | остаётся в PreGameChrome.cs |
| 467-467 | поле | sceneSetupPlaceRemainingText | остаётся в PreGameChrome.cs |
| 472-472 | поле | sceneSetupLowInstructions | остаётся в PreGameChrome.cs |
| 477-482 | поле | sceneSetupLowInstructionLines | остаётся в PreGameChrome.cs |
| 486-486 | поле | scene3dScreen | остаётся в PreGameChrome.cs |
| 490-490 | поле | scene3dCanvas | остаётся в PreGameChrome.cs |
| 493-493 | поле | scene3dCaption, 20 | остаётся в PreGameChrome.cs |
| 497-497 | поле | sceneCheckHintPx | остаётся в PreGameChrome.cs |
| 500-500 | поле | sceneCheckInfoPx | остаётся в PreGameChrome.cs |
| 503-503 | поле | sceneParamsFontPx | остаётся в PreGameChrome.cs |
| 506-506 | поле | sceneParamsEmptyPx | остаётся в PreGameChrome.cs |
| 510-510 | поле | sceneParamsEmptyText | остаётся в PreGameChrome.cs |
| 514-514 | поле | stubTitle | остаётся в PreGameChrome.cs |
| 517-517 | поле | backButton | остаётся в PreGameChrome.cs |
| 524-524 | поле | loginScreen | остаётся в PreGameChrome.cs |
| 528-528 | поле | measuresScreen | остаётся в PreGameChrome.cs |
| 531-538 | поле | breadcrumbs | остаётся в PreGameChrome.cs |
| 541-541 | поле | profileButton | остаётся в PreGameChrome.cs |
| 545-545 | поле | headerRightPanel | остаётся в PreGameChrome.cs |
| 549-549 | поле | headerGearButton | остаётся в PreGameChrome.cs |
| 552-552 | поле | records | остаётся в PreGameChrome.cs |
| 555-555 | поле | genreCode | остаётся в PreGameChrome.cs |
| 559-559 | поле | classAdvanced | остаётся в PreGameChrome.cs |
| 563-563 | поле | classFull | остаётся в PreGameChrome.cs |
| 566-566 | поле | CardsPerPage | остаётся в PreGameChrome.cs |
| 571-577 | поле | RecordSpeedSteps | остаётся в PreGameChrome.cs |
| 581-581 | поле | StylesPerPage | остаётся в PreGameChrome.cs |
| 584-584 | поле | stylesPage | остаётся в PreGameChrome.cs |
| 588-588 | поле | recordsPage | остаётся в PreGameChrome.cs |
| 591-591 | поле | cardTitles | остаётся в PreGameChrome.cs |
| 594-594 | поле | stylesPrevButton | остаётся в PreGameChrome.cs |
| 597-597 | поле | stylesNextButton | остаётся в PreGameChrome.cs |
| 600-600 | поле | styleButtonTitles | остаётся в PreGameChrome.cs |
| 603-603 | поле | selectedStyleButtonTitle | остаётся в PreGameChrome.cs |
| 606-606 | автосвойство | CurrentScreen | остаётся в PreGameChrome.cs |
| 609-609 | свойство (тело) | CurrentGenre | → PreGameChrome.Styles.cs |
| 612-617 | метод | ViewCameraNumber | → PreGameChrome.Card.cs |
| 620-620 | автосвойство | ProfileReturnScreen | остаётся в PreGameChrome.cs |
| 623-623 | поле | currentRecord | остаётся в PreGameChrome.cs |
| 626-626 | поле | takes | остаётся в PreGameChrome.cs |
| 629-629 | поле | takeCurrent | остаётся в PreGameChrome.cs |
| 632-632 | поле | shownSpeed | остаётся в PreGameChrome.cs |
| 635-635 | поле | profileState | остаётся в PreGameChrome.cs |
| 638-638 | поле | selectedProfileId | остаётся в PreGameChrome.cs |
| 641-641 | поле | editingProfileId | остаётся в PreGameChrome.cs |
| 644-644 | поле | deleteProfileId | остаётся в PreGameChrome.cs |
| 647-647 | поле | editorName | остаётся в PreGameChrome.cs |
| 650-650 | поле | editorColorIndex | остаётся в PreGameChrome.cs |
| 653-653 | поле | sensorRunning | остаётся в PreGameChrome.cs |
| 657-657 | поле | editBack | остаётся в PreGameChrome.cs |
| 661-661 | поле | editBackCloses | остаётся в PreGameChrome.cs |
| 665-665 | поле | ProfilesPerPage | остаётся в PreGameChrome.cs |
| 668-668 | поле | profilesPage | остаётся в PreGameChrome.cs |
| 671-671 | поле | historyPage | остаётся в PreGameChrome.cs |
| 674-674 | поле | nextUpPage | остаётся в PreGameChrome.cs |
| 678-678 | поле | ListRowsPerPage | остаётся в PreGameChrome.cs |
| 681-681 | поле | profileCardNames | остаётся в PreGameChrome.cs |
| 684-684 | поле | profileCardButtons | остаётся в PreGameChrome.cs |
| 687-687 | поле | markedProfileCard | остаётся в PreGameChrome.cs |
| 690-690 | поле | profileStatusText | остаётся в PreGameChrome.cs |
| 694-694 | поле | historyRowTexts | остаётся в PreGameChrome.cs |
| 697-697 | поле | historyRowButtons | остаётся в PreGameChrome.cs |
| 700-700 | поле | nextUpRowButtons | остаётся в PreGameChrome.cs |
| 704-704 | поле | history | остаётся в PreGameChrome.cs |
| 708-708 | поле | recommendations | остаётся в PreGameChrome.cs |
| 710-710 | поле | recommendCatalog | остаётся в PreGameChrome.cs |
| 715-715 | поле | adviceMain | остаётся в PreGameChrome.cs |
| 717-717 | поле | adviceNote | остаётся в PreGameChrome.cs |
| 720-720 | поле | recommendRowTexts | остаётся в PreGameChrome.cs |
| 722-722 | поле | profileCancelButton | остаётся в PreGameChrome.cs |
| 725-725 | поле | editorNameField | остаётся в PreGameChrome.cs |
| 728-728 | поле | editorSaveButton | остаётся в PreGameChrome.cs |
| 732-732 | поле | loginLeaderScene | остаётся в PreGameChrome.cs |
| 734-734 | поле | loginUserScene | остаётся в PreGameChrome.cs |
| 737-737 | поле | loginHeading | остаётся в PreGameChrome.cs |
| 740-740 | поле | loginNote | остаётся в PreGameChrome.cs |
| 743-743 | поле | loginDigit | остаётся в PreGameChrome.cs |
| 746-746 | поле | loginDigitCaption | остаётся в PreGameChrome.cs |
| 749-749 | поле | loginProgress | остаётся в PreGameChrome.cs |
| 752-752 | поле | loginButtons | остаётся в PreGameChrome.cs |
| 757-757 | поле | loginButtonsKey | остаётся в PreGameChrome.cs |
| 762-762 | поле | loginDuoSceneFrame | остаётся в PreGameChrome.cs |
| 765-765 | поле | loginLeaderFrame | остаётся в PreGameChrome.cs |
| 767-767 | поле | loginUserFrame | остаётся в PreGameChrome.cs |
| 770-770 | поле | loginLeaderPanel | остаётся в PreGameChrome.cs |
| 772-772 | поле | loginUserPanel | остаётся в PreGameChrome.cs |
| 776-776 | поле | loginLeaderLabel | остаётся в PreGameChrome.cs |
| 778-778 | поле | loginUserLabel | остаётся в PreGameChrome.cs |
| 782-782 | поле | loginState | остаётся в PreGameChrome.cs |
| 786-786 | поле | loginStandText | остаётся в PreGameChrome.cs |
| 790-790 | поле | ritualLeader | остаётся в PreGameChrome.cs |
| 792-792 | поле | loginDuoLeft | остаётся в PreGameChrome.cs |
| 794-794 | поле | loginDuoCenter | остаётся в PreGameChrome.cs |
| 796-796 | поле | loginDuoRight | остаётся в PreGameChrome.cs |
| 798-798 | поле | loginDuoPanel | остаётся в PreGameChrome.cs |
| 800-800 | поле | duoLeftLine, 18 | остаётся в PreGameChrome.cs |
| 802-802 | поле | duoRightLine, 18 | остаётся в PreGameChrome.cs |
| 804-804 | поле | duoLeftBar | остаётся в PreGameChrome.cs |
| 806-806 | поле | duoRightBar | остаётся в PreGameChrome.cs |
| 808-808 | поле | duoPlayButton | остаётся в PreGameChrome.cs |
| 810-810 | поле | duoLeftSoloButton | остаётся в PreGameChrome.cs |
| 812-812 | поле | duoRightSoloButton | остаётся в PreGameChrome.cs |
| 815-815 | поле | duoLeftRow | остаётся в PreGameChrome.cs |
| 817-817 | поле | duoRightRow | остаётся в PreGameChrome.cs |
| 820-820 | поле | duoLeftExtra | остаётся в PreGameChrome.cs |
| 822-822 | поле | duoRightExtra | остаётся в PreGameChrome.cs |
| 826-835 | вложенный тип | DuoSlotButtons | → PreGameChrome.Login.cs |
| 838-838 | поле | duoLoginOn | остаётся в PreGameChrome.cs |
| 840-840 | поле | duoHeading | остаётся в PreGameChrome.cs |
| 842-842 | поле | duoNote | остаётся в PreGameChrome.cs |
| 844-844 | поле | duoLeftLineText | остаётся в PreGameChrome.cs |
| 846-846 | поле | duoRightLineText | остаётся в PreGameChrome.cs |
| 848-848 | поле | duoLeftProgress01 | остаётся в PreGameChrome.cs |
| 850-850 | поле | duoRightProgress01 | остаётся в PreGameChrome.cs |
| 852-852 | поле | duoLeftButtons | остаётся в PreGameChrome.cs |
| 854-854 | поле | duoRightButtons | остаётся в PreGameChrome.cs |
| 857-857 | поле | duoPlayVisible | остаётся в PreGameChrome.cs |
| 860-860 | поле | duoJoinOffer | остаётся в PreGameChrome.cs |
| 865-865 | поле | loginDuoConfirmOffer | остаётся в PreGameChrome.cs |
| 869-869 | поле | duoConfirmButton | остаётся в PreGameChrome.cs |
| 872-872 | поле | duoDeclineButton | остаётся в PreGameChrome.cs |
| 876-876 | поле | loginDuoCreateMode | остаётся в PreGameChrome.cs |
| 881-881 | поле | duoCardOn | остаётся в PreGameChrome.cs |
| 883-883 | поле | playersCountShown | остаётся в PreGameChrome.cs |
| 885-885 | поле | playersOneButton | остаётся в PreGameChrome.cs |
| 887-887 | поле | playersTwoButton | остаётся в PreGameChrome.cs |
| 891-891 | поле | recordSpeedButtons | остаётся в PreGameChrome.cs |
| 893-893 | поле | cameraCardButton | остаётся в PreGameChrome.cs |
| 895-895 | поле | takePrevButton | остаётся в PreGameChrome.cs |
| 897-897 | поле | takeNextButton | остаётся в PreGameChrome.cs |
| 900-900 | поле | cameraButtons | остаётся в PreGameChrome.cs |
| 903-903 | поле | shownViewCount | остаётся в PreGameChrome.cs |
| 906-906 | поле | shownSecondCamera | остаётся в PreGameChrome.cs |
| 911-911 | поле | secondRowOpen | остаётся в PreGameChrome.cs |
| 915-915 | поле | cameraPage | остаётся в PreGameChrome.cs |
| 920-920 | поле | contentRowButtons | остаётся в PreGameChrome.cs |
| 924-924 | поле | contentRowElements | остаётся в PreGameChrome.cs |
| 928-928 | поле | contentRowItems | остаётся в PreGameChrome.cs |
| 931-931 | поле | contentRowLabel | остаётся в PreGameChrome.cs |
| 936-936 | поле | cardsRowElements | остаётся в PreGameChrome.cs |
| 940-940 | поле | cardsRowPaged | остаётся в PreGameChrome.cs |
| 944-944 | поле | recordCard | остаётся в PreGameChrome.cs |
| 948-948 | поле | profileCard | остаётся в PreGameChrome.cs |
| 952-952 | поле | cameraMainButton | остаётся в PreGameChrome.cs |
| 956-956 | поле | cameraViewsButton | остаётся в PreGameChrome.cs |
| 960-960 | поле | cameraPositions | остаётся в PreGameChrome.cs |
| 964-964 | поле | recordStatusText | остаётся в PreGameChrome.cs |
| 968-968 | поле | shownViewCamera | остаётся в PreGameChrome.cs |
| 972-972 | поле | shownViewAvailable | остаётся в PreGameChrome.cs |
| 976-976 | поле | shownViewGameForm | остаётся в PreGameChrome.cs |
| 980-980 | поле | duoHeaderOn | остаётся в PreGameChrome.cs |
| 982-982 | поле | duoHeaderText | остаётся в PreGameChrome.cs |
| 984-984 | поле | profilePlateText | остаётся в PreGameChrome.cs |
| 987-987 | поле | ritualState, 0, 0, null, null | остаётся в PreGameChrome.cs |
| 990-990 | поле | ritualMatch | остаётся в PreGameChrome.cs |
| 993-993 | поле | ritualHint | остаётся в PreGameChrome.cs |
| 996-996 | поле | leaderCount | остаётся в PreGameChrome.cs |
| 999-999 | поле | leaderCaption | остаётся в PreGameChrome.cs |
| 1002-1002 | поле | remeasureMode | остаётся в PreGameChrome.cs |
| 1005-1005 | поле | remeasureName | остаётся в PreGameChrome.cs |
| 1008-1008 | поле | ProfilePalette | остаётся в PreGameChrome.cs |
| 1012-1019 | вложенный тип | RecordCard | остаётся в PreGameChrome.cs |
| 1022-1022 | событие | RecordOpened | остаётся в PreGameChrome.cs |
| 1025-1025 | событие | TakeSelected | остаётся в PreGameChrome.cs |
| 1028-1028 | событие | StartRequested | остаётся в PreGameChrome.cs |
| 1031-1031 | событие | SpeedSelected | остаётся в PreGameChrome.cs |
| 1034-1034 | событие | LibraryRequested | остаётся в PreGameChrome.cs |
| 1037-1037 | событие | PreviewWatchSelected | остаётся в PreGameChrome.cs |
| 1040-1040 | событие | PreviewDanceSelected | остаётся в PreGameChrome.cs |
| 1044-1044 | событие | PreviewDoneDanceSelected | остаётся в PreGameChrome.cs |
| 1047-1047 | событие | PreviewDoneLibrarySelected | остаётся в PreGameChrome.cs |
| 1050-1050 | событие | ProfileOpened | остаётся в PreGameChrome.cs |
| 1053-1053 | событие | ProfileClosed | остаётся в PreGameChrome.cs |
| 1056-1056 | событие | RitualRequested | остаётся в PreGameChrome.cs |
| 1059-1059 | событие | LoginAccepted | остаётся в PreGameChrome.cs |
| 1062-1062 | событие | ProfileCreated | остаётся в PreGameChrome.cs |
| 1065-1065 | событие | ProfileEdited | остаётся в PreGameChrome.cs |
| 1068-1068 | событие | ProfileSelected | остаётся в PreGameChrome.cs |
| 1071-1071 | событие | ProfileDeleted | остаётся в PreGameChrome.cs |
| 1074-1074 | событие | DebugRequested | остаётся в PreGameChrome.cs |
| 1078-1078 | событие | RecommendationOpened | остаётся в PreGameChrome.cs |
| 1082-1082 | событие | RecommendSectionShown | остаётся в PreGameChrome.cs |
| 1086-1086 | событие | ScreenShown | остаётся в PreGameChrome.cs |
| 1089-1089 | событие | DuoPlayRequested | остаётся в PreGameChrome.cs |
| 1092-1092 | событие | DuoSoloRequested | остаётся в PreGameChrome.cs |
| 1096-1096 | событие | DuoSlotAccepted | остаётся в PreGameChrome.cs |
| 1100-1100 | событие | DuoSlotProfile | остаётся в PreGameChrome.cs |
| 1104-1104 | событие | DuoSlotNewProfile | остаётся в PreGameChrome.cs |
| 1108-1108 | событие | DuoJoinRequested | остаётся в PreGameChrome.cs |
| 1112-1112 | событие | DuoConfirmRequested | остаётся в PreGameChrome.cs |
| 1116-1116 | событие | DuoDeclineRequested | остаётся в PreGameChrome.cs |
| 1121-1121 | событие | DuoAnswerRequested | остаётся в PreGameChrome.cs |
| 1124-1124 | событие | PlayersCountSelected | остаётся в PreGameChrome.cs |
| 1128-1128 | событие | ViewCameraSelected | остаётся в PreGameChrome.cs |
| 1132-1132 | событие | ViewsCountSelected | остаётся в PreGameChrome.cs |
| 1136-1136 | событие | SecondViewSelected | остаётся в PreGameChrome.cs |
| 1141-1141 | поле | tutorialMentorPanel | остаётся в PreGameChrome.cs |
| 1145-1145 | поле | tutorialStageScale | остаётся в PreGameChrome.cs |
| 1148-1148 | поле | tutorialScene | остаётся в PreGameChrome.cs |
| 1151-1156 | поле | tutorialCursorLayer | остаётся в PreGameChrome.cs |
| 1158-1164 | поле | tutorialCursorRing | остаётся в PreGameChrome.cs |
| 1166-1171 | поле | tutorialCursorLine | остаётся в PreGameChrome.cs |
| 1174-1174 | поле | tutorialStep | остаётся в PreGameChrome.cs |
| 1179-1185 | поле | TutorialOrder | остаётся в PreGameChrome.cs |
| 1187-1187 | поле | tutorialTitle, 28 | остаётся в PreGameChrome.cs |
| 1189-1189 | поле | tutorialCaption, 18 | остаётся в PreGameChrome.cs |
| 1193-1193 | поле | tutorialInfoPanel | остаётся в PreGameChrome.cs |
| 1196-1196 | поле | tutorialDots | остаётся в PreGameChrome.cs |
| 1200-1200 | поле | TutorialColumnGapFrac | остаётся в PreGameChrome.cs |
| 1206-1207 | поле | tutorialHoldText, 20 | остаётся в PreGameChrome.cs |
| 1209-1209 | поле | tutorialSoundButton | остаётся в PreGameChrome.cs |
| 1211-1211 | поле | tutorialSkipButton | остаётся в PreGameChrome.cs |
| 1213-1213 | поле | tutorialPracticeButton | остаётся в PreGameChrome.cs |
| 1216-1216 | поле | voiceButton | остаётся в PreGameChrome.cs |
| 1219-1219 | поле | voiceText, 15 | остаётся в PreGameChrome.cs |
| 1222-1230 | поле | voiceLevelTrack | остаётся в PreGameChrome.cs |
| 1232-1238 | поле | voiceLevelFill | остаётся в PreGameChrome.cs |
| 1240-1245 | поле | voiceBox | остаётся в PreGameChrome.cs |
| 1248-1248 | событие | VoiceToggled | остаётся в PreGameChrome.cs |
| 1251-1251 | событие | TutorialRequested | остаётся в PreGameChrome.cs |
| 1254-1254 | событие | TutorialSkipRequested | остаётся в PreGameChrome.cs |
| 1258-1258 | событие | SceneCheckSkipped | остаётся в PreGameChrome.cs |
| 1262-1262 | событие | SceneParamsRequested | остаётся в PreGameChrome.cs |
| 1266-1266 | событие | SceneParamsSaveRequested | остаётся в PreGameChrome.cs |
| 1270-1270 | событие | SceneSetupRequested | остаётся в PreGameChrome.cs |
| 1274-1274 | событие | Scene3dRequested | остаётся в PreGameChrome.cs |
| 1278-1278 | событие | SettingsRequested | остаётся в PreGameChrome.cs |
| 1282-1282 | событие | SettingsHoldStepRequested | остаётся в PreGameChrome.cs |
| 1286-1286 | событие | SceneSetupNext | остаётся в PreGameChrome.cs |
| 1290-1290 | событие | SceneSetupReady | остаётся в PreGameChrome.cs |
| 1293-1293 | событие | SceneSetupRetry | остаётся в PreGameChrome.cs |
| 1296-1296 | событие | SceneSetupRestart | остаётся в PreGameChrome.cs |
| 1300-1300 | событие | SceneSetupKeep | остаётся в PreGameChrome.cs |
| 1304-1304 | событие | SceneSetupFinishRequested | остаётся в PreGameChrome.cs |
| 1307-1319 | метод | SetScene | → PreGameChrome.Scene.cs |
| 1323-1323 | свойство (тело) | SceneParamsText | → PreGameChrome.SceneParams.cs |
| 1327-1327 | свойство (тело) | DiagonalButtonTitles | → PreGameChrome.SceneParams.cs |
| 1330-1330 | свойство (тело) | SelectedDiagonalButtonTitle | → PreGameChrome.SceneParams.cs |
| 1334-1334 | свойство (тело) | SelectedDiagonalStep | → PreGameChrome.SceneParams.cs |
| 1337-1337 | свойство (тело) | SceneParamsSaveButton | → PreGameChrome.SceneParams.cs |
| 1341-1341 | свойство (тело) | SceneSetupDoneButton | → PreGameChrome.SceneSetup.cs |
| 1345-1345 | свойство (тело) | SettingsHoldValueText | → PreGameChrome.Settings.cs |
| 1349-1349 | свойство (тело) | SettingsMinusButton | → PreGameChrome.Settings.cs |
| 1353-1353 | свойство (тело) | SettingsPlusButton | → PreGameChrome.Settings.cs |
| 1357-1357 | свойство (тело) | MenuSettingsButton | → PreGameChrome.Menu.cs |
| 1360-1360 | свойство (тело) | SceneSetupRoot | → PreGameChrome.SceneSetup.cs |
| 1363-1363 | свойство (тело) | SetupStep | → PreGameChrome.SceneSetup.cs |
| 1367-1367 | свойство (тело) | SelectedSetupDiagonalStep | → PreGameChrome.SceneSetup.cs |
| 1370-1370 | свойство (тело) | SceneSetupHintText | → PreGameChrome.SceneSetup.cs |
| 1373-1373 | свойство (тело) | SceneSetupCounterText | → PreGameChrome.SceneSetup.cs |
| 1376-1376 | свойство (тело) | SceneSetupPassLineText | → PreGameChrome.SceneSetup.cs |
| 1379-1379 | свойство (тело) | SceneSetupResultText | → PreGameChrome.SceneSetup.cs |
| 1383-1383 | свойство (тело) | Scene3dCanvas | → PreGameChrome.Scene.cs |
| 1387-1387 | свойство (тело) | SceneParamsTableVisual | → PreGameChrome.SceneParams.cs |
| 1391-1391 | свойство (тело) | TutorialMentorPanelVisual | → PreGameChrome.Tutorial.cs |
| 1395-1395 | свойство (тело) | TutorialInfoPanelAttached | → PreGameChrome.Tutorial.cs |
| 1399-1399 | свойство (тело) | TutorialInfoPanelVisual | → PreGameChrome.Tutorial.cs |
| 1402-1402 | свойство (тело) | TutorialTitleVisual | → PreGameChrome.Tutorial.cs |
| 1405-1405 | свойство (тело) | TutorialCaptionVisual | → PreGameChrome.Tutorial.cs |
| 1408-1408 | свойство (тело) | TutorialDotVisuals | → PreGameChrome.Tutorial.cs |
| 1411-1411 | свойство (тело) | Scene3dCaptionVisibility | → PreGameChrome.Scene.cs |
| 1415-1424 | метод | MoveTo | → PreGameChrome.Navigation.cs |
| 1430-1477 | метод | SetSceneSetupStep | → PreGameChrome.SceneSetup.cs |
| 1486-1502 | метод | ApplySceneSetupStepVisuals | → PreGameChrome.SceneSetup.cs |
| 1507-1512 | метод | UpdateHeaderTargetTags | → PreGameChrome.Header.cs |
| 1515-1519 | метод | SetSceneSetupHint | → PreGameChrome.SceneSetup.cs |
| 1522-1529 | метод | SetSceneSetupCounter | → PreGameChrome.SceneSetup.cs |
| 1532-1537 | метод | SetSceneSetupPassLine | → PreGameChrome.SceneSetup.cs |
| 1541-1545 | метод | SetSceneSetupHold | → PreGameChrome.SceneSetup.cs |
| 1549-1556 | метод | SetSceneSetupPoint | → PreGameChrome.SceneSetup.cs |
| 1560-1571 | метод | SceneSetupMockRect | → PreGameChrome.SceneSetup.cs |
| 1575-1586 | метод | SceneSetupTextRect | → PreGameChrome.SceneSetup.cs |
| 1589-1594 | метод | SetSceneSetupResult | → PreGameChrome.SceneSetup.cs |
| 1600-1606 | метод | SetSceneSetupPlaceHint | → PreGameChrome.SceneSetup.cs |
| 1609-1609 | свойство (тело) | SceneSetupPlaceTitleText | → PreGameChrome.SceneSetup.cs |
| 1612-1612 | свойство (тело) | SceneSetupPlaceRemainingText | → PreGameChrome.SceneSetup.cs |
| 1615-1615 | свойство (тело) | SceneSetupPointLineText | → PreGameChrome.SceneSetup.cs |
| 1621-1634 | метод | SetSceneSetupStatus | → PreGameChrome.SceneSetup.cs |
| 1638-1645 | метод | ResetSetupDiagonal | → PreGameChrome.SceneSetup.cs |
| 1648-1648 | событие | TutorialSpeakerToggled | остаётся в PreGameChrome.cs |
| 1651-1651 | свойство (тело) | TutorialPracticeButton | → PreGameChrome.Tutorial.cs |
| 1654-1654 | свойство (тело) | CurrentTutorialStep | → PreGameChrome.Tutorial.cs |
| 1658-1658 | свойство (тело) | TutorialCursorVisibility | → PreGameChrome.Tutorial.cs |
| 1661-1661 | свойство (тело) | TutorialTitleText | → PreGameChrome.Tutorial.cs |
| 1664-1664 | свойство (тело) | TutorialHoldText | → PreGameChrome.Tutorial.cs |
| 1667-1667 | свойство (тело) | TutorialHoldVisibility | → PreGameChrome.Tutorial.cs |
| 1670-1670 | свойство (тело) | GestureRoot | остаётся в PreGameChrome.cs |
| 1675-1675 | автосвойство | HeadAnswer | остаётся в PreGameChrome.cs |
| 1678-1678 | свойство (тело) | HasHeadAnswer | остаётся в PreGameChrome.cs |
| 1682-1682 | свойство (тело) | PreviewOfferRoot | → PreGameChrome.Card.cs |
| 1685-1685 | свойство (тело) | LoginNoteText | → PreGameChrome.Login.cs |
| 1689-1689 | свойство (тело) | SceneCheckRoot | → PreGameChrome.SceneCheck.cs |
| 1692-1692 | свойство (тело) | SceneCheckCounterText | → PreGameChrome.SceneCheck.cs |
| 1695-1695 | свойство (тело) | SceneCheckResultText | → PreGameChrome.SceneCheck.cs |
| 1699-1699 | свойство (тело) | SceneCheckLaterButton | → PreGameChrome.SceneCheck.cs |
| 1702-1702 | свойство (тело) | SceneCheckNoScreen | → PreGameChrome.SceneCheck.cs |
| 1705-1705 | свойство (тело) | SceneCheckOverTolerance | → PreGameChrome.SceneCheck.cs |
| 1709-1709 | свойство (тело) | SceneCheckSetupButton | → PreGameChrome.SceneCheck.cs |
| 1713-1724 | метод | SceneCheckViewRect | → PreGameChrome.SceneCheck.cs |
| 1728-1735 | метод | SetSceneCheck | → PreGameChrome.SceneCheck.cs |
| 1742-1755 | метод | SetSceneCheckNoScreen | → PreGameChrome.SceneCheck.cs |
| 1759-1759 | поле | SceneCheckNoScreenHint | остаётся в PreGameChrome.cs |
| 1763-1763 | поле | SceneCheckHoldHint | остаётся в PreGameChrome.cs |
| 1767-1771 | метод | SetSceneCheckHold | → PreGameChrome.SceneCheck.cs |
| 1777-1785 | метод | SetSceneCheckOverTolerance | → PreGameChrome.SceneCheck.cs |
| 1788-1788 | поле | SceneParamsEmptyHint | остаётся в PreGameChrome.cs |
| 1793-1798 | метод | SetSceneCheckPoint | → PreGameChrome.SceneCheck.cs |
| 1803-1819 | метод | ApplySceneCheckPoint | → PreGameChrome.SceneCheck.cs |
| 1824-1862 | метод | ApplySceneCheckRing | → PreGameChrome.SceneCheck.cs |
| 1866-1880 | метод | UpdateSceneCheckMockSize | → PreGameChrome.SceneCheck.cs |
| 1888-1971 | метод | RebuildSceneCheck | → PreGameChrome.SceneCheck.cs |
| 1975-1986 | метод | FindBandButton | остаётся в PreGameChrome.cs |
| 1993-2019 | метод | ApplySceneFieldColumns | → PreGameChrome.SceneParams.cs |
| 2023-2023 | свойство (тело) | StyleButtonTitles | → PreGameChrome.Styles.cs |
| 2026-2026 | свойство (тело) | SelectedStyleButtonTitle | → PreGameChrome.Styles.cs |
| 2029-2029 | свойство (тело) | StylesPrevButton | → PreGameChrome.Styles.cs |
| 2032-2032 | свойство (тело) | StylesNextButton | → PreGameChrome.Styles.cs |
| 2035-2035 | свойство (тело) | HeaderText | → PreGameChrome.Navigation.cs |
| 2039-2039 | свойство (тело) | TakesCount | → PreGameChrome.Card.cs |
| 2043-2043 | свойство (тело) | RecordStatusText | → PreGameChrome.Card.cs |
| 2047-2047 | свойство (тело) | StatusLineText | остаётся в PreGameChrome.cs |
| 2050-2050 | свойство (тело) | RecordCameraButton | → PreGameChrome.Card.cs |
| 2053-2053 | свойство (тело) | TakePrevButton | → PreGameChrome.Card.cs |
| 2056-2056 | свойство (тело) | TakeNextButton | → PreGameChrome.Card.cs |
| 2059-2059 | свойство (тело) | CameraPositions | → PreGameChrome.Card.cs |
| 2065-2065 | свойство (тело) | CameraButtonCount | → PreGameChrome.Card.cs |
| 2069-2069 | свойство (тело) | CardTitles | → PreGameChrome.Styles.cs |
| 2073-2073 | свойство (тело) | RecordsPage | → PreGameChrome.Styles.cs |
| 2077-2077 | свойство (тело) | RecordsPageCount | → PreGameChrome.Styles.cs |
| 2080-2080 | свойство (тело) | LoginDuoLeftLine | → PreGameChrome.Login.cs |
| 2083-2083 | свойство (тело) | LoginDuoRightLine | → PreGameChrome.Login.cs |
| 2086-2086 | свойство (тело) | LoginDuoPlayButton | → PreGameChrome.Login.cs |
| 2089-2090 | свойство (тело) | LoginDuoConfirmButton | → PreGameChrome.Login.cs |
| 2093-2094 | свойство (тело) | LoginDuoDeclineButton | → PreGameChrome.Login.cs |
| 2098-2100 | свойство (тело) | LoginDuoConfirmHeading | → PreGameChrome.Login.cs |
| 2104-2106 | свойство (тело) | LoginDuoConfirmNote | → PreGameChrome.Login.cs |
| 2109-2109 | свойство (тело) | LoginDuoLeftSoloButton | → PreGameChrome.Login.cs |
| 2112-2112 | свойство (тело) | LoginDuoMode | → PreGameChrome.Login.cs |
| 2116-2116 | свойство (тело) | LoginDuoConfirmOffer | → PreGameChrome.Login.cs |
| 2119-2119 | свойство (тело) | LoginDuoCreateMode | → PreGameChrome.Login.cs |
| 2123-2126 | метод | SetLoginDuoCreateMode | → PreGameChrome.Login.cs |
| 2132-2136 | метод | LoginDuoSideButton | → PreGameChrome.Login.cs |
| 2138-2150 | метод | FindDuoButton | → PreGameChrome.Login.cs |
| 2153-2156 | метод | LoginButtonByText | → PreGameChrome.Login.cs |
| 2160-2180 | свойство (тело) | LoginDuoSceneFrameBounds | → PreGameChrome.Login.cs |
| 2184-2184 | свойство (тело) | LoginSceneColumnWidth | → PreGameChrome.Login.cs |
| 2189-2189 | свойство (тело) | LoginScreenBounds | → PreGameChrome.Login.cs |
| 2193-2193 | свойство (тело) | LoginStateBounds | → PreGameChrome.Login.cs |
| 2197-2197 | свойство (тело) | LoginDuoRowsBounds | → PreGameChrome.Login.cs |
| 2201-2201 | свойство (тело) | LoginLeaderLabelBounds | → PreGameChrome.Login.cs |
| 2203-2203 | свойство (тело) | LoginLeaderFrameBounds | → PreGameChrome.Login.cs |
| 2207-2207 | свойство (тело) | LoginUserLabelBounds | → PreGameChrome.Login.cs |
| 2209-2209 | свойство (тело) | LoginUserFrameBounds | → PreGameChrome.Login.cs |
| 2213-2223 | метод | LoginElementBounds | → PreGameChrome.Login.cs |
| 2226-2226 | свойство (тело) | LoginLeaderScene | → PreGameChrome.Login.cs |
| 2229-2229 | свойство (тело) | LoginUserScene | → PreGameChrome.Login.cs |
| 2233-2233 | свойство (тело) | LoginStandTextVisibility | → PreGameChrome.Login.cs |
| 2236-2236 | свойство (тело) | LoginColumnCount | → PreGameChrome.Login.cs |
| 2239-2239 | свойство (тело) | TutorialScene | → PreGameChrome.Tutorial.cs |
| 2242-2242 | свойство (тело) | PlayersOneButton | → PreGameChrome.Login.cs |
| 2245-2245 | свойство (тело) | PlayersTwoButton | → PreGameChrome.Login.cs |
| 2248-2248 | свойство (тело) | ProfilePlateText | → PreGameChrome.Header.cs |
| 2250-2809 | конструктор | PreGameChrome | остаётся в PreGameChrome.cs |
| 2812-2812 | свойство (тело) | Root | остаётся в PreGameChrome.cs |
| 2815-2845 | метод | SetProfiles | → PreGameChrome.Profiles.cs |
| 2849-2889 | метод | RebuildProfilePlate | → PreGameChrome.Header.cs |
| 2893-2898 | метод | SetDuoHeader | → PreGameChrome.Header.cs |
| 2902-2910 | метод | SetPlayersSwitch | → PreGameChrome.Login.cs |
| 2916-2928 | метод | SetHistory | → PreGameChrome.Profiles.cs |
| 2933-2952 | метод | SetRecommendations | → PreGameChrome.Profiles.cs |
| 2958-2966 | метод | SetAdvice | → PreGameChrome.Profiles.cs |
| 2970-2971 | свойство (тело) | RecommendVisible | → PreGameChrome.Profiles.cs |
| 2974-2974 | свойство (тело) | RecommendRowTexts | → PreGameChrome.Profiles.cs |
| 2977-2977 | свойство (тело) | NextUpRowButtons | → PreGameChrome.Profiles.cs |
| 2980-2980 | свойство (тело) | HistoryRowTexts | → PreGameChrome.Profiles.cs |
| 2983-2983 | свойство (тело) | HistoryPage | → PreGameChrome.Profiles.cs |
| 2986-2986 | свойство (тело) | HistoryRowButtons | → PreGameChrome.Profiles.cs |
| 2989-2989 | свойство (тело) | ProfileCardNames | → PreGameChrome.Profiles.cs |
| 2992-2992 | свойство (тело) | MarkedProfileCard | → PreGameChrome.Profiles.cs |
| 2995-2995 | свойство (тело) | ProfileStatusText | → PreGameChrome.Profiles.cs |
| 2998-3001 | метод | ProfileCardButton | → PreGameChrome.Profiles.cs |
| 3004-3004 | свойство (тело) | ProfileCancelButtonElement | → PreGameChrome.Profiles.cs |
| 3008-3020 | метод | SetRecords | → PreGameChrome.Styles.cs |
| 3025-3057 | метод | SetGenre | → PreGameChrome.Styles.cs |
| 3061-3070 | метод | SetRecord | → PreGameChrome.Card.cs |
| 3074-3082 | метод | SetTakes | → PreGameChrome.Card.cs |
| 3087-3094 | метод | SetSpeed | → PreGameChrome.Card.cs |
| 3098-3107 | метод | ApplySpeedHighlight | → PreGameChrome.Card.cs |
| 3110-3121 | метод | SpeedStepOf | → PreGameChrome.Card.cs |
| 3126-3147 | метод | SetCameraPositions | → PreGameChrome.Card.cs |
| 3152-3158 | метод | SetViewCamera | → PreGameChrome.Card.cs |
| 3164-3183 | метод | SetViewsState | → PreGameChrome.Card.cs |
| 3187-3195 | метод | OpenSecondRow | → PreGameChrome.Camera.cs |
| 3199-3210 | метод | CameraRowBack | → PreGameChrome.Camera.cs |
| 3214-3230 | метод | ApplyViewCamera | → PreGameChrome.Card.cs |
| 3234-3239 | метод | ViewLabelText | → PreGameChrome.Card.cs |
| 3242-3257 | метод | SetSensor | → PreGameChrome.Login.cs |
| 3262-3280 | метод | MakeLoginSceneCanvas | → PreGameChrome.Login.cs |
| 3284-3297 | метод | BuildLoginUserSceneHost | → PreGameChrome.Login.cs |
| 3302-3315 | метод | MakeLoginScenePanel | → PreGameChrome.Login.cs |
| 3323-3357 | метод | UpdateLoginPanelSizes | → PreGameChrome.Login.cs |
| 3362-3373 | метод | ApplyLoginSceneView | → PreGameChrome.Login.cs |
| 3384-3399 | метод | SetRitualScene | → PreGameChrome.Login.cs |
| 3402-3411 | метод | SetRitual | → PreGameChrome.Login.cs |
| 3416-3449 | метод | SetLoginDuo | → PreGameChrome.Login.cs |
| 3453-3464 | метод | SetRitualSceneDuo | → PreGameChrome.Login.cs |
| 3469-3486 | метод | SetRitualDuo | → PreGameChrome.Login.cs |
| 3490-3502 | метод | SetDuoJoinOffer | → PreGameChrome.Login.cs |
| 3507-3519 | метод | SetDuoConfirmOffer | → PreGameChrome.Login.cs |
| 3523-3537 | метод | SetDuoSilhouette | → PreGameChrome.Login.cs |
| 3540-3550 | метод | UpdateLogin | → PreGameChrome.Login.cs |
| 3555-3602 | метод | UpdateLoginDuo | → PreGameChrome.Login.cs |
| 3606-3615 | метод | BuildDuoSideRow | → PreGameChrome.Login.cs |
| 3620-3636 | метод | RebuildDuoExtraRow | → PreGameChrome.Login.cs |
| 3639-3647 | метод | MakeDuoSlotButton | → PreGameChrome.Login.cs |
| 3650-3670 | метод | MakeDuoBar | → PreGameChrome.Login.cs |
| 3674-3793 | метод | UpdateLoginState | → PreGameChrome.Login.cs |
| 3798-3902 | метод | RebuildLoginButtons | → PreGameChrome.Login.cs |
| 3905-3910 | метод | AddLoginButton | → PreGameChrome.Login.cs |
| 3915-3919 | метод | OpenNewProfileScreen | → PreGameChrome.Profiles.cs |
| 3926-3961 | метод | ShowTutorial | → PreGameChrome.Tutorial.cs |
| 3964-3967 | метод | SetTutorialSpeaker | → PreGameChrome.Tutorial.cs |
| 3974-3990 | метод | RebuildTutorial | → PreGameChrome.Tutorial.cs |
| 3995-4006 | метод | PlaceTutorialBand | → PreGameChrome.Tutorial.cs |
| 4009-4032 | метод | RebuildTutorialPanel | → PreGameChrome.Tutorial.cs |
| 4039-4053 | метод | PlaceTutorialColumn | → PreGameChrome.Tutorial.cs |
| 4060-4064 | метод | MentorPanelGeometry | → PreGameChrome.Tutorial.cs |
| 4068-4077 | метод | SetClass | → PreGameChrome.Styles.cs |
| 4081-4092 | метод | ShowLastPage | → PreGameChrome.Navigation.cs |
| 4095-4099 | метод | PageCount | → PreGameChrome.Navigation.cs |
| 4102-4105 | метод | CountStylesPages | → PreGameChrome.Styles.cs |
| 4109-4119 | метод | TurnRecordsPage | → PreGameChrome.Styles.cs |
| 4123-4133 | метод | TurnStylesPage | → PreGameChrome.Styles.cs |
| 4137-4149 | метод | RecordOfType | → PreGameChrome.Styles.cs |
| 4156-4181 | метод | SetVoice | → PreGameChrome.Header.cs |
| 4185-4201 | метод | IsProfileScreen | → PreGameChrome.Profiles.cs |
| 4205-4401 | метод | Show | → PreGameChrome.Navigation.cs |
| 4404-4456 | метод | GoBack | → PreGameChrome.Navigation.cs |
| 4460-4460 | свойство (тело) | IsBandFrame | остаётся в PreGameChrome.cs |
| 4465-4465 | свойство (тело) | LayoutHeight | остаётся в PreGameChrome.cs |
| 4468-4468 | свойство (тело) | BandTitles | остаётся в PreGameChrome.cs |
| 4471-4471 | свойство (тело) | BandCount | остаётся в PreGameChrome.cs |
| 4474-4474 | свойство (тело) | PageIndicatorVisible | остаётся в PreGameChrome.cs |
| 4478-4478 | свойство (тело) | PageRingForwardElement | остаётся в PreGameChrome.cs |
| 4480-4480 | свойство (тело) | PageRingBackwardElement | остаётся в PreGameChrome.cs |
| 4485-4509 | метод | HeaderPlates | → PreGameChrome.Header.cs |
| 4513-4513 | свойство (тело) | ContentPanel | остаётся в PreGameChrome.cs |
| 4519-4519 | свойство (тело) | MenuHintText | → PreGameChrome.Menu.cs |
| 4522-4522 | свойство (тело) | StylesPage | → PreGameChrome.Styles.cs |
| 4525-4525 | свойство (тело) | StylesPageCount | → PreGameChrome.Styles.cs |
| 4531-4548 | свойство (тело) | HasPages | → PreGameChrome.Navigation.cs |
| 4551-4573 | свойство (тело) | CanTurnForward | → PreGameChrome.Navigation.cs |
| 4576-4598 | свойство (тело) | CanTurnBackward | → PreGameChrome.Navigation.cs |
| 4603-4626 | метод | TurnPage | → PreGameChrome.Navigation.cs |
| 4630-4633 | метод | CountProfilesPages | → PreGameChrome.Profiles.cs |
| 4641-4669 | метод | UseBandFrame | остаётся в PreGameChrome.cs |
| 4675-4717 | метод | ApplyBandFrameMetrics | остаётся в PreGameChrome.cs |
| 4724-4775 | метод | SetBand | остаётся в PreGameChrome.cs |
| 4781-4809 | метод | SetBandButtons | остаётся в PreGameChrome.cs |
| 4818-4852 | метод | PlaceCardsRow | остаётся в PreGameChrome.cs |
| 4857-4886 | метод | UpdateCardsRowGeometry | остаётся в PreGameChrome.cs |
| 4892-4906 | метод | DetachFromParent | остаётся в PreGameChrome.cs |
| 4910-4932 | метод | UpdateBandButtonsGeometry | остаётся в PreGameChrome.cs |
| 4940-4955 | метод | SetContentRow | остаётся в PreGameChrome.cs |
| 4962-5023 | метод | PlaceContentRowItems | остаётся в PreGameChrome.cs |
| 5027-5036 | метод | RepeatSlot | остаётся в PreGameChrome.cs |
| 5041-5082 | метод | UpdateContentRowGeometry | остаётся в PreGameChrome.cs |
| 5087-5108 | метод | MakeBandButton | остаётся в PreGameChrome.cs |
| 5115-5127 | метод | SetPageIndicator | остаётся в PreGameChrome.cs |
| 5136-5157 | метод | ApplyPageIndicatorGeometry | остаётся в PreGameChrome.cs |
| 5162-5172 | метод | RebuildMenu | → PreGameChrome.Menu.cs |
| 5178-5216 | метод | RebuildSettings | → PreGameChrome.Settings.cs |
| 5219-5222 | метод | FormatHoldSec | → PreGameChrome.Settings.cs |
| 5226-5234 | метод | SetTuning | → PreGameChrome.Settings.cs |
| 5238-5241 | метод | SetTutorialHoldText | → PreGameChrome.Tutorial.cs |
| 5248-5365 | метод | RebuildSceneParams | → PreGameChrome.SceneParams.cs |
| 5369-5376 | свойство (тело) | SceneKnown | → PreGameChrome.SceneParams.cs |
| 5379-5390 | метод | StepOfDiagonal | → PreGameChrome.SceneParams.cs |
| 5393-5400 | метод | ApplyDiagonalHighlight | → PreGameChrome.SceneParams.cs |
| 5404-5477 | метод | SceneParamRows | → PreGameChrome.SceneParams.cs |
| 5480-5486 | метод | PointM | → PreGameChrome.SceneParams.cs |
| 5493-5532 | метод | BuildSceneParamsBlock | → PreGameChrome.SceneParams.cs |
| 5537-5548 | метод | SceneParamsBlockWidth | → PreGameChrome.SceneParams.cs |
| 5555-5585 | метод | FitSceneParamsFonts | → PreGameChrome.SceneParams.cs |
| 5596-5722 | метод | RebuildSceneSetup | → PreGameChrome.SceneSetup.cs |
| 5726-5737 | метод | ApplySetupDiagonalHighlight | → PreGameChrome.SceneSetup.cs |
| 5743-5762 | метод | RebuildScene3d | → PreGameChrome.Scene.cs |
| 5767-5806 | метод | RebuildStyles | → PreGameChrome.Styles.cs |
| 5814-5880 | метод | RebuildRecords | → PreGameChrome.Styles.cs |
| 5885-5932 | метод | MakeRecordsCard | → PreGameChrome.Styles.cs |
| 5940-5995 | метод | BuildCards | → PreGameChrome.Styles.cs |
| 5999-6014 | метод | CompareTakes | → PreGameChrome.Card.cs |
| 6018-6117 | метод | SetBreadcrumbs | → PreGameChrome.Navigation.cs |
| 6120-6165 | метод | BackButtonText | → PreGameChrome.Navigation.cs |
| 6170-6181 | метод | MakeTargetButton | остаётся в PreGameChrome.cs |
| 6185-6193 | метод | MarkTargetSelected | остаётся в PreGameChrome.cs |
| 6200-6225 | вложенный тип | RootGrid | остаётся в PreGameChrome.cs |
| 6232-6235 | метод | RefreshBandFrame | остаётся в PreGameChrome.cs |
| 6241-6247 | метод | FrameAreaSize | остаётся в PreGameChrome.cs |
| 6253-6333 | метод | UpdateGridMetrics | остаётся в PreGameChrome.cs |
| 6337-6350 | метод | ApplyTableFonts | остаётся в PreGameChrome.cs |
| 6359-6407 | метод | UpdateSceneSetupMetrics | → PreGameChrome.SceneSetup.cs |
| 6411-6429 | метод | ApplySceneSetupDots | → PreGameChrome.SceneSetup.cs |
| 6433-6445 | метод | ApplySceneSetupPoint | → PreGameChrome.SceneSetup.cs |
| 6449-6488 | метод | ApplySceneSetupRing | → PreGameChrome.SceneSetup.cs |
| 6498-6513 | метод | UpdatePlateOffsets | → PreGameChrome.Header.cs |
| 6518-6529 | метод | OpenProfileEditor | → PreGameChrome.Profiles.cs |
| 6533-6537 | метод | OpenProfileEdit | → PreGameChrome.Profiles.cs |
| 6540-6543 | метод | OpenProfileColours | → PreGameChrome.Profiles.cs |
| 6546-6554 | метод | OpenProfileDelete | → PreGameChrome.Profiles.cs |
| 6557-6561 | метод | SelectProfileRow | → PreGameChrome.Profiles.cs |
| 6567-6628 | метод | RebuildProfiles | → PreGameChrome.Profiles.cs |
| 6631-6643 | метод | TurnProfilesPage | → PreGameChrome.Profiles.cs |
| 6647-6655 | метод | PlayerCardItem | → PreGameChrome.Profiles.cs |
| 6660-6689 | метод | PlayerCardContent | → PreGameChrome.Profiles.cs |
| 6692-6709 | метод | MakeAvatar | → PreGameChrome.Profiles.cs |
| 6712-6723 | метод | FormatLastUsed | → PreGameChrome.Profiles.cs |
| 6727-6730 | метод | SetStatusLine | остаётся в PreGameChrome.cs |
| 6736-6760 | метод | ResolveStatusText | остаётся в PreGameChrome.cs |
| 6766-6809 | метод | RebuildProfile | → PreGameChrome.Profiles.cs |
| 6813-6837 | метод | BuildProfileCard | → PreGameChrome.Profiles.cs |
| 6840-6851 | метод | ProfileById | → PreGameChrome.Profiles.cs |
| 6856-6870 | метод | MeasuresText | → PreGameChrome.Profiles.cs |
| 6873-6876 | метод | Cm | → PreGameChrome.Profiles.cs |
| 6882-6917 | метод | RebuildHistory | → PreGameChrome.Profiles.cs |
| 6921-6928 | метод | HistoryRowText | → PreGameChrome.Profiles.cs |
| 6931-6941 | метод | TurnHistoryPage | → PreGameChrome.Profiles.cs |
| 6949-6985 | метод | RebuildNextUp | → PreGameChrome.Profiles.cs |
| 6988-6998 | метод | TurnNextUpPage | → PreGameChrome.Profiles.cs |
| 7003-7017 | метод | UpdateNextUpStatusLine | → PreGameChrome.Profiles.cs |
| 7022-7036 | метод | MakeRowCard | → PreGameChrome.Profiles.cs |
| 7041-7049 | метод | DanceLabel | → PreGameChrome.Profiles.cs |
| 7052-7055 | метод | Pct | → PreGameChrome.Profiles.cs |
| 7060-7106 | метод | RebuildMeasures | → PreGameChrome.Profiles.cs |
| 7109-7121 | метод | AddMeasureRow | → PreGameChrome.Profiles.cs |
| 7124-7131 | метод | CenteredText | → PreGameChrome.Profiles.cs |
| 7137-7188 | метод | RebuildProfileEdit | → PreGameChrome.Profiles.cs |
| 7192-7245 | метод | BuildEditorContent | → PreGameChrome.Profiles.cs |
| 7250-7287 | метод | RebuildProfileColours | → PreGameChrome.Profiles.cs |
| 7290-7297 | метод | SelectedSpotLabel | → PreGameChrome.Profiles.cs |
| 7301-7346 | метод | RebuildProfileDelete | → PreGameChrome.Profiles.cs |
| 7351-7361 | метод | CancelEditor | → PreGameChrome.Profiles.cs |
| 7366-7376 | метод | RecommendRowText | → PreGameChrome.Profiles.cs |
| 7381-7384 | метод | DanceRefTitle | → PreGameChrome.Profiles.cs |
| 7387-7398 | метод | FindDanceRef | → PreGameChrome.Profiles.cs |
| 7404-7423 | метод | SaveEditor | → PreGameChrome.Profiles.cs |
| 7426-7433 | метод | UpdateSaveAvailability | → PreGameChrome.Profiles.cs |
| 7440-7521 | метод | RebuildRecord | → PreGameChrome.Card.cs |
| 7524-7535 | метод | ButtonOfContentRow | остаётся в PreGameChrome.cs |
| 7539-7547 | метод | TakeLabel | → PreGameChrome.Card.cs |
| 7551-7563 | метод | MakePlayersTarget | → PreGameChrome.Login.cs |
| 7568-7582 | метод | ApplyTakeSteps | → PreGameChrome.Card.cs |
| 7585-7595 | метод | StepTake | → PreGameChrome.Card.cs |
| 7598-7614 | метод | TakeIndex | → PreGameChrome.Card.cs |
| 7620-7641 | метод | RebuildPreviewOffer | → PreGameChrome.Card.cs |
| 7647-7675 | метод | RebuildPreviewDone | → PreGameChrome.Card.cs |
| 7680-7684 | метод | RebuildCamera | → PreGameChrome.Camera.cs |
| 7688-7691 | метод | CountCameraPages | → PreGameChrome.Camera.cs |
| 7694-7705 | метод | TurnCameraPage | → PreGameChrome.Camera.cs |
| 7711-7722 | метод | RebuildViews | → PreGameChrome.Camera.cs |
| 7733-7789 | метод | BuildCameraPositionRows | → PreGameChrome.Camera.cs |
| 7792-7797 | метод | BackToCameraMainRow | → PreGameChrome.Camera.cs |
| 7802-7845 | метод | UpdateRecordStatusLine | → PreGameChrome.Card.cs |
| 7850-7890 | метод | BuildRecordCard | → PreGameChrome.Card.cs |
| 7899-7918 | метод | UpdateRecordCardGeometry | → PreGameChrome.Card.cs |
| 7926-7938 | метод | ContentFieldTop | остаётся в PreGameChrome.cs |
| 7942-7945 | метод | RecordTitle | → PreGameChrome.Card.cs |
| 7948-7951 | метод | DanceTitle | → PreGameChrome.Card.cs |
| 7956-7965 | метод | TakeTitle | → PreGameChrome.Card.cs |
| 7968-7988 | метод | MakeStars | → PreGameChrome.Card.cs |
| 7991-7999 | метод | FormatDuration | → PreGameChrome.Card.cs |
| 8002-8005 | метод | ColorBrush | → PreGameChrome.Profiles.cs |
| 8011-8014 | метод | MakePlateButton | остаётся в PreGameChrome.cs |
| 8020-8050 | метод | MakeTemplatedButton | остаётся в PreGameChrome.cs |

Всего членов: 655 (полей 260, событий 51, автосвойств 3,
вложенных типов 5, из них осталось 3).

### Новые файлы

| Файл | Строк | Перенесено членов |
| --- | --- | --- |
| tools/player_trial/PreGameChrome.cs (переписан) | 2942 | 358 осталось |
| tools/player_trial/PreGameChrome.Camera.cs | 172 | 8 |
| tools/player_trial/PreGameChrome.Card.cs | 602 | 35 |
| tools/player_trial/PreGameChrome.Header.cs | 176 | 7 |
| tools/player_trial/PreGameChrome.Login.cs | 853 | 58 |
| tools/player_trial/PreGameChrome.Menu.cs | 53 | 3 |
| tools/player_trial/PreGameChrome.Navigation.cs | 564 | 12 |
| tools/player_trial/PreGameChrome.Profiles.cs | 1025 | 58 |
| tools/player_trial/PreGameChrome.Scene.cs | 104 | 5 |
| tools/player_trial/PreGameChrome.SceneCheck.cs | 289 | 17 |
| tools/player_trial/PreGameChrome.SceneParams.cs | 414 | 16 |
| tools/player_trial/PreGameChrome.SceneSetup.cs | 528 | 30 |
| tools/player_trial/PreGameChrome.Settings.cs | 99 | 6 |
| tools/player_trial/PreGameChrome.Styles.cs | 393 | 21 |
| tools/player_trial/PreGameChrome.Tutorial.cs | 205 | 21 |

### Проверка переноса (построчное сравнение)

- строк в исходном файле: 8282 (в бэкапе 8282 без учёта завершающего перевода строки — 8283 с ним);
- сумма строк новых файлов (14 групповых + переписанный `PreGameChrome.cs`): 8434;
- непустых строк тела: 7274 в исходнике, 7680 в новых файлах (разница — служебные копии:
  usings ×14, обвязка namespace/класса, шапки новых файлов);
- строк исходника, не найденных в новых файлах: **1** — `internal sealed class PreGameChrome`,
  она стала `internal sealed partial class PreGameChrome` (требуемое задачей изменение);
- лишних копий сверх исходных: 322 — только обвязка новых файлов (usings, скобки,
  `partial`-объявление, doc-шапки). Потерь кода и комментариев нет.

### Проверка полей

Все 260 полей класса остались в `PreGameChrome.cs`, относительный порядок совпадает
с исходным (подтверждено последовательным поиском блоков строк каждого поля; скрипт
verify.js). Полный список полей с исходными строками «от — до» — в таблице инвентаризации
выше (все строки с группой «остаётся в PreGameChrome.cs»).

### Сборка и тесты

- `dotnet build C:/work/dancelab-wt/t111f5d1/DanceLab.sln -v q -nologo -p:NuitrackNet=...` —
  **0 ошибок, 0 предупреждений** (прогон дважды: после разбиения и после контрольного
  перезапуска скрипта; второй — 00:00:04).
- `DOTNET_CLI_UI_LANGUAGE=en dotnet test C:/work/dancelab-wt/t111f5d1/DanceLab.sln --no-build` —
  все зелёные: Core.Tests 456 passed / 1 skipped / 0 failed; Capture.Tests 55 / 0 / 0;
  View.Tests 323 / 0 / 0; Voice.Tests 9 / 1 skipped / 0 failed. Итого **843 passed, 2 skipped, 0 failed**.

### Не подтвердил / проблемы

- Полный набор регрессий с окном не запускался — по брифу это делает ведущий проект.
- Поведение игры не менялось по построению (только перенос), но визуальная приёмка экранов
  вне объёма задачи.
- `ProfileReturnScreen` (упомянут в брифе в составе группы Profiles) — автосвойство
  с инициализатором `{ get; private set; } = PreGameScreen.Records;`, по правилу полей
  осталось в `PreGameChrome.cs`; `IsProfileScreen` перенесён в `PreGameChrome.Profiles.cs`.
