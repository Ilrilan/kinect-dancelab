# T111f8af1: фича попытки, шаг 1: поза остановки (AttemptStopPoseOps)

Дата: 25.12.2026. Копия: C:/work/dancelab-wt/af1-stoppose. Исходник: tools/player_trial/Features/AttemptFeature.cs (577 строк кода).

## Сделано

- Сущность вынесена: tools/player_trial/Features/AttemptStopPoseOps.cs (96 LOC): internal IAttemptStopPoseHost (16 членов) + internal sealed AttemptStopPoseOps (владелец StopPoseWatcher T111f8c). Тела восьми членов позы остановки переехали из AttemptFeature.cs слово в слово, обращения к данным фичи и окна через хост, показ через IAttemptView (параметр конструктора).
- Фича (tools/player_trial/Features/AttemptFeature.cs, 544 LOC): реализует IAttemptStopPoseHost явно (блок после IAttemptActions по образцу IPlaybackOwner/IRestartOwner); поля stopPose, stopPoseTrackers, stopPoseParams сняты, добавлено поле stopPoseOps с созданием в конструкторе (сигнатура конструктора прежняя); восемь входов оставлены однострочными переходниками с прежними именами (UpdateStopPoseTick, PreviewEndByPose, PauseByStopPose, ResetStopPoseTrackers, RecomputeStopPoseIntervals, InReferenceStopPose, StopPoseIntervals, SetStopPoseIntervals: внутренние и явные IAttemptActions).
- Итоговая поверхность IAttemptStopPoseHost (член: кто реализует во фиче): DuoAttemptOn -> host.DuoAttemptOn; DuoPlayers -> duoPlayers; SoloBody -> soloBody; Track -> track; Paused/FinalShown -> flags; CountdownRemaining -> state; StopPoseDemoFrame -> demoInput.StopPoseDemoFrame; SpeedFactor -> carrierState; ClockSeconds -> host.ClockSeconds; Pos -> Media.Pos; EndPreview -> Media.EndPreview; RestartDiag -> host.RestartDiag; PauseFromStopPose -> playback.PauseFromStopPose; StopPoseStartClock get/set -> state.StopPoseStartClock; EmitStopPoseFired -> flow.Emit(CommandKind.StopPoseFired, номер игрока).
- Новые тесты: tests/DanceLab.View.Tests/AttemptStopPoseOpsTests.cs (165 LOC), 5 фактов: тик без кадра без события и без индикатора; удержание (SetStopPoseHold True 1) и StopPoseFired(0); сброс снимает удержание (состояние трекеров None); интервалы: без трека пусты, по треку со стоп-позой найдены, подстановка регрессий видна; PauseByStopPose ставит отметку отката из часов окна, зовёт PauseFromStopPose, PreviewEndByPose зовёт EndPreview False.
- Механические проверки: moved_check (экземпляры host,game,demoInput,state): перенесённые тела совпали; missing только строки, оставшиеся во фиче (шапка, поля, чужие методы), и объяснённые обращениями через хост (duoPlayers -> host.DuoPlayers, soloBody -> host.SoloBody, track/flags/countdownRemaining/speedFactor -> host, state.StopPoseStartClock -> host.StopPoseStartClock, playback.PauseFromStopPose -> host.PauseFromStopPose, flow.Emit -> host.EmitStopPoseFired, параметры конструктора на одной строке). dead_fwd2: в моих файлах unused 0 (строки не удалялись); единственный unused в чужом LoginFeature.cs:122 (EnterDuo): до задачи, не тронут.
- Размеры (LOC счётчиком проекта): AttemptFeature.cs 577 до -> 544 после (минус 33); AttemptStopPoseOps.cs 96; AttemptStopPoseOpsTests.cs 165. Все в пределах 200.
- Проверка copy_check (второй прогон, после починки факта): сборка без ошибок и предупреждений (build exit 0), четыре строки Passed!:
  - Core: Passed 1087, Skipped 2 (норма);
  - Capture: Passed 93;
  - Voice: Passed 22, Skipped 1 (норма);
  - View: Passed 2204 (2199 прежних + 5 новых фактов), отказов 0; test exit 0.

Ход работы (пополняется):

1. Прочитаны брифы и таблица Г9 разведки; исходник сохранён в .pm/af1.before.cs (76740 байт).
2. Состав сущности «поза остановки» (группа Г9, тело фичи):

   | Метод | Строки файла (до) | Читает | Зовёт |
   |---|---|---|---|
   | UpdateStopPoseTick | 679-713 | DuoAttemptOn, duoPlayers[i].LastFrame, soloBody.LastFrame, track, flags.Paused/FinalShown, countdownRemaining, demoInput.StopPoseDemoFrame, stopPose.TickFrames, stopPoseTrackers.Length, stopPoseParams.HoldSec | stopPose.Update, ResetStopPoseTrackers, flow.Emit(StopPoseFired), game.SetStopPoseHold, GameChrome.StopPoseSecondsLeft |
   | PreviewEndByPose | 719-722 | ClockSeconds | EndPreview |
   | PauseByStopPose | 541-548 | stopPose.HoldStartTrackSec, ClockSeconds, Pos, state.StopPoseStartClock (чтение/запись) | ResetStopPoseTrackers, RestartDiag, playback.PauseFromStopPose |
   | ResetStopPoseTrackers | 729-734 | нет | stopPose.Reset, game.SetStopPoseHold |
   | RecomputeStopPoseIntervals | 740-743 | track, speedFactor | stopPose.RecomputeIntervals |
   | InReferenceStopPose | 747 | нет | stopPose.InReferenceStopPose |
   | StopPoseIntervals / SetStopPoseIntervals | 937-943 (внутренние + явные IAttemptActions) | нет | stopPose.Intervals / stopPose.SetIntervals |

   Плюс личные данные: поле stopPose (StopPoseWatcher) с созданием в конструкторе фичи; поля stopPoseTrackers и stopPoseParams после переноса фиче не нужны.
3. Создан tools/player_trial/Features/AttemptStopPoseOps.cs: internal IAttemptStopPoseHost (16 членов: DuoAttemptOn, DuoPlayers, SoloBody, Track, Paused, FinalShown, CountdownRemaining, StopPoseDemoFrame, SpeedFactor, ClockSeconds, Pos, EndPreview, RestartDiag, PauseFromStopPose, StopPoseStartClock get/set, EmitStopPoseFired) и internal sealed class AttemptStopPoseOps: владелец StopPoseWatcher, тела перенесены слово в слово, обращения через host и game (параметр конструктора).
4. AttemptFeature.cs: реализует IAttemptStopPoseHost явно (блок после IAttemptActions, каждая строка через существующие пересылки, образец IPlaybackOwner/IRestartOwner); поля stopPose, stopPoseTrackers, stopPoseParams сняты, добавлено поле stopPoseOps, создание в конструкторе (параметры конструктора фичи прежние); восемь методов оставлены переходниками с прежними именами и сигнатурами; четыре члена интервалов (внутренние и явные IAttemptActions) переходники к сущности.
5. Публичная поверхность фичи не менялась: окно, тесты и чужие фичи зовут прежние входы.
6. Тесты: tests/DanceLab.View.Tests/AttemptStopPoseOpsTests.cs, 5 фактов на заглушках (хост локальный StubStopPoseOpsHost, вид существующая StubAttemptView, кадр позы StopPoseDemo.Pose): тик без позы без события; удержание и StopPoseFired(0); сброс снимает удержание; интервалы по треку и подстановка; PauseByStopPose/PreviewEndByPose через хост.
7. Механические проверки: moved_check (экземпляры host,game,demoInput,state): перенесённые тела совпали; missing только строки, оставшиеся во фиче (шапка, поля, чужие методы) и объяснённые обращениями через хост (duoPlayers -> host.DuoPlayers, soloBody -> host.SoloBody, track/flags/countdownRemaining -> host.Track/Paused/CountdownRemaining/FinalShown, speedFactor -> host.SpeedFactor, state.StopPoseStartClock -> host.StopPoseStartClock, playback.PauseFromStopPose -> host.PauseFromStopPose, flow.Emit(StopPoseFired) -> host.EmitStopPoseFired, параметры конструктора на одной строке).
8. dead_fwd2: в моих файлах unused 0 (строки не удалялись); единственный unused в чужом LoginFeature.cs:122 (EnterDuo): до задачи, не тронут.
9. Размеры (LOC счётчиком проекта): AttemptFeature.cs 577 до -> 544 после (минус 33); AttemptStopPoseOps.cs 96; AttemptStopPoseOpsTests.cs 125. Оба файла нового кода в пределах 200.

## Неверно или неточно

- Первый полный прогон поймал мою ошибку в факте про интервалы: трек из повторов StopPoseDemo.Pose() не даёт интервала, у демо-кадра TSec = 0, а CanonicalTrack время кадрам не назначает. Факт переписан на синтетический трек с метками времени (минимальный двойник PoseFrame из tests/DanceLab.Core.Tests/StopPoseTests.Helpers.cs, восемь валидных костей, шаг 0,25 с). Второй полный прогон зелёный целиком.
- flow.Emit(StopPoseFired) заменён на член хоста EmitStopPoseFired(int): команду в автомат подаёт фича (так требовал частный бриф «подача события StopPoseFired» и предложение разведки «событие вместо flow.Emit»); строка текста цели прежняя, номер игрока строкой формирует фича.

## Пропущено

Нет: перенос выполнен, тесты добавлены, обе проверки зелёные. AttemptFeature.cs остался 544 LOC (больше 200), но по частному брифу это шаг 1 из семи: дальнейшее дробление не входит в задачу.

## Итог ведущего (первый контур)

- Порог по журналам ведущего (check_log.cjs, метка af1): ошибок 0, предупреждений 0, четыре строки `Passed!`, View 2204 (2199 и 5 новых фактов), отказов 0.
- Дифф фичи прочитан целиком (46 строк добавлено, 77 снято): восемь тел переехали в `AttemptStopPoseOps` слово в слово, обращения к данным фичи и окна идут через `IAttemptStopPoseHost` (16 членов, явные реализации по одной строке, образец `IPlaybackOwner`); три поля (`stopPose`, `stopPoseTrackers`, `stopPoseParams`) сняты; публичная поверхность фичи прежняя, восемь входов остались переходниками.
- Механическое сравнение строк (split_norm.cjs): расхождения только ожидаемые (две строки отметки отката, строка подачи события, две явные реализации интервалов); прочие «не найденные» строки породила таблица замен ведущего на строках, которые не двигались, свёрнуто чтением диффа.
- Новые тесты `AttemptStopPoseOpsTests.cs` (5 фактов) прочитаны: заглушка хоста записывает вызовы, вид: существующая `StubAttemptView`.
- Отступлений исполнителя от брифа нет. Первый полный прогон поймал ошибку в факте про интервалы (трек без меток времени), факт переписан, второй прогон зелёный.
- Размеры: `AttemptFeature.cs` 577 → 544 (минус 33), `AttemptStopPoseOps.cs` 96, тесты 165. Вынос тел даёт мало, пока у фичи остаются переходники и явные реализации поверхностей: до 200 строк фича дойдёт только на шагах 6 и 7 (снятие переходников и перевод зовущих к сущностям).
