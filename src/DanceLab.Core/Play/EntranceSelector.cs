using System;
using System.Collections.Generic;

namespace DanceLab.Core.Play
{
    // T111f8sa2: вынесено из PlayerPicker.cs без изменений кода; слоты входят параметрами.

    /// <summary>Выбор на входе, когда сложения не заданы (specs/player/
    /// trial-scene-players.md, «Ядро»): игрок — ближайший к сенсору человек в зоне
    /// (|X| не больше ZoneHalfWidthM), непрерывно PlayerEnterSec; держится, пока в кадре;
    /// потерян — снова берёт ближайшего в зоне. Кандидат на второго — другой человек не
    /// дальше игрока чем на DuoMaxGapM по глубине, непрерывно DuoEnterSec.</summary>
    internal sealed class EntranceSelector
    {
        // Вход: счёт ближайшего в зоне и кандидата на второго.
        private int? _enterId;
        private double _enterSinceSec;
        private int? _duoEnterId;
        private double _duoEnterSinceSec;

        /// <summary>Сброс счётов входа.</summary>
        public void Reset()
        {
            _enterId = null;
            _duoEnterId = null;
        }

        /// <summary>Вход (сложения не заданы): игрок — ближайший в зоне, держится, пока
        /// в кадре; потерян — снова берётся ближайший в зоне.</summary>
        public void Update(double tSec, List<PersonAt> frame, PickerSlot player, PickerSlot duo)
        {
            var playerId = player.Id;
            var seen = playerId != null ? FrameOps.Find(frame, playerId.Value) : null;
            if (seen != null)
            {
                player.Place = seen.Value;
                player.HasPlace = true;
                player.LastSeenSec = tSec;
                player.Lost = false;
                player.MissingSince = null;
                _enterId = null;
                UpdateDuo(tSec, frame, player, duo, seen.Value);
                return;
            }

            // Потерян: снова берётся ближайший в зоне, непрерывно PlayerEnterSec.
            player.Id = null;
            player.Lost = false;
            player.MissingSince = null;
            PersonAt? nearest = null;
            for (var i = 0; i < frame.Count; i++)
            {
                var person = frame[i];
                if (Math.Abs(person.X) > PlayerPicker.ZoneHalfWidthM)
                {
                    continue;
                }

                if (nearest == null || FrameOps.Nearer(person, nearest.Value))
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
            else if (tSec - _enterSinceSec >= PlayerPicker.PlayerEnterSec)
            {
                player.Id = nearest.Value.Id;
                player.Place = nearest.Value;
                player.HasPlace = true;
                player.LastSeenSec = tSec;
            }

            UpdateDuo(tSec, frame, player, duo, null);
        }

        /// <summary>Кандидат на второго на входе: другой человек не дальше игрока чем на
        /// DuoMaxGapM по глубине, непрерывно DuoEnterSec; требует игрока в кадре.</summary>
        private void UpdateDuo(double tSec, List<PersonAt> frame, PickerSlot player, PickerSlot duo, PersonAt? seen)
        {
            if (seen == null)
            {
                _duoEnterId = null;
                duo.Id = null;
                duo.Lost = false;
                return;
            }

            PersonAt? best = null;
            for (var i = 0; i < frame.Count; i++)
            {
                var person = frame[i];
                if (person.Id == player.Id || Math.Abs(person.DepthM - seen.Value.DepthM) > PlayerPicker.DuoMaxGapM)
                {
                    continue;
                }

                if (best == null || FrameOps.Nearer(person, best.Value))
                {
                    best = person;
                }
            }

            if (best == null)
            {
                _duoEnterId = null;
                duo.Id = null;
                return;
            }

            if (_duoEnterId != best.Value.Id)
            {
                _duoEnterId = best.Value.Id;
                _duoEnterSinceSec = tSec;
                duo.Id = null;
                return;
            }

            duo.Id = tSec - _duoEnterSinceSec >= PlayerPicker.DuoEnterSec ? best.Value.Id : (int?)null;
        }
    }
}
