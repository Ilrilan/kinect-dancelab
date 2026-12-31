using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.View.Tests
{
    public partial class LoginPanelFitsTests
    {
        /// <summary>Подписи трёх кнопок входа влезают в свои ширины (ux-login, замечание 4,
        /// T112z-e3-b; ревью T112z-e3-b, п. 6): ширина текста по FormattedText с тем же
        /// шрифтом, что в GameButtons (18 px, полужирный), не больше ширины кнопки с запасом
        /// на рамку — на окнах 1265 на 715 и 1320 на 780.</summary>
        [Fact]
        public void SuggestLogin_ButtonLabelsFitWidths()
        {
            var measured = new System.Collections.Generic.List<(string Label, double TextWidth, double ButtonWidth)>();
            foreach (var (width, height) in new[] { (1265.0, 715.0), (1320.0, 780.0) })
            {
                LoginBuild.Build(width, height, FeedSuggest, (chrome, root) =>
                {
                    foreach (var label in new[] { "Это я", "Выбрать профиль", "Новый профиль" })
                    {
                        var button = LoginScreenProbe.ButtonByText(chrome, label);
                        if (button == null)
                        {
                            measured.Add((label, -1.0, 0.0));
                            continue;
                        }

                        var text = Assert.IsType<TextBlock>(button.Content);
                        var typeface = new System.Windows.Media.Typeface(
                            text.FontFamily, text.FontStyle, text.FontWeight, text.FontStretch);
                        var formatted = new System.Windows.Media.FormattedText(text.Text,
                            System.Globalization.CultureInfo.InvariantCulture, text.FlowDirection,
                            typeface, text.FontSize, text.Foreground, null,
                            System.Windows.Media.TextFormattingMode.Ideal, 1.0);
                        measured.Add((label, formatted.Width, button.Width));
                    }
                });
            }

            foreach (var (label, textWidth, buttonWidth) in measured)
            {
                Assert.True(textWidth >= 0.0, "кнопка «" + label + "» не найдена в ряду входа");
                Assert.True(textWidth <= buttonWidth - 4.0,
                    "подпись «" + label + "» не влезает в кнопку: текст " + textWidth.ToString("0.0")
                    + ", кнопка " + buttonWidth.ToString("0.0"));
            }
        }

        /// <summary>Состояние «Это вы?» (T110g3): ритуал Done, совпадение с «Демо» между
        /// порогами узнавания и предложения — в ряду три кнопки («Это я», «Выбрать профиль»,
        /// «Новый профиль»), как в StateChange_RebuildsRow (LoginRowStabilityTests).</summary>
        private static void FeedSuggest(PreGameChrome chrome)
        {
            var demo = DemoProfiles.Build(withDemo: true, demoCurrent: true).Profiles
                .First(p => p.Name == "Демо");
            var suggestSimilarity = (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0;
            chrome.SetRitual(new RitualState(RitualPhase.Done, 3, 1.0, null, null, true),
                new ProfileMatch(demo, suggestSimilarity), string.Empty);
        }

        /// <summary>Границы кнопки ряда входа в координатах корня (T110g3); кнопки нет — пустой.</summary>
        private static Rect ButtonBounds(Grid root, Button? button)
        {
            return button != null
                ? button.TransformToAncestor(root).TransformBounds(new Rect(button.RenderSize))
                : Rect.Empty;
        }

        /// <summary>Границы целиком внутри площади с допуском 0,5 пикселя (T110g3).</summary>
        private static bool Inside(Rect bounds, Rect area)
        {
            return !bounds.IsEmpty && !area.IsEmpty
                && bounds.Left >= area.Left - 0.5 && bounds.Top >= area.Top - 0.5
                && bounds.Right <= area.Right + 0.5 && bounds.Bottom <= area.Bottom + 0.5;
        }

        /// <summary>«Это вы?» на низкой площади 1265 на 715 (T110g3; ux-login, замечание 4,
        /// T112z-e3-b): три кнопки в один ряд (верхние края равны с точностью 0,5 пикселя)
        /// и целиком внутри блока состояния — ширины кнопок подобраны по тексту.</summary>
        [Fact]
        public void SuggestLogin_LowArea_SingleRowInsideStateBlock()
        {
            Rect state = Rect.Empty, itIsMe = Rect.Empty, pick = Rect.Empty, newProfile = Rect.Empty;
            LoginBuild.Build(1265.0, 715.0, FeedSuggest, (chrome, root) =>
            {
                state = LoginScreenProbe.StateBounds(chrome);
                itIsMe = ButtonBounds(root, LoginScreenProbe.ButtonByText(chrome, "Это я"));
                pick = ButtonBounds(root, LoginScreenProbe.ButtonByText(chrome, "Выбрать профиль"));
                newProfile = ButtonBounds(root, LoginScreenProbe.ButtonByText(chrome, "Новый профиль"));
                output.WriteLine($"state {state}, itIsMe {itIsMe}, pick {pick}, newProfile {newProfile}");
            });

            Assert.False(state.IsEmpty, "блок состояния не размечен");
            Assert.False(itIsMe.IsEmpty || pick.IsEmpty || newProfile.IsEmpty,
                "в «Это вы?» нет всех трёх кнопок ряда: «Это я» " + itIsMe.IsEmpty
                + ", «Выбрать профиль» " + pick.IsEmpty + ", «Новый профиль» " + newProfile.IsEmpty);
            Assert.True(Math.Abs(itIsMe.Top - pick.Top) < 0.5 && Math.Abs(itIsMe.Top - newProfile.Top) < 0.5,
                "ряд не на одной строке: верх «Это я» " + itIsMe.Top.ToString("0.0")
                + ", «Выбрать профиль» " + pick.Top.ToString("0.0")
                + ", «Новый профиль» " + newProfile.Top.ToString("0.0"));
            Assert.True(Inside(itIsMe, state) && Inside(pick, state) && Inside(newProfile, state),
                "кнопка ряда входа обрезана краем блока состояния: «Это я» " + itIsMe.ToString()
                + ", «Выбрать профиль» " + pick.ToString() + ", «Новый профиль» " + newProfile.ToString()
                + ", блок " + state.ToString());
        }

        /// <summary>«Это вы?» на большом окне 1920 на 1080 (T110g3): вид прежний — три кнопки
        /// на одной строке (верхние края равны с точностью 0,5 пикселя) и целиком внутри
        /// блока состояния.</summary>
        [Fact]
        public void SuggestLogin_LargeWindow_SingleRowInsideStateBlock()
        {
            Rect state = Rect.Empty, itIsMe = Rect.Empty, pick = Rect.Empty, newProfile = Rect.Empty;
            LoginBuild.Build(1920.0, 1080.0, FeedSuggest, (chrome, root) =>
            {
                state = LoginScreenProbe.StateBounds(chrome);
                itIsMe = ButtonBounds(root, LoginScreenProbe.ButtonByText(chrome, "Это я"));
                pick = ButtonBounds(root, LoginScreenProbe.ButtonByText(chrome, "Выбрать профиль"));
                newProfile = ButtonBounds(root, LoginScreenProbe.ButtonByText(chrome, "Новый профиль"));
                output.WriteLine($"state {state}, itIsMe {itIsMe}, pick {pick}, newProfile {newProfile}");
            });

            Assert.False(state.IsEmpty, "блок состояния не размечен");
            Assert.False(itIsMe.IsEmpty || pick.IsEmpty || newProfile.IsEmpty,
                "в «Это вы?» нет всех трёх кнопок ряда: «Это я» " + itIsMe.IsEmpty
                + ", «Выбрать профиль» " + pick.IsEmpty + ", «Новый профиль» " + newProfile.IsEmpty);
            Assert.True(Math.Abs(itIsMe.Top - pick.Top) < 0.5 && Math.Abs(itIsMe.Top - newProfile.Top) < 0.5,
                "ряд не на одной строке: верх «Это я» " + itIsMe.Top.ToString("0.0")
                + ", «Выбрать профиль» " + pick.Top.ToString("0.0")
                + ", «Новый профиль» " + newProfile.Top.ToString("0.0"));
            Assert.True(Inside(itIsMe, state) && Inside(pick, state) && Inside(newProfile, state),
                "кнопка ряда входа обрезана краем блока состояния: «Это я» " + itIsMe.ToString()
                + ", «Выбрать профиль» " + pick.ToString() + ", «Новый профиль» " + newProfile.ToString()
                + ", блок " + state.ToString());
        }
    }
}
