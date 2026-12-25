// Features/SecondViewController.cs — второй вид эталона и число ракурсов (T111f8sl1): ведение
// носителя второго вида на тиках, подпись окна второго вида, источник второго вида (файл второй
// камеры или призрак), показ и скрытие панели при смене числа ракурсов. Вынесено из
// ViewsFeature.cs слово в слово (UpdateSecondView, UpdateSecondViewLabel, ApplySecondViewSource,
// SetViewCount); состояние viewCount и secondViewCamera живёт здесь, окно и карточка читают
// его через прежние свойства ViewsFeature.
using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>Второй вид эталона (S131, S132, S136) и число ракурсов (S130): носитель второго
    /// вида следует за основным, файла нет — призрак под углом второй камеры, один ракурс —
    /// панель скрыта и носитель закрыт.</summary>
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
        private MediaElement media => host.Media;
        private MediaElement media2 => host.Media2;
        private GhostCanvas secondGhost => host.SecondGhost;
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

        // --- Перенесённые члены области (ViewsFeature.cs → сюда, слово в слово, T111f8sl1) ---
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
        internal void UpdateSecondView()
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
        internal void ApplySecondViewSource()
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
        internal void SetViewCount(int count)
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
    }
}
