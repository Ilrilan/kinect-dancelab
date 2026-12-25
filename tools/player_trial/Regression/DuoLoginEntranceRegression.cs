// Regression/DuoLoginEntranceRegression.cs — сегмент «вход вдвоём: строки мест, счёт,
// «Играть вдвоём»» прогона duo (T107c2, T107c3, T110g2, S1-S2, нарезка DuoRegression.cs,
// T111f8sr10, specs/player/trial-architecture.md): на входе вдвоём видны обе строки «Слева:»
// и «Справа:», у строк мест кнопок нет, рамка сцены входа вдвоём внутри колонки сцены, блок
// состояния правее сцены, строки мест внутри площади; демо-люди заканчивают счёт — появляется
// «Играть вдвоём»; «Играть вдвоём» входит в библиотеку с duo и двумя именами в шапке, мерки
// правого места дописываются версией в «Гость». Код перенесён слово в слово (T111f8sr10);
// обращение к членам окна — через window, к журналу проверок — через checks.
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;

namespace PlayerTrial
{
    /// <summary>Сегмент «вход вдвоём: строки мест, счёт, «Играть вдвоём»» прогона duo: строки
    /// мест и рамка сцены на входе, счёт демо-людей, кнопка «Играть вдвоём» и вход в библиотеку
    /// с duo (S1, S2, T107c2, T107c3, T110g2).</summary>
    internal sealed class DuoLoginEntranceRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public DuoLoginEntranceRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run(double step)
        {
            // 1: на входе вдвоём видны обе строки «Слева:» и «Справа:», у строк мест кнопок
            // нет, рамка сцены входа вдвоём внутри колонки сцены (S1, T107c2)
            await Task.Delay(1000);
            for (var spent = 0.0; spent < 2.0; spent += step)
            {
                window.StepRitualDuo(step);
            }

            window.shell.UpdateLayout();
            checks.Say("шаг=вход left=" + window.preGame.LoginDuoLeftLine + " right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(window.preGame.LoginDuoLeftLine.StartsWith("Слева:", StringComparison.Ordinal),
                "на входе видна строка «Слева:»", "left=" + window.preGame.LoginDuoLeftLine);
            checks.Assert(window.preGame.LoginDuoRightLine.StartsWith("Справа:", StringComparison.Ordinal),
                "на входе видна строка «Справа:»", "right=" + window.preGame.LoginDuoRightLine);
            checks.Assert(window.preGame.LoginDuoPlayButton == null
                    && LoginScreenProbe.DuoSideButton(window.preGame, 0, "Войти одному") == null
                    && LoginScreenProbe.DuoSideButton(window.preGame, 1, "Войти одному") == null
                    && LoginScreenProbe.DuoSideButton(window.preGame, 0, "Это я") == null
                    && LoginScreenProbe.DuoSideButton(window.preGame, 1, "Это я") == null
                    && LoginScreenProbe.DuoSideButton(window.preGame, 0, "Выбрать профиль") == null
                    && LoginScreenProbe.DuoSideButton(window.preGame, 1, "Выбрать профиль") == null
                    && LoginScreenProbe.DuoSideButton(window.preGame, 0, "Новый профиль") == null
                    && LoginScreenProbe.DuoSideButton(window.preGame, 1, "Новый профиль") == null,
                "до конца счёта у строк мест кнопок нет",
                "left=" + window.preGame.LoginDuoLeftLine + ", right=" + window.preGame.LoginDuoRightLine);
            var frameBounds = LoginScreenProbe.DuoSceneFrameBounds(window.preGame);
            checks.Assert(!frameBounds.IsEmpty && frameBounds.Left >= -0.5
                    && frameBounds.Right <= LoginScreenProbe.SceneColumnWidth(window.preGame) + 0.5,
                "рамка сцены входа вдвоём внутри колонки сцены",
                "frame=" + frameBounds.ToString(inv) + ", columnWidth="
                + LoginScreenProbe.SceneColumnWidth(window.preGame).ToString("0.0", inv));

            // блок состояния правее сцены и не наезжает на неё (T110g2, S122): прежде рамка
            // простиралась на все три колонки, и блок состояния рисовался поверх сцены
            var stateBounds = LoginScreenProbe.StateBounds(window.preGame);
            checks.Assert(!stateBounds.IsEmpty && !frameBounds.IsEmpty
                    && stateBounds.Left >= frameBounds.Right - 0.5,
                "блок состояния входа вдвоём правее сцены и не наезжает на неё",
                "state=" + stateBounds.ToString(inv) + ", frame=" + frameBounds.ToString(inv));

            // строки мест и кнопки входа вдвоём внутри площади (T110g2, S122)
            var duoRowsBounds = LoginScreenProbe.DuoRowsBounds(window.preGame);
            checks.Assert(!duoRowsBounds.IsEmpty && duoRowsBounds.Left >= -0.5 && duoRowsBounds.Top >= -0.5
                    && duoRowsBounds.Right <= window.preGame.Root.ActualWidth + 0.5
                    && duoRowsBounds.Bottom <= window.preGame.Root.ActualHeight + 0.5,
                "строки мест и кнопки входа вдвоём внутри площади",
                "rows=" + duoRowsBounds.ToString(inv) + ", root="
                + window.preGame.Root.ActualWidth.ToString("0", inv) + "x"
                + window.preGame.Root.ActualHeight.ToString("0", inv));

            // 2: демо-люди заканчивают счёт — появляется «Играть вдвоём» (S1);
            // граница от констант ритуала (T110v)
            var playVisible = false;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec && !playVisible; spent += step)
            {
                window.StepRitualDuo(step);
                playVisible = window.preGame.LoginDuoPlayButton != null;
            }

            checks.Say("шаг=счёт left=" + window.preGame.LoginDuoLeftLine + " right=" + window.preGame.LoginDuoRightLine
                + " play=" + (playVisible ? "видна" : "нет"));
            checks.Assert(playVisible, "после двух завершённых счётов видна кнопка «Играть вдвоём»",
                "left=" + window.preGame.LoginDuoLeftLine + ", right=" + window.preGame.LoginDuoRightLine);

            // 3: «Играть вдвоём» входит в библиотеку с duo и двумя именами в шапке (S2);
            // у «Гость» до входа одна версия мерок (T107c3)
            var guestVersionsBefore = window.profiles.Profiles.First(p => p.Name == "Гость").Versions.Count;
            window.preGame.LoginDuoPlayButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Say("шаг=играть-вдвоём duo=" + window.duo + " screen=" + window.preGame.CurrentScreen
                + " plate=" + window.preGame.ProfilePlateText
                + " left=" + window.duoPlayers[0].Name + " right=" + window.duoPlayers[1].Name
                + " current=" + (window.profiles.Current != null ? window.profiles.Current.Name : "нет"));
            checks.Assert(window.duo && window.playersCount == 2 && window.preGame.CurrentScreen == PreGameScreen.Menu
                    && window.stage == Stage.PreGame,
                "«Играть вдвоём» вошёл в главное меню с duo и playersCount 2",
                "duo=" + window.duo + ", playersCount=" + window.playersCount.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen + ", stage=" + window.stage);
            checks.Assert(window.duoPlayers[0].Name == "Аня" && window.duoPlayers[1].Name == "Гость"
                    && window.duoPlayers[0].Side == PlayerSide.Left && window.duoPlayers[1].Side == PlayerSide.Right
                    && window.duoPlayers[0].ProfileId != null && window.duoPlayers[1].ProfileId != null
                    && window.duoPlayers[0].Measures != null && window.duoPlayers[1].Measures != null,
                "оба PlayerRun заполнены: Аня слева, Гость справа, с профилями и меркками",
                "left=" + window.duoPlayers[0].Name + "/" + window.duoPlayers[0].Side
                + ", right=" + window.duoPlayers[1].Name + "/" + window.duoPlayers[1].Side);
            checks.Assert(window.profiles.Current != null && window.profiles.Current.Name == "Аня",
                "левый игрок стал текущим в хранилище",
                "current=" + (window.profiles.Current != null ? window.profiles.Current.Name : "нет"));
            checks.Assert(window.preGame.ProfilePlateText == "Аня и Гость",
                "шапка называет обоих", "plate=" + window.preGame.ProfilePlateText);
            var guestAfter = window.profiles.Profiles.First(p => p.Name == "Гость");
            checks.Assert(guestAfter.Versions.Count == guestVersionsBefore + 1,
                "мерки правого места дописались версией в «Гость»",
                "версий у «Гость»=" + guestAfter.Versions.Count.ToString(inv)
                + " (до: " + guestVersionsBefore.ToString(inv) + ")");
        }
    }
}
