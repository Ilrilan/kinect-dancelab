namespace DanceLab.Core.Gestures
{
    /// <summary>Событие листания у края экрана (specs/player/trial-layout-gesture.md, S149).</summary>
    public enum EdgePageEvent
    {
        /// <summary>События на кадре нет.</summary>
        None,

        /// <summary>Рука удержана за правым краем — следующая страница.</summary>
        Forward,

        /// <summary>Рука удержана за левым краем — предыдущая страница.</summary>
        Backward,
    }

    /// <summary>
    /// Листание у края экрана (specs/player/trial-layout-gesture.md, S149; контракт — подраздел
    /// «Ядро», задача T110y0). Рука выносится за край окна и держится неподвижно holdSec секунд —
    /// страница переворачивается; пока рука стоит у края, кольцо заполняется по прогрессу.
    /// После переворота нужно увести руку обратно в окно и занести снова (взвод снимается до
    /// возвращения курсора внутрь окна не меньше чем на ReenterFrac). Один EdgePager на один
    /// листаемый список; при входе на экран — <see cref="Reset"/>.
    /// </summary>
    public sealed class EdgePager
    {
        /// <summary>Курсор вернулся в окно не меньше чем на эту долю ширины — взвод листания (на глаз).</summary>
        public const double ReenterFrac = 0.02;

        /// <summary>Страховка сравнений прогресса (как в GestureTargetsMath): вычитания времён кадров.</summary>
        private const double Eps = 1e-9;

        private readonly double edgeZone;
        private bool armedForward;
        private bool armedBackward;
        private bool holdingForward;
        private bool holdingBackward;
        private double holdStartForward;
        private double holdStartBackward;
        private double forwardProgress;
        private double backwardProgress;
        private bool inForwardZone;
        private bool inBackwardZone;

        /// <summary>Время удержания у края, секунды; читается на каждом шаге, окно обновляет
        /// при смене настройки (specs/player/trial-settings.md).</summary>
        public double HoldSec { get; set; }

        /// <summary>Создаёт листание: holdSec — время удержания у края (умолчание настроек; окно
        /// подаёт значение из TuningSettings), edgeZone — глубина зоны у края в долях ширины
        /// площади (PageEdgeZone) из GestureTracker.</summary>
        public EdgePager(double holdSec, double edgeZone)
        {
            HoldSec = holdSec;
            this.edgeZone = edgeZone;
            armedForward = true;
            armedBackward = true;
        }

        /// <summary>Заполнение кольца «›», 0..1.</summary>
        public double ForwardProgress => forwardProgress;

        /// <summary>Заполнение кольца «‹», 0..1.</summary>
        public double BackwardProgress => backwardProgress;

        /// <summary>Рука за правым краем: рисовать «›».</summary>
        public bool InForwardZone => inForwardZone;

        /// <summary>Рука за левым краем: рисовать «‹».</summary>
        public bool InBackwardZone => inBackwardZone;

        /// <summary>
        /// Кадр листания: cursorUFrac — положение курсора в долях ширины площади до прижатия к
        /// границам окна (за правым краем больше 1, за левым меньше 0), still — рука неподвижна
        /// (Pointing.Still). Возвращает событие переворота страницы, если удержание дошло до конца.
        /// </summary>
        public EdgePageEvent Feed(double tSec, double cursorUFrac, bool still, bool canForward, bool canBackward)
        {
            inForwardZone = cursorUFrac > 1.0 + edgeZone;
            inBackwardZone = cursorUFrac < -edgeZone;

            // Взвод возвращается, когда курсор пришёл внутрь окна не меньше чем на ReenterFrac:
            // справа — из 1 − ReenterFrac, слева зеркально — от левого края (cursorUFrac >
            // ReenterFrac; S149: после переворота руку уводят обратно в окно и заносят снова).
            if (cursorUFrac < 1.0 - ReenterFrac)
            {
                armedForward = true;
            }

            if (cursorUFrac > ReenterFrac)
            {
                armedBackward = true;
            }

            var result = EdgePageEvent.None;
            if (inForwardZone && armedForward && still && canForward)
            {
                if (!holdingForward)
                {
                    holdingForward = true;
                    holdStartForward = tSec;
                }

                forwardProgress = System.Math.Min(1.0, (tSec - holdStartForward) / HoldSec);
                if (forwardProgress >= 1.0 - Eps)
                {
                    result = EdgePageEvent.Forward;
                    armedForward = false;
                    forwardProgress = 0.0;
                    holdingForward = false;
                }
            }
            else
            {
                // Рука задвигалась, ушла из зоны или листание в эту сторону недоступно —
                // прогресс и начало удержания сбрасываются.
                forwardProgress = 0.0;
                holdingForward = false;
            }

            // Левый край зеркально.
            if (inBackwardZone && armedBackward && still && canBackward)
            {
                if (!holdingBackward)
                {
                    holdingBackward = true;
                    holdStartBackward = tSec;
                }

                backwardProgress = System.Math.Min(1.0, (tSec - holdStartBackward) / HoldSec);
                if (backwardProgress >= 1.0 - Eps)
                {
                    result = EdgePageEvent.Backward;
                    armedBackward = false;
                    backwardProgress = 0.0;
                    holdingBackward = false;
                }
            }
            else
            {
                backwardProgress = 0.0;
                holdingBackward = false;
            }

            return result;
        }

        /// <summary>Сброс при входе на экран: оба взвода стоят, прогресс нулевой.</summary>
        public void Reset()
        {
            armedForward = true;
            armedBackward = true;
            holdingForward = false;
            holdingBackward = false;
            forwardProgress = 0.0;
            backwardProgress = 0.0;
            inForwardZone = false;
            inBackwardZone = false;
        }
    }
}
