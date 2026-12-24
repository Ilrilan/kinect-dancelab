using System;
using System.Collections.Generic;
using System.Threading;
using DanceLab.Voice;
using Xunit;

namespace DanceLab.Voice.Tests
{
    /// <summary>
    /// Тесты преобразователя звука захвата (T111f8sc4): микс каналов, передискретизация,
    /// куски Int16, уровень. Микрофон не нужен: отсчёты подаются байтами, как из NAudio.
    /// </summary>
    public class CaptureResamplerTests
    {
        private static byte[] FloatBytes(params float[] samples)
        {
            var bytes = new byte[samples.Length * 4];
            Buffer.BlockCopy(samples, 0, bytes, 0, bytes.Length);
            return bytes;
        }

        private static short[] Decode(List<byte[]> chunks)
        {
            var all = new List<short>();
            foreach (var chunk in chunks)
                for (var offset = 0; offset + 2 <= chunk.Length; offset += 2)
                    all.Add(BitConverter.ToInt16(chunk, offset));
            return all.ToArray();
        }

        private static CaptureResampler MakeResampler(List<byte[]> fed, List<double> levels)
        {
            return new CaptureResampler(
                (chunk, length) =>
                {
                    var copy = new byte[length];
                    Array.Copy(chunk, copy, length);
                    fed.Add(copy);
                },
                level => levels.Add(level));
        }

        [Fact]
        public void Process_MonoAtNativeRate_PassesSamplesThroughToInt16()
        {
            var fed = new List<byte[]>();
            var resampler = MakeResampler(fed, new List<double>());

            resampler.Process(FloatBytes(0f, 1f, 0.5f), 12, 1);

            Assert.Equal(new short[] { 0, 32767 }, Decode(fed));
        }

        [Fact]
        public void Process_StereoFrames_AreAveragedToMono()
        {
            var fed = new List<byte[]>();
            var resampler = MakeResampler(fed, new List<double>());

            resampler.Process(FloatBytes(0f, 1f, 0f, 1f), 16, 2);

            Assert.Equal(new short[] { (short)Math.Round(0.5 * 32767.0) }, Decode(fed));
        }

        [Fact]
        public void Process_HalfRateStep_InterpolatesEverySecondInputSample()
        {
            var fed = new List<byte[]>();
            var resampler = MakeResampler(fed, new List<double>());
            resampler.SetStep(0.5);

            var input = new float[10];
            for (var i = 0; i < input.Length; i++)
                input[i] = i;
            resampler.Process(FloatBytes(input), input.Length * 4, 1);

            var output = Decode(fed);
            Assert.Equal(18, output.Length);
            Assert.Equal(0, output[0]);
            Assert.Equal((short)Math.Round(0.5 * 32767.0), output[1]);
            Assert.Equal((short)Math.Round(1.0 * 32767.0), output[2]);
            // Интерполированное значение 1.5 клампится до 1.0, как в AppendCaptureSample.
            Assert.Equal((short)Math.Round(1.0 * 32767.0), output[3]);
        }

        [Fact]
        public void Process_SingleCall_ChunksAreCappedAt6400Bytes()
        {
            var fed = new List<byte[]>();
            var resampler = MakeResampler(fed, new List<double>());

            var input = new float[3202];
            resampler.Process(FloatBytes(input), input.Length * 4, 1);

            Assert.Equal(2, fed.Count);
            Assert.Equal(6400, fed[0].Length);
            Assert.Equal(2, fed[1].Length);
        }

        [Fact]
        public void Reset_DropsSampleCarriedBetweenCalls()
        {
            var fed = new List<byte[]>();
            var resampler = MakeResampler(fed, new List<double>());

            resampler.Process(FloatBytes(0.25f, 0.75f), 8, 1);
            Assert.Single(fed);
            Assert.Equal(new short[] { (short)Math.Round(0.25 * 32767.0) }, Decode(fed));

            resampler.Reset();
            resampler.Process(FloatBytes(0.5f), 4, 1);
            Assert.Single(fed);
        }

        [Fact]
        public void Level_IsRmsTimes4ClampedToUnit_AndThrottledTo20PerSecond()
        {
            var fed = new List<byte[]>();
            var levels = new List<double>();
            var resampler = MakeResampler(fed, levels);
            resampler.Begin();

            resampler.Process(FloatBytes(0.5f, 0.5f), 8, 1);
            Assert.Empty(levels);

            Thread.Sleep(120);
            resampler.Process(FloatBytes(0.5f, 0.5f), 8, 1);
            Assert.Single(levels);
            Assert.Equal(1.0, levels[0], 10);

            resampler.Process(FloatBytes(0.5f, 0.5f), 8, 1);
            Assert.Single(levels);
        }
    }
}
