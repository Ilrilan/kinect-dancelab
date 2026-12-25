// T111f8pr3: безоконные проверки построения содержания экранов профилей (ProfileContentBuilder,
// вынесено из PreGameChrome.Profiles.cs): экран «Профиль» без игрока и с игроком, повторная
// сборка карточки, поиск по идентификатору, строки-карточки, содержание «Изменить» без поля
// имени. WPF-элементы живут в STA-потоке (StaRunner), окно не создаётся — как в
// RecordCardStateTests.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Построение содержания экранов профилей (T111f8pr3): «Профиль», карточка,
    /// поиск профиля, строки-карточки, содержание «Изменить».</summary>
    public class ProfileContentBuilderTests
    {
        /// <summary>Подставная поверхность окна: поле содержания, журнал строк состояния, полосы.</summary>
        private sealed class StubHost : IProfileContentHost
        {
            public List<string> Calls { get; } = new List<string>();
            public List<BandItem[]> Bands { get; } = new List<BandItem[]>();
            public Panel ContentPanel { get; } = new Grid();
            public List<FrameworkElement?> ContentRowElements { get; } = new List<FrameworkElement?>();
            public List<Button> ContentRowButtons { get; } = new List<Button>();
            public TextBlock? ContentRowLabel { get; set; }
            public string? SelectedProfileId { get; set; }
            public ProfileStoreState ProfileState { get; set; } = new ProfileStoreState(new UserProfile[0], null);
            public string ProfileStatusText { get; set; } = string.Empty;
            public double LayoutHeight { get; set; } = 800.0;
            public TextBox? EditorNameField { get; set; }
            public Brush ColorBrush(string colorHex) => Brushes.SteelBlue;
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

        /// <summary>(1) Игрок не выбран: сводка зовёт выбрать, строка состояния получает её,
        /// полоса закрыта, карточка не строится.</summary>
        [Fact]
        public void NoPlayer_ShowsPrompt_ClosesBand_SkipsCard()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { SelectedProfileId = null, ProfileState = State(Profile("Алиса")) };
                var builder = new ProfileContentBuilder(host);
                builder.RebuildProfile();
                Assert.Equal("Выберите профиль или создайте новый", host.ProfileStatusText);
                Assert.Equal(new[] { "SetStatusLine Выберите профиль или создайте новый", "SetBand 0" }, host.Calls);
                Assert.Empty(host.ContentPanel.Children);
            });
        }

        /// <summary>(2) Игрок выбран: полоса из шести пунктов, карточка с именем игрока в поле
        /// содержания, строка подсказки пуста.</summary>
        [Fact]
        public void PlayerSelected_SetsBandOfSix_BuildsNameCard()
        {
            StaRunner.Run(() =>
            {
                var profile = Profile("Алиса");
                var host = new StubHost { SelectedProfileId = profile.Id, ProfileState = State(profile) };
                var builder = new ProfileContentBuilder(host);
                builder.RebuildProfile();
                Assert.Equal(6, host.Bands[host.Bands.Count - 1].Length);
                Assert.Equal("SetStatusLine ", host.Calls[host.Calls.Count - 1]);
                Assert.Single(host.ContentPanel.Children);
                var card = Assert.IsType<Border>(host.ContentPanel.Children[0]);
                var column = Assert.IsType<StackPanel>(card.Child);
                var name = Assert.IsType<TextBlock>(column.Children[0]);
                Assert.Equal("Алиса", name.Text);
            });
        }

        /// <summary>(3) Повторная сборка убирает старую карточку: в поле содержания одна.</summary>
        [Fact]
        public void RebuildTwice_KeepsSingleCard()
        {
            StaRunner.Run(() =>
            {
                var profile = Profile("Алиса");
                var host = new StubHost { SelectedProfileId = profile.Id, ProfileState = State(profile) };
                var builder = new ProfileContentBuilder(host);
                builder.RebuildProfile();
                builder.RebuildProfile();
                Assert.Single(host.ContentPanel.Children);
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

        /// <summary>(7) BuildEditorContent без поля имени ничего не меняет: поле содержания
        /// пусто, строки состояния и полоса не тронуты.</summary>
        [Fact]
        public void BuildEditorContent_WithoutNameField_DoesNothing()
        {
            StaRunner.Run(() =>
            {
                var host = new StubHost { EditorNameField = null };
                var builder = new ProfileContentBuilder(host);
                builder.BuildEditorContent(null);
                Assert.Empty(host.ContentPanel.Children);
                Assert.Empty(host.Calls);
            });
        }
    }
}
