// T111f8pr3; T112s-c6h: безоконные проверки построения содержания экранов профилей
// (ProfileContentBuilder): экран «Профиль» без игрока и с игроком, повторная сборка карточки,
// поиск по идентификатору, строки-карточки, содержание «Изменить». Заглушка IProfileContentHost
// записывает вызовы операций окна; настоящие элементы WPF проверяет PreGameChromeContentTests.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Построение содержания экранов профилей (T111f8pr3; T112s-c6h): «Профиль»,
    /// карточка, поиск профиля, строки-карточки, содержание «Изменить».</summary>
    public class ProfileContentBuilderTests
    {
        /// <summary>Подставная поверхность окна: журнал вызовов операций окна и полос.</summary>
        private sealed class StubHost : IProfileContentHost
        {
            public List<string> Calls { get; } = new List<string>();
            public List<BandItem[]> Bands { get; } = new List<BandItem[]>();
            public string? SelectedProfileId { get; set; }
            public ProfileStoreState ProfileState { get; set; } = new ProfileStoreState(new UserProfile[0], null);
            public string ProfileStatusText { get; set; } = string.Empty;
            public void ClearContent() => Calls.Add("ClearContent");
            public void ShowProfileCard(string name, string colorHex, string summary)
                => Calls.Add("ShowProfileCard " + name + " | " + colorHex + " | " + summary);
            public void ShowNameEditor(string measuresText)
                => Calls.Add("ShowNameEditor " + measuresText);
            public void SetStatusLine(string text) => Calls.Add("SetStatusLine " + text);
            public void SetBand(bool paged, params BandItem[] items)
            {
                Calls.Add("SetBand " + items.Length);
                Bands.Add(items);
            }
        }

        /// <summary>Профиль игрока: имя и цвет, история мерок пуста.</summary>
        private static UserProfile Profile(string name) => UserProfile.Create(name, "#7FD3FF", new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc));

        /// <summary>Состояние хранилища профилей с данными игроками.</summary>
        private static ProfileStoreState State(params UserProfile[] profiles) => new ProfileStoreState(profiles, null);

        /// <summary>(1) Игрок не выбран: очистка содержания, сводка зовёт выбрать, строка
        /// состояния получает её, полоса закрыта, карточка не строится.</summary>
        [Fact]
        public void NoPlayer_ShowsPrompt_ClosesBand_SkipsCard()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { SelectedProfileId = null, ProfileState = State(Profile("Алиса")) };
                var builder = new ProfileContentBuilder(host);
                builder.RebuildProfile();
                Assert.Equal("Выберите профиль или создайте новый", host.ProfileStatusText);
                Assert.Equal(new[] { "ClearContent", "SetStatusLine Выберите профиль или создайте новый", "SetBand 0" }, host.Calls);
                Assert.DoesNotContain(host.Calls, call => call.StartsWith("ShowProfileCard"));
            });
        }

        /// <summary>(2) Игрок выбран: очистка, полоса из шести пунктов, пустая строка подсказки
        /// и ShowProfileCard с именем, цветом и текстом мерок.</summary>
        [Fact]
        public void PlayerSelected_SetsBandOfSix_BuildsNameCard()
        {
            StaRunner.Run(() =>
            {
                var profile = Profile("Алиса");
                var measures = ProfileTexts.MeasuresText(profile);
                var host = new StubHost { SelectedProfileId = profile.Id, ProfileState = State(profile) };
                var builder = new ProfileContentBuilder(host);
                builder.RebuildProfile();
                Assert.Equal(6, host.Bands[host.Bands.Count - 1].Length);
                Assert.Equal(new[]
                {
                    "ClearContent",
                    "SetBand 6",
                    "SetStatusLine ",
                    "ShowProfileCard Алиса | #7FD3FF | " + measures,
                }, host.Calls);
            });
        }

        /// <summary>(3) Повторная сборка вызывает очистку и ShowProfileCard дважды по порядку.</summary>
        [Fact]
        public void RebuildTwice_KeepsSingleCard()
        {
            StaRunner.Run(() =>
            {
                var profile = Profile("Алиса");
                var measures = ProfileTexts.MeasuresText(profile);
                var host = new StubHost { SelectedProfileId = profile.Id, ProfileState = State(profile) };
                var builder = new ProfileContentBuilder(host);
                builder.RebuildProfile();
                builder.RebuildProfile();
                Assert.Equal(new[]
                {
                    "ClearContent",
                    "SetBand 6",
                    "SetStatusLine ",
                    "ShowProfileCard Алиса | #7FD3FF | " + measures,
                    "ClearContent",
                    "SetBand 6",
                    "SetStatusLine ",
                    "ShowProfileCard Алиса | #7FD3FF | " + measures,
                }, host.Calls);
            });
        }

        /// <summary>(4) ProfileById находит игрока по идентификатору и даёт null для чужого.</summary>
        [Fact]
        public void ProfileById_FindsById_NullForUnknown()
        {
            StaRunner.Run(() =>
            {
                var profile = Profile("Алиса");
                var host = new StubHost { ProfileState = State(profile) };
                var builder = new ProfileContentBuilder(host);
                Assert.Same(profile, builder.ProfileById(profile.Id));
                Assert.Null(builder.ProfileById("no-such-id"));
            });
        }

        /// <summary>(5) MakeRowCard ставит всплывающую подсказку «подсказка: текст» и перенос
        /// строки на ярлыке.</summary>
        [Fact]
        public void MakeRowCard_SetsTooltipAndWrap()
        {
            StaRunner.Run(() =>
            {
                var builder = new ProfileContentBuilder(new StubHost());
                var button = builder.MakeRowCard("текст", "подсказка");
                Assert.Equal("подсказка: текст", button.ToolTip);
                var label = Assert.IsType<TextBlock>(button.Content);
                Assert.Equal(TextWrapping.Wrap, label.TextWrapping);
            });
        }

        /// <summary>(6) Вариант с целью ставит команду Press и цель строки-карточки.</summary>
        [Fact]
        public void MakeRowCardWithTarget_SetsPressAndTarget()
        {
            StaRunner.Run(() =>
            {
                var builder = new ProfileContentBuilder(new StubHost());
                var button = builder.MakeRowCard("текст", "подсказка", "History.Open");
                Assert.Equal(CommandKind.Press, FlowDecl.GetKind(button));
                Assert.Equal("History.Open", FlowDecl.GetTarget(button));
            });
        }

        /// <summary>(7) BuildEditorContent передаёт текст мерок в ShowNameEditor (для null —
        /// текст по умолчанию, для профиля — сводку мерок; проверка editorNameField == null
        /// живёт в PreGameChrome.ShowNameEditor и проверяется в PreGameChromeContentTests).</summary>
        [Fact]
        public void BuildEditorContent_PassesMeasuresTextToShowNameEditor()
        {
            StaRunner.Run(() =>
            {
                var profile = Profile("Алиса");
                var measures = ProfileTexts.MeasuresText(profile);
                var host = new StubHost { ProfileState = State(profile) };
                var builder = new ProfileContentBuilder(host);
                builder.BuildEditorContent(null);
                builder.BuildEditorContent(profile);
                Assert.Equal(new[]
                {
                    "ShowNameEditor Мерок появятся после входа",
                    "ShowNameEditor " + measures,
                }, host.Calls);
            });
        }
    }
}
