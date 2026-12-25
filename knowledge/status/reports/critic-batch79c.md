# Второй контур, партия 79c

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/c79c, коммит 17aa083. Проверены разборки sl8-sl14 (коммиты f799188, 54e7f6d, 7386503, 962e6a0, 17e6b63, 1209e8a, 5a3140c) по пунктам a-e брифа crit-79c.md. Все проверки и прогоны выполнены независимо в этой копии. Сравнения поверхностей выполнены после нормализации CRLF (рабочее дерево CRLF, git show LF).

## 1. sl8, f799188, tools/player_trial/Features/SettingsFeature.cs

a: подтверждено. split_check: старых непустых строк 457, missing 25, все заменённые строки механические:
- 3 комментария (/// и пишется через ISettingsHost...; // статические поля...; // в фиче - свойства...);
- `private Brush RingIdle => host.RingIdle;` - та же строка в новом исходнике с хвостовым комментарием (SettingsFeature.cs, поле RingIdle);
- 9 DependencyProperty-алиасов развёрнуты в прямые выражения (то же выражение, другое имя): `new Setter(BackgroundProperty, RingIdle)` -> `new Setter(Control.BackgroundProperty, ringIdle)` (Features/SettingsStyles.cs:35); Foreground -> Control.ForegroundProperty (:36); BorderBrush -> Control.BorderBrushProperty, тот же SolidColorBrush(0x3a,0x3d,0x47) (:37); BorderThickness -> Control.BorderThicknessProperty, Thickness(1) (:38); FocusVisualStyle -> FrameworkElement.FocusVisualStyleProperty (:39); IsMouseOver -> UIElement.IsMouseOverProperty (:65); Opacity 0.12 и 0.24 -> UIElement.OpacityProperty (:66, :70); IsEnabled -> UIElement.IsEnabledProperty (:73); Opacity 0.4 -> UIElement.OpacityProperty (:74); Template -> Control.TemplateProperty (:77);
- `internal Style CreateDarkButtonStyle()` -> обёртка `=> SettingsStyles.CreateDarkButtonStyle(RingIdle, Text)` (Features/SettingsFeature.cs, комментарии тела перенесены).
Класс: механическая замена, поведение эквивалентно (кисти читаются из host в момент вызова, как и раньше).
b: подтверждено. Строки с 8 пробелами + public/internal: старых 10, новых 10; имена и сигнатуры всех 10 совпадают; 6 строк стали обёртками `=> ...` с комментарием (Frozen, CreateDarkButtonStyle, CreateDarkComboBoxItemStyle, CreateDarkComboBoxStyle, ApplyPlayArea, ApplyFullScreen), сигнатуры прежние (diff множеств, кроме добавленных тел и комментариев, пуст).
c: подтверждено. locfile.cjs: SettingsFeature.cs 168, SettingsStyles.cs 167, SettingsWindowChrome.cs 48, тесты 75 и 73; все <= 200, исходник <= 200.
d: подтверждено. `class SettingsStyles` = 1, `class SettingsWindowChrome` = 1 (grep tools src tests).
e: подтверждено. Фактов 4 + 4 = 8 (grep [Fact]|[Theory] по двум файлам); в отчёте View 1619 -> 1627, рост 8 (T111f8sl8-settings-feature.md:59-60).

## 2. sl9, 54e7f6d, tools/player_trial/PreGameChrome.Styles.cs

a: подтверждено. split_check: старых строк 364, missing 35 (14 комментариев + 21 строка кода), все замены механические:
- `return (RecordCatalog.GenreOrder.Length + StylesPerPage - 1) / StylesPerPage;` -> StylesGridModel.cs:38 с параметром perPage;
- `foreach (var card in BuildCards(genreCode, classAdvanced, classFull))` -> RecordCardsBuilder.cs:102 `Build(records, genreCode, advanced, full)`;
- `return card.Takes[0];` -> RecordCardsBuilder.cs:107 `return card;` + обёртка PreGameChrome.Styles.cs:162 `group == null ? null : group.Takes[0]`;
- `var start = stylesPage * StylesPerPage;` -> StylesGridModel.cs:50 `page * perPage`;
- `for (var i = 0; i < StylesPerPage && start + i < codes.Length; i++)` -> StylesGridModel.cs:52;
- `styleButtonTitles.Add(name);` -> StylesGridModel.cs:57 `titles.Add(name);` + PreGameChrome.Styles.cs:186 AddRange(page.Titles);
- `selectedStyleButtonTitle = name;` -> StylesGridModel.cs:60 + Styles.cs:187;
- `SetBand(true, items.ToArray());` -> Styles.cs:188 `SetBand(true, page.Items.ToArray());`;
- `if (basicCards.Count > 0)` и три `tabs.Add(new BandItem(...))` -> RecordTabsBuilder.cs:23,25,28,30,33,35 (числа карточек параметрами basicCount/advancedCount/fullCount);
- `SetBand(false, tabs.ToArray());` -> Styles.cs:211 `SetBand(false, RecordTabsBuilder.Build(basicCards.Count, advancedCards.Count, fullCards.Count, classAdvanced, classFull).ToArray());`;
- `var first = card.Takes[0];` -> Styles.cs:253 `recordsCard.Create(card.Takes[0], title)` (первая запись параметром фабрики);
- `first.Stats == null ? ": " : FormatDuration(first.Stats.DurationSec),` -> RecordsCardFactory.cs:49 с делегатом formatDuration (Styles.cs:41 передаёт FormatDuration);
- `var stars = MakeStars(first.Stats?...)` -> RecordsCardFactory.cs:55 с делегатом makeStars (Styles.cs:41);
- `var cards = new List<RecordCard>();` -> RecordCardsBuilder.cs:43 `new List<Group>()` + адаптер Styles.cs:262;
- `card = new RecordCard` -> RecordCardsBuilder.cs:53,77 `new Group` + адаптер Styles.cs:265-271 (9 строк, вложенный RecordCard приватен в PreGameChrome.cs);
- `card.Takes.Sort(CompareTakes);` -> RecordCardsBuilder.cs:92 `card.Takes.Sort(compareTakes);` (Styles.cs:37 передаёт CompareTakes).
Класс: механические замены (члены -> параметры/делегаты, RecordCard -> Group с переводом в обёртке); поведение эквивалентно (каждая группа сортируется тем же сравнением, порядок вкладок и страниц тот же).
b: подтверждено. Поверхность 15 = 15, множества строк совпадают дословно (diff пуст после нормализации CRLF).
c: подтверждено. Новые файлы: RecordCardsBuilder 82, RecordTabsBuilder 26, RecordsCardFactory 62, StylesGridModel 45, тесты 113, 106, 56, 54; все <= 200. Исходник 213 > 200, перечень остатка в отчёте есть: T111f8sl9-pre-game-styles.md:57-61 и 120-128 (состояние и переключение SetRecords/SetGenre/SetClass, перелистывание, свойства регрессии, каркас RebuildRecords, кандидаты следующего шага).
d: подтверждено. RecordCardsBuilder, RecordTabsBuilder, RecordsCardFactory, StylesGridModel и вложенные Group, PageItems: каждый по 1.
e: подтверждено. Фактов 7+5+6+6 = 24 (grep); в отчёте View 1619 -> 1643, рост 24 (T111f8sl9-pre-game-styles.md:93).

## 3. sl10, 7386503, tools/player_trial/Attempt/AttemptPlayback.cs (файл узнан по коммиту: единственный изменённый .cs под tools/)

a: подтверждено. split_check: старых строк 393, missing 27 (4 комментария + 23 строки кода), все механические:
- `private void ResumeCarrier()` -> CarrierOps.cs:38 `internal void ResumeCarrier()`; `private void ResumeTailCarrier()` -> CarrierOps.cs:60; `private void PauseCore(bool fromStopPose)` -> CarrierOps.cs:69 (тела дословные);
- `SetPauseMenuCore(true); // меню паузы...` -> CarrierOps.cs:89 `openPauseMenu();` (параметр-делегат конструктора, AttemptPlayback.cs:60 `() => SetPauseMenuCore(true)`);
- `PauseCore(fromStopPose: false);` -> AttemptPlayback.cs:140 `carrierOps.PauseCore(fromStopPose: false);`; `PauseCore(fromStopPose: true);` -> :148;
- `ResumeCarrier();` x3 -> AttemptPlayback.cs:157,187 и PlayEntries.cs:132 `carrierOps.ResumeCarrier();`;
- `ResumeTailCarrier();` x3 -> AttemptPlayback.cs:167,197 и PlayEntries.cs:119;
- `SetPauseMenuCore(false); // меню уходит...` -> PrepareCountdown.cs:63 `closePauseMenu();` (AttemptPlayback.cs:61);
- `UpdatePlayButton();` x4 -> AttemptFinalizer.cs:80,105 и PlayEntries.cs:120,133 `updatePlayButton();` (AttemptPlayback.cs:59,60,62);
- `ResumePrep();` -> PlayEntries.cs:112 `resumePrep();` (AttemptPlayback.cs:62);
- `PauseCore(fromStopPose);` -> PlayEntries.cs:137 `carrierOps.PauseCore(fromStopPose);`;
- `ResumeWithRollback(); // откат и отсчёт...` -> PlayEntries.cs:86 `countdown.ResumeWithRollback();`.
Класс: механические замены (вызов члена -> поле-делегат или метод соседнего типа, тот же объект и порядок вызовов); тела переносов дословные (split_check больше ничего не показывает missing).
b: подтверждено. Поверхность 21 = 21, diff пуст.
c: подтверждено. AttemptPlayback 138, AttemptFinalizer 70, CarrierOps 67, PlayEntries 92, PrepareCountdown 60, тесты 85, 90, 105, 50, 81; все <= 200.
d: подтверждено. AttemptFinalizer, CarrierOps, PlayEntries, PrepareCountdown: каждый 1.
e: неверно. Атрибутов [Fact] 18, все на public void методах: AttemptFinalizerTests 4 (строки 39,58,73,91), CarrierOpsTests 5 (35,51,65,81,97), PlayEntriesTests 5 (43,62,79,95,113), PrepareCountdownTests 4 (36,56,69,83). В отчёте записан прирост 17: «тестов 1637... до 1620, рост ровно 17» (T111f8sl10-attempt-playback.md:83), и перечисление 4+5+4+5 названо «Итого +17 фактов» (строки 30-31), хотя сумма перечисления 18. 18 фактов не равны приросту 17 из отчёта.

## 4. sl11, 962e6a0, tools/player_trial/Features/SceneFeature.cs

a: подтверждено. split_check: старых строк 330, missing 6 (4 комментария + 2 строки):
- `double ISceneActions.FloorYm => floorYm;` -> SceneFeature.cs:152 `double ISceneActions.FloorYm => FloorYm;` (FloorYm => floor.FloorYm, :101);
- `sceneFront.SetFloor(floorYm, floorSource != FloorSource.Estimating);` -> SceneFeature.cs:222 `sceneFront.SetFloor(floor.FloorYm, floor.FloorSource != FloorSource.Estimating);`.
Класс: механическая замена (поле -> свойство вынесенного типа). Тела расчёта пола перенесены дословно: других missing нет, преобразования (перцентиль RecalcFloor, сглаживание UpdateFloor, строка HUD) совпадают слово в слово со старым файлом по мультимножеству строк.
b: подтверждено. Поверхность 17 = 17; 7 строк ForChecks и FloorYm теперь делегируют floor.*, имена и сигнатуры прежние.
c: подтверждено. SceneFeature.cs 153, SceneFloorEstimator.cs 171, тесты 123; все <= 200.
d: подтверждено. SceneFloorEstimator: 1.
e: подтверждено. Фактов 8 (grep); в отчёте View 1664 -> 1672, рост 8 (T111f8sl11-scene-feature.md:55).

## 5. sl12, 17e6b63, tools/player_trial/PreGameChrome.Header.cs

a: подтверждено. split_check: старых строк 291, missing 23 (3 комментария + 20 строк кода):
- ветки плашки профиля стали кортежем (Content, Text) с теми же выражениями: `if (duoHeaderOn)` -> ProfilePlateContent.cs:25 `if (duoOn)`; `profileButton.Content = GameStyle.MakeText(duoHeaderText, ...)` -> :27 `return (GameStyle.MakeText(duoText, 15, GameStyle.Solid(GameStyle.TextColor)), duoText);`; `profilePlateText = duoHeaderText;` -> тот же кортеж + обёртка PreGameChrome.Header.cs:92-93 `profileButton.Content = plate.Content; profilePlateText = plate.Text;`; `var current = profileState.Current;` -> параметр current (Header.cs:91); «Выбрать профиль» -> :32 (тот же MakeText и DimColor); `profileButton.Content = plate;` -> Header.cs:92; `profilePlateText = current.Name;` -> :56 `return (plate, current.Name);`; два `return;` (ранние выходы) заменены возвратами кортежа;
- `Background = ColorBrush(current.ColorHex),` -> ProfilePlateContent.cs:40 `colorBrush(current.ColorHex)` (Func-параметр, Header.cs:91);
- `voiceText.Text = text;` -> Header.cs:111 `voiceText.Text = VoiceHeaderText.For(status, lastPhrase);` (switch перенесён дословно, VoiceHeaderText.cs:20-40);
- `voiceLevelFill.Width = Math.Max(0.0, Math.Min(1.0, level01)) * 60.0;` -> Header.cs:113 + VoiceHeaderText.cs:47 (формула та же);
- `MoveBackToRightGroup();` -> HeaderPlateOffsets.cs:51 с (headerRightPanel, backButton); `var mid = MidWidthBetweenBackAndProfile();` -> :53; `MoveBackToLeft();` -> :66; сигнатуры private стали private/public static с параметрами (:77, :91, :107); `backButton.Margin = new Thickness(8.0, 4, 0, 0); // прежний отступ...` -> HeaderPlateOffsets.cs:100.
Класс: механические, поведение эквивалентно (guard дословный, Header.cs:153-156; отмеченный исполнителем сдвиг порядка UpdateVoiceButtonVisibility до Apply не влияет: видимость и отступы независимы).
b: подтверждено. Поверхность 7 = 7, diff пуст.
c: подтверждено. PreGameChrome.Header.cs 101, HeaderPlateOffsets 86, ProfilePlateContent 43, VoiceHeaderText 34, тесты 93, 74, 45; все <= 200.
d: подтверждено. HeaderPlateOffsets, ProfilePlateContent, VoiceHeaderText: каждый 1.
e: подтверждено. Фактов 4+4+7 = 15 (grep); в отчёте View 1700 -> 1715, рост 15 (T111f8sl12-pre-game-header.md:58).

## 6. sl13, 1209e8a, tools/player_trial/VoiceController.cs

a: подтверждено. split_check: старых строк 236, missing 12 (0 комментариев, 12 строк кода):
- `private string lastPhrase = string.Empty;` -> VoicePhraseWindow.cs:9 `private string phrase = string.Empty;`; `private DateTime lastPhraseUtc = DateTime.MinValue;` -> :10 `momentUtc = DateTime.MinValue;`;
- `ModelPresent = VoiceListener.ModelPresent(modelDir);` -> VoiceController.cs:36 `VoiceDeviceProbe.IsModelPresent(modelDir)`, тело :13 `return VoiceListener.ModelPresent(modelDir);` (то же выражение);
- `DeviceName = FindDevice() ?? string.Empty;` -> VoiceController.cs:37 `VoiceDeviceProbe.FindDevice() ?? string.Empty`, тело FindDevice перенесено дословно (VoiceDeviceProbe.cs:17-35);
- `public string LastPhrase => DateTime.UtcNow - lastPhraseUtc <= TimeSpan.FromSeconds(PhraseShowSec)` и `? lastPhrase` -> `public string LastPhrase => phraseWindow.Current;` + VoicePhraseWindow.cs:26-28 с тем же окном VoiceController.PhraseShowSec (константа осталась на месте, VoiceController.cs:21) и `: string.Empty` дословно;
- тернарник `var next = !voiceAllowed || !enabled ? VoiceStatus.Off : !ModelPresent ? VoiceStatus.NoModel : !HasDevice ? VoiceStatus.NoDevice ...` -> `VoiceStateResolver.Resolve(voiceAllowed, enabled, ModelPresent, HasDevice, allowed)` (VoiceController.cs), тело VoiceStateResolver.cs:11-15 с тем же порядком условий, ветки Listening/Disabled дословно;
- `lastPhrase = command.Text;` -> `phraseWindow.Set(command.Text);` -> Set(heard, DateTime.UtcNow); `lastPhraseUtc = DateTime.UtcNow;` -> VoicePhraseWindow.cs:15,22;
- `private static string? FindDevice()` -> VoiceDeviceProbe.cs:17 `public static string? FindDevice()`.
Класс: механические; эквивалентность Resolve проверена построчно (порядок аргументов = порядок условий тернарника).
b: подтверждено. Поверхность 17 = 17; единственная изменённая строка `public string LastPhrase => phraseWindow.Current;` (имя и сигнатура прежние).
c: подтверждено. VoiceController 168, VoiceDeviceProbe 30, VoicePhraseWindow 21, VoiceStateResolver 14, VoiceStatus 11, тесты 55, 43, 38; все <= 200.
d: подтверждено с оговоркой. VoiceDeviceProbe, VoicePhraseWindow, VoiceStateResolver: class = 1 каждый. VoiceStatus - enum, перенесён с уровня пространства имён VoiceController.cs (git show 1209e8a~1, строка 11), буквальный grep `class VoiceStatus` даёт 0; уникальность проверена `grep -rn "enum VoiceStatus"` по tools src tests = 1.
e: подтверждено. Фактов 4+5+6 = 15 (grep); в отчёте View 1620 -> 1635, рост 15 (T111f8sl13-voice-controller.md).

## 7. sl14, 5a3140c, tools/player_trial/PreGameChrome.Tutorial.cs

a: подтверждено. split_check: старых строк 286, missing 42 (14 комментариев + 28 строк кода), все механические:
- `if (SamePlan(tutorialPlan, next))` -> PreGameChrome.Tutorial.cs:90 `TutorialPlanSteps.SamePlan(...)`; `private static bool SamePlan(...)` -> TutorialPlanSteps.cs:38 internal static (тело дословное);
- курсор: `var cursorStep = step == TutorialStep.Point || IsYesStep(step);` -> TutorialCursorAnimator.cs:35 с TutorialPlanSteps.IsYesStep; `tutorialCursorLayer.Visibility = ...` -> :36 `layer.Visibility = ...`; `Canvas.SetLeft(tutorialCursorRing, x - 12.0);` -> :43 `Canvas.SetLeft(ring, x - 12.0);`; SetTop -> :44; `tutorialCursorLine.X1 = 210.0;` и Y1, X2, Y2 -> :45-48 `line.X1 = 210.0;` и т.д. (поля layer/ring/line параметрами конструктора, Tutorial.cs:71); формулы offset (90.0 * Math.Sin, 15.0) и 151.0 дословные;
- точки: `if (tutorialDots.Count == tutorialPlan.Count)` -> TutorialDotsTrack.cs:33 `dots.Count == plan.Count`; `tutorialDotsPanel.Children.Clear();` -> :38; `tutorialDots.Clear();` -> :39; `for (var i = 0; i < tutorialPlan.Count; i++)` -> :40 и TutorialPlanSteps.cs:27; `tutorialDots.Add(dot);` -> :43; `tutorialDotsPanel.Children.Add(dot);` -> :44; `for (var i = 0; i < tutorialDots.Count; i++)` -> :50; `var dot = tutorialDots[i];` -> :53 (раскраска состояний 0/1/2 дословная);
- `if (IsYesStep(step))` -> Tutorial.cs:160; `var stepIndex = IndexInPlan(step);` -> :175 `TutorialPlanSteps.IndexInPlan(tutorialPlan, step)` (план параметром); `tutorialPracticeButton!.Visibility = IsYesStep(step)` -> :186; `private int IndexInPlan(TutorialStep step)` -> TutorialPlanSteps.cs:25; `if (tutorialPlan[i] == step)` -> :29; `private static bool IsYesStep(TutorialStep step)` -> :19;
- колонка: `tutorialInfoPanel.HorizontalAlignment = HorizontalAlignment.Left;` -> TutorialColumnPlacer.cs:52 `infoPanel...`; `tutorialInfoPanel.Margin = new Thickness(` -> :53; `panelLeft + panelWidth + (TutorialColumnGapFrac * height), 0, width - row[4].Right, 0);` -> :54 с columnGapFrac (параметр конструктора, Tutorial.cs:73 передаёт TutorialColumnGapFrac); StripMath.Row(5, width, height, false) дословно.
Класс: механические; преобразования (маска шагов, индексы плана, формулы колонки и курсора) дословные.
b: подтверждено. Поверхность 19 = 19, diff пуст.
c: подтверждено. PreGameChrome.Tutorial.cs 145, TutorialColumnPlacer 36, TutorialCursorAnimator 38, TutorialDotsTrack 46, TutorialPlanSteps 39, тесты 57, 72, 88, 40; все <= 200.
d: подтверждено. TutorialColumnPlacer, TutorialCursorAnimator, TutorialDotsTrack, TutorialPlanSteps: каждый 1.
e: подтверждено. Фактов 3+4+4+3 = 14 (grep); в отчёте View 1700 -> 1714, рост 14 (T111f8sl14-tutorial-view.md:30).

## 8. Независимый прогон

bash /c/work/dancelab/.pm/copy_check.sh c79c t79c: подтверждено, совпало с ожиданием:
- build exit 0 (журнал .pm/out/t79c_build.out);
- DanceLab.Core.Tests: Passed 1075, Skipped 2, Total 1077, Failed 0;
- DanceLab.Capture.Tests: Passed 93, Skipped 0, Total 93, Failed 0;
- DanceLab.Voice.Tests: Passed 22, Skipped 1, Total 23, Failed 0;
- DanceLab.View.Tests: Passed 1963, Skipped 0, Total 1963, Failed 0;
- test exit 0, отказов 0.

## Сторонние находки (вне чек-листа)

- Базовые числа «до» в отчётах исполнителей противоречат друг другу: sl8 записывает «после 1627», sl9 - «до 1619»; sl12 «до 1700, после 1715» и sl14 «до 1700, после 1714» при разных итогах. Объясняется работой в отдельных копиях; на пункт e (равенство фактов и прироста внутри отчёта) не влияет.

## Итог

Подтверждено: 35 из 36 пунктов (1a-e, 2a-e, 3a-d, 4a-e, 5a-e, 6a-e, 7a-e, пункт 8).
Неверно или неточно: 3e - в отчёте sl10 прирост записан 17, фактически новых фактов 18 (все public [Fact]). Попутно, без влияния на лимиты: в отчёте sl9 заявлен итог исходника 200 (фактически 213), в отчёте sl12 - 98 (фактически 101); перечень остатка для sl9 при 213 > 200 в отчёте есть.
Пропущено: нет.
