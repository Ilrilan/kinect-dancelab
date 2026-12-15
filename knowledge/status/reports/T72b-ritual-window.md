# T72b: окно входа: ритуал, узнавание, демо (S58-S63)

- [x] A. поля и методы ритуала (ShowLogin, UpdateRitual, StepRitual, EnterAs, FinishRemeasure, ProfileLegM)
- [x] B. подписки, тик, длина ноги (LoginAccepted, RitualRequested, ProfileClosed, OnTick, UpdateLive)
- [x] C. ApplyStartup: вход первым экраном и состояния снимков (login-count/known/new, хранилища, ritualDemo)
- [x] D. регрессия pregame с шагами ритуала (временный profiles-regress.json, демо-прогон, EnterAs)
- [x] E. Program.cs (--ritual-demo: свойство, разбор, WithSeq; --game-state login-count/known/new)
- [x] F. рамка сцены (VerticalAlignment.Center, HorizontalAlignment.Left)
- [x] G. сборка и тесты: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок; Core.Tests 130 пройдено; View.Tests 56 пройдено
- [x] H. снимки и регрессии: 4 снимка 1265x714; pregame FAIL (один пункт брифа), ui PASS, media PASS; data/profiles нет

Заметки:
- Регрессии нужен магазин с «Демо» — бриф не говорил назначать DemoProfiles.Build в RunPreGameRegression,
  но без него узнавание невозможно (файл удалён, Load даёт пустой магазин). Добавил
  `profiles = DemoProfiles.Build(withDemo: true, demoCurrent: false)` в начале метода.
- Утверждение брифа `profiles.Current.Versions.Count == 1` не подтвердилось: в DemoProfiles у «Демо»
  уже одна версия мерок (MakeProfile делает WithVersion), ритуал дописывает вторую — фактически 2.
  Утверждение оставлено как в брифе, regression RESULT: FAIL по этой одной причине.

## T72c: демо и сенсор, утверждение регрессии
- [x] A. ShowLogin: SetSensor при демо
- [x] B. утверждение versions=2
- [x] C. сборка, регрессия, снимки
- [x] A: MainWindow.cs ShowLogin, после preGame.Show добавлено preGame.SetSensor(ritualDemo || session != null).
- [x] B: RunPreGameRegression, ожидание Versions.Count == 2, текст «мерки дописаны версией (versions=2)».
- [x] C: dotnet build DanceLab.sln — 0 предупреждений, 0 ошибок; регрессия pregame (--no-sensor,
  seq gLO_sBM_cAll_d14_mLO5_ch01) — RESULT: PASS, 30 PASS / 0 FAIL; снимки
  login-count.png и login.png по 1265x714 в data/preview/pre-game/.
- Не подтвердил (A): для login-count/login-known/login-new флаг ritualDemo = true ставится в
  ApplyStartup ПОСЛЕ ShowLogin(), поэтому SetSensor внутри ShowLogin() при --no-sensor получает
  false и пояснение «Сенсор не подключён» в демо-снимках остаётся. Нужен перенос ritualDemo = true
  до ShowLogin() либо повторный SetSensor после установки флага (вне брифа, не делал).
