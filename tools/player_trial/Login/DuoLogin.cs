// Login/DuoLogin.cs — сущность «вход вдвоём» (T111f8k, specs/player/trial-architecture.md,
// задача T111f8, перечень сущностей Features/LoginFeature.cs): состояние мест (последние виды
// и позы мест, смотрители голов мест, демо-мерки мест, часы отсутствия людей) и счёт мест.
// Чистый тип: без вида и окна — результат тика возвращается значением (DuoLoginTick), решение
// об ответе места — значением (DuoLoginAnswers.Decide); показ панели, журнал и действия окна
// остаются во фиче (Features/LoginFeature.cs). Тела перенесены из StepRitualDuo, ApplyDuoAnswer,
// StepDuoHead, AcceptDuoSlot слово в слово; отличия — имена полей и параметров (отчёт T111f8k).
using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;

namespace PlayerTrial
{
    /// <summary>Результат одного тика входа вдвоём: данные, которые StepRitualDuo пишет в поля
    /// окна и фичи и читает показ. Тик возвращает значение с полями; конструктор вместо
    /// инициализатора — поля readonly-структуры только для записи в конструкторе (как StartGateTick).</summary>
    internal readonly struct DuoLoginTick
    {
        public DuoLoginTick(double leaderT, bool switchedSolo, RitualState[] states,
            bool[] justFinished, ProfileMatch[] matches, UserProfile?[] pin,
            bool[] headNod, bool[] headShake, CanonicalFrame? leftFrame, CanonicalFrame? rightFrame,
            IReadOnlyList<SlotView> views)
        {
            LeaderT = leaderT;
            SwitchedSolo = switchedSolo;
            States = states;
            JustFinished = justFinished;
            Matches = matches;
            Pin = pin;
            HeadNod = headNod;
            HeadShake = headShake;
            LeftFrame = leftFrame;
            RightFrame = rightFrame;
            Views = views;
        }

        public readonly double LeaderT;           // → leaderT
        public readonly bool SwitchedSolo;        // тел нет дольше GraceSec: фича зовёт SwitchLoginMode(false) и тик кончается
        public readonly RitualState[] States;     // → duoRitualState[0..1]
        public readonly bool[] JustFinished;      // место завершило счёт на этом тике → duoRitualFinished[i] = true
        public readonly ProfileMatch[] Matches;   // новое совпадение завершившегося места → duoRitualMatch[i]
        public readonly UserProfile?[] Pin;       // узнанный профиль места → duoSlotProfiles[i], duoSoloAsked[i] = false
        public readonly bool[] HeadNod;           // сработавшие кивки мест этого тика (T110aa)
        public readonly bool[] HeadShake;         // сработавшие покачивания мест этого тика (T110aa)
        public readonly CanonicalFrame? LeftFrame;  // → SetRitualSceneDuo
        public readonly CanonicalFrame? RightFrame; // → SetRitualSceneDuo
        public readonly IReadOnlyList<SlotView> Views; // виды мест этого тика → duoLogin.Remember после ответов мест
    }

    /// <summary>Сущность «вход вдвоём» (trial-duel, раздел 4, T107c): раскладка тел по местам
    /// (PlayerSlots окна), счёт каждого места в своём RitualTracker, часы руководителя, пока
    /// на местах нет тел, смотрители голов мест и демо-мерки мест. Не показывает и не решает
    /// ход входа — результат тика возвращает значением.</summary>
    internal sealed class DuoLogin
    {
        /// <summary>Смотрители головы мест входа вдвоём (T110aa, S18): по одному на место,
        /// кивок и покачивание читаются у тела своего места — чужой кивок место не переключает.</summary>
        private readonly HeadAnswerTracker[] duoHead = { new HeadAnswerTracker(), new HeadAnswerTracker() };

        /// <summary>Последние виды мест входа вдвоём (T107c2): строки и кнопки панели можно
        /// пересчитать вне тика (после закрепления профиля, смены режима).</summary>
        private SlotView[] lastDuoViews =
        {
            SlotView.Empty(PlayerSide.Left),
            SlotView.Empty(PlayerSide.Right),
        };

        private readonly Dictionary<int, ReconstructedPose> lastDuoPoses = new Dictionary<int, ReconstructedPose>();

        private double duoLeaderAbsentSec;                     // на входе вдвоём: людей нет, секунды

        /// <summary>Меры входа вдвоём: их читают оставшиеся в окне методы входа (EnterDuo, EnterSolo).</summary>
        internal BodyMeasures?[] DuoRitualMeasures { get; } = { null, null };

        /// <summary>Последний вид места: строка места (DuoLoginText.DuoLineText) читает вне тика.</summary>
        internal SlotView LastView(int side)
        {
            return lastDuoViews[side];
        }

        /// <summary>Последние позы тел мест: строка места (DuoLoginText.DuoLineText) читает вне тика.</summary>
        internal IReadOnlyDictionary<int, ReconstructedPose> LastPoses => lastDuoPoses;

        /// <summary>Сброс входа вдвоём (trial-duel, раздел 4, T107c): мерки мест, смотрители голов
        /// мест и часы отсутствия — с чистого листа.</summary>
        internal void Reset()
        {
            DuoRitualMeasures[0] = null;
            DuoRitualMeasures[1] = null;
            duoHead[0].Reset();
            duoHead[1].Reset();
            duoLeaderAbsentSec = 0;
        }

        /// <summary>
        /// Один шаг входа вдвоём (specs/player/trial-duel.md, раздел 4, T107c): тела кадра
        /// раскладывает PlayerSlots окна (<paramref name="loginSlots"/>); поза тела места идёт
        /// в свой RitualTracker, мерки и узнавание считаются для каждого отдельно. Часы
        /// руководителя общие, идут, пока есть хоть одно тело на местах. Входные собирает
        /// фича: <paramref name="ritualT"/> уже с шагом, spots/poses — тела и позы кадра,
        /// demo и finished — состояние окна; DemoDuoMatch окна подставляется функцией.
        /// </summary>
        internal DuoLoginTick Step(double dt, PlayerSlots loginSlots, double ritualT, double floor,
            List<BodySpot> spots, Dictionary<int, ReconstructedPose> poses, bool demo, double leaderT,
            RitualTracker[] duoRitual, bool[] finished, IReadOnlyList<UserProfile> profiles,
            Func<int, ProfileMatch> demoMatch)
        {
            var views = loginSlots.Update(spots, ritualT);

            // часы руководителя: идут, пока есть хоть одно тело на местах. В живом входе тел нет
            // дольше GraceSec — вход вдвоём выключается (режим выберется по числу людей, T107c2);
            // в демо людей всегда двое, просто обнуляются часы
            if (!views[0].IsOccupied && !views[1].IsOccupied)
            {
                duoLeaderAbsentSec += dt;
                if (demo)
                {
                    if (duoLeaderAbsentSec > RitualTracker.GraceSec)
                    {
                        leaderT = 0;
                    }
                }
                else if (duoLeaderAbsentSec > RitualTracker.GraceSec)
                {
                    return new DuoLoginTick(leaderT, switchedSolo: true,
                        new RitualState[2], new bool[2], new ProfileMatch[2], new UserProfile?[2],
                        new bool[2], new bool[2], null, null, views);
                }
            }
            else
            {
                duoLeaderAbsentSec = 0;
                leaderT += dt;
            }

            var duoHeadNod = new bool[2]; // сработавшие кивки и покачивания мест этого тика (T110aa)
            var duoHeadShake = new bool[2];
            var states = new RitualState[2];
            var justFinished = new bool[2];
            var matches = new ProfileMatch[2];
            var pin = new UserProfile?[2];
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

                states[i] = duoRitual[i].Update(ritualT, pose, floor);
                if ((states[i].Phase == RitualPhase.Done || states[i].Phase == RitualPhase.TimedOut)
                    && !finished[i])
                {
                    justFinished[i] = true;
                    DuoRitualMeasures[i] = states[i].Measures;
                    matches[i] = demo
                        ? demoMatch(i)
                        : states[i].Measures is { IsValid: true } measures
                            ? ProfileMatcher.Match(measures, profiles)
                            : new ProfileMatch(null, 0.0);
                    if (matches[i].Profile != null && matches[i].Similarity >= ProfileMatcher.KnownAt)
                    {
                        // узнан: профиль закрепляется за местом сам, строка называет имя (T107c2);
                        // место сменило состояние — вопрос «войти одному?» снят (T110aa, S21)
                        pin[i] = matches[i].Profile;
                    }
                }
            }

            var leftFrame = DuoLoginText.SlotUserFrame(views[0], poses, floor);
            var rightFrame = DuoLoginText.SlotUserFrame(views[1], poses, floor);

            return new DuoLoginTick(leaderT, switchedSolo: false, states, justFinished, matches, pin,
                duoHeadNod, duoHeadShake, leftFrame, rightFrame, views);
        }

        /// <summary>Запомнить последние виды и позы мест (T107c2): строки и кнопки панели можно
        /// пересчитать вне тика (после закрепления профиля, смены режима). Зовёт обвязка после
        /// цикла ответов мест и перед пересчётом панели — прежний порядок строк тика
        /// (поправка первого контура T111f8k): ответ места внутри тика читает виды
        /// предыдущего тика.</summary>
        internal void Remember(IReadOnlyList<SlotView> views, IReadOnlyDictionary<int, ReconstructedPose> poses)
        {
            lastDuoViews = new[] { views[0], views[1] };
            lastDuoPoses.Clear();
            foreach (var pair in poses)
            {
                lastDuoPoses[pair.Key] = pair.Value;
            }
        }

        /// <summary>Решение ответа «да»/«нет» места входа вдвоём или без места — голос (T110aa,
        /// S18-S23): состояния мест собирает фича, решение принимает DuoLoginAnswers.Decide,
        /// действие исполняют те же методы фичи, что и кнопки места.</summary>
        internal DuoLoginAction Answer(int? place, bool yes, IReadOnlyList<DuoPlaceState> places)
        {
            var side = place == 0 ? PlayerSide.Left : place == 1 ? PlayerSide.Right : (PlayerSide?)null;
            return DuoLoginAnswers.Decide(places, side, yes);
        }

        /// <summary>Один тик смотрителя головы места (T110aa): сработавший кивок — «да» места,
        /// покачивание — «нет».</summary>
        internal (bool Nod, bool Shake) StepDuoHead(int side, double dtSec, ReconstructedPose? pose)
        {
            return duoHead[side].Step(dtSec, pose);
        }

        /// <summary>«Это я» под строкой места (trial-duel, раздел 4, T107c2): предложенный
        /// профиль места — вернуть для закрепления; без совпадения профиля нет (фича тогда
        /// панель не пересчитывает).</summary>
        internal UserProfile? AcceptDuoSlot(PlayerSide side, ProfileMatch[] match)
        {
            return match[side == PlayerSide.Left ? 0 : 1].Profile;
        }
    }
}
