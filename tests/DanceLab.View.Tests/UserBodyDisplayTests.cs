// T111f8sl15 (T111f8, specs/player/trial-architecture.md): тесты сброса и показа тела
// человека — вынесенной сущности Features/UserBodyDisplay.cs. Без окна: заглушки вида и
// тела человека, реальный держатель PlayState; применение калибровки соло к пропорциям
// призрака, сброс показа без человека и сброс калибровки при смене трекера.

using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Сброс и показ тела человека без окна (T111f8sl15): пропорции призрака следуют
    /// за калибровкой соло и длиной ноги трека, сброс показа чистит состояние попытки и вид,
    /// сброс калибровки чистит пол.</summary>
    public class UserBodyDisplayTests
    {
        private static readonly Dictionary<string, LimbLengths> Bones = new Dictionary<string, LimbLengths>();

        private static (UserBodyDisplay Display, StubAttemptView View, StubAttemptBody Body, PlayState State, StubAttemptScene Scene)
            Build(CanonicalTrack? track = null)
        {
            var view = new StubAttemptView();
            var body = new StubAttemptBody();
            var state = new PlayState { LivePose01 = 0.7, LivePoseValid = true };
            var scene = new StubAttemptScene();
            var display = new UserBodyDisplay(view, body, state, () => track, () => scene);
            return (display, view, body, state, scene);
        }

        private static CanonicalFrame EmptyFrame() => new CanonicalFrame(0.0, new double[24], new bool[8], 0, 0, 0, 0, 0, 0, 0);

        [Fact]
        public void ResetUserDisplay_ClearsStateBodyAndView()
        {
            var (display, view, body, state, _) = Build();
            body.LastFrame = EmptyFrame();

            display.ResetUserDisplay();

            Assert.Null(body.LastFrame);
            Assert.Equal(0.0, state.LivePose01);
            Assert.False(state.LivePoseValid);
            Assert.Contains("SetGhostUser False", view.Calls);
        }

        [Fact]
        public void FollowSoloCalibration_TakesLegFromResultAndArmsWhenMeasured()
        {
            var (display, view, _, _, _) = Build();

            display.FollowSoloCalibration(new CalibrationResult(0.9, 0.5, 0.0, Bones));

            Assert.Equal(0.5, display.GhostLen.UpperArm);
            Assert.Equal(GhostLengths.FromLeg(0.9).LowerArm, display.GhostLen.LowerArm);
            Assert.Equal(GhostLengths.FromLeg(0.9).Thigh, display.GhostLen.Thigh);
            Assert.Contains("SetGhostLengths", view.Calls);
        }

        [Fact]
        public void FollowSoloCalibration_KeepsPrototypeArmWhenNotMeasured()
        {
            var (display, _, _, _, _) = Build();

            display.FollowSoloCalibration(new CalibrationResult(0.9, 0.0, 0.0, Bones));

            Assert.Equal(GhostLengths.FromLeg(0.9).UpperArm, display.GhostLen.UpperArm);
            Assert.Equal(GhostLengths.FromLeg(0.9).LowerArm, display.GhostLen.LowerArm);
        }

        [Fact]
        public void ResetBodyCalibration_WithoutTrack_ResetsFloorWithoutGhost()
        {
            var (display, view, _, _, scene) = Build();

            display.ResetBodyCalibration();

            Assert.Contains("ResetFloor", scene.Calls);
            Assert.DoesNotContain("SetGhostLengths", view.Calls);
        }

        [Fact]
        public void ResetBodyCalibration_WithTrack_FollowsTrackLeg()
        {
            var track = new CanonicalTrack(25.0, 0.8, new[] { EmptyFrame() });
            var (display, view, _, _, scene) = Build(track);

            display.ResetBodyCalibration();

            Assert.Contains("ResetFloor", scene.Calls);
            Assert.Contains("SetGhostLengths", view.Calls);
            Assert.Equal(GhostLengths.FromLeg(0.8).Thigh, display.GhostLen.Thigh);
            Assert.Equal(GhostLengths.FromLeg(0.8).LegLength, display.GhostLen.LegLength);
        }

        [Fact]
        public void GhostLen_StartsFromPrototypeLeg()
        {
            var (display, _, _, _, _) = Build();

            Assert.Equal(GhostLengths.FromLeg(0.8).LegLength, display.GhostLen.LegLength);
        }
    }
}
