using System.Collections.Generic;

namespace DanceLab.View
{
    /// <summary>
    /// T111f8sc1 (дробление FrameFollower.cs): кеш планов камер (S48). Вынесен из
    /// FrameFollower (поля plans/plansW..plansVh и GetPlan), тело перенесено слово в слово.
    /// </summary>
    internal sealed class FramingPlanCache
    {
        private Dictionary<string, FramingPlan>? plans;  // кеш планов по камере для одного набора размеров
        private double plansW, plansH, plansVw, plansVh; // размеры окна и видео, на которых построен кеш

        /// <summary>
        /// План камеры (S48): строится один раз на набор размеров окна и видео и
        /// переиспользуется; смена любого размера перестраивает кеш целиком.
        /// </summary>
        internal FramingPlan Get(string camera, CamTrack track, double windowW, double windowH, double videoW, double videoH)
        {
            if (plans == null || plansW != windowW || plansH != windowH || plansVw != videoW || plansVh != videoH)
            {
                plans = new Dictionary<string, FramingPlan>();
                plansW = windowW;
                plansH = windowH;
                plansVw = videoW;
                plansVh = videoH;
            }

            if (!plans.TryGetValue(camera, out var plan))
            {
                plan = new FramingPlan(track, windowW, windowH, videoW, videoH);
                plans.Add(camera, plan);
            }

            return plan;
        }
    }
}
