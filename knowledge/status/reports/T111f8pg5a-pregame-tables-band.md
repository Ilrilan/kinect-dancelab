# T111f8pg5a: главный файл экрана до игры, шаг 5а (таблицы, карточка записи, шрифты, пересылки полосы)

Дата: 25.12.2026
Копия: C:/work/dancelab-wt/pg5a-tables, ветка pg5a-tables
Исходный файл: tools/player_trial/PreGameChrome.cs (370 строк кода)

## Ход работы

- [x] Прочитаны общий и частный брифы, разведка
- [ ] Вынос пяти таблиц в PreGameTargetTables
- [ ] Вынос RecordCard в RecordsLibrary.cs
- [ ] Вынос ApplyTableFonts в SceneParamsFontFit.cs
- [ ] Снятие девяти пересылок полосы, перевод читателей
- [ ] Снятие мёртвых членов
- [ ] Проверка отступов (wsonly 0)
- [ ] Полная проверка копии
- [ ] Отчёт

## Сущности (шаг 2 общего брифа)

Сущность | Обязанность | Члены (строки файла) | Код | Зависимости | Файл и тип
PreGameTargetTables | статические таблицы целей экранов | DiagonalSteps (112-116), SceneSetupTargetFractions (156-162), RecordSpeedSteps (254-263), ProfilePalette (365-366), TutorialColumnGapFrac (443-445) | 14 | нет (только данные) | tools/player_trial/PreGameTargetTables.cs, internal static class
RecordCard | модель карточки библиотеки | вложенный sealed class (368-377) | 8 | RecordEntry | tools/player_trial/RecordsLibrary.cs, internal sealed class
ApplyTableFonts | шрифт всем текстам поддерева таблицы | static-метод (862-877) | 13 | VisualTreeHelper | tools/player_trial/SceneParamsFontFit.cs, internal static метод
Пересылки полосы (9) | переходы к band | UseBandFrame (670-679), ApplyBandFrameMetrics (681-688), SetBand (690-699), SetBandButtons (701-709), PlaceCardsRow (711-721), SetContentRow (723-733), PlaceContentRowItems (735-743), FrameAreaSize (766-774), FindBandButton (493-498) | 36 | band (BandFrame) | удаляются, читатели переводятся на band.X
Мёртвые | не читаются | voiceLevelTrack (462-463), sceneParamsView (118-120 + 553) | 3 | headerView, SceneParamsView | удаляются

Остаётся в исходном файле: конструктор (композиционый корень), поля и переходники к подвидам, публичная поверхность, UpdateGridMetrics, SetStatusLine, ContentFieldTop, константы SceneCheckHoldHint и SceneParamsEmptyHint (их читает тест вне класса), публичные SetPageIndicator и RefreshBandFrame, свойства bandPanel/bandFrame/contentRowLabel/cardsRowElements.

- [x] Разведка: все читатели найдены поиском; читателей в PreGameChrome.Login.cs нет
- [x] Правки главного файла
- [x] Правки партиалов и ProfileScreens
- [x] Новые файлы и тесты
- [x] Проверка отступов, поиск снятых имён, полная проверка копии

## Сделано

Сущности и их файлы:
- PreGameTargetTables (новый internal static class, tools/player_trial/PreGameTargetTables.cs, 20 кода):
  пять таблиц DiagonalSteps, SceneSetupTargetFractions, RecordSpeedSteps, ProfilePalette,
  TutorialColumnGapFrac перенесены слово в слово с док-комментариями. Читатели переведены:
  DiagonalSteps (SceneParams 3, SceneSetup 1), SceneSetupTargetFractions (SceneSetup 1),
  RecordSpeedSteps (Card 5), ProfilePalette (Profiles 1 интерфейсная реализация, ProfileScreens 1),
  TutorialColumnGapFrac (Tutorial 1). Константы SceneCheckHoldHint и SceneParamsEmptyHint
  остались в классе (их читает тест вне класса).
- RecordCard: вложенный тип PreGameChrome перенесён как internal sealed тип верхнего уровня в
  tools/player_trial/RecordsLibrary.cs (тело слово в слово). Вне класса его никто не именовал
  (поиск по PreGameChrome.RecordCard нашёл только комментарии), поэтому читатели Styles partial
  (5 мест) не правились: имя разрешается в новый тип.
- ApplyTableFonts: перенесён слово в слово как internal static в tools/player_trial/SceneParamsFontFit.cs
  (+ using System.Windows.Media); читатель SceneParams.cs переведён на SceneParamsFontFit.ApplyTableFonts.
- Девять пересылок полосы: по телу каждой проверено, что это чистая пересылка к band (своей логики
  нет), все девять сняты, читатели переведены на прямое обращение с теми же аргументами:
  band.SetBand (Card 4, Styles 2, SceneParams 2, SceneSetup 6, SceneCheck 2, Settings 2, Camera 2,
  Scene 1, Menu 1, Profiles 1 интерфейсная реализация), band.FindBandButton (Menu 1, SceneCheck 3,
  SceneParams 2 + 1 группой метода в конструктор SensorHeightEditor, SceneSetup 1, Settings 4),
  band.SetBandButtons (Tutorial 2), band.PlaceCardsRow (Styles 1; ProfileScreens 2 группой метода),
  band.SetContentRow (Card 1), band.PlaceContentRowItems (читателей-кода нет, только комментарий),
  band.UseBandFrame (Navigation 1), band.ApplyBandFrameMetrics (UpdateGridMetrics главного файла),
  band.FrameAreaSize (UpdateGridMetrics главного файла). Группы метода: chrome.SetBand (ProfileScreens,
  6 мест) и chrome.PlaceCardsRow (2) переведены на chrome.band.SetBand / chrome.band.PlaceCardsRow;
  SetBand группой метода в PreviewScreens.BuildOffer/BuildDone (Card, 2 места) переведена на band.SetBand.
  Публичные SetPageIndicator и RefreshBandFrame остались. Поле band открыто internal точечной заменой
  одной строки с пометкой «internal: читатели полосы (T111f8pg5a)».
- Мёртвые члены: voiceLevelTrack снят (0 читателей); sceneParamsView снят (0 читателей поля,
  построение колонок таблицы конструктором SceneParamsView сохранено bare-выражением, поведение то же);
  stubTitle НЕ снят: у него есть читатель (Navigation, ScreenTitles.For), разведка тут неточна.
  TutorialColumnGapFrac из главного файла сначала пропустил, дубль нашёл поиском снятых имён и снял.

Таблица размеров (строки кода, счётчик locfile.cjs), до и после:
Файл | До | После
tools/player_trial/PreGameChrome.cs | 370 | 297
tools/player_trial/PreGameTargetTables.cs | нет | 20
tools/player_trial/RecordsLibrary.cs | 97 | 105
tools/player_trial/SceneParamsFontFit.cs | 41 | 55
tests/DanceLab.View.Tests/PreGameTargetTablesTests.cs | нет | 43
tests/DanceLab.View.Tests/RecordCardTests.cs | нет | 39

Новые тесты: PreGameTargetTablesTests.cs (5 фактов), RecordCardTests.cs (3 факта).

Числа тестов: Core 1085 (2 пропуска), Capture 93, Voice 22 (1 пропуск), View 2458
(до правок не измерялось отдельным прогоном, выведено: 2458 минус 8 новых фактов = 2450).
Прогон copy_check (вторая попытка): все четыре строки Passed!, build exit 0, test exit 0,
отказов 0. Первый прогон: View 1 отказ из 2458: мой собственный новый факт перепутал порядок
углов SceneSetupTargetFractions, исправлен, повторная полная проверка зелёная.

Отступы: wsonly 0 по всем 16 изменённым существующим файлам (PreGameChrome.cs 159 пар,
остальные 1-18 пар, везде wsonly 0).

Поиск снятых имён по девяти полосным именам: живых обращений к снятым членам не осталось,
все совпадения это однофамильцы (типы Band, BandFrame, BandFrameGeometry, ContentRows,
SetBand-обёртка PreviewScreens, свои хелперы тестов FlowSceneParamsHeightButtonsTests и
SceneParamsHeightScreenTests.HeightSteps, интерфейс IProfileContentHost) и комментарии.

## Неверно или неточно

- Ожидание брифа «после задачи около 320-335»: фактически 297. Причина: разведка считала прежнюю
  копию, часть читателей с тех пор переехала в подвиды, реальных вызовов снятых пересылок меньше.
- Список читателей разведки (разделы 3-5) местами не совпадает с текущей копией (числа вызовов
  SetBand, PlaceCardsRow, ProfilePalette); фактические места правились по свежему поиску.
- Комментарий SceneSetupPointMarkersTests.cs:20 упоминает PreGameChrome.SceneSetupTargetFractions;
  прежние тесты не менял по брифу.

## Пропущено

- MakeStars и FormatDuration в PreGameChrome.Card.cs: dead_fwd2 показывает их неиспользуемыми,
  но они были мёртвыми до этой задачи и к теме не относятся; не снимал (вопрос ведущему).
- Устаревшие упоминания перенесённых членов в комментариях не правил (вне темы): PreGameChrome.cs
  (bandFrame, IsBandFrame, конструктор, ContentFieldTop упоминают UseBandFrame/ApplyBandFrameMetrics),
  шапка Styles.cs и RecordsCardFactory.cs («карточка RecordCard приватно вложена»),
  SceneSetupMarks.cs, PreviewScreens.cs, Features/IRecordCardGameView.cs, два теста.
- PreGameChrome.cs остался 297 кода при норме 200: остаток это конструктор (композиционный корень),
  поля и переходники к подвидам, публичная поверхность и события, UpdateGridMetrics, SetStatusLine,
  ContentFieldTop; окончательное сокращение, по брифу, делает следующий шаг цепочки (перевод
  читателей переходников к подвидам).

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка pg5a): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2458 (2450 и 8 новых фактов), отказов 0.
- Перевод читателей проверен механически (новый скрипт ведущего `pairsub_check.cjs`: к старой строке применяются замены имён, результат должен совпасть с новой строкой): 59 изменённых строк в двенадцати частях класса и в `ProfileScreens.cs`, необъяснённых 0.
- Перенос проверен сверкой строк (split_norm.cjs): 31 строка старого файла, которых нет в новых, это пять таблиц (значения те же, прочитаны в `PreGameTargetTables.cs`), снятые девять пересылок полосы с их телами, открытое поле `band`, два снятых мёртвых члена и три строки-продолжения выражения в `UpdateGridMetrics`. `RecordCard` перенесён в `RecordsLibrary.cs` как тип верхнего уровня (плюс одна строка док-комментария), `ApplyTableFonts` в `SceneParamsFontFit.cs` слово в слово.
- Сверка отступов (pairs_norm.cjs) по 16 файлам: 0 пар, изменившихся только пробелами.
- Размеры: главный файл 370 -> 297 (ожидал 320-335: разведка считала по более ранней копии); новые файлы 20, 105 и 55 строк кода; тесты 43 и 39 строк кода, в норме.
- Отступления исполнителя приняты: вместо мёртвого поля `sceneParamsView` осталась строка `new SceneParamsView(sceneParamsTable);` без присваивания: конструктор подвида строит колонки таблицы, поэтому убирать его нельзя. Сняты мёртвые `voiceLevelTrack` и дубль константы `TutorialColumnGapFrac`; `stubTitle` оставлен (есть читатель). Первый прогон дал один отказ в новом тесте (перепутан порядок углов), исправлен до отчёта.
- Замечания для следующих задач: устаревшие упоминания перенесённых членов остались в комментариях шести файлов (вне темы задачи); обёртки `MakeStars` и `FormatDuration` в `PreGameChrome.Card.cs` мёртвые (сканер), снять отдельной малой задачей.
- Замечание для архитектурного критика: `new SceneParamsView(...)` выражением-оператором ради побочного эффекта; чище перенести построение колонок в статический построитель.
- Расход выше бюджета: 96 вызовов против 90, около 5,77 миллиона токенов (16 файлов, восемь новых фактов).
