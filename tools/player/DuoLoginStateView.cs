// DuoLoginStateView.cs — состояние входа вдвоём и его показ: вынесено из части
// PreGameChrome.Login.cs (T111f8lg1, specs/player/architecture.md, строка T111f8sa):
// каждая часть становится своим классом, держатель оставляет тонкие переходники. Тела
// перенесены слово в слово, обращения к членам класса идут через chrome. (образец
// T111f8mw2: WindowViewParts); состояние и элементы класса остаются в PreGameChrome.

using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;

namespace DanceLab.Player
{
    /// <summary>
    /// Состояние входа вдвоём и его показ (duel, раздел 4, T107c, T107c2): включён,
    /// заголовок, пояснение, строки мест, прогресс мест, кнопки мест, «Играть вдвоём»,
    /// «Войти вдвоём»; сцена входа вдвоём, блок состояния на две строки, кнопки результата
    /// мест, полоса прогресса места. Держатель PreGameChrome зовёт через переходники.
    /// </summary>
    internal sealed class DuoLoginStateView
    {
        private readonly PreGameChrome chrome;

        public DuoLoginStateView(PreGameChrome chrome)
        {
            this.chrome = chrome;
        }

        /// <summary>Вход вдвоём показан: сцена и блок состояния на две строки.</summary>
        private bool duoLoginOn;
        private string duoHeading = string.Empty;
        private string duoNote = string.Empty;
        private string duoLeftLineText = string.Empty;
        private string duoRightLineText = string.Empty;
        private double duoLeftProgress01;
        private double duoRightProgress01;
        private PreGameChrome.DuoSlotButtons duoLeftButtons = PreGameChrome.DuoSlotButtons.None;
        private PreGameChrome.DuoSlotButtons duoRightButtons = PreGameChrome.DuoSlotButtons.None;
        /// <summary>«Играть вдвоём» показана: за обоими местами закреплены профили (T107c2).</summary>
        private bool duoPlayVisible;
        /// <summary>«Войти вдвоём» на одиночном входе: счёт окончен, в кадре два человека и больше (T107c2).</summary>
        private bool duoJoinOffer;
        /// <summary>Вход вдвоём включён: читают диспетчер входа, вопрос на одиночном входе
        /// и свойства проверок окна.</summary>
        public bool LoginOn => duoLoginOn;
        /// <summary>«Войти вдвоём» на одиночном входе предложена: читает ряд кнопок входа.</summary>
        public bool JoinOffer => duoJoinOffer;
        /// <summary>Вход вдвоём включён или выключен (duel, раздел 4, T107c): сцена и блок
        /// состояния переключаются; при выключении строки мест очищаются. Повторный вызов с тем же
        /// значением ничего не меняет.</summary>
        public void SetLoginDuo(bool on)
        {
            if (duoLoginOn == on)
            {
                return;
            }

            duoLoginOn = on;
            chrome.loginScenesView.DuoSceneFrame.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
            chrome.loginScenesView.LeaderPanel.Visibility = on ? Visibility.Collapsed : Visibility.Visible;
            chrome.loginScenesView.UserPanel.Visibility = on ? Visibility.Collapsed : Visibility.Visible;
            if (on)
            {
                if (chrome.CurrentScreen == PreGameScreen.Login)
                {
                    UpdateLoginDuo();
                }

                return;
            }

            chrome.duoLeftLine.Text = string.Empty;
            chrome.duoRightLine.Text = string.Empty;
            duoPlayVisible = false;
            duoLeftButtons = PreGameChrome.DuoSlotButtons.None;
            duoRightButtons = PreGameChrome.DuoSlotButtons.None;
            duoHeading = string.Empty;
            duoNote = string.Empty;
            if (chrome.CurrentScreen == PreGameScreen.Login)
            {
                chrome.UpdateLoginState();
            }
        }
        /// <summary>Сцена входа вдвоём (duel, раздел 4, T107c): призрак-руководитель в центре,
        /// силуэты мест слева и справа; счёт руководителя общий с одиночным входом.</summary>
        public void SetRitualSceneDuo(CanonicalFrame leader, CanonicalFrame? left, CanonicalFrame? right, int count, string caption)
        {
            SetDuoSilhouette(chrome.loginScenesView.DuoCenter, leader);
            SetDuoSilhouette(chrome.loginScenesView.DuoLeft, left);
            SetDuoSilhouette(chrome.loginScenesView.DuoRight, right);
            chrome.loginRitualState.LeaderCount = count;
            chrome.loginRitualState.LeaderCaption = caption;
            if (chrome.CurrentScreen == PreGameScreen.Login)
            {
                chrome.UpdateLogin();
            }
        }
        /// <summary>Состояние входа вдвоём (duel, раздел 4, T107c): заголовок, пояснение,
        /// строки мест, прогресс мест; кнопки каждого места по результату счёта и «Играть
        /// вдвоём» — только когда за обоими местами закреплены профили (T107c2).</summary>
        public void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01,
            PreGameChrome.DuoSlotButtons leftButtons, string rightLine, double rightProgress01,
            PreGameChrome.DuoSlotButtons rightButtons, bool playVisible)
        {
            duoHeading = heading;
            duoNote = note;
            duoLeftLineText = leftLine;
            duoRightLineText = rightLine;
            duoLeftProgress01 = leftProgress01;
            duoRightProgress01 = rightProgress01;
            duoLeftButtons = leftButtons;
            duoRightButtons = rightButtons;
            duoPlayVisible = playVisible;
            if (chrome.CurrentScreen == PreGameScreen.Login)
            {
                UpdateLoginDuo();
            }
        }
        /// <summary>«Войти вдвоём» на одиночном входе (duel, раздел 4, T107c2): счёт
        /// окончен и в кадре два человека и больше — кнопка рядом с кнопками результата.</summary>
        public void SetDuoJoinOffer(bool on)
        {
            if (duoJoinOffer == on)
            {
                return;
            }

            duoJoinOffer = on;
            if (chrome.CurrentScreen == PreGameScreen.Login && !duoLoginOn)
            {
                chrome.UpdateLoginState();
            }
        }
        /// <summary>Силуэт места на сцене входа вдвоём (T107c): копия призрака руководителя,
        /// масштаб вписывает позу в колонку силуэта; человека на месте нет — силуэт прячется.</summary>
        private void SetDuoSilhouette(GhostCanvas canvas, CanonicalFrame? frame)
        {
            if (frame == null)
            {
                canvas.Visibility = Visibility.Collapsed;
                return;
            }

            canvas.Visibility = Visibility.Visible;
            canvas.SetReference(frame);
            var hScale = (520 * 0.84) / 1.9;
            var widthM = canvas.ReferencePoseWidthM();
            var scale = widthM > 0.3 ? Math.Min(hScale, (canvas.Width * 0.88) / widthM) : hScale;
            canvas.SetStaticView(scale, 520 * 0.92, canvas.Width / 2);
        }
        /// <summary>Блок состояния входа вдвоём (duel, раздел 4, T107c): заголовок и пояснение
        /// от окна, цифра счёта руководителя общая, две строки мест: у закончившего счёт — «Войти
        /// одному» в ряду строки и кнопки результата под строкой (T107c2).</summary>
        internal void UpdateLoginDuo()
        {
            chrome.loginHeading.Text = duoHeading;
            chrome.loginNote.Text = duoNote;
            var showDigit = chrome.loginRitualState.LeaderCount > 0 && !duoPlayVisible;
            chrome.loginStateBlockView.Digit.Text = showDigit
                ? chrome.loginRitualState.LeaderCount.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            chrome.loginStateBlockView.DigitCaption.Text = showDigit ? chrome.loginRitualState.LeaderCaption : string.Empty;
            chrome.loginProgress.Visibility = Visibility.Collapsed;
            chrome.loginButtons.Visibility = Visibility.Collapsed;
            chrome.loginDuoPanelView.Panel.Visibility = Visibility.Visible;
            chrome.duoLeftLine.Text = duoLeftLineText;
            chrome.duoRightLine.Text = duoRightLineText;
            if (chrome.loginDuoPanelView.DuoLeftBar.Child is Border leftFill)
            {
                leftFill.Width = Math.Max(0.0, Math.Min(1.0, duoLeftProgress01)) * 320;
            }

            if (chrome.loginDuoPanelView.DuoRightBar.Child is Border rightFill)
            {
                rightFill.Width = Math.Max(0.0, Math.Min(1.0, duoRightProgress01)) * 320;
            }

            chrome.loginDuoPanelView.DuoLeftSoloButton.Visibility = duoLeftButtons == PreGameChrome.DuoSlotButtons.Solo
                ? Visibility.Visible
                : Visibility.Collapsed;
            chrome.loginDuoPanelView.DuoRightSoloButton.Visibility = duoRightButtons == PreGameChrome.DuoSlotButtons.Solo
                ? Visibility.Visible
                : Visibility.Collapsed;
            RebuildDuoExtraRow(chrome.loginDuoPanelView.DuoLeftExtra, duoLeftButtons, PlayerSide.Left);
            RebuildDuoExtraRow(chrome.loginDuoPanelView.DuoRightExtra, duoRightButtons, PlayerSide.Right);
            chrome.loginDuoPanelView.DuoPlayButton.Visibility = duoPlayVisible ? Visibility.Visible : Visibility.Collapsed;

            // пары ответов вида на входе вдвоём нет (T111f4, «Механизм» п.7): кивок и
            // покачивание головы идут командами Confirm и Cancel в строки голоса шага Duo,
            // голосовые «да» и «нет» — те же команды; перечень шагов-вопросов ведёт
            // VoiceQuestionStep (поправка 25.12.2026 11:20)
        }
        /// <summary>Ряд строки места входа вдвоём: строка с переносом по словам и «Войти одному»
        /// в одном ряду (duel, раздел 4, T107c, T107c2); кнопка прячется до конца счёта.</summary>
        internal static void BuildDuoSideRow(StackPanel row, TextBlock line, Button solo)
        {
            line.VerticalAlignment = VerticalAlignment.Center;
            line.Width = 360;
            line.TextWrapping = TextWrapping.Wrap;
            row.Children.Add(line);
            solo.Margin = new Thickness(12, 0, 0, 0);
            solo.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(solo);
        }
        /// <summary>Кнопки результата места под строкой (duel, раздел 4, T107c2): «Это я»
        /// и «Выбрать профиль» при предложении, «Выбрать профиль» и «Новый профиль» без узнавания;
        /// до конца счёта и с закреплённым профилем ряд пуст. Кнопки объявляют команды таблицы
        /// (T111f5d2e): Duo.SlotAccept:, Duo.SlotProfile:, Duo.SlotNewProfile: со стороной места.</summary>
        private void RebuildDuoExtraRow(StackPanel row, PreGameChrome.DuoSlotButtons buttons, PlayerSide side)
        {
            row.Children.Clear();
            row.Margin = buttons == PreGameChrome.DuoSlotButtons.None || buttons == PreGameChrome.DuoSlotButtons.Solo
                ? new Thickness(0)
                : new Thickness(0, 8, 0, 0);
            if (buttons == PreGameChrome.DuoSlotButtons.Confirm)
            {
                row.Children.Add(chrome.loginBlockUpdater.MakeCommandButton("Это я", 180, true, Targets.DuoSlotAccept(side.ToString())));
                row.Children.Add(chrome.loginBlockUpdater.MakeCommandButton("Выбрать профиль", 200, false, Targets.DuoSlotProfile(side.ToString())));
            }
            else if (buttons == PreGameChrome.DuoSlotButtons.Choose)
            {
                row.Children.Add(chrome.loginBlockUpdater.MakeCommandButton("Выбрать профиль", 200, false, Targets.DuoSlotProfile(side.ToString())));
                row.Children.Add(chrome.loginBlockUpdater.MakeCommandButton("Новый профиль", 200, false, Targets.DuoSlotNewProfile(side.ToString())));
            }
        }
        /// <summary>Полоса прогресса места входа вдвоём — как полоса одиночного входа (T107c).</summary>
        internal static Border MakeDuoBar()
        {
            var fillBrush = new LinearGradientBrush(GameStyle.AccentColor, GameStyle.ScoreColor, 0.0);
            fillBrush.Freeze();
            return new Border
            {
                Width = 320,
                Height = 8,
                Margin = new Thickness(0, 8, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                CornerRadius = new CornerRadius(4),
                Background = GameStyle.Solid(GameStyle.TrackColor),
                Child = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Background = fillBrush,
                },
            };
        }
    }
}
