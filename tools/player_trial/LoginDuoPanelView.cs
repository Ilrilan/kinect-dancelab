// T111f8pg4: панель входа вдвоём — подвид PreGameChrome: построение перенесено из
// конструктора класса слово в слово (кнопки мест и «Играть вдвоём», кнопки вопроса,
// полосы мест, ряды строк, ряды кнопок результата, панель и её место в блоке состояния);
// блок состояния приходит параметром от LoginStateBlockView, помощники класса
// BuildDuoSideRow и MakeDuoBar — делегатами. Спека: specs/player/trial-duel.md
// (раздел 4, T107c, T107c2), trial-duel-change (T110z1), T111f5d2e.

using System;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;

namespace PlayerTrial
{
    /// <summary>
    /// Панель входа вдвоём (trial-duel, раздел 4, T107c) — подвид PreGameChrome (T111f8pg4):
    /// строки «Слева/Справа» с полосами мест, ряды кнопок результата, «Играть вдвоём» и
    /// кнопки вопроса; окно держит переходники с прежними именами, типами и доступностью.
    /// </summary>
    internal sealed class LoginDuoPanelView
    {
        private readonly StackPanel _panel;
        private readonly Button _duoLeftSoloButton;
        private readonly Button _duoRightSoloButton;
        private readonly Button _duoPlayButton;
        private readonly Button _duoConfirmButton;
        private readonly Button _duoDeclineButton;
        private readonly Border _duoLeftBar;
        private readonly Border _duoRightBar;
        private readonly StackPanel _duoLeftRow = new StackPanel { Orientation = Orientation.Horizontal };
        private readonly StackPanel _duoRightRow = new StackPanel { Orientation = Orientation.Horizontal };
        private readonly StackPanel _duoLeftExtra = new StackPanel { Orientation = Orientation.Horizontal };
        private readonly StackPanel _duoRightExtra = new StackPanel { Orientation = Orientation.Horizontal };
        private readonly TextBlock _duoLeftLine = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));
        private readonly TextBlock _duoRightLine = GameStyle.MakeText(string.Empty, 18, GameStyle.Solid(GameStyle.TextColor));

        /// <summary>Построение панели входа вдвоём: код перенесён слово в слово, порядок
        /// детей тот же; панель становится последним ребёнком блока состояния, как в классе.</summary>
        public LoginDuoPanelView(StackPanel loginState, Action<StackPanel, TextBlock, Button> buildDuoSideRow,
            Func<Border> makeDuoBar)
        {
            _panel = new StackPanel { Visibility = Visibility.Collapsed };
            // блок входа вдвоём (trial-duel, раздел 4, T107c): строки «Слева/Справа» с полосами
            // прогресса мест; у места, закончившего счёт, — «Войти одному» в ряду строки, под
            // строкой кнопки результата («Это я», «Выбрать профиль», «Новый профиль», T107c2);
            // ниже «Играть вдвоём» — только когда за обоими местами закреплены профили;
            // панель показывается в UpdateLoginDuo
            // кнопки мест и «Играть вдвоём» объявляют команды таблицы (T111f5d2e): Duo.Solo:,
            // Duo.Play; вопрос «Играем вдвоём?» — Duo.Confirm и Duo.Decline; у всех своя цель,
            // мышь и жест ведёт таблица, своих обработчиков нет; кивки и покачивания, как и
            // мышь, ведут строки таблицы (T111f4k2, T111f4k3a: Confirm и Cancel шагов входа)
            _duoLeftSoloButton = GameStyle.MakeSecondaryButton("Войти одному", 150);
            FlowDecl.SetKind(_duoLeftSoloButton, CommandKind.Press);
            FlowDecl.SetTarget(_duoLeftSoloButton, Targets.DuoSolo(PlayerSide.Left.ToString()));
            _duoRightSoloButton = GameStyle.MakeSecondaryButton("Войти одному", 150);
            FlowDecl.SetKind(_duoRightSoloButton, CommandKind.Press);
            FlowDecl.SetTarget(_duoRightSoloButton, Targets.DuoSolo(PlayerSide.Right.ToString()));
            _duoPlayButton = GameStyle.MakePrimaryButton("Играть вдвоём", 240);
            _duoPlayButton.Margin = new Thickness(0, 16, 0, 0);
            FlowDecl.SetKind(_duoPlayButton, CommandKind.Press);
            FlowDecl.SetTarget(_duoPlayButton, Targets.DuoPlay);

            // кнопки вопроса «Играем вдвоём?» (trial-duel-change, T110z1): постоянные, как кнопки
            // мест; ряд входа перестраивается каждым тиком ритуала, команды у кнопок постоянные
            _duoConfirmButton = GameStyle.MakePrimaryButton("Да, вдвоём", 200);
            _duoConfirmButton.Margin = new Thickness(0, 0, 12, 0);
            FlowDecl.SetKind(_duoConfirmButton, CommandKind.Press);
            FlowDecl.SetTarget(_duoConfirmButton, Targets.DuoConfirm);
            _duoDeclineButton = GameStyle.MakeSecondaryButton("Нет, один", 200);
            _duoDeclineButton.Margin = new Thickness(0, 0, 12, 0);
            FlowDecl.SetKind(_duoDeclineButton, CommandKind.Press);
            FlowDecl.SetTarget(_duoDeclineButton, Targets.DuoDecline);
            _duoLeftBar = makeDuoBar();
            _duoRightBar = makeDuoBar();
            buildDuoSideRow(_duoLeftRow, _duoLeftLine, _duoLeftSoloButton);
            buildDuoSideRow(_duoRightRow, _duoRightLine, _duoRightSoloButton);
            _panel.Children.Add(_duoLeftRow);
            _panel.Children.Add(_duoLeftBar);
            _panel.Children.Add(_duoLeftExtra);
            _panel.Children.Add(_duoRightRow);
            _panel.Children.Add(_duoRightBar);
            _panel.Children.Add(_duoRightExtra);
            _panel.Children.Add(_duoPlayButton);
            loginState.Children.Add(_panel);
        }

        /// <summary>Панель входа вдвоём: скрыта до входа вдвоём, показывается в UpdateLoginDuo.</summary>
        public StackPanel Panel => _panel;

        /// <summary>«Войти одному» левого места (T107c2).</summary>
        public Button DuoLeftSoloButton => _duoLeftSoloButton;

        /// <summary>«Войти одному» правого места (T107c2).</summary>
        public Button DuoRightSoloButton => _duoRightSoloButton;

        /// <summary>«Играть вдвоём»: за обоими местами закреплены профили (T107c2).</summary>
        public Button DuoPlayButton => _duoPlayButton;

        /// <summary>«Да, вдвоём» вопроса (trial-duel-change, T110z1).</summary>
        public Button DuoConfirmButton => _duoConfirmButton;

        /// <summary>«Нет, один» вопроса (trial-duel-change, T110z1).</summary>
        public Button DuoDeclineButton => _duoDeclineButton;

        /// <summary>Полоса прогресса левого места (T107c).</summary>
        public Border DuoLeftBar => _duoLeftBar;

        /// <summary>Полоса прогресса правого места (T107c).</summary>
        public Border DuoRightBar => _duoRightBar;

        /// <summary>Ряд строки левого места: строка и «Войти одному» (T107c2).</summary>
        public StackPanel DuoLeftRow => _duoLeftRow;

        /// <summary>Ряд строки правого места (T107c2).</summary>
        public StackPanel DuoRightRow => _duoRightRow;

        /// <summary>Ряд кнопок результата левого места: перестраивает RebuildDuoExtraRow (T107c2).</summary>
        public StackPanel DuoLeftExtra => _duoLeftExtra;

        /// <summary>Ряд кнопок результата правого места (T107c2).</summary>
        public StackPanel DuoRightExtra => _duoRightExtra;

        /// <summary>Строка «Слева» левого места (T107c).</summary>
        public TextBlock DuoLeftLine => _duoLeftLine;

        /// <summary>Строка «Справа» правого места (T107c).</summary>
        public TextBlock DuoRightLine => _duoRightLine;
    }
}
