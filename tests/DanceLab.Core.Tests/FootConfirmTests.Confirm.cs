using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.FootConfirmHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Подтверждение выдвинутой ноги (specs/player/trial-gesture-menu-confirmation.md, S153, T153a): удержание FootOutHoldSec 1,2 с даёт одно подтверждение на сторону (кадр 36 при 30 кадрах в секунду), повторное только после возврата ноги, в том числе через транзитную зону. Выделено из FootConfirmTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class FootConfirmTests
    {
        [Fact]
        public void RightLeg_Hold1200ms_OneConfirmUntilReturned_SecondAfterReturn()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);
            var restPose = GestureDemo.Stance();

            // 35 кадров выдвижения — подтверждения ещё нет (35/30 < 1,2).
            for (var i = 1; i <= 35; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.FootOut);
            Assert.Equal(OutM, tracker.FootOutM, 9);

            // 36-й кадр: 36/30 = 1,2 с непрерывного выдвижения — подтверждение.
            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);

            // Нога остаётся выдвинутой до 3 с — повторных подтверждений нет.
            for (var i = 37; i <= 90; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);

            // Возврат: выдвижение 0 меньше FootRestM — подтверждение взводится заново.
            for (var i = 91; i <= 100; i++)
            {
                tracker.Update(Step, restPose);
            }

            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(0.0, tracker.FootOutM, 9);

            // Новое выдвижение: второе подтверждение — через полное удержание (кадр 136).
            for (var i = 101; i <= 135; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(2, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);
        }

        [Fact]
        public void LeftLeg_Hold1200ms_ConfirmsWithSideLeft()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Left, OutM);
            var restPose = GestureDemo.Stance();

            for (var i = 1; i <= 35; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.Left, tracker.FootOut);

            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Left, tracker.LastConfirm);

            // Только одно, пока нога не возвращена; после возврата — второе.
            for (var i = 37; i <= 90; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);

            for (var i = 91; i <= 100; i++)
            {
                tracker.Update(Step, restPose);
            }

            for (var i = 101; i <= 136; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(2, tracker.ConfirmCount);
            Assert.Equal(FootSide.Left, tracker.LastConfirm);
        }

        [Fact]
        public void ReturnThroughTransientZone_RearmsConfirm_NewExtensionConfirms()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);
            var transientPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, 0.15);
            var restPose = GestureDemo.Stance();

            // Подтверждение состояло.
            for (var i = 1; i <= 36; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);

            // Промежуточная зона (выдвижение 0,15 — между FootRestM и FootOutMinM):
            // непрерывность нарушена, но нога ещё не возвращена — взвода нет.
            for (var i = 1; i <= 5; i++)
            {
                tracker.Update(Step, transientPose);
            }

            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(1, tracker.ConfirmCount);

            // Возврат ниже FootRestM — подтверждение взводится заново.
            for (var i = 1; i <= 5; i++)
            {
                tracker.Update(Step, restPose);
            }

            Assert.Equal(FootSide.None, tracker.FootOut);

            // Новое выдвижение: второе подтверждение через полное удержание (36-й кадр).
            for (var i = 1; i <= 35; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(2, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);
        }
    }
}
