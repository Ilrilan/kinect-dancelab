# SOLID критик O: открытость и закрытость (T112s)

Статус: готово

Объём: tools/player и src/DanceLab.Core (по брифу solid-common.md). База: SKILL.md и три references, specs/player/architecture.md, specs/decisions.md (Д21), facts-solid-known.md, абзацы 01.01.2027 arch-critic-t109-change.md (проверены по заголовкам: только контуры проверок e2e, о устройстве продукта решений нет).

## Вердикт

принять с замечаниями

## Точки расширения (разбор по брифу, файлы с правками при добавлении варианта)

1. Новый экран PreGameScreen. Правки существующих: src/DanceLab.Core/Flow/Screens.cs:18 (enum), ScreenTitles.cs:23-79 (switch, 24 case, default :77 даёт пустую подпись), ScreenPaging.cs (4 switch, 24 case, строки 61, 80 и далее; defaults :70, :94, :118), BackRoutes.cs:24-73 (switch, 22 case, без default: новый экран молча не отвечает на «Назад»), BackButtonLabels.cs:22-62 (21 case), ScreenPanelsVisibility.cs:18-40 (новая панель членом и параметром конструктора), PreGameChrome.cs:158 и далее (часть экрана), таблица PlayerFlow в src/DanceLab.Core/Flow (PlayerFlow.PreGame.*.cs). Итого 8-9 правок существующих файлов на один новый экран.
2. Новое число ракурсов. Правки: CameraRowsBuilder.cs:104-105 (makeCountItem(1), makeCountItem(2)), :107 (if viewCount == 2), :54 (подписи «Один ракурс»/«Два ракурса»), src/DanceLab.Core/Profiles/AppearanceStore.cs:28 (зажим 1 или 2), VoiceInput.cs:130-132 (ViewsOne, ViewsTwo), enum VoiceAction (src/DanceLab.Voice/VoicePhraseTable.cs:10), второй вид зашит единичными членами: MainWindow.cs:125 (secondViewBorder), MainWindow.Views.cs:75-76 (IViewsHost.SecondViewPanel, SecondViewLabel), DuoLayoutView.cs:30-126 (перенос secondViewPanel между контейнерами), SecondViewController.cs:261. ViewCount/viewCount упоминают 44 рабочих файла. Таблицы ракурсов нет, второй вид структурно единственный.
3. Новый вид носителя и новое состояние попытки. Состояние попытки: PlaySteps. требуют правки PlaySteps.cs (имена), строки таблицы PlayerFlow.Play*.cs, AttemptStageOps.cs:64-76 (switch по шагам, 9 case, единственный case-switch по PlaySteps среди 16 рабочих файлов потребителей), условия PlayGuards.cs. Вид носителя: перечисления видов носителя не найдено; различие видео/без видео держится флагами носителя (MediaFeature, MediaHost.cs), дискриминатор не локализован (см. «Не подтвердил»).
4. Новая голосовая фраза: VoicePhraseTable.cs (строка фразы и член VoiceAction в одном файле, src/DanceLab.Voice), VoiceInput.cs:87-132 (switch Translate, 21 case), строки таблицы PlayerFlow на новых экранах. Три правки, switch один, в одном адаптере.
5. Новая команда входа или новый жест. Новый CommandKind: enum src/DanceLab.Core/Flow/FlowModel.cs:56, потребители 61 рабочий файл, switch по command.Kind не найден: новое значение = enum плюс строки таблицы. Новый жест: GestureInput единственное место по спеке (architecture.md:223); switch по TutorialStep в src/DanceLab.Core/Gestures/GestureLeader.cs:101-181 внутренний для ядра.
6. Новый пункт настроек: AppearanceStore.cs (члены :15-29, POCO :184-186, перенос :162-163), WindowSettingsLoader.cs:55-72, SettingsMethod.cs и 6 его потребителей. Итого 4-6 мест, каждое тривиально.
7. Кнопки полосы, цели жестов и ореолы: строителями с Tag «band-target» (Band.cs:134, :173; ContentRows.cs:163, :215; FinalBand.cs:94; PauseBandLayout.cs:58), зоны ореолов считаются по Tag (HaloLayout.cs:31, GestureTargetsMath.BuildStrip:63). Новый экран получает цели жестов без отдельной регистрации, если его кнопки объявили FlowDecl и цели из Targets.
8. Каталоги экранов в Regression и проверки раскладки: вне предмета буквы (проверки), учтены только рабочие файлы.

## Находки

№ | серьёзность | принцип или правило | доказательство | что не так | направление
1 | важно | OCP (новое добавляется классом или строкой, а не правкой switch в нескольких файлах); эталон SA5, принцип 7 (список экранов один раз) | grep -rc "case PreGameScreen": ScreenTitles.cs 24, ScreenPaging.cs 24, BackRoutes.cs 22, BackButtonLabels.cs 21; ScreenTitles.cs:77-78 default пустая подпись; BackRoutes.cs:24-73 без default; ScreenPanelsVisibility.cs:18-40 | четыре файла повторяют полный список экранов switch-ветками, пятый держит фиксированный набор панелей; новый экран требует 8-9 правок и по умолчанию молча получает пустую подпись, нерабочее «Назад» и неверную листаемость; SA8 (:49) обещает «существующие экраны при этом не правятся» для метаданных это не так | один дескриптор экрана таблицей (подпись, листаемость, маршрут назад, метка, видимые панели), новый экран добавляет дескриптор, часть и строки таблицы
2 | важно | OCP; принцип 7 (список объявлен один раз) | CameraRowsBuilder.cs:104-107, :54; AppearanceStore.cs:28; VoiceInput.cs:130-132; MainWindow.cs:125; MainWindow.Views.cs:75-76; DuoLayoutView.cs:30-126; ViewCount в 44 файлах | третий ракурс требует правки не менее семи файлов: число 2 зашито в строителе ряда, зажиме хранилища, голосовых целях и паре членов окна; таблицы «число ракурсов → подпись, цель, панель» нет | таблица ракурсов и панели списком; решение о заделе по критерию цены и вероятности (AGENTS.md п.6), одному владельцу вопрос
3 | желательно | OCP, гигиена | VoiceInput.cs:87-132 (switch по VoiceAction, 21 case) | новая фраза правит три файла; сам switch в одном адаптере спекой разрешён (architecture.md:224 «одна таблица в одном месте»), нарушения нет, но словарь короче | при следующей правке VoiceInput заменить switch словарём VoiceAction → FlowCommand
4 | желательно | OCP | AttemptStageOps.cs:64-76 (switch по PlaySteps, 9 case) | новое состояние попытки требует правки четырёх мест, из них одно switch может молча пропустить новый шаг | при добавлении шага закрывать switch исчерпывающей проверкой по списку PlaySteps, чтобы компилятор требовал новый вариант

## Известно (facts-solid-known.md, не переоткрыто)

- строка 21: IMediaHost 39 членов, принято как есть;
- строка 25: MainWindow 27 поверхностей, принято как есть;
- строка 34: проверки регрессий читают поля окна, принято;
- строка 75: число ракурсов пишется только через SetViewCount, принято; находка 2 о другом: не о писателе, а о числе вариантов, писатель не трогается.

## Метрики

- node tools/code_size/code_size.ts 200: files 1857; over 200: 0; 151-200: 247 (замер по всему репозиторию).
- grep -rn "switch (" по tools/player и src/DanceLab.Core: файлы со switch (лидеры по числу switch): ScreenPaging.cs 4, GestureLeader.cs 4, StartupProfileShots.cs 3, ProfilesLibrary.cs 2, CameraRowsBuilder.cs 2, ещё 15 файлов по одному.
- Лидеры по case на файл: ScreenTitles.cs 24, ScreenPaging.cs 24, BackRoutes.cs 22, VoiceInput.cs 21, BackButtonLabels.cs 21, StartupProfileShots.cs 18, GestureLeader.cs 18, GameScreenShots.cs 17, PreGameGuards.Profiles.cs 15, ProfilesLibrary.cs 13, CameraRowsBuilder.cs 13.
- case PreGameScreen по файлам: ScreenTitles 24, ScreenPaging 24, BackRoutes 22, BackButtonLabels 21, PreGameGuards.Profiles 15, ProfilesLibrary 13, BandFrameGeometry 3.
- Упоминания PreGameScreen.: 136 файлов (включая Regression и Tests); CommandKind.: 61 рабочий файл, switch по command.Kind 0; PlaySteps.: 16 рабочих файлов, case PlaySteps 1 файл; ViewCount/viewCount: 44 рабочих файла; SettingsMethod: 6 файлов.
- Перечисления экранов и ступеней: Stage и PreGameScreen только в src/DanceLab.Core/Flow/Screens.cs:8, :18; CommandKind и FlowSource только в FlowModel.cs:56, :82. Второго списка экранов в окне не найдено (grep "enum " tools/player: 15 enum'ов, среди них списка экранов нет): принцип 7 в части перечислений выдержан.

## Не подтвердил

- Точный список правок конструктора держателя PreGameChrome при новом экране: конструктор не читался (крупный), механизм показа подтверждён по ScreenPanelsVisibility.cs:1-45 и PreGameChrome.cs:158, :249.
- Дискриминатор вида носителя (видео, мокап, без видео) не локализован: mediaOk/videoOk в MainWindow.Media.cs и MediaHost.cs не найдены (grep 0), фактическое поле не установлено; точка 3 по носителю осталась без файла-доказательства.
- JournalLine.cs:148 и JournalJson.cs:7 case оказались экранированием JSON, разбор по CommandKind не подтверждён и не заявлялся.

## Вне буквы

нет
