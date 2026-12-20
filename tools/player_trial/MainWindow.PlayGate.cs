// MainWindow.PlayGate.cs — ожидание позы: пауза позой (stop pose) и гейт старта.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>
        /// Тик распознавания позы остановки (S101): пока трек идёт (не пауза, не отсчёт, не итоговая
        /// карточка), каждый тик кормит StopPoseTracker кадром игрока — тем же каноническим кадром,
        /// что идёт в оценку (UserBody.LastFrame из StepUserBody); реальное время тика копится здесь
        /// (удержание не зависит от скорости трека). В игре вдвоём по трекеру на игрока, срабатывание
        /// любого ставит паузу. На отрезках, где позу держит сам эталон (интервалы StopPoseSearch.Find,
        /// пересчитываются при загрузке записи и смене скорости, контракт «Замер по каталогу»), Update
        /// не зовётся: игрок, верно повторяющий эталон, не прерывает танец. Вне идущего трека
        /// распознавание стоит и трекеры сбрасываются: пауза, отсчёт и итог позу не держат.
        /// </summary>
        private void UpdateStopPoseTick(double t)
        {
            var now = DateTime.UtcNow;
            var dt = stopPoseLastTickUtc == DateTime.MinValue ? 0.0 : (now - stopPoseLastTickUtc).TotalSeconds;
            stopPoseLastTickUtc = now;
            stopPoseWallSec += Math.Max(0.0, Math.Min(0.1, dt)); // как TutorialDt: тик не больше 0,1 с

            if (track == null || paused || countdownRemaining > 0 || finalShown)
            {
                ResetStopPoseTrackers(); // поза ничего не делает вне идущего трека (S101)
                return;
            }

            if (InReferenceStopPose(t))
            {
                ResetStopPoseTrackers(); // позу держит сам эталон: распознавание на отрезке не работает
                return;
            }

            var demo = stopPoseDemoFrame;
            var duoAttempt = DuoAttemptOn();
            if (duoAttempt)
            {
                for (var i = 0; i < stopPoseTrackers.Length && i < duoPlayers.Length; i++)
                {
                    if (stopPoseTrackers[i].Update(stopPoseWallSec, t, demo ?? duoPlayers[i].LastFrame) == StopPoseState.Fired)
                    {
                        FireStopPose(i); // срабатывание любого игрока ставит паузу (S101)
                        return;
                    }
                }
            }
            else if (stopPoseTrackers[0].Update(stopPoseWallSec, t, demo ?? soloBody.LastFrame) == StopPoseState.Fired)
            {
                FireStopPose(0);
            }

            // Индикатор позы остановки (S107, trial-dance-flow.md, T110p): хотя бы один трекер
            // в Holding — плашка с числом секунд; в игре вдвоём число — у игрока с наибольшим
            // HeldSec. Состояние и число берутся у трекера, здесь не пересчитываются.
            var leader = stopPoseTrackers[0];
            if (duoAttempt)
            {
                for (var i = 1; i < stopPoseTrackers.Length && i < duoPlayers.Length; i++)
                {
                    if (stopPoseTrackers[i].HeldSec > leader.HeldSec)
                    {
                        leader = stopPoseTrackers[i];
                    }
                }
            }

            if (leader.State == StopPoseState.Holding)
            {
                game.SetStopPoseHold(true, GameChrome.StopPoseSecondsLeft(leader.HeldSec, stopPoseParams.HoldSec));
            }
            else
            {
                game.SetStopPoseHold(false, 0);
            }
        }


        /// <summary>Срабатывание позы остановки (S101, S102): часы трека на начало позы запоминаются
        /// в отметку отката, трек ставится на паузу с меню паузы тем же путём, что клавиша и кнопка.</summary>
        private void FireStopPose(int playerIndex)
        {
            journal?.Reason("поза остановки танца"); // пауза не от ввода (T110ad2, контракт «Явные причины»)
            if (previewMode)
            {
                EndPreview(done: false, sec: ClockSeconds()); // поза остановки останавливает показ (S106, T109o2)
                return;
            }

            var tracker = stopPoseTrackers[playerIndex];
            stopPoseStartClock = double.IsNaN(tracker.HoldStartTrackSec) ? ClockSeconds() : tracker.HoldStartTrackSec;
            stopPoseRollback = true;
            ResetStopPoseTrackers(); // Fired держится до Reset: пауза уже поставлена, удержание начинается заново
            RestartDiag("поза-остановки", "clock=" + Pos() + "s начало_позы="
                + stopPoseStartClock.ToString("0.000", CultureInfo.InvariantCulture));
            TogglePlay(fromStopPose: true);
        }


        /// <summary>Сброс всех трекеров позы остановки: удержание и срабатывание начинаются заново.
        /// Индикатор позы прячется тем же сбросом: пауза, отсчёт, итоговая карточка, ожидание
        /// начальной позы, показ, срабатывание и загрузка записи зовут этот сброс (S107, T110p).</summary>
        private void ResetStopPoseTrackers()
        {
            for (var i = 0; i < stopPoseTrackers.Length; i++)
            {
                stopPoseTrackers[i].Reset();
            }

            game.SetStopPoseHold(false, 0);
        }


        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи: считаются при
        /// загрузке записи и при смене скорости (контракт «Замер по каталогу»); порог удержания
        /// масштабируется скоростью внутри Find.</summary>
        private void RecomputeStopPoseIntervals()
        {
            stopPoseIntervals = track == null
                ? Array.Empty<(double FromSec, double ToSec)>()
                : StopPoseSearch.Find(track, stopPoseParams, speedFactor);
        }


        /// <summary>Часы трека внутри эталонного интервала позы: распознавание на отрезке не работает.</summary>
        private bool InReferenceStopPose(double t)
        {
            for (var i = 0; i < stopPoseIntervals.Count; i++)
            {
                if (t >= stopPoseIntervals[i].FromSec && t <= stopPoseIntervals[i].ToSec)
                {
                    return true;
                }
            }

            return false;
        }


        /// <summary>Ожидание начальной позы включается, когда есть сенсорная сессия; синтетический
        /// кадр startGateDemoFrame — суррогат сенсора для регрессии и снимков (как
        /// stopPoseDemoFrame), startGateSessionDemo — суррогат сессии без человека в кадре
        /// (регрессия ui: ожидание открыто, подсказка «Войдите в кадр целиком», T109zg).</summary>
        private bool StartGateWanted() => session != null || startGateSessionDemo || startGateDemoFrame != null;


        /// <summary>Удержание «встал» начинается заново у каждого игрока.</summary>
        private void ResetStartGateHold()
        {
            for (var i = 0; i < startGateReadySince.Length; i++)
            {
                startGateReadySince[i] = null;
            }
        }


        /// <summary>Что не совпадает у кадра игрока с начальной позой (S105): конечности, у которых
        /// хоть одна кость отклоняется больше мёртвой зоны, не больше трёх имён, в порядке словаря.</summary>
        private List<string> StartGateMismatchedLimbs(TrialComparison comparison)
        {
            var names = new List<string>();
            foreach (var (name, bones) in StartGateLimbs)
            {
                foreach (var bone in bones)
                {
                    if (comparison.BoneDeviationRad[bone] > trialParams.DeadZone)
                    {
                        names.Add(name);
                        break;
                    }
                }

                if (names.Count >= 3)
                {
                    break;
                }
            }

            return names;
        }


        /// <summary>
        /// Тик ожидания начальной позы (S104-S105): на каждом тике окно сравнивает кадр каждого
        /// игрока (UserBody.LastFrame из UpdateLive; без сенсора — синтетический кадр
        /// startGateDemoFrame) с позой track.Sample(0). «Встал»: MeanDeviationRad не больше
        /// мёртвой зоны TrialParams.DeadZone и покрытие не меньше минимума (CoverageOk),
        /// непрерывно не меньше времени удержания из настроек (правило удержаний, T110v,
        /// specs/player/trial-settings.md, T110ae2), у каждого игрока; тогда ожидание
        /// закрывается и идёт обычный отсчёт попытки (по его конце RestartFromZero пускает
        /// трек с нуля). Человека нет в кадре — надпись «Войдите в кадр целиком»; иначе —
        /// имена конечностей с отклонением больше мёртвой зоны, не больше трёх. Полосу
        /// удержания ведёт SetStartGateProgress: доля — время, которое условие держится,
        /// к времени удержания из настроек. Экран ожидания рисует GameChrome (надпись,
        /// подсказка, полоса), целей жеста он не создаёт.
        /// </summary>
        private void UpdateStartGateTick()
        {
            if (!startGate || track == null)
            {
                return;
            }

            var start = track.Sample(0);
            var now = DateTime.UtcNow;
            var demo = startGateDemoFrame;
            var hints = new List<string>();
            var allReady = true;
            if (DuoAttemptOn())
            {
                for (var i = 0; i < duoPlayers.Length; i++)
                {
                    allReady &= StartGatePlayerReady(demo ?? duoPlayers[i].LastFrame, start, now, i, duoPlayers[i].Name, hints);
                }
            }
            else
            {
                allReady = StartGatePlayerReady(demo ?? soloBody.LastFrame, start, now, 0, null, hints);
            }

            game.SetStartGateHint(string.Join(Environment.NewLine, hints));
            game.ShowStartGate(true); // надпись и подсказка живут, пока идёт ожидание
            if (!allReady)
            {
                game.SetStartGateProgress(0); // условие пропало: заполнения нет (T110v)
                return;
            }

            // условие держится у всех: отсчитываем от самого позднего начала удержания
            var heldSec = (now - startGateReadySince.Where(s => s.HasValue).Max()!.Value).TotalSeconds;
            game.SetStartGateProgress(heldSec / tuning.HoldSec); // доля удержания, предел 0..1 ставит GameChrome (T110v)
            if (heldSec >= tuning.HoldSec)
            {
                startGate = false; // условие выполнено: обычный отсчёт попытки (S104), по его конце RestartFromZero
                game.ShowStartGate(false);
                ResetStartGateHold();
                if (!mediaOk)
                {
                    fallbackClock.Restart(); // часы резерва снова с нуля: отсчёт после ожидания без скачка времени (T109zg)
                }

                RestartAttemptCountdown();
            }
        }


        /// <summary>Состояние одного игрока в ожидании (S104-S105): сравнение с Sample(0), счёт
        /// непрерывного удержания с нуля; строка подсказки игрока идёт в hints. false — ещё не встал.
        /// Условие «встал» — только среднее и покрытие (S104); несовпадение отдельной конечности
        /// подсказкой не мешает удержанию, если среднее в мёртвой зоне.</summary>
        private bool StartGatePlayerReady(CanonicalFrame? frame, CanonicalFrame start, DateTime now,
            int index, string? name, List<string> hints)
        {
            string Prefix() => name == null ? string.Empty : name + ": ";
            if (frame == null)
            {
                startGateReadySince[index] = null;
                hints.Add(Prefix() + StartGateNoPersonHint);
                return false;
            }

            var comparison = TrialComparer.Compare(start, frame);
            if (!CoverageOk(comparison))
            {
                // валидных костей меньше минимума: игрока видно не целиком (S105)
                startGateReadySince[index] = null;
                hints.Add(Prefix() + StartGateNoPersonHint);
                return false;
            }

            var limbs = StartGateMismatchedLimbs(comparison);
            if (limbs.Count > 0)
            {
                hints.Add(Prefix() + string.Join(", ", limbs)); // подсказка костью за костью (S105)
            }

            if (comparison.MeanDeviationRad > trialParams.DeadZone)
            {
                startGateReadySince[index] = null; // условие нарушено: удержание с нуля (S104)
                return false;
            }

            startGateReadySince[index] ??= now; // непрерывное удержание: нарушение выше сбрасывает
            return true;
        }
    }
}
