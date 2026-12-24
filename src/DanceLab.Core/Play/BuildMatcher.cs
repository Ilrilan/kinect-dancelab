using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;

namespace DanceLab.Core.Play
{
    // T111f8sa2: вынесено из PlayerPicker.cs без изменений кода; константы BuildCompareSec
    // и PlayerBuildMatchAt остались публичными на PlayerPicker.

    /// <summary>Совпадение сложения (specs/player/trial-scene-players.md, «Ядро»): окна
    /// валидных мерок людей за последние BuildCompareSec против известных сложений, заданных
    /// игрой (ноль, один или два набора мерок). Совпадение — медиана валидных мерок человека
    /// за окно, ProfileMatcher.Similarity не меньше PlayerBuildMatchAt. Известные сложения
    /// задаёт игра методом SetKnownBuilds; Reset и перемотка времени окна чистят, сложения
    /// не трогают.</summary>
    internal sealed class BuildMatcher
    {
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

        /// <summary>Окно наблюдения мерок одного человека: начало текущего наблюдения
        /// и последние BuildCompareSec валидных замеров.</summary>
        private sealed class WindowState
        {
            /// <summary>Время первого валидного замера текущего наблюдения; NaN — наблюдений нет.</summary>
            public double FirstSec = double.NaN;

            /// <summary>Последние валидные замеры (не старше BuildCompareSec).</summary>
            public readonly List<Sample> Samples = new List<Sample>();
        }

        // Известные сложения, заданные игрой; пустой список — вход (сложения не заданы).
        // Меняются только SetKnownBuilds; Reset и перемотка времени их не трогают.
        private IReadOnlyList<BodyMeasures> _builds = Array.Empty<BodyMeasures>();

        // Окна валидных мерок по людям: идентификатор — последние BuildCompareSec наблюдений.
        private readonly Dictionary<int, WindowState> _windows = new Dictionary<int, WindowState>();

        /// <summary>Сколько сложений задано; ноль — сложения не заданы (вход).</summary>
        public int BuildCount => _builds.Count;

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
        }

        /// <summary>Окна валидных мерок: обрезка старого, кадры живых, уборка ушедших.</summary>
        public void Update(double tSec, List<PersonAt> frame)
        {
            var cutoff = tSec - PlayerPicker.BuildCompareSec;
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

        /// <summary>Сброс окон мерок; известные сложения остаются — их меняет только
        /// SetKnownBuilds.</summary>
        public void Reset()
        {
            _windows.Clear();
        }

        /// <summary>Человек совпадает со сложением: медиана его валидных мерок за окно
        /// против известного сложения, ProfileMatcher.Similarity не меньше
        /// PlayerBuildMatchAt. Наблюдений валидных мерок меньше BuildCompareSec — человек
        /// ещё не совпал; невалидные мерки не совпадают.</summary>
        public bool Matches(int personId, int buildIndex, double tSec)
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

            return ProfileMatcher.Similarity(median, known) >= PlayerPicker.PlayerBuildMatchAt;
        }

        /// <summary>Человек не совпадает ни с одним известным сложением.</summary>
        public bool MatchesAny(int personId, double tSec)
        {
            for (var i = 0; i < _builds.Count; i++)
            {
                if (Matches(personId, i, tSec))
                {
                    return true;
                }
            }

            return false;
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

        /// <summary>Окно человека зрело: валидных наблюдений хватает на BuildCompareSec.</summary>
        private static bool WindowReady(WindowState state, double tSec)
        {
            return !double.IsNaN(state.FirstSec) && tSec - state.FirstSec >= PlayerPicker.BuildCompareSec - 1e-9;
        }

        /// <summary>Убирает наблюдения старше отсечки времени.</summary>
        private static void PruneBefore(List<Sample> samples, double cutoffSec)
        {
            samples.RemoveAll(s => s.TSec < cutoffSec);
        }
    }
}
