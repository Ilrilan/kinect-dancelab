# Критик, партия 25: разборка файла проверок экранов (T111f8n) и вынос полос игрового экрана (T111f8m)

Копия `C:\work\dancelab-wt\crit25` на 8d1860d (задачи — коммиты fb8bbf3, «до» 4ff0fdd, и 8d1860d, «до» 0f9cc09). Чек-лист ведущего — 16 пунктов.

Прогоны с окном у ведущего (основная папка; прогон 76 на 8d1860d — обе задачи): duo 124, ui 189, catalog 40, pregame 724 — отказов 0; строка flow 145, расхождений 0; сборка 0/0; тесты Core 569 (567 и 2 пропуска), View 709, Capture 57, Voice 10 (9 и 1 пропуск).

Разбор замечаний ведущим (21.12.2026, 22:23 мск). Замечаний к коду нет: все 16 пунктов подтверждены, независимый прогон критика совпал с ожиданием (сборка 0/0; Core 569, View 709, Capture 57, Voice 10; не пройдено 0). Неточности — только в отчётах исполнителей, они перечислены в тексте критика. Верное число по «BuildTop и BuildBottom удалены» критик не устанавливал (у него 224, в отчёте 226; оба замера сырые, с комментариями и скобками). Отчёты исполнителей в этой сессии не правились — сессия остановлена владельцем; поправки внести при следующей правке этих файлов.

## Отчёт критика, партия 25 — T111f8n и T111f8m, копия C:\work\dancelab-wt\crit25 на 8d1860d

## Подтверждено

1: подтверждено — `git diff --numstat 4ff0fdd fb8bbf3` ровно 27 позиций: отчёт 97/0, LayoutFitsTests.cs 0/2524 (удалён), 25 новых LayoutFits*.cs (8 инфра + 17 фактов, все поимённо присутствуют); файлов продукта нет; посторонних файлов нет (grep — пусто).

2: подтверждено — в старом файле 56 `[Fact]`, в 17 новых файлах суммарно 56, `[Theory]` 0 и 0; имена фактов скриптом: недостающих 0, лишних 0, повторов 0.

3: подтверждено — мультсет-сверка всех 25 файлов: среди несовпавших строк только `using static` и объявления классов (п. «старое в новых»: 1 строка `public class LayoutFitsTests`); 21 тело сверено построчно с нормализацией — идентичны 21 из 21.

4: подтверждено — все числа совпали: Screen 183, Targets 186, Asserts 190, CatalogData 163, Layout 92, ProfilesData 97, Pages 60, Format 43; Login 47 (мин), Profiles 131 (макс), SceneParams 130, SceneSetup 116, History 116; инфра ≤ 200, факты ≤ 150.

5: подтверждено — BindingFlags/GetField/GetMethod/GetProperty/Activator в 25 файлах: 0 вхождений; `DanceLab.View.Tests.csproj` в диффе отсутствует.

6: подтверждено — ровно 11 файлов, все numstat-числа совпали (отчёт 99/0; тесты 160/79/65/108/71; продукт 212, 56/368, 105, 196, 100); MainWindow, Regression, Shots, частичные файлы, существующие тесты и csproj не менялись.

7: подтверждено — нормализованная сверка удалённых строк: вне разрешённых отличий расхождений 0; BuildTop 62 и BuildBottom 121 строк кода (замер по старому файлу); сеттеры в подвидах (TopBand.cs:142,148,156,191; BottomBand.cs:174,185,195,204; ProgressTrack.cs:80,91,97; ZoomControl.cs:75,90); `AttachNoButton((Grid)Top)` сразу после `Top = topBand.Build()` (GameChrome.cs:323-324); `GameChrome.SpeedSteps` (BottomBand.cs:140), `internal static string FormatClock` (ProgressTrack.cs:97), `root.Visibility = gameUiShown && !pauseMenuRequested() && !finalShown()` (BottomBand.cs:207); порядок конструктора прежний: верх (321), низ (329-341), `Overlay = BuildOverlay()` (341), `screens.Attach(overlay)` внутри BuildOverlay (780) — как в старом файле (строка 1004).

8: подтверждено — девять событий: GameChrome.cs:246,249,283,285; девять переподписок в конструкторе (ctor, строки 321-339: topBand.DebugClick/BackClick, zoomControl.ZoomSelected, bottomBand.PlayClick/RestartClick/AttemptClick/CameraMenuClick/PreviewStopClick/SpeedSelected); методы 786-867 и 924; свойства 226, 241, 244, 846, 1012; SetPreview(838-842) зовёт topBand.SetPreview + _previewPill + bottomBand.SetPreviewStopVisible.

9: подтверждено — MainWindow.cs не в диффе; строки 1691-1708 содержат все девять подписок (1691 PlayClick, 1696 DebugClick, 1700 ZoomSelected, 1708 PreviewStopClick); `new TopBand(`/`new BottomBand(`/`new ProgressTrack(`/`new ZoomControl(` вне GameChrome.cs — 0 (grep по tools/ и src/).

10: подтверждено — факты 4/4/3/3/1 = 15, `[Theory]` 0, StaRunner во всех пяти, `new Window`/`Show()` — 0, отражений 0; LayoutBandTests/LayoutBandFixTests/LayoutBandFinalTests/NoButtonTests в диффе отсутствуют.

11: подтверждено — GameChrome 785 (старый замер 1049), TopBand 123, BottomBand 127, ProgressTrack 76, ZoomControl 69; тесты 86/126/48/55/62; лимиты соблюдены (макс продукт 196, тест 126).

12: подтверждено — моя строгая сверка: ровно 10 нестсовпадающих экземпляров кода, список совпал один к одному, включая 2x `UpdateBottomVisibility(_bottomGameUi);` (в нормализованном виде остаются 8: foreach и FormatClock отличаются ровно на разрешённые переименования).

13: подтверждено (с оговоркой в секции «неверно») — DebugClick живёт в TopBand.cs:40, в BottomBand его нет (grep); все девять заявленных отличий связи найдены в коде (TopBand.cs:64, BottomBand.cs:88, GameChrome.cs:324, BottomBand.cs:130/136/140/207, ProgressTrack.cs:97, TopBand.cs:36).

14: подтверждено — build: 0 ошибок / 0 предупреждений; тесты: Core 569 (567 пройдено + 2 пропуска), Capture 57, View 709, Voice 10 (9 + 1 пропуск), не пройдено 0 — совпало с ожиданием ведущего.

15: подтверждено — 37 файлов (26 T111f8n + 11 T111f8m): все CRLF, UTF-8 без BOM, с конечным переводом строки; проблем 0 (скрипт .pm/eols4.cjs).

16: см. ниже — прогон 76 с окном не проверял, данные ведущего.

## Неверно или неточно

- 13/16 (отчёт T111f8m, строка 58): «329 слово в слово (297 в порядке следования + 33 при другом порядке)» — арифметика внутри отчёта не сходится: 297+33=330, а не 329.
- 16 (отчёт T111f8n): «исходник 2525 строк» — фактически 2524 (git numstat 0/2524 и wc -l); ViewsTests указано 56 строк кода — по правилу счёта чек-листа моё измерение 57 (в остальных 24 файлах числа отчёта совпали точно); отчёт T111f8m «BuildTop/BuildBottom удалены (226 строк)» — мой сырой замер 224 (78+146, включая комментарии и скобки; расхождение в пределах двух пустых строк-разделителей).
- 16: остальные числа обоих отчётов против фактических — расхождений нет (таблицы LOC, 56 фактов, View 694 → +15 = 709, Core 567+2, Capture 57, Voice 9+1 — всё совпало с моими прогонами и замерами).

## Пропущено

- Нет: все 16 пунктов закрыты. Прогон 76 на 8d1860d (с окном) — не проверял, данные ведущего.

Полный прогон: `dotnet build C:/work/dancelab-wt/crit25/DanceLab.sln -v q -nologo -p:NuitrackNet=...` — 0 ошибок / 0 предупреждений; `dotnet test ... --no-build -p:NuitrackNet=...` — Core 569 (2 пропуска), View 709, Capture 57, Voice 10 (1 пропуск), не пройдено 0.

Ключевые файлы: C:\work\dancelab-wt\crit25\tools\player_trial\GameChrome.cs, C:\work\dancelab-wt\crit25\tools\player_trial\TopBand.cs, C:\work\dancelab-wt\crit25\tools\player_trial\BottomBand.cs, C:\work\dancelab-wt\crit25\tools\player_trial\ProgressTrack.cs, C:\work\dancelab-wt\crit25\tools\player_trial\ZoomControl.cs, C:\work\dancelab-wt\crit25\knowledge\status\reports\T111f8m-game-bands.md, C:\work\dancelab-wt\crit25\knowledge\status\reports\T111f8n-layout-fits-split.md; скрипты проверки в C:\work\dancelab-wt\crit25\.pm\ (count3.cjs, wfw_n.cjs, bodies_n.cjs, wfw_m.cjs, strict_m.cjs, bodies_m.cjs, eols4.cjs).
