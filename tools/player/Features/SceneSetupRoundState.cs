// Features/SceneSetupRoundState.cs — состояние хода полной настройки (T111f8sl18): номер круга,
// пауза круга, срок шага итога, «Принято», задержка кива «Точность низка», выдержка зоны места
// и последнее смещение игрока. Вынесено из Features/SceneSetupFeature.cs: host-backed поля
// читаются и пишутся напрямую через ISceneSetupHost, четыре ранее локальных поля фичи стали
// внутренними свойствами; сброс хода и предикаты часов — общая логика запуска, повторов
// настройки и строк таблицы переходов.

namespace DanceLab.Player
{
    /// <summary>Состояние хода полной настройки: круг, пауза, итог, «Принято», выдержка зоны;
    /// время ведут часы ISceneSetupHost.SceneSetupClock.</summary>
    internal sealed class SceneSetupRoundState
    {
        private readonly ISceneSetupHost host;

        /// <summary>До каких часов настройки шаг итога стоит на экране, затем меню само
        /// (S126, T110ac); итога нет — −1.</summary>
        internal double SceneSetupDoneUntil { get; set; } = -1.0;

        /// <summary>До каких часов настройки показывается «Принято» (S112, на глаз: 1,2 с).</summary>
        internal double SceneSetupAcceptedUntil { get; set; } = -1.0;

        /// <summary>Момент входа игрока в зону места на часах настройки (S128, T110af3b);
        /// игрок вне зоны — null.</summary>
        internal double? SceneSetupZoneSince { get; set; }

        /// <summary>Текущее смещение игрока от центра настройки, м со знаком: плюс — в сторону
        /// левой руки игрока (S128, T110af3b); человека нет или центр не определён — NaN.</summary>
        internal double SceneSetupPlayerOffsetM { get; set; } = double.NaN;

        /// <summary>Часть окно отдаёт в конструкторе: члены окна вне области и поля области.</summary>
        internal SceneSetupRoundState(ISceneSetupHost host)
        {
            this.host = host;
        }

        /// <summary>Сброс хода к началу (общие строки StartSceneSetup, RestartSceneSetup и
        /// GoSceneSetupReady): показы пусты, первый круг с центра, центр измеряется заново
        /// по показам центра (S112, T110s2; S128, T110af3b).</summary>
        internal void ResetProgress()
        {
            host.SceneSetupAims.Clear();
            host.SceneSetupPassAims.Clear();
            host.SceneSetupRound = 1;
            host.SceneSetupPlace = SceneSetupPlace.Center;
            host.SceneSetupCenterX = double.NaN;
            host.SceneSetupCenterZ = double.NaN;
            host.SceneSetupCenterSamples.Clear();
            SceneSetupZoneSince = null;
            host.SceneSetupZoneAsked = false;
        }

        /// <summary>Пауза круга назначена и часы настройки дошли до её конца (T111f4d,
        /// часть b1): условие строки Elapsed шага Points и предикат действия
        /// SceneSetup.SecondRound читают одни данные.</summary>
        internal bool SceneSetupPauseOver()
        {
            return host.SceneSetupPauseUntil > 0.0 && host.SceneSetupClock >= host.SceneSetupPauseUntil;
        }

        /// <summary>Прошла ли задержка кива без выбранной кнопки на шаге «Точность низка»
        /// (S130, T110af3b): от открытия шага прошло не меньше AccuracyLowNodDelaySec.</summary>
        internal bool SceneSetupAccuracyLowNodAllowed()
        {
            return !double.IsNaN(host.SceneSetupAccuracyLowOpenedAt)
                && host.SceneSetupClock - host.SceneSetupAccuracyLowOpenedAt >= host.AccuracyLowNodDelaySec;
        }
    }
}
