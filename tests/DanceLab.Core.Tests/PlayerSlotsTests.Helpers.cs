using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
/// <summary>Общие помощники групп PlayerSlotsTests: построители кадра тел (перенос из PlayerSlotsTests.cs).</summary>
    internal static class PlayerSlotsTestsHelpers
    {
        internal static BodySpot B(int id, double x, double z = 2.0)
        {
            return new BodySpot(id, x, z);
        }

        internal static IReadOnlyList<BodySpot> Frame(params BodySpot[] bodies)
        {
            return bodies;
        }
    }
}
