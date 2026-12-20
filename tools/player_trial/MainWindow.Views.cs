// MainWindow.Views.cs — ракурсы: кольцо камер, второй ракурс, внешний вид.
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
        /// Ведение второго вида (specs/player/trial-reference-views.md, контракт «Проба: второй вид»,
        /// S131, T109zb): на каждом тике, когда панель видна. Размер окна — 45 процентов ширины
        /// ghostPanel, высота по 16:9 (пересчитывается на каждом тике: в парной игре панель сцены
        /// переезжает в среднюю колонку). Носитель второго вида следует за основным: Play, Pause
        /// и SpeedRatio ставятся вместе с media (TogglePlay, FinishPlayback, StartAttempt, смена
        /// скорости), позиция — здесь: расхождение больше 0,1 секунды ставит media2 на позицию
        /// media и растит счётчик secondViewCorrections. Часы трека остаются media.Position —
        /// второй вид никогда не источник времени (S131). При смене главного ракурса
        /// (switchingCamera) часы держатся на месте — media2 стоит, восстановление доводит
        /// MediaOpened главного носителя.
        /// </summary>
        private void UpdateSecondView()
        {
            if (viewCount != 2 || secondViewPanel.Visibility != Visibility.Visible
                || (views.Visibility != Visibility.Visible && duoViews.Visibility != Visibility.Visible))
            {
                return; // один ракурс: панель скрыта, носитель не ведётся (S136); режим сцены: панели сцены скрыты
            }

            var w = ghostPanel.ActualWidth * 0.45;
            if (secondViewPanel.Parent == duoCenter && duoCenter.ActualHeight > 0)
            {
                // в парной игре окно второго вида не выше трети высоты средней колонки (S131, T109zg)
                w = Math.Min(w, duoCenter.ActualHeight / 3.0 * 16.0 / 9.0);
            }

            if (!double.IsNaN(w) && !double.IsInfinity(w) && w > 0)
            {
                secondViewPanel.Width = w;
                secondViewPanel.Height = w * 9.0 / 16.0; // видео 16:9 (на глаз, вариант A3 спеки)
            }

            UpdateSecondViewLabel();
            if (!videoOk || currentVideoFile2 == null || !media2Ok)
            {
                return; // режим призрака (S133) или файл ещё открывается: вести нечего
            }

            if (!mediaOk || switchingCamera)
            {
                // главный носитель переоткрывается (смена ракурса, S19): его позиция держится
                // на месте, значит второй вид стоит — пуск и позицию доводит MediaOpened media
                if (!paused)
                {
                    media2.Pause();
                }

                return;
            }

            var drift = Math.Abs((media2.Position - media.Position).TotalSeconds);
            if (drift > 0.1)
            {
                var wasPos = media2.Position.TotalSeconds;
                media2.Position = media.Position;
                secondViewCorrections++;
                RestartDiag("второй-вид-поправка", "clock=" + media.Position.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture)
                    + " была=" + wasPos.ToString("0.000", CultureInfo.InvariantCulture)
                    + " расхождение=" + drift.ToString("0.000", CultureInfo.InvariantCulture));
            }

            if (paused || musicEnded)
            {
                media2.Pause(); // носитель стоит — второй стоит (та же схема, что у TrackSpeedSound)
                return;
            }

            // носитель играет: второй играет тоже; у конца своего файла стоит (S4)
            if (!MediaQuirks.IsAtEnd(media2.Position, media2.NaturalDuration))
            {
                media2.Play();
            }
        }


        /// <summary>Подпись окна второго вида (словарь trial-labels.md): «Ракурс N» — в игре число
        /// без ведущего нуля, в отладке код камеры; в отладке плюс расхождение видов в секундах.</summary>
        private void UpdateSecondViewLabel()
        {
            var text = "Ракурс " + AngleButtonLabel(secondViewCamera);
            if (uiMode != UiMode.Game && videoOk && currentVideoFile2 != null && media2Ok && mediaOk && !switchingCamera)
            {
                text += " · " + Math.Abs((media2.Position - media.Position).TotalSeconds).ToString("0.00", CultureInfo.InvariantCulture) + " с";
            }

            secondViewLabel.Text = text;
        }


        /// <summary>
        /// Источник второго вида (S132, S133, T109zb): при одном ракурсе ничего не грузит (S136);
        /// при записи с видео ищется файл второй камеры тем же правилом, что основной — замена кода
        /// камеры в имени и поиск FindVideo; файла нет — призрак эталона под углом второй камеры.
        /// При записи без видео — всегда призрак. Вызывается при загрузке записи и при смене числа
        /// ракурсов на 2; смену второго ракурса тем же методом ведёт меню ракурса (T109zc).
        /// </summary>
        private void ApplySecondViewSource()
        {
            if (viewCount != 2)
            {
                // один ракурс (S136): второй вид скрыт, носитель второго вида не загружается
                currentVideoFile2 = null;
                media2Ok = false;
                media2.Visibility = Visibility.Collapsed;
                secondGhost.Visibility = Visibility.Collapsed;
                return;
            }

            secondViewCorrections = 0;
            secondGhost.CameraYawRad = YawRad(secondViewCamera); // угол второй камеры у обеих форм вида
            string? file2 = null;
            if (videoOk && currentVideoFile != null)
            {
                var name = Path.GetFileName(currentVideoFile);
                var m = Regex.Match(name, "c\\d\\d");
                if (m.Success)
                {
                    var name2 = name.Remove(m.Index, m.Length).Insert(m.Index, secondViewCamera);
                    var candidate = Path.Combine(Path.GetDirectoryName(currentVideoFile)!, name2);
                    if (File.Exists(candidate))
                    {
                        file2 = candidate;
                    }
                    else
                    {
                        file2 = FindVideo(name2); // то же правило поиска, что у основного файла
                    }
                }
            }

            if (file2 != null)
            {
                // новый файл второй камеры: пауза перед Close — смена носителя на лету без паузы
                // не открывает файл (квирк MediaElement, находка T106b); MediaOpened ставит
                // позицию на время трека и возвращает пуск/паузу. Пуск обязателен и на паузе
                // трека (T109li): без Play событие открытия не приходит вовсе, носитель не
                // открывается; MediaOpened сам ставит паузу, если трек стоит
                currentVideoFile2 = file2;
                media2Ok = false;
                media2.Pause();
                media2.Stop();
                media2.Close();
                media2.Source = new Uri(file2);
                media2.Play();

                media2.Visibility = Visibility.Visible;
                secondGhost.Visibility = Visibility.Collapsed;
            }
            else
            {
                currentVideoFile2 = null;
                media2Ok = false;
                media2.Stop();
                media2.Close();
                media2.Source = null;
                media2.Visibility = Visibility.Collapsed;
                secondGhost.Visibility = Visibility.Visible;
            }
        }


        /// <summary>
        /// Число ракурсов эталона (S130, S136, T109zb): 2 показывает панель и подгружает источник
        /// второго вида, 1 прячет панель, останавливает и закрывает второй носитель. Сохранение
        /// выбора в хранилище делает меню ракурса (T109zc).
        /// </summary>
        private void SetViewCount(int count)
        {
            var next = count == 2 ? 2 : 1;
            if (next == viewCount)
            {
                ApplyVideoLayout(); // видимость панели согласована с числом ракурсов
                return;
            }

            viewCount = next;
            if (next == 1)
            {
                media2Ok = false;
                currentVideoFile2 = null;
                media2.Stop();
                media2.Close();
                media2.Source = null; // второй носитель закрыт: не загружается, пока вид один (S136)
            }
            else
            {
                ApplySecondViewSource(); // файл второй камеры или призрак текущей записи
            }

            ApplyVideoLayout();
        }


        /// <summary>Подпись ракурса на кнопке кольца (specs/player/trial-labels.md, раздел 3): в игре число без ведущего нуля («5»), как «Ракурс 5» на верхней полосе; в отладке код («c05»).</summary>
        private string AngleButtonLabel(string cam)
        {
            if (uiMode != UiMode.Game)
            {
                return cam;
            }

            return int.TryParse(cam.TrimStart('c'), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)
                ? number.ToString(CultureInfo.InvariantCulture)
                : cam;
        }


        /// <summary>Ракурсы (S13): кольцо кнопок c01..c09 вокруг «танцора», подпись кнопки — по оформлению.
        /// С видео — только камеры с существующим файлом; без видео (videoPath == null, T108b,
        /// specs/player/trial-catalog.md, раздел 13) — все девять положений, наличие файлов не проверяется.</summary>
        private void PopulateAngles(string? videoPath)
        {
            foreach (var b in ringButtons)
            {
                angleRing.Children.Remove(b);
            }

            ringButtons.Clear();

            if (videoPath == null)
            {
                // запись без видео: currentCamera задал вызывающий (LoadRecord: выбор игрока, --camera
                // или умолчание «актёр лицом в камеру» c01, T109b)
                currentCamera ??= "c01";
                game.SetCamera(currentCamera, uiMode == UiMode.Game);
                for (var i = 1; i <= 9; i++)
                {
                    AddRingButton("c" + i.ToString("00", CultureInfo.InvariantCulture));
                }

                ghost.CameraYawRad = YawRad(currentCamera);
                return;
            }

            var name = Path.GetFileName(videoPath);
            var dir = Path.GetDirectoryName(videoPath);
            var m = Regex.Match(name, "c\\d\\d");
            if (!m.Success || string.IsNullOrEmpty(dir))
            {
                return;
            }

            currentCamera = m.Value;
            game.SetCamera(currentCamera, uiMode == UiMode.Game);
            for (var i = 1; i <= 9; i++)
            {
                var cam = "c" + i.ToString("00", CultureInfo.InvariantCulture);
                var candidate = name.Remove(m.Index, m.Length).Insert(m.Index, cam);
                if (!File.Exists(Path.Combine(dir, candidate)))
                {
                    continue; // недоступная камера не рисуется вовсе
                }

                AddRingButton(cam);
            }

            ghost.CameraYawRad = YawRad(currentCamera);
            viewCamera = currentCamera; // выбор игрока следует за камерой открытого файла (раздел 13, T108b)
        }


        /// <summary>Кнопка ракурса на кольце: позиция = ракурс (S24), раскладка из CameraRing.Layout —
        /// вид сверху (T108e), c05 внизу (спина), кнопки не перекрываются, между соседними зазор.</summary>
        private void AddRingButton(string cam)
        {
            var (left, top) = CameraRing.Layout(int.Parse(cam.Substring(1), CultureInfo.InvariantCulture));
            var button = new Button
            {
                Content = AngleButtonLabel(cam),
                Width = CameraRing.ButtonW,
                Height = CameraRing.ButtonH,
                FontSize = 11,
                Padding = new Thickness(0),
                Tag = cam,
            };
            StyleRingButton(button, cam == currentCamera);
            Canvas.SetLeft(button, left);
            Canvas.SetTop(button, top);
            button.Click += (s, e) => SwitchAngle(cam);
            angleRing.Children.Add(button);
            ringButtons.Add(button);
        }


        /// <summary>Цвета кнопки камеры (S24): выбранная — RingActive с тёмной подписью, остальная — RingIdle со светлой.</summary>
        private static void StyleRingButton(Button button, bool selected)
        {
            button.Background = selected ? RingActive : RingIdle;
            button.Foreground = selected ? RingActiveText : Text;
        }


        /// <summary>Азимут камеры для 3D-сцены (S19): c05 = 0°, шаг 40° по номеру; знак согласован с видео на снимках E4.</summary>
        private static double YawRad(string cam)
        {
            var n = int.Parse(cam.Substring(1), CultureInfo.InvariantCulture);
            return CameraYawSign * ((n - 5) * CameraYawStepDeg) * Math.PI / 180.0;
        }


        /// <summary>
        /// Переключение ракурса (S13, S19): одна кнопка меняет видео и камеру 3D-сцены; позиция и состояние
        /// паузы сохраняются и восстанавливаются в MediaOpened, призраки идут по тем же часам без рывка.
        /// </summary>
        private void SwitchAngle(string cam)
        {
            if (string.IsNullOrEmpty(cam))
            {
                return;
            }

            if (!videoOk)
            {
                // запись без видео (T108b, specs/player/trial-catalog.md, раздел 13): меняются только
                // ракурс, подпись, подсветка кольца и азимут сцены; носитель (музыка файлом), часы,
                // скорость и попытка не трогаются
                if (cam == currentCamera)
                {
                    // замечание первого контура T108b: выбор текущего положения закрывает
                    // экраны ракурсов, как и выбор другого (S55, T109le)
                    ClosePauseCameraScreens();
                    return;
                }

                currentCamera = cam;
                viewCamera = cam;
                game.SetCamera(currentCamera, uiMode == UiMode.Game);
                ClosePauseCameraScreens(); // выбор ракурса закрывает экраны ракурсов (S55, T109le)
                ghost.CameraYawRad = YawRad(cam);
                foreach (var b in ringButtons)
                {
                    StyleRingButton(b, (string)b.Tag == cam);
                }

                return;
            }

            if (currentVideoFile == null)
            {
                return;
            }

            var name = Path.GetFileName(currentVideoFile);
            var m = Regex.Match(name, "c\\d\\d");
            if (!m.Success)
            {
                return;
            }

            if (m.Value == cam) // код открытого файла равен currentCamera (PopulateAngles)
            {
                // замечание первого контура T108b: выбор текущего положения закрывает экраны (S55, T109le)
                ClosePauseCameraScreens();
                return;
            }

            var dir = Path.GetDirectoryName(currentVideoFile);
            if (string.IsNullOrEmpty(dir))
            {
                return;
            }

            var newPath = Path.Combine(dir, name.Remove(m.Index, m.Length).Insert(m.Index, cam));
            if (!File.Exists(newPath))
            {
                return;
            }

            pendingRestore = mediaOk ? media.Position : TimeSpan.Zero;
            pendingResume = !paused;
            switchingCamera = true;
            restartClockGuardUtc = DateTime.MinValue; // смена ракурса после «Сначала» (T106h): её восстановление позиции — не скачок переоткрытия
            currentVideoFile = newPath;
            currentCamera = cam;
            viewCamera = cam; // выбор игрока следует за камерой открытого файла (раздел 13, T108b)
            game.SetCamera(currentCamera, uiMode == UiMode.Game);
            ClosePauseCameraScreens(); // выбор ракурса закрывает экраны ракурсов (S55, T109le)
            ghost.CameraYawRad = YawRad(cam); // сцена поворачивается вместе с видео
            foreach (var b in ringButtons)
            {
                StyleRingButton(b, (string)b.Tag == cam);
            }

            media.Source = new Uri(newPath);
            if (pendingResume)
            {
                media.Play();
            }

            SetStatus("Ракурс " + cam + ", позиция " + pendingRestore.Value.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture) + " с сохраняется...");
        }


        /// <summary>
        /// Доступные положения ракурса исполнения cardSeq для карточки записи (specs/player/trial-catalog.md,
        /// раздел 13, T108c): с видео — камеры с файлами, правило живёт в RecordEntry.VideoCameras
        /// (имя data/aist/video/10M/&lt;Seq с заменой cAll→c0N&gt;.mp4); записи нет или видео нет —
        /// все девять.
        /// </summary>
        private List<int> CardViewCameras()
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == cardSeq);
            var withVideo = entry?.VideoCameras();
            if (withVideo == null || withVideo.Count == 0)
            {
                var cameras = new List<int>();
                for (var i = 1; i <= 9; i++)
                {
                    cameras.Add(i);
                }

                return cameras;
            }

            return new List<int>(withVideo);
        }


        /// <summary>Номер положения из кода «c0N»; чужой код — умолчание 1 «актёр лицом в камеру»
        /// (T108c, T109b).</summary>
        private static int CameraNumber(string? camera)
        {
            return camera != null && camera.Length >= 2
                && int.TryParse(camera.Substring(1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)
                && n >= 1 && n <= 9 ? n : 1;
        }


        /// <summary>Подпись и положения «Ракурса» карточки (раздел 13, T108c; S145, S146, T109lc):
        /// выбранный игроком ракурс вне доступных положений — показывается и запоминается
        /// умолчание c01 «актёр лицом в камеру» (T109b); зовётся при открытии карточки, смене
        /// исполнения, выборе на экране «Ракурс», голосе и смене оформления.</summary>
        private void UpdateCardViewCamera()
        {
            var available = CardViewCameras();
            var number = CameraNumber(viewCamera);
            if (!available.Contains(number))
            {
                number = 1;
                viewCamera = "c01";
            }

            preGame.SetCameraPositions(available); // экран «Ракурс» показывает положения с файлом (S146)
            preGame.SetViewCamera("c" + number.ToString("00", CultureInfo.InvariantCulture), available.Count, uiMode == UiMode.Game);
            preGame.SetViewsState(viewCount, secondViewCamera); // состояние ракурсов из хранилища (S130, T109zc)
        }


        /// <summary>Выбор положения на экране «Ракурс» (S146, T109lc): запоминает ракурс попытки;
        /// ничего не грузит — выбор сработает при «Старте» через загрузку записи. Экран закрывает
        /// сама панель.</summary>
        private void PickCardView(int number)
        {
            viewCamera = "c" + number.ToString("00", CultureInfo.InvariantCulture);
            UpdateCardViewCamera();
        }


        /// <summary>Кнопки «Один ракурс»/«Два ракурса» экрана «Ракурсы эталона» и голос
        /// «два ракурса»/«один ракурс» (S130, S134, T109zc, T109zc2): число ракурсов ведёт панель
        /// и носитель второго вида (SetViewCount), выбор сохраняется в хранилище сразу и переживает
        /// перезапуск; карточке записи и экранам «Ракурс»/«Ракурсы эталона» состояние отдаёт
        /// SetViewsState внутри UpdateCardViewCamera.</summary>
        private void SetViewsCount(int count)
        {
            SetViewCount(count);
            SaveAppearance();
            UpdateCardViewCamera();
        }


        /// <summary>Положение в ряду второго ракурса (S132, S134, T109zc): второй ракурс запоминается,
        /// сохраняется сразу и источник второго вида подменяется тем же методом, что при загрузке
        /// записи; экран «Ракурс» остаётся открытым.</summary>
        private void PickSecondView(int number)
        {
            if (number < 1 || number > 9)
            {
                return;
            }

            secondViewCamera = "c" + number.ToString("00", CultureInfo.InvariantCulture);
            SaveAppearance();
            ApplySecondViewSource(); // файл второй камеры или призрак текущей записи
            UpdateCardViewCamera();
        }


        /// <summary>Сохранение настройки ракурсов (S130, T109zc): сразу в хранилище, переживает
        /// перезапуск. Неудача записи не мешает работе — сообщается в строке состояния отладки.</summary>
        private void SaveAppearance()
        {
            try
            {
                AppearanceStore.Save(appearancePath, new AppearanceSettings(viewCount, secondViewCamera));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                SetStatus(uiMode == UiMode.Game
                    ? "Настройку ракурсов сохранить не удалось."
                    : "Настройку ракурсов сохранить не удалось: " + appearancePath + " (" + e.Message + ")");
            }
        }


        /// <summary>Ракурс голосом (S93, specs/player/trial-voice-menu.md, T108c): на карточке записи
        /// запоминает выбор и обновляет подпись (положение недоступно — без действия), на паузе
        /// переключает сразу тем же путём, что кнопка кольца (меню при этом закрывается).</summary>
        private void VoiceViewAngle(int number, bool onPause)
        {
            if (number < 1 || number > 9)
            {
                return;
            }

            var cam = "c" + number.ToString("00", CultureInfo.InvariantCulture);
            if (onPause)
            {
                SwitchAngle(cam); // недоступное положение SwitchAngle молча пропускает
                return;
            }

            var available = CardViewCameras();
            if (!available.Contains(number))
            {
                return;
            }

            viewCamera = cam;
            preGame.SetViewCamera(cam, available.Count, uiMode == UiMode.Game);
        }


        /// <summary>
        /// Кадр (S21, S19, T12): слайдер — множитель поверх авто-зума; до обеих половин он доходит
        /// через тик — UpdateVideoFrame применяет его к видео и с тем же значением кормит сцену (S26).
        /// </summary>
        private void OnZoomChanged()
        {
            var v = Math.Round(zoomSlider.Value, 1);
            if (v < 1.0)
            {
                v = 1.0;
            }

            if (v > 3.0)
            {
                v = 3.0;
            }

            zoomValue.Text = "x" + v.ToString("0.0", CultureInfo.InvariantCulture) + " × авто";
            game.SetZoom(v);
            // видео-зум здесь не ставится: итог z = zAuto * слайдер применяется на тике
        }
    }
}
