// Features/DuoZoneRenderer.cs — отрисовка зон игроков игрового экрана вдвоём: бледный
// призрак эталона и призрак игрока с краской отклонений в каждой зоне, статичный вид
// от корня эталона, линия пола со сдвигом, подсказка «игрока не видно» и строка
// «имя NN%». Те же кадры и отклонения игроков уходят слоям второй сцены парной игры
// (S6, T109ze-b). Тела UpdateZones и UpdateZoneSide вынесены из MainWindow.Duo.cs слово
// в слово (T111f8du2, specs/player/architecture.md, принцип 11): призраки зон, слои
// второй сцены, главный призрак и область окна приходят параметрами конструктора,
// данные и операции окна — делегатами; окно держит переходник UpdateZones.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Отрисовка зон игрового экрана вдвоём (duel, S5, T107e): тик зон
    /// Update (тело UpdateZones) и тик одной зоны UpdateZoneSide (T111f8du2).</summary>
    internal sealed class DuoZoneRenderer
    {
        private readonly GhostCanvas zoneGhostLeft;
        private readonly GhostCanvas zoneGhostRight;
        private readonly GhostCanvas secondUserLeft;   // слои игроков второй сцены (S6, T109ze-b):
        private readonly GhostCanvas secondUserRight;  // тот же кадр и отклонения, что боковая зона
        private readonly GhostCanvas ghost;
        private readonly Grid mainArea;
        private readonly Func<GhostLengths> ghostLen;
        private readonly Func<CanonicalTrack?> track;
        private readonly Func<bool> duoAttemptOn;
        private readonly Func<PlayerSide, PlayerRun> playerBySide;
        private readonly Func<AttemptComparison, bool> coverageOk;
        private readonly Action<int, bool> setZoneLost;
        private readonly Action<int, string, bool, double> setZoneScore;
        private readonly double duoLostHintSec;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public DuoZoneRenderer(GhostCanvas zoneGhostLeft, GhostCanvas zoneGhostRight,
            GhostCanvas secondUserLeft, GhostCanvas secondUserRight, GhostCanvas ghost,
            Grid mainArea, Func<GhostLengths> ghostLen, Func<CanonicalTrack?> track, Func<bool> duoAttemptOn,
            Func<PlayerSide, PlayerRun> playerBySide, Func<AttemptComparison, bool> coverageOk,
            Action<int, bool> setZoneLost, Action<int, string, bool, double> setZoneScore,
            double duoLostHintSec)
        {
            this.zoneGhostLeft = zoneGhostLeft;
            this.zoneGhostRight = zoneGhostRight;
            this.secondUserLeft = secondUserLeft;
            this.secondUserRight = secondUserRight;
            this.ghost = ghost;
            this.mainArea = mainArea;
            this.ghostLen = ghostLen;
            this.track = track;
            this.duoAttemptOn = duoAttemptOn;
            this.playerBySide = playerBySide;
            this.coverageOk = coverageOk;
            this.setZoneLost = setZoneLost;
            this.setZoneScore = setZoneScore;
            this.duoLostHintSec = duoLostHintSec;
        }

        /// <summary>Тик зон (тело UpdateZones, T111f8du2): без попытки вдвоём или без трека
        /// зоны пусты и подсказки скрыты; иначе — эталон, масштаб и пол центрального холста
        /// в обе зоны (см. сводку типа).</summary>
        public void Update(double t)
        {
            var currentTrack = track();
            if (!duoAttemptOn() || currentTrack == null)
            {
                zoneGhostLeft.SetUser(null, null);
                zoneGhostRight.SetUser(null, null);
                secondUserLeft.SetUser(null, null); // слои второй сцены пустеют вместе с зонами (S6, T109ze-b)
                secondUserRight.SetUser(null, null);
                setZoneLost(0, false); // в одиночной игре подсказок зон нет (S8, T107f)
                setZoneLost(1, false);
                return;
            }

            var reference = currentTrack.Sample(t);
            var scale = ghost.ScalePxPerM;     // масштаб и пол центрального холста (T107e)
            var floorScreenY = ghost.FloorScreenY;
            var refRoot = GhostCanvas.RootOf(reference, ghostLen());
            zoneGhostLeft.SetLengths(ghostLen()); // пропорции зон — как у центрального призрака
            zoneGhostRight.SetLengths(ghostLen());
            zoneGhostLeft.SetReference(reference);
            zoneGhostRight.SetReference(reference);

            UpdateZoneSide(zoneGhostLeft, secondUserLeft, 0, PlayerSide.Left, refRoot, scale, floorScreenY, t);
            UpdateZoneSide(zoneGhostRight, secondUserRight, 1, PlayerSide.Right, refRoot, scale, floorScreenY, t);
        }

        /// <summary>Тик одной зоны (T107e): статичный вид от корня эталона и строка «имя NN%»
        /// над зоной; кадра игрока нет — призрак игрока не рисуется, вид зоны тот же (T110k:
        /// ось середины зоны всегда равна корню эталона, множитель перспективы 1). Ось и масштаб
        /// зоны — только через ZoneProjection слоя вида (duel, Contract 2, T107f);
        /// масштаб — ZoneScale по высотам холстов зоны и центра, линия пола — центра со сдвигом.
        /// Тела игрока нет дольше секунды — подсказка «игрока не видно» по LostSinceSec игрока
        /// (S8, T107f2).</summary>
        private void UpdateZoneSide(GhostCanvas zoneGhost, GhostCanvas secondUser, int index, PlayerSide side,
            GhostVec refRoot, double scale, double floorScreenY, double t)
        {
            var zoneWidth = zoneGhost.ActualWidth;
            if (zoneWidth < 50 || double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0)
            {
                return; // зона ещё не разложилась или масштаб центра не готов
            }

            // линия пола зоны: та же линия, что у центра, минус сдвиг верха холста зоны
            // (строка «имя NN%» над холстом) относительно верха центрального холста
            var floor = floorScreenY;
            try
            {
                var zoneTop = zoneGhost.TranslatePoint(new Point(0, 0), mainArea).Y;
                var centerTop = ghost.TranslatePoint(new Point(0, 0), mainArea).Y;
                floor = floorScreenY - (zoneTop - centerTop);
            }
            catch (Exception)
            {
                // холсты ещё не в дереве: пол без сдвига, зона догонит на следующем тике
            }

            // масштаб зоны: масштаб центра, уменьшенный во столько раз, во сколько холст зоны
            // ниже холста центра, но не больше масштаба центра (S5, T107f)
            var zoneScale = ZoneProjection.ZoneScale(scale, zoneGhost.ActualHeight, ghost.ActualHeight);

            var run = playerBySide(side);
            if (run.LastFrame is CanonicalFrame frame)
            {
                // ось середины зоны — корень эталона (T110k): ось считает слой вида, множитель
                // перспективы 1; призрак игрока стоит у корня эталона (S123)
                var frame2 = new ZoneFrame(scale, floor, refRoot.X, refRoot.Z, refRoot.X, refRoot.Z);
                var centerScreenX = ZoneProjection.AxisCenterX(frame2, zoneWidth);

                // краска отклонений с тем же гейтом покрытия, что в одиночной игре
                var deviation = run.LastComparison is AttemptComparison comparison && coverageOk(comparison)
                    ? comparison.BoneDeviationRad
                    : null;
                zoneGhost.SetUser(frame, deviation);
                secondUser.SetUser(frame, deviation); // тот же кадр и отклонения — слою второй сцены (S6, T109ze-b)
                zoneGhost.SetStaticView(zoneScale, floor, centerScreenX);
            }
            else
            {
                zoneGhost.SetUser(null, null);
                secondUser.SetUser(null, null); // игрока нет — слой второй сцены пустеет вместе с зоной (S6, T109ze-b)
                // ось середины зоны — корень эталона и без кадра игрока (T110k): вид зоны один
                // и тот же с кадром игрока и без; глубина — корень эталона, множитель
                // перспективы 1
                var frame2 = new ZoneFrame(scale, floor, refRoot.X, refRoot.Z, refRoot.X, refRoot.Z);
                var centerScreenX = ZoneProjection.AxisCenterX(frame2, zoneWidth);
                zoneGhost.SetStaticView(zoneScale, floor, centerScreenX);
            }

            // подсказка «игрока не видно»: тело игрока отсутствует дольше секунды (S8, T107f2);
            // LostSinceSec — время трека первого пустого тика с начала попытки: время пустоты
            // места EmptySinceSec переживает «Сначала», по нему подсказка запаздывала
            setZoneLost(index, run.LostSinceSec != null && (t - run.LostSinceSec.Value) > duoLostHintSec);

            var score = run.LastScore;
            setZoneScore(index, run.Name, score != null, score?.Running01 ?? 0);
        }
    }
}
