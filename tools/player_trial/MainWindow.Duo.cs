// MainWindow.Duo.cs — вход и попытка вдвоём: места, демо-вход, живой ход пары.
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

        /// <summary>Игрок по стороне места (trial-duel, раздел 4): тот, чья сторона совпала; до
        /// первого закрепления — по индексу (0 — левый, 1 — правый). Стороны игроков закрепляются
        /// на старте попытки (T107d), так что после неё игрок со стороной Left и есть левый.</summary>
        private PlayerRun PlayerBySide(PlayerSide side)
        {
            foreach (var run in duoPlayers)
            {
                if (run.Side == side)
                {
                    return run;
                }
            }

            return duoPlayers[side == PlayerSide.Left ? 0 : 1];
        }


        /// <summary>Ответ «да»/«нет» места входа вдвоём или без места — голос (T110aa, S18-S23):
        /// состояния мест собирает окно, решение принимает DuoLoginAnswers.Decide, действие
        /// исполняют те же методы, что и кнопки места. None при показанном вопросе снимает
        /// вопрос (S21).</summary>
        private void ApplyDuoAnswer(int? place, bool yes)
        {
            journal?.Input(yes ? "nod" : "shake", place == 0 ? "место: слева"
                : place == 1 ? "место: справа" : "место: не указано"); // ответ места головой (T110ad2, контракт «Ввод»)
            var places = new[]
            {
                new DuoPlaceState(DuoPlaceKindFor(0), duoSoloAsked[0]),
                new DuoPlaceState(DuoPlaceKindFor(1), duoSoloAsked[1]),
            };
            var side = place == 0 ? PlayerSide.Left : place == 1 ? PlayerSide.Right : (PlayerSide?)null;
            var action = DuoLoginAnswers.Decide(places, side, yes);
            switch (action.Kind)
            {
                case DuoLoginActionKind.PlayDuo:
                    EnterDuo();
                    break;
                case DuoLoginActionKind.EnterSolo:
                    EnterSolo(action.Place!.Value);
                    break;
                case DuoLoginActionKind.AskSolo:
                    duoSoloAsked[action.Place!.Value == PlayerSide.Left ? 0 : 1] = true;
                    UpdateDuoLoginPanel(); // строка места получает текст «войти одному? …» (S21)
                    break;
                case DuoLoginActionKind.AcceptSuggested:
                    AcceptDuoSlot(action.Place!.Value);
                    break;
                case DuoLoginActionKind.ChooseProfile:
                    OpenDuoSlotProfiles(action.Place!.Value);
                    break;
                case DuoLoginActionKind.NewProfile:
                    OpenDuoSlotNewProfile(action.Place!.Value);
                    break;
                default:
                    // «нет» при вопросе снимает вопрос (S21): None несёт место в действии
                    if (action.Place is PlayerSide askedSide && duoSoloAsked[askedSide == PlayerSide.Left ? 0 : 1])
                    {
                        duoSoloAsked[askedSide == PlayerSide.Left ? 0 : 1] = false;
                        UpdateDuoLoginPanel();
                    }

                    break;
            }
        }


        /// <summary>Один тик смотрителя головы места (T110aa): сработавший кивок — «да» места,
        /// покачивание — «нет».</summary>
        private void StepDuoHead(int side, double dtSec, ReconstructedPose? pose)
        {
            var (nod, shake) = duoHead[side].Step(dtSec, pose);
            if (nod)
            {
                ApplyDuoAnswer(side, yes: true);
            }

            if (shake)
            {
                ApplyDuoAnswer(side, yes: false);
            }
        }


        /// <summary>Строка места входа вдвоём (trial-duel, раздел 4, T107c, T107c2): «Слева:/Справа:»,
        /// далее состояние счёта и результат узнавания — имя профиля (закреплённого или узнанного),
        /// «похоже, вы Имя» или просьба выбрать.</summary>
        private string DuoLineText(int side)
        {
            var prefix = side == 0 ? "Слева: " : "Справа: ";
            var state = duoRitualState[side];
            if (duoRitualFinished[side])
            {
                // вопрос «войти одному?» показан в строке места (T110aa, S21): кивок этого места
                // входит одним, повторное покачивание снимает вопрос
                if (duoSoloAsked[side])
                {
                    return prefix + "войти одному? Кивните — да, покачайте — нет";
                }

                var pinned = duoSlotProfiles[side];
                if (pinned != null)
                {
                    return prefix + pinned.Name;
                }

                var match = duoRitualMatch[side];
                if (match.Profile == null)
                {
                    return prefix + "выберите профиль";
                }

                return match.Similarity >= ProfileMatcher.KnownAt
                    ? prefix + match.Profile.Name
                    : prefix + "похоже, вы " + match.Profile.Name;
            }

            var slot = lastDuoViews[side];
            ReconstructedPose? pose = null;
            if (slot.Id is int bodyId)
            {
                lastDuoPoses.TryGetValue(bodyId, out pose);
            }

            if (pose == null)
            {
                return prefix + "встаньте на место";
            }

            if (state.Phase == RitualPhase.Settle)
            {
                return prefix + (LegsMissing(pose) ? "отойдите на шаг назад" : "повторяйте за призраком");
            }

            if (state.Count > 0)
            {
                return prefix + "счёт " + state.Count.ToString(CultureInfo.InvariantCulture) + " из 3";
            }

            return prefix + "повторяйте за призраком";
        }


        /// <summary>Поза тела места в каноническом виде для силуэта сцены (T107c); тела нет — null.</summary>
        private CanonicalFrame? SlotUserFrame(SlotView slot, Dictionary<int, ReconstructedPose> poses, double floor)
        {
            if (!(slot.Id is int bodyId) || !poses.TryGetValue(bodyId, out var pose))
            {
                return null;
            }

            try
            {
                return Canonicalizer.ToCanonical(pose, null, 0.85, floor);
            }
            catch (Exception)
            {
                return null;
            }
        }


        /// <summary>
        /// Тела кадра для PlayerSlots (specs/player/trial-duel.md, раздел 4, T107c): единственное
        /// место окна со знаком горизонтали. X = -Topology.ScreenXSign(trackerId) * x корня — игра
        /// рисует вид от сенсора без зеркала, так что игрок, стоящий слева от напарника, если
        /// смотреть на экран, даёт X меньше; Z — расстояние корня от сенсора.
        /// </summary>
        private static List<BodySpot> CollectBodySpots(SkeletonFrame frame, string trackerId)
        {
            var rootJoint = Topology.Root(trackerId);
            var sign = Topology.ScreenXSign(trackerId);
            var spots = new List<BodySpot>(frame.Users.Count);
            foreach (var u in frame.Users)
            {
                foreach (var j in u.Joints)
                {
                    if (j.Name == rootJoint && !double.IsNaN(j.X) && !double.IsNaN(j.Z))
                    {
                        spots.Add(new BodySpot(u.Id, -sign * j.X, Math.Abs(j.Z)));
                        break;
                    }
                }
            }

            return spots;
        }


        /// <summary>Узнавание демо-входа вдвоём (T107c, T107c2): позы двух демо-людей одинаковы,
        /// мерки дали бы одно совпадение на обе стороны, поэтому слева принудительно «Аня»,
        /// справа — по варианту (duoDemoMatchKind): «Гость», без совпадения или предложение
        /// с сходством между SuggestAt и KnownAt; в живом входе ProfileMatcher работает как обычно.</summary>
        private ProfileMatch DemoDuoMatch(int side)
        {
            var name = side == 0 ? "Аня" : "Гость";
            UserProfile? profile = null;
            foreach (var p in profiles.Profiles)
            {
                if (p.Name == name)
                {
                    profile = p;
                    break;
                }
            }

            if (side == 0)
            {
                return profile != null ? new ProfileMatch(profile, 0.99) : new ProfileMatch(null, 0.0);
            }

            switch (duoDemoMatchKind)
            {
                case DuoDemoMatchKind.RightNoMatch:
                    return new ProfileMatch(null, 0.0);
                case DuoDemoMatchKind.RightSuggest:
                    return profile != null
                        ? new ProfileMatch(profile, (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0)
                        : new ProfileMatch(null, 0.0);
                default:
                    return profile != null ? new ProfileMatch(profile, 0.99) : new ProfileMatch(null, 0.0);
            }
        }


        /// <summary>«Играть вдвоём» (trial-duel, раздел 4, T107c, T107c2): показывается только когда
        /// за обоими местами закреплены профили; duo истина, оба PlayerRun получают профиль и
        /// мерки своего места, шапка называет обоих, мерки правого места дописываются версией
        /// в его профиль — текущим правый не становится (T107c3), левый игрок становится текущим
        /// в хранилище и входит как сегодня — библиотека открывается.</summary>
        private void EnterDuo()
        {
            // закрепления и мерки читаются до ResetDuoLogin: сброс входа их обнуляет
            var left = duoSlotProfiles[0];
            var leftMeasures = duoRitualMeasures[0];
            var right = duoSlotProfiles[1];
            var rightMeasures = duoRitualMeasures[1];
            duo = true;
            playersCount = 2;
            for (var i = 0; i < 2; i++)
            {
                var run = duoPlayers[i];
                run.Side = i == 0 ? PlayerSide.Left : PlayerSide.Right;
                run.ProfileId = duoSlotProfiles[i]?.Id;
                run.Name = duoSlotProfiles[i]?.Name ?? string.Empty;
                run.BodyId = loginSlots.Slots[i].Id;
                run.Measures = duoRitualMeasures[i];
                run.LegM = run.Measures is { IsValid: true } m && m.LegM > 0
                    ? m.LegM
                    : track?.LegLengthM ?? 0.0;
                // счёт и покрытие попытки: попытки ещё не было (заполняет ход попытки, T107d)
                run.Scorer = null;
                run.LastScore = null;
                run.CoverageSum = 0;
                run.CoverageCount = 0;
                run.LostSinceSec = null;
            }

            // мерки правого места дописываются версией в его профиль, как вход одного
            // (trial-duel, раздел 4, T107c3): без мерок его профиль не узнать в следующий раз;
            // текущим правый не становится, список профилей обновляется
            if (right != null && rightMeasures is { IsValid: true })
            {
                var updated = right.WithVersion(rightMeasures);
                var list = profiles.Profiles.Select(p => p.Id == updated.Id ? updated : p).ToList();
                profiles = new ProfileStoreState(list, profiles.CurrentId);
                SaveProfiles();
                preGame.SetProfiles(profiles);
            }

            ResetDuoLogin(); // часы и счёт входа — с чистого листа для возможного возврата на вход
            preGame.SetDuoHeader(true, DuoHeaderText());
            preGame.SetPlayersSwitch(true, playersCount);
            if (left != null)
            {
                EnterAs(left, leftMeasures); // левый игрок входит, как сегодня (S60, S61)
            }
            else
            {
                remeasureProfileId = null;
                preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                ShowPreGame(true);
            }
        }


        /// <summary>«Войти одному» под именем места (trial-duel, раздел 4, T107c, T107c2): вход
        /// одного, как сегодня — закреплённый профиль места входит со своими мерками, без
        /// профиля окно открывает главное меню (S140).</summary>
        private void EnterSolo(PlayerSide side)
        {
            var i = side == PlayerSide.Left ? 0 : 1;
            // закрепление и мерки читаются до ResetDuoLogin: сброс входа их обнуляет
            var profile = duoSlotProfiles[i];
            var measures = duoRitualMeasures[i];
            duo = false;
            playersCount = 1;
            ResetDuoLogin();
            preGame.SetDuoHeader(false, string.Empty);
            preGame.SetPlayersSwitch(false, playersCount);
            if (profile != null)
            {
                EnterAs(profile, measures);
            }
            else
            {
                remeasureProfileId = null;
                preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                ShowPreGame(true);
            }
        }


        /// <summary>«Это я» под строкой места (trial-duel, раздел 4, T107c2): предложенный
        /// профиль закрепляется за местом, кнопки сменяются на «Войти одному».</summary>
        private void AcceptDuoSlot(PlayerSide side)
        {
            var i = side == PlayerSide.Left ? 0 : 1;
            var match = duoRitualMatch[i];
            if (match.Profile == null)
            {
                return;
            }

            duoSlotProfiles[i] = match.Profile;
            duoSoloAsked[i] = false; // место сменило состояние — вопрос «войти одному?» снят (T110aa, S21)
            UpdateDuoLoginPanel();
        }


        /// <summary>«Выбрать профиль» под строкой места (trial-duel, раздел 4, T107c2): экран
        /// профилей, как одноимённая кнопка одиночного входа; выбранный профиль закрепляется
        /// за этим местом (SelectProfile), «Назад» возвращает на вход вдвоём без изменений.</summary>
        private void OpenDuoSlotProfiles(PlayerSide side)
        {
            duoSlotChoosing = side == PlayerSide.Left ? 0 : 1;
            OpenProfiles();
        }


        /// <summary>«Новый профиль» под строкой места (trial-duel, раздел 4, T107c2): карточка
        /// нового профиля, как в одиночном входе; сохранённый профиль закрепляется за местом
        /// (CreateProfile), «Отмена» карточки и возврат — на вход вдвоём (T107c3).</summary>
        private void OpenDuoSlotNewProfile(PlayerSide side)
        {
            duoSlotCreating = side == PlayerSide.Left ? 0 : 1;
            preGame.SetLoginDuoCreateMode(true);
            preGame.OpenNewProfileScreen();
        }


        /// <summary>Выбор числа игроков на карточке записи (trial-duel, раздел 4, T107c): действует
        /// на запуск попытки — 2 попытка вдвоём (экран — T107d), 1 одиночная попытка, как сегодня.</summary>
        private void SetPlayersCount(int count)
        {
            playersCount = count == 2 ? 2 : 1;
            preGame.SetPlayersSwitch(duo, playersCount);
        }


        /// <summary>Текст плашки шапки для игры вдвоём (trial-duel, S2, T107c): «Аня и Михаил».</summary>
        private string DuoHeaderText()
        {
            var left = duoPlayers[0].Name;
            var right = duoPlayers[1].Name;
            if (left.Length == 0)
            {
                return right;
            }

            if (right.Length == 0)
            {
                return left;
            }

            return left + " и " + right;
        }


        /// <summary>Демонстрация вдвоём без сенсора (--players 2, trial-duel, S12, T107c): duo
        /// включён, игроки — «Аня» (слева) и «Гость» (справа) из DemoProfiles, без входа.</summary>
        private void StartDuoDemo()
        {
            duo = true;
            playersCount = 2;
            FillDemoPlayer(0, PlayerSide.Left, profiles.Profiles.FirstOrDefault(p => p.Name == "Аня"));
            FillDemoPlayer(1, PlayerSide.Right, profiles.Profiles.FirstOrDefault(p => p.Name == "Гость"));
            preGame.SetDuoHeader(true, DuoHeaderText());
            preGame.SetPlayersSwitch(true, playersCount);
            preGame.Show(PreGameScreen.Menu); // демо вдвоём стартует в главном меню (S140)
        }


        /// <summary>Заполнение демо-игрока пары из профиля (T107c): сторона, профиль, имя, мерки.</summary>
        private void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile)
        {
            var run = duoPlayers[index];
            run.Side = side;
            run.ProfileId = profile?.Id;
            run.Name = profile?.Name ?? string.Empty;
            run.BodyId = null;
            run.Measures = profile?.Reference is { IsValid: true } m ? m : null;
            run.LegM = profile?.Reference is { IsValid: true } r && r.LegM > 0
                ? r.LegM
                : track?.LegLengthM ?? 0.0;
            run.Scorer = null;
            run.LastScore = null;
            run.CoverageSum = 0;
            run.CoverageCount = 0;
            run.LostSinceSec = null;
            run.LastFrame = null;
            run.LastComparison = null;
        }


        /// <summary>Попытка вдвоём в ходу (trial-duel, раздел 4, T107d): игра вдвоём и выбраны два игрока.</summary>
        private bool DuoAttemptOn() => duo && playersCount == 2;


        /// <summary>Тела кадра для попытки (trial-duel, раздел 4, T107d): сенсор — CollectBodySpots;
        /// без сенсора — демонстрационные тела: левое всегда (идентификатор DuoDemoLeftId, X минус
        /// 0,6 м, Z 2,5 м), правое (X плюс 0,6 м) — когда не убрано, с идентификатором
        /// duoDemoRightBodyId (S12, T107d; управляемость — T107f).</summary>
        private List<BodySpot> AttemptBodySpots()
        {
            var s = session;
            var frame = s?.Latest;
            if (!opts.NoSensor && s != null && frame != null)
            {
                return CollectBodySpots(frame, s.TrackerId);
            }

            var spots = new List<BodySpot> { new BodySpot(DuoDemoLeftId, -0.6, 2.5) };
            if (duoDemoRightBodyId != null)
            {
                spots.Add(new BodySpot(duoDemoRightBodyId.Value, 0.6, 2.5));
            }

            return spots;
        }


        /// <summary>Управление правым демонстрационным телом (trial-duel, S8/S12, T107f): null —
        /// тело убрано (место правого пустеет, подсказка «игрока не видно» через секунду), число —
        /// тело вернулось с этим идентификатором (прежним или новым). Для регрессии потери и
        /// состояния снимка game-duo-lost.</summary>
        private void SetDuoDemoRightBody(int? bodyId)
        {
            duoDemoRightBodyId = bodyId;
        }


        /// <summary>Кадр демонстрационного игрока на полу (trial-duel, раздел 4 «Демонстрация без
        /// сенсора», T107f2): копия кадра эталона, у корня высота минус поправка пола — призрак
        /// эталона в зоне опущен той же поправкой (SetGroundShift, S32); без неё демонстрационный
        /// игрок висел над полом на 0,156 длины ноги (замер регрессии duo на связке mLO5).
        /// Конструктор CanonicalFrame клонирует
        /// массивы — исходный кадр не меняется; высота корня в метрику не входит, оценка от
        /// поправки не меняется.</summary>
        private static CanonicalFrame DemoFrameOnFloor(CanonicalFrame frame, double groundShift)
        {
            return new CanonicalFrame(frame.TSec, frame.Bones, frame.BoneValid,
                frame.TorsoLeanRad, frame.TorsoTurnRad, frame.HeadTiltRad,
                frame.RootForward, frame.RootSide, frame.RootHeight - groundShift, frame.HeadingRad,
                frame.TorsoRollRad, frame.TorsoBasis);
        }


        /// <summary>Игрок, чьё тело стоит в данном месте (trial-duel, раздел 4 «Ход попытки», T107d):
        /// совпадение по BodyId из входа; не найден — null.</summary>
        private PlayerRun? FindPlayerByBody(int? bodyId)
        {
            if (bodyId == null)
            {
                return null;
            }

            foreach (var run in duoPlayers)
            {
                if (run.BodyId == bodyId.Value)
                {
                    return run;
                }
            }

            return null;
        }


        /// <summary>Второй игрок пары (trial-duel, T107d).</summary>
        private PlayerRun OtherPlayer(PlayerRun run) => ReferenceEquals(run, duoPlayers[0]) ? duoPlayers[1] : duoPlayers[0];


        /// <summary>
        /// Старт попытки вдвоём с нуля (trial-duel, раздел 4 «Ход попытки», T107d). Игроки
        /// закрепляются по местам: чьё тело (BodyId из входа) в этот момент в левом месте, тот
        /// на эту попытку левый; тела игроков в кадре не найдены и тел два — левым становится
        /// тело с меньшим X (левое место его уже выбрало); найдено одно тело — сторона по знаку
        /// X, второй игрок остаётся без тела. До конца попытки стороны и тела игроков не
        /// меняются. Каждому игроку новый TrialScorer с теми же параметрами, что у одиночной
        /// игры, пустая оценка, обнулённые накопители покрытия и личный признак «попытка в
        /// ходу», разворот взгляда заново — как RestartFromZero делает для одного.
        /// </summary>
        private void StartDuoAttempt()
        {
            var views = attemptSlots.Update(AttemptBodySpots(), ClockSeconds());
            var left = views[0];
            var right = views[1];

            var leftPlayer = duoPlayers[0];
            var rightPlayer = duoPlayers[1];
            var byLeft = FindPlayerByBody(left.Id);
            if (byLeft != null)
            {
                leftPlayer = byLeft;
                rightPlayer = OtherPlayer(byLeft);
            }
            else if (FindPlayerByBody(right.Id) is PlayerRun byRight)
            {
                // левое место никого не узнало, правое узнало: узнанный остаётся справа
                rightPlayer = byRight;
                leftPlayer = OtherPlayer(byRight);
            }

            leftPlayer.Side = PlayerSide.Left;
            leftPlayer.BodyId = left.Id;
            rightPlayer.Side = PlayerSide.Right;
            rightPlayer.BodyId = right.Id;

            foreach (var run in duoPlayers)
            {
                run.Scorer = track != null ? new TrialScorer(track, trialParams) : null;
                run.LastScore = null;
                run.LastScoredT = double.NaN;
                run.CoverageSum = 0;
                run.CoverageCount = 0;
                run.AttemptOpen = false;
                run.LostSinceSec = null;
                run.LastFrame = null;
                run.LastComparison = null;
                run.Heading.Reset(); // разворот взгляда заново, как userHeading.Reset() у одного
            }

            // оси середины зон — с начала попытки (T107e): до первого кадра игрока — корень эталона
            zoneAxisValid[0] = false;
            zoneAxisValid[1] = false;
            zoneAxisUtc = DateTime.MinValue;
        }


        /// <summary>
        /// Тик попытки вдвоём (trial-duel, раздел 4 «Ход попытки» и «Счёт», T107d): тела кадра
        /// (CollectBodySpots, без сенсора — демонстрационные) проходят через места попытки
        /// attemptSlots; поза занятого места (session.TryGetUser) идёт коду игрока этого места
        /// (StepUserBody), оценка обновляется на новый момент времени трека и не на паузе — как
        /// у одиночной игры. Пустое место: игрок не оценивается, призрак не рисуется; центральный
        /// холст ghost в игре вдвоём призрака пользователя не получает.
        /// </summary>
        private void UpdateLiveDuo(double t)
        {
            var s = session;
            var frame = s?.Latest;
            List<BodySpot> spots;
            long deviceTimeUs = 0;
            var demo = opts.NoSensor || s == null;
            if (demo)
            {
                spots = AttemptBodySpots();
            }
            else if (frame != null)
            {
                spots = CollectBodySpots(frame, s!.TrackerId);
                deviceTimeUs = frame.DeviceTimeUs;
            }
            else
            {
                spots = new List<BodySpot>(); // сенсор жив, кадра ещё нет: места пустеют
            }

            var views = attemptSlots.Update(spots, t);
            for (var i = 0; i < views.Count; i++)
            {
                var view = views[i];
                var run = PlayerBySide(view.Side);
                if (!view.IsOccupied)
                {
                    // пустое место: игрок не оценивается, призрак в зоне не рисуется (T107e);
                    // разворот взгляда начнётся заново при возврате тела (S8, T107f) — как
                    // ResetUserDisplay делает в одиночной игре; потеря — время трека первого
                    // пустого тика (LostSinceSec, T107f2), «Сначала» его обнуляет
                    run.LastFrame = null;
                    run.LastComparison = null;
                    run.Heading.Reset();
                    run.LostSinceSec ??= t;
                    continue;
                }

                run.LostSinceSec = null; // тело места в кадре: потеря закончилась (S8, T107f2)

                if (demo)
                {
                    // демонстрация (S12): левый — кадр эталона в текущий момент, правый — на 2 с
                    // раньше (T107e, контракт уточнён по T107d: при 0,3 с скорер почти догонял и
                    // разница процентов была 1-2 %), так что проценты игроков заметно различаются;
                    // кадр стоит на полу — из высоты корня вычтена поправка пола эталона (T107f2);
                    // готовые канонические кадры напрямую в код игрока
                    var ready = DemoFrameOnFloor(i == 0 ? track!.Sample(t) : track!.Sample(t - DuoDemoLagSec),
                        referenceGroundShift);
                    var comparison = StepUserBody(run, t, null, null, ready, 0, run.LegM, out var userFrame,
                        score: !previewMode); // в показе (S106, T109o2) оценка не ведётся
                    run.LastFrame = userFrame;         // результат тика — зоне игрока (trial-duel, S5, T107e)
                    run.LastComparison = comparison;
                }
                else if (s!.TryGetUser(view.Id!.Value, out var pose, out var lengths))
                {
                    var comparison = StepUserBody(run, t, pose, lengths, null, deviceTimeUs, run.LegM, out var userFrame,
                        score: !previewMode); // в показе (S106, T109o2) оценка не ведётся
                    run.LastFrame = userFrame;
                    run.LastComparison = comparison;
                }
                else
                {
                    run.LastFrame = null;
                    run.LastComparison = null;
                }
            }
        }


        /// <summary>
        /// Раскладка игрового экрана вдвоём (trial-duel, S4, T107e), на каждом тике окна: при
        /// DuoAttemptOn в игровой оформлении вместо сетки views показывается duoViews — три
        /// колонки по DuoLayout.Layout по фактическим размерам области, панели видео и сцены
        /// переносятся в центральную колонку (сцена продолжает вести следящий кадр и даёт зонам
        /// масштаб и пол, видео ложится поверх); иначе всё возвращается в views, как в одиночной
        /// игре. Разделители — по LeftDividerX и RightDividerX из DuoLayout.
        /// </summary>
        private void UpdateDuoLayout()
        {
            var on = DuoAttemptOn() && uiMode == UiMode.Game;
            game.SetDuoScreen(on); // плашка «Совпадение» шапки: вдвоём скрыта, проценты над зонами (S6, T107f)
            if (on)
            {
                if (videoPanel.Parent != duoCenter)
                {
                    views.Children.Remove(videoPanel);
                    views.Children.Remove(ghostPanel);
                    duoCenter.Children.Add(ghostPanel);  // сцена с призраком эталона (низ)
                    duoCenter.Children.Add(videoPanel);  // видео поверх, когда запись с видео
                }

                if (secondViewPanel.Parent != duoCenter)
                {
                    // второй вид в парной игре (S131, S132, T109zg): отдельным ребёнком средней
                    // колонки поверх панели видео — внутри ghostPanel его закрывает непрозрачное
                    // видео; отсюда второй вид виден и у записей с видео, и без
                    ghostPanel.Children.Remove(secondViewPanel);
                    duoCenter.Children.Add(secondViewPanel);
                }

                views.Visibility = Visibility.Collapsed;
                duoViews.Visibility = Visibility.Visible;
                videoPanel.Margin = new Thickness(0); // колонки вплотную, разделитель рисуется поверх
                ghostPanel.Margin = new Thickness(0);
                videoPanel.Visibility = videoOk ? Visibility.Visible : Visibility.Collapsed;
                ghostPanel.Visibility = Visibility.Visible;
            }
            else
            {
                if (videoPanel.Parent == duoCenter)
                {
                    duoCenter.Children.Remove(videoPanel);
                    duoCenter.Children.Remove(ghostPanel);
                    if (secondViewPanel.Parent == duoCenter)
                    {
                        duoCenter.Children.Remove(secondViewPanel);
                    }

                    views.Children.Add(videoPanel);
                    views.Children.Add(ghostPanel);
                }

                if (secondViewPanel.Parent != ghostPanel)
                {
                    // возврат в панель сцены на прежнее место — перед подложкой HUD и оверлеями
                    // отсчёта и итога, чтобы они остались поверх второго вида (T109zb, T109zg)
                    duoCenter.Children.Remove(secondViewPanel); // без ребенка Remove безвреден
                    ghostPanel.Children.Insert(Math.Max(0, ghostPanel.Children.IndexOf(hudPlate)), secondViewPanel);
                }

                duoViews.Visibility = Visibility.Collapsed;
                views.Visibility = Visibility.Visible;
                // поля панелей — как у игрового экрана одиночной игры (SetUiMode)
                var isGame = uiMode == UiMode.Game;
                videoPanel.Margin = new Thickness(isGame ? 0 : 10, 0, isGame ? 6 : 5, isGame ? 0 : 10);
                ghostPanel.Margin = new Thickness(isGame ? 6 : 5, 0, isGame ? 0 : 10, isGame ? 0 : 10);
                ApplyVideoLayout(); // колонки и видимость панелей по наличию видео
                game.SetZoneScore(0, string.Empty, false, 0);
                game.SetZoneScore(1, string.Empty, false, 0);
                zoneGhostLeft.SetUser(null, null);
                zoneGhostRight.SetUser(null, null);
            }

            if (duoViews.Visibility == Visibility.Visible && duoDividerLayer.ActualWidth > 0)
            {
                var rects = DuoLayout.Layout(duoViews.ActualWidth, duoViews.ActualHeight);
                Canvas.SetLeft(duoLeftDivider, rects.LeftDividerX);
                Canvas.SetLeft(duoRightDivider, rects.RightDividerX);
                duoLeftDivider.Height = duoDividerLayer.ActualHeight;
                duoRightDivider.Height = duoDividerLayer.ActualHeight;
            }
        }


        /// <summary>
        /// Зоны игрового экрана вдвоём (trial-duel, S5, T107e), на каждом тике окна. Каждой зоне:
        /// бледный призрак эталона (непрозрачность 0.35) и призрак игрока с краской отклонений, как
        /// в одиночной игре; линия пола — та же, что у центрального холста (сдвигается на сдвиг
        /// верха холста зоны). Вид статичный SetStaticView: ось середины выбирается так, чтобы
        /// сглаженный корень игрока оказался в середине зоны, масштаб — ZoneProjection.ZoneScale
        /// по высотам холстов зоны и центра (призрак целиком под строкой имени, T107f). Ось и
        /// масштаб считает слой вида (ZoneProjection.AxisCenterX, T107f). До первого кадра игрока
        /// ось середины — корень эталона (cx = zoneWidth/2).
        /// </summary>
        private void UpdateZones(double t)
        {
            if (!DuoAttemptOn() || track == null)
            {
                zoneGhostLeft.SetUser(null, null);
                zoneGhostRight.SetUser(null, null);
                game.SetZoneLost(0, false); // в одиночной игре подсказок зон нет (S8, T107f)
                game.SetZoneLost(1, false);
                return;
            }

            var reference = track.Sample(t);
            var scale = ghost.ScalePxPerM;     // масштаб и пол центрального холста (T107e)
            var floorScreenY = ghost.FloorScreenY;
            var refRoot = GhostCanvas.RootOf(reference, ghostLen);
            zoneGhostLeft.SetLengths(ghostLen); // пропорции зон — как у центрального призрака
            zoneGhostRight.SetLengths(ghostLen);
            zoneGhostLeft.SetReference(reference);
            zoneGhostRight.SetReference(reference);

            // шаг сглаживания осей по реальному времени между тиками (окно около секунды)
            var now = DateTime.UtcNow;
            var dt = zoneAxisUtc == DateTime.MinValue
                ? 0.0
                : Math.Min(0.2, (now - zoneAxisUtc).TotalSeconds);
            zoneAxisUtc = now;

            UpdateZoneSide(zoneGhostLeft, 0, PlayerSide.Left, refRoot, scale, floorScreenY, dt, t);
            UpdateZoneSide(zoneGhostRight, 1, PlayerSide.Right, refRoot, scale, floorScreenY, dt, t);
        }


        /// <summary>Тик одной зоны (T107e): сглаживание оси середины по кадру игрока, статичный
        /// вид и строка «имя NN%» над зоной; кадра игрока нет — призрак игрока не рисуется,
        /// ось замирает (до первого кадра — корень эталона). Ось и масштаб зоны — только через
        /// ZoneProjection слоя вида (trial-duel, Contract 2, T107f); масштаб — ZoneScale по
        /// высотам холстов зоны и центра, линия пола — центра со сдвигом. Тела игрока нет дольше
        /// секунды — подсказка «игрока не видно» по LostSinceSec игрока (S8, T107f2).</summary>
        private void UpdateZoneSide(GhostCanvas zoneGhost, int index, PlayerSide side,
            GhostVec refRoot, double scale, double floorScreenY, double dt, double t)
        {
            var zoneWidth = zoneGhost.ActualWidth;
            if (zoneWidth < 50 || double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0)
            {
                return; // зона ещё не разложилась или масштаб центра не готов
            }

            // линия пола зоны: та же линия, что у центра, минус сдвиг верха холста зоны
            // (строка «имя NN%» над холстом) относительно верха центрального холста
            var floor = floorScreenY;
            try
            {
                var zoneTop = zoneGhost.TranslatePoint(new Point(0, 0), mainArea).Y;
                var centerTop = ghost.TranslatePoint(new Point(0, 0), mainArea).Y;
                floor = floorScreenY - (zoneTop - centerTop);
            }
            catch (Exception)
            {
                // холсты ещё не в дереве: пол без сдвига, зона догонит на следующем тике
            }

            // масштаб зоны: масштаб центра, уменьшенный во столько раз, во сколько холст зоны
            // ниже холста центра, но не больше масштаба центра (S5, T107f)
            var zoneScale = ZoneProjection.ZoneScale(scale, zoneGhost.ActualHeight, ghost.ActualHeight);

            var run = PlayerBySide(side);
            if (run.LastFrame is CanonicalFrame frame)
            {
                var root = GhostCanvas.RootOf(frame, ghostLen);
                zoneAxisM[index] = zoneAxisValid[index]
                    ? zoneAxisM[index] + ((root.X - zoneAxisM[index]) * (1.0 - Math.Exp(-dt / ZoneSmoothWindowSec)))
                    : root.X;
                zoneAxisValid[index] = true;

                // центр зоны: корень игрока в середине — ось считает слой вида
                var frame2 = new ZoneFrame(scale, floor, zoneAxisM[index], root.Z, refRoot.X, refRoot.Z);
                var centerScreenX = ZoneProjection.AxisCenterX(frame2, zoneWidth);

                // краска отклонений с тем же гейтом покрытия, что в одиночной игре
                var deviation = run.LastComparison is TrialComparison comparison && CoverageOk(comparison)
                    ? comparison.BoneDeviationRad
                    : null;
                zoneGhost.SetUser(frame, deviation);
                zoneGhost.SetStaticView(zoneScale, floor, centerScreenX);
            }
            else
            {
                zoneGhost.SetUser(null, null);
                // ось середины: сглаженное положение игрока (замирает без тела), до первого
                // кадра — корень эталона, то есть середина зоны; глубины игрока нет — корень
                // эталона и по Z, множитель перспективы 1
                var frame2 = new ZoneFrame(scale, floor,
                    zoneAxisValid[index] ? zoneAxisM[index] : refRoot.X, refRoot.Z, refRoot.X, refRoot.Z);
                var centerScreenX = ZoneProjection.AxisCenterX(frame2, zoneWidth);
                zoneGhost.SetStaticView(zoneScale, floor, centerScreenX);
            }

            // подсказка «игрока не видно»: тело игрока отсутствует дольше секунды (S8, T107f2);
            // LostSinceSec — время трека первого пустого тика с начала попытки: время пустоты
            // места EmptySinceSec переживает «Сначала», по нему подсказка запаздывала
            game.SetZoneLost(index, run.LostSinceSec != null && (t - run.LostSinceSec.Value) > DuoLostHintSec);

            var score = run.LastScore;
            game.SetZoneScore(index, run.Name, score != null, score?.Running01 ?? 0);
        }


        /// <summary>Демо-хранилище для снимка record-duo (T107c): текущий — «Аня», левый игрок.</summary>
        private static ProfileStoreState DuoDemoProfiles()
        {
            var demo = DemoProfiles.Build(withDemo: false, demoCurrent: false);
            foreach (var p in demo.Profiles)
            {
                if (p.Name == "Аня")
                {
                    return new ProfileStoreState(demo.Profiles, p.Id);
                }
            }

            return demo;
        }


        /// <summary>Вход выполнен (S60, S61): мерки дописываются версией, профиль становится текущим, библиотека открывается.</summary>
        private void EnterAs(UserProfile profile, BodyMeasures? measures)
        {
            var updated = profile.WithLastUsed(DateTime.UtcNow);
            if (measures is { IsValid: true })
            {
                updated = updated.WithVersion(measures);
            }

            var list = profiles.Profiles.Select(p => p.Id == updated.Id ? updated : p).ToList();
            profiles = new ProfileStoreState(list, updated.Id);
            remeasureProfileId = null;
            ApplyProfiles(openLibrary: true);
            OpenSceneCheckAfterLogin(); // быстрая проверка сцены после входа (S114, T109s)
        }


        /// <summary>Перезапись мерок профиля (S67): версия дописывается, возврат на экран профиля.</summary>
        private void FinishRemeasure()
        {
            var id = remeasureProfileId;
            var measures = ritualMeasures;
            remeasureProfileId = null;
            if (id != null && measures is { IsValid: true })
            {
                var list = profiles.Profiles.Select(p => p.Id == id ? p.WithVersion(measures) : p).ToList();
                profiles = new ProfileStoreState(list, profiles.CurrentId);
                ApplyProfiles(openLibrary: false);
            }

            preGame.Show(PreGameScreen.Profile);
        }


        /// <summary>Длина ноги до собственной калибровки (S61): из текущего профиля, иначе из эталона.</summary>
        private double ProfileLegM()
        {
            var reference = profiles.Current?.Reference;
            return reference is { IsValid: true } && reference.LegM > 0 ? reference.LegM : track!.LegLengthM;
        }


        /// <summary>Мерки входа для профиля, созданного или выбранного из списка со входа после ритуала (S61); иначе null.</summary>
        private BodyMeasures? LoginMeasures()
        {
            return preGame.ProfileReturnScreen == PreGameScreen.Login && ritualFinished && ritualMeasures is { IsValid: true }
                ? ritualMeasures
                : null;
        }


        /// <summary>Голова на месте, а лодыжки нет: человек стоит слишком близко, ног не видно (S63).</summary>
        private static bool LegsMissing(ReconstructedPose pose)
        {
            var head = pose.Find("Head");
            var ankleLeft = pose.Find("AnkleLeft");
            var ankleRight = pose.Find("AnkleRight");
            return head != null && head.Origin != JointOrigin.Invalid
                && (ankleLeft == null || ankleRight == null
                    || ankleLeft.Origin == JointOrigin.Invalid || ankleRight.Origin == JointOrigin.Invalid);
        }
    }
}
