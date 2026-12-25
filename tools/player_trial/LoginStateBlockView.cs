// T111f8pg4: блок состояния входа — подвид PreGameChrome: построение перенесено из
// конструктора класса слово в слово (блок, заголовок, пояснение, место цифры с цифрой
// и подписью, полоса прогресса, ряд кнопок входа с переносом); параметров конструктора
// нет, подписок на события в куске нет. Спека: specs/player/trial-pre-game.md
// (S63, T72a, T110g3).

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PlayerTrial
{
    /// <summary>
    /// Блок состояния входа (S122, T110g2) — подвид PreGameChrome (T111f8pg4): заголовок,
    /// пояснение, место цифры счёта, полоса прогресса и ряд кнопок входа; окно держит
    /// переходники с прежними именами, типами и доступностью.
    /// </summary>
    internal sealed class LoginStateBlockView
    {
        private readonly StackPanel _state;
        private readonly TextBlock _heading;
        private readonly TextBlock _note;
        private readonly TextBlock _digit;
        private readonly TextBlock _digitCaption;
        private readonly Border _progress;
        private readonly WrapPanel _buttons;

        /// <summary>Построение блока состояния входа: код перенесён слово в слово,
        /// порядок детей тот же.</summary>
        public LoginStateBlockView()
        {
            _state = new StackPanel { Margin = new Thickness(24, 12, 24, 12) };
            _heading = GameStyle.MakeText(string.Empty, 24, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
            _heading.TextWrapping = TextWrapping.Wrap;
            _state.Children.Add(_heading);
            _note = GameStyle.MakeText(string.Empty, 15, GameStyle.Solid(GameStyle.DimColor));
            _note.TextWrapping = TextWrapping.Wrap;
            // промежуток под заголовками блока входа не меньше 0,012 высоты площади
            // («Экраны сцены в сетке», 19.12.2026; T109lm): точную долю ставит UpdateGridMetrics
            _note.Margin = new Thickness(0, 12, 0, 0);
            _state.Children.Add(_note);

            // место цифры счёта высотой 140 (S63, T72a): цифра 96 с подписью рядом, вне счёта пусто
            var digitPlace = new StackPanel { Orientation = Orientation.Horizontal, Height = 140 };
            _digit = GameStyle.MakeText(string.Empty, 96, GameStyle.Solid(GameStyle.AccentColor), semiBold: true);
            _digit.VerticalAlignment = VerticalAlignment.Center;
            digitPlace.Children.Add(_digit);
            _digitCaption = GameStyle.MakeText(string.Empty, 22, GameStyle.Solid(GameStyle.DimColor));
            _digitCaption.VerticalAlignment = VerticalAlignment.Center;
            _digitCaption.Margin = new Thickness(16, 0, 0, 0);
            digitPlace.Children.Add(_digitCaption);
            _state.Children.Add(digitPlace);

            // полоса прогресса (S63, T72a): дорожка 320 на 8, заполнение слева градиентом акцент → оценка
            var progressFill = new LinearGradientBrush(GameStyle.AccentColor, GameStyle.ScoreColor, 0.0);
            progressFill.Freeze();
            _progress = new Border
            {
                Width = 320,
                Height = 8,
                Margin = new Thickness(0, 24, 0, 24),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                CornerRadius = new CornerRadius(4),
                Background = GameStyle.Solid(GameStyle.TrackColor),
                Child = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Background = progressFill,
                },
            };
            _state.Children.Add(_progress);

            // ряд кнопок входа с переносом (T110g3, «Это вы?»): в средней колонке небольшого
            // окна три кнопки (604 px) не помещаются — не поместившиеся по ширине блока
            // состояния переходят на следующую строку с тем же промежутком, порядок кнопок
            // слева направо сохраняется; в широком окне вид прежний, одна строка
            _buttons = new WrapPanel();
            _state.Children.Add(_buttons);
        }

        /// <summary>Блок состояния входа.</summary>
        public StackPanel State => _state;

        /// <summary>Заголовок блока состояния входа (S63, T72a).</summary>
        public TextBlock Heading => _heading;

        /// <summary>Строка пояснения под заголовком входа (S63, T72a).</summary>
        public TextBlock Note => _note;

        /// <summary>Цифра счёта руководителя (S63, T72a).</summary>
        public TextBlock Digit => _digit;

        /// <summary>Подпись счёта рядом с цифрой (S63, T72a).</summary>
        public TextBlock DigitCaption => _digitCaption;

        /// <summary>Полоса прогресса человека: заполнение меняет UpdateLoginState (S63, T72a).</summary>
        public Border Progress => _progress;

        /// <summary>Ряд кнопок входа с переносом по ширине блока состояния (T110g3).</summary>
        public WrapPanel Buttons => _buttons;
    }
}
