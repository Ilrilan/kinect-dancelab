// Поверхность SceneCheck.Run (T111f8sg3, вынесен из Program.cs): коды возврата и вывод
// для отсутствующего файла (относительный путь от корня и абсолютный) и валидного файла
// сцены. Без окна; вывод перехватывается через Console.SetOut (метод при неудаче
// назначения кодировки Console.Out не подменяет).
using System;
using System.IO;
using DanceLab.Core.Scene;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    [Collection("player-trial-console")]
    public class SceneCheckTests
    {
        [Fact]
        public void Run_MissingRelativeFile_Returns1_AndPrintsResolvedPath()
        {
            var root = NewTempDir();
            var (code, output) = Capture(() => SceneCheck.Run(root, "missing.json"));
            Assert.Equal(1, code);
            Assert.Contains("scene: файла нет", output);
            Assert.Contains(Path.Combine(root, "missing.json"), output);
        }

        [Fact]
        public void Run_MissingAbsolutePath_Returns1_AndPrintsPathAsIs()
        {
            var root = NewTempDir();
            var abs = Path.Combine(Path.GetTempPath(), "no-such-" + Guid.NewGuid().ToString("N") + ".json");
            var (code, output) = Capture(() => SceneCheck.Run(root, abs));
            Assert.Equal(1, code);
            Assert.Contains(abs, output);
        }

        [Fact]
        public void Run_ValidSceneFile_Returns0_AndPrintsParams()
        {
            var root = NewTempDir();
            var path = Path.Combine(root, "scene.json");
            SceneStore.Save(path, new SceneStoreState(SceneSettings.Empty.WithDiagonal(70.0), new SceneSettings[0]));
            var (code, output) = Capture(() => SceneCheck.Run(root, path));
            Assert.Equal(0, code);
            Assert.Contains("scene: " + path, output);
            Assert.Contains("versions: 0", output);
            Assert.Contains("diagonalIn: 70.0", output);
        }

        private static string NewTempDir()
        {
            var dir = Path.Combine(Path.GetTempPath(), "sccheck-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            return dir;
        }

        private static (int Code, string Output) Capture(Func<int> run)
        {
            var old = Console.Out;
            var buf = new StringWriter();
            Console.SetOut(buf);
            try
            {
                return (run(), buf.ToString());
            }
            finally
            {
                Console.SetOut(old);
            }
        }
    }
}
