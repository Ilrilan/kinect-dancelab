// T111f3a: имена шагов ступени Play (specs/player/trial-play-states.md, «Шаги ступени Play»,
// «Контракт» → «Новое публичное API»); строки таблицы — PlayerFlow.Play*.cs (T111f3a, этап 2).

namespace DanceLab.Core.Flow
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Имена шагов ступени Play (T111f3a): шаг — строка FlowState.Step при Stage.Play,
    /// в журнале состояние пишется как Play.&lt;шаг&gt;. Пауза после позы остановки несёт
    /// суффикс .Stop (S102, отметка отката к начальной позе) — отдельное подсостояние паузы.
    /// </summary>
    public static class PlaySteps
    {
        /// <summary>Ожидание начальной позы (S104).</summary>
        public const string WaitStartPose = "WaitStartPose";

        /// <summary>Отсчёт попытки 3–5 с (S14).</summary>
        public const string Countdown = "Countdown";

        /// <summary>«Приготовиться» и отсчёт 3 с после паузы с откатом (S102).</summary>
        public const string Prepare = "Prepare";

        /// <summary>Танец идёт.</summary>
        public const string Playing = "Playing";

        /// <summary>Пауза трека, меню и экраны закрыты.</summary>
        public const string Paused = "Paused";

        /// <summary>Меню паузы (S103).</summary>
        public const string PauseMenu = "PauseMenu";

        /// <summary>Экран положений паузы (S146, S148).</summary>
        public const string PauseCamera = "PauseCamera";

        /// <summary>Экран «Ракурсы эталона» паузы (S148).</summary>
        public const string PauseViews = "PauseViews";

        /// <summary>Итоги (T20, S28).</summary>
        public const string Final = "Final";

        /// <summary>Показ записи (S106).</summary>
        public const string Preview = "Preview";

        /// <summary>Суффикс паузы после позы остановки (S102): к имени шага добавляется .Stop.</summary>
        public const string StopSuffix = ".Stop";

        /// <summary>Все 14 имён шагов: десять шагов, затем четыре паузы с суффиксом .Stop.</summary>
        public static readonly IReadOnlyList<string> All = new[]
        {
            WaitStartPose,
            Countdown,
            Prepare,
            Playing,
            Paused,
            PauseMenu,
            PauseCamera,
            PauseViews,
            Final,
            Preview,
            Paused + StopSuffix,
            PauseMenu + StopSuffix,
            PauseCamera + StopSuffix,
            PauseViews + StopSuffix,
        };

        private static readonly HashSet<string> StepNames = new HashSet<string>(All, StringComparer.Ordinal);

        private static readonly HashSet<string> PauseNames = new HashSet<string>(StringComparer.Ordinal)
        {
            Paused,
            PauseMenu,
            PauseCamera,
            PauseViews,
            Paused + StopSuffix,
            PauseMenu + StopSuffix,
            PauseCamera + StopSuffix,
            PauseViews + StopSuffix,
        };

        /// <summary>Имя — один из 14 шагов ступени Play.</summary>
        public static bool IsPlayStep(string? name)
        {
            return name != null && StepNames.Contains(name);
        }

        /// <summary>Имя — шаг паузы: четыре паузы с суффиксом .Stop и без.</summary>
        public static bool IsPauseStep(string? name)
        {
            return name != null && PauseNames.Contains(name);
        }

        /// <summary>Имя несёт суффикс .Stop.</summary>
        public static bool HasStopSuffix(string? name)
        {
            return name != null && name.EndsWith(StopSuffix, StringComparison.Ordinal);
        }

        /// <summary>Имя паузы с суффиксом .Stop; имя уже с суффиксом возвращается как есть.</summary>
        public static string WithStop(string name)
        {
            return HasStopSuffix(name) ? name : name + StopSuffix;
        }

        /// <summary>Имя без суффикса .Stop; чужие имена возвращаются как есть.</summary>
        public static string? BaseOf(string? name)
        {
            if (name == null)
            {
                return null;
            }

            return HasStopSuffix(name) ? name.Substring(0, name.Length - StopSuffix.Length) : name;
        }

        /// <summary>Носитель стоит на этом шаге: всякий шаг ступени Play, кроме Playing и Preview
        /// (в показе носитель стоит или идёт по данным попытки, не по шагу). Пустое и чужое имя — false.</summary>
        public static bool CarrierHalted(string? name)
        {
            return IsPlayStep(name) && name != Playing && name != Preview;
        }

        /// <summary>Шаг — показ записи (Preview). Пустое и чужое имя — false.</summary>
        public static bool IsPreview(string? name)
        {
            return name == Preview;
        }

        /// <summary>Шаг — итоги (Final). Пустое и чужое имя — false.</summary>
        public static bool IsFinal(string? name)
        {
            return name == Final;
        }

        /// <summary>Шаг — ожидание начальной позы (WaitStartPose). Пустое и чужое имя — false.</summary>
        public static bool IsWaitingStartPose(string? name)
        {
            return name == WaitStartPose;
        }

        /// <summary>Шаг — «Приготовиться» с отсчётом после отката (Prepare). Пустое и чужое имя — false.</summary>
        public static bool IsPrepare(string? name)
        {
            return name == Prepare;
        }

        /// <summary>Шаг слоя меню паузы: меню открыто само или под экраном ракурсов (PauseMenu,
        /// PauseCamera, PauseViews, с суффиксом .Stop и без). Пустое и чужое имя — false.</summary>
        public static bool IsMenuLayer(string? name)
        {
            var baseName = BaseOf(name);
            return baseName == PauseMenu || baseName == PauseCamera || baseName == PauseViews;
        }

        /// <summary>Состояние ступени Play с шагом name.</summary>
        public static FlowState State(string name)
        {
            return FlowState.Play(name);
        }
    }
}
