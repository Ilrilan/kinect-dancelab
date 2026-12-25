// T111f8pr4: проверки открытия экранов редактора профилей (ProfileEditorEntry, вынесено
// из PreGameChrome.Profiles.cs): правка выбранного игрока, создание из списка и со входа,
// цвета палитры, шаг редактора, удаление. Поверхность окна — заглушка; WPF-элементов нет,
// но профиль создаётся как в ProfileContentBuilderTests — STA-поток (StaRunner), окно
// не создаётся.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Открытие экранов редактора профилей (T111f8pr4): возвраты, закрытие,
    /// имя и цвет, шаг редактора, удаление.</summary>
    public class ProfileEditorEntryTests
    {
        /// <summary>Подставная поверхность окна: журнал показов экранов и поля редактора.</summary>
        private sealed class StubHost : IProfileEditorEntryHost
        {
            public List<PreGameScreen> Shown { get; } = new List<PreGameScreen>();
            public Dictionary<string, UserProfile> Profiles { get; } = new Dictionary<string, UserProfile>();
            public string EditorName { get; set; } = string.Empty;
            public bool LoginDuoCreateMode { get; set; }
            public string? SelectedProfileId { get; set; }
            public UserProfile? ProfileById(string id) => Profiles.TryGetValue(id, out var profile) ? profile : null;
            public void Show(PreGameScreen screen) => Shown.Add(screen);
            public string[] ProfilePalette { get; } = { "#7FD3FF", "#FFC24A", "#9BDA8A", "#F28BB4", "#C6A9F5", "#F2F3F5" };
            public PreGameScreen EditBack { get; set; }
            public bool EditBackCloses { get; set; }
            public int EditorColorIndex { get; set; } = -1;
            public string? DeleteProfileId { get; set; }
        }

        /// <summary>Профиль игрока: имя и цвет, история мерок пуста.</summary>
        private static UserProfile Profile(string name, string colorHex) =>
            UserProfile.Create(name, colorHex, new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc));

        /// <summary>(1) «Изменить» на «Профиле»: возврат на «Профиль» без закрытия, имя
        /// профиля, идентификатор правки, экран «Изменить» показан.</summary>
        [Fact]
        public void OpenProfileEdit_SetsProfileBack_KeepsScreens_SetsName()
        {
            StaRunner.Run(() =>
            {
                var profile = Profile("Алиса", "#7FD3FF");
                var host = new StubHost { SelectedProfileId = profile.Id };
                host.Profiles[profile.Id] = profile;
                var entry = new ProfileEditorEntry(host);
                entry.OpenProfileEdit();
                Assert.Equal(PreGameScreen.Profile, host.EditBack);
                Assert.False(host.EditBackCloses);
                Assert.Equal("Алиса", host.EditorName);
                Assert.Equal(profile.Id, entry.EditingProfileId);
                Assert.Equal(new[] { PreGameScreen.ProfileEdit }, host.Shown);
            });
        }

        /// <summary>(2) «Новый профиль» списка «Кто играет»: возврат на «Кто играет» без
        /// закрытия, имя пусто, идентификатора нет, экран «Изменить» показан.</summary>
        [Fact]
        public void OpenNewProfileFromList_SetsListBack_KeepsScreens()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost();
                var entry = new ProfileEditorEntry(host);
                entry.OpenNewProfileFromList();
                Assert.Equal(PreGameScreen.Profiles, host.EditBack);
                Assert.False(host.EditBackCloses);
                Assert.Equal(string.Empty, host.EditorName);
                Assert.Null(entry.EditingProfileId);
                Assert.Equal(new[] { PreGameScreen.ProfileEdit }, host.Shown);
            });
        }

        /// <summary>(3) «Новый профиль» со входа: экраны профилей закрываются, возврат на
        /// «Профиль», экран «Изменить» показан.</summary>
        [Fact]
        public void OpenNewProfileScreen_ClosesProfileScreens()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost();
                var entry = new ProfileEditorEntry(host);
                entry.OpenNewProfileScreen();
                Assert.True(host.EditBackCloses);
                Assert.Equal(PreGameScreen.Profile, host.EditBack);
                Assert.Null(entry.EditingProfileId);
                Assert.Equal(new[] { PreGameScreen.ProfileEdit }, host.Shown);
            });
        }

        /// <summary>(4) Цвет профиля: из палитры даёт индекс пятна, чужой цвет даёт нулевой.</summary>
        [Fact]
        public void ProfileColour_SetsPaletteSpot_UnknownGivesZero()
        {
            StaRunner.Run(() =>
            {
                var palette = Profile("Алиса", "#FFC24A"); // второй цвет палитры
                var host = new StubHost { SelectedProfileId = palette.Id };
                host.Profiles[palette.Id] = palette;
                var entry = new ProfileEditorEntry(host);
                entry.OpenProfileEdit();
                Assert.Equal(1, host.EditorColorIndex);
                var unknown = Profile("Борис", "#ABCDEF"); // цвета нет в палитре
                host.Profiles[unknown.Id] = unknown;
                host.SelectedProfileId = unknown.Id;
                entry.OpenProfileEdit();
                Assert.Equal(0, host.EditorColorIndex);
            });
        }

        /// <summary>(5) Шаг редактора: место входа вдвоём даёт DuoNew, правка — Edit,
        /// создание со входа — New, создание из списка — NewFromList.</summary>
        [Fact]
        public void EditorStep_ReturnsModeByState()
        {
            StaRunner.Run(() =>
            {
                var profile = Profile("Алиса", "#7FD3FF");
                var host = new StubHost();
                host.Profiles[profile.Id] = profile;
                var entry = new ProfileEditorEntry(host);
                host.LoginDuoCreateMode = true;
                Assert.Equal("DuoNew", entry.EditorStep());
                host.LoginDuoCreateMode = false;
                host.SelectedProfileId = profile.Id;
                entry.OpenProfileEdit();
                Assert.Equal("Edit", entry.EditorStep());
                entry.OpenNewProfileScreen();
                Assert.Equal("New", entry.EditorStep());
                entry.OpenNewProfileFromList();
                Assert.Equal("NewFromList", entry.EditorStep());
            });
        }

        /// <summary>(6) «Удалить» на «Профиле» с выбранным игроком: идентификатор уходит в
        /// ленивый вид удаления, экран «Удалить» показан.</summary>
        [Fact]
        public void OpenProfileDelete_SetsSelectedId_ShowsDelete()
        {
            StaRunner.Run(() =>
            {
                var profile = Profile("Алиса", "#7FD3FF");
                var host = new StubHost { SelectedProfileId = profile.Id };
                var entry = new ProfileEditorEntry(host);
                entry.OpenProfileDelete();
                Assert.Equal(profile.Id, host.DeleteProfileId);
                Assert.Equal(new[] { PreGameScreen.ProfileDelete }, host.Shown);
            });
        }

        /// <summary>(7) «Удалить» без выбранного игрока: идентификатор не ставится, экран
        /// «Удалить» всё равно показан.</summary>
        [Fact]
        public void OpenProfileDelete_WithoutSelected_KeepsId_ShowsDelete()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost();
                var entry = new ProfileEditorEntry(host);
                entry.OpenProfileDelete();
                Assert.Null(host.DeleteProfileId);
                Assert.Equal(new[] { PreGameScreen.ProfileDelete }, host.Shown);
            });
        }
    }
}
