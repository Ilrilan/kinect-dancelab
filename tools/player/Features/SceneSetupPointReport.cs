// Features/SceneSetupPointReport.cs — отчёт по принятой точке настройки сцены (T111f8sl2):
// азимут и возвышение луча точки остановки, строки отладки и журнала. Тела переехали из
// StepSceneSetupPoints (SceneSetupFeature) слово в слово, обращения к приватным членам
// фичи заменены параметрами.
using System;
using System.Globalization;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Отчёт по принятой точке показов (S112, T110s2; журнал T110ad2): направления
    /// луча в градусах и тексты для отладки и журнала приёма точки.</summary>
    internal static class SceneSetupPointReport
    {
        /// <summary>Строки отладки и журнала принятой точки: направление луча (азимут и
        /// возвышение в градусах), круг, место, точка и смещение от действующего экрана.</summary>
        internal static (string Debug, string Journal) Lines(Vec3 tip, int round, SceneSetupPlace place,
            int point, int targetCount, double offsetM)
        {
            var az = Math.Atan2(tip.X, -tip.Z) * 180.0 / Math.PI;
            var el = Math.Atan2(tip.Y, Math.Sqrt((tip.X * tip.X) + (tip.Z * tip.Z))) * 180.0 / Math.PI;
            var debug = "Настройка сцены: круг " + round.ToString(CultureInfo.InvariantCulture)
                + ", место " + SceneSetupTexts.PlaceName(place)
                + ", точка " + (point + 1).ToString(CultureInfo.InvariantCulture) + " из "
                + targetCount.ToString(CultureInfo.InvariantCulture) + " принята, направление "
                + az.ToString("0.0", CultureInfo.InvariantCulture) + " " + el.ToString("0.0", CultureInfo.InvariantCulture)
                + " градусов";
            var journal = "точка принята: круг " + round.ToString(CultureInfo.InvariantCulture)
                + ", место " + SceneSetupTexts.PlaceName(place)
                + ", точка " + (point + 1).ToString(CultureInfo.InvariantCulture)
                + ", луч " + az.ToString("0.0", CultureInfo.InvariantCulture) + "° "
                + el.ToString("0.0", CultureInfo.InvariantCulture) + "°, смещение "
                + (double.IsNaN(offsetM) ? "нет" : (offsetM * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
            return (debug, journal);
        }
    }
}
