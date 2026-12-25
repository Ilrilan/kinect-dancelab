
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class SceneSetupFeatureTests
    {
        private static readonly (double U, double V)[] SetupTargets =
        {
            (0.5, 0.5), (0.15, 0.85), (0.85, 0.85), (0.85, 0.15), (0.15, 0.15)
        };

        private readonly RecordingView view = new RecordingView();
        private readonly RecordingHost host = new RecordingHost();
        private readonly CheckActionsStub sceneCheck = new CheckActionsStub();
        private readonly SceneSetupFeature feature;
        private readonly RecordingPreGameFlow preGameFlow = new RecordingPreGameFlow();

        public SceneSetupFeatureTests()
        {
            // журнал null: устройство не проверяется без окна; правило приёма показов — тот же
            // класс, что в окне (в тесте создаёт заглушка); запись сцены — заглушка фичи проверки
            feature = new SceneSetupFeature(
                host, view, null,
                new SceneSetupShowAccept(TuningSettings.DefaultHoldSec, 3.0),
                sceneCheck,
                preGameFlow);
        }

        private static ScreenAim Aim(double u = 0.5, double v = 0.5)
        {
            return new ScreenAim(u, v, new AimRay(new Vec3(0, 0, 0), new Vec3(0, 0, 1)));
        }
    }
}
