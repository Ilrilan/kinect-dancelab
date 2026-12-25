// T111f8sd9: безоконная проверка фикстур голоса (выделено из Regression/Drivers.cs):
// ReadPcm16 читает chunk «data» WAV с учётом паддинга нечётных чанков и бросает
// InvalidDataException без звука; FindPath находит путь файла по фразе из manifest.json
// во временном корне, без манифеста или без записи — null. Окно не создаётся.

using System;
using System.IO;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Фикстуры голоса: звук WAV и поиск пути по manifest.json, без окна.</summary>
    public class VoiceFixturesTests : IDisposable
    {
        private readonly string root;

        public VoiceFixturesTests()
        {
            root = Path.Combine(Path.GetTempPath(), "voice-fixtures-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(root, recursive: true);
            }
            catch (Exception)
            {
                // занятый файл не роняет тесты: временный каталог останется до конца сессии
            }
        }

        /// <summary>Путь файла фикстуры в каталоге data/voice-fixtures временного корня.</summary>
        private string FixtureDir()
        {
            var dir = Path.Combine(root, "data", "voice-fixtures");
            Directory.CreateDirectory(dir);
            return dir;
        }

        /// <summary>WAV-файл в памяти: RIFF-заголовок, чанк «junk» заданной длины (с паддингом
        /// до чётного размера), чанк «data» с данными.</summary>
        private static byte[] WavFile(int junkSize, byte[] data)
        {
            var memory = new MemoryStream();
            var writer = new BinaryWriter(memory);
            writer.Write(new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
            writer.Write(0); // полный размер файла парсеру не нужен: чанки читаются от 12-го байта
            writer.Write(new byte[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E' });
            if (junkSize > 0)
            {
                writer.Write(new byte[] { (byte)'j', (byte)'u', (byte)'n', (byte)'k' });
                writer.Write(junkSize);
                writer.Write(new byte[junkSize + (junkSize & 1)]); // паддинг нечётного чанка
            }

            writer.Write(new byte[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
            writer.Write(data.Length);
            writer.Write(data);
            writer.Flush();
            return memory.ToArray();
        }

        private string WriteWav(string name, int junkSize, byte[] data)
        {
            var path = Path.Combine(FixtureDir(), name);
            File.WriteAllBytes(path, WavFile(junkSize, data));
            return path;
        }

        [Fact]
        public void ReadPcm16_ReturnsDataChunk()
        {
            var path = WriteWav("a.wav", junkSize: 0, data: new byte[] { 1, 2, 3, 4 });

            var pcm = VoiceFixtures.ReadPcm16(path);

            Assert.Equal(new byte[] { 1, 2, 3, 4 }, pcm);
        }

        [Fact]
        public void ReadPcm16_SkipsOddSizedChunkWithPadding()
        {
            var path = WriteWav("b.wav", junkSize: 3, data: new byte[] { 9, 8 });

            var pcm = VoiceFixtures.ReadPcm16(path);

            Assert.Equal(new byte[] { 9, 8 }, pcm); // доходит до «data» за паддингом нечётного «junk»
        }

        [Fact]
        public void ReadPcm16_WithoutDataChunk_Throws()
        {
            var path = Path.Combine(root, "empty.wav");
            File.WriteAllBytes(path, new byte[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F', 4, 0, 0, 0,
                (byte)'W', (byte)'A', (byte)'V', (byte)'E' });

            Assert.Throws<InvalidDataException>(() => VoiceFixtures.ReadPcm16(path));
        }

        [Fact]
        public void FindPath_ReturnsFixturePathForPhrase()
        {
            var dir = FixtureDir();
            File.WriteAllBytes(Path.Combine(dir, "hello.wav"), new byte[] { 1 });
            File.WriteAllText(Path.Combine(dir, "manifest.json"),
                "[{\"phrase\":\"привет\",\"file\":\"hello.wav\"}]");

            var path = VoiceFixtures.FindPath(root, "привет");

            Assert.Equal(Path.Combine(dir, "hello.wav"), path);
        }

        [Fact]
        public void FindPath_WithoutManifest_ReturnsNull()
        {
            Assert.Null(VoiceFixtures.FindPath(root, "привет"));
        }

        [Fact]
        public void FindPath_PhraseMissing_ReturnsNull()
        {
            var dir = FixtureDir();
            File.WriteAllText(Path.Combine(dir, "manifest.json"),
                "[{\"phrase\":\"другая\",\"file\":\"hello.wav\"}]");

            Assert.Null(VoiceFixtures.FindPath(root, "привет"));
        }
    }
}
