// Features/DuoEntryOps.cs — вход вдвоём: узнавание демо-входа (слева всегда «Аня», справа
// по варианту duoDemoMatchKind), «Играть вдвоём» (закрепление профилей и мерок мест за
// игроками пары, дописывание мерок правого места в его профиль, сброс входа, плашка и
// переключатель игроков, вход левого или главное меню), текст плашки шапки, заполнение
// демо-игрока пары из профиля. Сущность вынесена из MainWindow.Duo.cs слово в слово
// (T111f8du3, specs/player/architecture.md, принцип 11); состояние окна сущность читает
// и пишет через узкую поверхность IDuoEntryHost, показ до игры — через ILoginView из
// конструктора.
using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность окна для входа вдвоём (T111f8du3): только члены, которые
    /// читают или пишут перенесённые тела. Показ до игры (ILoginView) передаётся конструктором,
    /// кроме SetProfiles — его ILoginView не несёт (он у вида PreGameChrome), поэтому он
    /// остаётся на поверхности.</summary>
    internal interface IDuoEntryHost
    {
        /// <summary>Профили, закреплённые за местами входа (0 — левое, 1 — правое); null — место ещё без профиля.</summary>
        UserProfile?[] DuoSlotProfiles { get; }
        /// <summary>Мерки мест входа вдвоём (0 — левое, 1 — правое); null — место ещё без мерок.</summary>
        BodyMeasures?[] DuoRitualMeasures { get; }
        /// <summary>Запись признака «игра вдвоём».</summary>
        bool Duo { set; }
        /// <summary>Число игроков для запуска попытки: 1 или 2.</summary>
        int PlayersCount { get; set; }
        /// <summary>Игроки пары: индекс 0 — левое место, 1 — правое.</summary>
        PlayerRun[] DuoPlayers { get; }
        /// <summary>Места входа: идентификаторы тел мест.</summary>
        PlayerSlots LoginSlots { get; }
        /// <summary>Эталонный трек записи: запасная длина ноги.</summary>
        CanonicalTrack? Track { get; }
        /// <summary>Хранилище профилей: чтение; мерки правого места дописывает владелец
        /// профилей операцией ReplaceProfile (T112s-c5).</summary>
        ProfileStoreState Profiles { get; }
        /// <summary>Вариант узнавания демо-входа справа.</summary>
        DuoDemoMatchKind DuoDemoMatchKind { get; }
        /// <summary>Запись идентификатора перезаписи мерок (null — сброс).</summary>
        string? RemeasureProfileId { set; }
        /// <summary>Сохранение хранилища профилей.</summary>
        void SaveProfiles();
        /// <summary>Показ списка профилей на виде до игры (PreGameChrome.SetProfiles).</summary>
        void SetProfiles(ProfileStoreState profiles);
        /// <summary>Сброс входа вдвоём: часы и счёт входа с чистого листа.</summary>
        void ResetDuoLogin();
        /// <summary>Вход одного игрока: профиль становится текущим, открывается библиотека.</summary>
        void EnterAs(UserProfile profile, BodyMeasures? measures);
        /// <summary>Показ экранов до игры.</summary>
        void ShowPreGame(bool on);
    }

    /// <summary>Вход вдвоём (duel, раздел 4, T107c, T107c2): узнавание демо-входа,
    /// «Играть вдвоём», текст плашки шапки, заполнение демо-игрока пары из профиля.
    /// Сущность вынесена из MainWindow.Duo.cs слово в слово (T111f8du3).</summary>
    internal sealed class DuoEntryOps
    {
        private readonly IDuoEntryHost host;
        private readonly ILoginView preGame;
        private readonly Func<IProfilesActions> profilesFactory; // лениво: профили зовут вход в ответ (правило 9, T112s-c5)

        /// <summary>Фича профилей: resolving в момент вызова, не в конструкторе (как в TutorialFeature).</summary>
        private IProfilesActions Profiles => profilesFactory();

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public DuoEntryOps(IDuoEntryHost host, ILoginView preGame, Func<IProfilesActions> profiles)
        {
            this.host = host;
            this.preGame = preGame;
            this.profilesFactory = profiles;
        }

        /// <summary>Узнавание демо-входа вдвоём (T107c, T107c2): позы двух демо-людей одинаковы,
        /// мерки дали бы одно совпадение на обе стороны, поэтому слева принудительно «Аня»,
        /// справа — по варианту (duoDemoMatchKind): «Гость», без совпадения или предложение
        /// с сходством между SuggestAt и KnownAt; в живом входе ProfileMatcher работает как обычно.</summary>
        internal ProfileMatch DemoDuoMatch(int side)
        {
            var name = side == 0 ? DemoProfiles.DemoProfileName : DemoProfiles.GuestProfileName;
            UserProfile? profile = null;
            foreach (var p in host.Profiles.Profiles)
            {
                if (p.Name == name)
                {
                    profile = p;
                    break;
                }
            }

            if (side == 0)
            {
                return profile != null ? new ProfileMatch(profile, 0.99) : new ProfileMatch(null, 0.0);
            }

            switch (host.DuoDemoMatchKind)
            {
                case DuoDemoMatchKind.RightNoMatch:
                    return new ProfileMatch(null, 0.0);
                case DuoDemoMatchKind.RightSuggest:
                    return profile != null
                        ? new ProfileMatch(profile, (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0)
                        : new ProfileMatch(null, 0.0);
                default:
                    return profile != null ? new ProfileMatch(profile, 0.99) : new ProfileMatch(null, 0.0);
            }
        }

        /// <summary>«Играть вдвоём» (duel, раздел 4, T107c, T107c2): показывается только когда
        /// за обоими местами закреплены профили; duo истина, оба PlayerRun получают профиль и
        /// мерки своего места, шапка называет обоих, мерки правого места дописываются версией
        /// в его профиль — текущим правый не становится (T107c3), левый игрок становится текущим
        /// в хранилище и входит как сегодня — библиотека открывается.</summary>
        internal void EnterDuo()
        {
            // закрепления и мерки читаются до ResetDuoLogin: сброс входа их обнуляет
            var left = host.DuoSlotProfiles[0];
            var leftMeasures = host.DuoRitualMeasures[0];
            var right = host.DuoSlotProfiles[1];
            var rightMeasures = host.DuoRitualMeasures[1];
            host.Duo = true;
            host.PlayersCount = 2;
            for (var i = 0; i < 2; i++)
            {
                var run = host.DuoPlayers[i];
                run.Side = i == 0 ? PlayerSide.Left : PlayerSide.Right;
                run.ProfileId = host.DuoSlotProfiles[i]?.Id;
                run.Name = host.DuoSlotProfiles[i]?.Name ?? string.Empty;
                run.BodyId = host.LoginSlots.Slots[i].Id;
                run.Measures = host.DuoRitualMeasures[i];
                run.LegM = run.Measures is { IsValid: true } m && m.LegM > 0
                    ? m.LegM
                    : host.Track?.LegLengthM ?? 0.0;
                // счёт и покрытие попытки: попытки ещё не было (заполняет ход попытки, T107d)
                run.Scorer = null;
                run.LastScore = null;
                run.CoverageSum = 0;
                run.CoverageCount = 0;
                run.LostSinceSec = null;
            }

            // мерки правого места дописываются версией в его профиль, как вход одного
            // (duel, раздел 4, T107c3): без мерок его профиль не узнать в следующий раз;
            // текущим правый не становится, список профилей обновляется
            if (right != null && rightMeasures is { IsValid: true })
            {
                var updated = right.WithVersion(rightMeasures);
                Profiles.ReplaceProfile(updated); // мерки правого места пишет владелец профилей (T112s-c5)
                host.SaveProfiles();
                host.SetProfiles(host.Profiles);
            }

            host.ResetDuoLogin(); // часы и счёт входа — с чистого листа для возможного возврата на вход
            preGame.SetDuoHeader(true, DuoHeaderText());
            preGame.SetPlayersSwitch(true, host.PlayersCount);
            if (left != null)
            {
                host.EnterAs(left, leftMeasures); // левый игрок входит, как сегодня (S60, S61)
            }
            else
            {
                host.RemeasureProfileId = null;
                preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                host.ShowPreGame(true);
            }
        }

        /// <summary>Текст плашки шапки для игры вдвоём (duel, S2, T107c): «Аня и Михаил».</summary>
        internal string DuoHeaderText()
        {
            var left = host.DuoPlayers[0].Name;
            var right = host.DuoPlayers[1].Name;
            if (left.Length == 0)
            {
                return right;
            }

            if (right.Length == 0)
            {
                return left;
            }

            return left + " и " + right;
        }

        /// <summary>Заполнение демо-игрока пары из профиля (T107c): сторона, профиль, имя, мерки.</summary>
        internal void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile)
        {
            var run = host.DuoPlayers[index];
            run.Side = side;
            run.ProfileId = profile?.Id;
            run.Name = profile?.Name ?? string.Empty;
            run.BodyId = null;
            run.Measures = profile?.Reference is { IsValid: true } m ? m : null;
            run.LegM = profile?.Reference is { IsValid: true } r && r.LegM > 0
                ? r.LegM
                : host.Track?.LegLengthM ?? 0.0;
            run.Scorer = null;
            run.LastScore = null;
            run.CoverageSum = 0;
            run.CoverageCount = 0;
            run.LostSinceSec = null;
            run.LastFrame = null;
            run.LastComparison = null;
        }
    }
}
