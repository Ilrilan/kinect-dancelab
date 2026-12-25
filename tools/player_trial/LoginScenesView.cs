// T111f8pg4: сетка экрана входа и панели сцен — подвид PreGameChrome: построение перенесено
// из конструктора класса слово в слово (строки и колонки экрана, панели «Эталон» и «Вы»
// с рамками, подписями и невидимым эталоном, сцена входа вдвоём из трёх холстов в рамке);
// родитель loginScreen приходит параметром, помощники класса MakeLoginSceneCanvas,
// BuildLoginUserSceneHost и MakeLoginScenePanel — делегатами (панель и подпись — кортежем).
// Подписка loginScreen.SizeChanged остаётся в классе (T111f8sa). Спека:
// specs/player/trial-pre-game.md (S58, S59, S63, S122, T110g), specs/player/trial-duel.md
// (раздел 4, T107c).

using System;
using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>
    /// Сетка экрана входа и панели сцен (S58, S122, T110g) — подвид PreGameChrome (T111f8pg4):
    /// шесть строк и три колонки экрана входа, панели «Эталон» и «Вы» по краям колонок,
    /// сцена входа вдвоём в левой колонке; окно держит переходники с прежними именами,
    /// типами и доступностью.
    /// </summary>
    internal sealed class LoginScenesView
    {
        private GhostCanvas _leaderScene = null!;
        private readonly GhostCanvas _userScene;
        private Border _leaderFrame = null!;
        private Border _userFrame = null!;
        private StackPanel _leaderPanel = null!;
        private StackPanel _userPanel = null!;
        private TextBlock _leaderLabel = null!;
        private TextBlock _userLabel = null!;
        private GhostCanvas _duoLeft = null!;
        private GhostCanvas _duoCenter = null!;
        private GhostCanvas _duoRight = null!;
        private Border _duoSceneFrame = null!;

        /// <summary>Построение сетки экрана входа и панелей сцен: код перенесён слово в слово,
        /// порядок детей экрана тот же. Холст панели «Вы» приходит полем класса: его читает
        /// делегат BuildLoginUserSceneHost прямо при построении подвида (T111f8pg1).</summary>
        public LoginScenesView(Grid loginScreen, GhostCanvas userScene, Func<GhostCanvas> makeSceneCanvas,
            Func<Grid> buildUserSceneHost, Func<string, Border, (StackPanel Panel, TextBlock Label)> makeScenePanel)
        {
            _userScene = userScene;
            // экран входа (specs/player/trial-pre-game.md, S58, S59, S63, S122, T110g): три колонки —
            // панель «Эталон» (ширина по холсту), блок состояния, панель «Вы» (ширина по холсту):
            // эталон и силуэт человека в разных частях экрана и не накладываются (владелец, 19.12.2026).
            // Строки как у корневой сетки («Считалка», T109lm): панели и блок входа ниже шапки —
            // заголовок «Вход» и плашки шапки больше не наезжают на блок входа
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(17, GridUnitType.Star) });
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(10, GridUnitType.Star) });
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25, GridUnitType.Star) });
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(10, GridUnitType.Star) });
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25, GridUnitType.Star) });
            loginScreen.RowDefinitions.Add(new RowDefinition { Height = new GridLength(13, GridUnitType.Star) });
            loginScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            loginScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            loginScreen.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            BuildSoloPanels(loginScreen, makeSceneCanvas, buildUserSceneHost, makeScenePanel);
            BuildDuoScene(loginScreen);
        }

        /// <summary>Панели входа в одиночку (S122, T110g): два холста, рамки и подписи;
        /// расстановка по колонкам 0 и 2, рядам 1 с охватом 5 (T109lm).</summary>
        private void BuildSoloPanels(Grid loginScreen, Func<GhostCanvas> makeSceneCanvas,
            Func<Grid> buildUserSceneHost, Func<string, Border, (StackPanel Panel, TextBlock Label)> makeScenePanel)
        {
            // панели входа (S122, T110g): два GhostCanvas без пола, сетки, подписей и стрелки
            // направления, оба с настройками прежней сцены 420 на 520 (S63, T72a); вид задаёт
            // SetRitualScene. У обоих UserAtReferenceRoot (S123): фигура человека рисуется у корня
            // эталона; в панели «Вы» эталон невидим (ReferenceOpacity 0) и задаёт только камеру.
            // Ширину панелей ведёт UpdateLoginPanelSizes: на 1320 они меньше 420, чтобы блок
            // состояния остался не уже 440 (S122)
            _leaderScene = makeSceneCanvas();
            _userScene.ReferenceOpacity = 0;
            _leaderFrame = new Border
            {
                // рамка по размеру сцены, а не на всю высоту колонки (T72b)
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(12),
                Child = _leaderScene,
            };
            _userFrame = new Border
            {
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(12),
                Child = buildUserSceneHost(),
            };
            (_leaderPanel, _leaderLabel) = makeScenePanel("Эталон", _leaderFrame);
            (_userPanel, _userLabel) = makeScenePanel("Вы", _userFrame);
            foreach (var panel in new[] { _leaderPanel, _userPanel })
            {
                Grid.SetColumn(panel, panel == _leaderPanel ? 0 : 2);
                Grid.SetRow(panel, 1); // ниже шапки (T109lm): строки 2-6 входа
                Grid.SetRowSpan(panel, 5);
                loginScreen.Children.Add(panel);
            }
        }

        /// <summary>Сцена входа вдвоём (trial-duel, раздел 4, T107c): три холста в локальной
        /// сетке, рамка в колонке сцены; скрыта до входа вдвоём.</summary>
        private void BuildDuoScene(Grid loginScreen)
        {
            // сцена входа вдвоём (specs/player/trial-duel.md, раздел 4, T107c): силуэт человека слева,
            // призрак-руководитель в центре, силуэт человека справа; вид задаёт SetRitualSceneDuo.
            // Ширины 180/240/180 (итог 600 с полями 12 — внутри колонки сцены при окне 1265,
            // T107c2): рамка и все три фигуры целиком в левой колонке
            _duoLeft = new GhostCanvas
            {
                Width = 180,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            _duoCenter = new GhostCanvas
            {
                Width = 240,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            _duoRight = new GhostCanvas
            {
                Width = 180,
                Height = 520,
                ShowLabels = false,
                ShowFloor = false,
                ShowDirectionArrow = false,
                CameraYawRad = 0,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
            };
            _duoLeft.SetLengths(GhostLengths.FromLeg(0.85));
            _duoLeft.SetGroundShift(0);
            _duoCenter.SetLengths(GhostLengths.FromLeg(0.85));
            _duoCenter.SetGroundShift(0);
            _duoRight.SetLengths(GhostLengths.FromLeg(0.85));
            _duoRight.SetGroundShift(0);
            var duoSceneRow = new Grid { Width = 600, Height = 520 };
            duoSceneRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(180) });
            duoSceneRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(240) });
            duoSceneRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(180) });
            Grid.SetColumn(_duoLeft, 0);
            duoSceneRow.Children.Add(_duoLeft);
            Grid.SetColumn(_duoCenter, 1);
            duoSceneRow.Children.Add(_duoCenter);
            Grid.SetColumn(_duoRight, 2);
            duoSceneRow.Children.Add(_duoRight);
            _duoSceneFrame = new Border
            {
                BorderBrush = GameStyle.Solid(GameStyle.PanelBorder),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Margin = new Thickness(12),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = duoSceneRow,
                Visibility = Visibility.Collapsed,
            };
            Grid.SetColumn(_duoSceneFrame, 0); // рамка только в колонке сцены (T110g2, S122):
            // Auto-колонка 0 получает ширину сцены вдвоём, и блок состояния в средней колонке
            // встаёт правее рамки, не наезжая на сцену; при одиночном входе рамка скрыта и
            // колонки ведут себя как прежде — ширины задаёт UpdateLoginPanelSizes
            Grid.SetRow(_duoSceneFrame, 1); // ниже шапки (T109lm), как одиночная сцена
            Grid.SetRowSpan(_duoSceneFrame, 5);
            loginScreen.Children.Add(_duoSceneFrame);
        }

        /// <summary>Холст панели «Эталон» (S122, T110g).</summary>
        public GhostCanvas LeaderScene => _leaderScene;

        /// <summary>Рамка панели «Эталон» (T72b).</summary>
        public Border LeaderFrame => _leaderFrame;

        /// <summary>Рамка панели «Вы» (T72b).</summary>
        public Border UserFrame => _userFrame;

        /// <summary>Панель «Эталон»: подпись над рамкой (S122, T110g).</summary>
        public StackPanel LeaderPanel => _leaderPanel;

        /// <summary>Панель «Вы»: подпись над рамкой (S122, T110g).</summary>
        public StackPanel UserPanel => _userPanel;

        /// <summary>Подпись панели «Эталон» (S122, T110g2).</summary>
        public TextBlock LeaderLabel => _leaderLabel;

        /// <summary>Подпись панели «Вы» (S122, T110g2).</summary>
        public TextBlock UserLabel => _userLabel;

        /// <summary>Холст силуэта человека слева (trial-duel, раздел 4, T107c).</summary>
        public GhostCanvas DuoLeft => _duoLeft;

        /// <summary>Холст призрака-руководителя в центре (T107c).</summary>
        public GhostCanvas DuoCenter => _duoCenter;

        /// <summary>Холст силуэта человека справа (T107c).</summary>
        public GhostCanvas DuoRight => _duoRight;

        /// <summary>Рамка сцены входа вдвоём: скрыта до входа вдвоём (T107c).</summary>
        public Border DuoSceneFrame => _duoSceneFrame;
    }
}
