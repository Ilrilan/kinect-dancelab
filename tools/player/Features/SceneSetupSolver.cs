// Features/SceneSetupSolver.cs — решатель полной настройки сцены (S113): тело SolveSceneSetup
// перенесено слово в слово из MainWindow.Solver.cs (T111f8sv1, specs/player/architecture.md,
// правило размеров файлов). Данные окна решатель читает и пишет через ISceneSetupSolverHost —
// окно реализует его явной реализацией в MainWindow.Solver.cs; подача события решателя —
// EmitSceneSolved вместо preGameFlow.Emit.

using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для решателя настройки сцены (T111f8sv1): всё, что тело
    /// решателя читает и пишет у окна. Реализует MainWindow явно в MainWindow.Solver.cs.</summary>
    internal interface ISceneSetupSolverHost
    {
        /// <summary>Диагональ выбранного шага полной настройки, дюймы; до «Дальше ›» — null.</summary>
        double? SceneSetupDiagonal { get; }

        /// <summary>Принятые показы всех мест по порядку (S113): решатель идёт по всем сразу,
        /// показы не сошедшегося места снимает.</summary>
        List<ScreenAim> SceneSetupAims { get; }

        /// <summary>Принятые показы текущего места (S113): решатель снимает их и считает по ним среднее.</summary>
        List<ScreenAim> SceneSetupPassAims { get; }

        /// <summary>Место круга, показы которого идут (S113, T110af3b).</summary>
        SceneSetupPlace SceneSetupPlace { get; }

        /// <summary>Экран, действовавший в текущем месте: начальное приближение решателя (S112);
        /// после решения решённый экран действует дальше.</summary>
        ScreenPlane? SceneSetupActing { get; set; }

        /// <summary>Круг настройки, 1..SetupMaxRounds (S113, T110af3b).</summary>
        int SceneSetupRound { get; }

        /// <summary>Середины плеч кадров принятых показов центра первого круга (S128, T110af3b).</summary>
        List<(double X, double Z)> SceneSetupCenterSamples { get; }

        /// <summary>Экран прошлого решения: действует после поправки (S113) — пишет решатель.</summary>
        ScreenPlane? SceneSetupSolved { set; }

        /// <summary>Среднее смещение показов прошлого сошедшегося места, м (S113) — пишет решатель.</summary>
        double SceneSetupLastMeanM { set; }

        /// <summary>Центр настройки (S128, T110af3b): X середины плеч — пишет решатель.</summary>
        double SceneSetupCenterX { set; }

        /// <summary>Z центра настройки (S128, T110af3b) — пишет решатель.</summary>
        double SceneSetupCenterZ { set; }

        /// <summary>Сцена комнаты: решатель записывает диагональ, экран и проверку при сохранении (S113).</summary>
        SceneSettings Scene { get; set; }

        /// <summary>Название места (S113): строки журнала и отладки.</summary>
        string SceneSetupPlaceName(SceneSetupPlace place);

        /// <summary>Запасное положение игрока (S128, T110af3c): центр по кадру момента решения.</summary>
        (double X, double Z, double LeftX, double LeftZ)? SceneSetupPlayerPosition();

        /// <summary>Журнал сеанса (T110ad2): строка итога решателя.</summary>
        void Note(string kind, string details);

        /// <summary>Отладочная строка (S9).</summary>
        void SayDebug(string line);

        /// <summary>Допуск средней ошибки быстрой проверки, м (S114): конец круга — в допуске.</summary>
        double SceneCheckTolM { get; }

        /// <summary>Сколько кругов настройки отводится (S113, T110af3b).</summary>
        int SetupMaxRounds { get; }

        /// <summary>Запись сцены в файл (S113): конец круга в допуске.</summary>
        void SaveScene();

        /// <summary>Событие решателя SceneSolved с исходом в TargetId (T111f4d, часть b2):
        /// шаг экрана переводит действие строки.</summary>
        void EmitSceneSolved(string outcome);
    }

    /// <summary>Решатель полной настройки сцены (S113): по показам всех принятых мест с начальным
    /// приближением — экран, действовавший в этом месте. Решатель считает результат, пишет данные
    /// (показы не сошедшегося места, среднее, центр настройки, запись сцены) и подаёт SceneSolved
    /// с исходом в TargetId; шаг экрана переводит действие строки (PreGameFlow.PreGame.Scene,
    /// шаг Points): не сошёлся — Retry (отклонение — LastDeviationM), место не последнее — Place,
    /// конец круга в допуске — Saved (сцена записана здесь), конец круга вне допуска —
    /// SecondRound или AccuracyLow.</summary>
    internal sealed class SceneSetupSolver
    {
        /// <summary>Отклонение последнего не сошедшегося решателя, м (T111f4d, часть b2):
        /// пишет Solve рядом со средним; решения ещё не было — NaN.</summary>
        internal double LastDeviationM => sceneSetupLastDeviationM;

        private double sceneSetupLastDeviationM = double.NaN;

        /// <summary>Решение места (T111f8sv1): хост подаётся окном на каждый вызов —
        /// this в инициализаторе поля окна запрещён, поэтому не в конструкторе.</summary>
        internal void Solve(ISceneSetupSolverHost host)
        {
            var diagonal = host.SceneSetupDiagonal ?? SceneSettings.DefaultDiagonalIn;
            var result = ScreenSolver.SolveByTargets(host.SceneSetupAims, diagonal, host.SceneSetupActing);
            var placeName = host.SceneSetupPlaceName(host.SceneSetupPlace);
            ReportSolve(host, result, placeName);
            if (!result.Ok || result.Plane == null)
            {
                FailRound(host, result);
                host.EmitSceneSolved(SceneSetupFeature.SolvedRetry); // шаг повтора ведёт действие строки
                return;
            }

            var mean = BookSuccess(host, result.Plane);
            RouteOutcome(host, mean, placeName, diagonal, result.Plane);
        }

        /// <summary>Шаг 2 разведки (T111f7f): строка журнала и отладки по итогам решения.</summary>
        private void ReportSolve(ISceneSetupSolverHost host, ScreenSolveResult result, string placeName)
        {
            host.Note("event", "решатель: круг " + host.SceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + placeName
                + ", показов всего " + host.SceneSetupAims.Count.ToString(CultureInfo.InvariantCulture)
                + ", среднее " + (result.MeanResidualM * 100.0).ToString("0.0", CultureInfo.InvariantCulture)
                + " см, допуск " + (host.SceneCheckTolM * 100.0).ToString("0.0", CultureInfo.InvariantCulture)
                + " см → " + (result.Ok ? "сошёлся" : "не сошёлся")); // итог решателя (T110ad2, контракт «Явные причины»)
            host.SayDebug("Настройка сцены: круг " + host.SceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + placeName
                + ", показов всего " + host.SceneSetupAims.Count.ToString(CultureInfo.InvariantCulture)
                + ", остаток " + result.MeanResidualM.ToString("0.000", CultureInfo.InvariantCulture)
                + " м, решатель " + (result.Ok ? "сошёлся" : "не сошёлся"));
        }

        /// <summary>Шаг 3 разведки (T111f7f): ветка неуспеха — подготовительные правки; исход Retry и возврат остаются в Solve.</summary>
        private void FailRound(ISceneSetupSolverHost host, ScreenSolveResult result)
        {
            // «Отклонение N см» показывает число — среднюю ошибку последнего места (S113;
            // правка первого контура T110s2, T110y3b): решатель без экрана даёт NaN, тогда
            // показы места меряются по экрану, действовавшему в месте
            var deviationM = result.MeanResidualM;
            if ((double.IsNaN(deviationM) || double.IsInfinity(deviationM)) && host.SceneSetupActing is { } acting)
            {
                var deviationSum = 0.0;
                foreach (var aim in host.SceneSetupPassAims)
                {
                    deviationSum += ScreenSolver.ResidualM(acting, aim);
                }

                deviationM = deviationSum / Math.Max(1, host.SceneSetupPassAims.Count);
            }

            // показы этого места не считаются (S113): показы прежних мест остаются
            host.SceneSetupAims.RemoveRange(host.SceneSetupAims.Count - host.SceneSetupPassAims.Count, host.SceneSetupPassAims.Count);
            host.SceneSetupPassAims.Clear();
            host.SceneSetupCenterSamples.Clear(); // показы места сброшены — пробы центра тоже (T110af3b)
            sceneSetupLastDeviationM = deviationM; // статус шага повтора читает фича (T111f4d, часть b2)
        }

        /// <summary>Шаги 4-5 разведки (T111f7f): решённый экран, среднее смещение, центр настройки; возвращает mean.</summary>
        private double BookSuccess(ISceneSetupSolverHost host, ScreenPlane plane)
        {
            host.SceneSetupSolved = plane;
            var mean = 0.0;
            foreach (var aim in host.SceneSetupPassAims)
            {
                mean += ScreenSolver.ResidualM(plane, aim);
            }

            mean /= Math.Max(1, host.SceneSetupPassAims.Count);
            host.SceneSetupLastMeanM = mean;
            host.SceneSetupActing = plane; // поправка внесена: новый экран действует дальше (S113)

            // центр настройки (S128, T110af3b; резерв T110af3c): среднее X и Z середины плеч
            // по принятым показам центра первого круга; если ни на одном принятом показе
            // плечи не читались — положение игрока на кадре момента решения (Contract «Окно»),
            // иначе центр остаётся не определён и шаг места ждал бы вечно
            if (host.SceneSetupRound == 1 && host.SceneSetupPlace == SceneSetupPlace.Center)
            {
                if (host.SceneSetupCenterSamples.Count > 0)
                {
                    var sumX = 0.0;
                    var sumZ = 0.0;
                    foreach (var sample in host.SceneSetupCenterSamples)
                    {
                        sumX += sample.X;
                        sumZ += sample.Z;
                    }

                    host.SceneSetupCenterX = sumX / host.SceneSetupCenterSamples.Count;
                    host.SceneSetupCenterZ = sumZ / host.SceneSetupCenterSamples.Count;
                    host.SceneSetupCenterSamples.Clear();
                }
                else if (host.SceneSetupPlayerPosition() is { } reserve)
                {
                    host.SceneSetupCenterX = reserve.X;
                    host.SceneSetupCenterZ = reserve.Z;
                }
            }

            return mean;
        }

        /// <summary>Часы всемирного времени (D2, T112s-a8): штампы экрана и проверки в сохранённой сцене.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Шаги 6-9 разведки (T111f7f): маршрут исхода с записью сцены в ветке Saved.</summary>
        private void RouteOutcome(ISceneSetupSolverHost host, double mean, string placeName, double diagonal, ScreenPlane plane)
        {
            host.SayDebug("Настройка сцены: круг " + host.SceneSetupRound.ToString(CultureInfo.InvariantCulture)
                + ", место " + placeName + ", среднее смещение "
                + (mean * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + " см");
            if (host.SceneSetupPlace != SceneSetupPlace.Right)
            {
                // место не последнее в круге (S113, T110af3b): следующий шаг места,
                // порядок внутри круга — центр, лево, право
                host.EmitSceneSolved(SceneSetupFeature.SolvedPlace); // шаг места ведёт действие строки
                return;
            }

            // конец круга (S113, T110af3b): место Right, среднее смещение его показов
            // по решённому экрану против допуска
            if (mean <= host.SceneCheckTolM)
            {
                host.Scene = host.Scene.WithDiagonal(diagonal)
                    .WithScreen(plane, Clock.UtcNow)
                    .WithCheck(mean, Clock.UtcNow);
                host.SaveScene();
                host.EmitSceneSolved(SceneSetupFeature.SolvedSaved); // шаг итога ведёт действие строки
                return;
            }

            if (host.SceneSetupRound < host.SetupMaxRounds)
            {
                host.EmitSceneSolved(SceneSetupFeature.SolvedSecondRound); // паузу круга ведёт действие строки
                return;
            }

            host.EmitSceneSolved(SceneSetupFeature.SolvedAccuracyLow); // шаг низкой точности ведёт действие строки
        }
    }
}
