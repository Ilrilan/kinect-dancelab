// ViewsFeatureTests.cs — безоконная проверка фичи «Ракурсы и второй ракурс» (T111f5b,
// specs/player/architecture.md, раздел «Фичи», шаблон выноса фичи п. 6): фича с
// подставными поверхностями — записывающие заглушки вида (IViewsView, IViewsPreGameView)
// и окна (IViewsHost); после вызова метода фичи заглушка хранит вызовы вида и окна с
// аргументами, а состояние фичи меняется как в сегодняшнем коде. Методы, работающие
// с медиа, элементами управления и таймерами, без окна не проверяются и перечислены
// в отчёте T111f5b (UpdateSecondView, UpdateSecondViewLabel, ApplySecondViewSource,
// SetViewCount на смену числа, SwitchAngle с видео, PopulateAngles, AddRingButton,
// StyleRingButton, YawRad). Значение кадра проверяется в ViewsFeatureTests.Zoom.cs (T111f12c).
// Окно не создаётся.
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фича ракурсов и второго вида без окна: подписи ракурсов, выбор положения
    /// карточки, состояние рядов «Ракурс»/«Ракурсы эталона» на заглушках вида, сохранение
    /// выбора в хранилище оформления.</summary>
    public partial class ViewsFeatureTests : IDisposable
    {
        [Fact]
        public void AngleButtonLabel_Game_ShowsNumberWithoutLeadingZero()
        {
            var (feature, host, _, _, _, _, _) = Make();
            host.UiMode = UiMode.Game;

            Assert.Equal("5", feature.AngleButtonLabel("c05"));
            Assert.Equal("1", feature.AngleButtonLabel("c01"));
        }

        [Fact]
        public void AngleButtonLabel_Debug_ShowsCameraCode()
        {
            var (feature, host, _, _, _, _, _) = Make();
            host.UiMode = UiMode.Debug;

            Assert.Equal("c05", feature.AngleButtonLabel("c05"));
        }

        [Fact]
        public void CameraNumber_ParsesCode_OutOfRangeAndAlienDefaultToOne()
        {
            Assert.Equal(7, ViewsFeature.CameraNumber("c07"));
            Assert.Equal(9, ViewsFeature.CameraNumber("c09"));
            Assert.Equal(1, ViewsFeature.CameraNumber("c99")); // вне 1..9 — умолчание
            Assert.Equal(1, ViewsFeature.CameraNumber("x"));   // чужой код — умолчание
            Assert.Equal(1, ViewsFeature.CameraNumber(null));
        }
    }
}