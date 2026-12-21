// T111f8k: чистые вычисления входа вдвоём (trial-duel, раздел 4, T107c2, T110aa): строка места
// для пустых, одного и двух занятых мест (встаньте на место, повторяйте за призраком, отойдите
// на шаг назад, счёт N из 3), тексты результата (войти одному?, имя профиля, «похоже, вы»,
// выберите профиль); род занятия места и кнопки места по тем же состояниям. Без окна и без STA.

using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using PlayerTrial;
using Xunit;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Вычисления DuoLoginText (T111f8k): состояние места — от счёта, закреплённого профиля,
    /// совпадения и последнего вида места; позы тела места без ног — подсказка «отойдите».
    /// </summary>
    public class DuoLoginTextTests
    {
        private static RitualState Waiting()
        {
            return new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
        }

        private static RitualState Settle()
        {
            return new RitualState(RitualPhase.Settle, 0, 0.5, null, null, true);
        }

        private static RitualState Count2()
        {
            return new RitualState(RitualPhase.ArmsUp, 2, 0.5, null, null, true);
        }

        private static RitualState Done()
        {
            return new RitualState(RitualPhase.Done, 3, 1.0, null, null, true);
        }

        private static UserProfile Profile(string name)
        {
            return UserProfile.Create(name, "#224488", new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc));
        }

        private static readonly ProfileMatch NoMatch = new ProfileMatch(null, 0.0);

        private static ReconstructedPose Pose(params ReconstructedJoint[] joints)
        {
            return new ReconstructedPose(0, new List<ReconstructedJoint>(joints));
        }

        private static ReconstructedJoint J(string name, double x, double y, double z)
        {
            return new ReconstructedJoint(name, x, y, z, JointOrigin.Measured, 1.0);
        }

        /// <summary>Поза целиком: голова и обе лодыжки на месте (S63).</summary>
        private static readonly ReconstructedPose FullPose = Pose(
            J("Head", 0, 1.7, 2.4), J("AnkleLeft", -0.1, 0, 2), J("AnkleRight", 0.1, 0, 2));

        /// <summary>Стоит слишком близко: головы нет лодыжек (S63).</summary>
        private static readonly ReconstructedPose HeadOnly = Pose(J("Head", 0, 1.7, 0.5));

        private static readonly Dictionary<int, ReconstructedPose> NoPoses = new Dictionary<int, ReconstructedPose>();

        /// <summary>Нуль занятых мест: обе строки просят встать на место (T107c2).</summary>
        [Fact]
        public void Line_ZeroOccupied_AskToTakePlaces()
        {
            Assert.Equal("Слева: встаньте на место", DuoLoginText.DuoLineText(0,
                Waiting(), finished: false, soloAsked: false, pinned: null, match: NoMatch,
                SlotView.Empty(PlayerSide.Left), NoPoses));
            Assert.Equal("Справа: встаньте на место", DuoLoginText.DuoLineText(1,
                Waiting(), finished: false, soloAsked: false, pinned: null, match: NoMatch,
                SlotView.Empty(PlayerSide.Right), NoPoses));
        }

        /// <summary>Одно место занято, второе пустое: у занятого — счёт, у пустого — «встаньте».</summary>
        [Fact]
        public void Line_OneOccupied_CountAndEmpty()
        {
            var poses = new Dictionary<int, ReconstructedPose> { { 7, FullPose } };
            var slot = new SlotView(PlayerSide.Left, 7, -0.5, 2.5, null);
            Assert.Equal("Слева: счёт 2 из 3", DuoLoginText.DuoLineText(0,
                Count2(), finished: false, soloAsked: false, pinned: null, match: NoMatch, slot, poses));
            Assert.Equal("Справа: встаньте на место", DuoLoginText.DuoLineText(1,
                Count2(), finished: false, soloAsked: false, pinned: null, match: NoMatch,
                SlotView.Empty(PlayerSide.Right), poses));
        }

        /// <summary>Два места заняты, стойка: повторяйте за призраком.</summary>
        [Fact]
        public void Line_TwoOccupied_Settle_RepeatAfterGhost()
        {
            var poses = new Dictionary<int, ReconstructedPose> { { 7, FullPose }, { 9, FullPose } };
            var left = new SlotView(PlayerSide.Left, 7, -0.5, 2.5, null);
            var right = new SlotView(PlayerSide.Right, 9, 0.5, 2.5, null);
            Assert.Equal("Слева: повторяйте за призраком", DuoLoginText.DuoLineText(0,
                Settle(), finished: false, soloAsked: false, pinned: null, match: NoMatch, left, poses));
            Assert.Equal("Справа: повторяйте за призраком", DuoLoginText.DuoLineText(1,
                Settle(), finished: false, soloAsked: false, pinned: null, match: NoMatch, right, poses));
        }

        /// <summary>Два места заняты, ног не видно: отойдите на шаг назад (S63).</summary>
        [Fact]
        public void Line_TwoOccupied_SettleLegsMissing_StepBack()
        {
            var poses = new Dictionary<int, ReconstructedPose> { { 7, HeadOnly } };
            var left = new SlotView(PlayerSide.Left, 7, -0.5, 2.5, null);
            Assert.Equal("Слева: отойдите на шаг назад", DuoLoginText.DuoLineText(0,
                Settle(), finished: false, soloAsked: false, pinned: null, match: NoMatch, left, poses));
        }

        /// <summary>Счёт окончен, показан вопрос «войти одному?» (T110aa, S21).</summary>
        [Fact]
        public void Line_FinishedAskedSolo_Question()
        {
            Assert.Equal("Слева: войти одному? Кивните — да, покачайте — нет", DuoLoginText.DuoLineText(0,
                Done(), finished: true, soloAsked: true, pinned: null, match: NoMatch,
                SlotView.Empty(PlayerSide.Left), NoPoses));
        }

        /// <summary>Тексты результата счёта: закреплённый профиль, узнанный, предложение, без совпадения.</summary>
        [Fact]
        public void Line_FinishedResultTexts()
        {
            Assert.Equal("Слева: Аня", DuoLoginText.DuoLineText(0, Done(), true, false,
                Profile("Аня"), NoMatch, SlotView.Empty(PlayerSide.Left), NoPoses));
            Assert.Equal("Слева: Гость", DuoLoginText.DuoLineText(0, Done(), true, false, null,
                new ProfileMatch(Profile("Гость"), 0.9), SlotView.Empty(PlayerSide.Left), NoPoses));
            Assert.Equal("Слева: похоже, вы Гость", DuoLoginText.DuoLineText(0, Done(), true, false, null,
                new ProfileMatch(Profile("Гость"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0),
                SlotView.Empty(PlayerSide.Left), NoPoses));
            Assert.Equal("Слева: выберите профиль", DuoLoginText.DuoLineText(0, Done(), true, false,
                null, NoMatch, SlotView.Empty(PlayerSide.Left), NoPoses));
        }

        /// <summary>Род занятия места: счёт, без совпадения, предложение, профиль (T110aa).</summary>
        [Fact]
        public void PlaceKind_ByStates()
        {
            Assert.Equal(DuoPlaceKind.Counting, DuoLoginText.DuoPlaceKindFor(false, null, NoMatch));
            Assert.Equal(DuoPlaceKind.NoMatch, DuoLoginText.DuoPlaceKindFor(true, null, NoMatch));
            Assert.Equal(DuoPlaceKind.Suggest, DuoLoginText.DuoPlaceKindFor(true, null,
                new ProfileMatch(Profile("Гость"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0)));
            Assert.Equal(DuoPlaceKind.Profile, DuoLoginText.DuoPlaceKindFor(true, null,
                new ProfileMatch(Profile("Гость"), 0.9)));
            Assert.Equal(DuoPlaceKind.Profile, DuoLoginText.DuoPlaceKindFor(true, Profile("Аня"), NoMatch));
        }

        /// <summary>Кнопки места по тем же состояниям, что и род занятия (T107c2).</summary>
        [Fact]
        public void SlotButtons_ByStates()
        {
            Assert.Equal(DuoSlotButtons.None, DuoLoginText.DuoSlotButtonsFor(false, null, NoMatch));
            Assert.Equal(DuoSlotButtons.Choose, DuoLoginText.DuoSlotButtonsFor(true, null, NoMatch));
            Assert.Equal(DuoSlotButtons.Confirm, DuoLoginText.DuoSlotButtonsFor(true, null,
                new ProfileMatch(Profile("Гость"), (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0)));
            Assert.Equal(DuoSlotButtons.Solo, DuoLoginText.DuoSlotButtonsFor(true, null,
                new ProfileMatch(Profile("Гость"), 0.9)));
            Assert.Equal(DuoSlotButtons.Solo, DuoLoginText.DuoSlotButtonsFor(true, Profile("Аня"), NoMatch));
        }
    }
}
