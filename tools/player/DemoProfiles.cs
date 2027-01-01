// T68: демонстрационное хранилище профилей для снимков и демо.
// Живёт в памяти, рабочий файл профилей не читается и не меняется.
// Спека: specs/player/pre-game.md, раздел «Изменения существующего API» (S71).

using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>
    /// Демонстрационное хранилище профилей (specs/player/pre-game.md, S71, T68):
    /// «Демо», «Аня» и «Гость», у каждого одна версия мерок; для снимков --game-state
    /// и демо-ритуала, на диск не пишется.
    /// </summary>
    internal static class DemoProfiles
    {
        /// <summary>Момент создания демо-профилей (UTC).</summary>
        private static readonly DateTime CreatedUtc = new DateTime(2026, 12, 15, 9, 0, 0, DateTimeKind.Utc);

        /// <summary>Момент последнего входа демо-профилей (UTC).</summary>
        private static readonly DateTime LastUsedUtc = new DateTime(2026, 12, 15, 10, 40, 0, DateTimeKind.Utc);

        /// <summary>Имя демо-профиля «Аня», единственное место истины (T112s-b2).</summary>
        internal const string DemoProfileName = "Аня";

        /// <summary>Имя демо-профиля «Гость», единственное место истины (T112s-b2).</summary>
        internal const string GuestProfileName = "Гость";

        /// <summary>Имя профиля «Демо» демо-режима, единственное место истины (T112s-b2).</summary>
        internal const string DemoModeProfileName = "Демо";

        /// <summary>
        /// Три профиля с одной версией мерок; withDemo false — профиля «Демо» нет;
        /// demoCurrent true — текущий «Демо», иначе текущего нет. Мерки «Демо» — мерки
        /// стойки синтетической позы (RitualDemo.StanceMeasures), поэтому в демо-ритуале он узнаётся.
        /// </summary>
        public static ProfileStoreState Build(bool withDemo, bool demoCurrent)
        {
            var demo = MakeProfile(DemoModeProfileName, "#7FD3FF", RitualDemo.StanceMeasures());
            var profiles = new List<UserProfile>();
            if (withDemo)
            {
                profiles.Add(demo);
            }

            profiles.Add(MakeProfile(DemoProfileName, "#FFC24A", new BodyMeasures(1.68, 0.36, 0.30, 0.54, 0.85, 0.49, 165)));
            profiles.Add(MakeProfile(GuestProfileName, "#F2F3F5", new BodyMeasures(1.76, 0.43, 0.29, 0.61, 0.92, 0.49, 150)));
            return new ProfileStoreState(profiles, demoCurrent && withDemo ? demo.Id : null);
        }

        /// <summary>Профиль с одной версией мерок: Create, затем WithVersion и WithLastUsed.</summary>
        private static UserProfile MakeProfile(string name, string colorHex, BodyMeasures measures)
        {
            return UserProfile.Create(name, colorHex, CreatedUtc).WithVersion(measures).WithLastUsed(LastUsedUtc);
        }
    }
}
