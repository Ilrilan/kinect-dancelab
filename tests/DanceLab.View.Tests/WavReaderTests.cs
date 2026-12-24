// T111f8si1: тесты разбора WAV WavReader (вынесен из voice_probe/Program.cs): маленький
// WAV собирается в памяти теста и пишется во временный файл; корректный PCM 16 кГц моно
// 16 бит отдаёт данные chunk «data», не-WAV, неверный формат и отсутствие chunk «fmt »
// дают null и сообщение, неизвестный чанк разбор не останавливает.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using VoiceProbe;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Разбор WAV WavReader (T111f8si1): проверки chunk fmt и data на файлах из памяти.</summary>
    public class WavReaderTests
    {
        [Fact]
        public void ValidPcm16kMono_ReturnsDataBytes_NoError()
        {
            var payload = new byte[] { 1, 2, 3, 4, 5, 6 };
            var path = WriteTemp(Wav(Fmt(1, 1, 16000, 16), Chunk("data", payload)));
            try
            {
                var data = WavReader.ReadWavPcm16kMono(path, out var error);
                Assert.Null(error);
                Assert.NotNull(data);
                Assert.Equal(payload, data!);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void NotWavFile_NullWithError()
        {
            var path = WriteTemp(Encoding.ASCII.GetBytes("JUNKJUNKJUNKJUNK"));
            try
            {
                var data = WavReader.ReadWavPcm16kMono(path, out var error);
                Assert.Null(data);
                Assert.NotNull(error);
                Assert.Contains(path, error);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void WrongRate_NullWithError()
        {
            var path = WriteTemp(Wav(Fmt(1, 1, 8000, 16), Chunk("data", new byte[] { 1, 2 })));
            try
            {
                var data = WavReader.ReadWavPcm16kMono(path, out var error);
                Assert.Null(data);
                Assert.NotNull(error);
                Assert.Contains("16000", error);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void MissingFmtChunk_NullWithError()
        {
            var path = WriteTemp(Wav(Chunk("data", new byte[] { 1, 2 })));
            try
            {
                var data = WavReader.ReadWavPcm16kMono(path, out var error);
                Assert.Null(data);
                Assert.NotNull(error);
                Assert.Contains("fmt", error);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [Fact]
        public void UnknownChunk_BeforeData_DataStillReturned()
        {
            var payload = new byte[] { 9, 8, 7 };
            var path = WriteTemp(Wav(Chunk("LIST", new byte[] { 0, 1 }), Fmt(1, 1, 16000, 16), Chunk("data", payload)));
            try
            {
                var data = WavReader.ReadWavPcm16kMono(path, out var error);
                Assert.Null(error);
                Assert.NotNull(data);
                Assert.Equal(payload, data!);
            }
            finally
            {
                File.Delete(path);
            }
        }

        private static byte[] Chunk(string id, byte[] body)
        {
            var bytes = new List<byte>();
            bytes.AddRange(Encoding.ASCII.GetBytes(id));
            bytes.AddRange(BitConverter.GetBytes(body.Length));
            bytes.AddRange(body);
            return bytes.ToArray();
        }

        private static byte[] Wav(params byte[][] chunks)
        {
            var body = new List<byte>();
            body.AddRange(Encoding.ASCII.GetBytes("WAVE"));
            foreach (var chunk in chunks)
                body.AddRange(chunk);
            var bytes = new List<byte>();
            bytes.AddRange(Encoding.ASCII.GetBytes("RIFF"));
            bytes.AddRange(BitConverter.GetBytes(body.Count));
            bytes.AddRange(body);
            return bytes.ToArray();
        }

        private static byte[] Fmt(ushort format, ushort channels, int rate, ushort bits)
        {
            var body = new byte[16];
            BitConverter.GetBytes(format).CopyTo(body, 0);
            BitConverter.GetBytes(channels).CopyTo(body, 2);
            BitConverter.GetBytes(rate).CopyTo(body, 4);
            BitConverter.GetBytes(rate * channels * bits / 8).CopyTo(body, 8);
            BitConverter.GetBytes((ushort)(channels * bits / 8)).CopyTo(body, 12);
            BitConverter.GetBytes(bits).CopyTo(body, 14);
            return Chunk("fmt ", body);
        }

        private static string WriteTemp(byte[] bytes)
        {
            var path = Path.Combine(Path.GetTempPath(), "voice_probe_wav_" + Guid.NewGuid().ToString("N") + ".wav");
            File.WriteAllBytes(path, bytes);
            return path;
        }
    }
}
