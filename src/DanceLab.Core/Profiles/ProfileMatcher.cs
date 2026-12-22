using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>Результат узнавания: найденный профиль (может быть null) и сходство 0..1 (specs/player/trial-pre-game.md, S60-S62, T67).</summary>
    public sealed class ProfileMatch
    {
        public ProfileMatch(UserProfile? profile, double similarity)
        {
            Profile = profile;
            Similarity = similarity;
        }

        public UserProfile? Profile { get; }

        /// <summary>Сходство 0..1.</summary>
        public double Similarity { get; }
    }

    /// <summary>Узнавание танцора по меркам: сходство против Reference каждого профиля (specs/player/trial-pre-game.md, S60-S62, T67).</summary>
    public sealed class ProfileMatcher
    {
        /// <summary>Сходство не ниже: вход выполнен автоматически.</summary>
        public const double KnownAt = 0.50;

        /// <summary>Сходство не ниже: предложить профиль.</summary>
        public const double SuggestAt = 0.15;

        /// <summary>Масштаб роста в векторе мерок, метры.</summary>
        private const double HeightScaleM = 0.04;

        /// <summary>Масштаб отношений к росту в векторе мерок.</summary>
        private const double RatioScale = 0.030;

        /// <summary>Профиль узнан: найден и сходство не ниже KnownAt (S60–S62). Одно правило вместо
        /// повторов условия «профиль есть и сходство не ниже порога» в коде входа (T111f8ai).</summary>
        public static bool IsKnown(ProfileMatch? match)
        {
            return match != null && match.Profile != null && match.Similarity >= KnownAt;
        }

        /// <summary>
        /// Самый похожий профиль и его сходство. Пустой список, невалидные мерки или нет ни одного
        /// профиля с валидным Reference: Profile равен null, сходство 0. При равенстве сходства — первый в списке.
        /// </summary>
        public static ProfileMatch Match(BodyMeasures measures, IReadOnlyList<UserProfile> profiles)
        {
            if (measures == null)
            {
                throw new ArgumentNullException(nameof(measures));
            }

            if (profiles == null)
            {
                throw new ArgumentNullException(nameof(profiles));
            }

            if (!measures.IsValid)
            {
                return new ProfileMatch(null, 0.0);
            }

            UserProfile? best = null;
            var bestSimilarity = 0.0;
            for (var i = 0; i < profiles.Count; i++)
            {
                var profile = profiles[i];
                if (!profile.Reference.IsValid)
                {
                    continue;
                }

                var similarity = Similarity(measures, profile.Reference);
                if (best == null || similarity > bestSimilarity)
                {
                    best = profile;
                    bestSimilarity = similarity;
                }
            }

            return best == null ? new ProfileMatch(null, 0.0) : new ProfileMatch(best, bestSimilarity);
        }

        /// <summary>
        /// Сходство 0..1: вектор из шести чисел (рост и пять отношений к росту), d — корень суммы
        /// квадратов отношений разностей к масштабам, результат exp(−d² / 2). Невалидные мерки дают 0.
        /// </summary>
        public static double Similarity(BodyMeasures a, BodyMeasures b)
        {
            if (a == null)
            {
                throw new ArgumentNullException(nameof(a));
            }

            if (b == null)
            {
                throw new ArgumentNullException(nameof(b));
            }

            if (!a.IsValid || !b.IsValid)
            {
                return 0.0;
            }

            var va = Vector(a);
            var vb = Vector(b);
            var squared = 0.0;
            for (var i = 0; i < va.Length; i++)
            {
                var ratio = (va[i] - vb[i]) / Scale(i);
                squared += ratio * ratio;
            }

            return Math.Exp(-squared / 2.0);
        }

        /// <summary>Вектор мерок: рост и отношения плеч, таза, рук, ног, торса к росту.</summary>
        private static double[] Vector(BodyMeasures m)
        {
            return new[]
            {
                m.HeightM,
                m.ShoulderM / m.HeightM,
                m.HipM / m.HeightM,
                m.ArmM / m.HeightM,
                m.LegM / m.HeightM,
                m.TorsoM / m.HeightM,
            };
        }

        private static double Scale(int index)
        {
            return index == 0 ? HeightScaleM : RatioScale;
        }
    }
}
