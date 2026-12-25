// MainWindow.PlayGate.cs — ожидание позы: пересылки области в AttemptFeature.
// Фича вынесена в Features/AttemptFeature.cs (T111f5b, specs/player/trial-architecture.md,
// «Шаблон выноса фичи»): методы области переехали туда слово в слово (принцип 11); здесь
// остались пересылки для чужих вызовов (шаг 5 шаблона).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;


namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {
        // --- Пересылки: методы зовутся из других областей окна и из проверок (шаблон, шаг 5) ---

        private void UpdateStopPoseTick(double t) => attemptFeature.UpdateStopPoseTick(t);

        /// <summary>Интервалы эталона позы остановки: владелец — StopPoseWatcher во фиче (T111f8c);
        /// свойство-пересылка с прежним именем для Regression/UiRegression.cs и Regression/DuoRegression.cs
        /// (читают stopPoseIntervals.Count, подставляют список через SetStopPoseIntervals).</summary>
        internal IReadOnlyList<(double FromSec, double ToSec)> stopPoseIntervals // internal: Regression/UiStopPosePauseRegression (T111f8sr)
        {
            get => attemptFeature.StopPoseIntervals;
            set => attemptFeature.SetStopPoseIntervals(value);
        }

        internal void ResetStopPoseTrackers() => attemptFeature.ResetStopPoseTrackers(); // internal: Regression/UiPauseVoiceViewsRegression.cs (T111f8sr)

        internal void RecomputeStopPoseIntervals() => attemptFeature.RecomputeStopPoseIntervals(); // internal: Regression/UiPauseVoiceViewsRegression.cs (T111f8sr)

        private bool StartGateWanted() => attemptFeature.StartGateWanted();


        internal void UpdateStartGateTick() => attemptFeature.UpdateStartGateTick();
    }
}
