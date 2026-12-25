// Features/SceneCheckState.cs — состояние быстрой проверки сцены как сущность (T111f8sl29,
// specs/player/trial-architecture.md, раздел «Фичи», шаблон выноса фичи): константы точек,
// допуска и срока итога, поля активности, номера точки, ошибок, часов, срока итога и признака
// «выше допуска» переехали из SceneCheckFeature.cs слово в слово (принцип 11). Читатели —
// SceneCheckRunner, SceneCheckFinish и SceneCheckFeature (одноимённые пересылки для окна,
// регрессий и тестов, читающих поля напрямую).
namespace PlayerTrial
{
    /// <summary>Состояние быстрой проверки сцены (specs/player/trial-scene.md, S114, T109s,
    /// T110s3): точки, допуск, номер подсвеченной точки, ошибки, часы и срок автоухода итога
    /// (S126, T110ac). Данных член: методы шага живут в SceneCheckRunner и SceneCheckFinish.</summary>
    internal sealed class SceneCheckState
    {
        /// <summary>Точки быстрой проверки на экране (S114, T109s): левый верхний квадрант,
        /// правый нижний, центр; u — 0 левый край, v — 0 низ.</summary>
        internal static readonly (double U, double V)[] SceneCheckPoints = { (0.25, 0.75), (0.75, 0.25), (0.5, 0.5) };

        /// <summary>Допуск средней ошибки быстрой проверки, м: не больше — сцена верна (S114, на глаз).</summary>
        internal const double SceneCheckTolM = 0.10;

        /// <summary>Сколько секунд итог быстрой проверки стоит с результатом, потом меню
        /// открывается само (S126, T110ac).</summary>
        internal const double SceneCheckDoneSec = 3.0;

        /// <summary>Быстрая проверка сцены идёт (S114, T109s).</summary>
        internal bool sceneCheckActive;

        /// <summary>Номер подсвеченной точки быстрой проверки, 0..2.</summary>
        internal int sceneCheckIndex;

        /// <summary>Ошибки зафиксированных точек, м (S114).</summary>
        internal readonly double[] sceneCheckErrors = new double[SceneCheckPoints.Length];

        /// <summary>Часы быстрой проверки (S114, T110s3): ведут кадры трекера руки и удержания
        /// приёма — те же часы, что копят удержание.</summary>
        internal double sceneCheckClock;

        /// <summary>До каких часов проверки итог простоя стоит на экране, затем меню само
        /// (S126, T110ac); итога нет — −1.</summary>
        internal double sceneCheckDoneUntil = -1.0;

        /// <summary>Итог проверки выше допуска (T111f4, часть e): тот же признак, который
        /// вид ставит через SetSceneCheckOverTolerance(true); читатель шага даёт Failed.</summary>
        internal bool sceneCheckFailed;
    }
}
