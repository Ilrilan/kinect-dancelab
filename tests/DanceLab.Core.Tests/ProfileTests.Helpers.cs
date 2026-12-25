using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
/// <summary>Общие помощники групп ProfileTests: построители мерок и сверка (перенос из ProfileTests.cs).</summary>
    internal static class ProfileTestsHelpers
    {
        /// <summary>Мерки напрямую: рост, плечи, таз, руки, ноги, торс, угол.</summary>
        internal static BodyMeasures M(double height, double shoulder, double hip, double arm, double leg, double torso, double elev)
        {
            return new BodyMeasures(height, shoulder, hip, arm, leg, torso, elev);
        }

        /// <summary>Все величины растут с шагом step, чтобы медиана отличалась от среднего.</summary>
        internal static BodyMeasures Sample(double step)
        {
            return M(1.70 + step, 0.40 + step, 0.20 + step, 0.56 + step, 0.80 + step, 0.50 + step, 90 + step);
        }
        internal static BodyMeasures InvalidMeasures()
        {
            return M(double.NaN, 0.40, 0.20, 0.56, 0.80, 0.50, 90);
        }
    }
}
