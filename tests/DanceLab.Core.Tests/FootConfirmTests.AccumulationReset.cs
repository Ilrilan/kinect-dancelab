using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using Xunit;
using static DanceLab.Core.Tests.FootConfirmHelpers;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Сброс накопления: пропажа человека посреди удержания и tracker.Reset() — подтверждение только через полное удержание заново. Выделено из FootConfirmTests.cs при дроблении, T111f8u5.
    /// </summary>
    public class FootConfirmAccumulationResetTests
    {
        [Fact]
        public void PersonLostMidHold_AccumulationReset_ConfirmAFullHoldLater()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);

            // 18 кадров выдвижения (0,6 с), затем 18 кадров без человека (0,6 с).
            for (var i = 1; i <= 18; i++)
            {
                tracker.Update(Step, outPose);
            }

            for (var i = 19; i <= 36; i++)
            {
                tracker.Update(Step, null);
            }

            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(0.0, tracker.FootOutM, 9);

            // Человек вернулся, нога снова выдвинута: накопление с нуля — подтверждение
            // только через полное удержание, на 36-м кадре после возврата (кадр 72), то есть
            // на целый удержание (36 кадров) позже, чем без пропажи (кадр 36).
            for (var i = 37; i <= 71; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
        }

        [Fact]
        public void Reset_ClearsEverythingIncludingConfirmCount()
        {
            var tracker = new FootConfirmTracker();
            var outPose = GestureDemo.WithFootOut(GestureDemo.Stance(), FootSide.Right, OutM);

            // Подтверждение состояло.
            for (var i = 1; i <= 36; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);
            Assert.Equal(FootSide.Right, tracker.FootOut);

            tracker.Reset();
            Assert.Equal(0, tracker.ConfirmCount);
            Assert.Equal(FootSide.None, tracker.LastConfirm);
            Assert.Equal(FootSide.None, tracker.FootOut);
            Assert.Equal(0.0, tracker.FootOutM, 9);

            // После Reset накопление с нуля: 35 кадров — нет, 36-й — подтверждение.
            for (var i = 1; i <= 35; i++)
            {
                tracker.Update(Step, outPose);
            }

            Assert.Equal(0, tracker.ConfirmCount);
            tracker.Update(Step, outPose);
            Assert.Equal(1, tracker.ConfirmCount);
            Assert.Equal(FootSide.Right, tracker.LastConfirm);
        }
    }
}
