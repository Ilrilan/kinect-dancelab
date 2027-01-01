// Attempt/CarrierOps.cs — операции носителя «стоит или идёт» (T111f8sl10, разбор
// Attempt/AttemptPlayback.cs): тела ResumeCarrier, ResumeTailCarrier и PauseCore перенесены
// из AttemptPlayback.cs слово в слово. Открытие меню паузы и обновление кнопки приходят
// параметрами openPauseMenu и updatePlayButton (остаются на AttemptPlayback).
using System;
using System.Globalization;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Операции носителя «стоит или идёт» (T111f8sl10): пуск с места паузы (ResumeCarrier),
    /// пуск часов хвоста музыки после конца файла (ResumeTailCarrier) и ядро паузы (PauseCore).
    /// Тела перенесены из AttemptPlayback.cs слово в слово.</summary>
    internal sealed class CarrierOps
    {
        private readonly ICarrierView media, media2, speedMedia; // виды носителей окна (T112s-c6d)
        private readonly CarrierState carrier;
        private readonly ICarrierPlaybackReader owner;
        private readonly Action openPauseMenu; // меню паузы открывает AttemptPlayback.SetPauseMenuCore(true)
        private readonly Action updatePlayButton; // кнопка плей/пауза остаётся на AttemptPlayback

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public CarrierOps(ICarrierView media, ICarrierView media2, ICarrierView speedMedia, CarrierState carrier,
            ICarrierPlaybackReader owner, Action openPauseMenu, Action updatePlayButton)
        {
            this.media = media;
            this.media2 = media2;
            this.speedMedia = speedMedia;
            this.carrier = carrier;
            this.owner = owner;
            this.openPauseMenu = openPauseMenu;
            this.updatePlayButton = updatePlayButton;
        }

        /// <summary>Ядро пуска носителя (B1): продолжение с места паузы — носитель и второй
        /// вид играются, ускоренное звучание сразу на время трека. Шаг не пишет: его пишет
        /// автомат по строке.</summary>
        internal void ResumeCarrier()
        {
            media.Play();
            carrier.Halted = false;
            if (owner.ViewCount == DanceLab.Core.Profiles.ViewModes.Max && owner.Media2Ok)
            {
                media2.Position = media.Position; // продолжение с места паузы для обоих видов (S131)
                media2.Play();
            }

            if (owner.SpeedSoundFile != null && owner.SpeedSoundOpened)
            {
                // продолжение действует на оба (T106b): второй сразу на время трека и играется
                var expectedResume = owner.ClockSeconds() / owner.SpeedSoundStep;
                speedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expectedResume));
                owner.RestartDiag("продолжение", "ожидаемая=" + expectedResume.ToString("0.000", CultureInfo.InvariantCulture));
                speedMedia.Play();
            }
        }

        /// <summary>Ядро хвоста музыки (B1): часы трека идут с места конца файла (S4, T98c),
        /// сам носитель остаётся на конце. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void ResumeTailCarrier()
        {
            owner.MusicTailClock.SetRate(owner.SpeedFactor);
            carrier.Halted = false;
        }

        /// <summary>Ядро паузы (B1): отметка отката задаётся входом, носитель и часы хвоста
        /// останавливаются, меню паузы открывается (S103), экраны ракурсов закрываются
        /// (T109le3). Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PauseCore(bool fromStopPose)
        {
            // отметка отката — суффикс .Stop шага PauseMenu.Stop строки позы остановки (C1c-1); здесь только носитель и вид
            media.Pause();
            carrier.Halted = true;
            if (owner.ViewCount == DanceLab.Core.Profiles.ViewModes.Max && owner.Media2Ok)
            {
                media2.Pause(); // пауза действует на оба вида (S131, T109zb)
            }

            if (owner.SpeedSoundFile != null)
            {
                speedMedia.Pause(); // пауза действует на оба (T106b)
            }

            if (owner.MusicEnded)
            {
                owner.MusicTailClock.SetRate(0); // пауза останавливает и часы после конца файла (S4, T98c)
            }

            openPauseMenu(); // меню паузы открывается на любой паузе трека (S103): SetPauseMenuCore(true) на AttemptPlayback
            owner.ClosePauseCameraScreensCore(); // постановка паузы закрывает экраны ракурсов, если были открыты (S103, T109le3: клавиша, кнопка и поза остановки при открытом экране)
            updatePlayButton();
        }
    }
}
