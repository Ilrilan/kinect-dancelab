// Regression/DuoPlayStartRegression.cs — сегмент «попытка вдвоём в игре: вход в игру, старт
// с нуля, счёт, сетка трёх колонок, панель второго вида, метки зон» прогона duo (duel,
// раздел 4, T107d, T107e, S131-S132, нарезка DuoRegression.cs, T111f8sr15,
// specs/player/architecture.md): «Играть вдвоём» — библиотека, карточка записи, игра
// без отсчёта; попытка с нуля клавишей R, стороны по местам, через 6 секунд оценки
// различаются не меньше чем на 3 п.п.; игровой экран на три части — ширины колонок DuoLayout,
// панель второго вида в средней колонке поверх видео, над зонами имена и проценты.
// Код перенесён слово в слово (T111f8sr15); обращение к членам окна — через window,
// к журналу проверок — через checks.
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Сегмент «попытка вдвоём: вход в игру, старт с нуля, счёт, три колонки,
    /// второй вид» прогона duo (T107d, T107e, S131-S132).</summary>
    internal sealed class DuoPlayStartRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public DuoPlayStartRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            // 11: попытка вдвоём в игре без сенсора (duel, раздел 4, T107d, часть 2):
            // «Играть вдвоём» — библиотека, карточка записи, «Старт» — игра; попытка с нуля
            // клавишей R, по образцу регрессий music и ui
            window.preGame.LoginDuoPlayButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            checks.Say("шаг=игра-вдвоём-вход duo=" + window.duo + " screen=" + window.preGame.CurrentScreen
                + " stage=" + window.stage);
            checks.Assert(window.duo && window.playersCount == 2 && window.preGame.CurrentScreen == PreGameScreen.Menu,
                "«Играть вдвоём» открыл главное меню перед попыткой",
                "duo=" + window.duo + ", playersCount=" + window.playersCount.ToString(inv)
                + ", screen=" + window.preGame.CurrentScreen);
            window.OpenRecord(window.opts.Seq);
            var cardShown = await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
            checks.Assert(cardShown, "карточка записи открыта перед попыткой", "screen=" + window.preGame.CurrentScreen);
            // в игру — теми же шагами, что делает действие Record.Start строки «Старта»
            // карточки (StartRecord: LoadRecord + ShowPreGame(false)), но без отсчёта: в демо
            // носитель к «Старту» ещё не открыт,
            // счёт шёл бы во время отсчёта, и «Сначала» в его конце записала бы прерванную
            // попытку; попытка стартует клавишей R, по образцу регрессий music и ui
            window.LoadRecord(window.opts.Seq);
            window.ShowPreGame(false);
            var mediaReady = await MainWindow.WaitFor(() => window.carrierState.MediaOk, TimeSpan.FromSeconds(15));
            checks.Say("шаг=игра stage=" + window.stage + " track=" + (window.track != null ? "загружен" : "нет")
                + " mediaOk=" + window.carrierState.MediaOk + " videoOk=" + window.carrierState.VideoOk);
            checks.Assert(window.stage == Stage.Play && window.track != null && mediaReady,
                "запись загружена, игра открыта",
                "stage=" + window.stage + ", track=" + (window.track != null ? "загружен" : "нет")
                + ", mediaOk=" + window.carrierState.MediaOk + ", videoOk=" + window.carrierState.VideoOk);

            // попытка с нуля: R рестартует носитель и заново закрепляет игроков, счётчики пустые;
            // проверки идут сразу после клавиши — демо-счёт начинается с первого же тика
            window.Checks.StagePlay(window.paused ? PlaySteps.Paused : PlaySteps.Playing); // игра открыта без отсчёта: автомат ставится на шаг, который описывают флаги окна, прямо перед клавишей R; строку Restart ведёт автомат (C0)
            window.SendKey(Key.R);
            checks.Assert(window.ClockSeconds() < 1.0, "после старт-R время трека меньше секунды",
                "clock=" + window.ClockSeconds().ToString("0.000", inv));
            checks.Assert(window.duoPlayers[0].Scorer != null && window.duoPlayers[1].Scorer != null
                        && window.duoPlayers[0].LastScore == null && window.duoPlayers[1].LastScore == null
                        && window.duoPlayers[0].CoverageCount == 0 && window.duoPlayers[1].CoverageCount == 0
                        && !window.duoPlayers[0].AttemptOpen && !window.duoPlayers[1].AttemptOpen,
                "попытка стартует с нуля: счётчики игроков новые, оценки и накопители пустые",
                "scorers=" + (window.duoPlayers[0].Scorer != null).ToString(inv) + "/" + (window.duoPlayers[1].Scorer != null).ToString(inv)
                + ", coverage=" + window.duoPlayers[0].CoverageCount.ToString(inv) + "/" + window.duoPlayers[1].CoverageCount.ToString(inv)
                + ", open=" + window.duoPlayers[0].AttemptOpen + "/" + window.duoPlayers[1].AttemptOpen);
            checks.Assert(window.duoPlayers[0].Side == PlayerSide.Left && window.duoPlayers[1].Side == PlayerSide.Right
                        && window.duoPlayers[0].BodyId == WindowLoginState.DuoDemoLeftId && window.duoPlayers[1].BodyId == WindowLoginState.DuoDemoRightId
                        && window.attemptSlots.Slots[0].Id == WindowLoginState.DuoDemoLeftId && window.attemptSlots.Slots[1].Id == WindowLoginState.DuoDemoRightId,
                "стороны закреплены: Аня слева, Гость справа",
                "left=" + window.duoPlayers[0].Side + "/тело " + window.duoPlayers[0].BodyId
                + ", right=" + window.duoPlayers[1].Side + "/тело " + window.duoPlayers[1].BodyId
                + ", места=" + window.attemptSlots.Slots[0].Id?.ToString(inv) + "/" + window.attemptSlots.Slots[1].Id?.ToString(inv));
            await Task.Delay(300);
            checks.Say("шаг=старт(R) clock=" + window.ClockSeconds().ToString("0.000", inv)
                + " left=" + window.duoPlayers[0].Name + "@" + window.duoPlayers[0].Side + "/тело " + window.duoPlayers[0].BodyId
                + " right=" + window.duoPlayers[1].Name + "@" + window.duoPlayers[1].Side + "/тело " + window.duoPlayers[1].BodyId);

            // 6 секунд игры: у обоих есть оценка, итоги различаются не меньше чем на 3
            // процентных пункта (правый — эталон на 2 с раньше, T107e: сдвиг скорера с окном
            // 0.35 с отставание не догоняет)
            await Task.Delay(6000);
            var leftScore = window.duoPlayers[0].LastScore;
            var rightScore = window.duoPlayers[1].LastScore;
            checks.Say("шаг=6-секунд left=" + (leftScore != null ? (leftScore.Total01 * 100).ToString("0.0", inv) + "%" : "нет")
                + " right=" + (rightScore != null ? (rightScore.Total01 * 100).ToString("0.0", inv) + "%" : "нет")
                + " clock=" + window.ClockSeconds().ToString("0.00", inv));
            checks.Assert(leftScore != null && rightScore != null,
                "через 6 секунд игры у обоих игроков есть оценка",
                "left=" + (leftScore != null).ToString(inv) + ", right=" + (rightScore != null).ToString(inv));
            checks.Assert(leftScore != null && rightScore != null
                        && Math.Abs(leftScore.Total01 - rightScore.Total01) >= 0.03,
                "оценки игроков различаются не меньше чем на 3 процентных пункта",
                "left=" + (leftScore != null ? (leftScore.Total01 * 100).ToString("0.0", inv) : "нет")
                + "%, right=" + (rightScore != null ? (rightScore.Total01 * 100).ToString("0.0", inv) : "нет") + "%");

            // часть 3, игровой экран на три части, попытка ещё идёт (duel, S4-S6, T107e):
            // duoViews вместо views, ширины колонок DuoLayout, метки зон с именами и процентами
            window.shell.UpdateLayout();
            var leftWidth = window.duoScreen.LeftZone.ActualWidth;
            var centerWidth = window.duoCenter.ActualWidth;
            var rightWidth = window.duoScreen.RightZone.ActualWidth;
            var areaWidth = window.duoScreen.DuoViews.ActualWidth;
            checks.Say("шаг=три-колонки duoViews=" + window.duoScreen.DuoViews.Visibility + " left=" + leftWidth.ToString("0.0", inv)
                + " center=" + centerWidth.ToString("0.0", inv) + " right=" + rightWidth.ToString("0.0", inv)
                + " area=" + areaWidth.ToString("0.0", inv)
                + " метки=" + window.game.ZoneScoreLine(0) + " / " + window.game.ZoneScoreLine(1));
            checks.Assert(window.duoScreen.DuoViews.Visibility == Visibility.Visible && window.views.Visibility == Visibility.Collapsed
                        && areaWidth > 100,
                "на игровом экране вдвоём сетка трёх колонок вместо views",
                "duoViews=" + window.duoScreen.DuoViews.Visibility + ", views=" + window.views.Visibility
                + ", area=" + areaWidth.ToString("0.0", inv));
            checks.Assert(Math.Abs(leftWidth - centerWidth) <= 1.0 && Math.Abs(centerWidth - rightWidth) <= 1.0
                        && Math.Abs((leftWidth + centerWidth + rightWidth) - areaWidth) <= 1.0,
                "ширины трёх частей равны в пределах 1 пикселя и в сумме дают ширину области",
                "left=" + leftWidth.ToString("0.0", inv) + ", center=" + centerWidth.ToString("0.0", inv)
                + ", right=" + rightWidth.ToString("0.0", inv)
                + ", area=" + areaWidth.ToString("0.0", inv));
            // два ракурса к начатой попытке (T109ze-a8, S131): тем же членом окна, что голос
            // «два ракурса» на паузе в наборе ui, — SetViewsCount ставит число и сразу
            // сохраняет демонстрационный файл настройки; прежнее число возвращается после блока
            var duoViewsBefore = window.viewsFeature.ViewCount;
            window.SetViewsCount(2);
            var duoMedia2 = await MainWindow.WaitFor(() => window.carrierState.Media2Ok || window.media2.Visibility == Visibility.Collapsed, TimeSpan.FromSeconds(15));
            await Task.Delay(300); // тик попытки кормит слои игроков второй сцены (S6, T109ze-b)
            window.shell.UpdateLayout();
            checks.Say("шаг=два-ракурса-вдуо было=" + duoViewsBefore.ToString(inv) + " media2Ok=" + window.carrierState.Media2Ok
                + " media2=" + window.media2.Visibility + " открылся=" + duoMedia2.ToString(inv));
            if (window.viewsFeature.ViewCount == 2)
            {
                // второй вид в парной игре (S131, T109zb, T109ze-a2): панель лежит в средней
                // колонке поверх сцены, ширина — 32 процента ширины панели сцены
                window.shell.UpdateLayout();
                checks.Assert(window.ghostPanel.Parent == window.duoCenter && window.secondViewPanel.Visibility == Visibility.Visible,
                    "в парной игре панель второго вида в средней колонке",
                    "родитель-сцены=" + (window.ghostPanel.Parent == window.duoCenter ? "duoCenter" : "views")
                    + ", панель=" + window.secondViewPanel.Visibility);
                var expectedPanelW = window.ghostPanel.ActualWidth * 0.32;
                checks.Assert(window.secondViewPanel.Width > 0 && window.secondViewPanel.Width <= expectedPanelW + 1.0,
                    "ширина панели второго вида — 32% ширины панели сцены (ужатие по высоте только уменьшает)",
                    "ширина=" + window.secondViewPanel.Width.ToString("0.0", inv)
                    + ", граница=" + expectedPanelW.ToString("0.0", inv));
                // панель второго вида поверх видео (S131, S132, T109zg): отдельный ребёнок
                // средней колонки, по порядку наложения выше панели видео и видима; не выше
                // двух третей высоты колонки, в правом нижнем углу — призраков игроков боковых
                // зон не закрывает
                checks.Assert(window.secondViewPanel.Parent == window.duoCenter
                        && window.duoCenter.Children.IndexOf(window.secondViewPanel) > window.duoCenter.Children.IndexOf(window.videoPanel)
                        && window.secondViewPanel.Visibility == Visibility.Visible,
                    "в парной игре панель второго вида в средней колонке поверх панели видео",
                    "родитель=" + (window.secondViewPanel.Parent == window.duoCenter
                        ? "duoCenter"
                        : window.secondViewPanel.Parent?.GetType().Name ?? "null")
                    + ", порядок=" + window.duoCenter.Children.IndexOf(window.secondViewPanel).ToString(inv) + ">"
                    + window.duoCenter.Children.IndexOf(window.videoPanel).ToString(inv)
                    + ", панель=" + window.secondViewPanel.Visibility);
                // высота окна второго вида (S5, T109ze-a2): не выше двух третей duoCenter всегда;
                // не выше 90 процентов высоты панели сцены только при положительной высоте панели
                // (так считает SecondViewLayout), допуск 1 пиксель
                var sceneHeight = window.ghostPanel.ActualHeight; // предел 90 процентов пропускается, пока высота панели не положительна (T109ze-a4)
                checks.Assert(window.secondViewPanel.Height <= window.duoCenter.ActualHeight * 2.0 / 3.0 + 1.0
                        && (sceneHeight <= 0
                            || window.secondViewPanel.Height <= sceneHeight * 0.9 + 1.0),
                    sceneHeight <= 0
                        ? "панель второго вида не выше двух третей duoCenter (предел панели сцены пропущен: высота панели не положительна)"
                        : "панель второго вида не выше двух третей duoCenter и 90 процентов панели сцены",
                    "высота=" + window.secondViewPanel.Height.ToString("0.0", inv)
                    + ", ширина=" + window.secondViewPanel.Width.ToString("0.0", inv)
                    + ", две трети=" + (window.duoCenter.ActualHeight * 2.0 / 3.0).ToString("0.0", inv)
                    + ", панель сцены=" + sceneHeight.ToString("0.0", inv));
                // частей две, когда media2 показан (S1, T109ze-a4): высота окна сходится
                // с шириной — части 16:9 ширины содержимого (ширина минус рамка) плюс рамка,
                // допуск 1 пиксель
                var secondParts = window.media2.Visibility == Visibility.Visible ? 2.0 : 1.0;
                checks.Assert(Math.Abs(window.secondViewPanel.Height
                        - ((window.secondViewPanel.Width - SecondViewLayout.FrameBorderPx) * 9.0 / 16.0 * secondParts
                            + SecondViewLayout.FrameBorderPx)) <= 1.0,
                    "высота окна второго вида сходится с числом частей: две при показанном media2",
                    "высота=" + window.secondViewPanel.Height.ToString("0.0", inv)
                    + ", ширина=" + window.secondViewPanel.Width.ToString("0.0", inv)
                    + ", частей=" + secondParts.ToString("0", inv));
                // слои игроков второй сцены (S6, T109ze-b): показаны при двух ракурсах, угол
                // тот же, что у второй сцены; попытка идёт с клавиши R — оба слоя получили
                // кадры демо-игроков. Видимость слоёв ставится тиком второй сцены: на каждом
                // тике UpdateSecondSceneView зовёт ShowSecondSceneLayers, при отказе второго
                // носителя его зовёт Media2Failed, SetViewsCount слои сворачивает, поэтому
                // ждём факт опросом, потом проверка с прежним именем
                await PollWait.Until(() => window.secondUserLeft.Visibility == Visibility.Visible && window.secondUserRight.Visibility == Visibility.Visible, TimeSpan.FromSeconds(8));
                checks.Assert(window.secondUserLeft.Visibility == Visibility.Visible
                            && window.secondUserRight.Visibility == Visibility.Visible,
                    "в парной игре при двух ракурсах слои игроков второй сцены показаны",
                    "левый слой " + (window.secondUserLeft.Visibility == Visibility.Visible ? "виден" : "не виден, " + window.secondUserLeft.Visibility)
                    + ", правый слой " + (window.secondUserRight.Visibility == Visibility.Visible ? "виден" : "не виден, " + window.secondUserRight.Visibility));
                checks.Assert(Math.Abs(window.secondUserLeft.CameraYawRad - window.secondGhost.CameraYawRad) < 1e-9
                            && Math.Abs(window.secondUserRight.CameraYawRad - window.secondGhost.CameraYawRad) < 1e-9,
                    "угол слоёв игроков равен углу второй сцены",
                    "yaw=" + window.secondGhost.CameraYawRad.ToString("0.000", inv)
                    + ", левый=" + window.secondUserLeft.CameraYawRad.ToString("0.000", inv)
                    + ", правый=" + window.secondUserRight.CameraYawRad.ToString("0.000", inv));
                // кадры слоёв кормит тик попытки (UpdateZoneSide зовёт SetUser кадром игрока,
                // DuoZoneRenderer): ждём якорь и кадр каждого слоя опросом, потом проверка
                // с прежним именем
                await PollWait.Until(() => window.secondUserLeft.UserAnchor != null && window.secondUserLeft.UserBounds() != null
                    && window.secondUserRight.UserAnchor != null && window.secondUserRight.UserBounds() != null, TimeSpan.FromSeconds(8));
                checks.Assert(window.secondUserLeft.UserAnchor != null && window.secondUserLeft.UserBounds() != null
                            && window.secondUserRight.UserAnchor != null && window.secondUserRight.UserBounds() != null,
                    "после старта попытки оба слоя игроков получили кадры",
                    "левый слой " + (window.secondUserLeft.UserAnchor == null ? "нет якоря" : "якорь есть")
                        + (window.secondUserLeft.UserBounds() == null ? ", нет кадра" : ", кадр получен")
                        + ", правый слой " + (window.secondUserRight.UserAnchor == null ? "нет якоря" : "якорь есть")
                        + (window.secondUserRight.UserBounds() == null ? ", нет кадра" : ", кадр получен"));
                checks.Say("шаг=второй-вид-вдуо сегмент=play панель=" + window.secondViewPanel.Visibility
                    + " ширина=" + window.secondViewPanel.Width.ToString("0.0", inv)
                    + " высота=" + window.secondViewPanel.Height.ToString("0.0", inv)
                    + " центр=" + window.duoCenter.ActualWidth.ToString("0.0", inv)
                    + " слои=" + (window.secondUserLeft.UserBounds() != null).ToString(inv) + "/"
                    + (window.secondUserRight.UserBounds() != null).ToString(inv)
                    + " media2Ok=" + window.carrierState.Media2Ok + " второй=" + window.secondViewCorrections.ToString(inv));
            }
            // восстановление прежнего числа ракурсов по образцу набора ui (S136, SW6): окну
            // возвращается прежнее число ракурсов (при прежнем числе 1 окно возвращается к одному
            // ракурсу), а демонстрационный файл настройки всегда записывается с одним ракурсом,
            // как в образце набора ui — исходное состояние следующих сегментов и регрессий (T109ze-a8)
            if (duoViewsBefore == 1)
            {
                window.SetViewsCount(1);
                await Task.Delay(300);
            }
            checks.Assert(window.viewsFeature.ViewCount == duoViewsBefore, "число видов возвращено к исходному",
                "viewCount=" + window.viewsFeature.ViewCount.ToString(inv) + ", было=" + duoViewsBefore.ToString(inv));
            AppearanceStore.Save(window.settingsState.AppearancePath, new AppearanceSettings(1, window.viewsFeature.SecondViewCamera));
            var leftPct = Math.Round((window.duoPlayers[0].LastScore?.Running01 ?? 0) * 100);
            var rightPct = Math.Round((window.duoPlayers[1].LastScore?.Running01 ?? 0) * 100);
            checks.Assert(window.game.ZoneScoreLine(0).Contains("Аня")
                        && Regex.IsMatch(window.game.ZoneScoreLine(0), @"\d+%")
                        && window.game.ZoneScoreLine(1).Contains("Гость")
                        && Regex.IsMatch(window.game.ZoneScoreLine(1), @"\d+%")
                        && Math.Abs(leftPct - rightPct) >= 3,
                "над зонами имена и проценты, различаются не меньше чем на 3 процентных пункта",
                "left=" + window.game.ZoneScoreLine(0) + ", right=" + window.game.ZoneScoreLine(1)
                + ", пункты=" + Math.Abs(leftPct - rightPct).ToString("0", inv));
        }
    }
}
