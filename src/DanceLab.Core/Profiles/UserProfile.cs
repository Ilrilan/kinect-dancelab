using System;
using System.Collections.Generic;

namespace DanceLab.Core.Profiles
{
    /// <summary>
    /// Профиль танцора: имя, цвет и история мерок (specs/player/trial-pre-game.md, S60-S62, T67).
    /// Неизменяемый: правки возвращают копию с заменённым полем.
    /// </summary>
    public sealed class UserProfile
    {
        /// <summary>Сколько последних версий мерок хранится.</summary>
        public const int MaxVersions = 20;

        /// <summary>GUID.</summary>
        public string Id { get; }

        public string Name { get; }

        public string ColorHex { get; }

        public DateTime CreatedUtc { get; }

        public DateTime LastUsedUtc { get; }

        /// <summary>Обучение жестам пройдено (specs/player/trial-gesture-menu.md, S80, T75); null: не пройдено.</summary>
        public DateTime? TutorialDoneUtc { get; }

        /// <summary>История мерок, не старше MaxVersions последних.</summary>
        public IReadOnlyList<BodyMeasures> Versions { get; }

        /// <summary>Среднее версий по каждой величине; версий нет — невалидные мерки.</summary>
        public BodyMeasures Reference { get; }

        private UserProfile(string id, string name, string colorHex, DateTime createdUtc, DateTime lastUsedUtc, IReadOnlyList<BodyMeasures> versions, BodyMeasures reference, DateTime? tutorialDoneUtc)
        {
            Id = id;
            Name = name;
            ColorHex = colorHex;
            CreatedUtc = createdUtc;
            LastUsedUtc = lastUsedUtc;
            Versions = versions;
            Reference = reference;
            TutorialDoneUtc = tutorialDoneUtc;
        }

        /// <summary>Новый профиль: пустая история мерок, Reference невалиден.</summary>
        public static UserProfile Create(string name, string colorHex, DateTime utc)
        {
            return new UserProfile(
                Guid.NewGuid().ToString("D"),
                name,
                colorHex,
                utc,
                utc,
                new BodyMeasures[0],
                new BodyMeasures(double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN),
                null);
        }

        /// <summary>
        /// Профиль из файла: прежний id и история (копируется), Reference считается по валидным
        /// версиям, как в WithVersion (specs/player/trial-pre-game.md, S68, T67).
        /// </summary>
        public static UserProfile Restore(string id, string name, string colorHex, DateTime createdUtc, DateTime lastUsedUtc, IReadOnlyList<BodyMeasures> versions, DateTime? tutorialDoneUtc = null)
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id));
            }

            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }

            if (colorHex == null)
            {
                throw new ArgumentNullException(nameof(colorHex));
            }

            if (versions == null)
            {
                throw new ArgumentNullException(nameof(versions));
            }

            return new UserProfile(
                id,
                name,
                colorHex,
                createdUtc,
                lastUsedUtc,
                new List<BodyMeasures>(versions).ToArray(),
                ReferenceOf(versions),
                tutorialDoneUtc);
        }

        public UserProfile WithName(string name)
        {
            return new UserProfile(Id, name, ColorHex, CreatedUtc, LastUsedUtc, Versions, Reference, TutorialDoneUtc);
        }

        public UserProfile WithColor(string colorHex)
        {
            return new UserProfile(Id, Name, colorHex, CreatedUtc, LastUsedUtc, Versions, Reference, TutorialDoneUtc);
        }

        public UserProfile WithLastUsed(DateTime utc)
        {
            return new UserProfile(Id, Name, ColorHex, CreatedUtc, utc, Versions, Reference, TutorialDoneUtc);
        }

        /// <summary>Дописывает версию мерок, оставляя последние MaxVersions, и пересчитывает Reference. Невалидные мерки возвращают тот же экземпляр.</summary>
        public UserProfile WithVersion(BodyMeasures measures)
        {
            if (!measures.IsValid)
            {
                return this;
            }

            var next = new List<BodyMeasures>(Versions) { measures };
            if (next.Count > MaxVersions)
            {
                next.RemoveRange(0, next.Count - MaxVersions);
            }

            return new UserProfile(Id, Name, ColorHex, CreatedUtc, LastUsedUtc, next.ToArray(), ReferenceOf(next), TutorialDoneUtc);
        }

        /// <summary>Копия профиля с TutorialDoneUtc = utc (Unspecified приводится к UTC), остальное без изменений (specs/player/trial-gesture-menu.md, S80, T75).</summary>
        public UserProfile WithTutorialDone(DateTime utc)
        {
            var done = utc.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(utc, DateTimeKind.Utc)
                : utc;
            return new UserProfile(Id, Name, ColorHex, CreatedUtc, LastUsedUtc, Versions, Reference, done);
        }

        /// <summary>Среднее по каждой величине по валидным версиям; валидных нет — невалидные мерки.</summary>
        private static BodyMeasures ReferenceOf(IReadOnlyList<BodyMeasures> versions)
        {
            var count = 0;
            double height = 0.0;
            double shoulder = 0.0;
            double hip = 0.0;
            double arm = 0.0;
            double leg = 0.0;
            double torso = 0.0;
            double elevation = 0.0;
            for (var i = 0; i < versions.Count; i++)
            {
                var version = versions[i];
                if (!version.IsValid)
                {
                    continue;
                }

                height += version.HeightM;
                shoulder += version.ShoulderM;
                hip += version.HipM;
                arm += version.ArmM;
                leg += version.LegM;
                torso += version.TorsoM;
                elevation += version.ShoulderElevDeg;
                count++;
            }

            if (count == 0)
            {
                return new BodyMeasures(double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN, double.NaN);
            }

            return new BodyMeasures(height / count, shoulder / count, hip / count, arm / count, leg / count, torso / count, elevation / count);
        }
    }
}
