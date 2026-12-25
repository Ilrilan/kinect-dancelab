# T111f8sl21: tools/player_trial/PreGameChrome.Profiles.cs, вынос первых четырёх сущностей

Дата: 25.12.2026. Исполнитель: implementer. Копия: C:/work/dancelab-wt/sl21-profiles, ветка sl21-profiles.

## Ход работы (лог)

- 25.12.2026: брифы прочитаны, задача начата.
- Прочитан исходник целиком (1113 строк, 850 строк кода). Проверено поиском: выносимые члены
  используются только внутри этого файла, кроме DanceRefTitle (читает Regression/PreGameRegression.cs)
  и ColorBrush (ещё в PreGameChrome.Header.cs делегатом в ProfilePlateContent.Build). Имена
  ProfileTexts, PlayerCardFactory, HistoryTexts, MeasureRows в проекте свободны. Фактов в
  tests/DanceLab.View.Tests до правок: 1707.

## Перечень сущностей

Выносим в этой задаче (первые четыре сущности, кандидаты из частного брифа):

| Сущность | Члены (строки исходника) | Строк кода | Зависимости | Новый файл |
|---|---|---|---|---|
| ProfileTexts | FormatLastUsed (379-390), MeasuresText (469-483), Cm (485-488) | ~25 | UserProfile; чистые статические функции | tools/player_trial/ProfileTexts.cs |
| PlayerCardFactory | PlayerCardContent (329-358), MakeAvatar (360-377), ColorBrush, тело (1027-1030) | ~45 | UserProfile, GameStyle, ProfileTexts.FormatLastUsed, WPF | tools/player_trial/PlayerCardFactory.cs |
| HistoryTexts | HistoryRowText (531-538), DanceLabel (652-660), Pct (662-665), RecommendRowText (962-972), DanceRefTitle (976-979) | ~26 | TrialAttempt, Recommendation, DanceRef, AdvisorPrompts, RecordCatalog, Recommendations | tools/player_trial/HistoryTexts.cs |
| MeasureRows | AddMeasureRow (717-729), CenteredText (731-738) | ~17 | GameStyle, WPF | tools/player_trial/MeasureRows.cs |

Решения по переносам:

- RecommendRowText был методом экземпляра с обращением к приватному FindDanceRef (читает поле
  recommendCatalog): зависимость передана параметром DanceRef? dance; вызов в RebuildNextUp
  стал HistoryTexts.RecommendRowText(pick, FindDanceRef(pick.Seq)).
- DanceRefTitle internal static, имя и сигнатуру читает Regression/PreGameRegression.cs: на
  PreGameChrome остаётся обёртка с прежней сигнатурой, тело делегирует HistoryTexts.DanceRefTitle.
- ColorBrush приватный, нужен Header.cs (передаётся делегатом в ProfilePlateContent.Build) и трём
  местам этого файла: тело перенесено в PlayerCardFactory.ColorBrush, приватная обёртка на
  PreGameChrome сохранила имя и делегирует, единственный источник логики один.
- PlayerCardContent был методом экземпляра без обращения к состоянию: в новом типе стал статическим.

Остаётся в исходном файле (таблица для следующих шагов цепочки; блок полей T111f8pg, строки
1032-1111, не трогается по брифу):

| Остаток | Члены (строки) | Предлагаемый тип |
|---|---|---|
| Вход окна и поверхности регрессии | SetProfiles (32-62), SetHistory (67-79), SetRecommendations (83-102), SetAdvice (107-115), свойства регрессии (118-142) | PreGameChrome |
| Действия экранов профилей | CountProfilesPages (172-175), OpenNewProfileScreen (146-150), IsProfileScreen (153-169), OpenProfileEditor (179-190), EditorStep (195-208), OpenProfileEdit (211-215), OpenNewProfileFromList (218-222), OpenProfileColours (224-227), OpenProfileDelete (229-237), SelectProfileRow (239-243) | PreGameChrome |
| Список «Кто играет» | RebuildProfiles (248-303), TurnProfilesPage (305-317); поля profilesPage, profileCardNames, profileCardButtons, markedProfileCard | ProfilesListScreen |
| Экран «Профиль» | PlayerCardItem (321-325), RebuildProfile (395-425), BuildProfileCard (428-452), ProfileById (454-465); поля profileCard, profileStatusText | ProfileScreen |
| Экран «История» | RebuildHistory (493-528), TurnHistoryPage (540-550); поля historyPage, historyRowTexts, historyRowButtons | HistoryScreen |
| Экран «Что потренировать» | RebuildNextUp (557-593), TurnNextUpPage (595-605), UpdateNextUpStatusLine (609-623); поля nextUpPage, nextUpRowButtons, recommendations, recommendCatalog, adviceMain, adviceNote, recommendRowTexts | NextUpScreen |
| Строка-карточка списка | MakeRowCard x2 (626-648) | RowCardFactory |
| Экран «Мерки» | RebuildMeasures (669-715), поле measuresScreen (таблица строится через MeasureRows) | MeasuresScreen |
| Редактор профиля | RebuildProfileEdit (743-779), BuildEditorContent (782-835), SaveEditor (997-1016), UpdateSaveAvailability (1018-1025); поля editorNameField, editorSaveButton, editingProfileId | ProfileEditor |
| Экран «Цвет» | RebuildProfileColours (839-868), SelectedSpotLabel (870-877), PickEditorColour (940-944), поле editorColorIndex | ProfileColoursScreen |
| Экран «Удалить» и действия таблицы | RebuildProfileDelete (880-911), ConfirmProfileDelete (915-924), CancelProfileDelete (927-931), SaveEditorFromBand (934-937), CancelEditor (948-958), FindDanceRef (981-992), поле deleteProfileId | ProfileDeleteScreen |

Ответ на вопрос «необходимо ли?» для остатка: исходный файл после задачи останется заметно
длиннее 200 строк кода, но дальнейший вынос упирается в лимит четыре типа на задачу (мера
ведущего, 25.12.2026) и в общие поля экземпляра (band, contentPanel, Show, SetBand, SetStatusLine),
поэтому остаток разбивается на следующие шаги цепочки по одной группе экранов за задачу.

## Сделано

Сущности вынесены, код перенесён слово в слово (internal static, один тип в файле):

- `tools/player_trial/ProfileTexts.cs`: FormatLastUsed, MeasuresText, Cm.
- `tools/player_trial/PlayerCardFactory.cs`: PlayerCardContent, MakeAvatar, ColorBrush (тело).
- `tools/player_trial/HistoryTexts.cs`: HistoryRowText, DanceLabel, Pct, RecommendRowText(pick, dance), DanceRefTitle.
- `tools/player_trial/MeasureRows.cs`: AddMeasureRow, CenteredText.

В исходнике: вызовы переправлены на новые типы; обёртки DanceRefTitle и ColorBrush оставлены
с прежними именами и сигнатурами (их читают Regression/PreGameRegression.cs и
PreGameChrome.Header.cs). Строки using исходника не менялись.

Таблица размеров (строки кода, счётчик .pm/locfile.cjs):

| Файл | До | После |
|---|---|---|
| tools/player_trial/PreGameChrome.Profiles.cs | 850 | 720 |
| tools/player_trial/ProfileTexts.cs |: | 38 |
| tools/player_trial/PlayerCardFactory.cs |: | 61 |
| tools/player_trial/HistoryTexts.cs |: | 42 |
| tools/player_trial/MeasureRows.cs |: | 30 |
| tests/DanceLab.View.Tests/ProfileTextsTests.cs |: | 40 |
| tests/DanceLab.View.Tests/PlayerCardFactoryTests.cs |: | 75 |
| tests/DanceLab.View.Tests/HistoryTextsTests.cs |: | 71 |
| tests/DanceLab.View.Tests/MeasureRowsTests.cs |: | 38 |

Новые тесты (xunit, без окна, WPF-факты через StaRunner): 17 фактов: ProfileTextsTests 4,
PlayerCardFactoryTests 4, HistoryTextsTests 7, MeasureRowsTests 2. Фактов [Fact] в
tests/DanceLab.View.Tests: до 1707, после 1724 (+17). Число тестов DanceLab.View.Tests:
1787 до (расчётно: 1804 минус 17), 1804 после прогона; прежние тесты не менялись.

Проверка копии одной командой: `bash /c/work/dancelab/.pm/copy_check.sh sl21-profiles T111f8sl21`:

- build exit 0 (без ошибок и предупреждений), test exit 0
- `Passed!  - Failed: 0, Passed: 1065, Skipped: 2 ... DanceLab.Core.Tests.dll`
- `Passed!  - Failed: 0, Passed: 93, Skipped: 0 ... DanceLab.Capture.Tests.dll`
- `Passed!  - Failed: 0, Passed: 22, Skipped: 1 ... DanceLab.Voice.Tests.dll`
- `Passed!  - Failed: 0, Passed: 1804, Skipped: 0 ... DanceLab.View.Tests.dll`

## Неверно или неточно

- «Число тестов проекта до» получено расчётом (1804 после минус 17 новых фактов), а не
  отдельным прогоном до правок: прогон до изменений не делался ради бюджета; база одинаковая
  (тот же copy_check на той же копии).
- Исходный файл остался 720 строк кода, больше 200. Ответ на «необходимо ли?»: дальнейший вынос
  упирается в лимит четыре типа на задачу (мера ведущего 25.12.2026) и в общие поля экземпляра
  (band, contentPanel, Show, SetBand, SetStatusLine); остаток разбит на группы экранов и описан
  таблицей выше для следующих шагов цепочки.

## Пропущено

нет
