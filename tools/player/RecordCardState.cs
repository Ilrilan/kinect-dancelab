// RecordCardState.cs — состояние карточки записи: запись, исполнения, скорость, ракурсы и
// строка состояния (T111f8pgc1, specs/player/architecture.md): вынесено из
// PreGameChrome.Card.cs слово в слово; класс оставил переходники с прежними именами и
// сигнатурами, чужие поля и операции окна тип получает поверхностью IPreGameCardHost,
// которую PreGameChrome реализует явно (образец ILoginRitualCount, T111f8lf1).

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для состояния карточки записи (T111f8pgc1): показанный экран,
    /// чужие поля показа (число ракурсов, ряд второго вида, кнопки «Ракурса» и «Скорости»,
    /// подсказка жестов) и операции перестройки, которые тип зовёт как прежде звал класс.
    /// PreGameChrome реализует её явно; сужается с шагами дробления.</summary>
    internal interface IPreGameCardHost
    {
        /// <summary>Показанный экран до игры (S145, S146): от него зависит перестройка и строка состояния.</summary>
        PreGameScreen CurrentScreen { get; }
        /// <summary>Число ракурсов эталона (S130, T109zc): 1 или 2; пишет SetViewsState, читают строка состояния и подсветка.</summary>
        int ShownViewCount { get; set; }
        /// <summary>Ряд второго ракурса открыт (S132, T109zc2): пишет SetViewsState, читает подсветка.</summary>
        bool SecondRowOpen { get; set; }
        /// <summary>Кнопки положений экрана «Ракурс»: подсветка выбранного (S146).</summary>
        Dictionary<int, Button> CameraButtons { get; }
        /// <summary>Кнопки ряда «Скорость» карточки: подсветка ступени (S92, T93).</summary>
        List<(Button Button, double Step)> RecordSpeedButtons { get; }
        /// <summary>Подсказка жестов под рамкой (T110y1b): строка состояния «Ракурса» пишется в неё.</summary>
        TextBlock StatusHint { get; }
        /// <summary>Индикатор страницы «Ракурса» («1 из 2»); одной страницы нет — пусто
        /// (ux-scene, замечание 8, T112z-e3-b).</summary>
        string CameraPageText { get; }
        /// <summary>Подсказка жестов с учётом включённых способов (S156) — строка подсказки
        /// экрана «Ракурс» по labels.md:244 (ux-scene, замечание 8, T112z-e3-b).</summary>
        string CameraHintText { get; }
        /// <summary>Перестройка карточки записи (S145, T110y2).</summary>
        void RebuildRecord();
        /// <summary>Перестройка экрана «Ракурс» (S146).</summary>
        void RebuildCamera();
        /// <summary>Перестройка экрана «Ракурсы эталона» (S146).</summary>
        void RebuildViews();
        /// <summary>Построение ряда положений экрана «Ракурс» (S146).</summary>
        void BuildCameraPositionRows();
        /// <summary>Карточка записи в поле содержания (S145, T110y2).</summary>
        void BuildRecordCard(RecordEntry entry, string title, string difficulty, string cameraText, string takeText);
        /// <summary>Хлебные крошки шапки (S145).</summary>
        void SetBreadcrumbs();
        /// <summary>Строка состояния рамки (T110y1b).</summary>
        void SetStatusLine(string text);
    }

    /// <summary>
    /// Состояние карточки записи (T111f8pgc1): запись, исполнения, скорость, доступные положения
    /// ракурса, выбранный ракурс и строка состояния; входы окна SetRecord…SetViewsState
    /// (specs/player/pre-game.md). Код перенесён из PreGameChrome.Card.cs без изменений.
    /// </summary>
    internal sealed class RecordCardState
    {
        private readonly IPreGameCardHost host;
        /// <summary>Запись из последнего SetRecord; нет — карточка пуста (S65, T69).</summary>
        private RecordEntry? currentRecord;
        /// <summary>Исполнения связки из последнего SetTakes (T95, раздел 7); пусто — ряда нет.</summary>
        private IReadOnlyList<RecordEntry> takes = new List<RecordEntry>();
        /// <summary>Текущее исполнение из последнего SetTakes: подсветка ряда (T95, раздел 7).</summary>
        private RecordEntry? takeCurrent;
        /// <summary>Скорость из последнего SetSpeed; вне ступеней — null, ни одна кнопка не подсвечена (S92, T93).</summary>
        private double? shownSpeed;
        /// <summary>Второй ракурс из последнего SetViewsState (S132, T109zc): код камеры «c01»..«c09».</summary>
        private string shownSecondCamera = "c03";
        /// <summary>Доступные положения ракурса из последнего SetCameraPositions (S146, T109lc):
        /// с видео только положения с файлом; без списка — все девять.</summary>
        private IReadOnlyList<int> cameraPositions = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        /// <summary>Текст строки состояния карточки записи или экрана «Ракурс» (S145, S146, T109lc):
        /// название, сложность по показателям, исполнение и ракурс; для проверок регрессии.</summary>
        private string recordStatusText = string.Empty;
        /// <summary>Положение ракурса из последнего SetViewCamera (раздел 13, T108c); применяет
        /// RebuildRecord, как shownSpeed у ряда «Скорость».</summary>
        private string shownViewCamera = "c01"; // умолчание «актёр лицом в камеру» (раздел 13, T109b)
        /// <summary>Число доступных положений из последнего SetViewCamera (T108c): меньше двух —
        /// обе кнопки выключены.</summary>
        private int shownViewAvailable = 9;
        /// <summary>Оформление из последнего SetViewCamera (T108c): игра — «Ракурс 5», отладка —
        /// «Ракурс c05».</summary>
        private bool shownViewGameForm;

        /// <summary>Шкала сложности строки состояния (T112s-b6-b): приходит при сборке параметром;
        /// без передачи — умолчание ядра DifficultyScale.Default.</summary>
        private readonly DifficultyScale difficultyScale;

        public RecordCardState(IPreGameCardHost host, DifficultyScale? difficultyScale = null)
        {
            this.host = host;
            this.difficultyScale = difficultyScale ?? DifficultyScale.Default;
        }

        /// <summary>Запись из последнего SetRecord (S65, T69): переходник класса и проверки.</summary>
        public RecordEntry? CurrentRecord => currentRecord;
        /// <summary>Исполнения связки из последнего SetTakes (T95, раздел 7): переходник класса.</summary>
        public IReadOnlyList<RecordEntry> Takes => takes;
        /// <summary>Текущее исполнение из последнего SetTakes (T95, раздел 7): переходник класса.</summary>
        public RecordEntry? TakeCurrent => takeCurrent;
        /// <summary>Скорость из последнего SetSpeed (S92, T93): переходник класса и проверки.</summary>
        public double? ShownSpeed => shownSpeed;
        /// <summary>Доступные положения ракурса из последнего SetCameraPositions (S146, T109lc): переходник класса и проверки.</summary>
        public IReadOnlyList<int> CameraPositions => cameraPositions;
        /// <summary>Ракурс из последнего SetViewCamera (раздел 13, T108c): переходник класса.</summary>
        public string ShownViewCamera => shownViewCamera;
        /// <summary>Число доступных положений из последнего SetViewCamera (T108c): проверки.</summary>
        public int ShownViewAvailable => shownViewAvailable;
        /// <summary>Второй ракурс из последнего SetViewsState (S132, T109zc): переходник класса.</summary>
        public string ShownSecondCamera => shownSecondCamera;
        /// <summary>Текст строки состояния (S145, S146, T109lc): часть «Ракурс» окна пишет пустую строку на прочих экранах.</summary>
        public string RecordStatusText
        {
            get => recordStatusText;
            set => recordStatusText = value;
        }

        /// <summary>Готовит карточку записи (S145, T109lc): два ряда целей строит RebuildRecord
        /// при показе, сведения читает строка состояния.</summary>
        public void SetRecord(RecordEntry entry)
        {
            currentRecord = entry;
            if (host.CurrentScreen == PreGameScreen.Record)
            {
                host.RebuildRecord(); // карточка уже показана (смена исполнения): ряды перестраиваются
            }

            host.SetBreadcrumbs();
        }
        /// <summary>Исполнения карточки записи (T95, раздел 7; S145, T109lc): запоминает исполнения
        /// связки и текущее; больше одного — кнопки «‹»/«›» ряда 2. Зовётся после SetRecord.</summary>
        public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current)
        {
            this.takes = takes;
            takeCurrent = current;
            if (host.CurrentScreen == PreGameScreen.Record)
            {
                host.RebuildRecord();
            }
        }
        /// <summary>Подсветка ступеней скорости карточки (S92, T93; S145, T109lc): окно зовёт при
        /// построении карточки и при любой смене скорости — кнопка ряда, голос, ползунок отладки.
        /// Карточки нет — только запоминает скорость для следующей сборки.</summary>
        public void SetSpeed(double speed)
        {
            shownSpeed = speed;
            if (host.CurrentScreen == PreGameScreen.Record)
            {
                RecordSpeedBand.Highlight(host.RecordSpeedButtons, shownSpeed);
            }
        }
        /// <summary>Доступные положения ракурса карточки (S146, T109lc): окно зовёт при открытии
        /// карточки и смене исполнения; с видео только положения с файлом. Экран «Ракурс»
        /// перестраивается, если показан.</summary>
        public void SetCameraPositions(IReadOnlyList<int> positions)
        {
            if (positions.Count > 0)
            {
                cameraPositions = positions;
            }
            else
            {
                var all = new List<int>();
                for (var i = 1; i <= 9; i++)
                {
                    all.Add(i);
                }

                cameraPositions = all; // список пуст: все девять положений доступны
            }

            if (host.CurrentScreen == PreGameScreen.Camera)
            {
                host.RebuildCamera();
            }
        }
        /// <summary>Ракурс карточки записи (раздел 13, T108c; S145, S146, T109lc): окно зовёт при
        /// открытии карточки, смене исполнения, выборе на экране «Ракурс», голосе и смене
        /// оформления; карточки нет — только запоминает значения для следующей сборки, как SetSpeed.</summary>
        public void SetViewCamera(string camera, int availableCount, bool gameForm)
        {
            shownViewCamera = camera;
            shownViewAvailable = availableCount;
            shownViewGameForm = gameForm;
            ApplyViewCamera();
        }
        /// <summary>Число ракурсов эталона и второй ракурс (S130, S134, T109zc2): окно зовёт при
        /// старте, выборе на экране «Ракурсы эталона», положении второго вида, голосе; помнит
        /// значения, один ракурс закрывает ряд второго вида, показанные экраны «Ракурс»
        /// и «Ракурсы эталона» перестраиваются.</summary>
        public void SetViewsState(int viewCount, string secondCamera)
        {
            var count = ViewModes.Clamp(viewCount);
            if (count == ViewModes.Min)
            {
                host.SecondRowOpen = false; // один ракурс: ряда второго вида нет
            }

            host.ShownViewCount = count;
            shownSecondCamera = secondCamera;
            if (host.CurrentScreen == PreGameScreen.Camera)
            {
                host.BuildCameraPositionRows();
                UpdateRecordStatusLine();
            }
            else if (host.CurrentScreen == PreGameScreen.Views)
            {
                host.RebuildViews(); // подсветка выбранного числа и «Второй ›» при двух ракурсах (S146)
            }
        }
        /// <summary>Подсветка экрана «Ракурс» и строка состояния карточки из запомненного (S146).
        /// В ряду второго ракурса подсвечивается положение второго вида (T109zc).</summary>
        private void ApplyViewCamera()
        {
            if (host.CurrentScreen == PreGameScreen.Camera)
            {
                var number = ViewCameraLabels.ViewCameraNumber(
                    host.ShownViewCount == ViewModes.Max && host.SecondRowOpen ? shownSecondCamera : shownViewCamera);
                foreach (var pair in host.CameraButtons)
                {
                    TargetButtons.MarkTargetSelected(pair.Value, pair.Key == number);
                }
            }

            if (host.CurrentScreen == PreGameScreen.Record || host.CurrentScreen == PreGameScreen.Camera)
            {
                UpdateRecordStatusLine();
            }
        }
        /// <summary>Строка состояния (S145, S146, T109lc): на карточке — название, сложность по
        /// показателям, выбранное исполнение (акцентом) и ракурс; на «Ракурсе» — число положений
        /// и выбранное; на прочих экранах пусто. Вызывается из класса и соседних частей окна.</summary>
        internal void UpdateRecordStatusLine()
        {
            if (host.CurrentScreen == PreGameScreen.Camera)
            {
                // строка подсказки экрана «Ракурс» (ux-scene, замечание 8, T112z-e3-b):
                // индикатор страницы «1 из 2» и стандартная подсказка жестов (labels.md:244);
                // слово про голос дописывает WithVoice по общему правилу (S84, T112z-e3-b-b) —
                // микрофон на «Ракурсе» слушает; выбранные положения подсвечены плитками
                // и названы на карточке записи
                var page = host.CameraPageText;
                recordStatusText = (page.Length > 0 ? page + " · " : string.Empty)
                    + GestureHints.WithVoice(host.CameraHintText, true);
                host.StatusHint.Text = recordStatusText;
                return;
            }

            if (host.CurrentScreen != PreGameScreen.Record || currentRecord == null)
            {
                recordStatusText = string.Empty;
                host.SetStatusLine(string.Empty); // пустая строка на экране рамки — подсказка жестов (T110y1b)
                return;
            }

            var entry = currentRecord;
            var title = RecordCardTexts.RecordTitle(entry);
            var difficulty = entry.Stats == null
                ? "Сложность —"
                : "Сложность " + entry.Stats.Difficulty(difficultyScale).ToString(System.Globalization.CultureInfo.InvariantCulture) + "/5";
            var cameraText = ViewCameraLabels.ViewLabelText(shownViewCamera, shownViewGameForm);
            var takeIndex = TakesOrder.IndexOf(takes, takeCurrent);
            var takeText = takeCurrent == null
                ? string.Empty
                : (takes.Count > 1
                    ? RecordCardTexts.TakeTitle(takeCurrent, Math.Max(0, takeIndex)) + " (" + (takeIndex + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                        + " из " + takes.Count.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")"
                    : RecordCardTexts.TakeTitle(takeCurrent, Math.Max(0, takeIndex)));

            recordStatusText = entry.GenreName + " · " + title + " · " + difficulty
                + (takeText.Length > 0 ? " · исполнение " + takeText : string.Empty) + " · " + cameraText;
            // строка состояния остаётся для подсказки жестов (S145, T110y2): сведения записи
            // уходят в карточку поля содержания
            host.StatusHint.Inlines.Clear();
            host.SetStatusLine(string.Empty); // пустая строка на экране рамки — подсказка жестов (T110y1b)
            host.BuildRecordCard(entry, title, difficulty, cameraText, takeText);
        }
    }
}
