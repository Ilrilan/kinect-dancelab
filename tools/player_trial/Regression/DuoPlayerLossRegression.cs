// Regression/DuoPlayerLossRegression.cs — сегмент «потеря и возврат игрока, «Сначала» при
// отсутствующем игроке» прогона duo (trial-duel, T107f, T107f2, S8, нарезка DuoRegression.cs,
// T111f8sr15, specs/player/trial-architecture.md): новая попытка вдвоём, оба с оценкой;
// правое демонстрационное тело убирается — сразу подсказки нет, через полторы секунды
// подсказка видна, процент и накопитель правого заморожены, накопитель левого растёт; возврат
// с новым идентификатором — подсказка скрыта, оценка правого обновляется, попытка
// продолжается; «Сначала» обнуляет потерю — подсказка появляется снова только через полторы
// секунды. Код перенесён слово в слово (T111f8sr15); обращение к членам окна — через window,
// к журналу проверок — через checks.
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;

namespace PlayerTrial
{
    /// <summary>Сегмент «потеря и возврат игрока, «Сначала» при отсутствующем игроке»
    /// прогона duo (T107f, T107f2, S8).</summary>
    internal sealed class DuoPlayerLossRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public DuoPlayerLossRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            // 15: потеря и возврат игрока (S8, T107f, часть 4): новая попытка вдвоём, оба
            // с оценкой, правое демонстрационное тело убирается — сразу подсказки нет,
            // через полторы секунды подсказка видна, процент и накопитель правого заморожены,
            // накопитель левого растёт; возврат с новым идентификатором — подсказка скрыта,
            // оценка правого обновляется, попытка продолжается (попытка не началась заново)
            window.OpenRecord(window.opts.Seq);
            await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
            window.preGame.PlayersTwoButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.LoadRecord(window.opts.Seq); // в игру теми же шагами, что «Старт» карточки, без отсчёта (см. шаг 11)
            window.ShowPreGame(false);
            var lossReady = await MainWindow.WaitFor(() => window.stage == Stage.Play && window.track != null, TimeSpan.FromSeconds(12));
            window.Checks.StagePlay(window.paused ? PlaySteps.Paused : PlaySteps.Playing); // игра открыта без отсчёта: автомат ставится на шаг, который описывают флаги окна, прямо перед клавишей R; строку Restart ведёт автомат (C0)
            window.SendKey(Key.R);
            await Task.Delay(2500); // оба игрока с оценкой
            var lossPrepared = window.duoPlayers[0].LastScore != null && window.duoPlayers[1].LastScore != null;
            // поправка пола на демонстрационном кадре (T107f2): поза левого игрока — эталон
            // в текущий момент, его кадр — тот же кадр с корнем минус referenceGroundShift;
            // замер на начале шага потери, когда оба игрока уже с оценкой
            var floorShiftMeasured = window.track!.Sample(window.duoPlayers[0].LastScoredT).RootHeight
                - window.duoPlayers[0].LastFrame!.RootHeight;
            checks.Say("шаг=поправка-пола поле=" + window.referenceGroundShift.ToString("0.000000", inv)
                + " замер=" + floorShiftMeasured.ToString("0.000000", inv)
                + " t=" + window.duoPlayers[0].LastScoredT.ToString("0.00", inv));
            checks.Assert(Math.Abs(floorShiftMeasured - window.referenceGroundShift) < 1e-6,
                "демонстрационный кадр игрока на полу: высота корня меньше эталона на поправку пола",
                "замер=" + floorShiftMeasured.ToString("0.000000", inv)
                + ", поле=" + window.referenceGroundShift.ToString("0.000000", inv));
            var rightScoreFrozen = window.duoPlayers[1].LastScore;
            var rightCovFrozen = window.duoPlayers[1].CoverageCount;
            var leftCovBeforeLoss = window.duoPlayers[0].CoverageCount;
            window.SetDuoDemoRightBody(null); // правое тело убрано (S8, T107f)
            await Task.Delay(300); // сразу после пропажи: меньше секунды
            window.shell.UpdateLayout();
            checks.Say("шаг=потеря-сразу stage=" + window.stage + " clock=" + window.ClockSeconds().ToString("0.00", inv)
                + " готов=" + lossReady + "/" + lossPrepared
                + " подсказка-п=" + window.game.ZoneHintElement(1).Visibility
                + " метка-п=" + window.game.ZoneScoreLine(1));
            checks.Assert(lossReady && lossPrepared,
                "перед потерей у обоих игроков есть оценка",
                "готов=" + lossReady + ", оценки=" + lossPrepared);
            checks.Assert(window.game.ZoneHintElement(1).Visibility == Visibility.Collapsed,
                "сразу после пропажи подсказки правого нет",
                "подсказка=" + window.game.ZoneHintElement(1).Visibility);
            await Task.Delay(1500); // место правого пустеет дольше секунды
            window.shell.UpdateLayout();
            checks.Say("шаг=потеря-через-1.5с clock=" + window.ClockSeconds().ToString("0.00", inv)
                + " подсказка-п=" + window.game.ZoneHintElement(1).Visibility
                + " метка-п=" + window.game.ZoneScoreLine(1)
                + " покрытие=" + window.duoPlayers[0].CoverageCount.ToString(inv) + "/" + window.duoPlayers[1].CoverageCount.ToString(inv));
            checks.Assert(window.game.ZoneHintElement(1).Visibility == Visibility.Visible,
                "через полторы секунды пустого места подсказка правого видна",
                "подсказка=" + window.game.ZoneHintElement(1).Visibility);
            checks.Assert(ReferenceEquals(window.duoPlayers[1].LastScore, rightScoreFrozen)
                        && window.duoPlayers[1].CoverageCount == rightCovFrozen,
                "процент правого замирает, накопитель покрытия правого не растёт",
                "оценка та же=" + ReferenceEquals(window.duoPlayers[1].LastScore, rightScoreFrozen).ToString(inv)
                + ", покрытие-п=" + window.duoPlayers[1].CoverageCount.ToString(inv)
                + " (до: " + rightCovFrozen.ToString(inv) + ")");
            checks.Assert(window.duoPlayers[0].CoverageCount > leftCovBeforeLoss,
                "накопитель покрытия левого растёт",
                "покрытие-л=" + window.duoPlayers[0].CoverageCount.ToString(inv)
                + " (до потери: " + leftCovBeforeLoss.ToString(inv) + ")");
            window.SetDuoDemoRightBody(WindowLoginState.DuoDemoReturnId); // возврат с новым идентификатором (S8, T107f)
            var leftCovAtReturn = window.duoPlayers[0].CoverageCount;
            var clockAtReturn = window.ClockSeconds();
            await Task.Delay(1000);
            window.shell.UpdateLayout();
            checks.Say("шаг=возврат clock=" + window.ClockSeconds().ToString("0.00", inv)
                + " подсказка-п=" + window.game.ZoneHintElement(1).Visibility
                + " метка-п=" + window.game.ZoneScoreLine(1)
                + " тело-п=" + window.attemptSlots.Slots[1].Id?.ToString(inv)
                + " покрытие=" + window.duoPlayers[0].CoverageCount.ToString(inv) + "/" + window.duoPlayers[1].CoverageCount.ToString(inv));
            checks.Assert(window.game.ZoneHintElement(1).Visibility == Visibility.Collapsed
                        && window.attemptSlots.Slots[1].Id == WindowLoginState.DuoDemoReturnId,
                "после возврата тела с новым идентификатором подсказка скрыта, место держит новое тело",
                "подсказка=" + window.game.ZoneHintElement(1).Visibility
                + ", тело=" + window.attemptSlots.Slots[1].Id?.ToString(inv));
            checks.Assert(!ReferenceEquals(window.duoPlayers[1].LastScore, rightScoreFrozen)
                        && window.duoPlayers[1].CoverageCount > rightCovFrozen,
                "оценка правого снова обновляется, покрытие растёт",
                "оценка новая=" + (!ReferenceEquals(window.duoPlayers[1].LastScore, rightScoreFrozen)).ToString(inv)
                + ", покрытие-п=" + window.duoPlayers[1].CoverageCount.ToString(inv)
                + " (до потери: " + rightCovFrozen.ToString(inv) + ")");
            checks.Assert(window.duoPlayers[0].CoverageCount > leftCovAtReturn && window.ClockSeconds() > clockAtReturn,
                "попытка не началась заново: накопитель левого не обнулился, время трека не сбросилось",
                "покрытие-л=" + window.duoPlayers[0].CoverageCount.ToString(inv)
                + " (на возврате: " + leftCovAtReturn.ToString(inv) + ")"
                + ", clock=" + window.ClockSeconds().ToString("0.00", inv)
                + " (на возврате: " + clockAtReturn.ToString("0.00", inv) + ")");

            // 16: «Сначала» при отсутствующем игроке (S8, T107f2): StartDuoAttempt обнуляет
            // LostSinceSec, поэтому сразу после перезапуска подсказки нет, через полторы
            // секунды она видна; время пустоты места EmptySinceSec переживает «Сначала» —
            // по нему подсказка горела бы сразу или не успевала за короткий трек.
            // Часы трека после R идут с нуля, запись 7 с — проверки успевают
            window.SendKey(Key.R); // попытка с начала
            window.SetDuoDemoRightBody(null); // правый игрок отсутствует с самого начала попытки
            await Task.Delay(300); // сразу после «Сначала»: потери меньше секунды
            window.shell.UpdateLayout();
            checks.Say("шаг=сначала-сразу clock=" + window.ClockSeconds().ToString("0.00", inv)
                + " подсказка-п=" + window.game.ZoneHintElement(1).Visibility
                + " потеря-п=" + (window.duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
            checks.Assert(window.game.ZoneHintElement(1).Visibility == Visibility.Collapsed,
                "сразу после «Сначала» при отсутствующем игроке подсказка правого скрыта",
                "подсказка=" + window.game.ZoneHintElement(1).Visibility
                + ", потеря-п=" + (window.duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
            await Task.Delay(1500); // потеря правого игрока дольше секунды
            window.shell.UpdateLayout();
            checks.Say("шаг=сначала-через-1.5с clock=" + window.ClockSeconds().ToString("0.00", inv)
                + " подсказка-п=" + window.game.ZoneHintElement(1).Visibility
                + " потеря-п=" + (window.duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
            checks.Assert(window.game.ZoneHintElement(1).Visibility == Visibility.Visible,
                "через полторы секунды после «Сначала» подсказка правого видна",
                "подсказка=" + window.game.ZoneHintElement(1).Visibility
                + ", потеря-п=" + (window.duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
            window.SetDuoDemoRightBody(WindowLoginState.DuoDemoRightId); // демонстрация возвращается к исходным телам
        }
    }
}
