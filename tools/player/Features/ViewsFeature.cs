// Features/ViewsFeature.cs — фича «Ракурсы и второй ракурс» (T111f5b, specs/player/architecture.md,
// раздел «Фичи» и «Шаблон выноса фичи»): узкая поверхность для чужих фич (IViewsActions),
// переключение ракурса (SwitchAngle) и значение кадра (OnZoomChanged, T111f12c:
// значение хранит фича — zoomFactor, вход ползка и показ идут через значение и хост). Дробление по
// правилу размеров (T111f8sl1): кольцо кнопок — AngleRing, второй вид и число ракурсов —
// SecondViewController, карточка и хранилище — CardViewController, чистые помощники кодов
// камер — CameraCodes. Имена и сигнатуры членов фичи и конструктора прежние, кроме входа
// значения кадра (T111f12c: OnZoomChanged теперь принимает значение double): их зовут окно,
// чужие фичи и тесты. Показ — через IViewsView (GameChrome) и IViewsPreGameView (PreGameChrome);
// общее состояние и члены окна вне области — через IViewsHost (явная реализация в
// MainWindow.Views.cs). Регистрации действий таблицы в области нет (RegisterFlowActions —
// в MainWindow.Input.cs). T112s-c8 (правило 9 шаблона): холст кольца и призрак фиче не
// передаются — азимут камеры сцены ставится операцией вида game.SetGhostCameraYaw
// (T112s-c8a: операции кольца и азимут — часть IAngleRingView поверхности IViewsView).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи ракурсов для чужих фич (правило 9 шаблона выноса,
    /// T111f5b3-2): положения карточки, номера камер, ряд ракурсов и источники видов, а также
    /// чтение состояния ракурсов (правило 10, T111f8z; решение (2) строки T111f8y–T111f8af):
    /// текущий ракурс, число ракурсов и камера второго вида читаются из фичи ракурсов,
    /// а не через узел IAttemptHost. Реализует ViewsFeature явно; зовут попытка и карточка
    /// записи.</summary>
    internal interface IViewsActions
    {
        string? CurrentCamera { get; }
        int ViewCount { get; }
        string SecondViewCamera { get; }

        /// <summary>Значение кадра (множитель 1,0 … 3,0, T111f12c).</summary>
        double ZoomValue { get; }

        /// <summary>Доступные положения карточки записи (раздел 13, T108c).</summary>
        List<int> CardViewCameras();

        /// <summary>Номер камеры по коду cXX, вне 1..9 — 1 (раздел 13, T108b).</summary>
        int CameraNumber(string? camera);

        /// <summary>Подпись «Ракурс» карточки по исполнению cardSeq (раздел 13, T108c).</summary>
        void UpdateCardViewCamera();

        /// <summary>Ряд ракурсов эталона по файлу видео (S131).</summary>
        void PopulateAngles(string? videoPath);

        /// <summary>Источник второго вида новой записи (S132, S133).</summary>
        void ApplySecondViewSource();
    }

    /// <summary>Фича «Ракурсы и второй ракурс» (S13, S19, S130-S136): кольцо кнопок камер, смена
    /// ракурса видео и камер сцены, второй вид эталона, число ракурсов, подписи ракурсов карточки
    /// и экранов ракурсов, сохранение выбора в хранилище оформления.</summary>
    internal sealed class ViewsFeature : IViewsActions
    {
        private readonly IViewsHost host;
        private readonly IViewsView game;
        private readonly IViewsPreGameView preGame;
        private readonly Func<IRecordCardActions> cardFactory;   // лениво: карточка зовёт ракурсы в ответ (правило 9, T111f5b3-2)
        private readonly Func<IAttemptActions> attemptFactory;   // лениво: ход танца зовут ракурсы в ответ (правило 9, T111f5b3-2)
        private readonly Func<IMediaActions> mediaFactory;       // лениво: носители зовут ракурсы в ответ (правило 9, T111f5b3-2)
        private readonly AngleRing ring;                         // кольцо кнопок ракурсов (T111f8sl1)
        private readonly SecondViewController secondView;        // второй вид и число ракурсов (T111f8sl1)
        private readonly CardViewController cardView;            // карточка и хранилище выбора (T111f8sl1)
        private double zoomFactor = 1.0;                         // значение кадра — владелец фича (T111f12c)

        /// <summary>Поверхности чужих фич: resolving в момент вызова, не в конструкторе,
        /// чтобы ленивые свойства окна не зацикливались (правило 9, T111f5b3-2).</summary>
        private IRecordCardActions Card => cardFactory();
        private IAttemptActions Attempt => attemptFactory();
        private IMediaActions Media => mediaFactory();

        public ViewsFeature(IViewsHost host, ISecondSceneView secondScene, IViewsView game, IViewsPreGameView preGame,
            Func<IRecordCardActions> card, Func<IAttemptActions> attempt, Func<IMediaActions> media)
        {
            this.host = host;
            this.game = game;
            this.preGame = preGame;
            this.cardFactory = card;
            this.attemptFactory = attempt;
            this.mediaFactory = media;
            ring = new AngleRing(host, game, SwitchAngle);
            secondView = new SecondViewController(host, secondScene, media); // вид второго вида окно передаёт дальше (правило 9, T112s-c6b)
            cardView = new CardViewController(host, preGame, secondView, card, SwitchAngle);
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3-2): методы
        // остаются internal, члены поверхности ведут к ним. ---
        List<int> IViewsActions.CardViewCameras() => CardViewCameras();

        int IViewsActions.CameraNumber(string? camera) => CameraNumber(camera);

        void IViewsActions.UpdateCardViewCamera() => UpdateCardViewCamera();

        void IViewsActions.PopulateAngles(string? videoPath) => PopulateAngles(videoPath);

        void IViewsActions.ApplySecondViewSource() => ApplySecondViewSource();

        // --- Поверхность окна: общее состояние и члены вне области. Имена шимов — как поля окна,
        // чтобы перенесённые тела остались слово в слово (шаблон выноса фичи, п. 3); члены
        // поверхности — в PascalCase (T111f5b2).
        private void ClosePauseCameraScreens() => Attempt.ClosePauseCameraScreens();
        private void SetStatus(string text) => Card.SetStatus(text);
        private void StyleRingButton(Button button, bool selected) => ring.StyleRingButton(button, selected);

        // --- Состояние ракурсов (правило 10, T111f8z): живёт в вынесенных частях — текущий
        // ракурс в кольце (AngleRing.CurrentCamera), число ракурсов и второй ракурс во втором
        // виде (SecondViewController). Доступ окна и тестов — прежние свойства фичи. ---
        internal string? CurrentCamera { get => ring.CurrentCamera; set => ring.CurrentCamera = value; }
        internal int ViewCount => secondView.ViewCount; // запись числа ракурсов только через SetViewCount: установщик снят (T112a8-b, В8)
        internal string SecondViewCamera { get => secondView.SecondViewCamera; set => secondView.SecondViewCamera = value; }
        internal double ZoomValue => zoomFactor;

        // --- Явная реализация узкой поверхности чтения (правило 9 шаблона выноса). ---
        string? IViewsActions.CurrentCamera => ring.CurrentCamera;
        int IViewsActions.ViewCount => secondView.ViewCount;
        string IViewsActions.SecondViewCamera => secondView.SecondViewCamera;
        double IViewsActions.ZoomValue => zoomFactor;

        // --- Пересыльщики к вынесенным частям: имена и сигнатуры членов фичи прежние
        // (T111f8sl1), их зовут окно, чужие фичи, Regression и тесты. ---
        internal void UpdateSecondView() => secondView.UpdateSecondView();
        internal void ApplySecondViewSource() => secondView.ApplySecondViewSource();
        internal void SetViewCount(int count) => secondView.SetViewCount(count);
        internal void PopulateAngles(string? videoPath) => ring.PopulateAngles(videoPath);
        internal string AngleButtonLabel(string cam) => CameraCodes.AngleButtonLabel(cam, uiMode);
        internal static double YawRad(string cam) => CameraCodes.YawRad(cam);
        internal static int CameraNumber(string? camera) => CameraCodes.CameraNumber(camera);
        internal bool AngleAvailable(string cam) => CameraCodes.AngleAvailable(cam, videoOk, currentVideoFile);
        internal List<int> CardViewCameras() => cardView.CardViewCameras();
        internal void UpdateCardViewCamera() => cardView.UpdateCardViewCamera();
        internal void PickCardView(int number) => cardView.PickCardView(number);
        internal void SetViewsCount(int count) => cardView.SetViewsCount(count);
        internal void PickSecondView(int number) => cardView.PickSecondView(number);
        internal void VoiceViewAngle(int number) => cardView.VoiceViewAngle(number);

        // --- Хост-шимы перенесённых тел (SwitchAngle, AngleAvailable, OnZoomChanged) ---
        private string? currentCamera { get => ring.CurrentCamera; set => ring.CurrentCamera = value; }
        private bool videoOk => host.VideoOk;
        private bool mediaOk => host.MediaOk;
        private bool paused => host.Paused;
        private string? viewCamera { get => host.ViewCamera; set => host.ViewCamera = value; }
        private string? currentVideoFile { get => host.CurrentVideoFile; set => host.CurrentVideoFile = value; }
        private ICarrierView media => host.Media; // вид носителя окна (T112s-c6d)
        private List<Button> ringButtons => host.RingButtons;
        private bool switchingCamera { get => host.SwitchingCamera; set => host.SwitchingCamera = value; }
        private bool pendingResume { get => host.PendingResume; set => host.PendingResume = value; }
        private TimeSpan? pendingRestore { get => host.PendingRestore; set => host.PendingRestore = value; }
        private DateTime restartClockGuardUtc { get => host.RestartClockGuardUtc; set => host.RestartClockGuardUtc = value; }
        private UiMode uiMode => host.UiMode;

        /// <summary>
        /// Переключение ракурса (S13, S19): одна кнопка меняет видео и камеру 3D-сцены; позиция и состояние
        /// паузы сохраняются и восстанавливаются в MediaOpened, призраки идут по тем же часам без рывка.
        /// </summary>
        internal void SwitchAngle(string cam)
        {
            if (string.IsNullOrEmpty(cam))
            {
                return;
            }

            if (!videoOk)
            {
                // запись без видео (T108b, specs/player/catalog.md, раздел 13): меняются только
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
                game.SetGhostCameraYaw(YawRad(cam));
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
            var code = CarrierFiles.CameraCode(name);
            if (code == null)
            {
                return;
            }

            if (code == cam) // код открытого файла равен currentCamera (PopulateAngles)
            {
                // замечание первого контура T108b: выбор текущего положения закрывает экраны (S55, T109le)
                ClosePauseCameraScreens();
                return;
            }

            var newPathName = CarrierFiles.WithCameraCode(name, cam);
            if (!CarrierFiles.ViewFileExists(currentVideoFile, newPathName))
            {
                return;
            }

            var newPath = Path.Combine(Path.GetDirectoryName(currentVideoFile)!, newPathName);

            // Позицию и намерение «играть или пауза» сохраняет первая смена цепочки (T112y-b2):
            // пока предыдущая смена не доведена до восстановления (слот занят), повторная смена
            // меняет источник, но не перезаписывает слот чтением уже переоткрывающегося носителя
            // (его позиция сброшена); позиция читается только у открытого носителя
            if (!pendingRestore.HasValue)
            {
                pendingRestore = mediaOk ? media.Position : TimeSpan.Zero;
                pendingResume = !paused;
            }

            switchingCamera = true;
            restartClockGuardUtc = DateTime.MinValue; // смена ракурса после «Сначала» (T106h): её восстановление позиции — не скачок переоткрытия
            currentVideoFile = newPath;
            currentCamera = cam;
            viewCamera = cam; // выбор игрока следует за камерой открытого файла (раздел 13, T108b)
            game.SetCamera(currentCamera, uiMode == UiMode.Game);
            ClosePauseCameraScreens(); // выбор ракурса закрывает экраны ракурсов (S55, T109le)
            game.SetGhostCameraYaw(YawRad(cam)); // сцена поворачивается вместе с видео
            foreach (var b in ringButtons)
            {
                StyleRingButton(b, (string)b.Tag == cam);
            }

            media.Open(new Uri(newPath)); // открытие операцией вида (T112s-c6d)
            if (pendingResume)
            {
                media.Play();
            }

            SetStatus("Ракурс " + cam + ", позиция " + pendingRestore.Value.TotalSeconds.ToString("0.0", CultureInfo.InvariantCulture) + " с сохраняется...");
        }


        /// <summary>
        /// Кадр (S21, S19, T12; T111f12c): значение кадра — множитель поверх авто-зума — хранит
        /// фича (поле zoomFactor); вход — единственный способ смены OnZoomChanged(значение) по
        /// сценарию S4 (specs/player/values-owner-change.md): ползок «Кадр» отладочной панели,
        /// ползок «Кадр» игрового экрана и стартовое значение из ключей запуска --zoom; оба
        /// ползка передают своё значение аргументом одной пересылки окна (MainWindow.Views.cs),
        /// подписки ползков — WindowViewParts и WindowChromeSetup. Значение округляется до 0,1
        /// и зажимается в 1..3, затем
        /// показывается через хост (ползок и подпись) и игровой ползок; повторный вызов с тем
        /// же значением ничего не делает — так гасится эхо события ползка после показа. До
        /// обеих половин значение доходит через тик — UpdateVideoFrame применяет его к видео
        /// и с тем же значением кормит сцену (S26).
        /// </summary>
        internal void OnZoomChanged(double value)
        {
            var v = Math.Round(value, 1);
            if (v < 1.0)
            {
                v = 1.0;
            }

            if (v > 3.0)
            {
                v = 3.0;
            }

            if (v == zoomFactor)
            {
                return;
            }

            zoomFactor = v;
            host.ShowZoom(v, "x" + v.ToString("0.0", CultureInfo.InvariantCulture) + " × авто");
            game.SetZoom(v);
            // видео-зум здесь не ставится: итог z = zAuto * слайдер применяется на тике
        }
    }
}
