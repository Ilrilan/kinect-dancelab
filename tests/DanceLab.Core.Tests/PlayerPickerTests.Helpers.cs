using System;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class PlayerPickerTests
    {
        internal const double Dt = 1.0 / 30.0;

        /// <summary>Мерки первого сложения: рост 1,70 м.</summary>
        internal static BodyMeasures M0()
        {
            return new BodyMeasures(1.70, 0.40, 0.30, 0.55, 0.85, 0.55, 10.0);
        }

        /// <summary>Мерки второго сложения: рост на 15 см больше, плечи шире на 10 %.</summary>
        internal static BodyMeasures M1()
        {
            return new BodyMeasures(1.85, 0.44, 0.30, 0.55, 0.85, 0.55, 10.0);
        }

        /// <summary>Человек кадра: корень на высоте 1 м, без мерок, если не сказано другое.</summary>
        internal static PersonAt P(int id, double depthM, double x = 0.0, double y = 1.0, BodyMeasures? measures = null)
        {
            return new PersonAt(id, depthM, x, y, measures);
        }

        /// <summary>Подаёт один и тот же состав кадра по 1/30 с от fromSec до toSec.</summary>
        internal static void Run(PlayerPicker picker, double fromSec, double toSec, params PersonAt[] people)
        {
            for (var t = fromSec; t <= toSec + 1e-9; t += Dt)
            {
                picker.Update(t, people);
            }
        }
    }
}
