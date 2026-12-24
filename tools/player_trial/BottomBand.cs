// Нижняя полоса HUD игрового экрана (S52) — подвид вида GameChrome (T111f8m,
// specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): кнопки нижней
// строки (плей/рестарт, «Старт», «Остановить показ»), сегменты скорости, кнопка ракурса;
// в центре — дорожка времени (подвид ProgressTrack), справа — ползунок кадра (подвид
// ZoomControl). Построение (бывший GameChrome.BuildBottom) и сеттеры SetPlaying,
// SetSpeed — здесь; правило видимости полосы UpdateBottomVisibility читает у вида
// состояние меню паузы и итоговой карточки функциями связи. Кнопки объявляют команды
// сами (T111f5d2p): мышь и жест ведёт таблица переходов; событие остаётся только у
// сегментов скорости (SpeedSelected, ползунок — не кнопка команды).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Нижняя полоса HUD (S52; T111f8m): плей/рестарт, «Старт», «Остановить
    /// показ», сегменты скорости, «Кадр» и кнопка ракурса. Дорожку времени строит подвид
    /// ProgressTrack, ползунок кадра — ZoomControl; их корни полоса ставит на прежние
    /// места. Видимость полосы ведёт UpdateBottomVisibility (T110y1b).</summary>
    internal sealed class BottomBand
    {
        /// <summary>Дорожка времени (подвид, T111f8m): построение и сеттер времени у неё.</summary>
        private readonly ProgressTrack progressTrack;

        /// <summary>Ползунок кадра (подвид, T111f8m): построение и сеттер у него.</summary>
        private readonly ZoomControl zoomControl;

        /// <summary>Состояние вида для правила видимости полосы (T111f8m): меню паузы
        /// запрошено, итоговая карточка показана.</summary>
        private readonly Func<bool> pauseMenuRequested;
        private readonly Func<bool> finalShown;

        /// <summary>Игровое оформление показано (правка первого контура T110y1b): последнее
        /// значение, переданное окном в UpdateBottomVisibility; нижняя полоса HUD видна только
        /// при нём и закрытом меню паузы. По умолчанию игра показана — как до правки.</summary>
        private bool _bottomGameUi = true;

        /// <summary>Корень полосы (бывшее свойство Bottom вида).</summary>
        private Grid root = null!;

        private Button _playButton = null!;
        private Button _previewStopButton = null!;
        private readonly List<(Button Button, double Speed)> _speedSegments = new List<(Button, double)>();
        private Button _cameraButton = null!;

        /// <summary>Выбор сегмента скорости: вид поднимает своё SpeedSelected.</summary>
        public event EventHandler<double>? SpeedSelected;

        /// <summary>T111f8m: связь с видом — подвиды дорожки и ползунка, состояние вида
        /// (меню паузы запрошено, итоговая карточка показана) для правила видимости.</summary>
        public BottomBand(ProgressTrack progressTrack, ZoomControl zoomControl,
            Func<bool> pauseMenuRequested, Func<bool> finalShown)
        {
            this.progressTrack = progressTrack;
            this.zoomControl = zoomControl;
            this.pauseMenuRequested = pauseMenuRequested;
            this.finalShown = finalShown;
        }

        /// <summary>Кнопка ракурса «◉» нижней полосы — для проверок регрессии (T96).</summary>
        public FrameworkElement CameraButtonElement => _cameraButton;

        /// <summary>Кнопка «Остановить показ» нижней полосы — для проверок регрессии (T109o2).</summary>
        public FrameworkElement PreviewStopButtonElement => _previewStopButton;

        /// <summary>Последнее значение «игровое оформление показано» (T110y1b): вид зовёт
        /// UpdateBottomVisibility повторно с ним при смене меню паузы и итогов.</summary>
        public bool GameUiShown => _bottomGameUi;

        /// <summary>Play-кнопка — для безоконных тестов подвида (T111f8m).</summary>
        internal FrameworkElement PlayButtonElement => _playButton;

        /// <summary>Сегменты скорости с их значениями — для безоконных тестов подвида (T111f8m).</summary>
        internal IReadOnlyList<(Button Button, double Speed)> SpeedSegments => _speedSegments;

        /// <summary>Построение нижней полосы (бывший GameChrome.BuildBottom): слева плей/
        /// рестарт и «Старт», в центре дорожка времени (ProgressTrack), справа сегменты
        /// скорости, «Кадр» (ZoomControl) и кнопка ракурса; корень помечен «no-gesture» —
        /// полосы HUD вне жестов (S148 trial-layout-gesture.md).</summary>
        public FrameworkElement Build()
        {
            var bottom = new Grid
            {
                Height = 88,
                Margin = new Thickness(16, 6, 16, 12),
            };
            bottom.Tag = "no-gesture"; // полосы HUD вне жестов (S148 trial-layout-gesture.md) — см. BuildTop
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Слева: плей/пауза, рестарт, старт попытки. Команду объявляет кнопка (T111f5d2p):
            // мышь и жест ведёт таблица переходов (PointerInput, GestureInput), своего
            // обработчика нет — иначе команда подалась бы дважды.
            _playButton = GameStyle.MakeRoundButton("⏸");
            _playButton.ToolTip = "Пауза (Space)";
            FlowDecl.SetKind(_playButton, CommandKind.Press);
            FlowDecl.SetTarget(_playButton, Targets.PlayPause); // пауза позой откатывает (S102)

            var restartButton = GameStyle.MakeRoundButton("⟳");
            restartButton.ToolTip = "Сначала (R)";
            restartButton.Margin = new Thickness(8, 0, 0, 0);
            FlowDecl.SetKind(restartButton, CommandKind.Restart); // без цели, как GameChrome.NoButton.cs

            var attemptButton = GameStyle.MakePrimaryButton("Старт", 110);
            attemptButton.Margin = new Thickness(16, 0, 0, 0);
            FlowDecl.SetKind(attemptButton, CommandKind.Start); // без цели

            // «Остановить показ» (S106, trial-dance-flow.md, T109o2): кнопка нижней полосы —
            // мышь и клавиатура, без цели жеста (полосы HUD вне жестов, S148 trial-layout-gesture.md);
            // видна только в режиме показа (SetPreview)
            _previewStopButton = GameStyle.MakeSecondaryButton("Остановить показ", 170);
            _previewStopButton.Margin = new Thickness(16, 0, 0, 0);
            _previewStopButton.Visibility = Visibility.Collapsed;
            FlowDecl.SetKind(_previewStopButton, CommandKind.Press);
            FlowDecl.SetTarget(_previewStopButton, Targets.StopPreview);

            var playStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            playStack.Children.Add(_playButton);
            playStack.Children.Add(restartButton);
            playStack.Children.Add(attemptButton);
            playStack.Children.Add(_previewStopButton);
            Grid.SetColumn(playStack, 0);
            bottom.Children.Add(playStack);

            // В центре: таймер и дорожка прогресса (подвид ProgressTrack, T111f8m) —
            // построение у подвида, сюда — размещение на прежнем месте.
            var timerPlate = progressTrack.Build();
            Grid.SetColumn(timerPlate, 1);
            bottom.Children.Add(timerPlate);

            // Справа: сегменты скорости, «Кадр» (подвид ZoomControl, T111f8m), кнопка ракурса.
            var segmentPlate = GameStyle.MakePlate();
            segmentPlate.Padding = new Thickness(4);
            var segmentStack = new StackPanel { Orientation = Orientation.Horizontal };
            foreach (var (text, speed) in GameChrome.SpeedSteps)
            {
                var segment = GameStyle.MakeSegmentButton(text);
                segment.Margin = new Thickness(2);
                GameStyle.SetSegmentSelected(segment, selected: false);
                double segmentSpeed = speed;
                segment.Click += (sender, e) => SpeedSelected?.Invoke(this, segmentSpeed);
                _speedSegments.Add((segment, segmentSpeed));
                segmentStack.Children.Add(segment);
            }

            segmentPlate.Child = segmentStack;

            var zoomPlate = zoomControl.Build();

            var cameraButton = _cameraButton = GameStyle.MakeRoundButton("◉");
            cameraButton.ToolTip = "Ракурс";
            cameraButton.Margin = new Thickness(8, 0, 0, 0);
            cameraButton.VerticalAlignment = VerticalAlignment.Center;
            cameraButton.Tag = "no-gesture"; // полосы HUD вне жестов (S148): ракурс на паузе — кнопка меню паузы
            FlowDecl.SetKind(cameraButton, CommandKind.Press);
            FlowDecl.SetTarget(cameraButton, Targets.PauseCameraScreen);

            var rightStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            rightStack.Children.Add(segmentPlate);
            rightStack.Children.Add(zoomPlate);
            rightStack.Children.Add(cameraButton);
            Grid.SetColumn(rightStack, 2);
            bottom.Children.Add(rightStack);

            root = bottom;
            return bottom;
        }

        /// <summary>Глиф play-кнопки: «⏸» при воспроизведении, иначе «▶»; подсказка меняется вместе с глифом.</summary>
        public void SetPlaying(bool playing)
        {
            if (_playButton.Tag is TextBlock glyph)
            {
                glyph.Text = playing ? "⏸" : "▶";
            }

            _playButton.ToolTip = playing ? "Пауза (Space)" : "Продолжить (Space)";
        }

        /// <summary>Отметить выбранный сегмент скорости (допуск 0.01).</summary>
        public void SetSpeed(double speed)
        {
            foreach (var (button, segmentSpeed) in _speedSegments)
            {
                GameStyle.SetSegmentSelected(button, Math.Abs(segmentSpeed - speed) <= 0.01);
            }
        }

        /// <summary>Кнопка «Остановить показ» (S106, T109o2): видна только в режиме показа —
        /// прежде строка метода вида SetPreview, теперь подвид (T111f8m).</summary>
        public void SetPreviewStopVisible(bool on)
        {
            _previewStopButton.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>Видимость нижней полосы HUD одним правилом (правка первого контура
        /// T110y1b): полоса видна, когда игровое оформление показано, меню паузы закрыто
        /// и итоговая карточка не показана (S151, T110y4). Прежде метод вида — состояние
        /// меню паузы и итогов читается функциями связи (T111f8m).</summary>
        public void UpdateBottomVisibility(bool gameUiShown)
        {
            _bottomGameUi = gameUiShown;
            root.Visibility = gameUiShown && !pauseMenuRequested() && !finalShown()
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }
}
