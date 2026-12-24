using System;
using System.Collections.Generic;

namespace DanceLab.Core.Play
{
    // T111f8sa2: вынесено из PlayerPicker.cs без изменений кода; слоты и совпадение
    // со сложениями входят параметрами и через BuildMatcher.

    /// <summary>Новичок в центре зоны (specs/player/trial-scene-players.md, «Ядро»):
    /// пока своего (игрока, при двух сложениях — и второго) нет, человек, не совпадающий
    /// со сложениями, стоящий в центре зоны (|X| не больше CenterHalfWidthM) дольше
    /// NewcomerSec, — новичок; игра возвращает его в начало.</summary>
    internal sealed class NewcomerWatcher
    {
        private readonly BuildMatcher _builds;

        // Новичок: человек в центре и время начала его непрерывного стояния.
        private int? _newcomerCandidate;
        private double _newcomerSinceSec;
        private int? _newcomerId;

        /// <summary>Совпадение со сложениями смотрится по окнам мерок matcher'а.</summary>
        public NewcomerWatcher(BuildMatcher builds)
        {
            _builds = builds;
        }

        /// <summary>Новичок в центре зоны, пока игрока нет; пуст — новичка нет.</summary>
        public int? NewcomerId => _newcomerId;

        /// <summary>Сброс новичка.</summary>
        public void Reset()
        {
            _newcomerCandidate = null;
            _newcomerId = null;
        }

        /// <summary>Новичок: пока своего (игрока, при двух сложениях — и второго) нет,
        /// человек, не совпадающий со сложениями, стоящий в центре зоны дольше NewcomerSec.
        /// Стоит — корень не ниже последнего места отсутствующего более чем на
        /// PlayerStandTolM; места ещё не видели — рост не проверяется. Таких несколько —
        /// ближайший к центру.</summary>
        public void Update(double tSec, List<PersonAt> frame, PickerSlot player, PickerSlot duo)
        {
            var missing = _builds.BuildCount > 0
                && (player.Id == null || (_builds.BuildCount >= 2 && duo.Id == null));
            if (!missing)
            {
                _newcomerCandidate = null;
                _newcomerId = null;
                return;
            }

            // Рост сравнивается с местом отсутствующего слота; места не видели — не проверяется.
            var reference = player.Id == null ? player : duo;

            PersonAt? best = null;
            for (var i = 0; i < frame.Count; i++)
            {
                var person = frame[i];
                if (Math.Abs(person.X) > PlayerPicker.CenterHalfWidthM || _builds.MatchesAny(person.Id, tSec))
                {
                    continue;
                }

                if (reference.HasPlace && person.Y < reference.Place.Y - PlayerPicker.PlayerStandTolM)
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

            _newcomerId = tSec - _newcomerSinceSec > PlayerPicker.NewcomerSec ? best.Value.Id : (int?)null;
        }

        /// <summary>Кандидат ближе к центру зоны; при равенстве — меньший Id.</summary>
        private static bool CloserToCenter(PersonAt a, PersonAt b)
        {
            var da = Math.Abs(a.X);
            var db = Math.Abs(b.X);
            return da < db || (da == db && a.Id < b.Id);
        }
    }
}
