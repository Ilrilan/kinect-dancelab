// T111f8aj (T111f8, шаг С-3, specs/player/architecture.md): водители снимков настройки
// сцены — перенос из Features/SceneSetupFeature.cs слово в слово (таблица замен, правило 9
// шаблона выноса): состояние шага и элемент вида — узкий контракт ISceneSetupDriverHost.
// Код проверок и снимков не живёт в рабочем классе фичи: функции зовут только Regression
// и Startup через пересылки окна (образец ScreenZones.cs).

using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Водители снимков настройки сцены (T111f8aj): проход показов места,
    /// демо-сдвиг в зону места, ожидание шага места, шесть мест двух кругов.
    /// </summary>
    internal static class SceneSetupDriver
    {
        /// <summary>Проход показов места для снимка и регрессии (S113, T110s2; места T110af3c):
        /// точки SceneSetupTargets с текущей точки места, offsetXpx — горизонтальный сдвиг
        /// демо-луча в пикселях окна с чередованием знака по точкам внутри места (точки 1, 3, 5 —
        /// со сдвигом, точки 2, 4 — в другую сторону; ноль — все точки точные), shiftXM — сдвиг
        /// демо-человека в зону места (S128): тот же человек стоит в зоне и показывает.
        /// Остановка луча наступает через StillHoldSec 0,3 с
        /// после смены позы, приём — ещё через время удержания из настроек (S125, T110ac,
        /// T110ae2): 180 тиков (6 с) на точку покрывают запасом. UpdateGestures рядом с тиком
        /// настройки не зовётся: на шаге показов курсор спрятан.</summary>
        public static void DrivePass(ISceneSetupDriverHost o, double offsetXpx, double shiftXM)
        {
            o.UpdateShellLayout(); // компоновка оболочки операцией владельца, элемент у окна (T112s-c6f)
            for (var i = 0; i < o.Targets.Length
                && o.Stage == SceneSetupStage.Points && o.Point < o.Targets.Length; i++)
            {
                var pointBefore = o.Point;
                var (targetU, targetV) = o.Targets[pointBefore];
                var aimsBefore = o.PassAims.Count;
                var pointOffsetPx = pointBefore % 2 == 0 ? offsetXpx : -offsetXpx; // точки 1, 3, 5 — со сдвигом, 2, 4 — в другую сторону
                o.GestureDemoPose = GestureDemo.PointAt(
                    (targetU * o.ShellWidth) + pointOffsetPx,
                    (1.0 - targetV) * o.ShellHeight,
                    o.ShellWidth, o.ShellHeight, shiftXM);
                for (var ticks = 0; ticks < 180 && o.PassAims.Count == aimsBefore; ticks++)
                {
                    o.Step(1.0 / 30.0);
                }

                o.GestureDemoPose = null;
                o.Step(1.0 / 30.0); // рука убрана: Still падает, следующий показ ждёт сдвига
            }
        }

        /// <summary>Демо-сдвиг в зону места (S128, T110af3c): лево 0,60 м в сторону левого
        /// плеча, право 0,60 м в сторону правого, центр 0 — на 0,20 м за порогом зоны
        /// SetupPlaceShiftM 0,40. «Влево» для игрока — положительный shiftXM: в демо-скелете
        /// суставы «Left» на положительном X, смещение считает вдоль вектора от правого плеча
        /// к левому (SceneSetupPlayerOffset).</summary>
        public static double DemoShiftM(SceneSetupPlace place)
        {
            return place switch
            {
                SceneSetupPlace.Left => SceneSetupZoneRule.SetupPlaceShiftM + 0.20,
                SceneSetupPlace.Right => -(SceneSetupZoneRule.SetupPlaceShiftM + 0.20),
                _ => 0.0,
            };
        }

        /// <summary>Ожидание шага места для снимка и регрессии (S128, T110af3c): демо-человек
        /// встаёт в зону текущего места, 1,1 секунды тиков настройки (33 тика по 1/30 с) —
        /// непрерывные SetupPlaceSettleSec 1,0 в зоне открывают показы. Поза остаётся: показы
        /// места идут тем же сдвинутым человеком.</summary>
        public static void DrivePlaceWait(ISceneSetupDriverHost o)
        {
            if (o.Stage != SceneSetupStage.Place)
            {
                return;
            }

            o.GestureDemoPose = GestureDemo.PointAt(
                o.ShellWidth / 2.0, o.ShellHeight / 2.0,
                o.ShellWidth, o.ShellHeight, DemoShiftM(o.Place));
            for (var ticks = 0; ticks < 33 && o.Stage == SceneSetupStage.Place; ticks++)
            {
                o.Step(1.0 / 30.0);
            }
        }

        /// <summary>Шесть мест двух кругов со смещением до шага «Точность низка» (T110y3b;
        /// места T110af3c): перед показами каждого места демо-человек в зоне этого места
        /// (S128), показы ±0,20 ширины экрана демо-сцены с чередованием знака по точкам
        /// внутри места, паузы кругов тикаются.</summary>
        public static void DriveLowShot(ISceneSetupDriverHost o)
        {
            var shiftPx = 0.20 / GestureDemo.Scene.WidthM * o.ShellWidth;
            for (var pass = 0; pass < o.MaxRounds * 3; pass++)
            {
                DrivePlaceWait(o);
                DrivePass(o, shiftPx, DemoShiftM(o.Place));
                for (var ticks = 0; ticks < 150 && o.PauseUntil > 0.0; ticks++)
                {
                    o.Step(1.0 / 30.0);
                }
            }
        }
    }
}
