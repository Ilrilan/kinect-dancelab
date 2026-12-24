// <summary>
// Ядро позы остановки (specs/player/trial-dance-flow.md, Contract, тесты): срабатывание через
// HoldSec ровно одним кадром Fired, часы трека вдвое медленнее реального времени, сброс счёта
// при опускании руки, стойка за десять секунд не срабатывает, движение другой руки ломает
// неподвижность, нарушение 0,2 с не сбрасывает и 0,4 с сбрасывает, без человека всё сбрасывается,
// поиск интервалов в синтетическом эталоне, демо-кадр StopPoseDemo проходит условие позы.
// </summary>

using System;
using DanceLab.Core.Canonical;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Общие помощники тестов позы остановки (выделены из StopPoseTests.cs при дроблении, T111f8u5): шаг кадров и построители кадров стойки и позы в системе торса.
    /// </summary>
    internal static class StopPoseHelpers
    {
        /// <summary>Шаг подачи кадров, секунды (0,25 — точное двоичное число, накопление без дрейфа).</summary>
        internal const double Step = 0.25;

        /// <summary>Кадр стойки: руки вдоль тела на 8° от вертикали, ноги как в стойке, корень на месте.</summary>
        internal static CanonicalFrame StanceFrame(double tSec)
        {
            return PoseFrame(tSec, 8.0, 8.0);
        }

        /// <summary>
        /// Кадр в системе торса: левое плечо на leftDeg от вертикали (в сторону левой руки, плюс x),
        /// правое на rightDeg (в сторону правой руки, минус x), предплечья вдоль плеч, ноги чуть врозь
        /// как в стойке RitualDemo; торс вертикален (heading 0, lean 0), корень без сдвига.
        /// </summary>
        internal static CanonicalFrame PoseFrame(double tSec, double leftDeg, double rightDeg, double rootForward = 0.0, double rootSide = 0.0)
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            SetArm(bones, 0, leftDeg, 1.0);   // uArmL
            SetArm(bones, 1, rightDeg, -1.0); // uArmR
            SetArm(bones, 2, leftDeg, 1.0);   // lArmL
            SetArm(bones, 3, rightDeg, -1.0); // lArmR
            SetLeg(bones, 4, 0.01);           // thighL
            SetLeg(bones, 5, -0.01);          // thighR
            SetLeg(bones, 6, 0.0);            // shinL
            SetLeg(bones, 7, 0.0);            // shinR

            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < valid.Length; i++)
            {
                valid[i] = true;
            }

            return new CanonicalFrame(tSec, bones, valid, 0.0, 0.0, 0.0, rootForward, rootSide, 1.14, 0.0);
        }

        /// <summary>Плечо и предплечье стороны sign на angleDeg от вертикали вниз.</summary>
        internal static void SetArm(double[] bones, int index, double angleDeg, double sign)
        {
            var e = angleDeg * Math.PI / 180.0;
            bones[index * 3] = sign * Math.Sin(e);
            bones[(index * 3) + 1] = -Math.Cos(e);
            bones[(index * 3) + 2] = 0.0;
        }

        /// <summary>Кость ноги: направление (x, −1, 0), нормализованное, как бедро стойки (0,01, −0,42).</summary>
        internal static void SetLeg(double[] bones, int index, double x)
        {
            var length = Math.Sqrt((x * x) + 1.0);
            bones[index * 3] = x / length;
            bones[(index * 3) + 1] = -1.0 / length;
            bones[(index * 3) + 2] = 0.0;
        }
    }
}
// <summary>
// Ядро позы остановки (specs/player/trial-dance-flow.md, Contract, тесты): срабатывание через
// HoldSec ровно одним кадром Fired, часы трека вдвое медленнее реального времени, сброс счёта
// при опускании руки, стойка за десять секунд не срабатывает, движение другой руки ломает
// неподвижность, нарушение 0,2 с не сбрасывает и 0,4 с сбрасывает, без человека всё сбрасывается,
// поиск интервалов в синтетическом эталоне, демо-кадр StopPoseDemo проходит условие позы.
// </summary>

