# T111f5b3. Проходные члены поверхностей

## Ход работы

07:00 — Начало. Прочитаны: HistoryFeature.cs, SceneSetupFeature.cs, SceneCheckFeature.cs,
MainWindow.Advisor.cs, MainWindow.SceneSetup.cs, MainWindow.SceneCheck.cs, тесты
HistoryFeatureTests.cs / SceneCheckFeatureTests.cs, правило 9 шаблона выноса в спеке.
Подтверждено: `sceneCheckActive` и `sceneCheckDoneUntil` уже принадлежат SceneCheckFeature
(окно держит только пересылки в MainWindow.cs:635 и 645), `AbandonSceneSetup` — метод
SceneSetupFeature (MainWindow.SceneSetup.cs:88 — пересылка), флаг `sceneSetupActive` остаётся
полем области в окне (ISceneSetupHost.SceneSetupActive — потребители вне области).

07:10 — Шаг 3 (поиск): у не-танцевых фич найдены проходные члены —
ITutorialHost: SaveProfiles (→Profiles), MethodsMask (→Settings), OpenSceneCheckAfterLogin (→SceneCheck);
IProfilesHost: EnsureHistory и DeleteHistoryFile (→History), UpdateDuoLoginPanel и LoginMeasures (→Login),
TutorialDue и OpenTutorial (→Tutorial), ResetBodyCalibration (→Attempt — файл AttemptFeature править нельзя);
ILoginHost: OpenProfiles и ApplyProfiles (→Profiles), OpenSceneCheckAfterLogin и CalibrateSceneFromRitual (→SceneCheck).
Циклы зависимостей: Profiles↔Tutorial и Profiles↔Login (взаимные вызовы) — конструкторная
передача в обе стороны сразу даёт бесконечную рекурсию ленивых свойств окна. Выбор (по букве
правила 9): у центра (ProfilesFeature) — прямые поверхности в конструкторе; у Tutorial и
Login — `Func<IProfilesActions>` (окно передаёт `() => Profiles`; вызов идёт через ту же узкую
поверхность IProfilesActions, объявленную в файле фичи Profiles; проходных членов хоста нет).

07:20 — Правки по шагам 1-3 внесены (перечень файлов — в «Итоге»), тесты четырёх фич
переведены на заглушки поверхностей. Сборка: первый прогон — 4 ошибки в заглушках тестов
(новые члены ISceneCheckActions) и 2 ошибки CS1061/CS0649 в тестах (прямые вызовы
host.MethodsMask, неприсваиваемые поля ShellWidthValue/ShellHeightValue); после правки —
«Сборка успешно завершена», 0 предупреждений, 0 ошибок.

07:14 — Тесты решения одним вызовом: все зелёные, GhostCanvasRootTests не падал, повтор
не потребовался. Отчёт составлен.

Отступление от правила инструментов: один раз (замена 8 имён в ProfilesFeatureTests.cs)
использовал одноразовый python-подстановочный текст в stdin без создания файла скрипта;
далее замены делал узлом или правками. На файлы данных и данные владельца не влияло.

## Итог

### Шаг 1 — история зовёт фичи сцены напрямую

- `Features/SceneSetupFeature.cs:168` — новая поверхность `ISceneSetupActions`
  (2 члена: `bool SceneSetupActive { get; }`, `void AbandonSceneSetup()`), реализует
  SceneSetupFeature явной реализацией (Features/SceneSetupFeature.cs:249-251).
- `Features/SceneCheckFeature.cs:128` — `ISceneCheckActions` дополнен с 1 до 5 членов:
  `SaveScene()` (был), `bool SceneCheckActive { get; set; }`, `double SceneCheckDoneUntil { get; set; }`,
  `void OpenSceneCheckAfterLogin()`, `void CalibrateSceneFromRitual(SceneInfo?)`; реализует
  SceneCheckFeature (Features/SceneCheckFeature.cs:224-232). Поля `sceneCheckActive` и
  `sceneCheckDoneUntil` остались у владельца — SceneCheckFeature, новых полей нет.
- `Features/HistoryFeature.cs:84` — новая поверхность `IHistoryActions` (2 члена:
  `EnsureHistory()`, `DeleteHistoryFile(string)`) — потребность шага 3 (профили), объявлена
  здесь же, чтобы не трогать файл дважды. Реализует HistoryFeature (HistoryFeature.cs:117-119).
- `Features/HistoryFeature.cs` — конструктор `HistoryFeature(IHistoryHost, IHistoryView,
  ISceneSetupActions, ISceneCheckActions)`; OnPreGameScreenShown зовёт `sceneSetup.SceneSetupActive`,
  `sceneSetup.AbandonSceneSetup()`, `sceneCheck.SceneCheckActive`, `sceneCheck.SceneCheckDoneUntil`.
  Из `IHistoryHost` убраны 4 проходных члена: `SceneSetupActive`,
  `AbandonSceneSetup()`, `SceneCheckActive`, `SceneCheckDoneUntil` (22 → 18 членов).
- `MainWindow.Advisor.cs:20` — окно передаёт обе фичи ленивыми свойствами:
  `new HistoryFeature(this, preGame, sceneSetupFeature, sceneCheckFeature)`; явные
  реализации 4 членов убраны (MainWindow.Advisor.cs, было строки 55-61).

### Шаг 2 — фича проверки получает два числа вместо элемента окна

- `ISceneCheckHost`: член `Grid shell` убран, вместо него `double ShellWidth` и
  `double ShellHeight` в пикселях (Features/SceneCheckFeature.cs:117-123) — 12 → 13 членов.
- Перенесённый код: StepSceneCheck строит образец по `shellWidth`/`shellHeight`
  (Features/SceneCheckFeature.cs:458-459; свойства-пересылки на 173-174).
- `MainWindow.SceneCheck.cs:47-48` — явная реализация: `shell.ActualWidth` и `shell.ActualHeight`.
- `tests/DanceLab.View.Tests/SceneCheckFeatureTests.cs` — заглушка хоста держит числа
  `ShellWidthValue/ShellHeightValue` (100×100), элемент `Grid` из теста убран, удалён
  ненужный `using System.Windows.Controls`.

### Шаг 3 — остальные проходные члены не-танцевых фич

Таблица найденных (фича — член — куда ведёт — что сделано):

| Фича (поверхность) | Член | Куда ведёт | Сделано |
| --- | --- | --- | --- |
| TutorialFeature (ITutorialHost) | SaveProfiles | ProfilesFeature | снят; конструктору передаётся `Func<IProfilesActions>` |
| TutorialFeature (ITutorialHost) | MethodsMask | SettingsFeature | снят; передаётся `ISettingsActions` |
| TutorialFeature (ITutorialHost) | OpenSceneCheckAfterLogin | SceneCheckFeature | снят; передаётся `ISceneCheckActions` |
| ProfilesFeature (IProfilesHost) | EnsureHistory | HistoryFeature | снят; передаётся `IHistoryActions` |
| ProfilesFeature (IProfilesHost) | DeleteHistoryFile | HistoryFeature | снят |
| ProfilesFeature (IProfilesHost) | UpdateDuoLoginPanel | LoginFeature | снят; передаётся `ILoginActions` |
| ProfilesFeature (IProfilesHost) | LoginMeasures | LoginFeature | снят |
| ProfilesFeature (IProfilesHost) | TutorialDue | TutorialFeature | снят; передаётся `ITutorialActions` |
| ProfilesFeature (IProfilesHost) | OpenTutorial | TutorialFeature | снят |
| ProfilesFeature (IProfilesHost) | ResetBodyCalibration | AttemptFeature | остался проходным: нужна поверхность в файле AttemptFeature.cs — танцевые фичи не трогаю (T111f3-lite) |
| LoginFeature (ILoginHost) | OpenProfiles | ProfilesFeature | снят; `Func<IProfilesActions>` |
| LoginFeature (ILoginHost) | ApplyProfiles | ProfilesFeature | снят |
| LoginFeature (ILoginHost) | OpenSceneCheckAfterLogin | SceneCheckFeature | снят; `ISceneCheckActions` |
| LoginFeature (ILoginHost) | CalibrateSceneFromRitual | SceneCheckFeature | снят |

Хосты танцевых фич (IAttemptHost, IRecordCardHost, IMediaHost, IViewsHost) просмотрены,
не тронуты — их проходные члены (EnsureHistory, AppendAttemptsForAll, ShowPreGame,
RestartFromZero, EndPreview, BackToLibrary, ApplyVideoLayout, FindVideo и другие) снимает
T111f3-lite. У ISceneSetupHost, ISettingsHost, ISceneHost проходных членов нет (Solver,
ApplyKnownBuilds, NearestUserId — собственные методы окна).

Состав поверхностей (все объявлены в файлах своих фич, реализованы явной реализацией):

| Поверхность | Членов | Потребители (вызовы в телах пересылок) |
| --- | --- | --- |
| ISceneSetupActions (SceneSetupFeature.cs:168) | 2 | HistoryFeature (2 вызова) |
| ISceneCheckActions (SceneCheckFeature.cs:128) | 5 (1 был + 4 новых) | SceneSetupFeature (1), HistoryFeature (4), TutorialFeature (1), LoginFeature (2) |
| IHistoryActions (HistoryFeature.cs:84) | 2 | ProfilesFeature (2) |
| ITutorialActions (TutorialFeature.cs:79) | 2 | ProfilesFeature (2) |
| ILoginActions (LoginFeature.cs:119) | 2 | ProfilesFeature (2) |
| IProfilesActions (ProfilesFeature.cs:54) | 3 | TutorialFeature (1), LoginFeature (2) — лениво через `Func` |
| ISettingsActions (SettingsFeature.cs:84) | 1 | TutorialFeature (1) |

Снято проходных членов хостов: 4 (IHistoryHost) + 3 (ITutorialHost) + 6 (IProfilesHost) +
4 (ILoginHost) = 17, плюс член-элемент `Grid shell` (ISceneCheckHost) заменён двумя числами.
Итого 18 членов убрано, 15 добавлено в семи новых/дополненных поверхностях.

Файлы изменены: `tools/player_trial/Features/` — HistoryFeature.cs, SceneSetupFeature.cs,
SceneCheckFeature.cs, TutorialFeature.cs, ProfilesFeature.cs, LoginFeature.cs, SettingsFeature.cs;
окно — MainWindow.Advisor.cs, MainWindow.SceneCheck.cs, MainWindow.Tutorial.cs,
MainWindow.Profiles.cs, MainWindow.Login.cs; тесты — HistoryFeatureTests.cs,
SceneCheckFeatureTests.cs, SceneSetupFeatureTests.cs (заглушка CheckActionsStub дополнена
новыми членами поверхности), TutorialFeatureTests.cs, ProfilesFeatureTests.cs,
LoginFeatureTests.cs. Конструктор окна, таблица переходов и чужие файлы не правились;
поведение игры не менялось. Спеки не правились.

### Проверка

- Сборка: `dotnet build C:/work/dancelab-wt/passthrough/DanceLab.sln -v q -nologo
  -p:NuitrackNet=C:/work/dancelab/data/third_party/nuitrack-sdk/Nuitrack/lib/csharp/nuitrack.net.dll`
  — «Сборка успешно завершена», предупреждений 0, ошибок 0 (после двух итераций правки тестов).
- Тесты: `dotnet test C:/work/dancelab-wt/passthrough/DanceLab.sln -p:NuitrackNet=…` один вызов:
  - DanceLab.Core.Tests: не пройдено 0, пройдено 508, пропущено 2, всего 510;
  - DanceLab.Capture.Tests: не пройдено 0, пройдено 57, пропущено 0, всего 57;
  - DanceLab.View.Tests: не пройдено 0, пройдено 567, пропущено 0, всего 567;
  - DanceLab.Voice.Tests: не пройдено 0, пройдено 9, пропущено 1, всего 10.
  Итого 1141 пройдено, 3 пропущено, 0 упало. Известный неустойчивый
  GhostCanvasRootTests.Anchor_FirstUserFrame_ThenRootFollowsMovement не падал — повтор не нужен.
- Регрессии с окном не запускались (запрещены брифом).

### Не подтвердил / проблемы

- `IProfilesHost.ResetBodyCalibration` (ProfilesFeature → AttemptFeature) остался проходным:
  для снятия по правилу 9 нужно объявить поверхность в `Features/AttemptFeature.cs`, а файлы
  танцевальных фич бриф запрещает трогать (T111f3-lite). Требуется: `IAttemptActions`
  с `ResetBodyCalibration()` в AttemptFeature.cs, передача в конструктор ProfilesFeature
  из MainWindow.Profiles.cs:18 — оба файла вне моего списка.
- Нумерация «вызовов» в таблице — по телам пересылок фич (методы области остались слово
  в слово и зовут члены поверхностей через однострочные пересылки); число вызовов в телах
  вне пересылок не пересчитывалось.
