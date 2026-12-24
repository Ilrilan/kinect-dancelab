using System;
using System.Collections.Generic;
using Microsoft.Kinect;
using Microsoft.Kinect.Face;

namespace DanceLab.Capture.Kinect
{
    /// <summary>
    /// Определение лица Kinect Face API (T111f8sc3, вынесено из KinectPoseSource): лицо находится,
    /// только когда обращено к сенсору, поэтому это признак «лицом» (S6 просмотрщика). Результат
    /// попадает в Scene.Other каждого кадра: faceTracked, faceYawDeg, facePitchDeg, faceLookingAway,
    /// faceEngaged, faceBodyId (S132: номер тела, к которому привязано лицо, — рядом с углами).
    /// </summary>
    internal sealed class KinectFaceTracker
    {
        private FaceFrameSource? faceSource;
        private FaceFrameReader? faceReader;
        private readonly object faceSync = new object();
        private bool faceTracked;
        private double faceYawDeg;
        private double facePitchDeg;
        private string faceLookingAway = string.Empty;
        private string faceEngaged = string.Empty;
        private long faceAtTicks;

        /// <summary>Источник лица открыт (кадры лица приходят).</summary>
        internal bool HasSource => faceSource != null;

        /// <summary>Открыть источник и читателя лица. Вызывается из KinectPoseSource.Start при EnableFace.</summary>
        internal void Open(KinectSensor sensor)
        {
            faceSource = new FaceFrameSource(
                sensor,
                0,
                FaceFrameFeatures.BoundingBoxInColorSpace | FaceFrameFeatures.RotationOrientation | FaceFrameFeatures.FaceEngagement | FaceFrameFeatures.LookingAway);
            faceReader = faceSource.OpenReader();
            faceReader.FrameArrived += OnFaceFrame;
        }

        internal void Close()
        {
            if (faceReader != null)
            {
                faceReader.FrameArrived -= OnFaceFrame;
                faceReader.Dispose();
                faceReader = null;
            }

            if (faceSource != null)
            {
                faceSource.Dispose();
                faceSource = null;
            }
        }

        /// <summary>
        /// Перепривязка лица к телу кадра (S132): FaceBodyId задан — лицо ведёт тело кадра с этим номером
        /// при любом числе людей; не задан — прежнее правило, первое отслеживаемое тело кадра (firstTracked).
        /// Перепривязка — только когда номер у FaceFrameSource другой.
        /// </summary>
        internal void BindIfNeeded(int? faceBodyId, int userId, bool firstTracked, ulong trackingId)
        {
            if (faceSource != null && FaceBindsToBody(faceBodyId, userId, firstTracked)
                    && (!faceSource.IsTrackingIdValid || faceSource.TrackingId != trackingId))
            {
                faceSource.TrackingId = trackingId;
            }
        }

        /// <summary>Записать состояние лица в словарь Other кадра сцены; свежий результат — не старше полусекунды.</summary>
        internal void ApplyTo(Dictionary<string, object> other, int userCount)
        {
            lock (faceSync)
            {
                var fresh = userCount > 0 && faceTracked && (DateTime.UtcNow.Ticks - faceAtTicks) < TimeSpan.TicksPerSecond / 2;
                other["faceTracked"] = fresh;
                other["faceLookingAway"] = faceLookingAway;
                other["faceEngaged"] = faceEngaged;
                if (fresh)
                {
                    other["faceYawDeg"] = faceYawDeg;
                    other["facePitchDeg"] = facePitchDeg;
                    if (faceSource != null && faceSource.IsTrackingIdValid)
                    {
                        other["faceBodyId"] = unchecked((int)faceSource.TrackingId); // S132: чьё лицо — номер тела кадра, тем же способом записи, что углы
                    }
                }
            }
        }

        /// <summary>
        /// Выбор тела для лица Kinect (S132): FaceBodyId задан — лицо ведёт тело кадра с этим номером при любом
        /// числе людей; не задан — прежнее правило, первое отслеживаемое тело кадра (firstTracked). Чистая функция
        /// без сенсора — проверяется тестом FaceBindingTests через KinectPoseSource.FaceBindsToBody и тестом
        /// KinectFaceTrackerTests.
        /// </summary>
        internal static bool FaceBindsToBody(int? faceBodyId, int userId, bool firstTracked)
        {
            return faceBodyId.HasValue ? userId == faceBodyId.Value : firstTracked;
        }

        private void OnFaceFrame(object? sender, FaceFrameArrivedEventArgs e)
        {
            using (var frame = e.FrameReference.AcquireFrame())
            {
                if (frame == null)
                {
                    return;
                }

                var r = frame.FaceFrameResult;
                lock (faceSync)
                {
                    faceAtTicks = DateTime.UtcNow.Ticks;
                    if (r == null)
                    {
                        faceTracked = false;
                        faceLookingAway = string.Empty;
                        faceEngaged = string.Empty;
                        return;
                    }

                    // Face API отдаёт результат и когда лица нет (человек спиной): тогда кватернион пустой (yaw и pitch ровно 0, измерено 2026-11-17).
                    // Лицо считается найденным только при ненулевом повороте.
                    var q = r.FaceRotationQuaternion;
                    faceTracked = Math.Abs(q.X) + Math.Abs(q.Y) + Math.Abs(q.Z) > 1e-6;
                    QuaternionToPitchYaw(q, out facePitchDeg, out faceYawDeg);
                    faceLookingAway = r.FaceProperties.ContainsKey(FaceProperty.LookingAway) ? r.FaceProperties[FaceProperty.LookingAway].ToString() : string.Empty;
                    faceEngaged = r.FaceProperties.ContainsKey(FaceProperty.Engaged) ? r.FaceProperties[FaceProperty.Engaged].ToString() : string.Empty;
                }
            }
        }

        /// <summary>Поворот головы из кватерниона Kinect Face: yaw 0 означает взгляд на сенсор.</summary>
        private static void QuaternionToPitchYaw(Microsoft.Kinect.Vector4 q, out double pitchDeg, out double yawDeg)
        {
            QuaternionToPitchYaw(q.X, q.Y, q.Z, q.W, out pitchDeg, out yawDeg);
        }

        /// <summary>Та же математика по компонентам кватерниона — Kinect-типов нет, проверяется тестом без сенсора.</summary>
        internal static void QuaternionToPitchYaw(double x, double y, double z, double w, out double pitchDeg, out double yawDeg)
        {
            pitchDeg = Math.Atan2(2 * ((y * z) + (w * x)), (w * w) - (x * x) - (y * y) + (z * z)) * 180.0 / Math.PI;
            yawDeg = Math.Asin(Math.Max(-1, Math.Min(1, 2 * ((w * y) - (x * z))))) * 180.0 / Math.PI;
        }
    }
}
