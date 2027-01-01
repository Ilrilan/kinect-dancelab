// Features/SecondViewController.cs — второй вид эталона и число ракурсов (T111f8sl1): ведение
// носителя второго вида на тиках, подпись окна второго вида, источник второго вида (файл второй
// камеры над второй сценой, без файла одна вторая сцена), показ и скрытие панели при смене числа
// ракурсов. Вынесено из ViewsFeature.cs (UpdateSecondView, UpdateSecondViewLabel,
// ApplySecondViewSource, SetViewCount); состояние viewCount и secondViewCamera живёт здесь, окно
// и карточка читают его через прежние свойства ViewsFeature.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Второй вид эталона (S131, S132, S136; вторая сцена S137, T109ze-a) и число
    /// ракурсов (S130): окно из двух частей — видео второй камеры над второй сценой (призрак
    /// эталона и человек); файла нет — одна вторая сцена; один ракурс — панель скрыта и
    /// носитель закрыт. Носитель второго вида следует за основным.</summary>
    internal sealed class SecondViewController
    {
        private readonly IViewsHost host;
        private readonly Func<IMediaActions> mediaFactory;      // лениво: носители зовут ракурсы в ответ (правило 9, T111f5b3-2)

        internal SecondViewController(IViewsHost host, Func<IMediaActions> media)
        {
            this.host = host;
            this.mediaFactory = media;
        }

        // --- Состояние ракурсов (правило 10, T111f8z): хранится здесь, прежде это были поля окна.
        // Начальные значения те же, что были у полей окна. ---
        private int viewCount = 1;
        private string secondViewCamera = "c03";

        /// <summary>Доступ окна к состоянию через фичу: запись при старте (appearance.json,
        /// --views, --camera2) и снимки состояний; карточка читает для рядов.</summary>
        internal int ViewCount { get => viewCount; set => viewCount = value; }
        internal string SecondViewCamera { get => secondViewCamera; set => secondViewCamera = value; }

        // --- Поверхность окна: общее состояние и члены вне области. Имена шимов — как поля окна,
        // чтобы перенесённые тела остались слово в слово (шаблон выноса фичи, п. 3). ---
        private void RestartDiag(string who, string extra) => host.RestartDiag(who, extra);
        private string? FindVideo(string? fileName) => mediaFactory().FindVideo(fileName);
        private void ApplyVideoLayout() => mediaFactory().ApplyVideoLayout();
        private string AngleButtonLabel(string cam) => CameraCodes.AngleButtonLabel(cam, uiMode);
        private static double YawRad(string cam) => CameraCodes.YawRad(cam);
        private Grid views => host.Views;
        private Grid duoViews => host.DuoViews;
        private Grid ghostPanel => host.GhostPanel;
        private Grid duoCenter => host.DuoCenter;
        private Grid secondViewPanel => host.SecondViewPanel;
        private TextBlock secondViewLabel => host.SecondViewLabel;
        private ICarrierView media => host.Media; // виды носителей окна (T112s-c6d)
        private ICarrierView media2 => host.Media2;
        private GhostCanvas secondGhost => host.SecondGhost;
        private IReadOnlyList<GhostCanvas> secondSceneCanvases => host.SecondSceneCanvases; // список холстов второй сцены, собран окном (T112a3)
        private bool videoOk => host.VideoOk;
        private bool mediaOk => host.MediaOk;
        private bool paused => host.Paused;
        private bool musicEnded => host.MusicEnded;
        private bool switchingCamera { get => host.SwitchingCamera; set => host.SwitchingCamera = value; }
        private string? currentVideoFile { get => host.CurrentVideoFile; set => host.CurrentVideoFile = value; }
        private string? currentVideoFile2 { get => host.CurrentVideoFile2; set => host.CurrentVideoFile2 = value; }
        private bool media2Ok { get => host.Media2Ok; set => host.Media2Ok = value; }
        private int secondViewCorrections { get => host.SecondViewCorrections; set => host.SecondViewCorrections = value; }
        private UiMode uiMode => host.UiMode;

        // --- Перенесённые члены области (ViewsFeature.cs → сюда, T111f8sl1); UpdateSecondView
        // ведёт окно по SecondViewLayout: размеры и ужатие считает функция (T109ze-a2) ---
        /// <summary>
        /// Ведение второго вида (specs/player/reference-views.md, раздел «Игра: второй вид»,
        /// S131, T109zb, T109ze-a): на каждом тике, когда панель видна.
        /// Размер окна считает SecondViewLayout: ширина —
        /// 32 процента ширины ghostPanel, высота части 16:9, частей две, когда media2 показан,
        /// иначе одна; окно не выше 90 процентов высоты ghostPanel, в парной игре не выше двух
        /// третей высоты duoCenter, иначе ширина пропорционально уменьшается (пересчитывается
        /// на каждом тике: в парной игре панель сцены переезжает в среднюю колонку). Нулевой
        /// выход функции — размеры не назначаются. Носитель второго вида следует
        /// за основным: Play, Pause
        /// и SpeedRatio ставятся вместе с media (TogglePlay, FinishPlayback, StartAttempt, смена
        /// скорости), позиция — здесь: расхождение больше 0,1 секунды ставит media2 на позицию
        /// media и растит счётчик secondViewCorrections. Часы трека остаются media.Position —
        /// второй вид никогда не источник времени (S131). При смене главного ракурса
        /// (switchingCamera) часы держатся на месте — media2 стоит, восстановление доводит
        /// MediaOpened главного носителя.
        /// </summary>
        internal void UpdateSecondView()
        {
            if (viewCount != ViewModes.Max || secondViewPanel.Visibility != Visibility.Visible
                || (views.Visibility != Visibility.Visible && duoViews.Visibility != Visibility.Visible))
            {
                return; // один ракурс: панель скрыта, носитель не ведётся (S136); режим сцены: панели сцены скрыты
            }

            var parts = media2.Visible ? 2 : 1; // части одна над другой (S131): показ носителя операцией вида (T112s-c6d)
            var duoHeight = secondViewPanel.Parent == duoCenter ? duoCenter.ActualHeight : 0.0; // 0 вне парной игры
            var layout = SecondViewLayout.Compute(ghostPanel.ActualWidth, ghostPanel.ActualHeight, parts, duoHeight);
            if (layout.Width > 0)
            {
                media2.Height = layout.PartHeight; // Auto-строки окна второго вида размеряет высота части
                secondGhost.Height = layout.PartHeight;
                secondViewPanel.Width = layout.Width;
                secondViewPanel.Height = layout.PartHeight * parts + SecondViewLayout.FrameBorderPx; // части плюс рамка (S131)
            }

            UpdateSecondViewLabel();
            if (!videoOk || currentVideoFile2 == null || !media2Ok)
            {
                return; // режим призрака (S133) или файл ещё открывается: вести нечего
            }

            if (!mediaOk || switchingCamera)
            {
                // главный носитель переоткрывается (смена ракурса, S134): его позиция держится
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

            // носитель играет: второй играет тоже (S131); у конца своего файла стоит
            if (!media2.HasDuration || !MediaQuirks.IsAtEnd(media2.Position, media2.Duration)) // прежнее: !IsAtEnd(..., NaturalDuration) = !HasTimeSpan || ... (дополнение ревью T112s-c6d: восстановлено отрицание, затем Play)
            {
                media2.Play();
            }
        }


        /// <summary>Подпись окна второго вида (словарь labels.md): «Ракурс N» — в игре число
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


        /// <summary>Правило показа второй сцены (призрак эталона и слои игроков, S137,
        /// T109ze-b2, T109ze-a7): угол второй камеры получают все холсты списка хоста,
        /// видимость — только призрак эталона; после смены показа второй сцены контроллер
        /// зовёт правило окна ShowSecondSceneLayers через свой хост, видимость слоёв игроков
        /// сам не пишет.</summary>
        private void ShowSecondScene(Visibility visibility, double? yawRad = null)
        {
            foreach (var canvas in secondSceneCanvases)
            {
                canvas.CameraYawRad = yawRad ?? canvas.CameraYawRad; // при одном ракурсе угол холста не трогаем
            }

            secondGhost.Visibility = visibility;
            host.ShowSecondSceneLayers(); // правило окна слоёв игроков второй сцены (S137, T109ze-a7)
        }


        /// <summary>
        /// Источник второго вида (S132, S133; две части S131, T109ze-a): при одном ракурсе ничего
        /// не грузит (S136); при двух — вторая сцена с призраком эталона и человеком показана
        /// всегда, а сверху ищется файл второй камеры тем же правилом, что основной — замена кода
        /// камеры в имени и поиск FindVideo. Файл есть — media2 открыт и показан над второй
        /// сценой; файла нет (или запись без видео) — media2 закрыт и свёрнут, осталась одна
        /// вторая сцена. Вызывается при загрузке записи и при смене числа ракурсов на 2; смену
        /// второго ракурса тем же методом ведёт меню ракурса (T109zc).
        /// </summary>
        internal void ApplySecondViewSource()
        {
            if (viewCount != ViewModes.Max)
            {
                // один ракурс (S136): второй вид скрыт, носитель второго вида не загружается
                currentVideoFile2 = null;
                media2Ok = false;
                media2.Visible = false; // носитель скрыт операцией вида (T112s-c6d)
                ShowSecondScene(Visibility.Collapsed); // вторая сцена и слои игроков
                // скрыты (S136, S137, T109ze-b2)
                return;
            }

            secondViewCorrections = 0;
            ShowSecondScene(Visibility.Visible, YawRad(secondViewCamera)); // вторая
            // сцена видна всегда: с видео над ней файл второй камеры (S131)
            string? file2 = null;
            if (videoOk && currentVideoFile != null)
            {
                var name = Path.GetFileName(currentVideoFile);
                if (CarrierFiles.CameraCode(name) != null)
                {
                    var name2 = CarrierFiles.WithCameraCode(name, secondViewCamera);
                    var candidate = Path.Combine(Path.GetDirectoryName(currentVideoFile)!, name2);
                    if (CarrierFiles.ViewFileExists(currentVideoFile, name2))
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
                // трека: без Play событие открытия не приходит вовсе, носитель не
                // открывается; MediaOpened сам ставит паузу, если трек стоит
                currentVideoFile2 = file2;
                media2Ok = false;
                media2.Pause();
                media2.Stop();
                media2.Close();
                media2.Open(new Uri(file2)); // открытие операцией вида (T112s-c6d)
                media2.Play();

                media2.Visible = true; // носитель показан операцией вида (T112s-c6d)
            }
            else
            {
                currentVideoFile2 = null;
                media2Ok = false;
                media2.Stop();
                media2.Close();
                media2.Open(null); // снятие источника операцией вида (T112s-c6d)
                media2.Visible = false;
            }
        }


        /// <summary>
        /// Число ракурсов эталона (S130, S136, T109zb): 2 показывает панель и подгружает источник
        /// второго вида, 1 прячет панель, останавливает и закрывает второй носитель. Сохранение
        /// выбора в хранилище делает меню ракурса (T109zc).
        /// </summary>
        internal void SetViewCount(int count)
        {
            var next = ViewModes.Clamp(count);
            if (next == viewCount)
            {
                ApplyVideoLayout(); // видимость панели согласована с числом ракурсов
                return;
            }

            viewCount = next;
            if (next == ViewModes.Min)
            {
                media2Ok = false;
                currentVideoFile2 = null;
                media2.Stop();
                media2.Close();
                media2.Open(null); // второй носитель закрыт: не загружается, пока вид один (S136); снятие источника операцией вида (T112s-c6d)
            }
            else
            {
                ApplySecondViewSource(); // вторая сцена всегда, сверху файл второй
                // камеры, если он есть (S131, S132, S133)
            }

            ApplyVideoLayout();
        }
    }
}
