// PreGameChrome.Card.cs — карточка записи: скорость, ряд ракурса, показ (предложение показа и его итог).
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Card» в partial-класс, без изменения кода.

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;

namespace PlayerTrial
{
    /// <summary>
    /// Часть класса PreGameChrome: карточка записи: скорость, ряд ракурса, показ (предложение показа и его итог) (specs/player/trial-pre-game.md,
    /// specs/player/trial-layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome : IRecordCardView
    {
        /// <summary>Номер положения из кода «c0N»; чужой код — 1 «актёр лицом в камеру» (S146, T109lc).</summary>
        private static int ViewCameraNumber(string camera)
        {
            return camera != null && camera.Length >= 2
                && int.TryParse(camera.Substring(1), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number)
                && number >= 1 && number <= 9 ? number : 1;
        }
        /// <summary>Корень экрана предложения показа (S106, trial-dance-flow.md, T109o2) — для
        /// проверок регрессии; экран предложения не показан — null.</summary>
        public FrameworkElement? PreviewOfferRoot => CurrentScreen == PreGameScreen.PreviewOffer ? root : null;
        /// <summary>Число исполнений связки из последнего SetTakes (S145, T109lc): один — кнопок
        /// исполнений нет.</summary>
        public int TakesCount => takes.Count;
        /// <summary>Текст строки состояния карточки записи или экрана «Ракурс» (S145, S146, T109lc):
        /// название, сложность, исполнение и ракурс; для проверок регрессии.</summary>
        public string RecordStatusText => recordStatusText;
        /// <summary>Кнопка «Ракурс ›» ряда 1 карточки записи (S145, T109lc); карточки нет — null.</summary>
        public Button? RecordCameraButton => cameraCardButton;
        /// <summary>Кнопка «‹» исполнений ряда 2 (S145, T109lc): первого исполнения нет — null.</summary>
        public Button? TakePrevButton => takePrevButton;
        /// <summary>Кнопка «›» исполнений ряда 2 (S145, T109lc): одного исполнения нет — null.</summary>
        public Button? TakeNextButton => takeNextButton;
        /// <summary>Доступные положения ракурса из последнего SetCameraPositions (S146, T109lc).</summary>
        public IReadOnlyList<int> CameraPositions => cameraPositions;
        /// <summary>Число кнопок положений на экране «Ракурс» (S146, T109lc): с видео — положения
        /// с файлом, без видео — все девять.</summary>
        /// <summary>Число доступных положений «Ракурса» (S146, T110y2): все положения списка,
        /// не только страницы — «Положений: N» и регрессия считают весь список.</summary>
        public int CameraButtonCount => cameraPositions.Count;
        /// <summary>Готовит карточку записи (S145, T109lc): два ряда целей строит RebuildRecord
        /// при показе, сведения читает строка состояния.</summary>
        public void SetRecord(RecordEntry entry)
        {
            currentRecord = entry;
            if (CurrentScreen == PreGameScreen.Record)
            {
                RebuildRecord(); // карточка уже показана (смена исполнения): ряды перестраиваются
            }

            SetBreadcrumbs();
        }
        /// <summary>Исполнения карточки записи (T95, раздел 7; S145, T109lc): запоминает исполнения
        /// связки и текущее; больше одного — кнопки «‹»/«›» ряда 2. Зовётся после SetRecord.</summary>
        public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current)
        {
            this.takes = takes;
            takeCurrent = current;
            if (CurrentScreen == PreGameScreen.Record)
            {
                RebuildRecord();
            }
        }
        /// <summary>Подсветка ступеней скорости карточки (S92, T93; S145, T109lc): окно зовёт при
        /// построении карточки и при любой смене скорости — кнопка ряда, голос, ползунок отладки.
        /// Карточки нет — только запоминает скорость для следующей сборки.</summary>
        public void SetSpeed(double speed)
        {
            shownSpeed = speed;
            if (CurrentScreen == PreGameScreen.Record)
            {
                ApplySpeedHighlight();
            }
        }
        /// <summary>Подсветка ступеней скорости из запомненного: выбранная на акценте, остальные
        /// второстепенные; скорость вне ступеней — не подсвечена ни одна. Ступень берётся из
        /// пары «кнопка — ступень», запомненной при создании (T111f2c3): подпись кнопки
        /// значением не служит.</summary>
        private void ApplySpeedHighlight()
        {
            foreach (var (button, step) in recordSpeedButtons)
            {
                TargetButtons.MarkTargetSelected(button, shownSpeed != null && Math.Abs(step - shownSpeed.Value) <= 0.01);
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

            if (CurrentScreen == PreGameScreen.Camera)
            {
                RebuildCamera();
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
            var count = viewCount == 2 ? 2 : 1;
            if (count == 1)
            {
                secondRowOpen = false; // один ракурс: ряда второго вида нет
            }

            shownViewCount = count;
            shownSecondCamera = secondCamera;
            if (CurrentScreen == PreGameScreen.Camera)
            {
                BuildCameraPositionRows();
                UpdateRecordStatusLine();
            }
            else if (CurrentScreen == PreGameScreen.Views)
            {
                RebuildViews(); // подсветка выбранного числа и «Второй ›» при двух ракурсах (S146)
            }
        }
        /// <summary>Подсветка экрана «Ракурс» и строка состояния карточки из запомненного (S146).
        /// В ряду второго ракурса подсвечивается положение второго вида (T109zc).</summary>
        private void ApplyViewCamera()
        {
            if (CurrentScreen == PreGameScreen.Camera)
            {
                var number = ViewCameraNumber(
                    shownViewCount == 2 && secondRowOpen ? shownSecondCamera : shownViewCamera);
                foreach (var pair in cameraButtons)
                {
                    TargetButtons.MarkTargetSelected(pair.Value, pair.Key == number);
                }
            }

            if (CurrentScreen == PreGameScreen.Record || CurrentScreen == PreGameScreen.Camera)
            {
                UpdateRecordStatusLine();
            }
        }
        /// <summary>Подпись положения (specs/player/trial-labels.md, раздел 1): «Ракурс 5» в игре
        /// (число без ведущего нуля, как GameChrome.SetCamera), «Ракурс c05» в отладке.</summary>
        private static string ViewLabelText(string camera, bool gameForm)
        {
            return "Ракурс " + (gameForm && int.TryParse(camera.TrimStart('c'), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var number)
                ? number.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : camera);
        }
        /// <summary>Порядок исполнений связки (T95, раздел 5): с видео сначала, затем по номеру
        /// танцора как число, затем по имени.</summary>
        internal static int CompareTakes(RecordEntry a, RecordEntry b)
        {
            if (a.HasVideo != b.HasVideo)
            {
                return a.HasVideo ? -1 : 1;
            }

            var da = int.TryParse(a.Dancer, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var va);
            var db = int.TryParse(b.Dancer, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var vb);
            if (da && db && va != vb)
            {
                return va.CompareTo(vb);
            }

            return string.CompareOrdinal(a.Seq, b.Seq);
        }
        /// <summary>Строит карточку записи в рамке редакции 3 (S145, T110y2): полоса из шести
        /// «0,5×», «1×», «1,5×», «2×», «Ракурс ›», «Старт» (последняя); над карточкой ряд целей
        /// по StripMath.Row(5) — «Один»/«Вдвоём» (только парный запуск), «‹» и «›» вокруг
        /// подписи «Исполнение N из M» (больше одного исполнения); сведения записи — карточкой
        /// в поле содержания (UpdateRecordStatusLine строит её). Кнопка «Назад» — шапка «‹ Записи».</summary>
        private void RebuildRecord()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            recordSpeedButtons.Clear();
            cameraCardButton = null;
            playersOneButton = null;
            playersTwoButton = null;
            takePrevButton = null;
            takeNextButton = null;
            if (currentRecord == null)
            {
                SetBand(false);
                UpdateRecordStatusLine();
                return;
            }

            // полоса (S145): «0,5×», «1×», «1,5×», «2×», «Ракурс ›» и «Старт»; текущая ступень
            // подсвечена, «Старт» — главная кнопка: акцент всегда
            var items = new List<BandItem>();
            foreach (var (stepText, stepSpeed) in RecordSpeedSteps)
            {
                double speed = stepSpeed;
                void Pick()
                {
                    SpeedSelected?.Invoke(speed);
                }

                items.Add(new BandItem(stepText, (Action)Pick,
                    shownSpeed != null && Math.Abs(stepSpeed - shownSpeed.Value) <= 0.01));
            }

            // «Ракурс ›» и «Старт» — команды таблицы (T111f5d2d): мышь и жест ведёт таблица
            // переходов; Show(Camera) и старт исполняют зарегистрированные действия окна
            // (MainWindow.Flow.Record.cs, Record.Camera и Record.Start)
            items.Add(new BandItem("Ракурс ›", CommandKind.Press, Targets.RecordCamera));
            items.Add(new BandItem("Старт", CommandKind.Press, Targets.RecordStart, selected: true));
            SetBand(false, items.ToArray());
            cameraCardButton = bandButtons.Count > RecordSpeedSteps.Length ? bandButtons[RecordSpeedSteps.Length] : null;
            for (var i = 0; i < bandButtons.Count && i < RecordSpeedSteps.Length; i++)
            {
                // подсветка ступеней (SetSpeed): ступень запоминается при создании (T111f2c3)
                recordSpeedButtons.Add((bandButtons[i], RecordSpeedSteps[i].Speed));
            }

            // ряд целей над карточкой (S145, T110y2): «Один»/«Вдвоём» — только парный запуск,
            // слоты 1-2; «‹»/«›» исполнений вокруг подписи — слоты 3-5 (duo) или 2-4 (одиночный)
            var rowItems = new List<BandItem>();
            var prevItemIndex = -1; // слоты «‹»/«›» в ряду: ссылки берутся у созданных кнопок (T111f2c3)
            var nextItemIndex = -1;
            if (duoCardOn)
            {
                // число игроков — команды таблицы (T111f5d2z1): выбор исполняет зарегистрированное
                // действие окна (Players.Count, MainWindow.Flow.Login.cs)
                rowItems.Add(new BandItem("Один", CommandKind.Press, Targets.PlayersCount(1), playersCountShown == 1));
                rowItems.Add(new BandItem("Вдвоём", CommandKind.Press, Targets.PlayersCount(2), playersCountShown == 2));
            }
            else if (takes.Count > 1)
            {
                rowItems.Add(new BandItem(string.Empty, null)); // слот 1 пуст: «‹» стоит в слоте 2
            }

            if (takes.Count > 1)
            {
                // «‹»/«›» — команды таблицы (T111f5d2d): цель — соседнее исполнение на момент
                // сборки ряда (ряд перестраивается при каждой смене исполнения, SetTakes и
                // SetRecord); соседа нет — кнопка выключается (ApplyTakeSteps) без команды
                // и без действия (T111f5d2z1)
                var index = TakeIndex();
                var prevSeq = index > 0 ? takes[index - 1].Seq : null;
                var nextSeq = index >= 0 && index < takes.Count - 1 ? takes[index + 1].Seq : null;
                prevItemIndex = rowItems.Count;
                rowItems.Add(prevSeq != null ? new BandItem("‹", CommandKind.Press, Targets.RecordTake(prevSeq)) : new BandItem("‹", null));
                rowItems.Add(new BandItem(string.Empty, null, TakeLabel())); // подпись «Исполнение N из M» — не цель
                nextItemIndex = rowItems.Count;
                rowItems.Add(nextSeq != null ? new BandItem("›", CommandKind.Press, Targets.RecordTake(nextSeq)) : new BandItem("›", null));
            }

            SetContentRow(rowItems.ToArray());
            playersOneButton = duoCardOn && contentRowButtons.Count > 0 ? contentRowButtons[0] : null;
            playersTwoButton = duoCardOn && contentRowButtons.Count > 1 ? contentRowButtons[1] : null;
            // ссылки на «‹»/«›» запоминаются при создании ряда (T111f2c3): PlaceContentRowItems
            // кладёт ровно один элемент ряда на каждый item в его порядке, поэтому индексы слотов
            // указывают на созданные кнопки; поиск кнопки по подписи удалён
            takePrevButton = prevItemIndex >= 0 ? contentRowElements[prevItemIndex] as Button : null;
            takeNextButton = nextItemIndex >= 0 ? contentRowElements[nextItemIndex] as Button : null;
            ApplyTakeSteps();

            UpdateRecordStatusLine();
        }
        /// <summary>Подпись «Исполнение N из M» ряда карточки записи (S145, T110y2): не цель
        /// жеста; одно исполнение — подпись без счёта («Танцор 2»).</summary>
        private TextBlock TakeLabel()
        {
            var index = TakeIndex();
            var text = takes.Count > 1
                ? "Исполнение " + Math.Max(0, index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + takes.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : TakeTitle(takeCurrent!, Math.Max(0, index));
            return GameStyle.MakeText(text, 0.028 * LayoutHeight, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
        }
        /// <summary>Кнопки исполнений «‹»/«›» (S145, T109lc): на первом исполнении «‹» выключена,
        /// на последнем «›»; шаг зовёт TakeSelected с Seq соседнего исполнения — тот же путь, что
        /// прежние кнопки ряда исполнений (T95, раздел 7).</summary>
        private void ApplyTakeSteps()
        {
            var index = TakeIndex();
            if (takePrevButton != null)
            {
                takePrevButton.IsEnabled = index > 0;
                takePrevButton.Opacity = index > 0 ? 1.0 : 0.4;
            }

            if (takeNextButton != null)
            {
                takeNextButton.IsEnabled = index >= 0 && index < takes.Count - 1;
                takeNextButton.Opacity = takeNextButton.IsEnabled ? 1.0 : 0.4;
            }
        }
        /// <summary>Шаг по исполнениям: соседнее по порядку списка, за границей ничего.
        /// Осталось для выключенных кнопок ряда: соседа нет, цели команды нет.</summary>
        private void StepTake(int direction)
        {
            var index = TakeIndex();
            var next = index + direction;
            if (index < 0 || next < 0 || next >= takes.Count)
            {
                return;
            }

            TakeSelected?.Invoke(takes[next].Seq); // карточку перестраивает окно (OpenRecord)
        }
        /// <summary>Номер текущего исполнения в списке; нет — −1.</summary>
        private int TakeIndex()
        {
            if (takeCurrent == null)
            {
                return -1;
            }

            for (var i = 0; i < takes.Count; i++)
            {
                if (ReferenceEquals(takes[i], takeCurrent) || takes[i].Seq == takeCurrent.Seq)
                {
                    return i;
                }
            }

            return -1;
        }
        /// <summary>Экран предложения показа (S106, trial-dance-flow.md, T109o2; рамка редакции 3,
        /// T110y3a): шапка экранов показа («‹ Назад» ведёт на карточку, T109lm), вопрос «Этот
        /// танец вы танцуете впервые. Посмотреть показ?» по центру поля содержания, полоса из
        /// двух кнопок — «Посмотреть» (подсвечена) и «Сразу танцевать», обе — цели жеста.</summary>
        private void RebuildPreviewOffer()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            cardsRowElements.Clear();
            // Кнопки показа — команды таблицы (T111f5d2d): показ и попытку исполняют
            // зарегистрированные действия окна (MainWindow.Flow.Record.cs)
            SetBand(false,
                new BandItem("Посмотреть", CommandKind.Press, Targets.PreviewWatch, selected: true),
                new BandItem("Сразу танцевать", CommandKind.Press, Targets.PreviewDance));
            var question = GameStyle.MakeText(
                "Этот танец вы танцуете впервые. Посмотреть показ?",
                0.026 * LayoutHeight,
                GameStyle.Solid(GameStyle.TextColor),
                semiBold: true);
            question.TextAlignment = TextAlignment.Center;
            question.TextWrapping = TextWrapping.Wrap;
            question.Margin = new Thickness(0.05 * LayoutHeight, 0, 0.05 * LayoutHeight, 0);
            question.VerticalAlignment = VerticalAlignment.Center;
            question.HorizontalAlignment = HorizontalAlignment.Center;
            contentPanel.Children.Add(question);
        }
        /// <summary>Экран «Показ закончен» (S106, trial-dance-flow.md, T109o2; рамка редакции 3,
        /// T110y3a): карточка «Показ закончен» в поле содержания, полоса из двух кнопок —
        /// «Танцевать» (подсвечена; попытка через ожидание начальной позы) и «К трекам»
        /// (в главное меню).</summary>
        private void RebuildPreviewDone()
        {
            contentPanel.Children.Clear();
            contentRowElements.Clear();
            contentRowButtons.Clear();
            contentRowLabel = null;
            cardsRowElements.Clear();
            SetBand(false,
                new BandItem("Танцевать", CommandKind.Press, Targets.PreviewDoneDance, selected: true),
                new BandItem("К трекам", CommandKind.Press, Targets.PreviewDoneLibrary));
            var title = GameStyle.MakeText(
                "Показ закончен",
                0.03 * LayoutHeight,
                GameStyle.Solid(GameStyle.TextColor),
                semiBold: true);
            title.TextAlignment = TextAlignment.Center;
            var card = new Border
            {
                Background = GameStyle.Solid(GameStyle.PanelColor),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(GameStyle.Radius),
                Padding = new Thickness(0.05 * LayoutHeight, 0.05 * LayoutHeight, 0.05 * LayoutHeight, 0.05 * LayoutHeight),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Child = title,
                IsHitTestVisible = false, // карточка текстовая: цели жеста не даёт (S106)
            };
            contentPanel.Children.Add(card);
        }
        /// <summary>Строка состояния (S145, S146, T109lc): на карточке — название, сложность по
        /// показателям, выбранное исполнение (акцентом) и ракурс; на «Ракурсе» — число положений
        /// и выбранное; на прочих экранах пусто.</summary>
        private void UpdateRecordStatusLine()
        {
            if (CurrentScreen == PreGameScreen.Camera)
            {
                // «Положений: 9 · основной: Ракурс 1 · второй: Ракурс 7» (S146, редакция
                // 19.12.2026; T109lm): без повтора слова «Ракурс» в начале, основной и второй
                recordStatusText = "Положений: " + cameraPositions.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " · основной: " + ViewLabelText(shownViewCamera, shownViewGameForm)
                    + (shownViewCount == 2
                        ? " · второй: " + ViewLabelText(shownSecondCamera, shownViewGameForm)
                        : string.Empty);
                statusHint.Text = recordStatusText;
                return;
            }

            if (CurrentScreen != PreGameScreen.Record || currentRecord == null)
            {
                recordStatusText = string.Empty;
                SetStatusLine(string.Empty); // пустая строка на экране рамки — подсказка жестов (T110y1b)
                return;
            }

            var entry = currentRecord;
            var title = RecordTitle(entry);
            var difficulty = entry.Stats == null
                ? "Сложность —"
                : "Сложность " + entry.Stats.Difficulty(DifficultyScale.Default).ToString(System.Globalization.CultureInfo.InvariantCulture) + "/5";
            var cameraText = ViewLabelText(shownViewCamera, shownViewGameForm);
            var takeIndex = TakeIndex();
            var takeText = takeCurrent == null
                ? string.Empty
                : (takes.Count > 1
                    ? TakeTitle(takeCurrent, Math.Max(0, takeIndex)) + " (" + (takeIndex + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                        + " из " + takes.Count.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")"
                    : TakeTitle(takeCurrent, Math.Max(0, takeIndex)));

            recordStatusText = entry.GenreName + " · " + title + " · " + difficulty
                + (takeText.Length > 0 ? " · исполнение " + takeText : string.Empty) + " · " + cameraText;
            // строка состояния остаётся для подсказки жестов (S145, T110y2): сведения записи
            // уходят в карточку поля содержания
            statusHint.Inlines.Clear();
            SetStatusLine(string.Empty); // пустая строка на экране рамки — подсказка жестов (T110y1b)
            BuildRecordCard(entry, title, difficulty, cameraText, takeText);
        }
        /// <summary>Карточка записи в поле содержания (S145, T110y2): название, сложность по
        /// показателям, число камер, выбранное исполнение (акцентом) и ракурс — те же сведения,
        /// что прежде читала строка состояния. Не цель жеста; стоит под рядом целей.</summary>
        private void BuildRecordCard(RecordEntry entry, string title, string difficulty, string cameraText, string takeText)
        {
            if (recordCard != null)
            {
                contentPanel.Children.Remove(recordCard);
                recordCard = null;
            }

            var height = LayoutHeight;
            var cameras = entry.VideoCameras().Count;
            var column = new StackPanel { Orientation = Orientation.Vertical };
            var heading = GameStyle.MakeText(title, 0.032 * height, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            heading.TextAlignment = TextAlignment.Center;
            heading.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(heading);
            var line = GameStyle.MakeText(
                entry.GenreName + " · " + difficulty + " · Камер: "
                + cameras.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + " · " + cameraText,
                0.023 * height, GameStyle.Solid(GameStyle.DimColor));
            line.Margin = new Thickness(0, 0.012 * height, 0, 0);
            line.TextAlignment = TextAlignment.Center;
            line.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(line);
            if (takeText.Length > 0)
            {
                var take = GameStyle.MakeText("Исполнение: " + takeText, 0.023 * height, GameStyle.Solid(GameStyle.AccentColor));
                take.Margin = new Thickness(0, 0.008 * height, 0, 0);
                take.TextAlignment = TextAlignment.Center;
                take.TextWrapping = TextWrapping.Wrap;
                column.Children.Add(take);
            }

            recordCard = GameStyle.MakePlate();
            recordCard.Padding = new Thickness(24);
            recordCard.HorizontalAlignment = HorizontalAlignment.Center;
            recordCard.MaxWidth = 1.02 * height; // не шире 0,62 отношения площади к высоте
            recordCard.Child = column;
            contentPanel.Children.Add(recordCard);
            UpdateRecordCardGeometry();
        }
        /// <summary>Геометрия карточки записи (S145, правка первого контура T110y3f): при ряде
        /// целей карточка стоит с верхом 0,518 H в координатах площади — отступ считается от
        /// фактического верха поля содержания, а не от доли 0,154 H, и пересчитывается при
        /// смене размера окна (прежде отступ 0,364 H ставился один раз при построении и после
        /// смены размера низ карточки обрезался краем поля, снимки record-card). Зазор от ряда
        /// (низ кнопок 0,502 H) не меньше 0,016 H. Без ряда карточка внизу поля, как раньше.
        /// Зовут BuildRecordCard и ApplyBandFrameMetrics.</summary>
        private void UpdateRecordCardGeometry()
        {
            if (recordCard == null)
            {
                return;
            }

            var height = LayoutHeight;
            if (contentRowElements.Count > 0)
            {
                recordCard.VerticalAlignment = VerticalAlignment.Top;
                recordCard.Margin = new Thickness(0, Math.Max(0.0, 0.518 * height - ContentFieldTop()), 0, 0);
            }
            else
            {
                // ряда нет (одно исполнение, не duo): карточка внизу поля содержания, как раньше
                recordCard.VerticalAlignment = VerticalAlignment.Bottom;
                recordCard.Margin = new Thickness(0, 0, 0, 0.03 * height);
            }
        }
        /// <summary>Название записи (S145): у связки «Связка N» по номеру типа, у полного танца
        /// песня или «Танец N» (DanceTitle).</summary>
        private static string RecordTitle(RecordEntry entry)
        {
            return entry.Full ? DanceTitle(entry) : "Связка " + entry.TypeNo;
        }
        /// <summary>Название танца (T98, раздел 12): песня; в каталоге прочерк — «Танец N» по номеру типа.</summary>
        private static string DanceTitle(RecordEntry entry)
        {
            return entry.Title.Length > 0 ? entry.Title : "Танец " + entry.TypeNo;
        }
        /// <summary>Подпись исполнения (T95, раздел 7): «Танцор N» — номер танцора без ведущих
        /// нулей, у исполнения без видео через точку «без видео»; без номера танцора — «Исполнение k»
        /// по порядку.</summary>
        private static string TakeTitle(RecordEntry take, int index)
        {
            if (int.TryParse(take.Dancer, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var dancer))
            {
                return "Танцор " + dancer.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + (take.HasVideo ? string.Empty : " · без видео");
            }

            return "Исполнение " + (index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
        /// <summary>Пять звёзд сложности: заполненные цветом оценки, пустые цветом нажатой кнопки; без показателей «—» (S65, T68, T69).</summary>
        private static FrameworkElement MakeStars(int? stars, double size = 22)
        {
            if (stars == null)
            {
                return GameStyle.MakeText("—", size, GameStyle.Solid(GameStyle.DimColor));
            }

            var text = new TextBlock { FontSize = size };
            var filled = Math.Min(5, Math.Max(0, stars.Value));
            for (var i = 0; i < filled; i++)
            {
                text.Inlines.Add(new Run("★") { Foreground = GameStyle.Solid(GameStyle.ScoreColor) });
            }

            for (var i = filled; i < 5; i++)
            {
                text.Inlines.Add(new Run("☆") { Foreground = GameStyle.Solid(GameStyle.ButtonPressed) });
            }

            return text;
        }
        /// <summary>Длительность записи «м:сс» из DurationSec (S65, T68).</summary>
        private static string FormatDuration(double seconds)
        {
            var total = (int)Math.Round(seconds);
            return string.Format(
                    System.Globalization.CultureInfo.InvariantCulture,
                    "{0}:{1:00}",
                    total / 60,
                    total % 60);
        }
    }
}
