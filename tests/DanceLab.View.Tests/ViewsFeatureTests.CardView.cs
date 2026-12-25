using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class ViewsFeatureTests
    {
        [Fact]
        public void PickCardView_StoresCamera_AndShowsCardRows()
        {
            var (feature, host, _, preGame, _, _, _) = Make();
            host.UiMode = UiMode.Game;
            feature.SecondViewCamera = "c02"; // состояние ракурсов теперь во фиче: было умолчанием заглушки окна

            feature.PickCardView(3);

            Assert.Equal("c03", host.ViewCamera); // выбор положения запомнен
            Assert.Equal(new[]
            {
                "SetCameraPositions 9",       // каталог без видео: все девять положений
                "SetViewCamera c03 9 True",   // подпись «Ракурса» карточки в игровой форме
                "SetViewsState 1 c02",        // состояние ракурсов из хранилища
            }, preGame.Calls);
        }

        [Fact]
        public void UpdateCardViewCamera_AlienCameraCode_ShowsDefaultC01_KeepsPick()
        {
            var (feature, host, _, preGame, _, _, _) = Make();
            host.ViewCamera = "c99"; // чужой код камеры

            feature.UpdateCardViewCamera();

            // чужой код CameraNumber сжимает к 1: экран «Ракурс» показывает умолчание c01,
            // сохранённый выбор не переписывается (откат к c01 — только когда 1 нет среди
            // доступных положений с файлами; без файлов данных этот путь не проверяется)
            Assert.Equal("c99", host.ViewCamera);
            Assert.Contains("SetViewCamera c01 9 False", preGame.Calls);
            Assert.Contains("SetCameraPositions 9", preGame.Calls);
        }

        [Fact]
        public void VoiceViewAngle_OnCard_StoresCamera_AndUpdatesLabel()
        {
            var (feature, host, game, preGame, _, _, _) = Make();
            host.UiMode = UiMode.Debug;

            feature.VoiceViewAngle(7, onPause: false);

            Assert.Equal("c07", host.ViewCamera);
            Assert.Contains("SetViewCamera c07 9 False", preGame.Calls);
            Assert.Empty(game.Calls); // игровое оформление не трогается
        }

        [Fact]
        public void VoiceViewAngle_OnPause_SameCamera_ClosesCameraScreensOnly()
        {
            var (feature, host, game, _, _, attempt, _) = Make();
            host.UiMode = UiMode.Game;
            host.VideoOk = false;      // запись без видео: меняются только ракурс и экраны
            feature.CurrentCamera = "c05";

            feature.VoiceViewAngle(5, onPause: true); // выбор текущего положения

            Assert.Contains("ClosePauseCameraScreens", attempt.Calls); // экраны ракурсов закрыты (S55, поверхность хода танца T111f5b3-2)
            Assert.Equal("c05", feature.CurrentCamera); // ракурс не менялся
            Assert.Empty(game.Calls); // SetCamera не зовётся
        }
    }
}