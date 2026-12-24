// Проверка сцены (--scene-check, specs/player/trial-scene.md, контракт, T109s): печать
// параметров сцены из файла в консоль без окна. Вынесено из Program.RunSceneCheck слово
// в слово (T111f8sg3, шаг дробления Program.cs); поведение и коды возврата не менялись,
// вместо Program.RepoRoot() корень передаётся параметром.
using System;
using System.Globalization;
using System.IO;
using DanceLab.Core.Scene;

namespace PlayerTrial
{
    internal static class SceneCheck
    {
        /// <summary>
        /// Печать параметров сцены из файла в консоль (--scene-check, specs/player/trial-scene.md,
        /// контракт, T109s): без окна; файл из аргумента или data/scene/scene.json от корня
        /// репозитория. Код возврата 0 — файл прочитан, 1 — файла нет (не создаётся).
        /// </summary>
        internal static int Run(string root, string? sceneCheckPath)
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8; // кириллица в перенаправленный вывод
            }
            catch (IOException)
            {
                // нет консольного дескриптора: вывод остаётся в кодировке по умолчанию
            }

            var raw = sceneCheckPath ?? Path.Combine(root, "data", "scene", "scene.json");
            var path = Path.IsPathRooted(raw) ? raw : Path.Combine(root, raw);
            var inv = CultureInfo.InvariantCulture;
            if (!File.Exists(path))
            {
                Console.WriteLine("scene: файла нет: " + path);
                return 1;
            }

            var state = SceneStore.Load(path);
            var s = state.Current;
            Console.WriteLine("scene: " + path);
            Console.WriteLine("versions: " + state.Versions.Count.ToString(inv));
            Console.WriteLine("diagonalIn: " + s.DiagonalIn.ToString("0.0", inv));
            Console.WriteLine(s.Screen == null
                ? "screen: нет (полная настройка не сделана)"
                : "screen: центр ("
                    + s.Screen.Center.X.ToString("0.000", inv) + "; "
                    + s.Screen.Center.Y.ToString("0.000", inv) + "; "
                    + s.Screen.Center.Z.ToString("0.000", inv) + ") м, азимут "
                    + s.Screen.YawDeg.ToString("0.0", inv) + " град, наклон "
                    + s.Screen.PitchDeg.ToString("0.0", inv) + " град, стороны "
                    + s.Screen.WidthM.ToString("0.000", inv) + " x "
                    + s.Screen.HeightM.ToString("0.000", inv) + " м");
            Console.WriteLine(s.Floor == null
                ? "floor: нет (сенсор пола не дал)"
                : "floor: высота сенсора " + s.Floor.SensorHeightM.ToString("0.000", inv)
                    + " м, тангаж " + s.Floor.PitchDeg.ToString("0.0", inv)
                    + " град, крен " + s.Floor.RollDeg.ToString("0.0", inv) + " град");
            Console.WriteLine(double.IsNaN(s.FacingDeg)
                ? "facingDeg: нет (ритуал не калибровал)"
                : "facingDeg: " + s.FacingDeg.ToString("0.0", inv));
            Console.WriteLine(s.PlayerStart == null
                ? "playerStart: нет (ритуал не калибровал)"
                : "playerStart: ("
                    + s.PlayerStart.Value.X.ToString("0.000", inv) + "; "
                    + s.PlayerStart.Value.Y.ToString("0.000", inv) + "; "
                    + s.PlayerStart.Value.Z.ToString("0.000", inv) + ") м");
            Console.WriteLine(double.IsNaN(s.CheckErrorM)
                ? "checkErrorM: нет (проверки не было)"
                : "checkErrorM: " + s.CheckErrorM.ToString("0.0000", inv) + " м");
            Console.WriteLine("calibratedUtc: "
                + (s.CalibratedUtc?.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", inv) ?? "нет"));
            Console.WriteLine("checkedUtc: "
                + (s.CheckedUtc?.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", inv) ?? "нет"));
            Console.WriteLine("sensors: " + string.Join(", ", s.Sensors));
            return 0;
        }
    }
}
