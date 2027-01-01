// T111f8pg2: шапка экранов до игры — подвид PreGameChrome: построение перенесено из
// конструктора класса слово в слово (слева «‹ Назад», по центру хлебные крошки, справа
// правый ряд: микрофон, блок голоса, звук обучения, плашка профиля, отладка); родители
// root и header приходят параметрами. Подписки на события элементов остаются в классе
// (T111f8sa). Спека: specs/player/architecture.md (раздел «Виды»),
// specs/player/layout-gesture.md (шапка с «‹ Назад», T109lb).

using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Шапка экранов до игры (S142) — подвид PreGameChrome (T111f8pg2): «‹ Назад» слева
    /// (текст по уровню), заголовок экрана по центру, справа индикатор голоса, кнопка
    /// звука обучения, плашка профиля и кнопка отладки; окно держит переходники с
    /// прежними именами, типами и доступностью.
    /// </summary>
    internal sealed class HeaderView
    {
        /// <summary>«‹ Назад» шапки (S142): плашка с текстом уровня; на входе и в главном меню скрыта.</summary>
        private readonly Button _backButton = TargetButtons.MakePlateButton();

        /// <summary>Заголовок экрана в центре шапки (S142): между «‹ Назад» и плашкой профиля.</summary>
        private readonly TextBlock _breadcrumbs = new TextBlock
        {
            FontSize = 26,
            Foreground = GameStyle.Solid(GameStyle.TextColor),
            FontWeight = FontWeights.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };

        /// <summary>Плашка профиля в шапке; содержимое строит SetProfiles (S64).</summary>
        private readonly Button _profileButton = TargetButtons.MakePlateButton();

        /// <summary>Правый ряд шапки: голос, звук обучения, плашка профиля, отладка; отступ
        /// от правого края ведёт UpdatePlateOffsets (T109lb2).</summary>
        private readonly StackPanel _rightPanel;

        /// <summary>Кнопка отладки «⚙» шапки: стоит правее плашки профиля, её ширина и отступ
        /// входят в подсчёт отступа плашки от края (T109lb2).</summary>
        private readonly Button _gearButton;

        /// <summary>Кнопка звука обучения (specs/player/gesture-menu.md, S81, T78).</summary>
        private readonly Button _tutorialSoundButton = GameButtons.MakeRoundButton("🔊", 40);

        /// <summary>Кнопка микрофона в шапке (specs/player/voice-menu.md, S86, S90, T82).</summary>
        private readonly Button _voiceButton = GameButtons.MakeRoundButton("🎤", 40);

        /// <summary>Текст состояния голоса рядом с кнопкой: причина, последняя фраза или «слушаю».</summary>
        private readonly TextBlock _voiceText = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));

        /// <summary>Полоса уровня звука 60 на 4 под текстом (S88).</summary>
        private readonly Border _voiceLevelTrack = new Border
        {
            Width = 60,
            Height = 4,
            Margin = new Thickness(0, 4, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            CornerRadius = new CornerRadius(2),
            Background = GameStyle.Solid(GameStyle.TrackColor),
        };

        /// <summary>Заполнение полосы уровня звука (S88).</summary>
        private readonly Border _voiceLevelFill = new Border
        {
            Height = 4,
            HorizontalAlignment = HorizontalAlignment.Left,
            CornerRadius = new CornerRadius(2),
            Background = GameStyle.Solid(GameStyle.AccentColor),
        };

        /// <summary>Блок голоса: текст состояния и полоса уровня (S88).</summary>
        private readonly StackPanel _voiceBox = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(8, 0, 12, 0),
            Visibility = Visibility.Collapsed,
        };

        /// <summary>Услышанная фраза крупно у верха по центру (ux-login, замечание 7,
        /// T112z-e3-b): шрифт 30 полужирным, читается с двух-трёх метров; стоит в шапке
        /// под плашками, фразу подаёт SetVoice, пустая строка — скрыта.</summary>
        private readonly TextBlock _heardPhrase = new TextBlock
        {
            FontSize = 30,
            FontWeight = FontWeights.SemiBold,
            Foreground = GameStyle.Solid(GameStyle.TextColor),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            Margin = new Thickness(0, 0, 0, 2),
            IsHitTestVisible = false,
            Visibility = Visibility.Collapsed,
        };

        /// <summary>Построение шапки: root — корневая сетка класса, header — сетка шапки из
        /// других частей класса; код перенесён слово в слово, порядок тот же; подписки на
        /// события элементов остаются в классе сразу после создания подвида.</summary>
        public HeaderView(RootGrid root, Grid header)
        {
            // шапка (S142): слева «‹ Назад» (текст по уровню), по центру заголовок экрана, справа
            // индикатор голоса, кнопка звука обучения и плашка профиля; плашки-цели стоят наверху:
            // их зоны жестов обрезаны верхним краем окна (до 0,17 H, «Считалка»)
            _backButton.HorizontalAlignment = HorizontalAlignment.Left;
            _backButton.VerticalAlignment = VerticalAlignment.Top;
            _backButton.Margin = new Thickness(8, 4, 0, 0);
            FlowDecl.SetKind(_backButton, CommandKind.Back); // «назад» шапки — команда Back: мышь и жест ведёт таблица (T111f2c2)
            header.Children.Add(_backButton);
            header.Children.Add(_breadcrumbs);

            var right = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 4, 16, 0),
            };
            _rightPanel = right;
            // индикатор голоса в шапке (specs/player/voice-menu.md, S86, S88, S90, T82): кнопка микрофона,
            // текст состояния и полоса уровня слева от плашки профиля
            _voiceButton.Tag = BandItem.NoGestureTag;
            _voiceButton.ToolTip = "Голосовые команды (V)";
            _voiceButton.Visibility = Visibility.Collapsed; // до первого Show экранов
            right.Children.Add(_voiceButton);
            _voiceLevelTrack.Child = _voiceLevelFill;
            _voiceBox.Children.Add(_voiceText);
            _voiceBox.Children.Add(_voiceLevelTrack);
            right.Children.Add(_voiceBox);
            // кнопка звука обучения (specs/player/gesture-menu.md, S81, T78): видна только на
            // обучении и не цель жеста; плашки «Обучение» в шапке больше нет (S142, B1)
            _tutorialSoundButton.Tag = BandItem.NoGestureTag;
            _tutorialSoundButton.Margin = new Thickness(12, 0, 0, 0);
            _tutorialSoundButton.Visibility = Visibility.Collapsed;
            right.Children.Add(_tutorialSoundButton);
            right.Children.Add(_profileButton);
            // Плашка профиля с командой (T111f5d2f): выбор профиля идёт командой таблицы
            // переходов по цели Profile.Open, своего обработчика нет — иначе действие
            // выполнилось бы дважды (T111f4k2: события ProfileOpened больше нет).
            FlowDecl.SetKind(_profileButton, CommandKind.Press);
            FlowDecl.SetTarget(_profileButton, Targets.ProfileOpen);
            _gearButton = GameButtons.MakeRoundButton("⚙", 40);
            _gearButton.Tag = BandItem.NoGestureTag; // отладка жестом не открывается (S78)
            _gearButton.Margin = new Thickness(12, 0, 0, 0);
            right.Children.Add(_gearButton);
            header.Children.Add(right);
            header.Children.Add(_heardPhrase); // услышанная фраза крупно у верха по центру (T112z-e3-b)

            Grid.SetRow(header, 0);
            root.Children.Add(header);
        }

        /// <summary>«‹ Назад» шапки (S142).</summary>
        public Button BackButton => _backButton;

        /// <summary>Заголовок экрана в центре шапки (S142).</summary>
        public TextBlock Breadcrumbs => _breadcrumbs;

        /// <summary>Плашка профиля в шапке (S64).</summary>
        public Button ProfileButton => _profileButton;

        /// <summary>Правый ряд шапки (T109lb2).</summary>
        public StackPanel RightPanel => _rightPanel;

        /// <summary>Кнопка отладки «⚙» шапки (T109lb2).</summary>
        public Button GearButton => _gearButton;

        /// <summary>Кнопка звука обучения (S81, T78).</summary>
        public Button TutorialSoundButton => _tutorialSoundButton;

        /// <summary>Кнопка микрофона в шапке (S86, S90, T82).</summary>
        public Button VoiceButton => _voiceButton;

        /// <summary>Текст состояния голоса (S88).</summary>
        public TextBlock VoiceText => _voiceText;

        /// <summary>Полоса уровня звука 60 на 4 (S88).</summary>
        public Border VoiceLevelTrack => _voiceLevelTrack;

        /// <summary>Заполнение полосы уровня (S88).</summary>
        public Border VoiceLevelFill => _voiceLevelFill;

        /// <summary>Блок голоса: текст состояния и полоса уровня (S88).</summary>
        public StackPanel VoiceBox => _voiceBox;

        /// <summary>Услышанная фраза крупно у верха по центру (ux-login, замечание 7, T112z-e3-b).</summary>
        public TextBlock HeardPhrase => _heardPhrase;
    }
}
