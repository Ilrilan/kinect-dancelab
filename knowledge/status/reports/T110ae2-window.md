# T110ae2 и T110ae3 настройки: окно и экран

## Ход работы

- (старт) Спека specs/player/trial-settings.md (разделы «Окно» и «Экран»), факты T110ae-facts.md (В, Г, Д, Е) прочитаны; карта MainWindow/PreGameChrome/Program собрана грепами.
- Правки: SceneSetupShowAccept (NeedHoldSec), RitualDemo (перегрузка PoseAt с наставником), PreGameChrome (экран Settings, события, SetTuning, аксессоры, сброс аксессоров в Show — замечание критика T110ac-6), MainWindow (tuning/tuningPath, конструктор, ApplyTuning, подписки, все потребители, снимок settings, покачивание), Program.cs (состояние settings), duo-строка «адресата два».
- Тесты: новые SettingsScreenTests (2 факта), факт NeedHoldSec в SceneSetupShowAcceptTests, строка Settings в GestureHeadTests.HeadAnswer_ByScreens, RitualDemoTests переведён на PoseAt(t, Leader) (число фактов прежнее).
- Сборка 0/0. Первый прогон View: 3 отказа — тесты раскладки ждали 5 кнопок меню, по спеке полоса заполнена до шести (T110ae3); пересчитал по StripMath (шесть слотов: поля 0,046 H = 35,88, X 35.88/246.39/456.90/667.41/877.92/1088.43, целей с плашкой 7) — LayoutFitsTests (2), LayoutBandTests (1). Повтор View 291/0.
- 14:50 полный прогон: Core 423, Capture 55, View 291, Voice 9+1 пропуск — отказов 0. Сборка 0/0.

## Итог

Сборка 0 ошибок, 0 предупреждений. Тесты: View 288 → 291 (+3: SettingsScreenTests 2, NeedHoldSec 1), отказов 0; Core 423 (RitualDemoTests поправлен без изменения числа), Capture 55, Voice 9 + 1 пропуск — не изменились, отказов 0.

Таблица потребителей удержания (после правки):

| Потребитель | Файл | Строка | Что подано |
|---|---|---|---|
| Чтение при старте (S4/S6) | MainWindow.cs | 1232-1249 | `tuning = TuningStore.Load(tuningPath)`; путь — `TuningStore.DefaultPath` или `data/preview/tuning-demo.json` (регрессии/снимки); затем создание всех потребителей |
| Общий `StopPoseParams` (трекеры обучения и танца, кольцо, поиск) | MainWindow.cs | 1241, 8532, 8579, 9635 | `stopPoseParams.HoldSec = tuning.HoldSec`; трекеры `new StopPoseTracker(stopPoseParams)`; кольцо `StopPoseSecondsLeft(…, stopPoseParams.HoldSec)`; `StopPoseSearch.Find(track, stopPoseParams, …)` |
| Приёмники показа точки (полная настройка и быстрая проверка) | MainWindow.cs | 1242-1243, 9633-9634 | `sceneSetupAccept.NeedHoldSec = tuning.HoldSec`, `sceneCheckAccept.NeedHoldSec = tuning.HoldSec` (свойство, накопленные секунды сохраняются) |
| Трекеры ритуала (одиночный и два места) | MainWindow.cs | 1244-1245, 9638-9643 | `new RitualTracker(tuning.HoldSec)`, пересоздаются в ApplyTuning при смене значения |
| Наставник ритуала (один экземпляр) | MainWindow.cs | 1249, 4871, 6336-6337, 6530-6532, 9646 | поле `ritualLeader = new RitualLeader(tuning.HoldSec)`, пересоздаётся в ApplyTuning; PoseAt/StepAt из поля; `RitualDemo.PoseAt(t, ritualLeader)` — демо в темпе настройки |
| Пределы демо-ритуала | MainWindow.cs | 378-379, 3443, 3596 | `RitualDemoLimitSec` — свойство от `ritualLeader.DurationSec + tuning.HoldSec + …`, считается при обращении |
| Стартовые ворота (начальная поза) | MainWindow.cs | 8697-8698 | прогресс `heldSec / tuning.HoldSec`, срабатывание `heldSec >= tuning.HoldSec` |
| Обучение «Наведение» | MainWindow.cs | 5735 | `tutorialPointSec >= tuning.HoldSec` |
| Обучение и танец «Остановка» | MainWindow.cs | 1247 (tutorialStopTracker), 1246 (stopPoseTrackers) | общий `stopPoseParams` |
| Листание у края | MainWindow.cs | 1248, 9636 | `new EdgePager(tuning.HoldSec, PageEdgeZone)`; ApplyTuning обновляет `edgePager.HoldSec` (чтение на каждом шаге) |
| Экран «Настройки» | PreGameChrome.cs | SetTuning/RebuildSettings | `preGame.SetTuning(tuning)` из ApplyTuning; значение «N,N с» |
| Файл (S4) | MainWindow.cs | ApplyTuning (9629-9663) | `TuningStore.Save(tuningPath, tuning)`; ошибка — SetStatus, игру не ломает |

Экран: `PreGameScreen.Settings`; главное меню — шестая кнопка «Настройки» (полоса заполнена до предела шести, тесты раскладки пересчитаны: поля 0,046 H, X по StripMath.Slots(6)); события `SettingsRequested`, `SettingsHoldStepRequested(-1/+1)`; `SetTuning`; аксессоры `SettingsHoldValueText` («2,5 с» — запятая, один знак), `SettingsMinusButton`, `SettingsPlusButton`, `MenuSettingsButton`; HeadAnswer = (null, → меню); «‹ Главное» и покачивание ведут в меню; `sceneSetupDoneButton`/кнопки настроек сбрасываются в Show (критик T110ac-6); снимок `--game-state settings` (Program.cs PreGameShotStates + комментарий).

Не делал (по брифу): регрессии RunPregame/Duo/Ui и их шаги (кроме одной строки «адресата два», заданной брифом) — задача T110ae4. Комментарии регрессий с именами удалённых констант (MainWindow 12449, 13109-13227, 14140, 14697; GameChrome 1622; PreGameChrome 1545) не тронуты — тексты шагов T110ae4; вхождений в коде нет.
