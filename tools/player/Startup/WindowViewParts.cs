using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Сборка вида главного окна и подписки игровых экранов (T111f8mw2): куски конструктора
    /// MainWindow «сборка» (трансформы видео, speedMedia, призрак, второй вид, подложка HUD,
    /// табло отсчёта, итоговый экран, панель сенсора, экран вдвоём, корневые панели) и
    /// «подписки игрового экрана и финала, --mode scene, строка состояния» вынесены слово
    /// в слово; обращения к членам окна идут через window.
    /// </summary>
    internal static class WindowViewParts
    {
        // зум кадра видео (S21, T12) + следящая панорама videoPan (горизонталь и вертикаль,
        // ведётся на тике по root2d из cams.json): центр трансформа (0.5, 0.5), панорама
        // доминирует над якорем. Вылезшие края срезает панель — у Grid ClipToBounds по
        // умолчанию false, включаем явно
        internal static void BuildVideo(MainWindow window)
        {
            window.media.RenderTransformOrigin = new Point(0.5, 0.5);
            var videoTransform = new TransformGroup();
            videoTransform.Children.Add(window.videoZoom);
            videoTransform.Children.Add(window.videoPan);
            window.media.RenderTransform = videoTransform;
            window.videoPanel.Children.Add(window.media);

            // второй элемент воспроизведения (T106b): свёрнутый сосед носителя в той же панели —
            // вне визуального дерева MediaElement файл не открывает (проверено прогоном 18.12.2026)
            window.videoPanel.Children.Add(window.speedMedia);

            window.ghostPanel.Children.Add(window.ghost);

            // второй вид эталона (S131-S133, S1, T109zb, T109ze-a): окно в правом нижнем углу
            // панели сцены — рамка из двух Auto-строк: сверху видео второй камеры (media2),
            // под ним вторая сцена с призраком эталона и человеком (secondGhost), обе части
            // во всю ширину; плюс подпись «Ракурс N». До countdownText и finalCard, чтобы
            // оверлеи отсчёта и итога остались поверх. Высоту частей размеряет UpdateSecondView
            var secondViewHost = new Grid { ClipToBounds = true };
            secondViewHost.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
            secondViewHost.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
            Grid.SetRow(window.media2, 0);
            Grid.SetRow(window.secondGhost, 1);
            secondViewHost.Children.Add(window.media2);
            secondViewHost.Children.Add(window.secondGhost);
            // слои игроков второй сцены парной игры (S6, T109ze-b): та же строка 1 поверх
            // secondGhost, без своей высоты — растягиваются по строке (размеряет UpdateSecondView);
            // до первого показа слои скрыты: видимость ставит только правило окна (T109ze-a7)
            window.secondUserLeft.Visibility = Visibility.Collapsed;
            window.secondUserRight.Visibility = Visibility.Collapsed;
            Grid.SetRow(window.secondUserLeft, 1);
            Grid.SetRow(window.secondUserRight, 1);
            secondViewHost.Children.Add(window.secondUserLeft);
            secondViewHost.Children.Add(window.secondUserRight);
            window.secondViewBorder.Child = secondViewHost;
            window.secondViewPanel.Children.Add(window.secondViewBorder);
            window.secondViewPanel.Children.Add(window.secondViewLabel);
            window.ghostPanel.Children.Add(window.secondViewPanel);

            // подложка получает текст HUD здесь: инициализатор поля не может ссылаться
            // на поле экземпляра hud
            window.hudPlate.Child = window.debugPanel.Hud;
            window.ghostPanel.Children.Add(window.hudPlate);
            window.ghostPanel.Children.Add(window.debugPanel.CountdownText);
        }

        // финальный экран (T20): карточка итогов в центре сцены призраков и сборка views —
        // подвид FinalScreenView (T111f8vw1); поле окна readonly, присваивание в конструкторе
        internal static FinalScreenView MakeFinal(MainWindow window)
        {
            return new FinalScreenView(WindowBrushes.Text, WindowBrushes.RingIdle, window.views, window.videoPanel, window.ghostPanel);
        }

        // панель сцены сенсора (S16) и подложка mainArea — подвид SensorPanelView (T111f8vw1);
        // поле окна readonly, присваивание в конструкторе
        internal static SensorPanelView MakeSensorPanel(MainWindow window)
        {
            return new SensorPanelView(WindowBrushes.Text, window.views, window.mainArea);
        }

        // игровой экран вдвоём (duel, S4, T107e) — подвид DuoScreenView (T111f8vw2);
        // поле окна readonly, присваивание в конструкторе
        internal static DuoScreenView MakeDuoScreen(MainWindow window)
        {
            return new DuoScreenView(window.views, window.mainArea, window.duoCenter, window.game);
        }

        internal static void BuildMainArea(MainWindow window)
        {
            window.mainArea.Children.Add(window.sensorPanel.SceneView);
            window.game.Overlay.Visibility = Visibility.Collapsed;
            window.mainArea.Children.Add(window.game.Overlay); // слой паузы, отсчёта и результатов над сценой (S54)
        }

        // игровое оформление (S52) и ступени окна — подвид HudShellView (T111f8vw2);
        // поле окна readonly, присваивание в конструкторе
        internal static HudShellView MakeHudShell(MainWindow window)
        {
            return new HudShellView(window.game, window.mainArea, window.shell, window.preGame.Root, window.gestureOverlay.Root, window.debugPanel.Bars, () => window.ApplyPlayArea());
        }

        internal static void FinishBuild(MainWindow window)
        {
            window.Content = window.hudShell.PlayAreaHost;
            window.preGame.DebugRequested += () => window.SetUiMode(UiMode.Debug);
        }

        internal static void SubscribeScreens(MainWindow window)
        {
            // Кнопки игрового экрана объявляют команды сами (T111f5d2p): мышь и жест ведёт
            // таблица переходов (PointerInput, GestureInput); кнопки скорости объявляют
            // команды сами тоже (T111f11c). Событиями остаются отладка (DebugClick, не
            // команда таблицы), кадр (ползунок) и затемнения экранов ракурсов (не кнопки,
            // PointerInput их не видит); жест по кнопке-цели зовёт тот же обработчик;
            // кнопки отладочной панели на ступени Play подают те же команды (B7b,
            // specs/player/architecture-change.md)
            window.game.DebugClick += (s, e) => window.SetUiMode(UiMode.Debug);
            // Отладочная панель (B7b): на ступени Play её кнопки подают те же команды с источником
            // Pointer; на экранах до игры зовут прежние методы окна до T111f4 (строки экранов до
            // игры в изменении автомата вне объёма)
            window.debugPanel.PlayButton.Click += (s, e) => { if (window.stage == Stage.Play) { window.userInput.Press(Targets.PlayPause, FlowSource.Pointer); } else { window.PlayOrResume(); } }; // пауза позой откатывает и тут (S102)
            window.debugPanel.RestartButton.Click += (s, e) => { if (window.stage == Stage.Play) { window.userInput.Submit(new FlowCommand(CommandKind.Restart, null, FlowSource.Pointer)); } else { window.RestartFromZero(viaStartGate: true); } }; // «Сначала» через ожидание позы (S104)
            window.debugPanel.AttemptButton.Click += (s, e) => { if (window.stage == Stage.Play) { window.userInput.Submit(new FlowCommand(CommandKind.Start, null, FlowSource.Pointer)); } else { window.StartAttempt(); } };
            window.final.FinalRetryButton.Click += (s, e) => { if (window.stage == Stage.Play) { window.userInput.Submit(new FlowCommand(CommandKind.Retry, null, FlowSource.Pointer)); } else { window.StartAttempt(); } }; // «Старт» с финала (T20) = попытка
            window.final.FinalCloseButton.Click += (s, e) => { if (window.stage == Stage.Play) { window.userInput.Submit(new FlowCommand(CommandKind.ToTracks, null, FlowSource.Pointer)); } else { window.HideFinalOverlay(); window.BackToLibrary(); } }; // тот же путь, что у игрового оформления
            window.game.ZoomSelected += (s, v) => window.OnZoomChanged(v); // игровой ползок кадра подаёт значение той же пересылкой окна, что ползок отладочной панели (T111f12d); записи в отладочный ползок из игры больше нет
            // Затемнения экранов ракурсов на паузе (S146, S148): клик по подложке — не кнопка,
            // PointerInput её не видит; окно подаёт команду через общий вход (T111f3b3)
            window.game.PauseScreensCloseClick += (s, e) => window.userInput.Press(Targets.PauseScreensClose, FlowSource.Pointer); // затемнение экрана положений (S148)
            window.game.PauseViewsCloseClick += (s, e) => window.userInput.Press(Targets.PauseViewsClose, FlowSource.Pointer); // затемнение «Ракурсов эталона» (S146)

            if (window.opts.Mode == "scene")
            {
                window.debugPanel.ModeBox.SelectedIndex = 1; // стартовый режим --mode scene (S16), сразу включает панель сцены
            }

            window.SetStatus("Загрузка...");
        }
    }
}
