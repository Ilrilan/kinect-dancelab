// Regression/DuoGestureFloorRegression.cs — сегмент «прямые проверки помощников duo: выбор
// позы для жестов и демо-кадр на полу» прогона duo (trial-duel, T107f, T107f2, S10, S12,
// нарезка DuoRegression.cs, T111f8sr15, specs/player/trial-architecture.md): функция выбора
// напрямую — левое место занято, тело левого; левое пустое — тело правого; оба пусты — null;
// DemoFrameOnFloor опускает высоту корня на поправку, остальные поля те же, исходный кадр
// не изменён (клон массивов). Код перенесён слово в слово (T111f8sr15); к журналу проверок —
// через checks; окно сегменту не нужно.
using System;
using System.Globalization;
using System.Linq;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;

namespace PlayerTrial
{
    /// <summary>Сегмент «прямые проверки помощников duo: выбор позы жестов и демо-кадр
    /// на полу» прогона duo (T107f, T107f2, S10, S12).</summary>
    internal sealed class DuoGestureFloorRegression
    {
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public DuoGestureFloorRegression(RegressionChecks checks, CultureInfo inv)
        {
            this.checks = checks;
            this.inv = inv;
        }

        public void Run()
        {
            // 14: выбор позы для жестов при duo (S10, T107f) — функция выбора напрямую:
            // левое место занято — тело левого, левое пустое — тело правого, оба пусты — null
            var viewsBothOccupied = new[]
            {
                new SlotView(PlayerSide.Left, 11, -0.6, 2.5, null),
                new SlotView(PlayerSide.Right, 12, 0.6, 2.5, null),
            };
            var viewsLeftEmpty = new[]
            {
                SlotView.Empty(PlayerSide.Left),
                new SlotView(PlayerSide.Right, 12, 0.6, 2.5, null),
            };
            var viewsBothEmpty = new[]
            {
                SlotView.Empty(PlayerSide.Left),
                SlotView.Empty(PlayerSide.Right),
            };
            checks.Say("шаг=жесты-выбор оба=" + DuoGestureBody.IdFor(viewsBothOccupied)?.ToString(inv)
                + " лев-пуст=" + DuoGestureBody.IdFor(viewsLeftEmpty)?.ToString(inv)
                + " оба-пуст=" + (DuoGestureBody.IdFor(viewsBothEmpty)?.ToString(inv) ?? "null"));
            checks.Assert(DuoGestureBody.IdFor(viewsBothOccupied) == 11
                        && DuoGestureBody.IdFor(viewsLeftEmpty) == 12
                        && DuoGestureBody.IdFor(viewsBothEmpty) == null,
                "выбор позы жестов при duo: левое место занято — поза левого, левое пустое — поза правого",
                "оба=" + DuoGestureBody.IdFor(viewsBothOccupied)?.ToString(inv)
                + ", лев-пуст=" + DuoGestureBody.IdFor(viewsLeftEmpty)?.ToString(inv)
                + ", оба-пуст=" + (DuoGestureBody.IdFor(viewsBothEmpty)?.ToString(inv) ?? "null"));

            // демонстрационный кадр на полу (S12, T107f2): DemoFrameOnFloor опускает высоту
            // корня на поправку, остальные поля те же, исходный кадр не изменён (клон массивов)
            var floorBones = new double[CanonicalFrame.BoneCount * 3];
            for (var b = 0; b < floorBones.Length; b++)
            {
                floorBones[b] = 0.01 * b - 0.12;
            }

            var floorValid = new bool[CanonicalFrame.BoneCount];
            floorValid[2] = true;
            var floorFrame = new CanonicalFrame(1.25, floorBones, floorValid,
                0.1, 0.2, 0.3, -0.4, 0.5, 0.9, 0.7, 0.05, new double[] { 1, 0, 0, 0, 1, 0, 0, 0, 1 });
            var onFloor = MainWindow.DemoFrameOnFloor(floorFrame, 0.4);
            var onFloorBonesSame = onFloor.Bones.SequenceEqual(floorFrame.Bones)
                && onFloor.BoneValid.SequenceEqual(floorFrame.BoneValid);
            onFloor.Bones[0] += 5; // правка копии не должна задеть исходный кадр
            checks.Say("шаг=демо-пол корень=" + onFloor.RootHeight.ToString("0.000", inv)
                + " исходник=" + floorFrame.RootHeight.ToString("0.000", inv)
                + " кости-те-же=" + onFloorBonesSame.ToString(inv)
                + " исходник-цел=" + (floorFrame.Bones[0] == floorBones[0]).ToString(inv));
            checks.Assert(Math.Abs(onFloor.RootHeight - (floorFrame.RootHeight - 0.4)) < 1e-9
                        && onFloor.TSec == floorFrame.TSec
                        && onFloor.RootForward == floorFrame.RootForward
                        && onFloor.RootSide == floorFrame.RootSide
                        && onFloor.HeadingRad == floorFrame.HeadingRad
                        && onFloor.TorsoLeanRad == floorFrame.TorsoLeanRad
                        && onFloorBonesSame
                        && floorFrame.Bones[0] == floorBones[0],
                "DemoFrameOnFloor: высота корня минус поправка, остальные поля те же, исходный кадр не изменён",
                "корень=" + onFloor.RootHeight.ToString("0.000", inv)
                + ", исходник=" + floorFrame.RootHeight.ToString("0.000", inv)
                + ", кости-те-же=" + onFloorBonesSame.ToString(inv)
                + ", исходник-цел=" + (floorFrame.Bones[0] == floorBones[0]).ToString(inv));
        }
    }
}
