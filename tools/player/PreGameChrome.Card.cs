// PreGameChrome.Card.cs — карточка записи: скорость, ряд ракурса, показ (предложение показа и его итог).
// Вынесено из PreGameChrome.cs (T111f5d1, specs/player/architecture.md): чистый перенос
// методов, свойств с телами и вложенных типов группы «Card» в partial-класс, без изменения кода.
// T111f8sl6: помощники вынесены в типы ViewCameraLabels, TakesOrder, RecordCardTexts и
// RecordCardStars; сигнатуры членов класса прежние (снаружи класса — обёртки).
// T111f8sl26: полоса скорости, ряд исполнений, экраны показа и карточка сведений вынесены
// в типы RecordSpeedBand, RecordCardRow, PreviewScreens и RecordInfoCard; сигнатуры прежние.
// T111f8pgc1: состояние карточки и входы окна (SetRecord…SetViewsState) вынесены в тип
// RecordCardState (RecordCardState.cs); сигнатуры членов класса прежние (переходники).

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

namespace DanceLab.Player
{
    /// <summary>
    /// Часть класса PreGameChrome: карточка записи: скорость, ряд ракурса, показ (предложение показа и его итог), строка состояния
    /// карточки (UseCardStatus/ShowStatus, T112s-c8a) (specs/player/pre-game.md,
    /// specs/player/layout-gesture.md). Код перенесён из PreGameChrome.cs без изменений.
    /// </summary>
    internal sealed partial class PreGameChrome : IRecordCardView, IPreGameCardHost
    {
        // --- Строка состояния карточки записи (T112s-c8a, правило 9): элемент принадлежит окну,
        // вид получает его один раз (UseCardStatus, вызов окна при создании фичи карточки) и
        // показывает операцией IRecordCardView.ShowStatus; тело — прежняя реализация окна
        // слово в слово (место рядом с SetStatusLine в PreGameChrome.cs освобождено по
        // правилу размеров файлов: счётчик строк кода). ---
        private TextBlock cardStatus = null!;

        /// <summary>Соединение вида со строкой состояния карточки окна: один вызов окна при
        /// создании фичи карточки записи (T112s-c8a).</summary>
        public void UseCardStatus(TextBlock status) => cardStatus = status;

        /// <summary>Строка состояния карточки (S25): текст и полная подсказка за один показ.</summary>
        public void ShowStatus(string text, string toolTip)
        {
            cardStatus.Text = text;
            cardStatus.ToolTip = toolTip;
        }

        /// <summary>Номер положения из кода «c0N»; чужой код — 1 «актёр лицом в камеру» (S146, T109lc).</summary>
        private static int ViewCameraNumber(string camera) => ViewCameraLabels.ViewCameraNumber(camera);
        /// <summary>Корень экрана предложения показа (S106, dance-flow.md, T109o2) — для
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
        /// <summary>Число доступных положений «Ракурса» (S146, T110y2): все положения списка,
        /// не только страницы — регрессия и проверки считают весь список.</summary>
        public int CameraButtonCount => cameraPositions.Count;
        /// <summary>Готовит карточку записи (S145, T109lc): два ряда целей строит RebuildRecord
        /// при показе, сведения читает строка состояния. T111f8pgc1: тело в RecordCardState.</summary>
        public void SetRecord(RecordEntry entry) => recordCardState.SetRecord(entry);
        /// <summary>Исполнения карточки записи (T95, раздел 7; S145, T109lc): запоминает исполнения
        /// связки и текущее; больше одного — кнопки «‹»/«›» ряда 2. T111f8pgc1: тело в RecordCardState.</summary>
        public void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current) => recordCardState.SetTakes(takes, current);
        /// <summary>Подсветка ступеней скорости карточки (S92, T93; S145, T109lc): окно зовёт при
        /// построении карточки и при любой смене скорости. T111f8pgc1: тело в RecordCardState.</summary>
        public void SetSpeed(double speed) => recordCardState.SetSpeed(speed);
        /// <summary>Доступные положения ракурса карточки (S146, T109lc): окно зовёт при открытии
        /// карточки и смене исполнения. T111f8pgc1: тело в RecordCardState.</summary>
        public void SetCameraPositions(IReadOnlyList<int> positions) => recordCardState.SetCameraPositions(positions);
        /// <summary>Ракурс карточки записи (раздел 13, T108c; S145, S146, T109lc): окно зовёт при
        /// открытии карточки и любой смене ракурса. T111f8pgc1: тело в RecordCardState.</summary>
        public void SetViewCamera(string camera, int availableCount, bool gameForm) => recordCardState.SetViewCamera(camera, availableCount, gameForm);
        /// <summary>Число ракурсов эталона и второй ракурс (S130, S134, T109zc2): окно зовёт при
        /// старте, выборе на экране «Ракурсы эталона», положении второго вида, голосе. T111f8pgc1: тело в RecordCardState.</summary>
        public void SetViewsState(int viewCount, string secondCamera) => recordCardState.SetViewsState(viewCount, secondCamera);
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
                band.SetBand(false);
                UpdateRecordStatusLine();
                return;
            }

            // полоса (S145): «0,5×», «1×», «1,5×», «2×», «Ракурс ›» и «Старт»; текущая ступень
            // подсвечена, «Старт» — главная кнопка: акцент всегда (элементы строит RecordSpeedBand)
            band.SetBand(false, RecordSpeedBand.Items(PreGameTargetTables.RecordSpeedSteps, shownSpeed));
            cameraCardButton = bandButtons.Count > PreGameTargetTables.RecordSpeedSteps.Length ? bandButtons[PreGameTargetTables.RecordSpeedSteps.Length] : null;
            for (var i = 0; i < bandButtons.Count && i < PreGameTargetTables.RecordSpeedSteps.Length; i++)
            {
                // подсветка ступеней (SetSpeed): ступень запоминается при создании (T111f2c3)
                recordSpeedButtons.Add((bandButtons[i], PreGameTargetTables.RecordSpeedSteps[i].Speed));
            }

            // ряд целей над карточкой (S145, T110y2): «Один»/«Вдвоём» — только парный запуск,
            // слоты 1-2; «‹»/«›» исполнений вокруг подписи — слоты 3-5 (duo) или 2-4 (одиночный)
            // (элементы ряда и подсветку строит RecordCardRow)
            var (rowItems, prevItemIndex, nextItemIndex) = RecordCardRow.Build(
                duoCardOn, playersCountShown, takes, takeCurrent, LayoutHeight);
            band.SetContentRow(rowItems.ToArray());
            playersOneButton = duoCardOn && contentRowButtons.Count > 0 ? contentRowButtons[0] : null;
            playersTwoButton = duoCardOn && contentRowButtons.Count > 1 ? contentRowButtons[1] : null;
            // ссылки на «‹»/«›» запоминаются при создании ряда (T111f2c3): PlaceContentRowItems
            // кладёт ровно один элемент ряда на каждый item в его порядке, поэтому индексы слотов
            // указывают на созданные кнопки; поиск кнопки по подписи удалён
            takePrevButton = prevItemIndex >= 0 ? contentRowElements[prevItemIndex] as Button : null;
            takeNextButton = nextItemIndex >= 0 ? contentRowElements[nextItemIndex] as Button : null;
            RecordCardRow.ApplySteps(takes, takeCurrent, takePrevButton, takeNextButton);

            UpdateRecordStatusLine();
        }
        /// <summary>Экран предложения показа (S106, dance-flow.md, T109o2; рамка редакции 3,
        /// T110y3a): шапка экранов показа («‹ Назад» ведёт на карточку, T109lm), вопрос «Этот
        /// танец вы танцуете впервые. Посмотреть показ?» по центру поля содержания, полоса из
        /// двух кнопок — «Посмотреть» (подсвечена) и «Сразу танцевать», обе — цели жеста.
        /// Сборку ведёт PreviewScreens (T111f8sl26).</summary>
        private void RebuildPreviewOffer()
        {
            PreviewScreens.BuildOffer(contentPanel, contentRowElements, contentRowButtons, band.CardsRowElements,
                label => contentRowLabel = label, band.SetBand, LayoutHeight);
        }
        /// <summary>Экран «Показ закончен» (S106, dance-flow.md, T109o2; рамка редакции 3,
        /// T110y3a): карточка «Показ закончен» в поле содержания, полоса из двух кнопок —
        /// «Танцевать» (подсвечена; попытка через ожидание начальной позы) и «К трекам»
        /// (в главное меню). Сборку ведёт PreviewScreens (T111f8sl26).</summary>
        private void RebuildPreviewDone()
        {
            PreviewScreens.BuildDone(contentPanel, contentRowElements, contentRowButtons, band.CardsRowElements,
                label => contentRowLabel = label, band.SetBand, LayoutHeight);
        }
        /// <summary>Строка состояния (S145, S146, T109lc): на карточке — название, сложность,
        /// выбранное исполнение и ракурс; на «Ракурсе» — число положений и выбранное. T111f8pgc1: тело в RecordCardState.</summary>
        private void UpdateRecordStatusLine() => recordCardState.UpdateRecordStatusLine();
        /// <summary>Карточка записи в поле содержания (S145, T110y2): название, сложность по
        /// показателям, число камер, выбранное исполнение (акцентом) и ракурс — те же сведения,
        /// что прежде читала строка состояния. Не цель жеста; стоит под рядом целей.
        /// Сборку ведёт RecordInfoCard (T111f8sl26).</summary>
        private void BuildRecordCard(RecordEntry entry, string title, string difficulty, string cameraText, string takeText)
        {
            if (recordCard != null)
            {
                contentPanel.Children.Remove(recordCard);
                recordCard = null;
            }

            var height = LayoutHeight;
            recordCard = RecordInfoCard.Card(entry, title, difficulty, cameraText, takeText, height);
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
            RecordInfoCard.UpdateGeometry(recordCard, LayoutHeight, contentRowElements.Count, ContentFieldTop());
        }
        /// <summary>Название записи (S145): у связки «Связка N» по номеру типа, у полного танца
        /// песня или «Танец N» (DanceTitle).</summary>
        private static string RecordTitle(RecordEntry entry) => RecordCardTexts.RecordTitle(entry);
        /// <summary>Название танца (T98, раздел 12): песня; в каталоге прочерк — «Танец N» по номеру типа.</summary>
        private static string DanceTitle(RecordEntry entry) => RecordCardTexts.DanceTitle(entry);

        // --- T111f8pgc1: состояние карточки и входы окна вынесены в RecordCardState (RecordCardState.cs);
        // здесь переходники с прежними именами, сигнатурами и доступностью, ленивый экземпляр типа ---
        /// <summary>Состояние карточки записи: ленивый экземпляр на месте прежних полей (образец DuoLayoutView, T111f8du2).</summary>
        private RecordCardState recordCardState => recordCardStateField ??= new RecordCardState(this);
        private RecordCardState? recordCardStateField;
        /// <summary>Запись из последнего SetRecord; нет — карточка пуста (S65, T69): читают навигация и «Стиль».</summary>
        private RecordEntry? currentRecord => recordCardState.CurrentRecord;
        /// <summary>Исполнения связки из последнего SetTakes (T95, раздел 7): читает RebuildRecord.</summary>
        private IReadOnlyList<RecordEntry> takes => recordCardState.Takes;
        /// <summary>Текущее исполнение из последнего SetTakes (T95, раздел 7): читает RebuildRecord.</summary>
        private RecordEntry? takeCurrent => recordCardState.TakeCurrent;
        /// <summary>Скорость из последнего SetSpeed (S92, T93): читает RebuildRecord.</summary>
        private double? shownSpeed => recordCardState.ShownSpeed;
        /// <summary>Второй ракурс из последнего SetViewsState (S132, T109zc): читает часть «Ракурс».</summary>
        private string shownSecondCamera => recordCardState.ShownSecondCamera;
        /// <summary>Ракурс из последнего SetViewCamera (раздел 13, T108c): читает часть «Ракурс».</summary>
        private string shownViewCamera => recordCardState.ShownViewCamera;
        /// <summary>Доступные положения ракурса из последнего SetCameraPositions (S146, T109lc): читают часть «Ракурс» и проверки.</summary>
        private IReadOnlyList<int> cameraPositions => recordCardState.CameraPositions;
        /// <summary>Текст строки состояния (S145, S146, T109lc): читают проверки, пишет навигация (пустая на прочих экранах).</summary>
        private string recordStatusText
        {
            get => recordCardState.RecordStatusText;
            set => recordCardState.RecordStatusText = value;
        }
        // Переключатель числа игроков на карточке записи (specs/player/duel.md, раздел 4, T107c;
        // S145, T109lc): цели «Один» и «Вдвоём» ряда 2; видны только при duo (содержание
        // duel остаётся в силе), выбор действуют на запуск попытки.
        private bool duoCardOn;
        private int playersCountShown = 2;
        private Button? playersOneButton;
        private Button? playersTwoButton;
        private Button? cameraCardButton;
        private Button? takePrevButton;
        private Button? takeNextButton;
        /// <summary>Карточка записи в поле содержания (S145, T110y2): название, сложность,
        /// число камер, исполнение и ракурс; строит BuildRecordCard.</summary>
        private Border? recordCard;
        /// <summary>Высота площади для строителей содержания (T110y2): до первой разметки окна
        /// ActualHeight равен нулю — берётся высота окна по умолчанию 780 («Считалка»); шрифты
        /// карточек пересчитывает перестройка экрана.</summary>
        internal double LayoutHeight => root.ActualHeight > 0 ? root.ActualHeight : 780.0; // internal: ProfileScreens (T111f8pr5)

        // --- IPreGameCardHost: операции и данные окна, которые зовёт RecordCardState (T111f8pgc1; T112s-c6h) ---
        PreGameScreen IPreGameCardHost.CurrentScreen => CurrentScreen;
        int IPreGameCardHost.ShownViewCount { get => shownViewCount; set => shownViewCount = value; }
        bool IPreGameCardHost.SecondRowOpen { get => secondRowOpen; set => secondRowOpen = value; }
        void IPreGameCardHost.HighlightRecordSpeed(double shownSpeed) => HighlightRecordSpeed(shownSpeed);
        void IPreGameCardHost.MarkCameraButtonSelected(int number) => MarkCameraButtonSelected(number);
        void IPreGameCardHost.SetStatusHintText(string text) => SetStatusHintText(text);
        void IPreGameCardHost.ClearStatusHintInlines() => ClearStatusHintInlines();
        string IPreGameCardHost.CameraPageText => CameraPageLabel(); // индикатор страницы «1 из 2» (T112z-e3-b)
        string IPreGameCardHost.CameraHintText => GestureHints.GestureHint(false, confirmMethods.Nod, confirmMethods.Shake); // подсказка «Ракурса» (T112z-e3-b)
        void IPreGameCardHost.RebuildRecord() => RebuildRecord();
        void IPreGameCardHost.RebuildCamera() => RebuildCamera();
        void IPreGameCardHost.RebuildViews() => RebuildViews();
        void IPreGameCardHost.BuildCameraPositionRows() => BuildCameraPositionRows();
        void IPreGameCardHost.BuildRecordCard(RecordEntry entry, string title, string difficulty, string cameraText, string takeText) => BuildRecordCard(entry, title, difficulty, cameraText, takeText);
        void IPreGameCardHost.SetBreadcrumbs() => SetBreadcrumbs();
        void IPreGameCardHost.SetStatusLine(string text) => SetStatusLine(text);

        internal void HighlightRecordSpeed(double shownSpeed) => RecordSpeedBand.Highlight(recordSpeedButtons, shownSpeed);

        internal void MarkCameraButtonSelected(int number)
        {
            foreach (var pair in cameraButtons)
            {
                TargetButtons.MarkTargetSelected(pair.Value, pair.Key == number);
            }
        }

        internal void SetStatusHintText(string text) => statusHint.Text = text;

        internal void ClearStatusHintInlines() => statusHint.Inlines.Clear();
        /// <summary>Подвид полной настройки (S112): порядок текстов колонки после смены шага
        /// проверяет тест (результат над инструкцией, ux-scene 1, T112z-e3-b-b). Здесь, потому
        /// что SceneSetup.cs у границы правила размеров.</summary>
        internal SceneSetupView SceneSetupScreenView => sceneSetupScreenView;
    }
}
