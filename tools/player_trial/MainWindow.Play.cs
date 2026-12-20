// MainWindow.Play.cs — ход танца: видео и живой ход, HUD, пауза и продолжить, попытка, отсчёт, итоги.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>
        /// Один тик следящего кадра с результатом (S21, T12 → T22 → S34): авто-зум и панорама видео
        /// по bbox танцора из cams.json текущей камеры. Математика (формулы zAuto/Tx/Ty, клампы,
        /// сглаживание 0.2, окно ±0.7 с, fallback 1.6) — в DanceLab.View.FrameFollower; окно только
        /// проверяет готовность видео, кормит числами и применяет итог к трансформам. Возвращает
        /// итоговый зум, панораму и рамку танцора (тур S34 пишет их в tour.tsv); видео не готово —
        /// зум слайдера, нули и невалидная рамка.
        /// </summary>
        private (double Zoom, double PanX, double PanY, ScreenBox Box) StepVideoFrame(double t)
        {
            var sliderZoom = Math.Max(1.0, Math.Min(3.0, Math.Round(zoomSlider.Value, 1)));
            var winH = videoPanel.ActualHeight;
            if (!videoOk || !mediaOk || media.NaturalVideoWidth <= 0 ||
                    media.ActualWidth < 10 || media.ActualHeight < 10 || winH < 10)
            {
                follower.Reset(sliderZoom);
                videoPan.X = 0;
                videoPan.Y = 0;
                ghost.SetFrame(false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, ghost.ActualWidth, ghost.ActualHeight, sliderZoom);
                return (sliderZoom, 0, 0, default(ScreenBox));
            }

            var frame = follower.Update(t, currentCamera,
                media.ActualWidth, winH,
                media.NaturalVideoWidth, media.NaturalVideoHeight, sliderZoom);
            videoZoom.ScaleX = frame.Zoom;
            videoZoom.ScaleY = frame.Zoom;
            videoPan.X = frame.PanX;
            videoPan.Y = frame.PanY;

            // кадр сцены (S26, S44, S45): рамка танцора (верх, низ, бока), линия обуви (S32), экранная
            // X корня танцора текущего кадра (S45; ближайшего кадра нет — центр рамки) и рамка текущего
            // кадра (cur*, S47) пересчитываются из пикселей панели видео в систему панели сцены,
            // дальше сцену ведёт SceneFollower целиком
            var vw = media.ActualWidth;
            var vh = winH;
            var gw = ghost.ActualWidth;
            var gh = ghost.ActualHeight;
            var kx = vw > 0 ? gw / vw : 1.0;
            var ky = vh > 0 ? gh / vh : 1.0;
            var rootX = double.IsNaN(frame.Box.RootX) ? frame.Box.CenterX * kx : frame.Box.RootX * kx;
            ghost.SetFrame(frame.Box.IsValid, frame.Box.Top * ky, frame.Box.Bottom * ky,
                    frame.Box.Left * kx, frame.Box.Right * kx, frame.Box.FeetY * ky, rootX,
                    frame.Box.CurTop * ky, frame.Box.CurBottom * ky, frame.Box.CurFeetY * ky,
                    frame.Box.CurLeft * kx, frame.Box.CurRight * kx, gw, gh, sliderZoom);
            return frame;
        }


        /// <summary>Обёртка тика (поведение не изменилось): шаг следящего кадра без использования результата.</summary>
        private void UpdateVideoFrame(double t) => _ = StepVideoFrame(t);


        /// <summary>Живой пользователь: ближайший к сенсору (минимум |z| корня), калибровка, канонизация, скоринг,
        /// краска костей с гейтом покрытия, мгновенный процент позы для паузы (S22). Сам код одного
        /// игрока — StepUserBody (T107d), общий с попыткой вдвоём; при игре вдвоём тик уходит в
        /// UpdateLiveDuo.</summary>
        private void UpdateLive(double t)
        {
            if (DuoAttemptOn())
            {
                UpdateLiveDuo(t); // ход попытки вдвоём (trial-duel, T107d)
                return;
            }

            var s = session;
            if (opts.NoSensor || s == null)
            {
                ResetUserDisplay();
                return;
            }

            if (track == null || scorer == null) { ResetUserDisplay(); return; } // ступень PreGame: записи нет (S66, T70)

            var frame = s.Latest;
            if (frame == null || frame.Users.Count == 0)
            {
                ResetUserDisplay();
                return;
            }

            var userId = playerPicker.PlayerId; // игрок — выход пикера (S131, T131b1), не «ближайший к сенсору»
            if (userId == null || !s.TryGetUser(userId.Value, out var pose, out var lengths))
            {
                ResetUserDisplay();
                return;
            }

            // поза человека: калибровка, пол, канонизация, оценка, покрытие, сравнение — код одного
            // игрока (T107d); соло подаёт личное состояние окна soloBody и ногу профиля; в показе
            // (S106, T109o2) оценка не ведётся — кадр нужен только позе остановки
            var comparison = StepUserBody(soloBody, t, pose, lengths, null, frame.DeviceTimeUs, ProfileLegM(),
                out var userFrame, score: !previewMode);
            if (previewMode)
            {
                ghost.SetUser(null, null); // призрак игрока в показе отключён (S106)
                return;
            }

            if (comparison == null || userFrame == null)
            {
                ResetUserDisplay();
                return;
            }

            // гейт подсветки (T14/P0.4, хвост E12): валидных костей меньше MinCoverageBones — кадр
            // без краски, призрак пользователя остаётся нейтральным
            var covered = CoverageOk(comparison);
            ghost.SetUser(userFrame, covered ? comparison.BoneDeviationRad : null);

            // мгновенный процент позы (S22): та же кривая мёртвой зоны/насыщения, что у скорера,
            // но по текущему кадру без окна истории; живёт только для отображения в HUD паузы
            livePose01 = PoseScore01(comparison.MeanDeviationRad);
            livePoseValid = covered;

            if (comparison.Coverage > 0)
            {
                lastUserSeen = DateTime.UtcNow;
            }
        }


        /// <summary>
        /// Код одного игрока (specs/player/trial-duel.md, раздел 4 «Ход попытки», T107d): калибровка
        /// длин костей, пол, канонизация, оценка, накопление покрытия и сравнение для краски. Личное
        /// для человека — в body (калибровка, буферы, разворот взгляда, счётчик, последняя оценка,
        /// накопители, «попытка в ходу»), общее на кадр — на окне (пол floorYm и его калибровка).
        /// На вход: поза человека и его длины костей, а для демонстрации без сенсора — готовый
        /// канонический кадр readyFrame вместо них; длина ноги из профиля игрока и время трека.
        /// Оценка обновляется на новый момент времени трека и не на паузе, как у одиночной игры.
        /// Возвращает сравнение последнего кадра для краски и канонический кадр для призрака;
        /// null — кадра не было.
        /// </summary>
        private TrialComparison? StepUserBody(UserBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score = true)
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
                if (pose == null || lengths == null || track == null)
                {
                    return null;
                }

                CollectCalibration(body, lengths, deviceTimeUs);
                CollectFloorSample(pose, deviceTimeUs); // пол общий на кадр: дедуп по времени кадра
                var legM = body.Calibrated && body.CalibLegM > 0 ? body.CalibLegM : profileLegM; // без своей калибровки — нога профиля (S61, T72b)
                userFrame = Canonicalizer.ToCanonical(pose, body.Bones, legM, floorYm, body.Heading);
            }

            body.LastFrame = userFrame; // кадр последнего тика — распознаванию позы остановки

            // скоринг по часам видео, раз на новый момент времени (пауза не копит историю);
            // score false — показ (S106, T109o2): подсчёт отключён, попытка в ходу не поднимается
            if (score && body.Scorer != null && !paused && !(Math.Abs(t - body.LastScoredT) < 1e-9))
            {
                body.LastScore = body.Scorer.Update(t, userFrame);
                body.LastScoredT = t;
                body.AttemptOpen = true;                     // попытка в ходу (trial-history, раздел 2): первый оценённый кадр
                body.CoverageSum += body.LastScore.Coverage; // среднее покрытие за трек для финала (T20):
                body.CoverageCount++;                        // TrialScore.Coverage — покрытие последнего кадра
            }

            // краска костей: сравнение на применённом сдвиге скорера; на паузе сдвиг заморожен
            // (новый поиск не делается, S22) — эталон сэмплируется на застывший момент t - shift
            var shift = body.LastScore?.ShiftSec ?? 0;
            return TrialComparer.Compare(track!.Sample(t - shift), userFrame);
        }


        /// <summary>Пользователя нет: без призрака и без процента позы в HUD паузы; разворот
        /// направления взгляда сбрасывается — при новом появлении направление начинается заново;
        /// кадр игрока сбрасывается, чтобы поза остановки не держалась на застывшем кадре.</summary>
        private void ResetUserDisplay()
        {
            ghost.SetUser(null, null);
            soloBody.LastFrame = null;
            livePose01 = 0;
            livePoseValid = false;
            userHeading.Reset();
        }


        /// <summary>Смена трекера сбрасывает калибровку ноги и оценку пола (T19): длины костей и лодыжки
        /// переживают перезапуск сессии, но конвенции суставов и координат у трекеров разные. Авто-рестарт
        /// сессии триала этот сброс НЕ вызывает.</summary>
        private void ResetBodyCalibration()
        {
            calibrated = false;
            calibStart = null;
            lastCalibUs = -1;
            userBones = null;
            userLegM = 0;
            calArmLU.Clear(); calArmLL.Clear(); calArmRU.Clear(); calArmRL.Clear();
            calLegLU.Clear(); calLegLL.Clear(); calLegRU.Clear(); calLegRL.Clear();
            lock (floorYSync)
            {
                rawFloorY = null;
            }
            floorAnkleHeights.Clear();
            ankleReady = false;
            ankleFloorYm = 0;
            lastFloorSampleUs = -1;
            floorSource = FloorSource.Estimating;
            floorYm = 0;
            if (track != null)
            {
                ghostLen = GhostLengths.FromLeg(track.LegLengthM);
                ghost.SetLengths(ghostLen);
            }
        }


        /// <summary>Пока не откалибровано: копим длины костей реконструктора (раз на кадр); после CalibrationSeconds считаем медианы и фиксируем. Личное состояние человека — body (T107d).</summary>
        private void CollectCalibration(UserBody body, IReadOnlyDictionary<string, LimbLengths> lengths, long deviceTimeUs)
        {
            if (body.Calibrated || deviceTimeUs == body.LastCalibUs)
            {
                return;
            }

            body.LastCalibUs = deviceTimeUs;
            body.CalibStart ??= DateTime.UtcNow;
            if (lengths.TryGetValue("ArmLeft", out var al))
            {
                body.ArmLU.Add(al.Upper);
                body.ArmLL.Add(al.Lower);
            }

            if (lengths.TryGetValue("ArmRight", out var ar))
            {
                body.ArmRU.Add(ar.Upper);
                body.ArmRL.Add(ar.Lower);
            }

            if (lengths.TryGetValue("LegLeft", out var ll))
            {
                body.LegLU.Add(ll.Upper);
                body.LegLL.Add(ll.Lower);
            }

            if (lengths.TryGetValue("LegRight", out var lr))
            {
                body.LegRU.Add(lr.Upper);
                body.LegRL.Add(lr.Lower);
            }

            if (body.CalibStart.HasValue && (DateTime.UtcNow - body.CalibStart.Value).TotalSeconds < CalibrationSeconds)
            {
                return;
            }

            var uArm = Median(body.ArmLU, body.ArmRU);
            var lArm = Median(body.ArmLL, body.ArmRL);
            var thigh = Median(body.LegLU, body.LegRU);
            var shin = Median(body.LegLL, body.LegRL);
            if (thigh <= 0 || shin <= 0)
            {
                // вырожденное окно (ноги не выучились): собираем заново, остаёмся на длинах эталона
                body.CalibStart = DateTime.UtcNow;
                body.LastCalibUs = -1;
                body.ArmLU.Clear(); body.ArmLL.Clear(); body.ArmRU.Clear(); body.ArmRL.Clear();
                body.LegLU.Clear(); body.LegLL.Clear(); body.LegRU.Clear(); body.LegRL.Clear();
                return;
            }

            body.Calibrated = true;

            body.CalibLegM = thigh + shin;
            var dict = new Dictionary<string, LimbLengths>();
            if (uArm > 0 && lArm > 0)
            {
                dict["ArmLeft"] = new LimbLengths(uArm, lArm);
                dict["ArmRight"] = new LimbLengths(uArm, lArm);
            }

            dict["LegLeft"] = new LimbLengths(thigh, shin);
            dict["LegRight"] = new LimbLengths(thigh, shin);
            body.Bones = dict;
            if (ReferenceEquals(body, soloBody))
            {
                // соло: длины призрака следуют за калибровкой человека, как раньше; в игре вдвоём
                // центральный призрак эталона от калибровки игроков не зависит (зоны — T107e)
                ghostLen = GhostLengths.FromLeg(body.CalibLegM);
                ghostLen.UpperArm = uArm > 0 ? uArm : ghostLen.UpperArm;
                ghostLen.LowerArm = lArm > 0 ? lArm : ghostLen.LowerArm;
                ghost.SetLengths(ghostLen);
            }
        }


        /// <summary>Медиана объединения левой и правой конечности.</summary>
        private static double Median(List<double> a, List<double> b)
        {
            var all = new List<double>(a.Count + b.Count);
            all.AddRange(a);
            all.AddRange(b);
            if (all.Count == 0)
            {
                return 0;
            }

            all.Sort((x, y) => x.CompareTo(y));
            return all.Count % 2 == 1 ? all[all.Count / 2] : 0.5 * (all[(all.Count / 2) - 1] + all[all.Count / 2]);
        }


        private void UpdateHud(double t)
        {
            var inv = CultureInfo.InvariantCulture;
            var timeLine = "Время: " + TimeSpan.FromSeconds(t).ToString(@"mm\:ss", inv);
            var floorLine = FloorHudLine(inv); // S15: оценка пола или «оцениваю»
            if (opts.NoSensor || session == null)
            {
                // S30: пол здесь не оценивается — строки «пол: оцениваю» нет
                hud.Text = "без сенсора" + Environment.NewLine + timeLine;
                return;
            }

            var seen = lastUserSeen.HasValue && (DateTime.UtcNow - lastUserSeen.Value).TotalSeconds <= 1.0;
            var legLine = LegHudLine(inv, seen); // T18: статус калибровки ног, только при видимом пользователе
            var score = lastScore;
            if (!seen || score == null)
            {
                hud.Text = "не вижу" + Environment.NewLine + timeLine + Environment.NewLine + floorLine
                    + (legLine == null ? "" : Environment.NewLine + legLine);
                return;
            }

            if (paused)
            {
                // S22: пауза — режим подгонки позы. Бегущий процент заменён крупной строкой мгновенного
                // процента позы по текущему кадру (сдвиг заморожен с момента паузы); ниже гейта покрытия —
                // «поза: —». Остальные строки (итог, грубые, время, пол) остаются на замороженных значениях.
                var poseText = livePoseValid ? (livePose01 * 100).ToString("0", inv) + "%" : "—";
                hud.Inlines.Clear();
                hud.Inlines.Add(new Run("поза: " + poseText + Environment.NewLine) { FontSize = PoseLineFontSize });
                hud.Inlines.Add(new Run("Итог: " + (score.Total01 * 100).ToString("0", inv) + "%" + Environment.NewLine));
                hud.Inlines.Add(new Run("Грубые: " + score.Errors.ToString(inv) + Environment.NewLine));
                hud.Inlines.Add(new Run(timeLine + Environment.NewLine));
                hud.Inlines.Add(new Run(floorLine));
                if (legLine != null)
                {
                    hud.Inlines.Add(new Run(Environment.NewLine + legLine));
                }

                return;
            }

            hud.Text = "Бегущий: " + (score.Running01 * 100).ToString("0", inv) + "%   Итог: " + (score.Total01 * 100).ToString("0", inv) + "%" + Environment.NewLine
                + "Грубые: " + score.Errors.ToString(inv) + "   Покрытие: " + (score.Coverage * 100).ToString("0", inv) + "%" + Environment.NewLine
                + "Сдвиг: " + score.ShiftSec.ToString("0.00", inv) + " с   " + timeLine + Environment.NewLine
                + floorLine
                + (legLine == null ? "" : Environment.NewLine + legLine);
        }


        /// <summary>
        /// Игровой экран (S53, S54): время трека и оценка теми же числами, что HUD отладки; только в игровом оформлении.
        /// Длительность: NaturalDuration видео, без него последний кадр эталона. Оценка показывается, когда сенсор
        /// работает и скорер дал результат (без «не вижу», чтобы число не мигало).
        /// </summary>
        private void UpdateGameChrome(double t)
        {
            if (uiMode != UiMode.Game)
            {
                return;
            }

            double duration = 0;
            if (mediaOk && media.NaturalDuration.HasTimeSpan)
            {
                duration = media.NaturalDuration.TimeSpan.TotalSeconds;
            }
            else if (track != null && track.Frames.Count > 0)
            {
                duration = track.Frames[track.Frames.Count - 1].TSec;
            }

            game.SetTime(t, duration);
            var score = lastScore;
            game.SetScore(!opts.NoSensor && session != null && score != null,
                    score?.Running01 ?? 0, score?.Total01 ?? 0, score?.Errors ?? 0);
            game.SetPlaying(!paused);
            game.SetPaused(paused);
            game.SetSpeed(speedFactor);
            game.SetZoom(Math.Round(zoomSlider.Value, 1));
        }


        /// <summary>Статус калибровки длин ног в HUD (T18, аудит P1.7): сенсор жив и пользователь виден —
        /// пока !calibrated строка «нога: калибрую N с» (N = прошло из CalibrationSeconds по calibStart;
        /// перезапуск вырожденного окна сбрасывает calibStart — счёт снова с нуля), после —
        /// «нога: X.XX м, готово» (userLegM, фактически откалиброванная длина ноги).
        /// Без сенсора или без видимого пользователя строки нет.</summary>
        private string? LegHudLine(CultureInfo inv, bool seen)
        {
            if (opts.NoSensor || session == null || !seen)
            {
                return null;
            }

            if (!calibrated)
            {
                if (!calibStart.HasValue)
                {
                    return null;
                }

                var elapsed = (int)(DateTime.UtcNow - calibStart.Value).TotalSeconds;
                if (elapsed < 0)
                {
                    elapsed = 0;
                }

                if (elapsed > (int)CalibrationSeconds)
                {
                    elapsed = (int)CalibrationSeconds;
                }

                return "нога: калибрую " + elapsed.ToString(inv) + " с";
            }

            return "нога: " + userLegM.ToString("0.00", inv) + " м, готово";
        }


        /// <summary>Экраны ракурсов на паузе (S146, S148, T109le): окно отдаёт состояние
        /// ракурсов карточки (доступные положения, выбранное, число ракурсов, второй) и
        /// открывает экран положений — те же ряды, что на карточке записи. Зовут меню паузы
        /// («Ракурс») и кнопка ракурса «◉» нижней полосы. Экраны живут только на паузе
        /// (S103, T109le3): во время танца «◉» сначала ставит паузу с меню тем же путём,
        /// что клавиша паузы (без отката позы остановки), в ожидании начальной позы и во
        /// время отсчётов экран не открывается.</summary>
        private void OpenPauseCameraScreens()
        {
            if (uiMode != UiMode.Game || stage != Stage.Play)
            {
                return; // экраны ракурсов паузы существуют только в игре (S148)
            }

            if (startGate || countdownRemaining > 0)
            {
                return; // ожидание начальной позы (S104) и отсчёты: экраны только на паузе (S103, T109le3)
            }

            if (!paused)
            {
                TogglePlay(); // «◉» во время танца ставит паузу с меню, как клавиша паузы, без отката (S103, T109le3)
                if (!paused)
                {
                    return; // пауза не встала (носитель не открыт): экраны открываются только на паузе (S103, T109le3)
                }
            }

            game.SetPauseCameraScreens(CardViewCameras(), CameraNumber(currentCamera), viewCount, CameraNumber(secondViewCamera));
            game.OpenPauseCamera();
        }


        /// <summary>Обновить состояние экранов ракурсов паузы (T109le): подсветка, «Второй ›»,
        /// ряды после смены второго ракурса или числа ракурсов при открытом экране.</summary>
        private void RefreshPauseCameraScreens()
        {
            if (game.PauseCameraOpen || game.PauseViewsOpen)
            {
                game.SetPauseCameraScreens(CardViewCameras(), CameraNumber(currentCamera), viewCount, CameraNumber(secondViewCamera));
            }
        }


        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): возврат в меню паузы,
        /// если оно было открыто; зовут выбор положения, «нет» головой и уход из записи.</summary>
        private void ClosePauseCameraScreens()
        {
            game.ClosePauseCameraScreens();
        }


        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Продолжение идёт одним путём с «Продолжить» меню (S102): пауза,
        /// поставленная позой остановки, — откат на момент начала позы и отсчёт «Приготовиться»
        /// (ResumeFromPause); пауза без позы — с места, без отката и без отсчёта. На финале и
        /// на конце трека прежний путь TogglePlay: Space там рестартует с нуля (T20).</summary>
        private void PlayOrResume()
        {
            if (paused && !finalShown)
            {
                ResumeFromPause();
            }
            else
            {
                TogglePlay();
            }
        }


        /// <summary>Меню паузы (S103): открыть или закрыть. Открывается на любой паузе трека;
        /// отметка отката задаётся отдельно (только у паузы позой остановки, S102). При открытии
        /// строка подсказки получает свой текст паузы, без «и назад» (S148, T110y1b).</summary>
        private void SetPauseMenu(bool open)
        {
            pauseMenuOpen = open;
            if (open)
            {
                game.SetPauseMenuHint(preGame.MenuHintText); // свой текст паузы, без «и назад» (S148, T110y1b)
            }

            game.SetPauseMenu(open);
        }


        /// <summary>
        /// «Продолжить» в меню паузы (S102, S103): с отметкой отката — носитель ставится на момент
        /// начала позы (для видео media.Position; для музыки тем же путём, что перемотка, с
        /// закрытием окна защиты часов, specs/player/trial-sound.md, раздел 4), затем короткий
        /// отсчёт 3 секунды «Приготовиться» и продолжение; отметка снимается. Без отметки —
        /// продолжение с места паузы, как раньше.
        /// </summary>
        private void ResumeFromPause()
        {
            if (startGate)
            {
                return; // ожидание начальной позы (S104): «продолжить» не работает, трек ждёт позу
            }
            if (!paused || finalShown || countdownRemaining > 0)
            {
                return; // продолжение — только с паузы трека без отсчёта и без итога
            }

            if (!stopPoseRollback)
            {
                TogglePlay();
                return;
            }

            stopPoseRollback = false; // отметка снимается (S102)
            var target = Math.Max(0.0, stopPoseStartClock);
            if (mediaOk)
            {
                media.Position = TimeSpan.FromSeconds(target);
                if (viewCount == 2 && media2Ok)
                {
                    media2.Position = TimeSpan.FromSeconds(target); // откат действует на оба вида (S131, T109zb)
                }

                if (!videoOk)
                {
                    // пользовательская перемотка обязана закрывать окно защиты часов (trial-sound.md,
                    // раздел 4): иначе защита вернёт носитель с точки отката на линию от нуля
                    restartClockGuardUtc = DateTime.MinValue;
                }
            }

            RestartDiag("продолжить-откат", "clock=" + Pos() + "s");
            SetPauseMenu(false); // меню уходит, идёт отсчёт «Приготовиться»
            ClosePauseCameraScreens(); // экраны ракурсов паузы тоже (T109le)
            resumeCountdown = true;
            countdownRemaining = 3;
            countdownText.Text = countdownRemaining.ToString(CultureInfo.InvariantCulture);
            countdownText.Visibility = uiMode == UiMode.Game ? Visibility.Collapsed : Visibility.Visible; // в игре отсчёт рисует игровой слой
            game.ShowCountdown(countdownRemaining);
            game.ShowPrepare("Приготовиться");
            countdownTimer.Stop(); // повторное «Продолжить» во время отсчёта перезапускает отсчёт
            countdownTimer.Start();
        }


        private void TogglePlay(bool fromStopPose = false)
        {
            if (!mediaOk)
            {
                return;
            }

            if (startGate || previewMode)
            {
                return; // ожидание начальной позы (S104) и показ (S106): пуск и пауза не работают
            }

            if (paused && resumeCountdown)
            {
                return; // отсчёт «Приготовиться» не перебивается паузой-продолжением (S102): по его конце TogglePlay сам продолжит
            }

            if (paused)
            {
                stopPoseRollback = false; // продолжение без «Продолжить» с отката: отметку снимает любой пуск
                SetPauseMenu(false);
                ClosePauseCameraScreens(); // продолжение закрывает экраны ракурсов паузы (T109le)

                // конец файла музыки (S4, T98c): продолжение пускает часы трека с места конца файла;
                // сам носитель остаётся на конце — Play() с конца сразу даёт MediaEnded и сбросил бы часы.
                // Итоговый экран не трогаем: Space на итоге ведёт в ветку IsAtEnd (рестарт с нуля)
                if (musicEnded && !finalShown)
                {
                    musicTailClock.SetRate(speedFactor);
                    paused = false;
                    UpdatePlayButton();
                    return;
                }

                // после MediaEnded Play() продолжает с конца и сразу кончается: начинаем с нуля
                // (порог и сравнение с NaturalDuration — в MediaQuirks.IsAtEnd, T23)
                if (MediaQuirks.IsAtEnd(media.Position, media.NaturalDuration))
                {
                    RestartFromZero();
                    return;
                }

                media.Play();
                paused = false;
                if (viewCount == 2 && media2Ok)
                {
                    media2.Position = media.Position; // продолжение с места паузы для обоих видов (S131)
                    media2.Play();
                }

                if (speedSoundFile != null && speedSoundOpened)
                {
                    // продолжение действует на оба (T106b): второй сразу на время трека и играется
                    var expectedResume = ClockSeconds() / speedSoundStep;
                    speedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expectedResume));
                    RestartDiag("продолжение", "ожидаемая=" + expectedResume.ToString("0.000", CultureInfo.InvariantCulture));
                    speedMedia.Play();
                }
            }
            else
            {
                stopPoseRollback = fromStopPose; // отметка отката только у паузы позой остановки (S102)
                media.Pause();
                paused = true;
                if (viewCount == 2 && media2Ok)
                {
                    media2.Pause(); // пауза действует на оба вида (S131, T109zb)
                }

                if (speedSoundFile != null)
                {
                    speedMedia.Pause(); // пауза действует на оба (T106b)
                }

                if (musicEnded)
                {
                    musicTailClock.SetRate(0); // пауза останавливает и часы после конца файла (S4, T98c)
                }

                SetPauseMenu(true); // меню паузы открывается на любой паузе трека (S103)
                ClosePauseCameraScreens(); // постановка паузы закрывает экраны ракурсов, если были открыты (S103, T109le3: клавиша, кнопка и поза остановки при открытом экране)
            }

            UpdatePlayButton();
        }


        /// <summary>Текст кнопки плей/пауза всегда синхронен состоянию (кнопка и Space меняют одно и то же).</summary>
        private void UpdatePlayButton()
        {
            playButton.Content = paused ? "▶ Плей" : "⏸ Пауза";
            game.SetPlaying(!paused);
            game.SetPaused(paused);
        }


        /// <summary>
        /// Конец носителя (specs/player/trial-sound.md, раздел 3, T91): пауза и итоговый экран одним
        /// путём для конца видео (MediaEnded) и конца движения у музыки (тик окна). Пауза ставится
        /// явно: у музыки тик ловит конец движения раньше естественного конца файла; постановка на
        /// паузу законченного носителя (музыка короче движения, S4) ошибкой не является. У музыки,
        /// дошедшей до конца движения после конца файла, часы трека останавливаются вместе с носителем.
        /// </summary>
        private void FinishPlayback()
        {
            journal?.Reason("конец трека"); // пауза и итог не от ввода (T110ad2, контракт «Явные причины»)
            if (previewMode)
            {
                EndPreview(done: true, sec: ClockSeconds()); // конец носителя останавливает показ (S106, T109o2)
                return;
            }

            journal?.Note("event", "попытка окончена"); // конец попытки (T110ad2)
            if (mediaOk && !paused)
            {
                media.Pause();
            }

            if (viewCount == 2 && media2Ok)
            {
                media2.Pause(); // конец: носитель стоит — второй вид на паузе (S131, T109zb)
            }

            if (speedSoundFile != null)
            {
                speedMedia.Pause(); // конец: носитель стоит — второй на паузе (T106b)
            }

            if (musicEnded)
            {
                musicTailClock.SetRate(0); // итог: часы трека стоят, как у видео на паузе (S4, T98c)
            }

            paused = true;
            finalDurationSec = ClockSeconds(); // длительность трека на конец (T20)
            AppendAttemptsForAll(done: true, sec: finalDurationSec); // оконченная попытка в историю (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            ClosePauseCameraScreens(); // конец трека закрывает экраны ракурсов: итог не остаётся под ними (S103, T109le3)
            ShowFinalOverlay(); // с оценкой — итоги (T20), без оценки — карточка «Трек закончен» (S28)
            UpdatePlayButton();
        }


        /// <summary>Полный отсчёт попытки заново (S14, T109m5): число секунд из «Отсчёт», текст и
        /// кольцо с полного значения, таймер перезапускается — тики прежнего отсчёта не долетают.</summary>
        private void RestartAttemptCountdown()
        {
            var idx = countdownBox.SelectedIndex;
            countdownRemaining = idx == 0 ? 3 : idx == 1 ? 4 : 5;
            countdownText.Text = countdownRemaining.ToString(CultureInfo.InvariantCulture);
            countdownText.Visibility = uiMode == UiMode.Game ? Visibility.Collapsed : Visibility.Visible; // в игре отсчёт рисует игровой слой
            game.ShowCountdown(countdownRemaining);
            countdownTimer.Stop(); // старые тики прежнего отсчёта не долетают (T109m5)
            countdownTimer.Start();
        }


        /// <summary>Попытка (S14): пауза видео и обратный отсчёт 3-5 с поверх сцены; по нулю рестарт с нуля (скорер тоже сбрасывается).
        /// Кнопка «Старт» финального экрана (T20) идёт сюда же: оверлей прячится до отсчёта.</summary>
        private void StartAttempt()
        {
            journal?.Note("event", "попытка: " + (track != null ? opts.Seq : "без записи")
                + ", игроки " + AttemptPlayersText()); // начало попытки (T110ad2, контракт «Явные причины»)
            HideFinalOverlay(); // T20: новый заход — финального экрана быть не должно
            SetPauseMenu(false); // старт попытки закрывает меню паузы (S103)
            ClosePauseCameraScreens(); // и экраны ракурсов паузы (T109le)
            stopPoseRollback = false; // попытка начнётся с нуля: отметка отката не нужна (S102)
            resumeCountdown = false; // старт попытки перебивает отсчёт «Приготовиться», если шёл
            game.ShowPrepare(null);
            if (mediaOk && !paused)
            {
                media.Pause();
                paused = true;
                UpdatePlayButton();
            }

            if (viewCount == 2 && media2Ok)
            {
                media2.Pause(); // старт попытки: носитель на паузе — оба вида стоят (S131)
            }

            if (speedSoundFile != null)
            {
                speedMedia.Pause(); // старт попытки: носитель на паузе — и второй (T106b)
            }

            if (StartGateWanted())
            {
                // Начало через ожидание начальной позы (S104, T109n): носитель на нуле и стоит,
                // отсчёт попытки начнётся после того, как поза track.Sample(0) удержана;
                // без сенсора ожидания нет — обычный отсчёт, как раньше (S105)
                RestartFromZero(viaStartGate: true);
                return;
            }

            RestartAttemptCountdown(); // повторный клик во время отсчёта перезапускает отсчёт
        }


        private void CountdownTick()
        {
            countdownRemaining--;
            if (countdownRemaining > 0)
            {
                countdownText.Text = countdownRemaining.ToString(CultureInfo.InvariantCulture);
                game.ShowCountdown(countdownRemaining);
                return;
            }

            countdownTimer.Stop();
            journal?.Reason("часы: отсчёт"); // возобновление и рестарт по нулю отсчёта — не ввод (T110ad2, контракт «Явные причины»)
            countdownText.Visibility = Visibility.Collapsed;
            game.ShowCountdown(null);
            if (resumeCountdown)
            {
                resumeCountdown = false;
                game.ShowPrepare(null);
                TogglePlay(); // конец отсчёта «Приготовиться»: продолжение с места отката (S102)
                return;
            }

            RestartFromZero();
        }


        /// <summary>
        /// Финальный экран (T20, аудит P1.9): с оценкой — «Трек пройден», итоговый процент (Total01,
        /// крупно), грубые ошибки, среднее покрытие за трек (TrialScore.Coverage — последний кадр,
        /// поэтому среднее копится по оценённым кадрам) и длительность (ClockSeconds на момент
        /// MediaEnded). Без оценки (lastScore null: --no-sensor, сенсор не видел танцора) — карточка
        /// «Трек закончен» с подсказкой, что делать дальше (S28): в игре «Подключите сенсор, чтобы
        /// получить оценку» и пояснение про «Старт» и «К трекам» (specs/player/trial-labels.md,
        /// раздел 5), в отладке тексты прежние.
        /// </summary>
        private void ShowFinalOverlay()
        {
            if (DuoAttemptOn())
            {
                ShowFinalOverlayDuo(); // итог вдвоём: две колонки (trial-duel, T107d)
                return;
            }

            finalSoloStack.Visibility = Visibility.Visible; // вариант вдвоём не показывать (T107d)
            finalDuoGrid.Visibility = Visibility.Collapsed;
            var score = lastScore;
            var isGame = uiMode == UiMode.Game;
            if (score == null)
            {
                finalTitle.Text = "Трек закончен";
                if (isGame)
                {
                    finalTotal.Text = "Подключите сенсор, чтобы получить оценку";
                    finalTotal.FontSize = 32; // длинное пояснение: размер итога 88 не влезает в экран
                    finalStats.Text = "«Старт» запускает попытку с отсчётом, «К трекам» ведёт в библиотеку.";
                }
                else
                {
                    finalTotal.Text = "без оценки";
                    finalTotal.FontSize = 40;
                    finalStats.Text = "Сенсор не видел танцора, итог не накоплен." + Environment.NewLine
                        + "«Старт» или Space: попытка заново.";
                }
            }
            else
            {
                finalTitle.Text = "Трек пройден";
                finalTotal.FontSize = 72;
                var inv = CultureInfo.InvariantCulture;
                finalTotal.Text = (score.Total01 * 100).ToString("0", inv) + "%";
                var coverage = coverageCount > 0 ? coverageSum / coverageCount : score.Coverage;
                finalStats.Text = "Грубые ошибки: " + score.Errors.ToString(inv) + Environment.NewLine
                    + "Покрытие: " + (coverage * 100).ToString("0", inv) + "%" + Environment.NewLine
                    + "Длительность: " + TimeSpan.FromSeconds(finalDurationSec).ToString(@"mm\:ss", inv);
            }

            finalCard.Visibility = isGame ? Visibility.Collapsed : Visibility.Visible; // в игре карточку рисует игровой слой
            if (isGame && score == null)
            {
                game.ShowFinal(finalTitle.Text, finalTotal.Text, finalStats.Text, finalTotal.FontSize);
            }
            else
            {
                game.ShowFinal(finalTitle.Text, finalTotal.Text, finalStats.Text);
            }

            finalShown = true;
        }


        /// <summary>
        /// Итог игры вдвоём (trial-duel, раздел 4 «Итог», T107d): две колонки — в каждой имя
        /// игрока, «Трек пройден» (или «Трек закончен»), итог в процентах, грубые ошибки и
        /// покрытие (среднее по накопителям игрока); у игрока без оценки «Игрока не видели»;
        /// длительность общая. Отладочная карточка показывает те же две колонки. Шрифты и
        /// отступы — те же, что у карточки итога одиночной игры.
        /// </summary>
        private void ShowFinalOverlayDuo()
        {
            var inv = CultureInfo.InvariantCulture;
            var isGame = uiMode == UiMode.Game;
            var columns = new List<GameChrome.DuoFinalColumn>(2);
            for (var i = 0; i < 2; i++)
            {
                var run = duoPlayers[i];
                var score = run.LastScore;
                var column = new GameChrome.DuoFinalColumn { Name = run.Name };
                if (score == null)
                {
                    column.Title = "Трек закончен";
                    column.Big = "Игрока не видели";
                }
                else
                {
                    column.Title = "Трек пройден";
                    column.Big = (score.Total01 * 100).ToString("0", inv) + "%";
                    var coverage = run.CoverageCount > 0 ? run.CoverageSum / run.CoverageCount : score.Coverage;
                    column.Stats = "Грубые ошибки: " + score.Errors.ToString(inv) + Environment.NewLine
                        + "Покрытие: " + (coverage * 100).ToString("0", inv) + "%";
                }

                columns.Add(column);
                // отладочная карточка — те же две колонки
                finalDuoNames[i].Text = column.Name;
                finalDuoTitles[i].Text = column.Title;
                finalDuoBigs[i].Text = column.Big;
                finalDuoStats[i].Text = column.Stats;
            }

            var duration = "Длительность: " + TimeSpan.FromSeconds(finalDurationSec).ToString(@"mm\:ss", inv);
            finalDuoDuration.Text = duration;
            finalSoloStack.Visibility = Visibility.Collapsed;
            finalDuoGrid.Visibility = Visibility.Visible;
            finalCard.Visibility = isGame ? Visibility.Collapsed : Visibility.Visible; // в игре карточку рисует игровой слой
            game.ShowFinalDuo(columns, duration);
            finalShown = true;
        }


        /// <summary>«Старт» итоговой карточки (S151, T110y4): повторить попытку — то же, что
        /// кнопка «Старт» полосы итогов; голосом «старт» зовёт его же. Прежний путь T20.</summary>
        private void FinalRetry()
        {
            StartAttempt();
        }


        /// <summary>«К трекам» итоговой карточки (S151, T110y4): тот же путь в библиотеку, что
        /// у «К трекам» финала (S66, T70); голосом «к трекам» зовёт его же.</summary>
        private void FinalToTracks()
        {
            HideFinalOverlay();
            BackToLibrary();
        }


        /// <summary>Прятать финальный экран: повтор («Старт», R, Space на конце) и «К трекам»;
        /// смена ракурса оверлей сознательно не прячет (T20, решение ПМ).</summary>
        private void HideFinalOverlay()
        {
            finalCard.Visibility = Visibility.Collapsed;
            game.ShowFinal(null, null, null);
            finalShown = false;
        }


        /// <summary>«Сначала» (значок ⟳, клавиша R, кнопка меню паузы, голос «сначала») и путь пуска
        /// по концу отсчёта попытки. Через ожидание начальной позы (S104): вызовы пользователя идут
        /// с <paramref name="viaStartGate"/> = true — при сенсорной сессии трек остаётся стоять на
        /// нуле, идёт ожидание позы track.Sample(0), отсчёт попытки начнётся после него; без сенсора
        /// ожидания нет, поведение прежнее (S105). Внутренний вызов по концу отсчёта (CountdownTick)
        /// идёт без гейта: он и есть пуск после ожидания.</summary>
        private void RestartFromZero(bool viaStartGate = false)
        {
            if (previewMode)
            {
                return; // показ (S106, T109o2): «Сначала» в режиме показа не работает
            }

            // «Сначала» во время отсчёта (T109m5): перезапускает отсчёт попытки с полного значения —
            // трек стоит на нуле, тики прежнего отсчёта не долетают, по конце отсчёта пуск с нуля
            // ровно один; до правки устаревший тик звал RestartFromZero повторно посреди танца
            var duringCountdown = countdownTimer.IsEnabled;
            // Ожидание начальной позы (S104, T109n): носитель ставится на нуль и стоит, как в ветке
            // перезапущенного отсчёта, но вместо отсчёта — ожидание позы track.Sample(0)
            var gateHere = viaStartGate && StartGateWanted();
            var stoppedAtZero = duringCountdown || gateHere;
            if (opts.Regress != null)
            {
                // T106h: старт окна диагностики «Сначала» — состояние до каких-либо изменений
                restartDiagClock.Restart();
                restartDiagRun++;
                var dinv = CultureInfo.InvariantCulture;
                restartDiagLines.Add("диаг R#" + restartDiagRun.ToString(dinv) + " нажатие clock="
                    + ClockSeconds().ToString("0.000", dinv) + " mediaOk=" + mediaOk + " videoOk=" + videoOk
                    + " paused=" + paused + " musicEnded=" + musicEnded
                    + " speedOpened=" + speedSoundOpened + " speedStep=" + speedSoundStep.ToString("0.0", dinv)
                    + " mediaRatio=" + media.SpeedRatio.ToString("0.00", dinv));
            }

            AppendAttemptsForAll(done: false, sec: ClockSeconds()); // прерванная попытка до сброса оценки (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            HideFinalOverlay(); // T20: R, Space на конце, конец отсчёта попытки — финал прячет рестарт
            SetPauseMenu(false); // рестарт закрывает меню паузы (S103): паузы больше нет
            ClosePauseCameraScreens(); // и экраны ракурсов паузы (T109le)
            stopPoseRollback = false; // отметка отката живёт до «Продолжить»: рестарт её снимает
            resumeCountdown = false; // рестарт перебивает отсчёт «Приготовиться», если шёл
            game.ShowPrepare(null);
            ResetStopPoseTrackers(); // удержание позы начинается заново на новой попытке (S101)
            musicEnded = false; // рестарт с нуля снова играет музыку с начала (S4, T98c)
            ResetStartGateHold(); // удержание позы ожидания начинается заново (S104)
            startGate = gateHere; // рестарт и пуск по концу отсчёта гейт закрывают
            if (stoppedAtZero)
            {
                paused = true; // трек стоит на нуле до конца отсчёта (T109m5) или выхода из ожидания позы (T109n)
            }
            else
            {
                paused = false;
            }

            lastScore = null;
            lastScoredT = double.NaN;
            coverageSum = 0;
            coverageCount = 0;
            if (track != null)
            {
                scorer = new TrialScorer(track, trialParams);
            }

            userHeading.Reset(); // разворот взгляда живой позы (S39) начинается заново

            if (DuoAttemptOn())
            {
                // закрепление игроков по местам на попытке и их счётчики (trial-duel,
                // раздел 4 «Ход попытки», T107d); счётчики пары созданы выше по track
                StartDuoAttempt();
            }

            if (mediaOk)
            {
                if (stoppedAtZero)
                {
                    // Отсчёт перезапущен (T109m5) или началось ожидание позы (T109n): носитель
                    // на нуле и стоит, пуск одним вызовом сделает рестарт по концу отсчёта.
                    // Stop перед сбросом позиции — тот же квирк T23, что у рестарта после
                    // MediaEnded (отсчёт попытки может идти с конца)
                    media.Stop();
                    media.Position = TimeSpan.Zero;
                    if (viewCount == 2 && media2Ok)
                    {
                        media2.Stop(); // второй вид на нуле и стоит до конца отсчёта (T109zb, как media)
                        media2.Position = TimeSpan.Zero;
                    }

                    if (!videoOk)
                    {
                        // установка позиции закрывает окно защиты часов (trial-sound.md,
                        // раздел 4) — как пользовательская перемотка в ResumeFromPause
                        restartClockGuardUtc = DateTime.MinValue;
                    }
                }
                else if (videoOk)
                {
                    // Видео: Stop+Play (квирк T23: после MediaEnded рестарт требует Stop перед
                    // сбросом позиции). Переоткрытие у видео нестабильно (прогон media 06:00:
                    // носитель замирал на 0,021 с) и пере-вызывает MediaOpened, который снимает
                    // паузу гонкой с управлением; у видео Stop+Play стабилен месяцами регрессий
                    media.Stop();
                    media.Position = TimeSpan.Zero;
                    media.Play();
                    if (viewCount == 2 && media2Ok)
                    {
                        media2.Stop(); // «Сначала» действует на оба вида: тот же путь Stop+Play (S131, T109zb)
                        media2.Position = TimeSpan.Zero;
                        media2.Play();
                    }
                }
                else
                {
                    // Музыка: Stop+Play нестабилен сам по себе (прогоны T106b 05:44-05:57: носитель
                    // иногда оставался на нуле при «Сначала» с подготовленным звуком и на ступени) —
                    // надёжный путь тот же, что у сторожа музыки (T91): закрыть и открыть заново
                    var restartSource = media.Source;
                    media.Close();
                    RestartDiag("музыка-закрыта", string.Empty);
                    media.Source = restartSource;
                    media.Play();
                    // Защита часов трека (T106h): после переоткрытия на ступени не 1 носитель в
                    // первые доли секунды уводит позицию вперёд до ~ступени секунд (скорость
                    // звукового тракта — обратная ступени, пока не применится SpeedRatio).
                    // Окно защиты 2 с: позиция не должна опережать линию от нуля больше допуска.
                    restartClockGuardUtc = DateTime.UtcNow;
                    restartClockStartUtc = DateTime.MinValue;
                    restartClockFixes = 0;
                }

                if (speedSoundFile != null && speedSoundOpened)
                {
                    // «Сначала» действует на оба (T106b): второй тоже с нуля — тем же надёжным
                    // переоткрытием (Stop+Play у играющего элемента нестабилен, прогоны T106b)
                    speedMedia.Close();
                    RestartDiag("второй-закрыт", string.Empty);
                    speedSoundOpened = false;
                    speedSoundAppliedUtc = DateTime.UtcNow;
                    speedSoundPendingSource = speedSoundFile;
                }
            }
            else
            {
                if (currentMusicFile != null)
                {
                    // сторож останавливается: повторное открытие посреди попытки отбросило бы часы трека на ноль
                    mediaGeneration++;
                    SetStatus(uiMode == UiMode.Game
                        ? "Музыка не открылась. Попытка пойдёт без звука."
                        : "Музыка не открылась: " + currentMusicFile + ". Часы трека идут без музыки.");
                }

                fallbackClock.Restart();
            }

            if (gateHere)
            {
                // Отсчёт отменён: ожидание начальной позы (S104) — отсчёт попытки начнётся,
                // когда поза будет удержана (UpdateStartGateTick), тики прежнего не долетают
                countdownTimer.Stop();
                countdownRemaining = 0;
                countdownText.Visibility = Visibility.Collapsed;
                game.ShowCountdown(null);
            }
            else if (duringCountdown)
            {
                // Полный отсчёт попытки заново (T109m5): по его конце CountdownTick зовёт
                // RestartFromZero ещё раз — уже вне отсчёта, тот даёт единственный пуск с нуля
                RestartAttemptCountdown();
            }

            UpdatePlayButton();
        }
    }
}
