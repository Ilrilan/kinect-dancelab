// Regression/DuoNoVideoRegression.cs — сегмент «попытка вдвоём на записи без видео: обе
// зоны, центр с эталоном, ракурсы, масштаб зон, поза остановки» прогона duo (duel,
// T107e, T107f, T108b, T109le, S101-S103, S133, S155, нарезка DuoRegression.cs, T111f8sr15,
// specs/player/architecture.md): у записи без видео (gLO_sFM_cAll_d14_mLO1_ch09) обе
// зоны на месте, в центре призрак эталона без видео; кнопка ракурса видна, выбор положения 1
// поворачивает центральный эталон, зоны остаются фронтальными; верх призрака эталона в зоне
// не срезан; синтетический кадр StopPoseDemo.Pose() ставит паузу с меню паузы, «Продолжить»
// продолжает попытку. Код перенесён слово в слово (T111f8sr15); обращение к членам окна —
// через window, к журналу проверок — через checks.
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Сегмент «попытка вдвоём на записи без видео: зоны, эталон в центре, ракурсы,
    /// масштаб, поза остановки» прогона duo (T107e, T107f, T108b, T109le).</summary>
    internal sealed class DuoNoVideoRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly CultureInfo inv;

        public DuoNoVideoRegression(MainWindow window, RegressionChecks checks, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.inv = inv;
        }

        public async Task Run()
        {
            // 13: игровая попытка вдвоём на записи без видео (duel, S4-S5, T107e):
            // в центре призрак эталона без призрака пользователя, обе зоны на месте.
            // Видимую проверку центра делает снимок game-duo-no-video.png (раздел 5 спеки).
            // Запись без видео — gLO_sFM_cAll_d14_mLO1_ch09 («Танцор 14 · без видео»,
            // так же её использует регрессия каталога); у mLO1_ch01 из брифа видеофайл
            // есть в data/aist/video/10M, она запись С видео
            window.OpenRecord(window.opts.Seq);
            await MainWindow.WaitFor(() => window.preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
            window.preGame.PlayersTwoButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            const string noVideoSeq = "gLO_sFM_cAll_d14_mLO1_ch09";
            window.LoadRecord(noVideoSeq);
            window.ShowPreGame(false);
            var noVideoReady = await MainWindow.WaitFor(() => window.stage == Stage.Play && window.track != null, TimeSpan.FromSeconds(12));
            window.Checks.StagePlay(window.paused ? PlaySteps.Paused : PlaySteps.Playing); // игра открыта без отсчёта: автомат ставится на шаг, который описывают флаги окна, прямо перед клавишей R; строку Restart ведёт автомат (C0)
            window.SendKey(Key.R);
            await Task.Delay(2000);
            window.shell.UpdateLayout();
            var noVideoBounds = window.ghost.ReferenceBounds();
            checks.Say("шаг=без-видео videoOk=" + window.carrierState.VideoOk + " duoViews=" + window.duoScreen.DuoViews.Visibility
                + " videoPanel=" + window.videoPanel.Visibility + " ghostPanel=" + window.ghostPanel.Visibility
                + " эталон=" + (!noVideoBounds.IsEmpty).ToString(inv)
                + " метки=" + window.game.ZoneScoreLine(0) + " / " + window.game.ZoneScoreLine(1));
            checks.Assert(noVideoReady && !window.carrierState.VideoOk,
                "запись без видео загружена", "videoOk=" + window.carrierState.VideoOk + ", stage=" + window.stage);
            checks.Assert(!noVideoBounds.IsEmpty,
                "в центре призрак эталона", "bounds=" + noVideoBounds.ToString(inv));
            checks.Assert(window.duoScreen.DuoViews.Visibility == Visibility.Visible
                        && window.duoScreen.LeftZone.Visibility == Visibility.Visible
                        && window.duoScreen.RightZone.Visibility == Visibility.Visible
                        && window.ghostPanel.Visibility == Visibility.Visible
                        && window.videoPanel.Visibility == Visibility.Collapsed,
                "обе зоны на месте, в центре сцена с эталоном вместо видео",
                "duoViews=" + window.duoScreen.DuoViews.Visibility
                + ", зоны=" + window.duoScreen.LeftZone.Visibility + "/" + window.duoScreen.RightZone.Visibility
                + ", центр=" + window.ghostPanel.Visibility + "/" + window.videoPanel.Visibility);
            // два ракурса к начатой попытке (T109ze-a8, S133): тем же членом окна, что голос
            // «два ракурса» на паузе в наборе ui, — SetViewsCount; у записи без видео файла
            // второй камеры нет: вторая сцена одна (media2 закрыт), прежнее число возвращается
            // после блока
            var duoViewsBefore = window.viewsFeature.ViewCount;
            window.SetViewsCount(2);
            await Task.Delay(300); // тик попытки кормит слои игроков второй сцены (S6, T109ze-b)
            window.shell.UpdateLayout();
            if (window.viewsFeature.ViewCount == 2)
            {
                // второй вид у записи без видео (S133, T109zb): второй призрак под углом
                // второй камеры, носитель второго вида не открывается
                checks.Assert(window.secondViewPanel.Visibility == Visibility.Visible
                            && window.media2.Visibility == Visibility.Collapsed
                            && window.secondGhost.Visibility == Visibility.Visible
                            && !window.carrierState.Media2Ok && window.carrierState.CurrentVideoFile2 == null,
                    "у записи без видео второй вид — призрак второй камеры",
                    "панель=" + window.secondViewPanel.Visibility + ", media2=" + window.media2.Visibility
                    + ", призрак=" + window.secondGhost.Visibility + ", media2Ok=" + window.carrierState.Media2Ok);
                checks.Assert(Math.Abs(window.secondGhost.CameraYawRad - ViewsFeature.YawRad(window.viewsFeature.SecondViewCamera)) < 1e-9,
                    "второй призрак повёрнут на камеру второго вида",
                    "yaw=" + window.secondGhost.CameraYawRad.ToString("0.000", inv)
                    + ", ожидался=" + ViewsFeature.YawRad(window.viewsFeature.SecondViewCamera).ToString("0.000", inv)
                    + ", камера=" + window.viewsFeature.SecondViewCamera);
                // слои игроков второй сцены (S6, T109ze-b): показаны, под углом второй сцены;
                // попытка стартовала по R — оба слоя получили кадры игроков. Видимость слоёв
                // ставится тиком второй сцены: на каждом тике UpdateSecondSceneView зовёт
                // ShowSecondSceneLayers, при отказе второго носителя его зовёт Media2Failed,
                // SetViewsCount слои сворачивает, поэтому ждём факт опросом, потом проверка
                // с прежним именем
                await PollWait.Until(() => window.secondUserLeft.Visibility == Visibility.Visible && window.secondUserRight.Visibility == Visibility.Visible, TimeSpan.FromSeconds(8));
                checks.Assert(window.secondUserLeft.Visibility == Visibility.Visible
                            && window.secondUserRight.Visibility == Visibility.Visible,
                    "у записи без видео слои игроков второй сцены показаны",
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
                // окно второго вида из одной части (S133): media2 закрыт, высота сходится с
                // шириной — часть 16:9 ширины содержимого (ширина минус рамка) плюс рамка,
                // допуск 1 пиксель; предел высоты (S5, T109ze-a2): не выше двух третей duoCenter
                window.shell.UpdateLayout();
                checks.Assert(Math.Abs(window.secondViewPanel.Height
                            - ((window.secondViewPanel.Width - SecondViewLayout.FrameBorderPx) * 9.0 / 16.0
                                + SecondViewLayout.FrameBorderPx)) <= 1.0,
                    "у записи без видео окно второго вида из одной части",
                    "высота=" + window.secondViewPanel.Height.ToString("0.0", inv)
                    + ", ширина=" + window.secondViewPanel.Width.ToString("0.0", inv));
                checks.Assert(window.secondViewPanel.Height <= window.duoCenter.ActualHeight * 2.0 / 3.0 + 1.0,
                    "панель второго вида не выше двух третей duoCenter (без видео)",
                    "высота=" + window.secondViewPanel.Height.ToString("0.0", inv)
                    + ", две трети=" + (window.duoCenter.ActualHeight * 2.0 / 3.0).ToString("0.0", inv));
                checks.Say("шаг=второй-вид-вдуо сегмент=novideo панель=" + window.secondViewPanel.Visibility
                    + " ширина=" + window.secondViewPanel.Width.ToString("0.0", inv)
                    + " высота=" + window.secondViewPanel.Height.ToString("0.0", inv)
                    + " центр=" + window.duoCenter.ActualWidth.ToString("0.0", inv)
                    + " media2=" + window.media2.Visibility
                    + " слои=" + (window.secondUserLeft.UserBounds() != null).ToString(inv) + "/"
                    + (window.secondUserRight.UserBounds() != null).ToString(inv));
            }
            // восстановление прежнего числа ракурсов по образцу набора ui (S136, SW6): окну
            // возвращается прежнее число ракурсов (при прежнем числе 1 окно возвращается к одному
            // ракурсу), а демонстрационный файл настройки всегда записывается с одним ракурсом,
            // как в образце набора ui — исходное состояние следующих проверок и регрессий (T109ze-a8)
            if (duoViewsBefore == 1)
            {
                window.SetViewsCount(1);
                await Task.Delay(300);
            }
            checks.Assert(window.viewsFeature.ViewCount == duoViewsBefore, "число видов возвращено к исходному",
                "viewCount=" + window.viewsFeature.ViewCount.ToString(inv) + ", было=" + duoViewsBefore.ToString(inv));
            AppearanceStore.Save(window.settingsState.AppearancePath, new AppearanceSettings(1, window.viewsFeature.SecondViewCamera));
            checks.Assert(window.game.ZoneScoreLine(0).Contains("Аня")
                        && window.game.ZoneScoreLine(1).Contains("Гость"),
                "метки зон называют игроков", "left=" + window.game.ZoneScoreLine(0)
                + ", right=" + window.game.ZoneScoreLine(1));

            // ракурсы без видео в игре вдвоём (T108b, specs/player/catalog.md, раздел 13):
            // кнопка ракурса видна, выбор положения 1 поворачивает центральный эталон,
            // зоны игроков остаются фронтальными
            checks.Assert(window.game.CameraButtonElement.Visibility == Visibility.Visible,
                "кнопка ракурса видна у записи без видео", "кнопка=" + window.game.CameraButtonElement.Visibility);
            var zoneLeftYawBefore = window.duoScreen.ZoneGhostLeft.CameraYawRad;
            var zoneRightYawBefore = window.duoScreen.ZoneGhostRight.CameraYawRad;
            window.SwitchAngle("c01");
            window.shell.UpdateLayout();
            checks.Say("шаг=ракурс-без-видео yaw=" + window.ghost.CameraYawRad.ToString("0.000", inv)
                + " подпись=" + ((TextBlock)window.game.CameraTextElement).Text
                + " зоны=" + window.duoScreen.ZoneGhostLeft.CameraYawRad.ToString("0.000", inv)
                + "/" + window.duoScreen.ZoneGhostRight.CameraYawRad.ToString("0.000", inv));
            checks.Assert(window.ghost.CameraYawRad == ViewsFeature.YawRad("c01"),
                "выбор положения 1 поворачивает центральный эталон",
                "yaw=" + window.ghost.CameraYawRad.ToString("0.000", inv) + " против " + ViewsFeature.YawRad("c01").ToString("0.000", inv));
            checks.Assert(window.duoScreen.ZoneGhostLeft.CameraYawRad == zoneLeftYawBefore && window.duoScreen.ZoneGhostRight.CameraYawRad == zoneRightYawBefore,
                "зоны игроков остались фронтальными",
                "left=" + window.duoScreen.ZoneGhostLeft.CameraYawRad.ToString("0.000", inv) + " против " + zoneLeftYawBefore.ToString("0.000", inv)
                + ", right=" + window.duoScreen.ZoneGhostRight.CameraYawRad.ToString("0.000", inv) + " против " + zoneRightYawBefore.ToString("0.000", inv));

            // часть 4, T107f: верх призрака эталона в зоне — и на записи без видео
            var noVideoZoneLeftBounds = window.duoScreen.ZoneGhostLeft.ReferenceBounds();
            var noVideoZoneRightBounds = window.duoScreen.ZoneGhostRight.ReferenceBounds();
            checks.Say("шаг=масштаб-без-видео верх-л=" + (noVideoZoneLeftBounds.IsEmpty ? "нет" : noVideoZoneLeftBounds.Top.ToString("0.0", inv))
                + " верх-п=" + (noVideoZoneRightBounds.IsEmpty ? "нет" : noVideoZoneRightBounds.Top.ToString("0.0", inv))
                + " высота-зоны=" + window.duoScreen.ZoneGhostLeft.ActualHeight.ToString("0.0", inv));
            checks.Assert(!noVideoZoneLeftBounds.IsEmpty && !noVideoZoneRightBounds.IsEmpty
                        && noVideoZoneLeftBounds.Top >= 4 && noVideoZoneRightBounds.Top >= 4,
                "верх призрака эталона в зоне ниже верха холста не меньше чем на 4 пикселя (без видео)",
                "left=" + (noVideoZoneLeftBounds.IsEmpty ? "нет" : noVideoZoneLeftBounds.Top.ToString("0.0", inv))
                + ", right=" + (noVideoZoneRightBounds.IsEmpty ? "нет" : noVideoZoneRightBounds.Top.ToString("0.0", inv)));

            // T109le: поза остановки игрока в игре вдвоём (S101, S103): синтетический кадр
            // StopPoseDemo.Pose() в трекеры игроков — срабатывание любого ставит паузу
            // с меню паузы; продолжение тем же путём, что и одному
            checks.Assert(window.carrierState.MediaOk, "у записи без видео открыт носитель (музыка) для паузы позой",
                "mediaOk=" + window.carrierState.MediaOk + ", media=" + (window.media.Source != null ? "есть" : "нет"));
            checks.Say("шаг=дуо-поза интервалов=" + window.stopPoseIntervals.Count.ToString(inv));
            window.debugPanel.SpeedSlider.Value = 1.0;
            window.media.Position = TimeSpan.Zero;
            var duoRewound = await MainWindow.WaitFor(() => window.ClockSeconds() <= 0.3, TimeSpan.FromSeconds(3));
            checks.Assert(duoRewound, "носитель duo на нуле перед позой остановки",
                "clock=" + window.ClockSeconds().ToString("0.000", inv) + "s, paused=" + window.paused);
            var duoStopClock = window.ClockSeconds();
            window.stopPoseDemoFrame = StopPoseDemo.Pose();
            var duoStopFired = await MainWindow.WaitFor(() => window.paused && window.stopPoseRollback && window.pauseMenuOpen, TimeSpan.FromSeconds(10));
            checks.Assert(duoStopFired, "поза остановки игрока вдвоём ставит паузу с меню паузы",
                "paused=" + window.paused + ", откат=" + window.stopPoseRollback + ", menu=" + window.pauseMenuOpen
                + ", интервалов=" + window.stopPoseIntervals.Count.ToString(inv));
            checks.Assert(Math.Abs(window.attemptFeature.StopPoseStartClock - duoStopClock) <= 0.5,
                "отметка отката duo — часы трека на начало позы",
                "начало=" + window.attemptFeature.StopPoseStartClock.ToString("0.000", inv) + ", старт=" + duoStopClock.ToString("0.000", inv));
            window.shell.UpdateLayout();
            var duoMenuTargets = window.CollectPauseGestureTargets();
            checks.Assert(duoMenuTargets.Count == 5 && duoMenuTargets.All(t => t.Element is Button)
                && ReferenceEquals(duoMenuTargets[0].Element, window.game.NoButton),
                "в меню паузы вдвоём целей пять: «Нет» шапки первой и четыре кнопки меню (S155)",
                "целей=" + duoMenuTargets.Count.ToString(inv));
            var duoResumeButton = MainWindow.FindButtonByText(window.game.PauseMenuRoot!, "Продолжить");
            duoResumeButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // откат к началу позы (S102)
            window.stopPoseDemoFrame = null;
            await Task.Delay(300);
            var duoResumed = await MainWindow.WaitFor(() => !window.paused && !window.pauseMenuOpen, TimeSpan.FromSeconds(8));
            checks.Assert(duoResumed, "после «Продолжить» попытка вдвоём продолжилась",
                "paused=" + window.paused + ", menu=" + window.pauseMenuOpen);
        }
    }
}
