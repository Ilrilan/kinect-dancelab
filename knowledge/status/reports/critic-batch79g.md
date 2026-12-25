# Второй контур, партия 79g

Дополнение партии 79e (critic-batch79e.md, строки задач 2, 3, 4): построчная классификация
строк MISSING для d094e32 (T111f8sl27), b083ade (T111f8sl26), 2ea7e15 (T111f8sl25).
Всё проверено на копии c79g (02c3b96) самостоятельным прогоном. Метод: для каждой строки
MISSING без ведущего "//" искалось заменяющее место в новых файлах того же коммита
(изменённый исходный плюс новые .cs по git show --name-status), для находок читался
контекст. Чистым комментарием считалась строка, начинающаяся с "//" после trim.

## Задача 1: d094e32, T111f8sl27, PreGameChrome.Navigation.cs

Прогон: old 390 строк, новые файлы 496, missing 78, surplus 184 (совпало с 79e).
Чистых комментариев 3, кодовых строк 75, уникальных 74 (строка тернарника повторена дважды).

| строка MISSING | замена (файл:строка) | класс |
|---|---|---|
| && sceneSetupStep == SceneSetupStep.Points ? Visible : Hidden; (2 раза) | ScreenPanelsVisibility.cs:67 и 69; новая предыдущая строка 66/68 (screen == PreGameScreen.SceneSetup) | механическая: то же выражение, имя enum квалифицировано PreGameChrome.SceneSetupStep, контролы те же (sceneSetupPointsLayer, sceneSetupTopStrip) |
| switch (screen) | PreGameChrome.Navigation.cs:174 ScreenRebuildsTable.Run(screen) плюс ScreenRebuilds.cs:30-35 (TryGetValue) | механическая |
| case PreGameScreen.X: (22 строки: Menu, Styles, Records, Record, Camera, Views, Profiles, Profile, ProfileEdit, ProfileColours, ProfileDelete, History, NextUp, Measures, SceneCheck, SceneParams, SceneSetup, Scene3d, Settings, Tutorial, PreviewOffer, PreviewDone) | записи словаря PreGameChrome.Navigation.cs:52-73; сами тексты case в неизменных HasPages, CanTurnForward, CanTurnBackward, TurnPage (Navigation.cs:212-305) | механическая: дефицит по одному вхождению на каждый case из-за удаления switch |
| RebuildX(); (22 строки вызовов, часть с хвостовым комментарием) | записи словаря [PreGameScreen.X] = RebuildX, Navigation.cs:52-73 | механическая: вызов заменён группой методов, вызывается тот же метод |
| break; (22 строки) | удалены вместе со switch; ветвление сведено к одиночному вызову Run | механическая |
| default: и break; // вход и заглушка | отсутствие записи в словаре: Run ничего не делает (ScreenRebuilds.cs:31-34) | механическая: эквивалент старого default без действий |
| noButton.SizeChanged += (s, e) => UpdatePlateOffsets(); | NoButtonPlacement.cs:35 noButton.SizeChanged += (s, e) => updatePlateOffsets(); делегат-параметр, в вызове Navigation.cs:317 передан UpdatePlateOffsets | механическая |
| if (!backLayoutHooked) | NoButtonPlacement.cs:40 if (!layoutHooked); ref-параметр, вызов Navigation.cs:317 с ref backLayoutHooked | механическая |
| backLayoutHooked = true; | NoButtonPlacement.cs:42 layoutHooked = true; | механическая |
| backButton.LayoutUpdated += (s, e) => UpdatePlateOffsets(); | NoButtonPlacement.cs:43 backButton.LayoutUpdated += (s, e) => updatePlateOffsets(); | механическая |

Переключатель перестроек, внимание п.1: старый switch (old_sl27.cs:153-225) содержал 22 ветки
с одним вызовом Rebuild каждая и default без действий; пустых веток не было. Новая таблица:
словарь ровно из 22 записей (Navigation.cs:52-73), соответствие экран - метод один к одному
(перечислен в таблице выше), default соответствует отсутствию записи, Run молчит
(ScreenRebuilds.cs:31-34). Позиция в Show сохранена: Run стоит после сброса кнопок-аксессоров
(Navigation.cs:169-171) и перед ветвлением строки состояния записи (Navigation.cs:176), как
старый switch (old 153 после old 148-150).

Счёт (п. c): кодовых 75 (уникальных 74), из них механических 75, изменяющих поведение 0.
Ожидание ведущего 74 сходится по уникальным строкам.

## Задача 2: b083ade, T111f8sl26, PreGameChrome.Card.cs

Прогон: old 521, новые файлы 659, missing 46, surplus 184 (совпало с 79e).
Чистых комментариев 9, кодовых строк 37.

| строка MISSING | замена (файл:строка) | класс |
|---|---|---|
| ApplySpeedHighlight(); | PreGameChrome.Card.cs:89 RecordSpeedBand.Highlight(recordSpeedButtons, shownSpeed); | механическая: метод заменён статическим с параметрами, тело то же |
| private void ApplySpeedHighlight() | RecordSpeedBand.cs:44 Highlight(List<(Button Button, double Step)> buttons, double? shownSpeed) | механическая: поле recordSpeedButtons стало параметром, тело совпадает (та же формула MarkTargetSelected) |
| foreach (var (button, step) in recordSpeedButtons) | RecordSpeedBand.cs:47 (in buttons) | механическая |
| foreach (var (stepText, stepSpeed) in RecordSpeedSteps) | RecordSpeedBand.cs:25 (in steps) | механическая |
| SpeedSelected?.Invoke(speed); | RecordSpeedBand.cs:30 speedSelected?.Invoke(speed); делегат-параметр, в вызове Card.cs:199 передан SpeedSelected | механическая |
| SetBand(false, items.ToArray()); | Card.cs:199 SetBand(false, RecordSpeedBand.Items(RecordSpeedSteps, shownSpeed, SpeedSelected)); сборка items перенесена в Items (RecordSpeedBand.cs:24-41), состав BandItem тот же: 4 ступени, «Ракурс», «Старт» | механическая |
| var index = TakesOrder.IndexOf(takes, takeCurrent); (3 раза) | RecordCardRow.cs:47, 64, 81 TakesOrder.IndexOf(takes, current) | механическая: поле takeCurrent стало параметром current |
| rowItems.Add(new BandItem(string.Empty, null, TakeLabel())); | RecordCardRow.cs:52 TakeLabel(takes, current, layoutHeight) | механическая |
| ApplyTakeSteps(); | Card.cs:220 RecordCardRow.ApplySteps(takes, takeCurrent, takePrevButton, takeNextButton) | механическая |
| private TextBlock TakeLabel() | RecordCardRow.cs:79 private static TextBlock TakeLabel(IReadOnlyList<RecordEntry> takes, RecordEntry? current, double layoutHeight) | механическая |
| : RecordCardTexts.TakeTitle(takeCurrent!, Math.Max(0, index)); | RecordCardRow.cs:85 (current!) | механическая |
| return GameStyle.MakeText(text, 0.028 * LayoutHeight, ...); | RecordCardRow.cs:86 (0.028 * layoutHeight) | механическая |
| private void ApplyTakeSteps() | RecordCardRow.cs:62 ApplySteps(takes, current, prev, next) | механическая |
| takePrevButton.IsEnabled / .Opacity (2 строки) | RecordCardRow.cs:67-68 prev.IsEnabled / prev.Opacity | механическая |
| takeNextButton.IsEnabled / .Opacity (2 строки) | RecordCardRow.cs:73-74 next.IsEnabled / next.Opacity | механическая |
| contentRowLabel = null; (2 раза) | PreviewScreens.cs:36 и 66 setContentRowLabel(null); делегат Card.cs:231 и 240 label => contentRowLabel = label | механическая |
| SetBand(false, (2 раза) | PreviewScreens.cs:40 и 68 setBand(false, делегат Card.cs:231 и 240 SetBand | механическая |
| 0.026 * LayoutHeight, | PreviewScreens.cs:45 (0.026 * layoutHeight,) | механическая |
| question.Margin = new Thickness(0.05 * LayoutHeight, ...) | PreviewScreens.cs:50 (0.05 * layoutHeight) | механическая |
| 0.03 * LayoutHeight, | PreviewScreens.cs:73 (0.03 * layoutHeight,) | механическая |
| Padding = new Thickness(0.05 * LayoutHeight x4) | PreviewScreens.cs:82 (0.05 * layoutHeight x4) | механическая |
| recordCard = GameStyle.MakePlate(); | RecordInfoCard.cs:47 var card = GameStyle.MakePlate(); плюс return card (RecordInfoCard.cs:52) и присваивание полю Card.cs:303 recordCard = RecordInfoCard.Card(...) | механическая: локальная переменная вместо поля, поле у хозяина сохранено |
| recordCard.Padding = new Thickness(24); | RecordInfoCard.cs:48 card.Padding | механическая |
| recordCard.HorizontalAlignment = HorizontalAlignment.Center; | RecordInfoCard.cs:49 card.HorizontalAlignment | механическая |
| recordCard.MaxWidth = 1.02 * height; | RecordInfoCard.cs:50 card.MaxWidth | механическая |
| recordCard.Child = column; | RecordInfoCard.cs:51 card.Child | механическая |
| var height = LayoutHeight; | параметр double height у RecordInfoCard.Card, вызов Card.cs:303 передаёт LayoutHeight | механическая |
| if (contentRowElements.Count > 0) | RecordInfoCard.cs:67 if (contentRowCount > 0) | механическая |
| recordCard.Margin = new Thickness(0, Math.Max(0.0, 0.518 * height - ContentFieldTop()), 0, 0); | RecordInfoCard.cs:70 (минус contentFieldTop); вызов Card.cs:316 RecordInfoCard.UpdateGeometry(recordCard, LayoutHeight, contentRowElements.Count, ContentFieldTop()) | механическая: вызов метода заменён параметром |

Строка состояния записи, внимание п.2: не переносилась. UpdateRecordStatusLine и все три
вызова остались в PreGameChrome.Card.cs (вызовы 144, 167, 193, определение 246), текст
совпадает со старым (old_sl26.cs:153, 176, 202).

Счёт (п. c): кодовых 37, из них механических 37, изменяющих поведение 0.

## Задача 3: 2ea7e15, T111f8sl25, PreGameChrome.Profiles.cs

Прогон: old 919, новые файлы 1289, missing 76, surplus 446 (совпало с 79e).
Чистых комментариев 9, кодовых строк 67.

| строка MISSING | замена (файл:строка) | класс |
|---|---|---|
| return (profileState.Profiles.Count + 1 + ProfilesPerPage - 1) / ProfilesPerPage; | ProfilesListScreen.cs:71 (state.Profiles.Count + 1 + profilesPerPage - 1) / profilesPerPage; обёртка PreGameChrome.Profiles.cs:176-179 | механическая: формула та же, поле и константа стали параметрами |
| markedProfileCard = null; | ProfilesListScreen.cs:85 setMarkedProfileCard(null); делегат Profiles.cs:701 value => markedProfileCard = value | механическая |
| var all = profileState.Profiles; | ProfilesListScreen.cs:86 var all = state.Profiles; | механическая |
| var pageCount = (totalItems + ProfilesPerPage - 1) / ProfilesPerPage; (2 раза) | ProfilesListScreen.cs:88 (Rebuild) и 140 (Turn) с profilesPerPage | механическая |
| if (profilesPage >= pageCount) | ProfilesListScreen.cs:89 if (page >= pageCount) | механическая |
| profilesPage = Math.Max(0, pageCount - 1); | ProfilesListScreen.cs:91 page = Math.Max(0, pageCount - 1); поправка возвращена вызывающему и присвоена полю (Profiles.cs:254) | механическая |
| var start = profilesPage * ProfilesPerPage; | ProfilesListScreen.cs:94 page * profilesPerPage | механическая |
| var end = Math.Min(totalItems, start + ProfilesPerPage); | ProfilesListScreen.cs:95 | механическая |
| var selected = profile.Id == profileState.CurrentId; | ProfilesListScreen.cs:100 profile.Id == state.CurrentId | механическая |
| markedProfileCard = profile.Name; | ProfilesListScreen.cs:105 setMarkedProfileCard(profile.Name); | механическая |
| SetBand(pageCount > 1, items.ToArray()); | ProfilesListScreen.cs:114 setBand(pageCount > 1, items.ToArray()); | механическая |
| SetPageIndicator(profilesPage < pageCount - 1, profilesPage > 0, 0.0, 0.0); | ProfilesListScreen.cs:117 setPageIndicator(page < ..., page > 0, ...) | механическая |
| for (var i = 0; i < bandTitles.Count && i < bandButtons.Count; i++) | ProfilesListScreen.cs:118 bandTitles().Count / bandButtons().Count, делегаты-функции | механическая |
| if (name == bandTitles[i]) | ProfilesListScreen.cs:122 bandTitles()[i] | механическая |
| profileCardButtons[name] = bandButtons[i]; | ProfilesListScreen.cs:124 bandButtons()[i] | механическая |
| SetStatusLine("Игроков " ... (2 строки с продолжением) | ProfilesListScreen.cs:130-131 setStatusLine(... state.Current ...) | механическая |
| var totalItems = profileState.Profiles.Count + 1; | ProfilesListScreen.cs:139 var totalItems = state.Profiles.Count + 1; | механическая |
| var page = profilesPage + step; | ProfilesListScreen.cs:141 var next = page + step; | механическая: только имя локальной переменной |
| if (page < 0 || page >= pageCount) | ProfilesListScreen.cs:142-146 if (next < 0 || next >= pageCount) return page; | механическая: за границей возвращается прежняя страница, Rebuild не вызывается |
| profilesPage = page; | присваивание в вызывающем Profiles.cs:260 profilesPage = ProfilesList.Turn(...); внутри Turn возврат Rebuild(state, next, profilesPerPage) | механическая |
| RebuildProfiles(); | ProfilesListScreen.cs:147 return Rebuild(...); обёртки Profiles.cs:254 и 260 | механическая |
| SetBand(false); // полосы нет: поле содержания растянуто (T110y3a) (3 раза) | setBand(false, Array.Empty<BandItem>()); HistoryScreen.cs:71, NextUpScreen.cs:81, MeasuresScreen.cs:61 | механическая: у PreGameChrome один перегруз SetBand(bool paged, params BandItem[]) (PreGameChrome.cs:1195), старый вызов SetBand(false) шёл в тот же метод с пустым массивом |
| var pageCount = (rows.Count + ListRowsPerPage - 1) / ListRowsPerPage; | HistoryScreen.cs:76 (rowsPerPage) | механическая |
| if (historyPage >= pageCount) и historyPage = Math.Max(0, pageCount - 1); | HistoryScreen.cs:77-79 (page), возврат значения, Profiles.cs:344 присваивает | механическая |
| var start / var end (History) | HistoryScreen.cs:82-83 | механическая |
| var card = MakeRowCard(text, "Открыть карточку записи попытки", Targets.RecordOpen(attempt.Seq)); | HistoryScreen.cs:89 makeRowCard(text, ...) | механическая |
| PlaceCardsRow(cards, paged: pageCount > 1); (2 раза) | HistoryScreen.cs:95 и NextUpScreen.cs:103 placeCardsRow(cards, pageCount > 1); именованный аргумент опущен, позиция та же | механическая |
| SetPageIndicator(historyPage < pageCount - 1, historyPage > 0, 0.0, 0.0); | HistoryScreen.cs:96 (page) | механическая |
| SetStatusLine("Попыток " ... (2 строки с продолжением) | HistoryScreen.cs:97-99 setStatusLine(... (page + 1) ...) | механическая |
| var page = historyPage + step; | HistoryScreen.cs:107 var next = page + step; | механическая |
| if (page < 0 || page >= (history.Count + ListRowsPerPage - 1) / ListRowsPerPage) | HistoryScreen.cs:108-111 (next, rowsPerPage) return page; | механическая |
| historyPage = page; и RebuildHistory(); | HistoryScreen.cs:113 return Rebuild(history, next, rowsPerPage); вызывающий Profiles.cs:350 | механическая |
| var pageCount = (recommendations.Count + ListRowsPerPage - 1) / ListRowsPerPage; | NextUpScreen.cs:84 | механическая |
| if (nextUpPage >= pageCount) и nextUpPage = Math.Max(0, pageCount - 1); | NextUpScreen.cs:85-88 (page), Profiles.cs:360 присваивает | механическая |
| var start / var end (NextUp) | NextUpScreen.cs:90-91 | механическая |
| var rowText = HistoryTexts.RecommendRowText(pick, FindDanceRef(pick.Seq)); | NextUpScreen.cs:96 FindDanceRef(catalogRef, pick.Seq); поле recommendCatalog стало параметром, вызов Profiles.cs:360 передаёт recommendCatalog | механическая |
| var card = MakeRowCard(rowText, "Открыть карточку записи танца", Targets.RecommendOpen(pick.Seq)); | NextUpScreen.cs:97 makeRowCard(rowText, ...) | механическая |
| SetPageIndicator(nextUpPage < pageCount - 1, nextUpPage > 0, 0.0, 0.0); | NextUpScreen.cs:104 (page) | механическая |
| RecommendSectionShown?.Invoke(); | NextUpScreen.cs:107 onSectionShown?.Invoke(); делегат Profiles.cs:730 () => RecommendSectionShown?.Invoke() | механическая |
| UpdateNextUpStatusLine(); | NextUpScreen.cs:110 updateStatus(); делегат Profiles.cs:731 UpdateNextUpStatusLine | механическая |
| var page = nextUpPage + step; | NextUpScreen.cs:121 var next = page + step; | механическая |
| if (page < 0 || page >= (recommendations.Count + ListRowsPerPage - 1) / ListRowsPerPage) | NextUpScreen.cs:122-125 (next, rowsPerPage) return page; | механическая |
| nextUpPage = page; и RebuildNextUp(); | NextUpScreen.cs:125 return Rebuild(...); вызывающий Profiles.cs:366 | механическая |
| SetStatusLine("Пока нечего посоветовать: станцуйте любой танец"); | NextUpScreen.cs:136 setStatusLine(...); рекомендации и текст совета стали параметрами UpdateStatusLine (NextUpScreen.cs:133), проверка экрана осталась в обёртке Profiles.cs:372-380 | механическая |
| SetStatusLine(adviceMain + (string.IsNullOrEmpty(adviceNote) ...)); | NextUpScreen.cs:140 setStatusLine(adviceMain + ...) | механическая |
| contentRowLabel = null; (4 раза) | setContentRowLabel(null); ProfilesListScreen.cs:82, HistoryScreen.cs:70, NextUpScreen.cs:80, MeasuresScreen.cs:59; делегаты Profiles.cs:709 и 724 | механическая |
| var selected = selectedProfileId == null ? null : ProfileById(selectedProfileId); | MeasuresScreen.cs:67 (profileById(selectedProfileId), параметр selectedProfileId) | механическая |
| return; (2 раза) | те же досрочные выходы в новых телах: MeasuresScreen.cs:71 (профиля нет), NextUpScreen.cs:137 (пустой список советов), обёртка Profiles.cs:376; выход Turn за границей теперь return page; (ProfilesListScreen.cs:144, HistoryScreen.cs:110, NextUpScreen.cs:122) | механическая |
| private DanceRef? FindDanceRef(string seq) | NextUpScreen.cs:144 FindDanceRef(IReadOnlyList<DanceRef> catalogRef, string seq) | механическая |
| foreach (var dance in recommendCatalog) | NextUpScreen.cs:146 foreach (var dance in catalogRef) | механическая |

Номер страницы, внимание п.3: формула CountPages совпадает с CountProfilesPages при
подстановке state.Profiles.Count и profilesPerPage (ProfilesListScreen.cs:69-71 против
old_sl25.cs:172-175). Листание: Turn считает next, за границей возвращает прежнюю страницу и
Rebuild не вызывает (ProfilesListScreen.cs:141-147, HistoryScreen.cs:107-113,
NextUpScreen.cs:118-125); в границах вызывает Rebuild и возвращает его результат.
Вызывающие только присваивают результат полю (PreGameChrome.Profiles.cs:254, 260, 344, 350,
360, 366). Rebuild сам ограничивает страницу сверху и возвращает поправленное значение
(ProfilesListScreen.cs:89-91, HistoryScreen.cs:77-79, NextUpScreen.cs:85-88), как старый
кламп поля внутри Rebuild (old_sl25.cs:257-262, 415-419, 470-474). Поведение за границей:
старый код оставлял поле без изменения и не перестраивал; новый возвращает прежнюю страницу,
присваивание её же поле не меняет, Rebuild не зовётся. Эквивалентно.

Счёт (п. c): кодовых 67, из них механических 67, изменяющих поведение 0.

## Сторонние находки

Нет. Замечание к числам брифа (не к коду): для задачи 3 число 76 совпадает с полным числом
строк MISSING и включает 9 комментариев, кодовых 67; для задачи 1 число 74 сходится только
по уникальным строкам (75 с учётом дубля тернарника); для задачи 2 указано «около 35»,
фактически 37.

## Итог

Подтверждено: задачи 1 и 2 полностью (инвариант «изменяющих поведение нет» подтверждён на
каждой строке); задача 3 по существу: все 67 кодовых строк MISSING найдены в новых файлах,
все замены механические, поведение не менялось, работа листания эквивалентна старой.

Неверно или неточно: ожидаемое число строк в брифе для задачи 3 (76 это все MISSING, кодовых
67); число для задачи 1 (74 только по уникальным строкам); число для задачи 2 указано как
«около 35», фактически 37.

Пропущено: ничего.

Полный прогон: node split_check.cjs для трёх партий (missing 78 / 46 / 76, совпало с 79e),
dotnet build DanceLab.sln на копии 02c3b96 - без ошибок.
