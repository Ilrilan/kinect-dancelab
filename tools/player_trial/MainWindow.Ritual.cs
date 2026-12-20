// MainWindow.Ritual.cs — ритуал входа: StepRitual, панель входа вдвоём.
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

        /// <summary>Один шаг ритуала: человек из сенсора (или демо), отслеживатель, часы руководителя, узнавание,
        /// сцена и блок состояния (S58-S63).</summary>
        private void StepRitual(double dt)
        {
            ritualT += dt;
            ReconstructedPose? pose = null;
            SceneInfo? frameScene = null;
            var hint = string.Empty;
            var floor = ritualDemo ? 0.0 : floorYm;
            if (ritualDemo)
            {
                if (LoginDemoPeople > 1)
                {
                    // зацепка проверок (trial-duel-change, T110z1): двое в демо — как живая ветка
                    // при двух людях (S63): позы нет, счёт одного не идёт, окно зовёт оставить одного
                    hint = "В кадре двое, пусть останется один";
                }
                else
                {
                    pose = ritualDemoStand ? RitualDemo.PoseAt(0.0, ritualLeader) : RitualDemo.PoseAt(leaderT, ritualLeader);
                }
            }
            else
            {
                // нет сессии: причину называет сам экран (заголовок и кнопка «Выбрать профиль»), окно её не дублирует
                var s = session;
                if (s != null)
                {
                    var frame = s.Latest;
                    frameScene = frame?.Scene; // плоскость пола сенсора: ритуал калибрует по ней пол сцены (S111)
                    if (frame != null && frame.Users.Count > 0)
                    {
                        if (frame.Users.Count > 1)
                        {
                            hint = "В кадре двое, пусть останется один";
                        }
                        else
                        {
                            var userId = playerPicker.PlayerId; // игрока ведёт пикер (S131, T131b1), не «ближайший к сенсору»
                            if (userId != null && s.TryGetUser(userId.Value, out var live, out _))
                            {
                                pose = live;
                            }
                        }
                    }
                }
            }

            lastRitualState = ritual.Update(ritualT, pose, floor);
            CanonicalFrame? userFrame = null;
            if (pose != null)
            {
                try
                {
                    userFrame = Canonicalizer.ToCanonical(pose, null, 0.85, floor);
                }
                catch (Exception)
                {
                    userFrame = null;
                }
            }

            // стойка калибрует сцену (specs/player/trial-scene.md, S111, T109s): в фазе стойки и на
            // финише окно запоминает азимут корпуса (heading канонического корня) и корень; в профиль
            // по-прежнему пишутся только мерки
            if ((lastRitualState.Phase == RitualPhase.Settle || lastRitualState.Phase == RitualPhase.Done)
                && pose != null && userFrame != null)
            {
                ritualFacingRad = userFrame.HeadingRad;
                ritualRootPos = RitualRootPosition(pose);
            }

            // часы руководителя (S59, S63): идут, пока человек в кадре (фаза не Waiting);
            // человека нет дольше GraceSec — обнуляются, и счёт начнётся заново с появлением человека
            if (lastRitualState.Phase == RitualPhase.Waiting)
            {
                leaderAbsentSec += dt;
                if (leaderAbsentSec > RitualTracker.GraceSec)
                {
                    leaderT = 0;
                }
            }
            else
            {
                leaderAbsentSec = 0;
                leaderT += dt;
            }

            var (count, caption) = ritualLeader.StepAt(leaderT);
            preGame.SetRitualScene(ritualLeader.PoseAt(leaderT), userFrame, count, caption);
            if (lastRitualState.Phase == RitualPhase.Waiting && hint.Length == 0 && pose != null)
            {
                hint = LegsMissing(pose) ? "Отойдите на шаг назад" : "Войдите в кадр целиком";
            }

            if (lastRitualState.Phase == RitualPhase.TimedOut && hint.Length == 0)
            {
                hint = RitualRestartHint; // ритуал перезапустится сам (S111, T109s)
            }

            if ((lastRitualState.Phase == RitualPhase.Done || lastRitualState.Phase == RitualPhase.TimedOut) && !ritualFinished)
            {
                ritualFinished = true;
                ritualMeasures = lastRitualState.Measures;
                if (lastRitualState.Phase == RitualPhase.Done && remeasureProfileId != null)
                {
                    CalibrateSceneFromRitual(frameScene); // ритуал калибрует сцену и в перезаписи мерок (S111)
                    FinishRemeasure();
                    return;
                }

                if (lastRitualState.Phase == RitualPhase.Done)
                {
                    CalibrateSceneFromRitual(frameScene); // направление, точка игрока и пол — в сцену (S111, T109s)
                }

                // узнавание по меркам состояния: Done — медиана «в стороны», TimedOut — мерки стойки (S60, S63)
                ritualMatch = remeasureProfileId == null && lastRitualState.Measures is { IsValid: true } measures
                    ? ProfileMatcher.Match(measures, profiles.Profiles)
                    : new ProfileMatch(null, 0.0);
                // сходство больше не на экране (specs/player/trial-labels.md, S3, раздел 5): одна строка в журнал окна
                saySink?.Invoke("сходство " + ritualMatch.Similarity.ToString("0.00", CultureInfo.InvariantCulture));
                journal?.Note("event", "узнавание: соло профиль " + (ritualMatch.Profile?.Name ?? "нет")
                    + " сходство " + ritualMatch.Similarity.ToString("0.00", CultureInfo.InvariantCulture)
                    + " → " + (ritualMatch.Profile != null && ritualMatch.Similarity >= ProfileMatcher.KnownAt
                        ? "узнан" : "не узнан")); // решение узнавания (T110ad2, контракт «Явные причины»)
                ritualDoneT = ritualT;
            }

            // приветствие узнанного держится GreetHoldSec, затем вход выполняется сам (S60); «Это я» — сразу
            if (ritualFinished && lastRitualState.Phase == RitualPhase.Done && remeasureProfileId == null
                && ritualMatch.Profile != null && ritualMatch.Similarity >= ProfileMatcher.KnownAt
                && ritualT - ritualDoneT >= GreetHoldSec)
            {
                journal?.Reason("часы: приветствие"); // вход выполняется сам по истечении GreetHoldSec (T110ad4)
                EnterAs(ritualMatch.Profile, ritualMeasures);
                return;
            }

            // таймаут перезапускает ритуал сам через 1,5 секунды (specs/player/trial-scene.md, S111,
            // T109s): Reset и снова Waiting; кнопки «Повторить» на входе больше нет
            if (lastRitualState.Phase == RitualPhase.TimedOut && ritualT - ritualDoneT >= RitualRestartSec)
            {
                ritual.Reset();
                ritualFinished = false;
                ritualMeasures = null;
                ritualMatch = new ProfileMatch(null, 0.0);
                ritualFacingRad = double.NaN;
                ritualRootPos = null;
                leaderT = 0;
                leaderAbsentSec = 0;
                lastRitualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
            }

            preGame.SetRitual(lastRitualState, ritualMatch, hint);
        }


        /// <summary>
        /// Один шаг входа вдвоём (specs/player/trial-duel.md, раздел 4, T107c): тела кадра собирает
        /// CollectBodySpots и раскладывает PlayerSlots; поза тела места идёт в свой RitualTracker,
        /// мерки и узнавание считаются для каждого отдельно. Часы руководителя общие, идут, пока
        /// есть хоть одно тело на местах. Строки «Слева/Справа», прогресс мест и кнопки ведёт
        /// PreGameChrome.SetRitualDuo.
        /// </summary>
        private void StepRitualDuo(double dt)
        {
            preGame.SetLoginDuo(true); // сцена и блок состояния переключаются на вход вдвоём
            ritualT += dt;
            var floor = ritualDemo ? 0.0 : floorYm;
            var spots = new List<BodySpot>();
            var poses = new Dictionary<int, ReconstructedPose>();
            if (ritualDemo)
            {
                // демо: два человека повторяют руководителя (тот же призрак), по одному на сторону
                var demoPose = ritualDemoStand ? RitualDemo.PoseAt(0.0, ritualLeader) : RitualDemo.PoseAt(leaderT, ritualLeader);
                spots.Add(new BodySpot(DuoDemoLeftId, -0.9, 2.5));
                spots.Add(new BodySpot(DuoDemoRightId, 0.9, 2.5));
                poses[DuoDemoLeftId] = demoPose;
                poses[DuoDemoRightId] = demoPose;
            }
            else
            {
                var s = session;
                var frame = s?.Latest;
                if (s != null && frame != null)
                {
                    spots = CollectBodySpots(frame, s.TrackerId);
                    foreach (var u in frame.Users)
                    {
                        if (s.TryGetUser(u.Id, out var live, out _))
                        {
                            poses[u.Id] = live;
                        }
                    }
                }
            }

            var views = loginSlots.Update(spots, ritualT);

            // часы руководителя: идут, пока есть хоть одно тело на местах. В живом входе тел нет
            // дольше GraceSec — вход вдвоём выключается (режим выберется по числу людей, T107c2);
            // в демо людей всегда двое, просто обнуляются часы
            if (!views[0].IsOccupied && !views[1].IsOccupied)
            {
                duoLeaderAbsentSec += dt;
                if (ritualDemo)
                {
                    if (duoLeaderAbsentSec > RitualTracker.GraceSec)
                    {
                        leaderT = 0;
                    }
                }
                else if (duoLeaderAbsentSec > RitualTracker.GraceSec)
                {
                    SwitchLoginMode(toDuo: false);
                    return;
                }
            }
            else
            {
                duoLeaderAbsentSec = 0;
                leaderT += dt;
            }

            var duoHeadNod = new bool[2]; // сработавшие кивки и покачивания мест этого тика (T110aa)
            var duoHeadShake = new bool[2];
            for (var i = 0; i < 2; i++)
            {
                ReconstructedPose? pose = null;
                if (views[i].Id is int bodyId)
                {
                    poses.TryGetValue(bodyId, out pose);
                }

                // голова места отвечает за своё место (T110aa, S18): поза тела места — в
                // смотритель места, чужой кивок место не переключает
                var (nod, shake) = duoHead[i].Step(dt, pose);
                duoHeadNod[i] = nod;
                duoHeadShake[i] = shake;

                duoRitualState[i] = duoRitual[i].Update(ritualT, pose, floor);
                if ((duoRitualState[i].Phase == RitualPhase.Done || duoRitualState[i].Phase == RitualPhase.TimedOut)
                    && !duoRitualFinished[i])
                {
                    duoRitualFinished[i] = true;
                    duoRitualMeasures[i] = duoRitualState[i].Measures;
                    duoRitualMatch[i] = ritualDemo
                        ? DemoDuoMatch(i)
                        : duoRitualState[i].Measures is { IsValid: true } measures
                            ? ProfileMatcher.Match(measures, profiles.Profiles)
                            : new ProfileMatch(null, 0.0);
                    if (duoRitualMatch[i].Profile != null && duoRitualMatch[i].Similarity >= ProfileMatcher.KnownAt)
                    {
                        // узнан: профиль закрепляется за местом сам, строка называет имя (T107c2);
                        // место сменило состояние — вопрос «войти одному?» снят (T110aa, S21)
                        duoSlotProfiles[i] = duoRitualMatch[i].Profile;
                        duoSoloAsked[i] = false;
                    }

                    saySink?.Invoke("сходство " + (i == 0 ? "слева " : "справа ")
                        + duoRitualMatch[i].Similarity.ToString("0.00", CultureInfo.InvariantCulture));
                    journal?.Note("event", "узнавание: " + (i == 0 ? "слева" : "справа")
                        + " профиль " + (duoRitualMatch[i].Profile?.Name ?? "нет")
                        + " сходство " + duoRitualMatch[i].Similarity.ToString("0.00", CultureInfo.InvariantCulture)
                        + " → " + (duoRitualMatch[i].Profile != null && duoRitualMatch[i].Similarity >= ProfileMatcher.KnownAt
                            ? "узнан" : "не узнан")); // решение узнавания места (T110ad2, контракт «Явные причины»)
                }
            }

            // ответы мест исполняются после счёта обоих: действие может переключить экран
            // (EnterDuo, EnterSolo), счёт и панель этого тика уже записаны (T110aa). Если ответ
            // первого места переключил экран или режим (вход выполнен, открыты экраны профилей
            // или карточка создания), ответ второго места в этом же тике исполнять нельзя —
            // иначе двойной EnterDuo или действие по уже сменённому состоянию
            for (var i = 0; i < 2; i++)
            {
                if (preGame.CurrentScreen != PreGameScreen.Login || !preGame.LoginDuoMode)
                {
                    break; // вход уже сменился ответом первого места: второе в этом тике не отвечает
                }

                if (duoHeadNod[i])
                {
                    ApplyDuoAnswer(i, yes: true);
                }

                if (duoHeadShake[i])
                {
                    ApplyDuoAnswer(i, yes: false);
                }
            }

            var (count, caption) = ritualLeader.StepAt(leaderT);
            preGame.SetRitualSceneDuo(
                ritualLeader.PoseAt(leaderT),
                SlotUserFrame(views[0], poses, floor),
                SlotUserFrame(views[1], poses, floor),
                count, caption);

            lastDuoViews = new[] { views[0], views[1] };
            lastDuoPoses.Clear();
            foreach (var pair in poses)
            {
                lastDuoPoses[pair.Key] = pair.Value;
            }

            lastDuoFloor = floor;
            UpdateDuoLoginPanel();
        }


        /// <summary>Блок состояния входа вдвоём (trial-duel, раздел 4, T107c): заголовок, пояснение,
        /// строки мест, кнопки мест по результату счёта и «Играть вдвоём» — только когда за обоими
        /// местами закреплены профили (T107c2). Пересчитывается и вне тика: после закрепления
        /// профиля, смены режима.</summary>
        private void UpdateDuoLoginPanel()
        {
            string heading;
            string note;
            if (!ritualDemo && session == null)
            {
                // без сенсора причину называет сам экран (как в одиночном входе)
                heading = "Сенсор не подключён";
                note = "Выберите профиль, чтобы смотреть треки без оценки. Для оценки подключите сенсор и запустите окно заново";
            }
            else
            {
                heading = "Вход вдвоём: повторяйте за призраком оба";
                // подсказка про ответ головой (T110aa, S25): когда хоть одно место закончило счёт
                note = duoRitualFinished[0] || duoRitualFinished[1]
                    ? "Отвечайте головой за своё место. Кивок — да: это вы, новый профиль, играть вдвоём. Покачивание — нет: выбрать профиль, спросить „войти одному“"
                    : string.Empty;
            }

            preGame.SetRitualDuo(heading, note,
                DuoLineText(0), duoRitualState[0].Progress01, DuoSlotButtonsFor(0),
                DuoLineText(1), duoRitualState[1].Progress01, DuoSlotButtonsFor(1),
                duoSlotProfiles[0] != null && duoSlotProfiles[1] != null);
        }


        /// <summary>Кнопки места по результату счёта (trial-duel, раздел 4, T107c2): до конца счёта
        /// кнопок нет; с закреплённым или узнанным профилем — «Войти одному»; предложение —
        /// «Это я» и «Выбрать профиль»; без узнавания — «Выбрать профиль» и «Новый профиль».</summary>
        private DuoSlotButtons DuoSlotButtonsFor(int side)
        {
            if (!duoRitualFinished[side])
            {
                return DuoSlotButtons.None;
            }

            if (duoSlotProfiles[side] != null)
            {
                return DuoSlotButtons.Solo;
            }

            var match = duoRitualMatch[side];
            if (match.Profile == null)
            {
                return DuoSlotButtons.Choose;
            }

            return match.Similarity >= ProfileMatcher.KnownAt ? DuoSlotButtons.Solo : DuoSlotButtons.Confirm;
        }


        /// <summary>Вид места для правила ответов (T110aa): те же состояния, что у кнопок места
        /// (DuoSlotButtonsFor) — счёт, профиль, предложение, без совпадения.</summary>
        private DuoPlaceKind DuoPlaceKindFor(int side)
        {
            if (!duoRitualFinished[side])
            {
                return DuoPlaceKind.Counting;
            }

            if (duoSlotProfiles[side] != null)
            {
                return DuoPlaceKind.Profile;
            }

            var match = duoRitualMatch[side];
            if (match.Profile == null)
            {
                return DuoPlaceKind.NoMatch;
            }

            return match.Similarity >= ProfileMatcher.KnownAt ? DuoPlaceKind.Profile : DuoPlaceKind.Suggest;
        }


        /// <summary>
        /// Корень позы в системе сенсора, м (S111, T109s): SpineBase/Waist напрямую, иначе середина
        /// бёдер — как считает корень Canonicalizer; суставов корня нет — null.
        /// </summary>
        private static DanceLab.Core.Scene.Vec3? RitualRootPosition(ReconstructedPose pose)
        {
            foreach (var name in new[] { "SpineBase", "Waist", "root" })
            {
                var joint = pose.Find(name);
                if (joint is { Origin: not JointOrigin.Invalid })
                {
                    return new DanceLab.Core.Scene.Vec3(joint.X, joint.Y, joint.Z);
                }
            }

            var hipLeft = pose.Find("HipLeft") ?? pose.Find("LeftHip");
            var hipRight = pose.Find("HipRight") ?? pose.Find("RightHip");
            if (hipLeft is { Origin: not JointOrigin.Invalid } && hipRight is { Origin: not JointOrigin.Invalid })
            {
                return new DanceLab.Core.Scene.Vec3(
                    (hipLeft.X + hipRight.X) / 2.0,
                    (hipLeft.Y + hipRight.Y) / 2.0,
                    (hipLeft.Z + hipRight.Z) / 2.0);
            }

            return null;
        }
    }
}
