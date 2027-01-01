// Features/CaptureGestureTracker.cs — трекер жестов протокола записи (T111c): тела
// TrackCaptureGestures и снимка плоскости экрана перенесены слово в слово из MainWindow.Solver.cs,
// личные данные трекера — из MainWindow.Solver.cs и MainWindow.cs (T111f8sv1,
// specs/player/architecture.md, правило размеров файлов). Гейт opts.Regress == "capture"
// остался в окне: окно вызывает снимок только в регрессии записи. Секунда записи и поза кадра
// приходят через ICaptureGestureTrackerHost — окно реализует его явно в MainWindow.Solver.cs.

using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для трекера протокола записи (T111f8sv1). Реализует MainWindow
    /// явно в MainWindow.Solver.cs.</summary>
    internal interface ICaptureGestureTrackerHost
    {
        /// <summary>Секунда записи текущего кадра (T111c): часы воспроизведения.</summary>
        double ReplaySec();

        /// <summary>Поза для жестов (T111c): поза первого человека кадра — тот же путь, что у
        /// жестов окна; поток кадров записи поле человека не трогает.</summary>
        ReconstructedPose? NearestPoseForGestures(bool hold);
    }

    /// <summary>Трекер жестов протокола записи (T111c, поток кадров ReplayPoseSource): кивок и
    /// покачивание — строка на каждый кадр с событием, курсор — строка раз в 0,5 секунды записи,
    /// пока рука указывает; каждый кадр с указывающей рукой идёт в буфер (секунда, азимут,
    /// угол, x, y пикселей). WPF из этого потока не трогается: пиксели по снимку плоскости.</summary>
    internal sealed class CaptureGestureTracker
    {
        // --- личные данные трекера (T111f8sv1): переехали из MainWindow.Solver.cs и MainWindow.cs слово в слово ---
        internal readonly List<string> captureEvents = new List<string>(); // internal: окно-переходник Regression/CaptureRunRegression (T111f8sr) // строки «<сек> nod|shake|cursor …» из потока кадров
        private double captureCursorLastSec = -1.0; // секунда записи последней строки cursor: строка раз в 0,5 с записи
        private ScreenPlane? capturePlane; // снимок GestureScreenPlane с тика окна: фоновый поток WPF не трогает
        private double captureWidth;       // снимок shell.ActualWidth с тика окна
        private double captureHeight;      // снимок shell.ActualHeight с тика окна
        private readonly GestureTracker captureGestures = new GestureTracker();
        internal readonly object captureSync = new object(); // internal: окно-переходник Regression/CaptureRunRegression (T111f8sr): регрессия блокируется на том же объекте замка
        internal readonly List<CaptureCursorSample> captureCursorBuffer = new List<CaptureCursorSample>(); // internal: окно-переходник Regression/CaptureRegression (T111f8sv1)
        internal readonly List<CursorFrameSample> captureCursorFrames = new List<CursorFrameSample>(); // честные метрики курсора, T110h5; internal: окно-переходник (T111f8sv1)
        internal readonly List<double> captureNodSecs = new List<double>(); // internal: окно-переходник Regression/CaptureRegression (T111f8sv1)
        internal readonly List<double> captureShakeSecs = new List<double>(); // internal: окно-переходник Regression/CaptureRegression (T111f8sv1)
        internal long captureLastFrameTicks; // internal: окно-переходник Regression/CaptureRunRegression (T111f8sr) // Clock.UtcNow.Ticks последнего кадра записи: конец записи — 3 секунды тишины

        /// <summary>Часы трекера протокола (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Плоскость экрана и размер окна для расчёта курсора протокола (T111c):
        /// тик окна снимает значения на потоке окна, поток кадров читает снимок. Гейт регрессии
        /// записи делает окно (T111f8sv1): снимок зовётся только в --regress capture.</summary>
        internal void Snapshot(ScreenPlane? plane, double width, double height)
        {
            capturePlane = plane;
            captureWidth = width;
            captureHeight = height;
        }

        /// <summary>Кадр записи в трекер протокола (T111c, поток кадров ReplayPoseSource): хост
        /// подаётся окном на каждый кадр — this в инициализаторе поля окна запрещён.</summary>
        internal void Track(ICaptureGestureTrackerHost host)
        {
            var inv = CultureInfo.InvariantCulture;
            var sec = host.ReplaySec();
            captureLastFrameTicks = Clock.UtcNow.Ticks;
            var pose = host.NearestPoseForGestures(hold: false); // поток кадров записи, поле не трогает; поза первого человека кадра — тот же путь, что у жестов окна
            var frame = captureGestures.Update(sec, pose);
            string? nodLine = frame.Nod ? sec.ToString("0.00", inv) + " nod" : null;
            string? shakeLine = frame.Shake ? sec.ToString("0.00", inv) + " shake" : null;
            string? cursorLine = null;
            var sample = new CaptureCursorSample(sec, double.NaN, double.NaN, double.NaN, double.NaN);
            var hasSample = false;
            // T110h5: курсор честных метрик в долях окна (честными считаются только пары,
            // где обе точки внутри экрана); нет попадания луча в плоскость — NaN
            var uFrac = double.NaN;
            var vFrac = double.NaN;
            var plane = capturePlane;
            if (frame.Pointing.Hand != PointingHand.None && plane != null && captureWidth > 0 && captureHeight > 0)
            {
                // направление луча в градусах, как их считает трекер: азимут Atan2(vX, −vZ),
                // угол над горизонтом Atan2(vY, горизонтальная длина) по выданным плечу и запястью
                var v = frame.Pointing.Tip - frame.Pointing.Origin;
                var az = Math.Atan2(v.X, -v.Z) * 180.0 / Math.PI;
                var el = Math.Atan2(v.Y, Math.Sqrt((v.X * v.X) + (v.Z * v.Z))) * 180.0 / Math.PI;
                var ray = new AimRay(frame.Pointing.Origin, v.Normalized());
                var hit = GestureMath.ToScreen(ray, plane, captureWidth, captureHeight);
                if (hit != null)
                {
                    uFrac = hit.Value.X / captureWidth;
                    vFrac = hit.Value.Y / captureHeight;
                    sample = new CaptureCursorSample(sec, az, el, hit.Value.X, hit.Value.Y);
                    hasSample = true;
                    if (captureCursorLastSec < 0 || sec - captureCursorLastSec >= 0.5)
                    {
                        captureCursorLastSec = sec;
                        cursorLine = sec.ToString("0.00", inv) + " cursor "
                            + hit.Value.X.ToString("0.0", inv) + " " + hit.Value.Y.ToString("0.0", inv) + " "
                            + az.ToString("0.0", inv) + " " + el.ToString("0.0", inv);
                    }
                }
            }

            // T110h5: кадр честных метрик — каждый кадр протокола, включая кадры без руки и без
            // попадания луча: по ним метрики восстанавливают сбросы наведения (пара не честная)
            var frameSample = new CursorFrameSample(sec, frame.Pointing.Hand, frame.Pointing.Directed,
                frame.Pointing.Origin, frame.Pointing.Tip,
                frame.Pointing.RawOrigin, frame.Pointing.RawTip, uFrac, vFrac);

            lock (captureSync)
            {
                if (nodLine != null)
                {
                    captureEvents.Add(nodLine);
                    captureNodSecs.Add(sec);
                }

                if (shakeLine != null)
                {
                    captureEvents.Add(shakeLine);
                    captureShakeSecs.Add(sec);
                }

                if (cursorLine != null)
                {
                    captureEvents.Add(cursorLine);
                }

                if (hasSample)
                {
                    captureCursorBuffer.Add(sample);
                }

                captureCursorFrames.Add(frameSample); // честные метрики курсора (T110h5)
            }
        }
    }
}
