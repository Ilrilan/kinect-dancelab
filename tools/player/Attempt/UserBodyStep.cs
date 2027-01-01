// Attempt/UserBodyStep.cs — код одного игрока как чистая статическая функция (T111f8u,
// specs/player/architecture.md, строка T111f8t–T111f8x): тело StepUserBody из
// Features/AttemptFeature.cs перенесено слово в слово, с заменой прямых обращений к
// окружению фичи на параметры: трек и пол читаются делегатами в те же два момента,
// что раньше (пол — после сбора образца, потому что сбор меняет оценку пола), сбор
// образца пола и применение калибровки соло приходят колбэками. Связь с окном
// (UpdateLive, ResetUserDisplay) и применение результата калибровки (призрак соло)
// остаются во фиче.
using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Код одного игрока как статическая функция (T111f8u): тело StepUserBody фичи
    /// попытки (Features/AttemptFeature.cs) без прямых обращений к её полям.</summary>
    internal static class UserBodyStep
    {
        /// <summary>
        /// Код одного игрока (specs/player/duel.md, раздел 4 «Ход попытки», T107d): калибровка
        /// длин костей, пол, канонизация, оценка, накопление покрытия и сравнение для краски. Личное
        /// для человека — в body (калибровка, буферы, разворот взгляда, счётчик, последняя оценка,
        /// накопители, «попытка в ходу»), общее на кадр — на окне (пол floorYm и его калибровка).
        /// На вход: поза человека и его длины костей, а для демонстрации без сенсора — готовый
        /// канонический кадр readyFrame вместо них; длина ноги из профиля игрока и время трека.
        /// Оценка обновляется на новый момент времени трека и не на паузе, как у одиночной игры.
        /// Возвращает сравнение последнего кадра для краски и канонический кадр для призрака;
        /// null — кадра не было. Окружение приходит параметрами, поэтому шаг проверяется без окна.
        /// </summary>
        internal static AttemptComparison? Step(Func<CanonicalTrack?> track, IAttemptBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, bool paused, bool score,
            Action<ReconstructedPose, long> collectFloorSample, Func<double> floorYm,
            Action<CalibrationResult>? soloCalibrated, out CanonicalFrame? userFrame, IClock? clock = null)
        {
            userFrame = null;
            body.LastFrame = null; // кадра в этом тике может не быть: поза остановки не держится на застывшем кадре
            if (readyFrame != null)
            {
                // демонстрация: готовый канонический кадр напрямую в код игрока, калибровка и пол не нужны
                userFrame = readyFrame;
            }
            else
            {
                if (pose == null || lengths == null || track() == null)
                {
                    return null;
                }

                var done = body.Calibration.Collect(lengths, deviceTimeUs, (clock ?? SystemClock.Instance).UtcNow);
                if (done != null && soloCalibrated != null)
                {
                    soloCalibrated(done.Value);
                }

                collectFloorSample(pose, deviceTimeUs); // пол общий на кадр: дедуп по времени кадра
                var legM = body.Calibration.Calibrated && body.Calibration.LegM > 0 ? body.Calibration.LegM : profileLegM; // без своей калибровки — нога профиля (S61, T72b)
                userFrame = Canonicalizer.ToCanonical(pose, body.Calibration.Bones, legM, floorYm(), body.Heading);
            }

            body.LastFrame = userFrame; // кадр последнего тика — распознаванию позы остановки

            // скоринг по часам видео, раз на новый момент времени (пауза не копит историю);
            // score false — показ (S106, T109o2): подсчёт отключён, попытка в ходу не поднимается
            if (score && body.Scorer != null && !paused && !(Math.Abs(t - body.LastScoredT) < 1e-9))
            {
                body.LastScore = body.Scorer.Update(t, userFrame);
                body.LastScoredT = t;
                body.AttemptOpen = true;                     // попытка в ходу (history, раздел 2): первый оценённый кадр
                body.CoverageSum += body.LastScore.Coverage; // среднее покрытие за трек для финала (T20):
                body.CoverageCount++;                        // AttemptScore.Coverage — покрытие последнего кадра
            }

            // краска костей: сравнение на применённом сдвиге скорера; на паузе сдвиг заморожен
            // (новый поиск не делается, S22) — эталон сэмплируется на застывший момент t - shift
            var shift = body.LastScore?.ShiftSec ?? 0;
            return AttemptComparer.Compare(track()!.Sample(t - shift), userFrame);
        }
    }
}
