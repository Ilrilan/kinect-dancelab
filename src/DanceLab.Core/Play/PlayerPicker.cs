using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;

namespace DanceLab.Core.Play
{
    /// <summary>Человек в кадре (specs/player/trial-scene-players.md, «Ядро», редакция 3):
    /// идентификатор трекера, глубина корневого сустава, боковое смещение и высота корня
    /// (в системе сенсора, вверх) в метрах и мерки человека по кадру. Null или невалидные
    /// мерки — в кадре не хватает суставов.</summary>
    public readonly struct PersonAt
    {
        public PersonAt(int id, double depthM, double x, double y, BodyMeasures? measures)
        {
            Id = id;
            DepthM = depthM;
            X = x;
            Y = y;
            Measures = measures;
        }

        /// <summary>Постоянный идентификатор человека от сенсора, живёт между кадрами.</summary>
        public int Id { get; }

        /// <summary>Глубина корневого сустава, метры.</summary>
        public double DepthM { get; }

        /// <summary>Боковое смещение, метры.</summary>
        public double X { get; }

        /// <summary>Высота корня в системе сенсора (вверх), метры.</summary>
        public double Y { get; }

        /// <summary>Мерки человека по кадру; null или невалидные — суставов не хватило.</summary>
        public BodyMeasures? Measures { get; }
    }

    /// <summary>
    /// Выбор игрока — единственный владелец решения, кто игрок, кто второй, потеряны ли они
    /// и не стоит ли в центре новичок (specs/player/trial-scene-players.md, «Ядро»).
    /// Чистый класс: без окна, устройств, файлов и событий; время входит аргументом. Кадры
    /// подаются по одному через Update. Известные сложения (ноль, один или два набора
    /// мерок) задаёт игра методом SetKnownBuilds после выбора профилей и ритуала. Когда
    /// сложения заданы, игрок и второй игрок опознаются только по совпадению мерок:
    /// медиана валидных мерок человека за BuildCompareSec против известного сложения,
    /// ProfileMatcher.Similarity не меньше PlayerBuildMatchAt (кто узнан на входе, тот
    /// и совпал в игре); не совпавшие люди игрой не замечаются, где бы ни стояли. Каждый
    /// держится, пока он в кадре; пропуск не дольше PlayerLostSec ничего не меняет; дольше —
    /// потеря (PlayerLost / DuoLost), игра ждёт вернувшегося совпавшего. Пока игрока нет,
    /// человек, не совпадающий со сложениями, стоящий в центре зоны (|X| не больше
    /// CenterHalfWidthM) дольше NewcomerSec, — новичок (NewcomerId), игра возвращает его
    /// в начало. Когда сложения не заданы (вход, ритуал): игрок — ближайший к сенсору
    /// человек в зоне (|X| не больше ZoneHalfWidthM), непрерывно PlayerEnterSec; держится,
    /// пока в кадре; потерян — снова берёт ближайшего в зоне. Кандидат на второго — другой
    /// человек не дальше игрока чем на DuoMaxGapM по глубине, непрерывно DuoEnterSec.
    /// Время идёт вперёд по аргументу; если tSec меньше прошлого вызова (перемотка) —
    /// сброс наблюдений, равный Reset: известные сложения остаются, их меняет только
    /// SetKnownBuilds. Без этого перемотка незаметно перевела бы пикер на правило входа
    /// «ближайший в зоне», и посторонний мог бы стать игроком.
    /// </summary>
    public sealed class PlayerPicker
    {
        /// <summary>Свой не виден дольше этого времени — потерян, игра ждёт (с).</summary>
        public const double PlayerLostSec = 1.5;

        /// <summary>Половина ширины зоны входа по боковому смещению (м).</summary>
        public const double ZoneHalfWidthM = 0.80;

        /// <summary>Половина ширины центра зоны, где ищут новичка (м).</summary>
        public const double CenterHalfWidthM = 0.60;

        /// <summary>Сколько непрерывно стоять в центре, чтобы стать новичком (с).</summary>
        public const double NewcomerSec = 5.0;

        /// <summary>Насколько ниже последнего места ещё считается стоящим (м).</summary>
        public const double PlayerStandTolM = 0.25;

        /// <summary>Окно валидных мерок человека для сравнения со сложением (с).</summary>
        public const double BuildCompareSec = 1.0;

        /// <summary>Сходство мерок со сложением, с которого человек совпал: то же число,
        /// что ProfileMatcher.KnownAt — кто узнан на входе, тот и совпал в игре.</summary>
        public const double PlayerBuildMatchAt = ProfileMatcher.KnownAt;

        /// <summary>Сколько непрерывно нужно стоять в зоне на входе, чтобы стать игроком (с).</summary>
        public const double PlayerEnterSec = 2.0;

        /// <summary>Насколько по глубине кандидат на второго может отставать от игрока (м).</summary>
        public const double DuoMaxGapM = 0.8;

        /// <summary>Сколько непрерывно нужно стоять рядом, чтобы стать кандидатом на второго (с).</summary>
        public const double DuoEnterSec = 1.0;

        /// <summary>Наблюдение мерок одного человека: время кадра и валидные мерки.</summary>
        private readonly struct Sample
        {
            public Sample(double tSec, BodyMeasures measures)
            {
                TSec = tSec;
                Measures = measures;
            }

            /// <summary>Время кадра, секунды.</summary>
            public double TSec { get; }

            /// <summary>Валидные мерки кадра.</summary>
            public BodyMeasures Measures { get; }
        }

        /// <summary>Состояние одного слота — игрока или второго игрока.</summary>
        private sealed class Slot
        {
            /// <summary>Идентификатор человека слота; пуст — слота нет (потерян или ещё не найден).</summary>
            public int? Id;

            /// <summary>Слот был и потерян: игра ждёт.</summary>
            public bool Lost;

            /// <summary>Время последнего кадра, где человек слота был виден.</summary>
            public double LastSeenSec;

            /// <summary>Последнее место человека слота (по последнему кадру, где он был виден).</summary>
            public PersonAt Place;

            /// <summary>Место уже видено (есть с чем сравнивать высоту).</summary>
            public bool HasPlace;

            /// <summary>С какого времени человека нет; якорь допуска на потерю.</summary>
            public double? MissingSince;
        }

        /// <summary>Окно наблюдения мерок одного человека: начало текущего наблюдения
        /// и последние BuildCompareSec валидных замеров.</summary>
        private sealed class WindowState
        {
            /// <summary>Время первого валидного замера текущего наблюдения; NaN — наблюдений нет.</summary>
            public double FirstSec = double.NaN;

            /// <summary>Последние валидные замеры (не старше BuildCompareSec).</summary>
            public readonly List<Sample> Samples = new List<Sample>();
        }

        private readonly Slot _player = new Slot();
        private readonly Slot _duo = new Slot();

        // Известные сложения, заданные игрой; пустой список — вход (сложения не заданы).
        // Меняются только SetKnownBuilds; Reset и перемотка времени их не трогают.
        private IReadOnlyList<BodyMeasures> _builds = Array.Empty<BodyMeasures>();

        // Вход: счёт ближайшего в зоне и кандидата на второго.
        private int? _enterId;
        private double _enterSinceSec;
        private int? _duoEnterId;
        private double _duoEnterSinceSec;

        // Новичок: человек в центре и время начала его непрерывного стояния.
        private int? _newcomerCandidate;
        private double _newcomerSinceSec;
        private int? _newcomerId;

        // Окна валидных мерок по людям: идентификатор — последние BuildCompareSec наблюдений.
        private readonly Dictionary<int, WindowState> _windows = new Dictionary<int, WindowState>();

        private double _lastTSec;
        private bool _hasTime;

        /// <summary>Игрок; пуст — игрока нет (на входе ещё не выбран или потерян).</summary>
        public int? PlayerId => _player.Id;

        /// <summary>Второй игрок (сложения заданы) или кандидат на второго (вход); пуст — нет.</summary>
        public int? DuoId => _duo.Id;

        /// <summary>Сложения заданы, а игрока нет дольше PlayerLostSec: игра ждёт.</summary>
        public bool PlayerLost => _player.Lost;

        /// <summary>То же для второго игрока (при двух сложениях).</summary>
        public bool DuoLost => _duo.Lost;

        /// <summary>Новичок в центре зоны, пока игрока нет; пуст — новичка нет.</summary>
        public int? NewcomerId => _newcomerId;

        /// <summary>Игра задаёт известные сложения (мерки Reference выбранных профилей):
        /// ноль (вход), одно (играет один) или два (вдвоём); вызывается после выбора
        /// профилей и ритуала «три счёта».</summary>
        public void SetKnownBuilds(IReadOnlyList<BodyMeasures> builds)
        {
            var copy = new List<BodyMeasures>();
            if (builds != null)
            {
                for (var i = 0; i < builds.Count && copy.Count < 2; i++)
                {
                    if (builds[i] != null)
                    {
                        copy.Add(builds[i]);
                    }
                }
            }

            _builds = copy;

            // Новые сложения: слоты пересобираются по совпадению, счёты и новичок обнуляются.
            _player.Id = null;
            _player.Lost = false;
            _player.MissingSince = null;
            _duo.Id = null;
            _duo.Lost = false;
            _duo.MissingSince = null;
            _enterId = null;
            _duoEnterId = null;
            _newcomerCandidate = null;
            _newcomerId = null;
        }

        /// <summary>Сброс наблюдений: слоты игрока и второго, счёты входа, новичок и окна
        /// мерок обнулены. Известные сложения остаются — их меняет только SetKnownBuilds;
        /// перемотка времени внутри Update делает то же, что Reset.</summary>
        public void Reset()
        {
            ClearSlot(_player);
            ClearSlot(_duo);
            _enterId = null;
            _duoEnterId = null;
            _newcomerCandidate = null;
            _newcomerId = null;
            _windows.Clear();
            _hasTime = false;
        }

        /// <summary>Один кадр: люди кадра с временем tSec (секунды, вперёд).</summary>
        public void Update(double tSec, IReadOnlyList<PersonAt> people)
        {
            if (_hasTime && tSec < _lastTSec)
            {
                // Перемотка: время пошло назад — полный сброс, кадр идёт как первый.
                Reset();
            }

            _hasTime = true;
            _lastTSec = tSec;

            var frame = DistinctById(people);
            UpdateWindows(tSec, frame);

            if (_builds.Count > 0)
            {
                UpdateSlot(tSec, frame, _player, 0);
                UpdateSlot(tSec, frame, _duo, 1);
            }
            else
            {
                UpdateEntrance(tSec, frame);
            }

            UpdateNewcomer(tSec, frame);
        }

        /// <summary>Сложения заданы: слот держит своего, пока он в кадре; потерян — игра
        /// ждёт совпавшего со своим сложением, ближайшего к сенсору.</summary>
        private void UpdateSlot(double tSec, List<PersonAt> frame, Slot slot, int buildIndex)
        {
            var slotActive = buildIndex < _builds.Count;
            if (!slotActive)
            {
                ClearSlot(slot);
                return;
            }

            var holder = slot.Id != null ? Find(frame, slot.Id.Value) : null;
            if (holder != null)
            {
                // Держится, пока он в кадре; место — по последнему кадру, где он был виден.
                slot.Place = holder.Value;
                slot.HasPlace = true;
                slot.LastSeenSec = tSec;
                slot.MissingSince = null;
                slot.Lost = false;
                return;
            }

            if (slot.Id != null && tSec - slot.LastSeenSec <= PlayerLostSec)
            {
                return; // краткий пропуск ничего не меняет
            }

            if (slot.Id != null)
            {
                // Потеря: своего нет дольше PlayerLostSec, игра ждёт.
                slot.Id = null;
                slot.MissingSince = tSec - PlayerLostSec;
                slot.Lost = true;
            }

            // Игра ждёт: совпавший со своим сложением; из нескольких — ближайший к сенсору.
            var takenByOther = ReferenceEquals(slot, _player) ? _duo.Id : _player.Id;
            PersonAt? best = null;
            for (var i = 0; i < frame.Count; i++)
            {
                var person = frame[i];
                if (takenByOther != null && person.Id == takenByOther.Value)
                {
                    continue;
                }

                if (!MatchesBuild(person.Id, buildIndex, tSec))
                {
                    continue;
                }

                if (best == null || Nearer(person, best.Value))
                {
                    best = person;
                }
            }

            if (best != null)
            {
                slot.Id = best.Value.Id;
                slot.Place = best.Value;
                slot.HasPlace = true;
                slot.LastSeenSec = tSec;
                slot.MissingSince = null;
                slot.Lost = false;
            }
            else
            {
                if (slot.MissingSince == null)
                {
                    slot.MissingSince = tSec;
                }

                slot.Lost = tSec - slot.MissingSince.Value > PlayerLostSec;
            }
        }

        /// <summary>Вход (сложения не заданы): игрок — ближайший в зоне, держится, пока
        /// в кадре; потерян — снова берётся ближайший в зоне.</summary>
        private void UpdateEntrance(double tSec, List<PersonAt> frame)
        {
            var playerId = _player.Id;
            var player = playerId != null ? Find(frame, playerId.Value) : null;
            if (player != null)
            {
                _player.Place = player.Value;
                _player.HasPlace = true;
                _player.LastSeenSec = tSec;
                _player.Lost = false;
                _player.MissingSince = null;
                _enterId = null;
                UpdateEntranceDuo(tSec, frame, player.Value);
                return;
            }

            // Потерян: снова берётся ближайший в зоне, непрерывно PlayerEnterSec.
            _player.Id = null;
            _player.Lost = false;
            _player.MissingSince = null;
            PersonAt? nearest = null;
            for (var i = 0; i < frame.Count; i++)
            {
                var person = frame[i];
                if (Math.Abs(person.X) > ZoneHalfWidthM)
                {
                    continue;
                }

                if (nearest == null || Nearer(person, nearest.Value))
                {
                    nearest = person;
                }
            }

            if (nearest == null)
            {
                _enterId = null;
            }
            else if (_enterId != nearest.Value.Id)
            {
                _enterId = nearest.Value.Id;
                _enterSinceSec = tSec;
            }
            else if (tSec - _enterSinceSec >= PlayerEnterSec)
            {
                _player.Id = nearest.Value.Id;
                _player.Place = nearest.Value;
                _player.HasPlace = true;
                _player.LastSeenSec = tSec;
            }

            UpdateEntranceDuo(tSec, frame, null);
        }

        /// <summary>Кандидат на второго на входе: другой человек не дальше игрока чем на
        /// DuoMaxGapM по глубине, непрерывно DuoEnterSec; требует игрока в кадре.</summary>
        private void UpdateEntranceDuo(double tSec, List<PersonAt> frame, PersonAt? player)
        {
            if (player == null)
            {
                _duoEnterId = null;
                _duo.Id = null;
                _duo.Lost = false;
                return;
            }

            PersonAt? best = null;
            for (var i = 0; i < frame.Count; i++)
            {
                var person = frame[i];
                if (person.Id == _player.Id || Math.Abs(person.DepthM - player.Value.DepthM) > DuoMaxGapM)
                {
                    continue;
                }

                if (best == null || Nearer(person, best.Value))
                {
                    best = person;
                }
            }

            if (best == null)
            {
                _duoEnterId = null;
                _duo.Id = null;
                return;
            }

            if (_duoEnterId != best.Value.Id)
            {
                _duoEnterId = best.Value.Id;
                _duoEnterSinceSec = tSec;
                _duo.Id = null;
                return;
            }

            _duo.Id = tSec - _duoEnterSinceSec >= DuoEnterSec ? best.Value.Id : (int?)null;
        }

        /// <summary>Новичок: пока своего (игрока, при двух сложениях — и второго) нет,
        /// человек, не совпадающий со сложениями, стоящий в центре зоны дольше NewcomerSec.
        /// Стоит — корень не ниже последнего места отсутствующего более чем на
        /// PlayerStandTolM; места ещё не видели — рост не проверяется. Таких несколько —
        /// ближайший к центру.</summary>
        private void UpdateNewcomer(double tSec, List<PersonAt> frame)
        {
            var missing = _builds.Count > 0
                && (_player.Id == null || (_builds.Count >= 2 && _duo.Id == null));
            if (!missing)
            {
                _newcomerCandidate = null;
                _newcomerId = null;
                return;
            }

            // Рост сравнивается с местом отсутствующего слота; места не видели — не проверяется.
            var reference = _player.Id == null ? _player : _duo;

            PersonAt? best = null;
            for (var i = 0; i < frame.Count; i++)
            {
                var person = frame[i];
                if (Math.Abs(person.X) > CenterHalfWidthM || MatchesAnyBuild(person.Id, tSec))
                {
                    continue;
                }

                if (reference.HasPlace && person.Y < reference.Place.Y - PlayerStandTolM)
                {
                    continue; // сидит в центре — возврата не вызывает
                }

                if (best == null || CloserToCenter(person, best.Value))
                {
                    best = person;
                }
            }

            if (best == null)
            {
                _newcomerCandidate = null;
                _newcomerId = null;
                return;
            }

            if (_newcomerCandidate != best.Value.Id)
            {
                _newcomerCandidate = best.Value.Id;
                _newcomerSinceSec = tSec;
                _newcomerId = null;
                return;
            }

            _newcomerId = tSec - _newcomerSinceSec > NewcomerSec ? best.Value.Id : (int?)null;
        }

        /// <summary>Окна валидных мерок: обрезка старого, кадры живых, уборка ушедших.</summary>
        private void UpdateWindows(double tSec, List<PersonAt> frame)
        {
            var cutoff = tSec - BuildCompareSec;
            List<int>? stale = null;
            foreach (var state in _windows.Values)
            {
                PruneBefore(state.Samples, cutoff);
                if (state.Samples.Count == 0)
                {
                    state.FirstSec = double.NaN;
                    (stale ??= new List<int>()).Add(FindKey(_windows, state.Samples));
                }
            }

            if (stale != null)
            {
                for (var i = 0; i < stale.Count; i++)
                {
                    _windows.Remove(stale[i]);
                }
            }

            for (var i = 0; i < frame.Count; i++)
            {
                var person = frame[i];
                var measures = person.Measures;
                if (measures == null || !measures.IsValid)
                {
                    continue; // null и невалидные мерки в окно не идут
                }

                if (!_windows.TryGetValue(person.Id, out var state))
                {
                    state = new WindowState();
                    _windows.Add(person.Id, state);
                }

                if (state.Samples.Count == 0)
                {
                    state.FirstSec = tSec; // наблюдение началось этим кадром
                }

                state.Samples.Add(new Sample(tSec, measures));
                PruneBefore(state.Samples, cutoff);
            }
        }

        /// <summary>Ключ словаря по значению списка (списки не делятся между людьми).</summary>
        private static int FindKey(Dictionary<int, WindowState> windows, List<Sample> samples)
        {
            foreach (var pair in windows)
            {
                if (ReferenceEquals(pair.Value.Samples, samples))
                {
                    return pair.Key;
                }
            }

            return -1;
        }

        /// <summary>Человек совпадает со сложением: медиана его валидных мерок за окно
        /// против известного сложения, ProfileMatcher.Similarity не меньше
        /// PlayerBuildMatchAt. Наблюдений валидных мерок меньше BuildCompareSec — человек
        /// ещё не совпал; невалидные мерки не совпадают.</summary>
        private bool MatchesBuild(int personId, int buildIndex, double tSec)
        {
            if (!_windows.TryGetValue(personId, out var state) || !WindowReady(state, tSec))
            {
                return false;
            }

            var known = _builds[buildIndex];
            if (known == null || !known.IsValid)
            {
                return false;
            }

            var samples = state.Samples;
            var observed = new List<BodyMeasures>(samples.Count);
            for (var i = 0; i < samples.Count; i++)
            {
                observed.Add(samples[i].Measures);
            }

            var median = BodyMeasures.Median(observed);
            if (median == null || !median.IsValid)
            {
                return false;
            }

            return ProfileMatcher.Similarity(median, known) >= PlayerBuildMatchAt;
        }

        /// <summary>Человек не совпадает ни с одним известным сложением.</summary>
        private bool MatchesAnyBuild(int personId, double tSec)
        {
            for (var i = 0; i < _builds.Count; i++)
            {
                if (MatchesBuild(personId, i, tSec))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Окно человека зрело: валидных наблюдений хватает на BuildCompareSec.</summary>
        private static bool WindowReady(WindowState state, double tSec)
        {
            return !double.IsNaN(state.FirstSec) && tSec - state.FirstSec >= BuildCompareSec - 1e-9;
        }

        /// <summary>Убирает наблюдения старше отсечки времени.</summary>
        private static void PruneBefore(List<Sample> samples, double cutoffSec)
        {
            samples.RemoveAll(s => s.TSec < cutoffSec);
        }

        /// <summary>Очистка слота; место остаётся — по нему сравнивается рост новичка.</summary>
        private static void ClearSlot(Slot slot)
        {
            slot.Id = null;
            slot.Lost = false;
            slot.MissingSince = null;
        }

        /// <summary>Кандидат ближе к центру зоны; при равенстве — меньший Id.</summary>
        private static bool CloserToCenter(PersonAt a, PersonAt b)
        {
            var da = Math.Abs(a.X);
            var db = Math.Abs(b.X);
            return da < db || (da == db && a.Id < b.Id);
        }

        /// <summary>Кадр без повторов идентификаторов: повтор — первое вхождение.</summary>
        private static List<PersonAt> DistinctById(IReadOnlyList<PersonAt> people)
        {
            var frame = new List<PersonAt>();
            if (people == null)
            {
                return frame;
            }

            var seen = new HashSet<int>();
            for (var i = 0; i < people.Count; i++)
            {
                var person = people[i];
                if (seen.Add(person.Id))
                {
                    frame.Add(person);
                }
            }

            return frame;
        }

        /// <summary>Человек кадра с данным идентификатором или пусто.</summary>
        private static PersonAt? Find(List<PersonAt> frame, int id)
        {
            for (var i = 0; i < frame.Count; i++)
            {
                if (frame[i].Id == id)
                {
                    return frame[i];
                }
            }

            return null;
        }

        /// <summary>Ближайство к сенсору: глубина по возрастанию, при равенстве — меньший Id.</summary>
        private static bool Nearer(PersonAt a, PersonAt b)
        {
            return a.DepthM < b.DepthM || (a.DepthM == b.DepthM && a.Id < b.Id);
        }
    }
}
