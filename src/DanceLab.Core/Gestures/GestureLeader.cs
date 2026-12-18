using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;

namespace DanceLab.Core.Gestures
{
    /// <summary>Шаг обучения жестам (specs/player/trial-gesture-menu.md, T74).</summary>
    public enum TutorialStep
    {
        /// <summary>Наведение: рука поднимается в сторону экрана, появляется курсор.</summary>
        Point,

        /// <summary>Кивок: быстрое нажатие.</summary>
        Nod,

        /// <summary>Покачивание: «нет» и «назад».</summary>
        Shake,

        /// <summary>Остановка танца: поза остановки держится четыре секунды (S137, редакция 19.12.2026).</summary>
        Stop,
    }

    /// <summary>
    /// Призрак-наставник обучения жестам (specs/player/trial-gesture-menu.md, T74): синтетические
    /// кадры в системе торса, как у руководителя ритуала. Наставник стоит в три четверти, правым боком к
    /// зрителю (направление взгляда π + TurnRad); в Point и Nod правая рука направлена к зрителю
    /// с отклонением: в системе торса её направление повёрнуто на −TurnRad (S81, T84).
    /// </summary>
    public static class GestureLeader
    {
        /// <summary>Период взмаха рукой, секунды.</summary>
        public const double PointPeriodSec = 4.0;

        /// <summary>Период показа кивка и покачивания, секунды.</summary>
        public const double ShowPeriodSec = 2.0;

        /// <summary>Поворот наставника от зрителя: три четверти, правым боком (S81, T84; решение владельца 2026-12-15).</summary>
        public const double TurnRad = Math.PI / 4;

        private const double StanceRad = 8.0 * Math.PI / 180.0;

        private const double PointLateralRad = 0.26;

        private const double ArmUpRad = 0.05;

        private const double RootHeightM = 0.98;

        /// <summary>Кадр наставника в момент tSec: восемь валидных единичных костей в системе торса.</summary>
        public static CanonicalFrame PoseAt(TutorialStep step, double tSec)
        {
            var arm = RightArmDir(step, tSec);
            var sin = Math.Sin(StanceRad);
            var cos = Math.Cos(StanceRad);

            var bones = new List<double>(CanonicalFrame.BoneCount * 3);

            // Левая рука и ноги в стойке; правая рука ведёт направление шага.
            bones.Add(sin);
            bones.Add(-cos);
            bones.Add(0.0);
            bones.Add(arm.X);
            bones.Add(arm.Y);
            bones.Add(arm.Z);
            bones.Add(sin);
            bones.Add(-cos);
            bones.Add(0.0);
            bones.Add(arm.X);
            bones.Add(arm.Y);
            bones.Add(arm.Z);

            // Ноги стоят чуть врозь; направления нормализуются до единичной длины.
            AddNormalized(bones, 0.06, -0.998, 0.0);
            AddNormalized(bones, -0.06, -0.998, 0.0);
            AddNormalized(bones, 0.02, -1.0, 0.0);
            AddNormalized(bones, -0.02, -1.0, 0.0);

            var valid = new bool[CanonicalFrame.BoneCount];
            for (var i = 0; i < valid.Length; i++)
            {
                valid[i] = true;
            }

            // наставник стоит в три четверти: направление взгляда π + TurnRad, правым боком к зрителю (S81, T84)
            return new CanonicalFrame(tSec, bones.ToArray(), valid, 0.0, 0.0, 0.0, 0.0, 0.0, RootHeightM, Math.PI + TurnRad);
        }

        /// <summary>Сдвиг головы, метры, в системе торса: показ кивка и покачивания по расписанию.</summary>
        public static (double XM, double YM) HeadShift(TutorialStep step, double tSec)
        {
            switch (step)
            {
                case TutorialStep.Nod:
                    var inPeriod = tSec % ShowPeriodSec;
                    return inPeriod < 0.8 ? (0.0, -0.09) : (0.0, 0.0);

                case TutorialStep.Shake:
                    var phase = tSec % ShowPeriodSec;
                    if (phase >= 0.0 && phase < 0.4)
                    {
                        return (0.10, 0.0);
                    }

                    if (phase >= 1.0 && phase < 1.4)
                    {
                        return (-0.10, 0.0);
                    }

                    return (0.0, 0.0);

                default:
                    return (0.0, 0.0);
            }
        }

        /// <summary>Заголовок шага.</summary>
        public static string Title(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.Point:
                    return "Наведение";

                case TutorialStep.Nod:
                    return "Кивок";

                case TutorialStep.Shake:
                    return "Отмена";

                case TutorialStep.Stop:
                    return "Остановка танца"; // S137, редакция 3

                default:
                    return "Отмена";
            }
        }

        /// <summary>Подсказка шага.</summary>
        public static string Caption(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.Point:
                    return "Поднимите руку в сторону экрана: появится курсор. Ведите рукой: курсор идёт за рукой, кнопка под курсором подсвечивается.";

                case TutorialStep.Nod:
                    return "Доведите курсор до кнопки и кивните: кивок нажимает выбранную кнопку.";

                case TutorialStep.Shake:
                    return "Покачайте головой в стороны: это „нет“ и „назад“.";

                case TutorialStep.Stop:
                    // S137, редакция 3: слова «Удержите» и «удержива» запрещены проверкой текстов (GestureTests)
                    return "Встаньте прямо и поднимите правую руку в сторону: держите позу четыре секунды — так останавливается танец.";

                default:
                    return "Покачайте головой в стороны: это „нет“ и „назад“.";
            }
        }

        /// <summary>Направление правой руки: Point — к зрителю с отклонением, Nod — на учебную кнопку, иначе стойка.</summary>
        private static (double X, double Y, double Z) RightArmDir(TutorialStep step, double tSec)
        {
            switch (step)
            {
                case TutorialStep.Point:
                    // тело повёрнуто на TurnRad: в системе торса рука уходит на −TurnRad, в мире она смотрит на зрителя
                    return Dir((PointLateralRad * Math.Sin(2.0 * Math.PI * tSec / PointPeriodSec)) - TurnRad, ArmUpRad);

                case TutorialStep.Nod:
                    // рука на учебную кнопку: то же построение с боковым отклонением 0.05 радиана
                    return Dir(0.05 - TurnRad, ArmUpRad);

                default:
                    var sin = Math.Sin(StanceRad);
                    var cos = Math.Cos(StanceRad);
                    return (-sin, -cos, 0.0);
            }
        }

        /// <summary>Единичное направление в системе торса: вперёд от наставника (+Z), отклонение lat в сторону +X, подъём up.</summary>
        private static (double X, double Y, double Z) Dir(double lat, double up)
        {
            return (Math.Sin(lat) * Math.Cos(up), Math.Sin(up), Math.Cos(lat) * Math.Cos(up));
        }

        private static void AddNormalized(List<double> bones, double x, double y, double z)
        {
            var length = Math.Sqrt((x * x) + (y * y) + (z * z));
            bones.Add(x / length);
            bones.Add(y / length);
            bones.Add(z / length);
        }
    }
}
