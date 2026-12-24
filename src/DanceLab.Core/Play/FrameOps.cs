using System;
using System.Collections.Generic;

namespace DanceLab.Core.Play
{
    // T111f8sa2: вынесено из PlayerPicker.cs без изменений кода.

    /// <summary>Чистые помощники пикера по кадру (specs/player/trial-scene-players.md,
    /// «Ядро»): дедупликация людей, поиск по идентификатору, порядок ближайства к сенсору.</summary>
    internal static class FrameOps
    {
        /// <summary>Кадр без повторов идентификаторов: повтор — первое вхождение.</summary>
        public static List<PersonAt> DistinctById(IReadOnlyList<PersonAt> people)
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
        public static PersonAt? Find(List<PersonAt> frame, int id)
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
        public static bool Nearer(PersonAt a, PersonAt b)
        {
            return a.DepthM < b.DepthM || (a.DepthM == b.DepthM && a.Id < b.Id);
        }
    }
}
