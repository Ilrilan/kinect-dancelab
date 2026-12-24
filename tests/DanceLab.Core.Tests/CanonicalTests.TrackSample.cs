using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class CanonicalTests
    {
        /// <summary>Интерполяция версии 2 (S39): roll линейно, basis покомпонентно, середина даёт среднее арифметическое.</summary>
        [Fact]
        public void SampleInterpolatesTorsoRollAndBasis()
        {
            var bones = new double[CanonicalFrame.BoneCount * 3];
            var valid = new bool[CanonicalFrame.BoneCount];
            var basisA = new double[] { 1, 0, 0, 0, 1, 0, 0, 0, 1 };
            var basisB = new double[] { 0, 1, 0, 1, 0, 0, 0, 0, 1 };
            var track = new CanonicalTrack(60, 0.8, new List<CanonicalFrame>
            {
                new CanonicalFrame(0.0, bones, valid, 0, 0, 0, 0, 0, 0, 0, 0.0, basisA),
                new CanonicalFrame(1.0, bones, valid, 0, 0, 0, 0, 0, 0, 0, 0.4, basisB),
            });

            var mid = track.Sample(0.5);
            Assert.Equal(0.2, mid.TorsoRollRad, 9);
            Assert.True(mid.HasTorsoBasis);
            Assert.NotNull(mid.TorsoBasis);
            Assert.Equal(9, mid.TorsoBasis!.Length);
            for (var i = 0; i < 9; i++)
            {
                Assert.Equal((basisA[i] + basisB[i]) / 2.0, mid.TorsoBasis[i], 9);
            }
        }

        /// <summary>Эталон пробы от импортёра T1: загрузка, число кадров, единичность костей. Без данных — пропуск.</summary>
        [Fact]
        public void ReferenceCanonicalJsonFromImporterLoads()
        {
            var path = FindReferenceFile();
            if (path == null)
            {
                return;
            }

            var track = CanonicalTrack.Load(path);
            Assert.Equal(443, track.Frames.Count);
            // SMPL-источник с T16; COCO давал 0.710-0.713
            Assert.InRange(track.LegLengthM, 0.670, 0.690);
            Assert.InRange(track.Frames[track.Frames.Count - 1].TSec, 7.366, 7.368);
            for (var k = 0; k < track.Frames.Count; k++)
            {
                var f = track.Frames[k];
                for (var i = 0; i < CanonicalFrame.BoneCount; i++)
                {
                    if (!f.BoneValid[i])
                    {
                        continue;
                    }

                    var x = f.Bones[i * 3];
                    var y = f.Bones[(i * 3) + 1];
                    var z = f.Bones[(i * 3) + 2];
                    var length = Math.Sqrt((x * x) + (y * y) + (z * z));
                    Assert.InRange(length, 1.0 - 1e-4, 1.0 + 1e-4);
                }
            }
        }

        private static string? FindReferenceFile()
        {
            DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, "data", "derived", "trial", "gLO_sBM_cAll_d14_mLO5_ch02.canonical.json");
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                dir = dir.Parent;
            }

            return null;
        }
    }
}
