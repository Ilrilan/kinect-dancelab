// Features/IProfilesView.cs — поверхность показа фичи профилей: что фича показывает видом.
// Вынесена из Features/ProfilesFeature.cs слово в слово (T111f8sl33, по образцу T111f8sl23),
// сигнатуры и доступность прежние. Вид реализует IProfilesView в PreGameChrome.Profiles.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность показа фичи профилей: что фича показывает видом; реализует PreGameChrome
    /// (PreGameChrome.Profiles.cs). Ровно те члены, которые перенесённый код зовёт сегодня.</summary>
    internal interface IProfilesView
    {
        /// <summary>Обновляет плашку профиля и видимый экран профилей (S67, T68, T71).</summary>
        void SetProfiles(ProfileStoreState profiles);

        /// <summary>Показ экрана до игры (S66); второй параметр — перезапись мерок на экране профиля (S67).</summary>
        void Show(PreGameScreen screen, string? remeasureProfileId = null);

        /// <summary>Режим карточки создания профиля для места входа вдвоём (T107c2).</summary>
        void SetLoginDuoCreateMode(bool on);

        /// <summary>Экран, с которого открыты профили: куда ведёт «Назад» (S67).</summary>
        PreGameScreen ProfileReturnScreen { get; }
    }
}
