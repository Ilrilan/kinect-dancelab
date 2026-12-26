# T111f12b: значение скорости переходит к владельцу-фиче

Дата: 2026-12-26

## Сделано

- tools/player/Features/IRecordCardHost.cs: сняты члены SpeedValue и SpeedSlider, добавлена операция `void ShowSpeed(double value, string text)` с докстрингом (показ скорости T111f12b).
- tools/player/Features/RecordCardSpeed.cs: сняты шимы speedValue и speedSlider; OnSpeedChanged заменён на `internal void SetSpeed(double value)`: округление до 0,1, зажим 0,2 … 2,0, при равном текущему speedFactor сразу выход (идемпотентность гасит эхо показа в ползок), затем speedFactor = v, `host.ShowSpeed(v, "x" + v.ToString("0.0", CultureInfo.InvariantCulture))` и прежнее тело без изменений (SetSpeed игроков, SpeedRatio носителей и второго вида, часы, сброс защиты часов, RecomputeStopPoseIntervals, ApplySpeedSound). Комментарий шапки и докстринг переписаны.
- tools/player/Features/RecordCardFeature.cs: обёртка заменена на `internal void SetSpeed(double value) => speed.SetSpeed(value);`, комментарий переписан.
- tools/player/MainWindow.Card.cs: OnSpeedChanged теперь `recordCard.SetSpeed(debugPanel.SpeedSlider.Value)` с комментарием (вход ползка, WindowChromeSetup; пересылка со значением придёт задачей T111f12d); сняты реализации IRecordCardHost.SpeedValue и IRecordCardHost.SpeedSlider; добавлена `void IRecordCardHost.ShowSpeed(double value, string text)`, пишет в debugPanel.SpeedSlider.Value и debugPanel.SpeedValue.Text, без флагов защиты.
- tools/player/MainWindow.Flow.Record.cs: StepSpeed и SetSpeed узла зовут `recordCard.SetSpeed(...)` вместо записи в ползок; докстринги члена узла, StepSpeed и SetSpeed переписаны.
- tests/DanceLab.View.Tests/RecordCardSpeedTests.Fakes.cs: сняты реализации SpeedValue и SpeedSlider заглушки, добавлен public ShowSpeed (пишет SpeedSliderValue.Value и SpeedValueBlock.Text) со счётчиком ShowSpeedCalls.
- tests/DanceLab.View.Tests/RecordCardStartTests.Fakes.cs и RecordCardFeatureTests.Helpers.cs: то же в заглушках SplitHost и StubHost, без счётчика.
- tests/DanceLab.View.Tests/RecordCardSpeedTests.cs: все факты переведены на `speed.SetSpeed(X)`, имена фактов OnSpeedChanged_ переименованы в SetSpeed_; три новых факта: повторный SetSpeed(1.5) даёт ShowSpeedCalls 1; одиночный SetSpeed(1.5) даёт 1 вызов, подпись x1.5 и значение ползка-записи 1,5; SetSpeed(1.0) на старте даёт ShowSpeedCalls 0.
- tests/DanceLab.View.Tests/RecordCardFeatureTests.Navigation.cs: факт переведён на `feature.SetSpeed(1.5)` с ожиданиями x1.5 / SetSpeed 1.5 / SetRate 1.5.
- Прогон: `bash /c/work/dancelab/.pm/copy_test.sh f12b f12b1 view Tests`: сборка Build succeeded, 0 Warning(s), 0 Error(s); `Passed!  - Failed:     0, Passed:  2511, Skipped:     0, Total:  2511` (2508 прежних фактов плюс 3 новых).
- Размеры (locfile, строк кода без комментариев): IRecordCardHost 83, RecordCardSpeed 96, RecordCardFeature 137, MainWindow.Card 121, MainWindow.Flow.Record 152, RecordCardSpeedTests 136, RecordCardSpeedTests.Fakes 166, RecordCardStartTests.Fakes 186, RecordCardFeatureTests.Helpers 148, RecordCardFeatureTests.Navigation 54; все до 200.
- git status --short: изменены перечисленные 10 файлов, плюс новый файл отчёта; коммитов нет.

## Неверно или неточно

- Два факта в прежнем виде не воспроизводимы из-за идемпотентности: вызов с дефолтным значением 1.0 при стартовом speedFactor 1.0 теперь выходит сразу и не зовёт RecomputeStopPoseIntervals и ApplySpeedSound. Факт RecordCardSpeedTests.SetSpeed_RecomputesIntervalsAndAppliesSound и факт RecordCardFeatureTests.Navigation переведены на значение 1.5; смысл каждого сохранён (проверка составных действий смены скорости).

## Пропущено

- Ничего из брифа не пропущено. Замечание вне объёма задачи: комментарий DebugPanelView.cs:143 ещё упоминает OnSpeedChanged; файл по брифу не трогал (принадлежит задаче T111f12d). Подписка WindowChromeSetup.cs осталась рабочей: её вызов OnSpeedChanged окна читает ползок и пересылает значение в SetSpeed фичи.
