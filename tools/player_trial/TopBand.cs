// Верхняя полоса HUD игрового экрана (S52) — подвид вида GameChrome (T111f8m,
// specs/player/trial-architecture.md, задача T111f8 «Размеры файлов»): название трека,
// надпись ракурса, плашка оценки «Совпадение» (значение и пояснение), «К трекам»
// и отладка. Построение (бывший GameChrome.BuildTop) и сеттеры SetTrack, SetCamera,
// SetScore — здесь; правило видимости плашки — UpdateScorePlate, флаги режимов
// «вдвоём» и «Показ» — тоже здесь. Вид GameChrome связывает подвид с окном тонкими
// пересылками и поднимает его события DebugClick и BackClick своим подписчикам —
// внешняя поверхность GameChrome не меняется. Кнопку «Нет» в шапку ставит частица
// GameChrome.NoButton.cs на стороне вида, сразу после Build.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>Верхняя полоса HUD (S52; T111f8m): название трека, надпись ракурса, плашка
    /// оценки «Совпадение» (значение и пояснение), «К трекам» и отладка. Сеттеры — SetTrack,
    /// SetCamera, SetScore; видимость плашки ведёт UpdateScorePlate по режимам «вдвоём»
    /// (SetDuoScreen) и «Показ» (SetPreview), которые зовёт вид.</summary>
    internal sealed class TopBand
    {
        private TextBlock _title = null!;
        private TextBlock _camera = null!;
        private TextBlock _scoreValue = null!;
        private TextBlock _scoreDetail = null!;

        /// <summary>Плашка «Совпадение» шапки (S6): в игре вдвоём скрыта — проценты только
        /// над зонами (trial-duel, S6, T107f); в одиночной игре и на экранах до трека видна.</summary>
        private Border _scorePlate = null!;

        /// <summary>Игровой экран вдвоём (trial-duel, S6, T107f): плашка «Совпадение» скрыта.</summary>
        private bool _duoScreen;

        /// <summary>Идёт режим показа (S106, T109o2): ведёт плашку «Совпадение».</summary>
        private bool _previewOn;

        /// <summary>Кнопка отладки «⚙» шапки: клик вид поднимает своим подписчикам.</summary>
        public event EventHandler? DebugClick;

        /// <summary>Кнопка «К трекам» в шапке (specs/player/trial-pre-game.md, S66, T70): назад к библиотеке.</summary>
        public event EventHandler? BackClick;

        /// <summary>Плашка «Совпадение» шапки — для проверок регрессии (T107f).</summary>
        public FrameworkElement ScorePlateElement => _scorePlate;

        /// <summary>Текст «Ракурс —» верхней полосы — для проверок регрессии (T96).</summary>
        public FrameworkElement CameraTextElement => _camera;

        /// <summary>Текст названия трека верхней полосы — для проверок регрессии (T98c).</summary>
        public FrameworkElement TrackTextElement => _title;

        /// <summary>Значение оценки «NN%» — для безоконных тестов подвида (T111f8m).</summary>
        internal FrameworkElement ScoreValueElement => _scoreValue;

        /// <summary>Пояснение оценки («итог … · ошибки …») — для безоконных тестов подвида (T111f8m).</summary>
        internal FrameworkElement ScoreDetailElement => _scoreDetail;

        /// <summary>Построение верхней полосы (бывший GameChrome.BuildTop): колонка названия
        /// и колонка оценки с «К трекам» и отладкой; корень помечен «no-gesture» — полосы HUD
        /// вне жестов (S148 trial-layout-gesture.md). Кнопку «Нет» в шапку ставит вид сразу
        /// после Build.</summary>
        public FrameworkElement Build()
        {
            var top = new Grid
            {
                Height = 64,
                Margin = new Thickness(16, 12, 16, 6),
            };
            // Полосы HUD вне жестов (S148 trial-layout-gesture.md, trial-dance-flow.md): остаются
            // видимыми и кликаются мышью и клавиатурой, целей жеста в них нет — жест на паузе
            // работает только с кнопками меню паузы.
            top.Tag = "no-gesture";
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Слева: название трека и ракурс.
            _title = GameStyle.MakeText("—", 18, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _camera = GameStyle.MakeText("Ракурс —", 13, GameStyle.Solid(GameStyle.DimColor));
            var titleStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            titleStack.Children.Add(_title);
            titleStack.Children.Add(_camera);
            var titlePlate = GameStyle.MakePlate();
            titlePlate.Padding = new Thickness(16, 8, 16, 8);
            titlePlate.Child = titleStack;
            Grid.SetColumn(titlePlate, 0);
            top.Children.Add(titlePlate);

            // Справа: панель оценки (горизонтальная: подписи слева, число справа) и кнопка отладки.
            _scoreValue = GameStyle.MakeText("—", 44, GameStyle.Solid(GameStyle.ScoreColor));
            _scoreValue.FontWeight = FontWeights.Bold;
            _scoreValue.VerticalAlignment = VerticalAlignment.Center;
            _scoreValue.Margin = new Thickness(16, 0, 0, 0);
            _scoreValue.MinWidth = 96;
            _scoreValue.TextAlignment = TextAlignment.Right;
            _scoreDetail = GameStyle.MakeText("нужен сенсор", 13, GameStyle.Solid(GameStyle.DimColor));

            var scoreLabels = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            scoreLabels.Children.Add(GameStyle.MakeText("Совпадение", 12, GameStyle.Solid(GameStyle.DimColor)));
            scoreLabels.Children.Add(_scoreDetail);

            var scoreGrid = new Grid();
            scoreGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            scoreGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(scoreLabels, 0);
            Grid.SetColumn(_scoreValue, 1);
            scoreGrid.Children.Add(scoreLabels);
            scoreGrid.Children.Add(_scoreValue);

            var scorePlate = GameStyle.MakePlate();
            scorePlate.Padding = new Thickness(16, 8, 16, 8);
            scorePlate.VerticalAlignment = VerticalAlignment.Center;
            scorePlate.Child = scoreGrid;
            _scorePlate = scorePlate;

            var debugButton = GameStyle.MakeRoundButton("⚙", 40);
            debugButton.ToolTip = "Отладка (F4)";
            debugButton.Margin = new Thickness(8, 0, 0, 0);
            debugButton.VerticalAlignment = VerticalAlignment.Center;
            debugButton.Click += (sender, e) => DebugClick?.Invoke(this, EventArgs.Empty);
            debugButton.Tag = "no-gesture"; // отладка жестом не открывается (S72, S77)

            // «К трекам» (specs/player/trial-pre-game.md, S66, T70): назад к библиотеке, слева от шестерёнки
            var backButton = GameStyle.MakeSecondaryButton("К трекам", 130);
            backButton.VerticalAlignment = VerticalAlignment.Center;
            backButton.Margin = new Thickness(0, 0, 8, 0);
            backButton.Click += (sender, e) => BackClick?.Invoke(this, EventArgs.Empty);

            var rightStack = new StackPanel { Orientation = Orientation.Horizontal };
            rightStack.Children.Add(scorePlate);
            rightStack.Children.Add(backButton);
            rightStack.Children.Add(debugButton);
            Grid.SetColumn(rightStack, 2);
            top.Children.Add(rightStack);

            return top;
        }

        /// <summary>Название трека: «LO · базовый · mLO5».</summary>
        public void SetTrack(string title)
        {
            _title.Text = title;
        }

        /// <summary>Ракурс (specs/player/trial-labels.md, раздел 3): в игре «Ракурс 5», в отладке «Ракурс c05».</summary>
        public void SetCamera(string camera, bool gameForm)
        {
            _camera.Text = "Ракурс " + (gameForm && int.TryParse(camera.TrimStart('c'), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)
                ? number.ToString(CultureInfo.InvariantCulture)
                : camera);
        }

        /// <summary>Оценка: число «NN%» и подстрока «итог N% · ошибки E» или прочерк.</summary>
        public void SetScore(bool hasScore, double running01, double total01, int errors)
        {
            if (hasScore)
            {
                _scoreValue.Text = Math.Round(running01 * 100).ToString(CultureInfo.InvariantCulture) + "%";
                _scoreDetail.Text = "итог " + Math.Round(total01 * 100).ToString(CultureInfo.InvariantCulture)
                    + "% · ошибки " + errors.ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                _scoreValue.Text = "—";
                _scoreDetail.Text = "нужен сенсор";
            }
        }

        /// <summary>Игра вдвоём на экране (trial-duel, S6, T107f): плашка «Совпадение» шапки
        /// скрыта — проценты только над зонами; в одиночной игре и на экранах до трека видна.
        /// Прежде метод вида SetDuoScreen — тело перенесено в подвид (T111f8m).</summary>
        public void SetDuoScreen(bool duoOn)
        {
            _duoScreen = duoOn;
            UpdateScorePlate();
        }

        /// <summary>Режим показа (S106, trial-dance-flow.md, T109o2): плашка «Совпадение»
        /// скрыта — оценка в показе не считается; вместе с вдвоём (SetDuoScreen) через
        /// UpdateScorePlate. Надпись «Показ» и кнопку «Остановить показ» ведёт вид и
        /// BottomBand (T111f8m).</summary>
        public void SetPreview(bool on)
        {
            _previewOn = on;
            UpdateScorePlate();
        }

        /// <summary>Плашка «Совпадение» (S6, S106): скрыта вдвоём и в режиме показа.</summary>
        private void UpdateScorePlate()
        {
            _scorePlate.Visibility = _duoScreen || _previewOn ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
