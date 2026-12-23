// T111f3c2a: тесты ядра — признаки шага ступени Play (specs/player/trial-play-states.md,
// «Этап T111f3c2»): CarrierHalted и IsMenuLayer над именем шага. Отдельный файл: файл
// PlayStepsTests.cs близок к порогу в 150 строк.
// С задачи C1a изменения автомата (specs/player/trial-architecture-change.md): четыре предиката
// одного шага (IsPreview, IsFinal, IsWaitingStartPose, IsPrepare), факт (3).

using System;
using System.Linq;
using DanceLab.Core.Flow;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>Ядро, Flow (T111f3c2a): признаки шага ступени Play — CarrierHalted, IsMenuLayer, IsPreview, IsFinal, IsWaitingStartPose, IsPrepare.</summary>
    public class PlayStepPredicatesTests
    {
        /// <summary>(1) CarrierHalted — ложь для Playing, Preview, пустой строки и null;
        /// истина для остальных двенадцати имён из All.</summary>
        [Fact]
        public void CarrierHalted_FalseForPlayingPreview_TrueForOtherTwelve()
        {
            Assert.Equal(12, PlaySteps.All.Count(PlaySteps.CarrierHalted));

            foreach (var name in new string?[] { PlaySteps.Playing, PlaySteps.Preview, string.Empty, null })
            {
                Assert.False(PlaySteps.CarrierHalted(name), name ?? "null");
            }

            foreach (var name in PlaySteps.All)
            {
                if (name == PlaySteps.Playing || name == PlaySteps.Preview)
                {
                    continue;
                }

                Assert.True(PlaySteps.CarrierHalted(name), name);
            }
        }

        /// <summary>(2) IsMenuLayer — истина для трёх экранов меню с суффиксом .Stop и без (шесть имён);
        /// ложь для Paused, Paused.Stop, Playing, Final, WaitStartPose, пустой строки и null.</summary>
        [Fact]
        public void IsMenuLayer_TrueForMenuScreensWithAndWithoutStop_FalseForOthers()
        {
            foreach (var name in new[]
            {
                PlaySteps.PauseMenu, PlaySteps.PauseMenu + PlaySteps.StopSuffix,
                PlaySteps.PauseCamera, PlaySteps.PauseCamera + PlaySteps.StopSuffix,
                PlaySteps.PauseViews, PlaySteps.PauseViews + PlaySteps.StopSuffix,
            })
            {
                Assert.True(PlaySteps.IsMenuLayer(name), name);
            }

            foreach (var name in new string?[]
            {
                PlaySteps.Paused, PlaySteps.Paused + PlaySteps.StopSuffix,
                PlaySteps.Playing, PlaySteps.Final, PlaySteps.WaitStartPose,
                string.Empty, null,
            })
            {
                Assert.False(PlaySteps.IsMenuLayer(name), name ?? "null");
            }
        }

        /// <summary>(3) IsPreview, IsFinal, IsWaitingStartPose, IsPrepare: таблица по всем 14 именам
        /// из All и по пустой строке, null и чужим именам. Каждый предикат истинен ровно на одном
        /// шаге, на остальных тринадцати ложен.</summary>
        [Fact]
        public void FourStepPredicates_TrueExactlyOnTheirOwnStep()
        {
            var cases = new (string TrueName, Func<string?, bool> Predicate)[]
            {
                (PlaySteps.Preview, PlaySteps.IsPreview),
                (PlaySteps.Final, PlaySteps.IsFinal),
                (PlaySteps.WaitStartPose, PlaySteps.IsWaitingStartPose),
                (PlaySteps.Prepare, PlaySteps.IsPrepare),
            };

            foreach (var (trueName, predicate) in cases)
            {
                foreach (var name in PlaySteps.All)
                {
                    Assert.True(predicate(name) == (name == trueName), predicate.Method.Name + " " + name);
                }

                foreach (var name in new string?[] { string.Empty, null, "Playing.Stop", "preview" })
                {
                    Assert.False(predicate(name), predicate.Method.Name + " " + (name ?? "null"));
                }
            }
        }
    }
}
