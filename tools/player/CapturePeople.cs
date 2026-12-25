// CapturePeople — люди кадра сенсора для пикера игрока и ближайший пользователь (T111f8sl5).
// Изолированная часть логики MainWindow.Capture.cs: чистые статические функции над SkeletonFrame,
// без окна, сессии и состояния. Тела перенесены слово в слово; MainWindow оставляет прежние
// имена NearestUserId и CollectPeople как форвардеры (их зовут другие partial-файлы и тесты).
using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Люди кадра сенсора и ближайший пользователь: чистые функции над кадром (T111f8sl5).</summary>
    internal static class CapturePeople
    {
        public static int NearestUserId(SkeletonFrame frame, string trackerId)
        {
            var root = Topology.Root(trackerId);
            var best = -1;
            var bestZ = double.MaxValue;
            foreach (var u in frame.Users)
            {
                foreach (var j in u.Joints)
                {
                    if (j.Name == root && Math.Abs(j.Z) < bestZ)
                    {
                        bestZ = Math.Abs(j.Z);
                        best = u.Id;
                    }
                }
            }

            return best;
        }


        /// <summary>Люди кадра для пикера (S131, T131b1): на каждого человека — корень сырого кадра
        /// (то же имя и та же глубина, что в NearestUserId: модуль Z) и мерки по позе этого человека
        /// (BodyMeasures.FromPose с полом сцены — та же функция, что ритуал и узнавание). Позы нет —
        /// мерки null; корневого сустава нет — человек в кадр пикера не идёт (как в CollectBodySpots).</summary>
        public static List<PersonAt> CollectPeople(SkeletonFrame frame, string trackerId, Func<int, ReconstructedPose?> poseOf, double floorYm)
        {
            var rootJoint = Topology.Root(trackerId);
            var people = new List<PersonAt>(frame.Users.Count);
            foreach (var u in frame.Users)
            {
                RawJoint? root = null;
                foreach (var j in u.Joints)
                {
                    if (j.Name == rootJoint)
                    {
                        root = j;
                        break;
                    }
                }

                if (root == null)
                {
                    continue;
                }

                var pose = poseOf(u.Id);
                var measures = pose != null ? BodyMeasures.FromPose(pose, floorYm) : (BodyMeasures?)null;
                people.Add(new PersonAt(u.Id, Math.Abs(root.Z), root.X, root.Y, measures));
            }

            return people;
        }
    }
}
