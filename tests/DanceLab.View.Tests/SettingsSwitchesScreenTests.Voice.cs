using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DanceLab.Core.Gestures;
using DanceLab.Core.Settings;
using DanceLab.Core.Flow;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SettingsSwitchesScreenTests
    {

        /// <summary>Шапка при голосе, выключенном в настройках (S156, T156): SetTuning с
        /// voice false и статус «выключен» — кнопки микрофона нет; с включённым голосом
        /// статус «выключен» кнопку не прячет (выключен клавишей V).</summary>
        [Fact]
        public void VoiceSwitch_HidesMicrophoneButton_InHeader()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                chrome.Show(PreGameScreen.Styles); // экран голоса: кнопка микрофона видна
                chrome.SetVoice(VoiceStatus.Listening, 0.2, string.Empty);
                Assert.Equal(Visibility.Visible, chrome.VoiceButtonVisibility);

                chrome.SetTuning(new TuningSettings(2.5, nod: true, shake: true, sideArm: true, foot: true, cursorHold: true, voice: false));
                chrome.SetVoice(VoiceStatus.Off, 0.0, string.Empty);
                Assert.Equal(Visibility.Collapsed, chrome.VoiceButtonVisibility); // выключен в «Настройках»: кнопки нет
            });
        }

        /// <summary>Индикатор микрофона (кнопка и блок) виден на всех экранах до игры, кроме
        /// входа и главного меню (S3, T111f11c); перечень экранов из Enum.GetValues(PreGameScreen),
        /// видимость кнопки и блока — VoiceButtonVisibility и VoiceBoxVisibility.</summary>
        [Fact]
        public void MicrophoneButtonAndBox_VisibleOnAllPreGameScreensExceptLoginAndMenu()
        {
            StaRunner.Run(() =>
            {
                var chrome = BuildChrome();
                foreach (PreGameScreen screen in Enum.GetValues(typeof(PreGameScreen)))
                {
                    chrome.Show(screen);
                    var expected = screen == PreGameScreen.Login || screen == PreGameScreen.Menu
                        ? Visibility.Collapsed
                        : Visibility.Visible;
                    Assert.True(chrome.VoiceButtonVisibility == expected,
                        "экран «" + screen + "»: видимость кнопки микрофона не " + expected);
                    Assert.True(chrome.VoiceBoxVisibility == expected,
                        "экран «" + screen + "»: видимость блока микрофона не " + expected);
                }
            });
        }
    }
}
