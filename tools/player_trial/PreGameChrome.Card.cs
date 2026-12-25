// PreGameChrome.Card.cs — карточка записи: скорость, ряд ракурса, показ (предложение показа и его итог).
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/trial-architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Card» в partial-класс, без изменения кода.
// T111f8sl6: помощники вынесены в типы ViewCameraLabels, TakesOrder, RecordCardTexts и
// RecordCardStars; сигнатуры членов класса прежние (снаружи класса — обёртки).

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
        private static int ViewCameraNumber(string camera) => ViewCameraLabels.ViewCameraNumber(camera);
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
        /// <summary>Порядок исполнений связки (T95, раздел 5): с видео сначала, затем по номеру
        /// танцора как число, затем по имени.</summary>
        internal static int CompareTakes(RecordEntry a, RecordEntry b) => TakesOrder.Compare(a, b);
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
                var index = TakesOrder.IndexOf(takes, takeCurrent);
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
            var index = TakesOrder.IndexOf(takes, takeCurrent);
            var text = takes.Count > 1
                ? "Исполнение " + Math.Max(0, index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture)
                    + " из " + takes.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : RecordCardTexts.TakeTitle(takeCurrent!, Math.Max(0, index));
            return GameStyle.MakeText(text, 0.028 * LayoutHeight, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
        }
        /// <summary>Кнопки исполнений «‹»/«›» (S145, T109lc): на первом исполнении «‹» выключена,
        /// на последнем «›»; выбор соседнего исполнения подаёт команда таблицы (T111f5d2d),
        /// как у прежних кнопок ряда исполнений (T95, раздел 7).</summary>
        private void ApplyTakeSteps()
        {
            var index = TakesOrder.IndexOf(takes, takeCurrent);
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
                    + " · основной: " + ViewCameraLabels.ViewLabelText(shownViewCamera, shownViewGameForm)
                    + (shownViewCount == 2
                        ? " · второй: " + ViewCameraLabels.ViewLabelText(shownSecondCamera, shownViewGameForm)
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
            var title = RecordCardTexts.RecordTitle(entry);
            var difficulty = entry.Stats == null
                ? "Сложность —"
                : "Сложность " + entry.Stats.Difficulty(DifficultyScale.Default).ToString(System.Globalization.CultureInfo.InvariantCulture) + "/5";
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
        private static string RecordTitle(RecordEntry entry) => RecordCardTexts.RecordTitle(entry);
        /// <summary>Название танца (T98, раздел 12): песня; в каталоге прочерк — «Танец N» по номеру типа.</summary>
        private static string DanceTitle(RecordEntry entry) => RecordCardTexts.DanceTitle(entry);
        /// <summary>Пять звёзд сложности: заполненные цветом оценки, пустые цветом нажатой кнопки; без показателей «—» (S65, T68, T69).</summary>
        private static FrameworkElement MakeStars(int? stars, double size = 22) => RecordCardStars.MakeStars(stars, size);
        /// <summary>Длительность записи «м:сс» из DurationSec (S65, T68).</summary>
        private static string FormatDuration(double seconds) => RecordCardStars.FormatDuration(seconds);

        // --- T111f8pg: члены перенесены сюда из PreGameChrome.cs по основному месту использования, текст без изменений ---
        /// <summary>Запись из последнего SetRecord; нет — карточка пуста (S65, T69).</summary>
        private RecordEntry? currentRecord;
        /// <summary>Исполнения связки из последнего SetTakes (T95, раздел 7); пусто — ряда нет.</summary>
        private IReadOnlyList<RecordEntry> takes = new List<RecordEntry>();
        /// <summary>Текущее исполнение из последнего SetTakes: подсветка ряда (T95, раздел 7).</summary>
        private RecordEntry? takeCurrent;
        /// <summary>Скорость из последнего SetSpeed; вне ступеней — null, ни одна кнопка не подсвечена (S92, T93).</summary>
        private double? shownSpeed;
        // Переключатель числа игроков на карточке записи (specs/player/trial-duel.md, раздел 4, T107c;
        // S145, T109lc): цели «Один» и «Вдвоём» ряда 2; видны только при duo (содержание
        // trial-duel остаётся в силе), выбор действуют на запуск попытки.
        private bool duoCardOn;
        private int playersCountShown = 2;
        private Button? playersOneButton;
        private Button? playersTwoButton;
        private Button? cameraCardButton;
        private Button? takePrevButton;
        private Button? takeNextButton;
        /// <summary>Второй ракурс из последнего SetViewsState (S132, T109zc): код камеры «c01»..«c09».</summary>
        private string shownSecondCamera = "c03";
        /// <summary>Карточка записи в поле содержания (S145, T110y2): название, сложность,
        /// число камер, исполнение и ракурс; строит BuildRecordCard.</summary>
        private Border? recordCard;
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
        /// <summary>Кнопка ступени ряда «Скорость» на карточке записи (S92, T93): значение ступени.</summary>
        public event Action<double>? SpeedSelected;
        /// <summary>Высота площади для строителей содержания (T110y2): до первой разметки окна
        /// ActualHeight равен нулю — берётся высота окна по умолчанию 780 («Считалка»); шрифты
        /// карточек пересчитывает перестройка экрана.</summary>
        private double LayoutHeight => root.ActualHeight > 0 ? root.ActualHeight : 780.0;
    }
}
