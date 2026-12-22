// SceneSetup/SceneSetupZoneRule.cs — чистые правила зоны места настройки сцены (T111f8aj,
// шаг С-2, specs/player/trial-architecture.md): правила перенесены слово в слово
// из Features/SceneSetupFeature.cs. Без окна и без состояния — чистые функции от места и смещения.

using System;

namespace PlayerTrial
{
    /// <summary>Правила зоны места настройки сцены (S128, T110af3b): вход в зону на шаге
    /// места, приём показов с гистерезисом на шаге показов, остаток дистанции до зоны.</summary>
    internal static class SceneSetupZoneRule
    {
        /// <summary>Смещение игрока для зон мест настройки (S128, на глаз): влево и вправо —
        /// не меньше этого от центра, зона центра — не дальше разности с гистерезисом (T110af3b).</summary>
        public const double SetupPlaceShiftM = 0.40;

        /// <summary>Гистерезис зоны места (S128, на глаз): показы места принимаются, пока игрок
        /// не вышел из зоны больше чем на это (T110af3b).</summary>
        public const double SetupPlaceHysteresisM = 0.10;

        /// <summary>Игрок в зоне места на шаге места (S128, T110af3b): лево — смещение не
        /// меньше SetupPlaceShiftM, право — не больше минус SetupPlaceShiftM, центр — не
        /// дальше разности сдвига и гистерезиса.</summary>
        public static bool Enter(SceneSetupPlace place, double offsetM)
        {
            return place switch
            {
                SceneSetupPlace.Left => offsetM >= SetupPlaceShiftM,
                SceneSetupPlace.Right => offsetM <= -SetupPlaceShiftM,
                _ => Math.Abs(offsetM) <= SetupPlaceShiftM - SetupPlaceHysteresisM,
            };
        }

        /// <summary>Игрок в зоне места с гистерезисом на шаге показов (S128, T110af3b): показы
        /// принимаются, пока игрок не вышел из зоны больше чем на SetupPlaceHysteresisM.</summary>
        public static bool Accept(SceneSetupPlace place, double offsetM)
        {
            return place switch
            {
                SceneSetupPlace.Left => offsetM >= SetupPlaceShiftM - SetupPlaceHysteresisM,
                SceneSetupPlace.Right => offsetM <= -(SetupPlaceShiftM - SetupPlaceHysteresisM),
                _ => Math.Abs(offsetM) <= SetupPlaceShiftM,
            };
        }

        /// <summary>Сколько метров до зоны места осталось (S128, T110af3b); человека нет —
        /// вся дистанция места (для центра — его зона).</summary>
        public static double RemainingM(SceneSetupPlace place, double? offsetM)
        {
            if (offsetM is { } o)
            {
                return place switch
                {
                    SceneSetupPlace.Left => Math.Max(0.0, SetupPlaceShiftM - o),
                    SceneSetupPlace.Right => Math.Max(0.0, -SetupPlaceShiftM - o),
                    _ => Math.Max(0.0, Math.Abs(o) - (SetupPlaceShiftM - SetupPlaceHysteresisM)),
                };
            }

            return place == SceneSetupPlace.Center
                ? SetupPlaceShiftM - SetupPlaceHysteresisM
                : SetupPlaceShiftM;
        }
    }
}
