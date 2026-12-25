using System;
using System.Collections.Generic;
using DanceLab.Core.Gestures;
using DanceLab.Core.Settings;
using Xunit;

namespace DanceLab.Core.Tests
{
/// <summary>Общие помощники групп EdgePagerTests: константы сценариев и подача кадров (перенос из EdgePagerTests.cs).</summary>
    internal static class EdgePagerTestsHelpers
    {
        /// <summary>Время удержания из спеки: 2 секунды (S149).</summary>
        internal const double HoldSec = 2.0;

        /// <summary>Глубина зоны у края в долях ширины; курсор в тестах стоит на 1,05 и −0,05.</summary>
        internal const double EdgeZone = 0.02;

        /// <summary>Шаг кадров: 1/30 секунды.</summary>
        internal const double FrameSec = 1.0 / 30.0;

        /// <summary>Допуск времени события: полкадра.</summary>
        internal const double TimeEps = 1.0 / 60.0;

        /// <summary>Позиция курсора за правым краем окна.</summary>
        internal const double RightOut = 1.05;

        /// <summary>Позиция курсора за левым краем окна.</summary>
        internal const double LeftOut = -0.05;

        /// <summary>Позиция курсора внутри окна у правого края (1 − 0,03 меньше 1 − ReenterFrac).</summary>
        internal const double RightIn = 0.97;

        internal static EdgePageEvent Feed(EdgePager pager, double tSec, double u, bool still, bool canForward, bool canBackward)
        {
            return pager.Feed(tSec, u, still, canForward, canBackward);
        }

        internal static void CollectEvents(EdgePager pager, int fromFrame, int toFrame, double u, bool still, bool canForward, bool canBackward, List<EdgePageEvent> events, List<double> times)
        {
            for (var k = fromFrame; k <= toFrame; k++)
            {
                var ev = Feed(pager, k * FrameSec, u, still, canForward, canBackward);
                if (ev != EdgePageEvent.None)
                {
                    events.Add(ev);
                    times.Add(k * FrameSec);
                }
            }
        }
    }
}
