using System;
using System.Windows;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>
    /// Удержание курсора на цели (specs/player/trial-gesture-menu-confirmation.md S154, T154a):
    /// пока курсор в ореоле одной цели HoldSec из настроек игры, цель нажимается тем же путём,
    /// что кивок (Activate) с источником «hold»; чтобы нажать ту же цель ещё раз, курсор уводят
    /// и наводят снова. Без наведённой цели удержание ничего не делает; листанию у края не
    /// мешает (у края курсор не на цели). Строку ввода hold и нажатие цели подаёт владелец —
    /// GestureController. Вынесено из GestureController при дроблении файла (T111f8, T111f8sk3).
    /// </summary>
    internal sealed class GestureHoldState
    {
        private FrameworkElement? holdTarget;  // цель, на которой копится удержание (S154, T154a)
        private double holdElapsedSec;         // накопленные секунды удержания на HoldTarget
        private bool holdArmed;                // может ли удержание нажать: ложь после нажатия до ухода курсора

        /// <summary>Цель, на которой копится удержание (S154, T154a); курсор вне ореолов — null.</summary>
        public FrameworkElement? Target => holdTarget;

        /// <summary>Накопленные секунды удержания на Target (S154): растёт тактами, пока
        /// курсор на той же цели; уход с цели или нажатие другим способом обнуляют.</summary>
        public double ElapsedSec => holdElapsedSec;

        /// <summary>Прогресс удержания 0…1 (S154): доля накопления от HoldSec; нажатие другим
        /// способом и нажатие удержанием сбрасывают в 0.</summary>
        public double Progress { get; private set; }

        /// <summary>Может ли удержание нажать текущую цель (S154): ложь от нажатия (удержанием,
        /// кивком, второй рукой, ногой) до ухода курсора из ореола цели.</summary>
        public bool Armed => holdArmed;

        /// <summary>Сброс удержания с взводом (курсор ушёл с цели, пропал или Reset): цель
        /// потеряна, накопление обнулено, удержание может нажать следующую пришедшую цель.</summary>
        public void Reset()
        {
            holdTarget = null;
            holdElapsedSec = 0.0;
            Progress = 0.0;
            holdArmed = true;
        }

        /// <summary>Разряд удержания с сохранением цели (нажатие наведённой цели другим
        /// способом — кивком, второй рукой, ногой или самим удержанием): накопление обнулено,
        /// удержание не нажимает, пока курсор не уйдёт из ореола и не вернётся (S154).</summary>
        public void Disarm()
        {
            holdElapsedSec = 0.0;
            Progress = 0.0;
            holdArmed = false;
        }

        /// <summary>Приход курсора на цель этого тика (S154): та же цель — накопление продолжается;
        /// другая цель или потеря цели — накопление заново, удержание взведено.</summary>
        public void OnArrival(FrameworkElement? activeElement)
        {
            if (activeElement == null)
            {
                if (holdTarget != null)
                {
                    Reset(); // курсор ушёл с цели: взвод до возврата (S154)
                }

                return;
            }

            if (!ReferenceEquals(holdTarget, activeElement))
            {
                holdTarget = activeElement; // курсор пришёл на новую цель: накопление с нуля (S154)
                holdElapsedSec = 0.0;
                Progress = 0.0;
                holdArmed = true;
            }
        }

        /// <summary>Накопление такта (S154): с наведённой и взведённой целью ElapsedSec
        /// растёт на такт, Progress идёт от 0 к 1 за holdSec; когда накопление достигло
        /// holdSec — возвращается нажатая цель и накопленные секунды (строку ввода hold,
        /// источник «hold» и нажатие цели подаёт владелец), разряд до ухода курсора из
        /// ореола. Нажатая этим тиком другим способом цель уже разряжена (Disarm в
        /// обработчиках нажатий) и не накапливает. Накопления нет — цель null.</summary>
        public (FrameworkElement? Target, double ElapsedSec) Tick(double dtSec, ConfirmMethods methods, double holdSec)
        {
            if (!methods.CursorHold)
            {
                return (null, 0.0); // выключенное удержание не накапливает и не нажимает (S156, T156)
            }

            var target = holdTarget;
            if (target == null || !holdArmed)
            {
                return (null, 0.0);
            }

            holdElapsedSec += dtSec;
            Progress = holdSec > 0.0 ? Math.Min(1.0, holdElapsedSec / holdSec) : 1.0;
            if (holdElapsedSec < holdSec)
            {
                return (null, 0.0);
            }

            var fired = (Target: target, ElapsedSec: holdElapsedSec);
            Disarm(); // повторное нажатие той же цели — только после ухода и возврата курсора (S154)
            return fired;
        }
    }
}
