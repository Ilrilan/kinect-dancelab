// T154a (S154): безоконная проверка подтверждения удержанием курсора (specs/player/
// gesture-menu.md, раздел Contract «Жестовый курсор: подтверждение
// удержанием»): реальный GestureController с демо-позой наведения GestureDemo.PointAt,
// HoldSec = 2,5, время тактами по 1/30 с. Наведение и удержание 2,5 с — одно нажатие
// (Activated один раз), второе — только после ухода и возврата курсора; уход на один такт
// обнуляет накопление; кивок при удержании — нажатие кивком, заполнение сброшено и
// удержание не срабатывает, пока курсор не уйдёт; смена цели обнуляет; без цели удержание
// ничего не делает; HoldProgress растёт от 0 к 1 за время удержания; строку ввода hold
// пишет контроллер — владелец; повторного нажатия без ухода курсора нет. Окно не создаётся
// (StaRunner), как в GestureSideArmFootInputTests.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{

    /// <summary>Подтверждение удержанием курсора: состояние контроллера и нажатия целей.</summary>

    public partial class GestureHoldTests

    {

        [Fact]
        public void Hold_FullTime_PressesOnce_SecondOnlyAfterLeaveAndReturn()
        {
            var (controller, journal) = Setup();
            var activations = 0;
            FrameworkElement? activated = null;
            controller.Activated += element =>
            {
                activations++;
                activated = element;
            };

            StaRunner.Run(() =>
            {
                var (targets, left, _, leftActivations, rightActivations) = BuildTargets(controller);

                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, HoldFrames);

                Assert.Equal(1, activations); // удержание 2,5 с — одно нажатие
                Assert.Equal(left, activated);
                Assert.Single(leftActivations); // нажатие цели: Activated контроллера (T111f12a)
                Assert.Equal("hold", controller.LastConfirmSource);
                Assert.False(controller.HoldArmed); // разряжено до ухода курсора

                // держимся дальше без ухода: повторного нажатия нет (S154)
                StepFrames(controller, AimPose(targets[0]), targets, HoldFrames);
                Assert.Equal(1, activations);
                Assert.Single(leftActivations);
                Assert.Empty(rightActivations);

                // уход (стойка, один такт) и возврат: нажатие той же цели снова
                Stance(controller, 1);
                Hover(controller, targets);
                StepFrames(controller, AimPose(targets[0]), targets, HoldFrames);

                Assert.Equal(2, activations);
                Assert.Equal(2, leftActivations.Count);

                var holdLines = ReadAll(journal.Path).Select(JournalLine.Parse)
                    .Where(l => l.Kind == "input" && l.What == "hold").ToArray();
                Assert.Equal(2, holdLines.Length); // строку ввода hold пишет контроллер — владелец
                Assert.All(holdLines, l => Assert.StartsWith("удержание курсора: ", l.Details));
            });
            journal.Dispose();
        }

    }
}
