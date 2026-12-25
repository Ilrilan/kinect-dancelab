// Features/DuoAttemptRunner.cs — ход попытки вдвоём: игрок по стороне и по телу, второй игрок
// пары, старт попытки (закрепление игроков по местам, новый скорер и сброс счёта), живой тик
// двух игроков (места, кадры, сравнения, потери тел), демо-кадр на полу. Сущность вынесена из
// MainWindow.Duo.cs слово в слово (T111f8du1, specs/player/architecture.md, принцип 11);
// данные пары (массив игроков DuoPlayers и места попытки AttemptSlots) живут здесь, окно отдаёт
// их прежним именам переходниками только для чтения; состояние окна сущность читает через узкую
// поверхность IDuoAttemptHost.
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность окна для хода попытки вдвоём (T111f8du1): только члены,
    /// которые читают перенесённые тела (разведка facts-window-members, раздел C2).</summary>
    internal interface IDuoAttemptHost
    {
        /// <summary>Попытка вдвоём в ходу: игра вдвоём и выбраны два игрока.</summary>
        bool DuoAttemptOn();
        /// <summary>Сеанс сенсора: последний кадр (Latest) и поза человека по телу (TryGetUser); null — сенсора нет.</summary>
        PlayerSession? Session { get; }
        /// <summary>Показ без сенсора (opts.NoSensor): тела мест демонстрационные.</summary>
        bool NoSensor { get; }
        /// <summary>Эталонный трек записи.</summary>
        CanonicalTrack? Track { get; }
        /// <summary>Показ (S106, T109o2): оценка не ведётся.</summary>
        bool PreviewMode { get; }
        /// <summary>Поправка пола эталона: демо-кадры стоят на полу (T107f2).</summary>
        double ReferenceGroundShift { get; }
        /// <summary>Отставание правого демо-игрока, секунды (S12, T107e).</summary>
        double DuoDemoLagSec { get; }
        /// <summary>Параметры скорера попытки (те же, что у одиночной игры).</summary>
        ScoringParams AttemptParams { get; }
        /// <summary>Часы трека.</summary>
        double ClockSeconds();
        /// <summary>Тела мест попытки; без сенсора — демонстрационные (trial-duel, раздел 4).</summary>
        List<BodySpot> AttemptBodySpots();
        /// <summary>Тик кода игрока (StepUserBody): поза занятого места идёт игроку этого места.</summary>
        AttemptComparison? StepUserBody(UserBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score);
    }

    /// <summary>Ход попытки вдвоём (trial-duel, раздел 4, T107d): поиск игрока по стороне и по
    /// телу, второй игрок пары, старт попытки (закрепление игроков по местам, каждому новый
    /// скорер и пустой счёт), живой тик двух игроков, демо-кадр на полу. Владелец данных пары:
    /// массив игроков DuoPlayers и места попытки AttemptSlots (T111f8du1).</summary>
    internal sealed class DuoAttemptRunner
    {
        private readonly IDuoAttemptHost host;

        /// <summary>Игроки пары: индекс 0 — левое место, 1 — правое (trial-duel, раздел 4, T107c).</summary>
        internal readonly PlayerRun[] DuoPlayers = { new PlayerRun(), new PlayerRun() };

        /// <summary>Места игроков на попытке (trial-duel, раздел 4 «Ход попытки», T107d): экземпляр
        /// попытки, отдельный от мест входа; стороны и тела закреплены на старте попытки.</summary>
        internal readonly PlayerSlots AttemptSlots = new PlayerSlots();

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public DuoAttemptRunner(IDuoAttemptHost host)
        {
            this.host = host;
        }

        /// <summary>Игрок по стороне места (trial-duel, раздел 4): тот, чья сторона совпала; до
        /// первого закрепления — по индексу (0 — левый, 1 — правый). Стороны игроков закрепляются
        /// на старте попытки (T107d), так что после неё игрок со стороной Left и есть левый.</summary>
        internal PlayerRun PlayerBySide(PlayerSide side)
        {
            foreach (var run in DuoPlayers)
            {
                if (run.Side == side)
                {
                    return run;
                }
            }

            return DuoPlayers[side == PlayerSide.Left ? 0 : 1];
        }

        /// <summary>Кадр демонстрационного игрока на полу (trial-duel, раздел 4 «Демонстрация без
        /// сенсора», T107f2): копия кадра эталона, у корня высота минус поправка пола — призрак
        /// эталона в зоне опущен той же поправкой (SetGroundShift, S32); без неё демонстрационный
        /// игрок висел над полом на 0,156 длины ноги (замер регрессии duo на связке mLO5).
        /// Конструктор CanonicalFrame клонирует
        /// массивы — исходный кадр не меняется; высота корня в метрику не входит, оценка от
        /// поправки не меняется.</summary>
        internal static CanonicalFrame DemoFrameOnFloor(CanonicalFrame frame, double groundShift)
        {
            return new CanonicalFrame(frame.TSec, frame.Bones, frame.BoneValid,
                frame.TorsoLeanRad, frame.TorsoTurnRad, frame.HeadTiltRad,
                frame.RootForward, frame.RootSide, frame.RootHeight - groundShift, frame.HeadingRad,
                frame.TorsoRollRad, frame.TorsoBasis);
        }

        /// <summary>Игрок, чьё тело стоит в данном месте (trial-duel, раздел 4 «Ход попытки», T107d):
        /// совпадение по BodyId из входа; не найден — null.</summary>
        internal PlayerRun? FindPlayerByBody(int? bodyId)
        {
            if (bodyId == null)
            {
                return null;
            }

            foreach (var run in DuoPlayers)
            {
                if (run.BodyId == bodyId.Value)
                {
                    return run;
                }
            }

            return null;
        }

        /// <summary>Второй игрок пары (trial-duel, T107d).</summary>
        internal PlayerRun OtherPlayer(PlayerRun run) => ReferenceEquals(run, DuoPlayers[0]) ? DuoPlayers[1] : DuoPlayers[0];

        /// <summary>
        /// Старт попытки вдвоём с нуля (trial-duel, раздел 4 «Ход попытки», T107d). Игроки
        /// закрепляются по местам: чьё тело (BodyId из входа) в этот момент в левом месте, тот
        /// на эту попытку левый; тела игроков в кадре не найдены и тел два — левым становится
        /// тело с меньшим X (левое место его уже выбрало); найдено одно тело — сторона по знаку
        /// X, второй игрок остаётся без тела. До конца попытки стороны и тела игроков не
        /// меняются. Каждому игроку новый AttemptScorer с теми же параметрами, что у одиночной
        /// игры, пустая оценка, обнулённые накопители покрытия и личный признак «попытка в
        /// ходу», разворот взгляда заново — как RestartFromZero делает для одного.
        /// </summary>
        internal void StartDuoAttempt()
        {
            var views = AttemptSlots.Update(host.AttemptBodySpots(), host.ClockSeconds());
            var left = views[0];
            var right = views[1];

            var leftPlayer = DuoPlayers[0];
            var rightPlayer = DuoPlayers[1];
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

            foreach (var run in DuoPlayers)
            {
                run.Scorer = host.Track != null ? new AttemptScorer(host.Track, host.AttemptParams) : null;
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
        }

        /// <summary>
        /// Тик попытки вдвоём (trial-duel, раздел 4 «Ход попытки» и «Счёт», T107d): тела кадра
        /// (CollectBodySpots, без сенсора — демонстрационные) проходят через места попытки
        /// attemptSlots; поза занятого места (session.TryGetUser) идёт коду игрока этого места
        /// (StepUserBody), оценка обновляется на новый момент времени трека и не на паузе — как
        /// у одиночной игры. Пустое место: игрок не оценивается, призрак не рисуется; центральный
        /// холст ghost в игре вдвоём призрака пользователя не получает.
        /// </summary>
        internal void UpdateLiveDuo(double t)
        {
            var s = host.Session;
            var frame = s?.Latest;
            List<BodySpot> spots;
            long deviceTimeUs = 0;
            var demo = host.NoSensor || s == null;
            if (demo)
            {
                spots = host.AttemptBodySpots();
            }
            else if (frame != null)
            {
                spots = LoginFeature.CollectBodySpots(frame, s!.TrackerId);
                deviceTimeUs = frame.DeviceTimeUs;
            }
            else
            {
                spots = new List<BodySpot>(); // сенсор жив, кадра ещё нет: места пустеют
            }

            var views = AttemptSlots.Update(spots, t);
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
                    var ready = DemoFrameOnFloor(i == 0 ? host.Track!.Sample(t) : host.Track!.Sample(t - host.DuoDemoLagSec),
                        host.ReferenceGroundShift);
                    var comparison = host.StepUserBody(run, t, null, null, ready, 0, run.LegM, out var userFrame,
                        score: !host.PreviewMode); // в показе (S106, T109o2) оценка не ведётся
                    run.LastFrame = userFrame;         // результат тика — зоне игрока (trial-duel, S5, T107e)
                    run.LastComparison = comparison;
                }
                else if (s!.TryGetUser(view.Id!.Value, out var pose, out var lengths))
                {
                    var comparison = host.StepUserBody(run, t, pose, lengths, null, deviceTimeUs, run.LegM, out var userFrame,
                        score: !host.PreviewMode); // в показе (S106, T109o2) оценка не ведётся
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
    }
}
