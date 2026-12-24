using System.Collections.Generic;

namespace DanceLab.Core.Play
{
    // T111f8sa2: вынесено из PlayerPicker.cs без изменений кода; принадлежность другому
    // слоту и совпадение со сложением входят параметрами и через BuildMatcher.

    /// <summary>Удержание и потеря игрока при заданных сложениях (specs/player/
    /// trial-scene-players.md, «Ядро»): слот держит своего, пока он в кадре; пропуск
    /// не дольше PlayerLostSec ничего не меняет; дольше — потеря (Lost), игра ждёт
    /// вернувшегося совпавшего со своим сложением, из нескольких — ближайшего к сенсору;
    /// человек, занятый другим слотом, не берётся.</summary>
    internal sealed class SlotKeeper
    {
        private readonly BuildMatcher _builds;

        /// <summary>Совпадение со сложением смотрится по окнам мерок matcher'а.</summary>
        public SlotKeeper(BuildMatcher builds)
        {
            _builds = builds;
        }

        /// <summary>Сложения заданы: слот держит своего, пока он в кадре; потерян — игра
        /// ждёт совпавшего со своим сложением, ближайшего к сенсору. takenById — человек
        /// другого слота, его слот не берёт.</summary>
        public void Update(double tSec, List<PersonAt> frame, PickerSlot slot, int buildIndex, int? takenById)
        {
            var slotActive = buildIndex < _builds.BuildCount;
            if (!slotActive)
            {
                slot.Clear();
                return;
            }

            var holder = slot.Id != null ? FrameOps.Find(frame, slot.Id.Value) : null;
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

            if (slot.Id != null && tSec - slot.LastSeenSec <= PlayerPicker.PlayerLostSec)
            {
                return; // краткий пропуск ничего не меняет
            }

            if (slot.Id != null)
            {
                // Потеря: своего нет дольше PlayerLostSec, игра ждёт.
                slot.Id = null;
                slot.MissingSince = tSec - PlayerPicker.PlayerLostSec;
                slot.Lost = true;
            }

            // Игра ждёт: совпавший со своим сложением; из нескольких — ближайший к сенсору.
            PersonAt? best = null;
            for (var i = 0; i < frame.Count; i++)
            {
                var person = frame[i];
                if (takenById != null && person.Id == takenById.Value)
                {
                    continue;
                }

                if (!_builds.Matches(person.Id, buildIndex, tSec))
                {
                    continue;
                }

                if (best == null || FrameOps.Nearer(person, best.Value))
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

                slot.Lost = tSec - slot.MissingSince.Value > PlayerPicker.PlayerLostSec;
            }
        }
    }
}
