// Regression/PreGameRegression.cs — автоматическая проверка pregame (RunPreGameRegression).
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>Регрессия ступеней и запуска из карточки (specs/player/trial-pre-game.md, S66, S69, T70):
        /// старт на PreGame без записи, «Старт» карточки открывает Play с записью, «К трекам» возвращает
        /// с видео на паузе и без перезапуска сенсора, отладка открывается с той же записью.</summary>
        private async Task RunPreGameRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-pregame.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var failures = new List<string>();
            void Say(string line) => log.Say(line);
            void Assert(bool ok, string name, string detail)
            {
                log.StepName = name;
                journal?.Reason("регрессия"); // состояния в проверках меняет программа (T110ad2, контракт «Регрессии»)
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            ApplyTuning(TuningSettings.Default); // страховка от грязного демо-файла настроек: прогон начинается с умолчания (T110ae4)
            saySink = line => Say(line); // строки ритуала («сходство N») идут в лог регрессии (specs/player/trial-labels.md, S3)
            var previewSessionsBefore = PreviewSessionDirCount(); // число папок проверочных сеансов до прогона (T110ad2)
            string Tr() => track == null ? "null" : "загружен";

            // границы элемента внутри площади (T110g2): экраны до трека стоят в площади, у корня
            // chrome размеры площади; допуск 0,5 — как у проверок рамки входа вдвоём
            bool InPlayArea(Rect bounds) => !bounds.IsEmpty && bounds.Left >= -0.5 && bounds.Top >= -0.5
                && bounds.Right <= preGame.Root.ActualWidth + 0.5
                && bounds.Bottom <= preGame.Root.ActualHeight + 0.5;

            void AssertLoginPanelsInArea() // панели «Эталон» и «Вы» целиком в площади (T110g2, S122)
            {
                shell.UpdateLayout();
                var leaderLabelBounds = preGame.LoginLeaderLabelBounds;
                var leaderFrameBounds = preGame.LoginLeaderFrameBounds;
                var userLabelBounds = preGame.LoginUserLabelBounds;
                var userFrameBounds = preGame.LoginUserFrameBounds;
                Assert(InPlayArea(leaderLabelBounds) && InPlayArea(leaderFrameBounds)
                        && InPlayArea(userLabelBounds) && InPlayArea(userFrameBounds),
                    "панели «Эталон» и «Вы» целиком в площади: подписи и рамки не обрезаны",
                    "leaderLabel=" + leaderLabelBounds.ToString(inv) + ", leaderFrame="
                    + leaderFrameBounds.ToString(inv) + ", userLabel=" + userLabelBounds.ToString(inv)
                    + ", userFrame=" + userFrameBounds.ToString(inv));
            }

            // файл сцены запуска — известное исходное состояние (T109li): прежние прогоны T109t1
            // оставляют в нём экран и пол, а шаг ритуала ниже проверяет, что демо-прогон пол из
            // кадра не пишет. Курсору жеста это не мешает: в регрессии без сенсора он всегда по
            // демо-сцене (GestureScreenPlane), а шаги T109s и T109t1 дают файлу своё сами
            scene = SceneSettings.Empty;
            preGame.SetScene(scene);
            SceneStore.Save(scenePath, new SceneStoreState(scene, new List<SceneSettings>()));

            // точка наведения внутри зоны элемента: центр кнопки, сдвинутый к свободному краю его зоны.
            // На плотных экранах зоны соседей подрезаны зазором, и центр кнопки может остаться в чужой
            // зоне (S99); дамп зон пишется в лог регрессии (список экранов на переразбивку, T109g)
            (double X, double Y) ZoneAim(List<GestureTarget> targets, FrameworkElement element, string label)
            {
                var zones = ScreenZones.Build(targets, shell.ActualWidth, shell.ActualHeight); // полоса — BuildStrip, прочие — Build (T110y1)
                var index = targets.FindIndex(t => ReferenceEquals(t.Element, element));
                var zone = index >= 0 ? zones[index] : default(Zone);
                var marginX = Math.Min(15.0, zone.Width / 4.0);
                var marginY = Math.Min(15.0, zone.Height / 4.0);
                var offsetX = (zone.Right - zone.CenterX >= zone.CenterX - zone.X ? 1.0 : -1.0) * 30.0;
                var offsetY = (zone.Bottom - zone.CenterY >= zone.CenterY - zone.Y ? 1.0 : -1.0) * 20.0;
                var x = Math.Max(zone.X + marginX, Math.Min(zone.Right - marginX, zone.CenterX + offsetX));
                var y = Math.Max(zone.Y + marginY, Math.Min(zone.Bottom - marginY, zone.CenterY + offsetY));
                Say("шаг=" + label + " целей=" + targets.Count.ToString(inv)
                    + " Fits=" + GestureTargetsMath.Fits(zones, shell.ActualHeight)
                    + " зоны=" + string.Join(";", zones.Select((z, i) => i + ":" + z.Width.ToString("0", inv) + "x" + z.Height.ToString("0", inv)))
                    + (index >= 0 ? " зона-цели=" + zone.Width.ToString("0", inv) + "x" + zone.Height.ToString("0", inv) : " цели-нет-в-списке"));
                return (x, y);
            }

            // проверка «экран помещается в сетку» (specs/player/trial-layout-gesture.md, S141):
            // цели видимого экрана собираются, зоны строятся, ScreenFits обязан быть истинным;
            // assert: false — экран ещё перестраивается другой задачей (T109lc, T109ld), тогда
            // цели и зоны идут в лог без утверждения, для списка экранов на переразбивку (T109g)
            void AssertScreenFits(string label, bool assert = true)
            {
                shell.UpdateLayout();
                if (preGame.GestureRoot == null)
                {
                    Say("шаг=сетка-" + label + " целей=0 Fits=нет-корня");
                    if (assert)
                    {
                        Assert(false, "экран «" + label + "» помещается в сетку", "корня жестов нет");
                    }

                    return;
                }

                var screenTargets = CollectGestureTargets(preGame.GestureRoot);
                var screenZones = ScreenZones.Build(screenTargets, shell.ActualWidth, shell.ActualHeight); // полоса — BuildStrip, прочие — Build (T110y1)
                var fits = ScreenFit.Fits(screenZones, shell.ActualHeight);
                Say("шаг=сетка-" + label + " целей=" + screenTargets.Count.ToString(inv)
                    + " Fits=" + fits.ToString(inv)
                    + " зоны=" + string.Join(";", screenZones.Select((z, i) => i + ":" + z.Width.ToString("0", inv) + "x" + z.Height.ToString("0", inv))));
                if (assert)
                {
                    Assert(fits, "экран «" + label + "» помещается в сетку",
                        "целей=" + screenTargets.Count.ToString(inv));
                }
            }

            // T109o2 (S106, trial-dance-flow.md): у профиля запуска истории этой записи нет —
            // первый «Старт» карточки открывает предложение показа; «Сразу танцевать» начинает
            // попытку тем же путём, что «Старт» (без сенсора — сразу отсчёт). Помечает, что
            // предложение было показано: дальше по сценарию его больше не видно (отметка
            // показа за запуск окна)
            bool previewOfferSeen = false;
            bool HandlePreviewOffer(string step)
            {
                shell.UpdateLayout();
                if (preGame.CurrentScreen != PreGameScreen.PreviewOffer)
                {
                    return false;
                }

                previewOfferSeen = true;
                Assert(preGame.PreviewOfferRoot != null, "экран предложения показа показан («" + step + "»)",
                    "Root=" + (preGame.PreviewOfferRoot != null));
                Assert(FindButtonByText(preGame.GestureRoot!, "Посмотреть") != null
                        && FindButtonByText(preGame.GestureRoot!, "Сразу танцевать") != null,
                    "ряд 2 предложения: «Посмотреть» и «Сразу танцевать» («" + step + "»)",
                    "screen=" + preGame.CurrentScreen);
                AssertScreenFits("предложение показа");
                var danceNow = FindButtonByText(preGame.GestureRoot!, "Сразу танцевать");
                Assert(danceNow != null, "кнопка «Сразу танцевать» найдена («" + step + "»)",
                    "кнопка=" + (danceNow != null));
                danceNow!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=" + step + " предложение-показа: «Сразу танцевать», stage=" + stage);
                return true;
            }

            // подсветка вкладки класса на «Записях»: выбранный фон акцента (S144)
            bool TabSelected(string title)
            {
                var button = FindButtonByText(preGame.Root, title);
                return button != null && button.Background is SolidColorBrush brush && brush.Color == GameStyle.AccentColor;
            }

            Say("regress pregame: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ")");

            // хранилище для сценария временное (S71, T72b): файл в data/preview, рабочий файл профилей не трогается;
            // демо-хранилище в памяти: «Демо» есть, текущего нет — вход на ритуале делает его текущим
            profilesPath = Path.Combine(RepoRoot(), "data", "preview", "pre-game", "profiles-regress.json");
            if (File.Exists(profilesPath))
            {
                File.Delete(profilesPath);
            }

            profiles = DemoProfiles.Build(withDemo: true, demoCurrent: false);
            appliedProfileId = profiles.CurrentId;
            preGame.SetProfiles(profiles);
            try
            {
                // 1: старт на экранах до трека без записи
                await Task.Delay(1000);
                Say("шаг=старт stage=" + stage + " track=" + Tr() + " cardSeq=" + (cardSeq.Length == 0 ? "пусто" : cardSeq));
                Assert(stage == Stage.PreGame, "старт на ступени PreGame", "stage=" + stage);
                Assert(preGame.Root.Visibility == Visibility.Visible, "экраны до трека видны", "Root=" + preGame.Root.Visibility);
                Assert(playRoot.Visibility == Visibility.Collapsed, "игровой экран скрыт", "playRoot=" + playRoot.Visibility);
                Assert(track == null, "запись не загружена", "track=" + Tr());

                // 1b-0: тик окна ведёт ритуал (S58): на экране входа записи нет, один OnTick продвигает часы ритуала
                ritualDemo = true;
                ritualLastTickUtc = DateTime.UtcNow.AddMilliseconds(-40.0);
                OnTick();
                Assert(ritualT > 0.03, "тик окна ведёт ритуал на экране входа без записи",
                    "ritualT=" + ritualT.ToString("0.000", inv));

                // 1b-1: человека нет — призрак стоит и не считает (S59, S63): две секунды без человека
                ritualDemo = false;
                ShowLogin();
                for (var spent = 0.0; spent < 2.0; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                }

                Assert(lastRitualState.Phase == RitualPhase.Waiting && leaderT == 0.0, "без человека призрак не считает",
                    "phase=" + lastRitualState.Phase + ", leaderT=" + leaderT.ToString("0.00", inv));

                // 1b-1-проверка: панели «Эталон» и «Вы» целиком в площади (T110g2)
                AssertLoginPanelsInArea();

                // 1b: демо проходит ритуал и узнаётся (S59-S63): прогон до Done шагом 1/30 с без
                // задержек, граница от констант ритуала (T110v); счёт призрака начинается с
                // появлением человека: выход из стойки на секунде часов призрака
                ritualDemo = true;
                ShowLogin();
                var leftSettleAt = -1.0;
                for (var spent = 0.0; spent < RitualDemoLimitSec; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                    if (leftSettleAt < 0 && lastRitualState.Phase == RitualPhase.ArmsOut)
                    {
                        leftSettleAt = leaderT;
                    }

                    if (lastRitualState.Phase == RitualPhase.Done)
                    {
                        break; // дальше часы ведёт блок приветствия (1c)
                    }
                }

                Say("шаг=ритуал phase=" + lastRitualState.Phase + " count=" + lastRitualState.Count
                    + " match=" + (ritualMatch.Profile != null ? ritualMatch.Profile.Name : "null")
                    + " similarity=" + ritualMatch.Similarity.ToString("0.000", inv)
                    + " versions=" + (profiles.Current != null ? profiles.Current.Versions.Count.ToString(inv) : "нет")
                    + " leaderT-стойка=" + leftSettleAt.ToString("0.00", inv));
                Assert(lastRitualState.Phase == RitualPhase.Done, "демо проходит ритуал до Done", "phase=" + lastRitualState.Phase);
                Assert(lastRitualState.Count == 3, "ритуал считает три счёта", "count=" + lastRitualState.Count);
                Assert(ritualMatch.Profile != null && ritualMatch.Profile.Name == "Демо",
                    "узнан профиль «Демо»", "match=" + (ritualMatch.Profile != null ? ritualMatch.Profile.Name : "null"));
                Assert(ritualMatch.Similarity >= ProfileMatcher.KnownAt, "сходство не ниже порога узнавания",
                    "similarity=" + ritualMatch.Similarity.ToString("0.000", inv) + ", KnownAt=" + ProfileMatcher.KnownAt.ToString("0.00", inv));
                Assert(leftSettleAt >= 0.9 && leftSettleAt <= 1.1, "счёт призрака начинается с появлением человека",
                    "leaderT на выходе из стойки=" + leftSettleAt.ToString("0.00", inv));

                // 1c: вход выполняется сам по приветствию (S60, S61): ещё до 2.1 секунды — профиль текущий,
                // мерки дописаны версией, главное меню открыто, хранилище сохранено
                for (var spent = 0.0; spent < 2.1 && preGame.CurrentScreen == PreGameScreen.Login; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                }

                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "вход выполнен сам по приветствию: открыто главное меню",
                    "screen=" + preGame.CurrentScreen);
                Assert(profiles.Current != null && profiles.Current.Name == "Демо", "«Демо» стал текущим профилем",
                    "current=" + (profiles.Current != null ? profiles.Current.Name : "null"));
                Assert(profiles.Current != null && profiles.Current.Versions.Count == 2, "мерки дописаны версией (versions=2)",
                    "versions=" + (profiles.Current != null ? profiles.Current.Versions.Count.ToString(inv) : "нет"));
                Assert(File.Exists(profilesPath), "хранилище сохранено во временный файл", "path=" + profilesPath);
                ritualDemo = false;

                // 1c-сцена (specs/player/trial-scene.md, S111, T109s): ритуал сохранил направление и
                // точку игрока в файл сцены этого запуска (в регрессии data/preview/scene-demo.json);
                // в демо-позе корень (0; 0,95; 0), корпус лицом +Z — азимут 0; пола в демо-кадре нет
                var savedScene = SceneStore.Load(scenePath).Current;
                Assert(File.Exists(scenePath), "файл сцены сохранён после ритуала", "path=" + scenePath);
                Assert(!double.IsNaN(savedScene.FacingDeg) && Math.Abs(savedScene.FacingDeg) < 1.0,
                    "ритуал сохранил направление корпуса в сцене",
                    "facingDeg=" + savedScene.FacingDeg.ToString("0.0", inv));
                Assert(savedScene.PlayerStart != null
                    && Math.Abs(savedScene.PlayerStart.Value.X) < 0.05
                    && Math.Abs(savedScene.PlayerStart.Value.Y - 0.95) < 0.05
                    && Math.Abs(savedScene.PlayerStart.Value.Z) < 0.05,
                    "ритуал сохранил точку игрока в сцене",
                    "playerStart=" + (savedScene.PlayerStart == null
                        ? "нет"
                        : "(" + savedScene.PlayerStart.Value.X.ToString("0.00", inv) + "; "
                            + savedScene.PlayerStart.Value.Y.ToString("0.00", inv) + "; "
                            + savedScene.PlayerStart.Value.Z.ToString("0.00", inv) + ")"));
                Assert(savedScene.Floor == null, "в демо-прогоне пол из кадра не пишется",
                    "floor=" + (savedScene.Floor == null ? "нет" : "есть"));

                // 1c-проверка (specs/player/trial-scene.md, S114, T109s): быстрая проверка на демо-лучах
                // проходит три точки (левый верхний квадрант, правый нижний, центр) и пишет среднюю
                // ошибку в сцену; после успеха открыто главное меню. Сцены в регрессии нет — проверка
                // идёт по демо-сцене, как и курсор жеста (S115)
                StartSceneCheck();
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.SceneCheck, "быстрая проверка открыта",
                    "screen=" + preGame.CurrentScreen);
                Assert(preGame.SceneCheckCounterText == "1 из 3", "счётчик показывает «1 из 3»",
                    "counter=" + preGame.SceneCheckCounterText);

                // раскладка проверки в рамке (S114, T110y3b; правка T110y3f): целей четыре (шапка
                // с «Нет» и «Позже» в полосе, S155/T155), «Позже» — кнопка полосы из одной кнопки, макет —
                // наибольший прямоугольник 16:9 левых трёх слотов поля содержания
                var checkTargets = CollectGestureTargets(preGame.GestureRoot!);
                Assert(checkTargets.Count == 4, "на быстрой проверке целей жеста четыре: шапка, «Нет» и «Позже»",
                    "целей=" + checkTargets.Count.ToString(inv));
                var checkLater = preGame.SceneCheckLaterButton;
                Assert(checkLater != null, "кнопка «Позже» быстрой проверки найдена",
                    "screen=" + preGame.CurrentScreen);
                var laterBounds = checkLater != null
                    ? checkLater.TransformToAncestor(shell).TransformBounds(new Rect(checkLater.RenderSize))
                    : Rect.Empty;
                // кнопка полосы из одной кнопки (T110y3f): слот StripMath.Slots(1, W, H, false),
                // высота полосы BandHeightFrac·H, верх полосы BandTopFrac·H
                var checkLaterSlot = StripMath.Slots(1, shell.ActualWidth, shell.ActualHeight, false)[0];
                Assert(laterBounds.Height > 0
                        && Math.Abs(laterBounds.Top - (StripMath.BandTopFrac * shell.ActualHeight)) < 1.0
                        && Math.Abs(laterBounds.Height - (StripMath.BandHeightFrac * shell.ActualHeight)) < 1.0
                        && Math.Abs(laterBounds.Width - checkLaterSlot.Width) < 1.0,
                    "«Позже» на проверке — кнопка полосы из одной кнопки",
                    "кнопка=" + laterBounds.Width.ToString("0", inv) + "x" + laterBounds.Height.ToString("0", inv)
                    + " на " + laterBounds.Top.ToString("0", inv)
                    + ", слот полосы=" + checkLaterSlot.Width.ToString("0", inv) + "x"
                    + (StripMath.BandHeightFrac * shell.ActualHeight).ToString("0", inv)
                    + " на " + (StripMath.BandTopFrac * shell.ActualHeight).ToString("0", inv));
                var checkMock = preGame.SceneCheckViewRect();
                // левые три слота поля содержания (T110y3f): слоты StripMath.Row(5, W, H, false),
                // ширина области slots[2].Right − slots[0].X, поле по вертикали 0,154-0,733 H
                var checkSlots = StripMath.Row(5, shell.ActualWidth, shell.ActualHeight, false);
                var checkRegionWidth = checkSlots[2].Right - checkSlots[0].X;
                // холст внутри акцентной рамки 2 px с каждой стороны (как в безоконном тесте
                // SceneCheckScreen_InGestureGrid): прямоугольник макета на 4 px меньше расчётного 16:9
                var checkMockHeight = Math.Min((0.733 - 0.154) * shell.ActualHeight, checkRegionWidth * 9.0 / 16.0) - 4.0;
                Assert(!checkMock.IsEmpty
                        && Math.Abs(checkMock.Height - checkMockHeight) < 1.0
                        && Math.Abs(checkMock.Width / checkMock.Height - (16.0 / 9.0)) < 0.01
                        && checkMock.Left >= checkSlots[0].X - 1.0 && checkMock.Right <= checkSlots[2].Right + 1.0
                        && Math.Abs((checkMock.Left + checkMock.Right) / 2.0 - (checkSlots[0].X + (checkRegionWidth / 2.0))) < 1.0
                        && Math.Abs((checkMock.Top + checkMock.Bottom) / 2.0 - ((0.154 + 0.733) / 2.0 * shell.ActualHeight)) < 1.0,
                    "макет проверки — 16:9 левых трёх слотов поля содержания",
                    "макет=" + checkMock.Left.ToString("0", inv) + "," + checkMock.Top.ToString("0", inv)
                    + " " + checkMock.Width.ToString("0", inv) + "x" + checkMock.Height.ToString("0", inv)
                    + ", область=" + checkRegionWidth.ToString("0", inv) + "x" + ((0.733 - 0.154) * shell.ActualHeight).ToString("0", inv)
                    + " (левый край " + checkSlots[0].X.ToString("0", inv) + ")");
                // Показ одной точки проверки: offsetXpx — горизонтальный сдвиг демо-луча в
                // пикселях окна. Остановка луча наступает через StillHoldSec 0,3 с после смены
                // позы (плюс разгон сглаживания), приём — ещё через время удержания из настроек
                // (S125, T110ac, T110ae4): 220 тиков (7,3 с) на точку покрывают запасом. UpdateGestures идёт рядом с
                // тиком проверки: на проверке он подаёт пустую плоскость (курсор спрятан) —
                // его проверка (в) ниже. Часы проверки — те же, что копят удержание (S114).
                void CheckDrivePoint(int index, double offsetXpx)
                {
                    var (pointU, pointV) = SceneCheckPoints[index];
                    var circleX = checkMock.Left + (pointU * checkMock.Width);
                    var circleY = checkMock.Top + ((1.0 - pointV) * checkMock.Height);
                    gestureDemoPose = GestureDemo.PointAt(
                        circleX + offsetXpx, circleY, shell.ActualWidth, shell.ActualHeight);
                    for (var ticks = 0; ticks < 220 && sceneCheckIndex == index && sceneCheckActive; ticks++)
                    {
                        UpdateGestures();
                        StepSceneCheck(1.0 / 30.0);
                    }

                    gestureDemoPose = null;
                    StepSceneCheck(1.0 / 30.0); // рука убрана: Still падает, следующий показ ждёт сдвига
                }

                // (а) точные демо-лучи в пиксель кружка: луч указания от точки глаз (S127,
                // T110af1 — GestureDemo.PointAt строит луч Eye → HandTip через GestureMath.FromScreen
                // в точку демо-сцены, соответствующую долям кружка в системе координат курсора);
                // плоскость проверки в регрессии — демо-сцена (GestureScreenPlane),
                // поэтому средняя ошибка близка к нулю
                for (var i = 0; i < SceneCheckPoints.Length && sceneCheckActive; i++)
                {
                    CheckDrivePoint(i, 0.0);
                    Assert(sceneCheckIndex == i + 1,
                        "точка " + (i + 1).ToString(inv) + " принята удержанием остановленной руки",
                        "index=" + sceneCheckIndex.ToString(inv)
                        + ", ошибка=" + sceneCheckErrors[i].ToString("0.0000", inv) + " м");
                }

                Assert(!sceneCheckActive, "быстрая проверка закончилась после трёх точек", "active=" + sceneCheckActive);
                Assert(preGame.SceneCheckResultText.Contains("сцена верна"),
                    "результат проверки называет среднюю ошибку и вердикт",
                    "result=" + preGame.SceneCheckResultText);
                Assert(!double.IsNaN(scene.CheckErrorM) && scene.CheckErrorM <= SceneCheckTolM,
                    "быстрая проверка пишет среднюю ошибку не больше допуска",
                    "checkErrorM=" + scene.CheckErrorM.ToString("0.0000", inv)
                    + ", допуск=" + SceneCheckTolM.ToString("0.00", inv));
                var checkSavedScene = SceneStore.Load(scenePath).Current;
                Assert(!double.IsNaN(checkSavedScene.CheckErrorM) && checkSavedScene.CheckErrorM <= SceneCheckTolM,
                    "средняя ошибка записана в файл сцены не больше допуска",
                    "checkErrorM=" + checkSavedScene.CheckErrorM.ToString("0.0000", inv)
                    + ", допуск=" + SceneCheckTolM.ToString("0.00", inv));
                Assert(preGame.CurrentScreen == PreGameScreen.SceneCheck,
                    "после пройденной проверки итог стоит с результатом на экране проверки (S126, T110ac)",
                    "screen=" + preGame.CurrentScreen);
                for (var ticks = 0; ticks < 100; ticks++)
                {
                    StepSceneCheck(1.0 / 30.0);
                }

                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "итог проверки уходит в меню сам через три секунды (S126, T110ac)",
                    "screen=" + preGame.CurrentScreen);

                // (в) во время проверки курсор жеста не показывается: окно подаёт пустую
                // плоскость экрана, кивок и покачивание при этом работают (S114, T110s3)
                StartSceneCheck();
                shell.UpdateLayout();
                checkMock = preGame.SceneCheckViewRect();
                CheckDrivePoint(0, 0.0);
                Assert(!gestures.CursorVisible,
                    "во время проверки курсор жеста не показывается (S114, T110s3)",
                    "курсор=" + gestures.CursorVisible);

                // (б) лучи со сдвигом 150 пикселей: средняя ошибка выше SceneCheckTolM —
                // «точность ниже допуска», кнопки «Настроить сцену» и «Позже» с ответом
                // головой, запись проверки в файл сцены не делается
                StartSceneCheck();
                shell.UpdateLayout();
                var checkErrorBeforeFail = SceneStore.Load(scenePath).Current.CheckErrorM;
                for (var i = 0; i < SceneCheckPoints.Length && sceneCheckActive; i++)
                {
                    CheckDrivePoint(i, 150.0);
                    Assert(sceneCheckIndex == i + 1,
                        "сдвинутый луч тоже принимается: точка " + (i + 1).ToString(inv),
                        "index=" + sceneCheckIndex.ToString(inv)
                        + ", ошибка=" + sceneCheckErrors[i].ToString("0.0000", inv) + " м");
                }

                var checkMeanFail = 0.0;
                foreach (var error in sceneCheckErrors)
                {
                    checkMeanFail += error;
                }

                checkMeanFail /= sceneCheckErrors.Length;
                Assert(!sceneCheckActive && preGame.CurrentScreen == PreGameScreen.SceneCheck
                        && preGame.SceneCheckOverTolerance && preGame.SceneCheckSetupButton != null
                        && FindButtonByText(preGame.Root, "Настроить сцену") != null
                        && FindButtonByText(preGame.Root, "Позже") != null
                        && preGame.HeadAnswer.Yes != null && preGame.HeadAnswer.No != null,
                    "лучи со сдвигом 150 пикселей дают «точность ниже допуска» с кнопками «Настроить сцену» и «Позже»",
                    "active=" + sceneCheckActive + ", screen=" + preGame.CurrentScreen
                    + ", overTolerance=" + preGame.SceneCheckOverTolerance
                    + ", среднее=" + checkMeanFail.ToString("0.0000", inv) + " м, результат=«"
                    + preGame.SceneCheckResultText + "»");
                Assert(checkMeanFail > SceneCheckTolM
                        && preGame.SceneCheckResultText.Contains("точность ниже допуска"),
                    "средняя ошибка сдвинутых лучей выше допуска и названа в результате",
                    "среднее=" + checkMeanFail.ToString("0.0000", inv)
                    + ", допуск=" + SceneCheckTolM.ToString("0.00", inv)
                    + ", result=" + preGame.SceneCheckResultText);
                shell.UpdateLayout(); // подсчёт после раскладки: полоса построена, цели на месте (T110y3f)
                Assert(CollectGestureTargets(preGame.GestureRoot!).Count == 5,
                    "на проверке выше допуска целей пять: шапка с «Нет», «Настроить сцену» и «Позже» (T110y3b, S155)",
                    "целей=" + CollectGestureTargets(preGame.GestureRoot!).Count.ToString(inv));
                Assert(SceneStore.Load(scenePath).Current.CheckErrorM.Equals(checkErrorBeforeFail),
                    "при ошибке выше допуска проверка в файл сцены не пишется",
                    "checkErrorM=" + SceneStore.Load(scenePath).Current.CheckErrorM.ToString("0.0000", inv)
                    + ", было=" + checkErrorBeforeFail.ToString("0.0000", inv));

                // покачивание на экране ошибки ведёт в главное меню (S121, T110s3). Пауза
                // стойкой перед покачиванием гасит кулдаун приёмов (CooldownSec 0,8 с = 24 тика)
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Shake(0.10), 9);
                DriveGestures(GestureDemo.Shake(-0.10), 9);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && !sceneCheckActive,
                    "покачивание на экране ошибки ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // кивок на экране ошибки открывает полную настройку (S121, T110s3): проверка
                // со сдвинутыми лучами заново, затем стойка и кивок
                StartSceneCheck();
                shell.UpdateLayout();
                for (var i = 0; i < SceneCheckPoints.Length && sceneCheckActive; i++)
                {
                    CheckDrivePoint(i, 150.0);
                }

                Assert(preGame.SceneCheckOverTolerance,
                    "повторная проверка со сдвинутыми лучами снова на экране ошибки",
                    "overTolerance=" + preGame.SceneCheckOverTolerance
                    + ", screen=" + preGame.CurrentScreen);
                gestures.Reset();
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Nod(-0.10), 15);
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "кивок на экране ошибки открывает полную настройку",
                    "screen=" + preGame.CurrentScreen);
                preGame.GoBack(); // настройка без сохранения — к главному меню
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "выход с настройки ведёт в меню",
                    "screen=" + preGame.CurrentScreen);

                // (г) показ не принят, пока рука двигалась; после остановки принят через
                // время удержания из настроек (те же часы, что копят удержание;
                // S125, T110ac, T110ae4)
                StartSceneCheck();
                shell.UpdateLayout();
                var (chkMoveU, chkMoveV) = SceneCheckPoints[0];
                var chkMoveX = checkMock.Left + (chkMoveU * checkMock.Width);
                var chkMoveY = checkMock.Top + ((1.0 - chkMoveV) * checkMock.Height);
                // 3 секунды движения: треугольный ход туда-обратно, размах 250 px, период 0,6 с —
                // скорость хода по модулю постоянная, 500 px за 0,3 с ≈ 23 град/с на плоскости
                // демо-сцены (1 градус ≈ 73 px), выше порога покоя StillSpeedDegPerSec 12 град/с;
                // дрожь и медленный синус (80 px, 1 с ≈ 7 град/с) этим порогом считаются покоем
                for (var ticks = 0; ticks < 90; ticks++)
                {
                    var chkMoveT = ticks / 30.0;
                    // tri(t) = 4·|frac(t/T + 0,25) − 0,5| − 1: значения от −1 до 1, ход линейный,
                    // скорость по модулю постоянная (T = 0,6 с)
                    var chkMoveTri = 4.0 * Math.Abs(chkMoveT / 0.6 + 0.25 - Math.Floor(chkMoveT / 0.6 + 0.25)) - 1.0;
                    gestureDemoPose = GestureDemo.PointAt(
                        chkMoveX + (250.0 * chkMoveTri), chkMoveY,
                        shell.ActualWidth, shell.ActualHeight);
                    StepSceneCheck(1.0 / 30.0);
                }

                Assert(sceneCheckIndex == 0,
                    "показ не принят, пока рука двигалась",
                    "index=" + sceneCheckIndex.ToString(inv));
                gestureDemoPose = GestureDemo.PointAt(chkMoveX, chkMoveY, shell.ActualWidth, shell.ActualHeight);
                var chkTicksToAccept = 0;
                for (var ticks = 0; ticks < 220 && sceneCheckIndex == 0 && sceneCheckActive; ticks++)
                {
                    chkTicksToAccept = ticks;
                    StepSceneCheck(1.0 / 30.0);
                }

                gestureDemoPose = null;
                Assert(sceneCheckIndex == 1 && chkTicksToAccept >= (int)(tuning.HoldSec * 30),
                    "после остановки показ принят не раньше времени удержания из настроек",
                    "index=" + sceneCheckIndex.ToString(inv)
                    + ", тиков до приёма=" + chkTicksToAccept.ToString(inv));
                sceneCheckActive = false; // проверка (г) не прогоняется до конца: аккуратный сброс
                preGame.Show(PreGameScreen.Menu);

                // 1c-позже (specs/player/trial-scene.md, S114, T109s): «Позже» пропускает проверку
                // без записи результата
                var checkErrorBeforeLater = scene.CheckErrorM;
                StartSceneCheck();
                shell.UpdateLayout();
                var later = FindButtonByText(preGame.Root, "Позже");
                Assert(later != null, "кнопка «Позже» на быстрой проверке найдена",
                    "screen=" + preGame.CurrentScreen);
                later!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(!sceneCheckActive && preGame.CurrentScreen == PreGameScreen.Menu,
                    "«Позже» пропускает проверку: открыто главное меню", "screen=" + preGame.CurrentScreen);
                Assert(scene.CheckErrorM.Equals(checkErrorBeforeLater),
                    "«Позже» не пишет результат проверки",
                    "checkErrorM=" + scene.CheckErrorM.ToString("0.0000", inv));

                // 1c-без-экрана (specs/player/trial-scene.md, S114, S121, T110b): сцены нет —
                // после входа показывается предложение «Настроить сцену»/«Позже», ответ дают
                // головой. Живого входа с сессией в регрессии нет (без сенсора EnterAs ничего
                // не открывает): вызов с пустой сценой остаётся в меню, экран и ответ головой
                // проверяют теми же командами, что зовёт окно
                scene = SceneSettings.Empty;
                SaveScene();
                preGame.SetScene(scene);
                preGame.Show(PreGameScreen.Menu);
                OpenSceneCheckAfterLogin();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "без сенсорной сессии предложение проверки после входа не открывается (S114)",
                    "screen=" + preGame.CurrentScreen);
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                shell.UpdateLayout();
                AssertScreenFits("проверка без сцены");
                Assert(CollectGestureTargets(preGame.GestureRoot!).Count == 5,
                    "на проверке без сцены целей пять: шапка с «Нет», «Настроить сцену» и «Позже» (T110y3b, S155)",
                    "целей=" + CollectGestureTargets(preGame.GestureRoot!).Count.ToString(inv));
                Assert(preGame.SceneCheckNoScreen && preGame.SceneCheckSetupButton != null
                        && FindButtonByText(preGame.Root, "Настроить сцену") != null
                        && FindButtonByText(preGame.Root, "Позже") != null,
                    "без экрана сцены после входа открывается экран проверки с кнопками «Настроить сцену» и «Позже»",
                    "noScreen=" + preGame.SceneCheckNoScreen + ", screen=" + preGame.CurrentScreen);
                Assert(preGame.SceneCheckCounterText.Length == 0 && preGame.SceneCheckResultText.Length == 0,
                    "в предложении без экрана счётчик и результат пусты",
                    "counter=«" + preGame.SceneCheckCounterText + "», result=«" + preGame.SceneCheckResultText + "»");
                Assert(preGame.HeadAnswer.Yes != null && preGame.HeadAnswer.No != null,
                    "предложение без экрана ждёт ответ головой (S121)",
                    "yes=" + (preGame.HeadAnswer.Yes != null) + ", no=" + (preGame.HeadAnswer.No != null));

                // кивок на проверке без сцены открывает настройку (S121, T110b); плоскости нет,
                // как в живом входе без экрана, — демо-подмену прячет gestureSceneSuppressed
                gestureSceneSuppressed = true;
                gestures.Reset();
                var noScreenSteps = gestures.StepCount;
                DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
                DriveGestures(WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup && gestures.StepCount > noScreenSteps
                        && !gestures.CursorVisible,
                    "кивок на экране проверки без сцены открывает настройку",
                    "screen=" + preGame.CurrentScreen
                    + ", StepCount+" + (gestures.StepCount - noScreenSteps).ToString(inv)
                    + ", курсор=" + gestures.CursorVisible);
                gestureSceneSuppressed = false;

                // покачивание на проверке без сцены ведёт в главное меню (S121, T110b).
                // Пауза стойкой гасит кулдаун кивка предыдущей проверки (S77, CooldownSec
                // 0,8 с = 24 тика): Show вернул тот же SceneCheck, на котором трекер видел
                // последний тик, автосброса на смене экрана нет, и все 18 тиков покачивания
                // падают в кулдаун — второй уход стороны глотается, а взвод не возвращается,
                // пока поза держит сдвиг (0,10 больше BaselineFreezeM 0,03). Стойка к тому же
                // ставит базу головы в центр, если между блоками прошло больше GraceSec 0,5 с
                // пустых кадров и трекер сбросился (база встала бы в сдвинутую голову позы)
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                shell.UpdateLayout();
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Shake(0.10), 9);
                DriveGestures(GestureDemo.Shake(-0.10), 9);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "покачивание на экране проверки без сцены ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // голос «да» и «нет» на экране-вопросе делает то же, что кивок и покачивание
                // (specs/player/trial-voice-menu.md, S84, S87, T110d): тот же путь OnVoiceCommand,
                // что у ракурсов на паузе; AnswerHead сам различает экраны-вопросы
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                shell.UpdateLayout();
                OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "голос «да» на экране-вопросе делает то же, что кивок (S87)",
                    "screen=" + preGame.CurrentScreen);
                preGame.Show(PreGameScreen.SceneCheck);
                preGame.SetSceneCheckNoScreen(true);
                shell.UpdateLayout();
                OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "голос «нет» на экране-вопросе делает то же, что покачивание (S87)",
                    "screen=" + preGame.CurrentScreen);

                // экран по предположению (specs/player/trial-scene.md, S120, T110d): без
                // настроенного экрана, но с данными ритуала плоскость курсора равна
                // scene.AssumedScreen(); включённый gesturePlaneFromScene отключает и демо-подмену,
                // поэтому проверка работает и в регрессии без сенсора
                scene = new SceneSettings(SceneSettings.DefaultDiagonalIn, null,
                    new FloorInfo(1.2, 0.0, 0.0), 0.0,
                    new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0), double.NaN, null, null);
                gesturePlaneFromScene = true;
                var assumedPlane = GestureScreenPlane();
                var expectedAssumed = scene.AssumedScreen();
                Assert(assumedPlane != null && expectedAssumed != null,
                    "без экрана и с данными ритуала плоскость курсора есть (S120)",
                    "plane=" + (assumedPlane != null) + ", assumed=" + (expectedAssumed != null));
                var assumedCenterError = assumedPlane == null || expectedAssumed == null
                    ? double.MaxValue
                    : Math.Sqrt(Math.Pow(assumedPlane.Center.X - expectedAssumed.Center.X, 2.0)
                        + Math.Pow(assumedPlane.Center.Y - expectedAssumed.Center.Y, 2.0)
                        + Math.Pow(assumedPlane.Center.Z - expectedAssumed.Center.Z, 2.0));
                var assumedYawSame = assumedPlane != null && expectedAssumed != null
                    && assumedPlane.YawDeg.Equals(expectedAssumed.YawDeg);
                var assumedPitchSame = assumedPlane != null && expectedAssumed != null
                    && assumedPlane.PitchDeg.Equals(expectedAssumed.PitchDeg);
                Assert(assumedCenterError <= 1e-6 && assumedYawSame && assumedPitchSame,
                    "плоскость курсора равна экрану по предположению: центр до 1e-6, азимут и наклон те же (S120)",
                    "центр=" + assumedCenterError.ToString("0.00e0", inv)
                    + ", yaw=" + assumedYawSame + ", pitch=" + assumedPitchSame);

                // после «Позже» курсор показывается (S114, T110d): экран без сохранённого экрана,
                // но с данными ритуала — курсор идёт по экрану по предположению
                gestures.Reset();
                preGame.Show(PreGameScreen.Menu);
                shell.UpdateLayout();
                var assumedSteps = gestures.StepCount;
                // 9 тиков, а не 6: рука считается указывающей после HoldOnSec 0,25 с = 8 тиков
                // (trial-gesture-menu.md, строка 198), 6 тиков = 0,2 с — курсор не успевает
                // появиться; 9 тиков — та же длина, что в проверках наведения выше
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 9);
                Assert(gestures.CursorVisible && gestures.StepCount > assumedSteps,
                    "после «Позже» курсор идёт по экрану по предположению (S114, S120)",
                    "курсор=" + gestures.CursorVisible
                    + ", StepCount+" + (gestures.StepCount - assumedSteps).ToString(inv));

                // без направления корпуса плоскость курсора равна null (S120): сцена пустая,
                // демо-подмены при gesturePlaneFromScene нет
                scene = SceneSettings.Empty;
                Assert(GestureScreenPlane() == null,
                    "без направления корпуса плоскость курсора равна null (S120)",
                    "plane=" + (GestureScreenPlane() != null));
                gesturePlaneFromScene = false;

                // 1c-параметры (specs/player/trial-scene.md, S116, S117, T109t1): главное меню
                // предлагает пять кнопок-целей; «Параметры сцены» открывает экран параметров;
                // таблица показывает величины из файла с известными числами; выбор ступени
                // подсвечивается, «Сохранить» пишет диагональ в файл сцены; «‹ Назад» — в меню
                AssertScreenFits("главное меню");
                var menuTargets = CollectGestureTargets(preGame.GestureRoot!);
                foreach (var title in new[] { "Танцевать", "Обучение", "Настройка сцены", "Параметры сцены", "3D сцена", "Настройки" })
                {
                    Assert(menuTargets.Any(t => t.Element is Button menuButton
                            && menuButton.Content is TextBlock menuLabel && menuLabel.Text == title),
                        "в главном меню шесть кнопок-целей", "цели не содержат «" + title + "»");
                }

                // настройки игры (specs/player/trial-settings.md, «Регрессии», T110ae4): кнопка
                // главного меню, экран со значением, «−» и «+» с записью демо-файла, граница,
                // покачивание, удержание точки полной настройки по времени из настроек
                ApplyTuning(TuningSettings.Default); // удержание сброшено к умолчанию для шагов ниже
                Assert(Math.Abs(tuning.HoldSec - TuningSettings.DefaultHoldSec) < 1e-9,
                    "настройки удержания сброшены к умолчанию",
                    "holdSec=" + tuning.HoldSec.ToString("0.0", inv));
                Assert(preGame.MenuSettingsButton != null,
                    "в главном меню есть кнопка «Настройки»", "screen=" + preGame.CurrentScreen);
                preGame.MenuSettingsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Settings
                        && preGame.SettingsHoldValueText == "2,5 с",
                    "экран «Настройки» показывает время удержания 2,5 с",
                    "screen=" + preGame.CurrentScreen + ", значение=" + preGame.SettingsHoldValueText);
                preGame.SettingsMinusButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.SettingsHoldValueText == "2,0 с" && Math.Abs(tuning.HoldSec - 2.0) < 1e-9
                        && Math.Abs(TuningStore.Load(tuningPath).HoldSec - 2.0) < 1e-9,
                    "кнопка «−» уменьшает время удержания до 2,0 с и пишет демо-файл настроек",
                    "значение=" + preGame.SettingsHoldValueText + ", holdSec=" + tuning.HoldSec.ToString("0.0", inv)
                    + ", файл=" + TuningStore.Load(tuningPath).HoldSec.ToString("0.0", inv));
                preGame.SettingsPlusButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.SettingsHoldValueText == "2,5 с"
                        && Math.Abs(tuning.HoldSec - TuningSettings.DefaultHoldSec) < 1e-9,
                    "кнопка «+» возвращает 2,5 с",
                    "значение=" + preGame.SettingsHoldValueText + ", holdSec=" + tuning.HoldSec.ToString("0.0", inv));
                ApplyTuning(new TuningSettings(TuningSettings.MaxHoldSec));
                preGame.SettingsPlusButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.SettingsHoldValueText == "6,0 с"
                        && Math.Abs(tuning.HoldSec - TuningSettings.MaxHoldSec) < 1e-9,
                    "на границе 6,0 с кнопка «+» ничего не делает",
                    "значение=" + preGame.SettingsHoldValueText + ", holdSec=" + tuning.HoldSec.ToString("0.0", inv));
                ApplyTuning(TuningSettings.Default);
                // «‹ Главное» шапки с настроек ведёт в главное меню (S2, T110ae4): экран первого уровня
                var settingsBackButton = FindButtonByText(preGame.Root, "‹ Главное");
                Assert(settingsBackButton != null, "на экране «Настройки» кнопка шапки «‹ Главное» найдена",
                    "screen=" + preGame.CurrentScreen);
                settingsBackButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "на экране «Настройки» кнопка шапки «‹ Главное» ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);
                preGame.Show(PreGameScreen.Settings); // покачивание проверяется на открытом экране настроек
                shell.UpdateLayout();
                DriveGestures(GestureDemo.Stance(), 30); // пауза стойкой гасит кулдаун (как в шагах T110ac)
                DriveGestures(GestureDemo.Shake(0.10), 9);
                DriveGestures(GestureDemo.Shake(-0.10), 9);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "покачивание на экране настроек ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);
                ApplyTuning(new TuningSettings(2.0)); // удержание точки — из настройки (S3, T110ae4)
                StartSceneSetup();
                shell.UpdateLayout();
                var tuneSetNext = FindButtonByText(preGame.Root, "Дальше ›");
                Assert(tuneSetNext != null, "«Дальше ›» полной настройки найдена для проверки удержания из настроек",
                    "screen=" + preGame.CurrentScreen);
                tuneSetNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var tuneSetReady = FindButtonByText(preGame.Root, "Готов");
                Assert(tuneSetReady != null, "«Готов» полной настройки найдена для проверки удержания из настроек",
                    "screen=" + preGame.CurrentScreen);
                tuneSetReady!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var tuneAimsBefore = sceneSetupAims.Count;
                var (tuneU, tuneV) = SceneSetupTargets[0];
                var tuneX = tuneU * shell.ActualWidth;
                var tuneY = (1.0 - tuneV) * shell.ActualHeight;
                gestureDemoPose = GestureDemo.PointAt(tuneX, tuneY, shell.ActualWidth, shell.ActualHeight);
                var tuneTicksToAccept = 0;
                for (var ticks = 0; ticks < 200 && sceneSetupAims.Count == tuneAimsBefore; ticks++)
                {
                    tuneTicksToAccept = ticks;
                    StepSceneSetup(1.0 / 30.0);
                }

                gestureDemoPose = null;
                Assert(sceneSetupAims.Count == tuneAimsBefore + 1
                        && tuneTicksToAccept >= (int)(tuning.HoldSec * 30),
                    "удержание точки настройки срабатывает по времени из настроек: принят не раньше 2,0 секунд часов настройки и принят",
                    "показов=" + sceneSetupAims.Count.ToString(inv)
                    + ", тиков до приёма=" + tuneTicksToAccept.ToString(inv));
                preGame.GoBack(); // выход из настройки кнопкой шапки — без сохранения
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "выход из настройки после проверки удержания ведёт в меню",
                    "screen=" + preGame.CurrentScreen);
                ApplyTuning(TuningSettings.Default); // настройки возвращены к умолчанию для остальных шагов

                // файл с известными числами (S117, T109t1): в регрессии это data/preview/scene-demo.json,
                // как у быстрой проверки; известная сцена — демо-экран 65 дюймов, пол 1,2 метра,
                // направление 0, точка игрока (0; 0,95; 0), проверка 0,05 метра
                scene = SceneSettings.Empty
                    .WithScreen(GestureDemo.Scene, DateTime.UtcNow)
                    .WithFloor(new FloorInfo(1.2, 0.0, 0.0))
                    .WithFacing(0.0, new DanceLab.Core.Scene.Vec3(0.0, 0.95, 0.0))
                    .WithCheck(0.05, DateTime.UtcNow);
                SaveScene();
                preGame.SetScene(scene);
                var paramsButton = FindButtonByText(preGame.Root, "Параметры сцены");
                Assert(paramsButton != null, "кнопка «Параметры сцены» главного меню найдена",
                    "screen=" + preGame.CurrentScreen);
                paramsButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.SceneParams,
                    "кнопка «Параметры сцены» открывает экран параметров",
                    "screen=" + preGame.CurrentScreen);
                shell.UpdateLayout();
                AssertScreenFits("параметры сцены");
                Assert(CollectGestureTargets(preGame.GestureRoot!).Count == 9,
                    "на «Параметрах сцены» целей девять: шапка с «Нет», четыре ступени, «Высота сенсора ›» и «Сохранить» (T110y3b, S133, S155)",
                    "целей=" + CollectGestureTargets(preGame.GestureRoot!).Count.ToString(inv));
                Assert(preGame.SceneParamsText.Contains("65") && preGame.SceneParamsText.Contains("1.44")
                        && preGame.SceneParamsText.Contains("0.81") && preGame.SceneParamsText.Contains("1.20")
                        && preGame.SceneParamsText.Contains("0.95")
                        && preGame.SceneParamsText.Contains("измерено") && preGame.SceneParamsText.Contains("внесено"),
                    "параметры сцены показывают величины из файла",
                    "таблица=" + preGame.SceneParamsText);
                Assert(preGame.SceneParamsText.Contains("Дистанция до экрана")
                        && preGame.SceneParamsText.Contains("2.50")
                        && preGame.SceneParamsText.Contains("Средняя ошибка проверки")
                        && preGame.SceneParamsText.Contains("5.0 см"),
                    "таблица показывает дистанцию до экрана и ошибку последней проверки (S117, T109t2)",
                    "таблица=" + preGame.SceneParamsText);
                Assert(preGame.DiagonalButtonTitles.SequenceEqual(new[] { "43", "50", "55", "65" }),
                    "ряд 2 называет ступени диагонали",
                    "ступени=" + string.Join(",", preGame.DiagonalButtonTitles));
                Assert(preGame.SelectedDiagonalButtonTitle == "65",
                    "ступень текущей диагонали подсвечена",
                    "подсвечена=" + (preGame.SelectedDiagonalButtonTitle ?? "нет"));
                var step50 = FindButtonByText(preGame.Root, "50");
                Assert(step50 != null, "кнопка ступени «50» найдена", "screen=" + preGame.CurrentScreen);
                step50!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.SelectedDiagonalButtonTitle == "50",
                    "выбор ступени переносит подсветку",
                    "подсвечена=" + (preGame.SelectedDiagonalButtonTitle ?? "нет"));
                Assert(Math.Abs(SceneStore.Load(scenePath).Current.DiagonalIn - 65.0) < 1e-9,
                    "выбор ступени сам файл сцены не пишет",
                    "diagonalIn=" + SceneStore.Load(scenePath).Current.DiagonalIn.ToString("0.0", inv));
                var saveDiagonal = FindButtonByText(preGame.Root, "Сохранить");
                Assert(saveDiagonal != null, "кнопка «Сохранить» на параметрах сцены найдена",
                    "screen=" + preGame.CurrentScreen);
                saveDiagonal!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(Math.Abs(SceneStore.Load(scenePath).Current.DiagonalIn - 50.0) < 1e-9,
                    "«Сохранить» пишет диагональ в файл сцены",
                    "diagonalIn=" + SceneStore.Load(scenePath).Current.DiagonalIn.ToString("0.0", inv));
                Assert(preGame.SelectedDiagonalButtonTitle == "50",
                    "после сохранения подсвечена сохранённая ступень",
                    "подсвечена=" + (preGame.SelectedDiagonalButtonTitle ?? "нет"));
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "«‹ Назад» с параметров сцены ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // 1c-пусто (specs/player/trial-scene.md, S117, T109t1, T109t4): сцены нет —
                // «Сцена не настроена» в ряду 1 и кнопка «Настроить сцену» в ряду 2, открывающая
                // полную настройку тем же событием, что пункт главного меню; ступеней и
                // «Сохранить» нет (целей три: шапка и «Настроить сцену»)
                scene = SceneSettings.Empty;
                preGame.SetScene(scene);
                preGame.Show(PreGameScreen.SceneParams);
                shell.UpdateLayout();
                AssertScreenFits("параметры сцены без сцены");
                Assert(preGame.SceneParamsText == "Сцена не настроена",
                    "без сцены таблица называет «Сцена не настроена»",
                    "таблица=" + preGame.SceneParamsText);
                Assert(preGame.DiagonalButtonTitles.Count == 0 && FindButtonByText(preGame.Root, "Сохранить") == null,
                    "без сцены ступеней диагонали и «Сохранить» нет",
                    "ступеней=" + preGame.DiagonalButtonTitles.Count.ToString(inv));
                Assert(CollectGestureTargets(preGame.GestureRoot!).Count == 4,
                    "на «Параметрах сцены» без сцены целей четыре: шапка с «Нет» и «Настроить сцену» (S155)",
                    "целей=" + CollectGestureTargets(preGame.GestureRoot!).Count.ToString(inv));
                var setupFromEmpty = FindButtonByText(preGame.Root, "Настроить сцену");
                Assert(setupFromEmpty != null, "без сцены на «Параметрах сцены» есть кнопка «Настроить сцену»",
                    "screen=" + preGame.CurrentScreen);
                setupFromEmpty!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "«Настроить сцену» открывает полную настройку (та же, что пункт меню)",
                    "screen=" + preGame.CurrentScreen);
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "«‹ Главное» возвращает из полной настройки в главное меню",
                    "screen=" + preGame.CurrentScreen);
                preGame.SetScene(scene = SceneStore.Load(scenePath).Current);
                preGame.Show(PreGameScreen.Menu); // продолжение регрессии — из главного меню

                // 1c-настройка (specs/player/trial-scene.md, S112, S113, T110s2): «Настройка сцены»
                // главного меню открывает полную настройку, не заглушку; итеративная калибровка
                // по пяти точкам: точные демо-лучи — после первого прохода настройка не завершена,
                // после второго «Сцена настроена», экран в файле с ошибкой центра меньше 0,05 м
                // и средней ошибкой меньше 0,02 м
                AssertScreenFits("главное меню");
                var setupButton = FindButtonByText(preGame.Root, "Настройка сцены");
                Assert(setupButton != null, "кнопка «Настройка сцены» главного меню найдена",
                    "screen=" + preGame.CurrentScreen);
                setupButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "«Настройка сцены» открывает полную настройку, не заглушку",
                    "screen=" + preGame.CurrentScreen);
                shell.UpdateLayout();
                AssertScreenFits("полная настройка: диагональ");
                Assert(CollectGestureTargets(preGame.GestureRoot!).Count == 8,
                    "на шаге диагонали целей восемь: шапка с «Нет», четыре ступени и «Дальше ›» (T110y3b, S155)",
                    "целей=" + CollectGestureTargets(preGame.GestureRoot!).Count.ToString(inv));
                Assert(preGame.HeaderText == "Настройка сцены", "заголовок экрана — «Настройка сцены»",
                    "header=" + preGame.HeaderText);
                Assert(preGame.SceneSetupHintText == SceneSetupHintDiagonal,
                    "шаг диагонали показывает подсказку",
                    "hint=" + (preGame.SceneSetupHintText.Length == 0 ? "пусто" : "«" + preGame.SceneSetupHintText + "»"));
                Assert(preGame.SelectedSetupDiagonalStep == 50.0,
                    "по умолчанию подсвечена ступень текущей диагонали сцены (50 записана «Сохранить» параметров)",
                    "выбрана=" + (preGame.SelectedSetupDiagonalStep?.ToString("0", inv) ?? "нет"));
                // покачивание на шаге диагонали не выходит из настройки (S124, T110ac):
                // пауза стойкой гасит кулдаун покачивания (CooldownSec 0,8 с = 24 тика)
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Shake(0.10), 9);
                DriveGestures(GestureDemo.Shake(-0.10), 9);
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup
                        && preGame.SetupStep == PreGameChrome.SceneSetupStep.Diagonal
                        && sceneSetupActive,
                    "покачивание на шаге диагонали не выходит из настройки",
                    "screen=" + preGame.CurrentScreen + ", step=" + preGame.SetupStep
                    + ", active=" + sceneSetupActive);
                var setupStep65 = FindButtonByText(preGame.Root, "65");
                Assert(setupStep65 != null, "кнопка ступени «65» найдена", "screen=" + preGame.CurrentScreen);
                setupStep65!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.SelectedSetupDiagonalStep == 65.0,
                    "выбор ступени диагонали переносит подсветку",
                    "выбрана=" + (preGame.SelectedSetupDiagonalStep?.ToString("0", inv) ?? "нет"));
                // ступень 65: демо-лучи целятся в точки демо-сцены (65″, GestureDemo.Scene), решателю
                // нужна та же диагональ
                var setupNext = FindButtonByText(preGame.Root, "Дальше ›");
                Assert(setupNext != null, "кнопка «Дальше ›» шага диагонали найдена", "screen=" + preGame.CurrentScreen);
                setupNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready
                        && preGame.SceneSetupHintText == SceneSetupHintReady,
                    "«Дальше ›» открывает шаг готовности",
                    "hint=" + preGame.SceneSetupHintText);
                shell.UpdateLayout(); // подсчёт после раскладки: полоса построена, цели на месте (T110y3f)
                Assert(CollectGestureTargets(preGame.GestureRoot!).Count == 4,
                    "на шаге готовности целей четыре: шапка с «Нет» и «Готов» (T110y3b, S155)",
                    "целей=" + CollectGestureTargets(preGame.GestureRoot!).Count.ToString(inv));
                var setupReady = FindButtonByText(preGame.Root, "Готов");
                Assert(setupReady != null, "кнопка «Готов» шага готовности найдена", "screen=" + preGame.CurrentScreen);

                // покачивание на шаге готовности ничего не делает (S121, T110b): игрок
                // только что подошёл и поворачивает голову; экран и шаг не меняются
                DriveGestures(GestureDemo.Shake(0.10), 9);
                DriveGestures(GestureDemo.Shake(-0.10), 9);
                Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready
                        && preGame.CurrentScreen == PreGameScreen.SceneSetup,
                    "покачивание на шаге готовности ничего не делает",
                    "step=" + preGame.SetupStep + ", screen=" + preGame.CurrentScreen);

                // кивок на шаге готовности нажимает «Готов» (S121, T110b): цели под
                // курсором нет, ответ головой решает окно. Игрок стоит с опущенными
                // руками (стойка, PointingHand.None): T110i3 кивок доходит до FreeNod
                // и при живой плоскости экрана. Пауза стойкой перед кивком гасит
                // кулдаун покачивания выше (CooldownSec 0,8 с = 24 тика, покачивание
                // зовётся на 10-м тике): без неё порог кива на первом кадре позы не
                // остывший, сигнал глотается и до конца удержания позы не повторяется
                // (база головы заморожена: 0,10 больше BaselineFreezeM 0,03)
                var readySteps = gestures.StepCount;
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Nod(-0.10), 15);
                Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                        && preGame.SceneSetupCounterText == "1 из 5"
                        && preGame.SceneSetupPassLineText == "Круг 1 из 2 · центр"
                        && gestures.StepCount > readySteps,
                    "кивок на шаге готовности нажимает «Готов»: шаг показов с первой точки, первый круг",
                    "step=" + preGame.SetupStep
                    + ", счётчик=" + preGame.SceneSetupCounterText
                    + ", круг=" + preGame.SceneSetupPassLineText
                    + ", StepCount+" + (gestures.StepCount - readySteps).ToString(inv));
                shell.UpdateLayout();
                Assert(CollectGestureTargets(preGame.GestureRoot!).Count == 0,
                    "на шаге показов целей нет: полосы нет, плашки шапки вне целей, курсор спрятан (T110y3b)",
                    "целей=" + CollectGestureTargets(preGame.GestureRoot!).Count.ToString(inv));

                // покачивание на шаге показов не выходит из настройки (S124, T110ac):
                // на показах «нет» головой не задано, покачивание ничего не делает;
                // пауза стойкой гасит кулдаун покачивания (CooldownSec 0,8 с = 24 тика)
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Shake(0.10), 9);
                DriveGestures(GestureDemo.Shake(-0.10), 9);
                Assert(preGame.CurrentScreen == PreGameScreen.SceneSetup
                        && preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                        && sceneSetupActive,
                    "покачивание на шаге показов не выходит из настройки",
                    "screen=" + preGame.CurrentScreen + ", step=" + preGame.SetupStep
                    + ", active=" + sceneSetupActive);

                // Показы места (S112, T110s2; места S128, T110af3c): точки с текущей точки места,
                // offsetXpx — горизонтальный сдвиг демо-луча в пикселях окна с чередованием
                // знака по точкам внутри места (точки 1, 3, 5 — со сдвигом, точки 2, 4 — в другую
                // сторону; ноль — все точки точные), shiftXM — сдвиг демо-человека в зону места
                // (S128): тот же человек стоит в зоне и показывает.
                // Остановка луча наступает через StillHoldSec 0,3 с после смены позы (плюс разгон
                // сглаживания), приём — ещё через время удержания из настроек (S125, T110ac,
                // T110ae4): предел тика — удержание из настроек с запасом на остановку и разгон.
                // UpdateGestures идёт рядом с тиком настройки: на шаге показов он подаёт пустую
                // плоскость (курсор спрятан) — его проверка (г) ниже.
                var setupPassTicks = (int)Math.Ceiling(tuning.HoldSec * 30) + 120;
                void SetupDrivePass(double offsetXpx, double shiftXM)
                {
                    shell.UpdateLayout();
                    for (var i = 0; i < SceneSetupTargets.Length
                        && sceneSetupStage == SceneSetupStage.Points && sceneSetupPoint < SceneSetupTargets.Length; i++)
                    {
                        var pointBefore = sceneSetupPoint;
                        var (targetU, targetV) = SceneSetupTargets[pointBefore];
                        var aimsBefore = sceneSetupAims.Count;
                        var pointOffsetPx = pointBefore % 2 == 0 ? offsetXpx : -offsetXpx; // точки 1, 3, 5 — со сдвигом, 2, 4 — в другую сторону
                        gestureDemoPose = GestureDemo.PointAt(
                            (targetU * shell.ActualWidth) + pointOffsetPx,
                            (1.0 - targetV) * shell.ActualHeight,
                            shell.ActualWidth, shell.ActualHeight, shiftXM);
                        for (var ticks = 0; ticks < setupPassTicks && sceneSetupAims.Count == aimsBefore; ticks++)
                        {
                            UpdateGestures();
                            StepSceneSetup(1.0 / 30.0);
                        }

                        gestureDemoPose = null;
                        StepSceneSetup(1.0 / 30.0); // рука убрана: Still падает, следующий показ ждёт сдвига
                        Assert(sceneSetupAims.Count == aimsBefore + 1,
                            "точка " + (pointBefore + 1).ToString(inv) + " из 5, круг "
                                + sceneSetupRound.ToString(inv) + ", место «"
                                + SceneSetupPlaceName(sceneSetupPlace) + "» принята по точке остановки",
                            "показов места=" + sceneSetupPassAims.Count.ToString(inv)
                            + ", всего=" + sceneSetupAims.Count.ToString(inv));
                    }
                }

                // Ожидание шага места (S128, T110af3c): демо-человек встаёт в зону текущего места,
                // 33 тика (1,1 с) — непрерывные SetupPlaceSettleSec 1,0 в зоне открывают показы;
                // поза остаётся: показы места идут тем же сдвинутым человеком.
                void SetupPlaceWait()
                {
                    if (sceneSetupStage != SceneSetupStage.Place)
                    {
                        return;
                    }

                    gestureDemoPose = GestureDemo.PointAt(
                        shell.ActualWidth / 2.0, shell.ActualHeight / 2.0,
                        shell.ActualWidth, shell.ActualHeight, SceneSetupDemoShiftM(sceneSetupPlace));
                    for (var ticks = 0; ticks < 33 && sceneSetupStage == SceneSetupStage.Place; ticks++)
                    {
                        StepSceneSetup(1.0 / 30.0);
                    }

                    Assert(sceneSetupStage == SceneSetupStage.Points,
                        "место «" + SceneSetupPlaceName(sceneSetupPlace) + "», круг "
                            + sceneSetupRound.ToString(inv) + ": секунда в зоне открыла показы",
                        "stage=" + sceneSetupStage);
                }

                // Вход в шаг показов повторного захода: диагональ — текущая ступень сцены,
                // «Дальше ›» и кивок «Готов» (кнопка найдена, ответ головой решает окно, S121).
                void SetupEnterPoints()
                {
                    StartSceneSetup();
                    var next = FindButtonByText(preGame.Root, "Дальше ›");
                    Assert(next != null, "«Дальше ›» повторного входа найдена", "screen=" + preGame.CurrentScreen);
                    next!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready,
                        "повторный вход открыт с шага готовности", "step=" + preGame.SetupStep);
                    DriveGestures(GestureDemo.Stance(), 26);
                    DriveGestures(GestureDemo.Nod(-0.10), 15);
                    Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Points,
                        "кивок открыл шаг показов повторного входа", "step=" + preGame.SetupStep);
                }

                // (1) показы центра первого круга (S112, S128, T110af3c): пять точек приняты,
                // следующий шаг — место лево
                SetupDrivePass(0.0, 0.0);
                Assert(sceneSetupAims.Count == 5
                        && sceneSetupStage == SceneSetupStage.Place
                        && sceneSetupPlace == SceneSetupPlace.Left
                        && preGame.SetupStep == PreGameChrome.SceneSetupStep.Place
                        && preGame.SceneSetupPlaceTitleText == SceneSetupPlaceTitleLeft,
                    "после пяти показов центра открыт шаг места «Сместитесь на шаг влево»",
                    "показов=" + sceneSetupAims.Count.ToString(inv)
                    + ", stage=" + sceneSetupStage + ", место=" + sceneSetupPlace
                    + ", заголовок=«" + preGame.SceneSetupPlaceTitleText + "»");
                Assert(!gestures.CursorVisible,
                    "во время показов курсор жеста не показывается (S112, T110s2)",
                    "курсор=" + gestures.CursorVisible);

                // (2) шаг места держится, пока игрок вне зоны (S128, T110af3c): 0,25 м в сторону
                // левого плеча — 2 секунды тиков, шаг места и показы на месте
                gestureDemoPose = GestureDemo.PointAt(
                    shell.ActualWidth / 2.0, shell.ActualHeight / 2.0,
                    shell.ActualWidth, shell.ActualHeight, 0.25);
                for (var ticks = 0; ticks < 60; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0);
                }

                Assert(sceneSetupStage == SceneSetupStage.Place && sceneSetupAims.Count == 5,
                    "вне зоны (0,25 м) шаг места держится: показы не начинаются",
                    "stage=" + sceneSetupStage + ", показов=" + sceneSetupAims.Count.ToString(inv)
                    + ", осталось=«" + preGame.SceneSetupPlaceRemainingText + "»");

                // (3) вход в зону (S128, T110af3c): 0,60 м в сторону левого плеча — на 0,9 с
                // ещё шаг места (выдержка SetupPlaceSettleSec 1,0), на 1,1 с — показы
                gestureDemoPose = GestureDemo.PointAt(
                    shell.ActualWidth / 2.0, shell.ActualHeight / 2.0,
                    shell.ActualWidth, shell.ActualHeight, 0.60);
                for (var ticks = 0; ticks < 27; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0);
                }

                Assert(sceneSetupStage == SceneSetupStage.Place,
                    "0,9 секунды в зоне — шаг места ещё открыт (выдержка не прошла)",
                    "stage=" + sceneSetupStage + ", тиков=27");
                for (var ticks = 0; ticks < 6; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0);
                }

                Assert(sceneSetupStage == SceneSetupStage.Points
                        && sceneSetupPlace == SceneSetupPlace.Left
                        && preGame.SceneSetupCounterText == "1 из 5",
                    "1,1 секунда в зоне — показы левого места с первой точки",
                    "stage=" + sceneSetupStage + ", место=" + sceneSetupPlace
                    + ", счётчик=" + preGame.SceneSetupCounterText);

                // (4) показ вне зоны не принимается (S128, T110af3c): 0,25 м от центра — 3 секунды
                // тиков, строка состояния зовёт вернуться, показ не принят; вернулся на 0,60 —
                // показ принят, строка состояния снова «Точка N из 5»
                var zoneAimsBefore = sceneSetupAims.Count;
                gestureDemoPose = GestureDemo.PointAt(
                    shell.ActualWidth / 2.0, shell.ActualHeight / 2.0,
                    shell.ActualWidth, shell.ActualHeight, 0.25);
                for (var ticks = 0; ticks < 90; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0);
                }

                Assert(sceneSetupAims.Count == zoneAimsBefore && sceneSetupZoneAsked
                        && preGame.SceneSetupPointLineText == SceneSetupZoneReturnLeft,
                    "показ вне зоны не принят: строка состояния «Вернитесь на шаг влево»",
                    "показов=" + sceneSetupAims.Count.ToString(inv)
                    + ", зовёт вернуться=" + sceneSetupZoneAsked
                    + ", строка=«" + preGame.SceneSetupPointLineText + "»");
                gestureDemoPose = GestureDemo.PointAt(
                    shell.ActualWidth / 2.0, shell.ActualHeight / 2.0,
                    shell.ActualWidth, shell.ActualHeight, 0.60);
                for (var ticks = 0; ticks < 10 && sceneSetupZoneAsked; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0); // возврат в зону: строка состояния снова «Точка N из 5»
                }

                Assert(!sceneSetupZoneAsked && preGame.SceneSetupPointLineText == "Точка 1 из 5",
                    "вернулся в зону — строка состояния снова «Точка 1 из 5»",
                    "зовёт вернуться=" + sceneSetupZoneAsked
                    + ", строка=«" + preGame.SceneSetupPointLineText + "»");
                for (var ticks = 0; ticks < setupPassTicks && sceneSetupAims.Count == zoneAimsBefore; ticks++)
                {
                    UpdateGestures();
                    StepSceneSetup(1.0 / 30.0);
                }

                Assert(sceneSetupAims.Count == zoneAimsBefore + 1
                        && preGame.SceneSetupPointLineText == "Точка 2 из 5",
                    "вернулся в зону — показ принят, строка состояния «Точка 2 из 5»",
                    "показов=" + sceneSetupAims.Count.ToString(inv)
                    + ", строка=«" + preGame.SceneSetupPointLineText + "»");

                // (5) остальные точки левого места (S113, T110af3c): пять показов места приняты,
                // следующий шаг — место право
                SetupDrivePass(0.0, 0.60);
                Assert(sceneSetupAims.Count == 10
                        && sceneSetupStage == SceneSetupStage.Place
                        && sceneSetupPlace == SceneSetupPlace.Right
                        && preGame.SceneSetupPlaceTitleText == SceneSetupPlaceTitleRight,
                    "после пяти показов левого места открыт шаг места «Сместитесь на шаг вправо»",
                    "показов=" + sceneSetupAims.Count.ToString(inv)
                    + ", место=" + sceneSetupPlace
                    + ", заголовок=«" + preGame.SceneSetupPlaceTitleText + "»");

                // (6) правое место (S128, T110af3c): 0,60 м в сторону правого плеча — показы
                // начинаются через секунду в зоне; пять точек точными лучами — «Сцена настроена»
                gestureDemoPose = GestureDemo.PointAt(
                    shell.ActualWidth / 2.0, shell.ActualHeight / 2.0,
                    shell.ActualWidth, shell.ActualHeight, -0.60);
                for (var ticks = 0; ticks < 33 && sceneSetupStage == SceneSetupStage.Place; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0);
                }

                Assert(sceneSetupStage == SceneSetupStage.Points && sceneSetupPlace == SceneSetupPlace.Right,
                    "правое место: секунда в зоне открыла показы",
                    "stage=" + sceneSetupStage + ", место=" + sceneSetupPlace);
                SetupDrivePass(0.0, -0.60);
                Assert(sceneSetupAims.Count == 15
                        && sceneSetupStage == SceneSetupStage.Done
                        && preGame.SetupStep == PreGameChrome.SceneSetupStep.Done
                        && preGame.SceneSetupDoneButton != null
                        && preGame.SceneSetupHintText == "Сцена настроена"
                        && preGame.SceneSetupResultText.StartsWith("Среднее смещение", StringComparison.Ordinal),
                    "точные показы трёх мест завершают настройку: шаг Done, «Сцена настроена» (S126, T110ac)",
                    "показов=" + sceneSetupAims.Count.ToString(inv)
                    + ", stage=" + sceneSetupStage + ", hint=«" + preGame.SceneSetupHintText + "»"
                    + ", result=«" + preGame.SceneSetupResultText + "»");
                preGame.SceneSetupDoneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(!sceneSetupActive && preGame.CurrentScreen == PreGameScreen.Menu,
                    "после итога настройки кнопка «Готов» открывает главное меню (S126, T110ac)",
                    "screen=" + preGame.CurrentScreen + ", active=" + sceneSetupActive);
                var demoCenter = GestureDemo.Scene.Center;
                var setupSavedScene = SceneStore.Load(scenePath).Current;
                var savedCenterError = setupSavedScene.Screen == null ? double.MaxValue : Math.Sqrt(
                    Math.Pow(setupSavedScene.Screen.Center.X - demoCenter.X, 2)
                    + Math.Pow(setupSavedScene.Screen.Center.Y - demoCenter.Y, 2)
                    + Math.Pow(setupSavedScene.Screen.Center.Z - demoCenter.Z, 2));
                Assert(setupSavedScene.Screen != null && savedCenterError < 0.05,
                    "сцена в файле с ошибкой центра меньше 0,05 метра относительно экрана демо-сцены",
                    "ошибка центра=" + savedCenterError.ToString("0.0000", inv) + " м");
                Assert(Math.Abs(setupSavedScene.DiagonalIn - 65.0) < 1e-9,
                    "выбранная диагональ записана в сцену",
                    "diagonalIn=" + setupSavedScene.DiagonalIn.ToString("0.0", inv));
                Assert(!double.IsNaN(setupSavedScene.CheckErrorM) && setupSavedScene.CheckErrorM < 0.02,
                    "сцена в файле со средней ошибкой меньше 0,02 метра",
                    "checkErrorM=" + setupSavedScene.CheckErrorM.ToString("0.0000", inv) + " м");

                // снова шаг итога: автоуход в меню через SceneSetupDoneSec 4 секунды
                // (130 тиков по 1/30 с покрывают срок с запасом) (S126, T110ac)
                StartSceneSetup();
                ShowSceneSetupDone("Сцена настроена", "Среднее смещение 2.0 см");
                for (var ticks = 0; ticks < 130; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0);
                }

                Assert(!sceneSetupActive && preGame.CurrentScreen == PreGameScreen.Menu,
                    "итог настройки уходит в меню сам через четыре секунды (S126, T110ac)",
                    "screen=" + preGame.CurrentScreen + ", active=" + sceneSetupActive);

                // (7б) первый круг неточный с мягким разбросом ±0,14 м (при ±0,20 решатель
                // держит все показы равным весом и точный второй круг даёт больше допуска),
                // второй точный: поправка после первого круга сводит второй круг в допуск —
                // «Сцена настроена» (S113, правка первого контура T110af3c); границы файла —
                // ошибка центра меньше 0,20 м (решатель держит показы обоих кругов равным
                // весом: при разбросе ±0,14 м центр уходит на 0,137 м, прогон 20.12.2026),
                // средняя меньше допуска SceneCheckTolM 0,10 м
                SetupEnterPoints();
                var setupShiftPx = 0.20 / GestureDemo.Scene.WidthM * shell.ActualWidth;
                var setupSoftShiftPx = 0.14 / GestureDemo.Scene.WidthM * shell.ActualWidth;
                var roundOneMeanM = double.NaN; // среднее после первого круга — в деталях assert'ов
                for (var pass = 0; pass < SetupMaxRounds * 3; pass++) // шесть мест: первый круг ±0,14, второй точно
                {
                    SetupPlaceWait();
                    SetupDrivePass(
                        pass < 3 ? setupSoftShiftPx : 0.0,
                        SceneSetupDemoShiftM(sceneSetupPlace));
                    if (pass == 2)
                    {
                        roundOneMeanM = sceneSetupLastMeanM;
                        // сразу после показов права первого круга — шаг показов с «Поправка
                        // внесена…» и активной паузой (S113, как в шаге 7)
                        Assert(sceneSetupActive && sceneSetupStage == SceneSetupStage.Points
                                && sceneSetupPauseUntil > 0.0
                                && preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                                && preGame.SceneSetupResultText.StartsWith("Поправка внесена", StringComparison.Ordinal),
                            "неточный первый круг: после права строка «Поправка внесена…» на шаге показов, пауза",
                            "active=" + sceneSetupActive + ", stage=" + sceneSetupStage
                            + ", result=«" + preGame.SceneSetupResultText + "»"
                            + ", среднее=" + roundOneMeanM.ToString("0.0000", inv) + " м");
                        for (var ticks = 0; ticks < 120 && sceneSetupPauseUntil > 0.0; ticks++)
                        {
                            StepSceneSetup(1.0 / 30.0); // пауза SceneSetupPauseSec 4 с — 120 тиков
                        }

                        Assert(sceneSetupStage == SceneSetupStage.Place
                                && sceneSetupRound == 2 && sceneSetupPlace == SceneSetupPlace.Center
                                && preGame.SceneSetupPlaceTitleText == SceneSetupPlaceTitleCenter,
                            "неточный первый круг: после паузы второй круг с «Вернитесь в центр»",
                            "stage=" + sceneSetupStage + ", круг=" + sceneSetupRound.ToString(inv)
                            + ", место=" + sceneSetupPlace
                            + ", заголовок=«" + preGame.SceneSetupPlaceTitleText + "»"
                            + ", среднее=" + roundOneMeanM.ToString("0.0000", inv) + " м");
                        continue;
                    }

                    for (var ticks = 0; ticks < 120 && sceneSetupPauseUntil > 0.0; ticks++)
                    {
                        StepSceneSetup(1.0 / 30.0); // пауза SceneSetupPauseSec 4 с — 120 тиков
                    }
                }

                Assert(sceneSetupStage == SceneSetupStage.Done
                        && preGame.SetupStep == PreGameChrome.SceneSetupStep.Done
                        && preGame.SceneSetupHintText == "Сцена настроена",
                    "первый круг неточный, второй точный: «Сцена настроена» со второго круга (S113)",
                    "stage=" + sceneSetupStage + ", hint=«" + preGame.SceneSetupHintText + "»"
                    + ", result=«" + preGame.SceneSetupResultText + "»"
                    + ", среднее первого круга=" + roundOneMeanM.ToString("0.0000", inv)
                    + " м, среднее второго круга=" + sceneSetupLastMeanM.ToString("0.0000", inv) + " м");
                preGame.SceneSetupDoneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(!sceneSetupActive && preGame.CurrentScreen == PreGameScreen.Menu,
                    "после «Готов» точного второго круга открыто главное меню",
                    "screen=" + preGame.CurrentScreen + ", active=" + sceneSetupActive);
                var mixedSavedScene = SceneStore.Load(scenePath).Current;
                var mixedCenterError = mixedSavedScene.Screen == null ? double.MaxValue : Math.Sqrt(
                    Math.Pow(mixedSavedScene.Screen.Center.X - demoCenter.X, 2)
                    + Math.Pow(mixedSavedScene.Screen.Center.Y - demoCenter.Y, 2)
                    + Math.Pow(mixedSavedScene.Screen.Center.Z - demoCenter.Z, 2));
                Assert(mixedSavedScene.Screen != null && mixedCenterError < 0.20,
                    "после неточного и точного кругов ошибка центра в файле меньше 0,20 метра "
                    + "(решатель держит показы обоих кругов равным весом: при разбросе ±0,14 м "
                    + "первого круга центр уходит на 0,137 м, измерено прогоном 20.12.2026)",
                    "ошибка центра=" + mixedCenterError.ToString("0.0000", inv) + " м");
                Assert(!double.IsNaN(mixedSavedScene.CheckErrorM) && mixedSavedScene.CheckErrorM < SceneCheckTolM,
                    "после неточного и точного кругов средняя ошибка в файле меньше допуска 0,10 метра",
                    "checkErrorM=" + mixedSavedScene.CheckErrorM.ToString("0.0000", inv)
                    + ", допуск=" + SceneCheckTolM.ToString("0.00", inv) + " м");

                // (7) два круга из трёх мест (S113, S128, T110af3c): показы со сдвигом ±0,20
                // ширины экрана демо-сцены с чередованием знака по точкам внутри места,
                // перед каждым местом — выдержка зоны; после права первого круга «Поправка
                // внесена…» на шаге показов и пауза SceneSetupPauseSec, затем второй круг
                // с «Вернитесь в центр»; после права второго — шаг «Точность низка»
                SetupEnterPoints();
                for (var pass = 0; pass < SetupMaxRounds * 3; pass++) // шесть мест двух кругов
                {
                    SetupPlaceWait();
                    SetupDrivePass(setupShiftPx, SceneSetupDemoShiftM(sceneSetupPlace));
                    if (pass == 2)
                    {
                        Assert(sceneSetupActive && sceneSetupStage == SceneSetupStage.Points
                                && sceneSetupPauseUntil > 0.0
                                && preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                                && preGame.SceneSetupResultText.StartsWith("Поправка внесена", StringComparison.Ordinal)
                                && preGame.SceneSetupResultText.Contains("Пройдите круг ещё раз: центр, влево, вправо"),
                            "после права первого круга строка «Поправка внесена…» на шаге показов, пауза",
                            "active=" + sceneSetupActive + ", stage=" + sceneSetupStage
                            + ", result=«" + preGame.SceneSetupResultText + "»");
                        for (var ticks = 0; ticks < 120 && sceneSetupPauseUntil > 0.0; ticks++)
                        {
                            StepSceneSetup(1.0 / 30.0); // пауза SceneSetupPauseSec 4 с — 120 тиков
                        }

                        Assert(sceneSetupStage == SceneSetupStage.Place
                                && sceneSetupRound == 2 && sceneSetupPlace == SceneSetupPlace.Center
                                && preGame.SceneSetupPlaceTitleText == SceneSetupPlaceTitleCenter,
                            "после паузы второй круг начинается шагом места «Вернитесь в центр»",
                            "stage=" + sceneSetupStage + ", круг=" + sceneSetupRound.ToString(inv)
                            + ", место=" + sceneSetupPlace
                            + ", заголовок=«" + preGame.SceneSetupPlaceTitleText + "»");
                        continue;
                    }

                    for (var ticks = 0; ticks < 120 && sceneSetupPauseUntil > 0.0; ticks++)
                    {
                        StepSceneSetup(1.0 / 30.0); // пауза SceneSetupPauseSec 4 с — 120 тиков
                    }
                }

                Assert(sceneSetupStage == SceneSetupStage.AccuracyLow
                        && preGame.SetupStep == PreGameChrome.SceneSetupStep.AccuracyLow
                        && preGame.SceneSetupResultText.StartsWith("Точность низка", StringComparison.Ordinal)
                        && preGame.HeadAnswer.Yes != null && preGame.HeadAnswer.No != null
                        && FindTextBlockByText(preGame.Root, "Кивок — повторить настройку") != null
                        && FindTextBlockByText(preGame.Root, "Покачивание головой — сохранить как есть") != null
                        && FindTextBlockByText(preGame.Root, "Можно голосом: „да“ или „нет“") != null,
                    "после шести мест двух кругов открыт шаг «Точность низка» с тремя строками инструкции",
                    "stage=" + sceneSetupStage + ", result=«" + preGame.SceneSetupResultText + "»"
                    + ", yes=" + (preGame.HeadAnswer.Yes != null) + ", no=" + (preGame.HeadAnswer.No != null));
                shell.UpdateLayout();
                AssertScreenFits("полная настройка: точность низка");
                Assert(CollectGestureTargets(preGame.GestureRoot!).Count == 5,
                    "на шаге «Точность низка» целей пять: шапка с «Нет», «Повторить настройку» и «Сохранить как есть» (T110y3b, S155)",
                    "целей=" + CollectGestureTargets(preGame.GestureRoot!).Count.ToString(inv));

                // (8) кивок без выбранной кнопки на «Точность низка» (S130, T110af3c): в первые
                // AccuracyLowNodDelaySec 1,5 с шага ничего не делает, позже — «Повторить настройку»
                for (var ticks = 0; ticks < 30; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0); // 1,0 с после открытия шага (часы настройки)
                }

                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Nod(-0.10), 15);
                Assert(sceneSetupStage == SceneSetupStage.AccuracyLow
                        && preGame.SetupStep == PreGameChrome.SceneSetupStep.AccuracyLow,
                    "кивок без кнопки в первые 1,5 с «Точность низка» ничего не делает",
                    "stage=" + sceneSetupStage + ", step=" + preGame.SetupStep);
                for (var ticks = 0; ticks < 36; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0); // ещё 1,2 с: суммарно 2,2 с после открытия
                }

                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Nod(-0.10), 15);
                Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready
                        && preGame.SceneSetupHintText == SceneSetupHintReady,
                    "кивок после задержки выполняет «Повторить настройку»: шаг готовности",
                    "step=" + preGame.SetupStep + ", hint=«" + preGame.SceneSetupHintText + "»");

                // (8b) вторая рука на шаге готовности (S152, контракт «Окно: проверки»
                // specs/player/trial-gesture-menu-change.md, T110ah2b): рука на «Готов», вторая
                // рука в стороне — кнопка нажата тем же путём, что кивком: шаг показов с первой
                // точки; в журнале activate с суффиксом « [вторая рука в сторону]» (S154, T110ah2b)
                shell.UpdateLayout();
                var readySideArmButton = FindButtonByText(preGame.Root, "Готов");
                Assert(readySideArmButton != null, "кнопка «Готов» найдена для второй руки",
                    "step=" + preGame.SetupStep);
                var readySideAim = ZoneAim(CollectGestureTargets(preGame.GestureRoot!), readySideArmButton!, "жесты-настройка");
                DriveGestures(GestureDemo.WithSideArm(GesturePointAt(readySideAim.X, readySideAim.Y), 90.0), 30);
                Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Points
                        && preGame.SceneSetupCounterText == "1 из 5",
                    "вторая рука на наведённом «Готов» открывает шаг показов (S152, T110ah2b)",
                    "step=" + preGame.SetupStep + ", счётчик=" + preGame.SceneSetupCounterText);
                if (opts.Journal)
                {
                    var sideArmActivate = false;
                    foreach (var raw in ReadJournalLines(journal == null ? string.Empty : journal.Path))
                    {
                        var parsed = JournalLine.Parse(raw);
                        sideArmActivate |= parsed.Kind == "input" && parsed.What == "activate"
                            && parsed.Details.Contains("нажатие цели жестом: Готов")
                            && parsed.Details.EndsWith(" [вторая рука в сторону]", StringComparison.Ordinal);
                    }

                    Assert(sideArmActivate, "в журнале activate «Готов» с суффиксом « [вторая рука в сторону]» (T110ah2b)",
                        "activate=" + sideArmActivate.ToString(inv));
                    Say("шаг=8b-вторая-рука готовность=«Готов» activate=" + sideArmActivate.ToString(inv));
                }

                // (9) ответы на «Точность низка» без мыши (S121, S130, T110af3c): покачивание —
                // «Сохранить как есть», голос «нет» — «Сохранить как есть», голос «да» —
                // «Повторить настройку»; каждое — с нового восхождения до шага
                void SetupReachAccuracyLow()
                {
                    SetupEnterPoints();
                    for (var pass = 0; pass < SetupMaxRounds * 3; pass++) // шесть мест двух кругов
                    {
                        SetupPlaceWait();
                        SetupDrivePass(setupShiftPx, SceneSetupDemoShiftM(sceneSetupPlace));
                        for (var ticks = 0; ticks < 120 && sceneSetupPauseUntil > 0.0; ticks++)
                        {
                            StepSceneSetup(1.0 / 30.0);
                        }
                    }

                    Assert(sceneSetupStage == SceneSetupStage.AccuracyLow,
                        "снова у шага «Точность низка»", "stage=" + sceneSetupStage);
                }

                SetupReachAccuracyLow();
                DriveGestures(GestureDemo.Stance(), 26);
                DriveGestures(GestureDemo.Shake(0.10), 9);
                DriveGestures(GestureDemo.Shake(-0.10), 9);
                Assert(sceneSetupStage == SceneSetupStage.Done
                        && preGame.SetupStep == PreGameChrome.SceneSetupStep.Done
                        && preGame.SceneSetupHintText == "Сцена сохранена как есть"
                        && !double.IsNaN(scene.CheckErrorM),
                    "покачивание на «Точность низка» сохраняет сцену как есть",
                    "stage=" + sceneSetupStage + ", hint=«" + preGame.SceneSetupHintText + "»"
                    + ", checkErrorM=" + scene.CheckErrorM.ToString("0.0000", inv) + " м");
                var keptAsIsScene = SceneStore.Load(scenePath).Current;
                var keptAsIsDiff = Math.Abs(keptAsIsScene.CheckErrorM - sceneSetupLastMeanM);
                Assert(keptAsIsScene.Screen != null && !double.IsNaN(keptAsIsScene.CheckErrorM)
                        && keptAsIsDiff < 0.005,
                    "«Сохранить как есть» пишет в файл последний экран и последнее среднее смещение",
                    "экран=" + (keptAsIsScene.Screen != null)
                    + ", checkErrorM=" + keptAsIsScene.CheckErrorM.ToString("0.0000", inv)
                    + " м, среднее=" + sceneSetupLastMeanM.ToString("0.0000", inv)
                    + " м, разница=" + keptAsIsDiff.ToString("0.0000", inv) + " м");

                // (9b) вторая рука без выбранной кнопки на «Точность низка» (S152, T110af3b,
                // контракт «Окно: проверки» specs/player/trial-gesture-menu-change.md): рука
                // указывает в центр без цели, вторая в стороне — в первые AccuracyLowNodDelaySec
                // 1,5 с шага ничего не делает, позже «Повторить настройку» — шаг готовности.
                // Часы настройки идут только в StepSceneSetup: пока ticks < 1,5 с, мост
                // LegacyHeadYes блокирует Confirm(Gesture). Подтверждение второй руки — одно
                // на выдвижение: перед повторной подачей рука опускается стойкой (26 кадров
                // гасят угол ниже SideArmRestDeg), иначе второй фронт не приходит
                SetupReachAccuracyLow();
                for (var ticks = 0; ticks < 30; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0); // 1,0 с после открытия шага (часы настройки)
                }

                DriveGestures(GestureDemo.WithSideArm(
                    GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 90.0), 20);
                Assert(sceneSetupStage == SceneSetupStage.AccuracyLow
                        && preGame.SetupStep == PreGameChrome.SceneSetupStep.AccuracyLow,
                    "вторая рука без кнопки в первые 1,5 с «Точность низка» ничего не делает (S152, T110ah2b)",
                    "stage=" + sceneSetupStage + ", step=" + preGame.SetupStep);
                for (var ticks = 0; ticks < 36; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0); // ещё 1,2 с: суммарно 2,2 с после открытия
                }

                DriveGestures(GestureDemo.Stance(), 26); // рука вниз: новое выдвижение взводится
                DriveGestures(GestureDemo.WithSideArm(
                    GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 90.0), 20);
                Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready
                        && preGame.SceneSetupHintText == SceneSetupHintReady,
                    "вторая рука после задержки выполняет «Повторить настройку»: шаг готовности (S152, T110ah2b)",
                    "step=" + preGame.SetupStep + ", hint=«" + preGame.SceneSetupHintText + "»");

                // голос «нет» на «Точность низка» (S84, S87, S121, T110c): то же, что покачивание, —
                // «Сохранить как есть». Нет модели или фикстуры: шаг голоса пропущен с записью
                // в журнал, как прежние голосовые шаги
                var accuracyNetFixture = VoiceFixturePath("нет");
                if (voice.ModelPresent && accuracyNetFixture != null && File.Exists(accuracyNetFixture))
                {
                    SetupReachAccuracyLow();
                    var net = ReadWavPcm16(accuracyNetFixture);
                    voice.FeedFixture(net, net.Length); // команда придёт в поток окна через очередь диспетчера
                    var kept = await WaitFor(() => sceneSetupStage == SceneSetupStage.Done,
                        TimeSpan.FromSeconds(3));
                    Assert(kept && preGame.SetupStep == PreGameChrome.SceneSetupStep.Done
                            && preGame.SceneSetupHintText == "Сцена сохранена как есть",
                        "голос «нет» на «Точность низка» сохраняет сцену как есть",
                        "stage=" + sceneSetupStage + ", hint=«" + preGame.SceneSetupHintText + "»");
                    preGame.SceneSetupDoneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.CurrentScreen == PreGameScreen.Menu && !sceneSetupActive,
                        "после голоса «нет» кнопка «Готов» открывает главное меню (S126, T110ac)",
                        "screen=" + preGame.CurrentScreen + ", active=" + sceneSetupActive);
                }
                else
                {
                    Say("шаг=голос-нет-точность пропущен: нет модели или фикстуры");
                }

                // голос «да» на «Точность низка» (S84, S87, S121, S130, T110c): «Повторить
                // настройку» — показы сбрасываются, шаг готовности. Нет модели или фикстуры:
                // шаг голоса пропущен с записью в журнал, как прежние голосовые шаги
                var accuracyDaFixture = VoiceFixturePath("да");
                if (voice.ModelPresent && accuracyDaFixture != null && File.Exists(accuracyDaFixture))
                {
                    SetupReachAccuracyLow();
                    var da = ReadWavPcm16(accuracyDaFixture);
                    voice.FeedFixture(da, da.Length); // команда придёт в поток окна через очередь диспетчера
                    var voiceRestart = await WaitFor(
                        () => preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready, TimeSpan.FromSeconds(3));
                    Assert(voiceRestart && sceneSetupStage == SceneSetupStage.Ready
                            && preGame.SceneSetupHintText == SceneSetupHintReady,
                        "голос «да» на «Точность низка» повторяет настройку: шаг готовности",
                        "stage=" + sceneSetupStage + ", hint=«" + preGame.SceneSetupHintText + "»");
                    preGame.GoBack(); // выход с настройки без сохранения
                    Assert(preGame.CurrentScreen == PreGameScreen.Menu && !sceneSetupActive,
                        "после голоса «да» выход с настройки ведёт в главное меню",
                        "screen=" + preGame.CurrentScreen + ", active=" + sceneSetupActive);
                }
                else
                {
                    Say("шаг=голос-да-точность пропущен: нет модели или фикстуры");
                }

                // (д) показ не принят, пока рука двигалась; после остановки принят через
                // время удержания из настроек (те же часы, что вели удержание;
                // S125, T110ac, T110ae4)
                SetupEnterPoints();
                var (moveU, moveV) = SceneSetupTargets[0];
                var moveX = moveU * shell.ActualWidth;
                var moveY = (1.0 - moveV) * shell.ActualHeight;
                // 3 секунды движения: треугольный ход туда-обратно, размах 250 px, период 0,6 с —
                // скорость хода по модулю постоянная, 500 px за 0,3 с ≈ 23 град/с на плоскости
                // демо-сцены (1 градус ≈ 73 px), выше порога покоя StillSpeedDegPerSec 12 град/с;
                // дрожь и медленный синус (80 px, 1 с ≈ 7 град/с) этим порогом считаются покоем
                for (var ticks = 0; ticks < 90; ticks++)
                {
                    var moveT = ticks / 30.0;
                    // tri(t) = 4·|frac(t/T + 0,25) − 0,5| − 1: значения от −1 до 1, ход линейный,
                    // скорость по модулю постоянная (T = 0,6 с)
                    var moveTri = 4.0 * Math.Abs(moveT / 0.6 + 0.25 - Math.Floor(moveT / 0.6 + 0.25)) - 1.0;
                    gestureDemoPose = GestureDemo.PointAt(
                        moveX + (250.0 * moveTri), moveY,
                        shell.ActualWidth, shell.ActualHeight);
                    StepSceneSetup(1.0 / 30.0);
                }

                Assert(sceneSetupAims.Count == 0,
                    "показ не принят, пока рука двигалась",
                    "показов=" + sceneSetupAims.Count.ToString(inv));
                gestureDemoPose = GestureDemo.PointAt(moveX, moveY, shell.ActualWidth, shell.ActualHeight);
                var moveAims = sceneSetupAims.Count;
                var ticksToAccept = 0;
                for (var ticks = 0; ticks < 200 && sceneSetupAims.Count == moveAims; ticks++)
                {
                    ticksToAccept = ticks;
                    StepSceneSetup(1.0 / 30.0);
                }

                gestureDemoPose = null;
                Assert(sceneSetupAims.Count == moveAims + 1 && ticksToAccept >= (int)(tuning.HoldSec * 30),
                    "после остановки показ принят не раньше времени удержания из настроек",
                    "показов=" + sceneSetupAims.Count.ToString(inv)
                    + ", тиков до приёма=" + ticksToAccept.ToString(inv));
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && !sceneSetupActive,
                    "выход с настройки после проверки приёма ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // число целей шага повтора показа (решатель не сошёлся, S113; T110y3b):
                // шапка с «Нет» и «Повторить показ» — четыре; полоса строит RebuildSceneSetup
                StartSceneSetup();
                shell.UpdateLayout();
                preGame.SetSceneSetupStep(PreGameChrome.SceneSetupStep.Retry);
                shell.UpdateLayout();
                AssertScreenFits("полная настройка: повтор показа");
                Assert(CollectGestureTargets(preGame.GestureRoot!).Count == 4,
                    "на шаге повтора показа целей четыре: шапка с «Нет» и «Повторить показ» (T110y3b, S155)",
                    "целей=" + CollectGestureTargets(preGame.GestureRoot!).Count.ToString(inv));
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && !sceneSetupActive,
                    "выход с шага повтора ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen + ", active=" + sceneSetupActive);

                // голос «да» на шаге готовности полной настройки (S84, S87, S121, T110c):
                // фикстура «да» без микрофона нажимает «Готов» — открывается шаг показов
                // с первой точки и первого прохода, как от кивка. Нет модели или фикстуры:
                // шаг пропущен с записью в журнал, как прежние голосовые шаги
                var readyDaFixture = VoiceFixturePath("да");
                if (voice.ModelPresent && readyDaFixture != null && File.Exists(readyDaFixture))
                {
                    StartSceneSetup();
                    var daNext = FindButtonByText(preGame.Root, "Дальше ›");
                    Assert(daNext != null, "«Дальше ›» шага диагонали для голоса «да» найдена",
                        "screen=" + preGame.CurrentScreen);
                    daNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.SetupStep == PreGameChrome.SceneSetupStep.Ready,
                        "вход для голоса «да» открыт шаг готовности", "step=" + preGame.SetupStep);
                    var da = ReadWavPcm16(readyDaFixture);
                    voice.FeedFixture(da, da.Length); // команда придёт в поток окна через очередь диспетчера
                    var voiceReady = await WaitFor(
                        () => preGame.SetupStep == PreGameChrome.SceneSetupStep.Points, TimeSpan.FromSeconds(3));
                    Assert(voiceReady && preGame.SceneSetupCounterText == "1 из 5"
                            && preGame.SceneSetupPassLineText == "Круг 1 из 2 · центр",
                        "голос «да» на шаге готовности нажимает «Готов»: шаг показов открыт",
                        "step=" + preGame.SetupStep
                        + ", счётчик=" + preGame.SceneSetupCounterText
                        + ", круг=" + preGame.SceneSetupPassLineText);
                    preGame.GoBack();
                    Assert(preGame.CurrentScreen == PreGameScreen.Menu && !sceneSetupActive,
                        "после голоса «да» выход с настройки ведёт в главное меню",
                        "screen=" + preGame.CurrentScreen + ", active=" + sceneSetupActive);
                }
                else
                {
                    Say("шаг=голос-да-готовность пропущен: нет модели или фикстуры");
                }

                // кивок без наведённой кнопки в главном меню ничего не нажимает (S76, S121, T110b):
                // курсора и выбора нет, вопрос на меню не задан
                var menuNodSteps = gestures.StepCount;
                DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
                DriveGestures(WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && !gestures.HasTarget
                        && !gestures.CursorVisible,
                    "на главном меню кивок без наведённой кнопки ничего не нажимает",
                    "screen=" + preGame.CurrentScreen + ", target=" + gestures.HasTarget
                    + ", курсор=" + gestures.CursorVisible
                    + ", StepCount+" + (gestures.StepCount - menuNodSteps).ToString(inv));

                // 1c-назад (S112, T109t2): «‹ Назад» полной настройки ведёт в главное меню
                // без сохранения — файл сцены и число версий не меняются; показ за 20 тиков
                // (0,67 с — меньше остановки 0,3 с и удержания 3 с, S125) не принимается
                var sceneBeforeBack = SceneStore.Load(scenePath);
                StartSceneSetup();
                var backNext = FindButtonByText(preGame.Root, "Дальше ›");
                Assert(backNext != null, "«Дальше ›» повторного входа найдена", "screen=" + preGame.CurrentScreen);
                backNext!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var backReady = FindButtonByText(preGame.Root, "Готов");
                Assert(backReady != null, "«Готов» повторного входа найдена", "screen=" + preGame.CurrentScreen);
                backReady!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                gestureDemoPose = GesturePointAt(shell.ActualWidth * 0.1, shell.ActualHeight * 0.1);
                for (var ticks = 0; ticks < 20; ticks++)
                {
                    StepSceneSetup(1.0 / 30.0);
                }

                gestureDemoPose = null;
                Assert(sceneSetupAims.Count == 0, "показ без удержания (рука движется время больше удержания из настроек) не принят",
                    "показов=" + sceneSetupAims.Count.ToString(inv));
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "«‹ Назад» полной настройки ведёт в главное меню", "screen=" + preGame.CurrentScreen);
                var sceneAfterBack = SceneStore.Load(scenePath);
                Assert(sceneAfterBack.Versions.Count == sceneBeforeBack.Versions.Count
                        && Math.Abs(sceneAfterBack.Current.DiagonalIn - sceneBeforeBack.Current.DiagonalIn) < 1e-9,
                    "«‹ Назад» полной настройки не пишет сцену",
                    "версий было=" + sceneBeforeBack.Versions.Count.ToString(inv)
                    + ", стало=" + sceneAfterBack.Versions.Count.ToString(inv));

                // полная настройка без плоскости (specs/player/trial-scene-change.md, S122, T110ab):
                // с выключателем «плоскости нет» (включается и снимается как в шагах T109u)
                // курсор жеста на шаге диагонали не показывается, хотя демо-рука указывает
                // на «Дальше ›», — иначе кивок при поднятой руке нажимал бы чужую кнопку
                StartSceneSetup();
                shell.UpdateLayout();
                var noPlaneNext = FindButtonByText(preGame.Root, "Дальше ›");
                Assert(noPlaneNext != null, "«Дальше ›» шага диагонали найдена для проверки без плоскости",
                    "screen=" + preGame.CurrentScreen);
                gestureSceneSuppressed = true;
                gestures.Reset();
                var noPlaneSteps = gestures.StepCount;
                var noPlaneAim = GestureAimAt(noPlaneNext!);
                DriveGestures(GesturePointAt(noPlaneAim.X, noPlaneAim.Y), 9);
                Assert(gestures.StepCount > noPlaneSteps && !gestures.CursorVisible,
                    "полная настройка без плоскости: курсор не показывается",
                    "StepCount+" + (gestures.StepCount - noPlaneSteps).ToString(inv)
                    + ", курсор=" + gestures.CursorVisible);
                gestureSceneSuppressed = false;
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "выход с настройки после проверки без плоскости ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // 1c-3d (specs/player/trial-scene.md, S118, T109t2): «3D сцена» главного меню
                // открывает аксонометрию, не заглушку; с сценой рисуются телевизор, сенсор, пол
                // и игрок; без сцены — только пол и скелеты с подписью «Сцена не настроена»
                var scene3dButton = FindButtonByText(preGame.Root, "3D сцена");
                Assert(scene3dButton != null, "кнопка «3D сцена» главного меню найдена",
                    "screen=" + preGame.CurrentScreen);
                scene3dButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Scene3d,
                    "«3D сцена» открывает аксонометрию, не заглушку", "screen=" + preGame.CurrentScreen);
                shell.UpdateLayout();
                AssertScreenFits("3D сцена");
// целей ровно три (шапка с «Нет»: «Нет», «‹ Главное» и плашка профиля, S155), кнопки главного меню
// чужими целями не остались (дефект критика T109t5d)
var scene3dTargets = CollectGestureTargets(preGame.GestureRoot!);
Assert(scene3dTargets.Count == 3,
"на «3D сцене» целей три: шапка с «Нет», «‹ Главное» и плашка профиля (S155)",
"целей=" + scene3dTargets.Count.ToString(inv));
                var scene3dMenuLeftovers = scene3dTargets
                    .Select(t => t.Element as Button)
                    .Where(b => b != null && b.Content is TextBlock menuLabel
                        && (menuLabel.Text == "Танцевать" || menuLabel.Text == "Обучение"
                            || menuLabel.Text == "Настройка сцены" || menuLabel.Text == "Параметры сцены"))
                    .Select(b => b!.Content is TextBlock label ? label.Text : string.Empty)
                    .Distinct()
                    .ToList();
                Assert(scene3dMenuLeftovers.Count == 0,
                    "кнопок главного меню среди целей «3D сцены» нет",
                    "чужих целей=" + scene3dMenuLeftovers.Count.ToString(inv)
                    + (scene3dMenuLeftovers.Count > 0 ? ": " + string.Join(", ", scene3dMenuLeftovers) : string.Empty));
                var scene3dSummary = preGame.Scene3dCanvas.AxonSummary();
                Assert(scene3dSummary.Screen && scene3dSummary.Sensors && scene3dSummary.Floor
                        && scene3dSummary.Player && scene3dSummary.Shapes >= 20,
                    "3D сцена рисует экран, сенсор, пол и игрока",
                    "фигур=" + scene3dSummary.Shapes.ToString(inv)
                    + ", экран=" + scene3dSummary.Screen
                    + ", сенсор=" + scene3dSummary.Sensors
                    + ", пол=" + scene3dSummary.Floor
                    + ", игрок=" + scene3dSummary.Player);
                Assert(Math.Abs(preGame.Scene3dCanvas.AxonViewYawDegrees() - 32.0) < 1e-9,
                    "вид аксонометрии стоит на начальном азимуте",
                    "yaw=" + preGame.Scene3dCanvas.AxonViewYawDegrees().ToString("0.0", inv));
                preGame.Scene3dCanvas.RotateAxon(20.0, -8.0);
                Assert(Math.Abs(preGame.Scene3dCanvas.AxonViewYawDegrees() - 52.0) < 1e-9
                        && Math.Abs(preGame.Scene3dCanvas.AxonViewPitchDegrees() - 14.0) < 1e-9,
                    "вид аксонометрии вращается",
                    "yaw=" + preGame.Scene3dCanvas.AxonViewYawDegrees().ToString("0.0", inv)
                    + ", pitch=" + preGame.Scene3dCanvas.AxonViewPitchDegrees().ToString("0.0", inv));
                preGame.Scene3dCanvas.RotateAxon(-20.0, 8.0);
                preGame.GoBack();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "«‹ Назад» с 3D сцены ведёт в главное меню", "screen=" + preGame.CurrentScreen);
                preGame.SetScene(SceneSettings.Empty);
                preGame.Show(PreGameScreen.Scene3d);
                shell.UpdateLayout();
                var scene3dEmpty = preGame.Scene3dCanvas.AxonSummary();
                Assert(!scene3dEmpty.Screen && !scene3dEmpty.Player && scene3dEmpty.Shapes > 0,
                    "без сцены 3D рисует только пол и скелеты",
                    "фигур=" + scene3dEmpty.Shapes.ToString(inv)
                    + ", экран=" + scene3dEmpty.Screen + ", игрок=" + scene3dEmpty.Player);
                Assert(preGame.Scene3dCaptionVisibility == Visibility.Visible,
                    "без сцены подпись «Сцена не настроена» видна",
                    "caption=" + preGame.Scene3dCaptionVisibility);
                preGame.SetScene(scene = SceneStore.Load(scenePath).Current);
                preGame.Show(PreGameScreen.Menu); // продолжение регрессии — из главного меню

                // 1d: человек стоит и не поднимает руки: таймаут, узнавание по стойке (S63)
                ritualDemo = true;
                ritualDemoStand = true;
                ShowLogin();
                for (var spent = 0.0; spent < RitualTimeoutLimitSec && lastRitualState.Phase != RitualPhase.TimedOut; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                }

                Assert(lastRitualState.Phase == RitualPhase.TimedOut, "стояние без движения кончается таймаутом",
                    "phase=" + lastRitualState.Phase);
                Assert(ritualMatch.Profile != null && ritualMatch.Profile.Name == "Демо", "после таймаута человек узнаётся по стойке",
                    "match=" + (ritualMatch.Profile != null ? ritualMatch.Profile.Name : "null")
                    + ", similarity=" + ritualMatch.Similarity.ToString("0.000", inv));
                Assert(preGame.CurrentScreen == PreGameScreen.Login, "после таймаута окно ждёт человека на входе",
                    "screen=" + preGame.CurrentScreen);

                // 1d-проверка: панели «Эталон» и «Вы» целиком в площади (T110g2)
                AssertLoginPanelsInArea();

                // 1d-повтор (specs/player/trial-scene.md, S111, T109s): кнопки «Повторить» нет,
                // подсказка «Встаньте в кадр и повторите», через 1,5 секунды ритуал начинается сам
                Assert(FindButtonByText(preGame.Root, "Повторить") == null,
                    "кнопки «Повторить» на входе после таймаута нет", "screen=" + preGame.CurrentScreen);
                Assert(preGame.LoginNoteText == "Встаньте в кадр и повторите",
                    "после таймаута подсказка «Встаньте в кадр и повторите»",
                    "note=" + (preGame.LoginNoteText.Length == 0 ? "пусто" : "«" + preGame.LoginNoteText + "»"));
                var restarted = false;
                for (var spent = 0.0; spent < 2.0 && lastRitualState.Phase == RitualPhase.TimedOut; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                    if (lastRitualState.Phase == RitualPhase.Waiting)
                    {
                        restarted = true;
                    }
                }

                Assert(restarted && lastRitualState.Phase == RitualPhase.Waiting,
                    "таймаут перезапускает ритуал сам за 1,5 секунды",
                    "phase=" + lastRitualState.Phase + ", restarted=" + restarted);

                // 1d-жесты: на входе жесты не читаются (trial-gesture-menu S72, T76): Step не вызывается
                var gestureSteps = gestures.StepCount;
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 5);
                Assert(gestures.StepCount == gestureSteps && !gestures.CursorVisible, "на входе жесты не читаются",
                    "StepCount+" + (gestures.StepCount - gestureSteps).ToString(inv) + ", cursor=" + gestures.CursorVisible);
                ritualDemoStand = false;

                // 1d-кивок (S121, T110b): на входе после ритуала кивок без курсора выполняет
                // «Это я»: целей и плоскости на входе нет, Step идёт с пустым списком целей,
                // ответ головой решает окно
                ritualDemo = true;
                ShowLogin();
                for (var spent = 0.0; spent < RitualDemoLimitSec && lastRitualState.Phase != RitualPhase.Done; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                }

                Assert(lastRitualState.Phase == RitualPhase.Done && preGame.HasHeadAnswer,
                    "после ритуала на входе ждёт ответ головой (S121)",
                    "phase=" + lastRitualState.Phase + ", hasHeadAnswer=" + preGame.HasHeadAnswer);
                var loginNodSteps = gestures.StepCount;
                DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
                Assert(gestures.StepCount > loginNodSteps && !gestures.CursorVisible,
                    "на входе-вопросе тики жестов идут без курсора",
                    "StepCount+" + (gestures.StepCount - loginNodSteps).ToString(inv)
                    + ", курсор=" + gestures.CursorVisible);
                DriveGestures(WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
                Assert(!gestures.CursorVisible && preGame.CurrentScreen == PreGameScreen.Menu,
                    "на входе после ритуала кивок без курсора выполняет «Это я»",
                    "screen=" + preGame.CurrentScreen + ", курсор=" + gestures.CursorVisible);
                ritualDemo = false;

                // 1e: после ритуала без совпадения профиль выбран или создан из списка со входа: мерки входа дописаны (S61)
                profiles = DemoProfiles.Build(withDemo: false, demoCurrent: false);
                appliedProfileId = null;
                preGame.SetProfiles(profiles);
                ShowLogin();
                ritualDemo = true;
                for (var spent = 0.0; spent < RitualDemoLimitSec; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                    if (ritualFinished)
                    {
                        break; // Done: дальше ведут следующие шаги (граница от констант, T110v)
                    }
                }

                Assert(ritualFinished && ritualMatch.Similarity < ProfileMatcher.SuggestAt, "без совпадения профиль не предложен",
                    "similarity=" + ritualMatch.Similarity.ToString("0.000", inv));
                Assert(preGame.LoginNoteText == "Создайте профиль или выберите из списка"
                        + "\nКивните — новый профиль, покачайте головой — выбрать из списка",
                    "вход без совпадения зовёт создать или выбрать профиль (T110z4)",
                    "note=" + (preGame.LoginNoteText.Length == 0 ? "пусто" : "«" + preGame.LoginNoteText + "»"));

                // T110z4: в «Не узнал» есть ответ головой, а ряд кнопок между тиками ритуала
                // не перестраивается — кнопка под мышью сохраняется между нажатием и отпусканием
                Assert(preGame.HeadAnswer.Yes != null && preGame.HeadAnswer.No != null,
                    "вход без совпадения ждёт и кивок, и покачивание",
                    "yes=" + (preGame.HeadAnswer.Yes != null) + ", no=" + (preGame.HeadAnswer.No != null));
                var newProfileButton = preGame.LoginButtonByText("Новый профиль");
                Assert(newProfileButton != null, "вход без совпадения показывает «Новый профиль»",
                    "screen=" + preGame.CurrentScreen);
                StepRitual(1.0 / 30.0);
                StepRitual(1.0 / 30.0);
                Assert(ReferenceEquals(preGame.LoginButtonByText("Новый профиль"), newProfileButton),
                    "кнопка ряда входа не перестраивается между тиками ритуала",
                    "та же ссылка=" + ReferenceEquals(preGame.LoginButtonByText("Новый профиль"), newProfileButton));

                // голос в «Не узнал» (T110z4): «да» — создание профиля, «нет» — выбор из списка,
                // тот же путь OnVoiceCommand, что на экранах-вопросах (S121)
                OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                    "в состоянии «Не узнал» голос «да» открывает создание профиля",
                    "screen=" + preGame.CurrentScreen);
                preGame.Show(PreGameScreen.Login); // ряд и ответ головой собираются при показе экрана (T110z4)
                OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
                Assert(preGame.CurrentScreen == PreGameScreen.Profiles,
                    "в состоянии «Не узнал» голос «нет» открывает выбор профиля",
                    "screen=" + preGame.CurrentScreen);

                preGame.Show(PreGameScreen.Profile); // «Выбрать профиль»: экран профиля открыт с входа
                var anya = profiles.Profiles.First(p => p.Name == "Аня");
                SelectProfile(anya.Id);
                Assert(profiles.Current != null && profiles.Current.Name == "Аня" && profiles.Current.Versions.Count == 2,
                    "выбор профиля со входа дописывает мерки версией",
                    "current=" + (profiles.Current != null ? profiles.Current.Name : "null")
                    + ", versions=" + (profiles.Current != null ? profiles.Current.Versions.Count.ToString(inv) : "нет"));

                ShowLogin();
                ritualDemo = true;
                for (var spent = 0.0; spent < RitualDemoLimitSec; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                    if (ritualFinished)
                    {
                        break; // Done: дальше ведут следующие шаги (граница от констант, T110v)
                    }
                }

                preGame.Show(PreGameScreen.Profile);
                CreateProfile("Тест", "#7FD3FF");
                Assert(profiles.Current != null && profiles.Current.Name == "Тест" && profiles.Current.Versions.Count == 1,
                    "новый профиль со входа получает мерки первой версией",
                    "current=" + (profiles.Current != null ? profiles.Current.Name : "null")
                    + ", versions=" + (profiles.Current != null ? profiles.Current.Versions.Count.ToString(inv) : "нет"));
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "после создания профиля открыто главное меню",
                    "screen=" + preGame.CurrentScreen);
                ritualDemo = false;

                // 1f: перезапись мерок с экрана профиля (S67): профили открыты с главного меню; после ритуала версия
                // дописана, текущий профиль прежний, возврат на экран профиля; «Отмена» без записи; «Назад» — в меню
                preGame.Show(PreGameScreen.Profile);
                var anyaBefore = profiles.Profiles.First(p => p.Name == "Аня");
                var versionsBefore = anyaBefore.Versions.Count;
                remeasureProfileId = anyaBefore.Id; // как «Перезаписать мерки» (RitualRequested)
                ShowLogin();
                Assert(preGame.CurrentScreen == PreGameScreen.Login, "перезапись мерок открывает экран входа",
                    "screen=" + preGame.CurrentScreen);
                ritualDemo = true;
                for (var spent = 0.0; spent < RitualDemoLimitSec && preGame.CurrentScreen == PreGameScreen.Login; spent += 1.0 / 30.0)
                {
                    StepRitual(1.0 / 30.0);
                }

                Assert(preGame.CurrentScreen == PreGameScreen.Profile, "после ритуала перезапись возвращает на экран профиля",
                    "screen=" + preGame.CurrentScreen);
                var anyaAfter = profiles.Profiles.First(p => p.Name == "Аня");
                Assert(anyaAfter.Versions.Count == versionsBefore + 1, "перезапись дописывает версию мерок",
                    "было=" + versionsBefore.ToString(inv) + ", стало=" + anyaAfter.Versions.Count.ToString(inv));
                Assert(profiles.Current != null && profiles.Current.Name == "Тест", "перезапись не меняет текущий профиль",
                    "current=" + (profiles.Current != null ? profiles.Current.Name : "null"));

                remeasureProfileId = anyaAfter.Id;
                ShowLogin();
                CloseProfiles(); // «Отмена» на входе
                Assert(remeasureProfileId == null && preGame.CurrentScreen == PreGameScreen.Profile,
                    "отмена перезаписи возвращает на экран профиля", "screen=" + preGame.CurrentScreen);
                Assert(profiles.Profiles.First(p => p.Name == "Аня").Versions.Count == versionsBefore + 1,
                    "отмена перезаписи не пишет мерок",
                    "versions=" + profiles.Profiles.First(p => p.Name == "Аня").Versions.Count.ToString(inv));
                CloseProfiles(); // «Назад»
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "после перезаписи «Назад» возвращает туда, откуда открыты профили", "screen=" + preGame.CurrentScreen);
                ritualDemo = false;

                // 1f-фокус: клавиатурный фокус-гард на экране «Изменить» (specs/player/trial-layout-gesture.md,
                // S147, T109ld; specs/player/trial-pre-game.md, S100): при фокусе в поле имени буквы
                // и пробел доходят до поля, окно не переключает голос и не дёргает носитель и паузу (T109a)
                preGame.Show(PreGameScreen.Profile);
                shell.UpdateLayout();
                var editTile = preGame.GestureRoot == null ? null : FindButtonByText(preGame.GestureRoot, "Изменить");
                Assert(editTile != null, "кнопка «Изменить» на «Профиле» найдена",
                    "screen=" + preGame.CurrentScreen);
                editTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                    "«Изменить» открывает экран правки", "screen=" + preGame.CurrentScreen);
                var nameBox = preGame.GestureRoot == null ? null : FindTextBox(preGame.GestureRoot);
                Assert(nameBox != null, "поле имени на «Изменить» найдено в строке состояния",
                    "screen=" + preGame.CurrentScreen);
                Assert(nameBox != null && nameBox.Focus() && ReferenceEquals(Keyboard.FocusedElement, nameBox),
                    "фокус клавиатуры в поле имени",
                    "focused=" + (Keyboard.FocusedElement?.GetType().Name ?? "нет"));
                // T109lg: поле имени предзаполнено именем выбранного профиля (S147), каретка после
                // программного фокуса стоит в начале текста, символы вставляются перед именем;
                // проверка читает длину до клавиши и ждёт прибавление одного символа, горячие
                // клавиши молчат (S100, T109a)
                var nameLength0 = nameBox!.Text.Length;
                var voiceBeforeKey = voice.Enabled;
                SendKey(Key.V);
                Assert(nameBox.Text.Length == nameLength0 + 1 && voice.Enabled == voiceBeforeKey,
                    "в поле имени клавиша V вводит символ и не переключает микрофон",
                    "длина было=" + nameLength0.ToString(inv) + ", стало=" + nameBox.Text.Length.ToString(inv)
                    + ", голос было=" + voiceBeforeKey + ", стало=" + voice.Enabled);
                var positionBeforeKey = media.Position.TotalSeconds;
                var nameLength1 = nameBox.Text.Length;
                SendKey(Key.R);
                Assert(nameBox.Text.Length == nameLength1 + 1 && media.Position.TotalSeconds == positionBeforeKey,
                    "в поле имени клавиша R вводит символ и не перезапускает носитель",
                    "длина было=" + nameLength1.ToString(inv) + ", стало=" + nameBox.Text.Length.ToString(inv)
                    + ", позиция было=" + positionBeforeKey.ToString("0.000", inv)
                    + ", стало=" + media.Position.TotalSeconds.ToString("0.000", inv));
                var pausedBeforeKey = paused;
                var nameLength2 = nameBox.Text.Length;
                SendKey(Key.Space);
                Assert(nameBox.Text.Length == nameLength2 + 1 && paused == pausedBeforeKey,
                    "в поле имени пробел вводится и не ставит паузу",
                    "длина было=" + nameLength2.ToString(inv) + ", стало=" + nameBox.Text.Length.ToString(inv)
                    + ", пауза было=" + pausedBeforeKey + ", стало=" + paused);

                // «Цвет ›» открывает экран шести пятен; выбор пятна подсвечен и возвращает на «Изменить» (S147)
                var colourTile = FindButtonByText(preGame.GestureRoot!, "Цвет ›");
                Assert(colourTile != null, "кнопка «Цвет ›» на «Изменить» найдена",
                    "screen=" + preGame.CurrentScreen);
                colourTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileColours,
                    "«Цвет ›» открывает экран цвета", "screen=" + preGame.CurrentScreen);
                AssertScreenFits("цвет");
                var colourSpot = FindButtonByText(preGame.GestureRoot!, "Выбран");
                Assert(colourSpot != null, "выбранный цвет подсвечен словом «Выбран»",
                    "screen=" + preGame.CurrentScreen);
                colourSpot!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                    "выбор цвета возвращает на «Изменить»", "screen=" + preGame.CurrentScreen);
                var editorCancel = preGame.ProfileCancelButtonElement as Button;
                Assert(editorCancel != null, "кнопка «Отмена» на «Изменить» найдена",
                    "screen=" + preGame.CurrentScreen);
                editorCancel!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Profile, "«Отмена» возвращает на «Профиль»",
                    "screen=" + preGame.CurrentScreen);
                var hubBackButton = FindButtonByText(preGame.GestureRoot!, "‹ Кто играет");
                Assert(hubBackButton != null, "«‹ Кто играет» шапки найдена на «Профиле»",
                    "screen=" + preGame.CurrentScreen);
                hubBackButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Profiles,
                    "«‹ Кто играет» ведёт на «Кто играет»", "screen=" + preGame.CurrentScreen);
                CloseProfiles(); // «‹ Главное»: экран возврата — главное меню — 1new ждёт главное меню
                Assert(preGame.CurrentScreen == PreGameScreen.Menu,
                    "после редактора «Назад» возвращает в главное меню", "screen=" + preGame.CurrentScreen);

                // 1new: путь по новому дереву (specs/player/trial-layout-gesture.md, S140, S141,
                // редакция 3, T110y1): главное меню → стиль с полосой и листанием у края → записи
                // с вкладками и листанием → карточка записи → назад по шапке; на каждом экране
                // проверка «экран помещается в сетку»
                AssertScreenFits("главное меню");
                var menuBandTargets = CollectGestureTargets(preGame.GestureRoot!);
                // целей меню: одна плашка профиля в шапке («‹ Назад» в шапке меню нет, S142)
                // и шесть кнопок полосы — добавилась «Настройки» (S2, T110ae3, T110ae4)
                Assert(menuBandTargets.Count == 7, "целей главного меню семь: плашка профиля и шесть кнопок полосы",
                    "целей=" + menuBandTargets.Count.ToString(inv));
                var danceMenuButton = FindButtonByText(preGame.GestureRoot!, "Танцевать");
                Assert(danceMenuButton != null, "кнопка «Танцевать» найдена в главном меню",
                    "screen=" + preGame.CurrentScreen);
                danceMenuButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Styles && preGame.HeaderText == "Стиль",
                    "«Танцевать» открывает экран стиля", "screen=" + preGame.CurrentScreen + ", header=" + preGame.HeaderText);
                AssertScreenFits("стиль");
                var stylesTargets = CollectGestureTargets(preGame.GestureRoot!);
                Assert(stylesTargets.Count == 8, "целей «Стиля» восемь: три в шапке («Нет», «‹ Главное», профиль) и пять в полосе (S155)",
                    "целей=" + stylesTargets.Count.ToString(inv));
                Assert(preGame.StylesPage == 0 && preGame.StylesPageCount == 4
                        && preGame.StyleButtonTitles.Count == 5 && preGame.SelectedStyleButtonTitle == null,
                    "первая страница стиля показывает пять стилей из четырёх страниц, текущий стиль на ней не стоит",
                    "страница=" + preGame.StylesPage.ToString(inv)
                    + ", страниц=" + preGame.StylesPageCount.ToString(inv)
                    + ", стилей=" + preGame.StyleButtonTitles.Count.ToString(inv)
                    + ", выбран=" + (preGame.SelectedStyleButtonTitle ?? "нет"));

                // листание у края (S149, редакция 3): рука демо-человека за правым краем на высоте
                // полосы, неподвижно время удержания из настроек (T110ae4) — вторая страница;
                // край полосы 0,856 H
                // состояние листалки в подробностях отказов листания (T110ae4): кольца, зоны,
                // доля курсора — следующий отказ читается по журналу
                string PagerState() => "кольцо›=" + edgePager.ForwardProgress.ToString("0.00", inv)
                    + ", кольцо‹=" + edgePager.BackwardProgress.ToString("0.00", inv)
                    + ", зона›=" + edgePager.InForwardZone.ToString(inv)
                    + ", зона‹=" + edgePager.InBackwardZone.ToString(inv)
                    + ", u=" + (gestures.CursorX / shell.ActualWidth).ToString("0.000", inv);
                var bandCenterY = 0.856 * shell.ActualHeight;
                DriveGestures(GesturePointAt(1.06 * shell.ActualWidth, bandCenterY), HoldTicks(1.5));
                Assert(preGame.StylesPage == 1 && preGame.StyleButtonTitles.Count == 5,
                    "рука за правым краем время удержания из настроек переворачивает на вторую страницу",
                    "страница=" + preGame.StylesPage.ToString(inv)
                    + ", стилей=" + preGame.StyleButtonTitles.Count.ToString(inv)
                    + ", " + PagerState());
                // рука вернулась в окно (взвод листания), затем за левый край — первая страница
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 15);
                DriveGestures(GesturePointAt(-0.06 * shell.ActualWidth, bandCenterY), HoldTicks(1.5));
                Assert(preGame.StylesPage == 0 && preGame.StyleButtonTitles.Count == 5,
                    "рука за левым краем возвращает на первую страницу",
                    "страница=" + preGame.StylesPage.ToString(inv)
                    + ", " + PagerState());
                // на первой странице листание назад не действует: рука за левым краем держится дольше удержания из настроек
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 15);
                DriveGestures(GesturePointAt(-0.06 * shell.ActualWidth, bandCenterY), HoldTicks(1.5));
                Assert(preGame.StylesPage == 0, "на первой странице рука за левым краем страницу не меняет",
                    "страница=" + preGame.StylesPage.ToString(inv)
                    + ", " + PagerState());
                // на последней странице листание вперёд не действует: рука за правым краем дольше удержания из настроек
                preGame.TurnStylesPage(3); // четвёртая страница (S143): 5, 5, 5, 4
                shell.UpdateLayout();
                Assert(preGame.StylesPage == 3 && preGame.StyleButtonTitles.Count == 4,
                    "на последней странице стиля четыре кнопки",
                    "страница=" + preGame.StylesPage.ToString(inv)
                    + ", стилей=" + preGame.StyleButtonTitles.Count.ToString(inv));
                DriveGestures(GesturePointAt(1.06 * shell.ActualWidth, bandCenterY), HoldTicks(1.5));
                Assert(preGame.StylesPage == 3, "на последней странице рука за правым краем страницу не меняет",
                    "страница=" + preGame.StylesPage.ToString(inv)
                    + ", " + PagerState());
                preGame.TurnStylesPage(-3); // первая страница для шагов ниже
                shell.UpdateLayout();

                // листание голосом (T110x2, T110y3a): на «Стиле» фикстура «следующая страница»
                // перелистывает на вторую страницу, «предыдущая страница» — обратно на первую;
                // курсор не нужен: листание голосом работает и с опущенной рукой. Нет модели
                // или фикстур в манифесте — шаг пропускается с записью в журнал
                var nextPageFixture = VoiceFixturePath("следующая страница");
                var prevPageFixture = VoiceFixturePath("предыдущая страница");
                if (voice.ModelPresent && nextPageFixture != null && File.Exists(nextPageFixture)
                    && prevPageFixture != null && File.Exists(prevPageFixture))
                {
                    DriveGestures(GestureDemo.Stance(), 5); // рука опущена: голос листает без курсора
                    var nextPagePcm = ReadWavPcm16(nextPageFixture);
                    voice.FeedFixture(nextPagePcm, nextPagePcm.Length);
                    var voicePageTurned = await WaitFor(() => preGame.StylesPage == 1, TimeSpan.FromSeconds(3));
                    shell.UpdateLayout();
                    Assert(voicePageTurned, "«следующая страница» голосом перелистывает «Стиль» на вторую страницу",
                        "страница=" + preGame.StylesPage.ToString(inv));
                    var prevPagePcm = ReadWavPcm16(prevPageFixture);
                    voice.FeedFixture(prevPagePcm, prevPagePcm.Length);
                    var voicePageBack = await WaitFor(() => preGame.StylesPage == 0, TimeSpan.FromSeconds(3));
                    shell.UpdateLayout();
                    Assert(voicePageBack, "«предыдущая страница» голосом возвращает «Стиль» на первую страницу",
                        "страница=" + preGame.StylesPage.ToString(inv));
                }
                else
                {
                    Say("шаг=голос-листание пропущен: нет модели или фикстур ("
                        + (nextPageFixture ?? "нет") + ", " + (prevPageFixture ?? "нет") + ")");
                }

                // «Локинг» открывает записи: вкладка с записями, карточки в ряду (S143, S144);
                // «Локинг» стоит на второй странице (пять стилей на странице, редакция 3)
                preGame.TurnStylesPage(1);
                shell.UpdateLayout();
                // в наборе регрессии у «Локинг» три базовые связки, «Полных» нет: вкладки «Базовые 3»
                // и «Продвинутые 3», одна страница, листания нет (S144)
                var lockStyleButton = FindButtonByText(preGame.GestureRoot!, "Локинг");
                Assert(lockStyleButton != null, "кнопка «Локинг» найдена на экране стиля",
                    "screen=" + preGame.CurrentScreen);
                lockStyleButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Records && preGame.HeaderText == "Записи: Локинг"
                        && TabSelected("Базовые 3") && preGame.CardTitles.Count == 3
                        && preGame.RecordsPageCount == 1,
                    "«Локинг» открывает записи: вкладка «Базовые 3» в полосе, три карточки, одной странице листания нет",
                    "screen=" + preGame.CurrentScreen + ", header=" + preGame.HeaderText
                    + ", базовые=" + TabSelected("Базовые 3").ToString(inv)
                    + ", карточек=" + preGame.CardTitles.Count.ToString(inv)
                    + ", страниц=" + preGame.RecordsPageCount.ToString(inv));
                AssertScreenFits("записи");

                // карточка записи (S145, T109lc): связка 5 набора регрессии; два ряда целей,
                // сведения в строке состояния, «Назад» стала шапкой «‹ Записи»
                var comboCard = FindCardByTitle(preGame.Root, "Связка 5");
                Assert(comboCard != null, "карточка «Связка 5» найдена на «Записях»",
                    "карточек=" + preGame.CardTitles.Count.ToString(inv));
                var firstTakeOfCombo5 = preGame.RecordOfType(5);
                (Gesture.GetAction(comboCard!) as Action)?.Invoke(); // тот же путь, что клик мышью и жест
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Record && cardSeq == (firstTakeOfCombo5?.Seq ?? string.Empty),
                    "карточка «Связка 5» открыта с записи первого исполнения",
                    "screen=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq);
                AssertScreenFits("карточка записи");
                Say("шаг=карточка-состояние текст=" + preGame.RecordStatusText
                    + " исполнений=" + preGame.TakesCount.ToString(inv));
                Assert(preGame.RecordStatusText.Contains("Связка 5") && preGame.RecordStatusText.Contains("Сложность"),
                    "строка состояния карточки называет запись и сложность",
                    "текст=" + preGame.RecordStatusText);
                // карточка записи в рамке (S145, T110y2): полоса из шести («0,5×»..«2×»,
                // «Ракурс ›», «Старт»), сведений карточка в поле содержания, ряд целей над
                // карточкой — «‹»/«›» исполнений при больше одного; «Один»/«Вдвоём» вне duo нет
                Assert(preGame.BandCount == 6
                        && FindButtonByText(preGame.GestureRoot!, "Ракурс ›") != null
                        && FindButtonByText(preGame.GestureRoot!, "Старт") != null
                        && FindButtonByText(preGame.GestureRoot!, "0,5×") != null,
                    "полоса карточки записи — шесть кнопок: ступени скорости, «Ракурс ›» и «Старт»",
                    "кнопок=" + preGame.BandCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);
                Assert((preGame.TakesCount > 1) == (preGame.TakePrevButton != null && preGame.TakeNextButton != null)
                        && preGame.PlayersOneButton == null && preGame.PlayersTwoButton == null,
                    "кнопки исполнений в ряду только при больше одного исполнения, «Один»/«Вдвоём» вне duo нет",
                    "исполнений=" + preGame.TakesCount.ToString(inv)
                    + ", ‹=" + (preGame.TakePrevButton != null).ToString(inv)
                    + ", ›=" + (preGame.TakeNextButton != null).ToString(inv));
                var cardBackButton = FindButtonByText(preGame.GestureRoot!, "‹ Записи");
                Assert(cardBackButton != null, "«‹ Записи» шапки найдена на карточке", "screen=" + preGame.CurrentScreen);
                cardBackButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Records, "«‹ Записи» ведёт к записям стиля",
                    "screen=" + preGame.CurrentScreen);

                // «‹ Стили» шапки ведёт к стилю, «‹ Главное» шапки ведёт в главное меню (S142)
                var headerStylesButton = FindButtonByText(preGame.GestureRoot!, "‹ Стили");
                Assert(headerStylesButton != null, "«‹ Стили» шапки найдена на «Записях»", "screen=" + preGame.CurrentScreen);
                headerStylesButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Styles, "«‹ Стили» шапки ведёт к стилю",
                    "screen=" + preGame.CurrentScreen);
                var headerMenuButton = FindButtonByText(preGame.GestureRoot!, "‹ Главное");
                Assert(headerMenuButton != null, "«‹ Главное» шапки найдена на «Стиле»", "screen=" + preGame.CurrentScreen);
                headerMenuButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "«‹ Главное» шапки ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // «нет» головой: записи → стиль → главное меню (S142)
                preGame.SetGenre("LO");
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Records,
                    "записи «Локинг» открыты для проверки покачивания", "screen=" + preGame.CurrentScreen);
                OnGestureShake();
                Assert(preGame.CurrentScreen == PreGameScreen.Styles, "покачивание на «Записях» ведёт к «Стилю»",
                    "screen=" + preGame.CurrentScreen);
                OnGestureShake();
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "покачивание на «Стиле» ведёт в главное меню",
                    "screen=" + preGame.CurrentScreen);

                // «Кто играет» и «Профиль» (S147, T109ld): карточки игроков, текущий отмечен,
                // выбор открывает «Профиль», «Танцевать» делает игрока текущим и открывает меню
                OpenProfiles();
                AssertScreenFits("кто играет");
                Assert(preGame.ProfileCardNames.Count == profiles.Profiles.Count,
                    "карточки игроков показаны все", "карточек=" + preGame.ProfileCardNames.Count.ToString(inv)
                    + ", профилей=" + profiles.Profiles.Count.ToString(inv));
                Assert(preGame.MarkedProfileCard == profiles.Current?.Name,
                    "текущий игрок отмечен", "отмечен=" + (preGame.MarkedProfileCard ?? "нет")
                    + ", текущий=" + (profiles.Current?.Name ?? "нет"));
                var anyaCard = preGame.ProfileCardButton("Аня");
                Assert(anyaCard != null, "карточка «Аня» найдена на «Кто играет»",
                    "screen=" + preGame.CurrentScreen);
                (Gesture.GetAction(anyaCard!) as Action)?.Invoke(); // тот же путь, что клик мышью и жест
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Profile && preGame.ProfileStatusText.Contains("Аня"),
                    "выбор карточки открывает «Профиль» со сводкой игрока",
                    "screen=" + preGame.CurrentScreen + ", сводка=" + preGame.ProfileStatusText);
                AssertScreenFits("профиль");
                var danceTile = FindButtonByText(preGame.GestureRoot!, "Танцевать");
                Assert(danceTile != null, "кнопка «Танцевать» на «Профиле» найдена",
                    "screen=" + preGame.CurrentScreen);
                danceTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(profiles.Current != null && profiles.Current.Name == "Аня"
                        && preGame.CurrentScreen == PreGameScreen.Menu,
                    "«Танцевать» делает игрока текущим и открывает главное меню",
                    "current=" + (profiles.Current?.Name ?? "нет") + ", screen=" + preGame.CurrentScreen);

                // 1g: жесты на экране стиля (trial-gesture-menu, редакция 2, S73-S75, S95): ореолы всех
                // целей показаны, курсор идёт строго за рукой, цель выбирается по ореолу; 2 секунды
                // курсора на цели не нажимают её, кивок нажимает по переднему фронту сигнала, отдельный
                // кивок через секунду нажимает ту же цель снова (листание); опущенная рука прячет курсор.
                // Все цели теперь в сетке: Fits истинно, у каждой цели своя зона (S141, T109lb)
                preGame.Show(PreGameScreen.Styles);
                preGame.TurnStylesPage(1); // «Локинг» на второй странице (пять стилей на странице, редакция 3)
                shell.UpdateLayout();
                var locButton = FindButtonByText(preGame.GestureRoot!, "Локинг");
                Assert(locButton != null, "кнопка «Локинг» найдена для жеста", "screen=" + preGame.CurrentScreen);
                var gestureActivations = new List<FrameworkElement>();
                gestures.Activated += element => gestureActivations.Add(element); // счёт нажатий кивком (1g, 3, 5)

                // 1g-без-сцены (specs/player/trial-scene.md, S115, T109u): сцены нет и демо-подмены нет —
                // Step не вызывается, курсор не показывается, отладочная строка знает причину.
                // Экран стиля уже показан выше; повторный Show пересобирает цели и отвязывает
                // найденную «Локинг» от дерева (T109li: после него ZoneAim давал точку (0;0), а
                // GestureAimAt бросал «элемент Visual не является предком»)
                gestureSceneSuppressed = true;
                gestures.Reset();
                var noSceneSteps = gestures.StepCount;
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 6);
                Assert(gestures.StepCount > noSceneSteps && !gestures.CursorVisible && !gestures.HasTarget,
                    "без сцены курсор жеста не показывается, а Step считает кивок и покачивание (S115, T110b)",
                    "StepCount+" + (gestures.StepCount - noSceneSteps).ToString(inv)
                    + ", cursor=" + gestures.CursorVisible + ", target=" + gestures.HasTarget);
                Assert(status.Text == GestureSceneMissingText, "без сцены отладочная строка называет причину",
                    "status=" + status.Text);
                gestureSceneSuppressed = false;

                var libTargets = CollectGestureTargets(preGame.GestureRoot!);
                var aimPoint = ZoneAim(libTargets, locButton!, "жесты-стиль");
                var aimPointing = GesturePointAt(aimPoint.X, aimPoint.Y);
                DriveGestures(aimPointing, 10);
var visibleHalos = gestureOverlay.Root.Children.OfType<System.Windows.Shapes.Rectangle>()
.Count(rectangle => rectangle.Visibility == Visibility.Visible
&& (rectangle.Tag as string) != "hold-fill"); // заполнение удержания (S154) — не ореол: растёт на цели при HoldProgress > 0, считаются только ореолы
Assert(visibleHalos == libTargets.Count && gestures.HaloBounds.Count == libTargets.Count,
"на стиле показаны ореолы всех целей (заполнение удержания не считается)",
"прямоугольников=" + visibleHalos.ToString(inv)
+ ", целей=" + libTargets.Count.ToString(inv)
+ ", зон=" + gestures.HaloBounds.Count.ToString(inv)
+ ", курсор=" + gestures.CursorVisible);
                Assert(ReferenceEquals(gestures.ActiveElement, locButton) && gestures.HasTarget,
                    "наведение выбирает «Локинг» по его ореолу",
                    "hasTarget=" + gestures.HasTarget
                    + ", курсор=" + gestures.CursorVisible
                    + ", x=" + gestures.CursorX.ToString("0.0", inv)
                    + ", y=" + gestures.CursorY.ToString("0.0", inv));
                var cursorFromAim = Math.Sqrt(Math.Pow(gestures.CursorX - aimPoint.X, 2.0) + Math.Pow(gestures.CursorY - aimPoint.Y, 2.0));
                Assert(cursorFromAim <= 3.0, "курсор стоит под рукой, а не в центре кнопки",
                    "от-точки-наведения=" + cursorFromAim.ToString("0.0", inv));

                // 1g-луч (specs/player/trial-scene.md, S115, T109u): с демо-сценой курсор идёт по лучу
                // руки. Спокойный курсор (T110h, T110h3: One Euro 0,3 Гц, заморозка 0,3 градуса)
                // сходится к новой цели не мгновенно, поэтому проверка разделена на две: геометрия
                // «луч → пиксели окна» — первый кадр наведения выдаёт сырой луч, равный поданному,
                // и установившийся спокойный курсор — с допуском в градусах.
                const double FirstFrameTolerancePx = 3.0; // первый кадр: луч ещё сырой
                const double CalmCursorTolerancePx = 41.0; // 1,0 градус при 41 пикселе на градус
                const double PxPerDegree = 41.0;
                var locBounds = locButton!.TransformToAncestor(shell).TransformBounds(new Rect(locButton.RenderSize));
                var locCenter = GestureAimAt(locButton!);
                var locPointing = GesturePointAt(locCenter.X, locCenter.Y);
                // Перед наведением — стойка с опущенными руками дольше HoldOffSec (0,4 с): трекер
                // теряет указывающую руку и сбрасывает ступени успокоения (T110h3), поэтому первый
                // кадр нового наведения выдаёт сырой луч, равный поданному.
                DriveGestures(GestureDemo.Stance(), 15); // 0,5 с: дольше HoldOffSec 0,4 с
                gestureDemoPose = locPointing;
                var firstFrameFromCenter = -1.0;
                var stopFromCenter = -1.0;
                var cursorArrivedTick = -1;
                for (var tick = 0; tick < 90 && cursorArrivedTick < 0; tick++) // 90 тиков по 1/30 с = 3 с
                {
                    UpdateGestures();
                    if (!gestures.CursorVisible)
                    {
                        continue;
                    }

                    var fromCenter = Math.Sqrt(Math.Pow(gestures.CursorX - locCenter.X, 2.0)
                        + Math.Pow(gestures.CursorY - locCenter.Y, 2.0));
                    if (firstFrameFromCenter < 0.0)
                    {
                        firstFrameFromCenter = fromCenter; // первый видимый кадр: луч ещё сырой
                    }

                    stopFromCenter = fromCenter;
                    if (fromCenter <= CalmCursorTolerancePx)
                    {
                        cursorArrivedTick = tick;
                    }
                }

                gestureDemoPose = null;
                var cursorArrivedSec = cursorArrivedTick < 0 ? -1.0 : (cursorArrivedTick + 1) / 30.0;
                Assert(gestures.CursorVisible && firstFrameFromCenter >= 0.0
                        && firstFrameFromCenter <= FirstFrameTolerancePx,
                    "наведение на «Локинг» по лучу: первый кадр даёт курсор в её центре с погрешностью не больше 3 пикселей",
                    "от-центра=" + (firstFrameFromCenter < 0.0
                        ? "нет"
                        : firstFrameFromCenter.ToString("0.0", inv))
                    + ", курсор=" + gestures.CursorVisible
                    + ", центр=" + locCenter.X.ToString("0.0", inv) + "x" + locCenter.Y.ToString("0.0", inv));
                Assert(gestures.CursorVisible && stopFromCenter >= 0.0 && stopFromCenter <= CalmCursorTolerancePx
                        && locBounds.Contains(gestures.CursorX, gestures.CursorY),
                    "наведение на «Локинг» по лучу: спокойный курсор останавливается не дальше 1,0 градуса (41 пиксель) от центра кнопки и внутри кнопки",
                    "от-центра=" + (stopFromCenter < 0.0
                        ? "нет"
                        : stopFromCenter.ToString("0.0", inv) + " пикселя ("
                            + (stopFromCenter / PxPerDegree).ToString("0.00", inv) + " градуса)")
                    + ", дошёл-за=" + (cursorArrivedSec < 0.0
                        ? "нет"
                        : cursorArrivedSec.ToString("0.00", inv) + " с")
                    + ", кнопка=" + locBounds.Left.ToString("0", inv) + "x" + locBounds.Top.ToString("0", inv)
                        + " " + locBounds.Width.ToString("0", inv) + "x" + locBounds.Height.ToString("0", inv)
                    + ", курсор=" + gestures.CursorVisible);

                DriveGestures(aimPointing, 60); // две секунды курсора на цели
                Assert(gestureActivations.Count == 0 && preGame.CurrentScreen == PreGameScreen.Styles,
                    "курсор держится на кнопке 2 секунды: кнопка не нажата",
                    "нажатий=" + gestureActivations.Count.ToString(inv) + ", screen=" + preGame.CurrentScreen);
                DriveGestures(WithHeadShift(aimPointing, 0.0, -0.10), 3); // поза кивка три кадра подряд
                Assert(gestureActivations.Count == 1 && ReferenceEquals(gestureActivations[0], locButton)
                        && preGame.CurrentScreen == PreGameScreen.Records && preGame.CurrentGenre == "LO",
                    "один кивок при выбранном ореоле нажимает цель один раз: открыт выбранный стиль",
                    "нажатий=" + gestureActivations.Count.ToString(inv) + ", screen=" + preGame.CurrentScreen
                    + ", genre=" + preGame.CurrentGenre);

                // второй кивок на той же цели через секунду: «‹ Стили» возвращает, кнопка пересоздана
                var backStylesButton = FindButtonByText(preGame.GestureRoot!, "‹ Стили");
                Assert(backStylesButton != null, "«‹ Стили» шапки найдена для возврата", "screen=" + preGame.CurrentScreen);
                backStylesButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Styles, "«‹ Стили» вернула на экран стиля",
                    "screen=" + preGame.CurrentScreen);
                preGame.TurnStylesPage(1); // «Локинг» на второй странице (редакция 3)
                shell.UpdateLayout();
                var sameStyleButton = FindButtonByText(preGame.GestureRoot!, "Локинг");
                Assert(sameStyleButton != null, "нажатая цель найдена на стиле после пересборки", "кнопка=Локинг");
                DriveGestures(aimPointing, 30); // секунда на той же цели: пауза трекера прошла, курсор не выходил из ореола
                DriveGestures(WithHeadShift(aimPointing, 0.0, -0.10), 3);
                Assert(gestureActivations.Count == 2 && ReferenceEquals(gestureActivations[1], sameStyleButton)
                        && preGame.CurrentScreen == PreGameScreen.Records,
                    "второй кивок на той же цели через секунду нажимает её снова",
                    "нажатий=" + gestureActivations.Count.ToString(inv) + ", screen=" + preGame.CurrentScreen);

                // листание стилей кивком по кнопкам «‹»/«›» заменено листанием у края (S149,
                // редакция 3): шаги — в блоке 1new выше. Сброс на первую страницу для остальных шагов.
                preGame.Show(PreGameScreen.Styles);
                shell.UpdateLayout();

                // 1g-вне-ореолов: точка вне всех зон: выбранного элемента нет, кивок ничего не нажимает (S75)
                var targetsAfterPaging = CollectGestureTargets(preGame.GestureRoot!);
                var builtZones = ScreenZones.Build(targetsAfterPaging, shell.ActualWidth, shell.ActualHeight); // полоса — BuildStrip (T110y1)
                var freeX = -1.0;
                var freeY = -1.0;
                for (var gy = 20.0; gy < shell.ActualHeight && freeX < 0.0; gy += 40.0)
                {
                    for (var gx = 20.0; gx < shell.ActualWidth && freeX < 0.0; gx += 40.0)
                    {
                        if (GestureTargetsMath.Pick(builtZones, gx, gy) < 0)
                        {
                            freeX = gx;
                            freeY = gy;
                        }
                    }
                }

                Assert(freeX >= 0.0, "вне ореолов есть точка для проверки кивка без выбора",
                    "окно=" + shell.ActualWidth.ToString("0", inv) + "x" + shell.ActualHeight.ToString("0", inv));
                var freePointing = GesturePointAt(freeX, freeY);
                DriveGestures(freePointing, 10);
                Assert(gestures.CursorVisible && !gestures.HasTarget,
                    "курсор вне ореолов: выбранного элемента нет", "hasTarget=" + gestures.HasTarget);
                var activationsBeforeFreeNod = gestureActivations.Count;
                DriveGestures(WithHeadShift(freePointing, 0.0, -0.10), 1);
                Assert(gestureActivations.Count == activationsBeforeFreeNod
                        && preGame.CurrentScreen == PreGameScreen.Styles,
                    "кивок без выбранного элемента ничего не нажимает",
                    "нажатий=" + gestureActivations.Count.ToString(inv)
                    + ", было=" + activationsBeforeFreeNod.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);

                preGame.SetGenre("LO"); // записи «Локинг» для шагов голоса и карточки (S143)
                shell.UpdateLayout();
                DriveGestures(GestureDemo.Stance(), 20);
                Assert(!gestures.CursorVisible && !gestures.HasTarget, "опущенная рука прячет курсор",
                    "cursor=" + gestures.CursorVisible + ", target=" + gestures.HasTarget);

                // 1g-обучение: шаги подряд жестами демо-человека (trial-gesture-menu S80, S82,
                // редакция 3, S137-S138; S157, T157 — план по включателям): Point, Nod, SideArm,
                // Foot, Hold, Shake, Stop; на каждом шаге учебный курсор (на Point и шагах «да»)
                // и текст своего шага; после обучения профиль помнит, что оно пройдено, отметка
                // записана, открыто главное меню. S157, T157: перед обучением включены все способы
                // (умолчание настройки), после — возвращены; шаги «да» проходят нажатием учебной
                // кнопки своим способом (вторая рука и нога — источники GestureDemo, как в
                // GestureSideArmFootInputTests; удержание — тактами по 1/30 с по времени из настройки)
                ApplyTuning(TuningSettings.Default);
                Assert(profiles.Current != null && profiles.Current.TutorialDoneUtc == null, "до обучения оно не пройдено",
                    "profile=" + (profiles.Current != null ? profiles.Current.Name : "нет"));
                OpenTutorial();
                Assert(preGame.CurrentScreen == PreGameScreen.Tutorial && preGame.CurrentTutorialStep == TutorialStep.Point,
                    "обучение открыто с шага наведения", "screen=" + preGame.CurrentScreen + ", step=" + preGame.CurrentTutorialStep);
                AssertScreenFits("обучение");
                Assert(gestures.Methods.Nod && gestures.Methods.Shake
                        && gestures.Methods.SideArm && gestures.Methods.Foot && gestures.Methods.CursorHold,
                    "шаг наведения: маска способов — из настроек (не сужена)",
                    "nod=" + gestures.Methods.Nod + ", shake=" + gestures.Methods.Shake
                    + ", sideArm=" + gestures.Methods.SideArm + ", foot=" + gestures.Methods.Foot
                    + ", hold=" + gestures.Methods.CursorHold);
                Assert(preGame.HeaderText == "Обучение", "шапка обучения называет экран", "header=" + preGame.HeaderText);
                Assert(preGame.TutorialCursorVisibility == Visibility.Visible
                        && preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Point),
                    "шаг наведения: учебный курсор показан и текст своего шага",
                    "курсор=" + preGame.TutorialCursorVisibility + ", заголовок=" + preGame.TutorialTitleText);
                for (var i = 0; i < HoldTicks(0.5); i++)
                {
                    DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 1); // рука поднята: курсор показан дольше удержания из настроек (плюс полсекунды на появление курсора)
                    StepTutorial(1.0 / 30.0);
                }

                Assert(preGame.CurrentTutorialStep == TutorialStep.Nod, "наведение засчитано: открыт шаг кивка",
                    "step=" + preGame.CurrentTutorialStep);
                Assert(preGame.TutorialCursorVisibility == Visibility.Visible
                        && preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Nod),
                    "шаг кивка: учебный курсор показан и текст своего шага",
                    "курсор=" + preGame.TutorialCursorVisibility + ", заголовок=" + preGame.TutorialTitleText);
                shell.UpdateLayout();
                // учебная кнопка — цель полосы (раскладка «Обучение», T109ze; рамка T110y3a):
                // найдена в корне жестов и стоит в полосе (0,774-0,938 высоты площади, «Считалка»)
                var practiceRowButton = FindButtonByText(preGame.GestureRoot!, "Нажмите жестом");
                Assert(practiceRowButton != null && ReferenceEquals(practiceRowButton, preGame.TutorialPracticeButton),
                    "учебная кнопка «Нажмите жестом» найдена в корне жестов",
                    "кнопка=" + (practiceRowButton != null ? "есть" : "нет"));
                var practiceRowBounds = practiceRowButton!.TransformToAncestor(shell)
                    .TransformBounds(new Rect(practiceRowButton.RenderSize));
                var practiceRowCenterY = (practiceRowBounds.Top + practiceRowBounds.Bottom) / 2.0;
                Assert(practiceRowCenterY >= 0.774 * shell.ActualHeight && practiceRowCenterY <= 0.938 * shell.ActualHeight,
                    "учебная кнопка «Нажмите жестом» стоит в полосе",
                    "центр=" + practiceRowCenterY.ToString("0", inv)
                    + ", полоса=" + (0.774 * shell.ActualHeight).ToString("0", inv) + "-"
                    + (0.938 * shell.ActualHeight).ToString("0", inv));
                var practiceAim = GestureAimAt(preGame.TutorialPracticeButton);
                var practicePointing = GesturePointAt(practiceAim.X, practiceAim.Y);
                DriveGestures(practicePointing, 12); // после смены шага курсор появляется заново на учебной кнопке
                Say("шаг=обучение-кивок курсор=" + gestures.CursorVisible + ", цель=" + gestures.HasTarget
                    + ", кнопка=" + (ReferenceEquals(gestures.ActiveElement, preGame.TutorialPracticeButton) ? "учебная" : "другая"));

                // S157, T157: на шаге кивка работает только кивок — удержание курсора, включённое
                // в настройках, кнопку не нажимает (маска шага сужена), шаг кивка остаётся
                DriveGestures(practicePointing, HoldTicks(0.5));
                Assert(preGame.CurrentTutorialStep == TutorialStep.Nod,
                    "на шаге кивка удержание кнопку не нажимает: шаг кива остаётся",
                    "step=" + preGame.CurrentTutorialStep);
                Assert(!gestures.Methods.Shake && gestures.Methods.Nod
                        && !gestures.Methods.SideArm && !gestures.Methods.Foot && !gestures.Methods.CursorHold,
                    "на шаге кивка маска сужена до показываемого способа",
                    "nod=" + gestures.Methods.Nod + ", shake=" + gestures.Methods.Shake
                    + ", sideArm=" + gestures.Methods.SideArm + ", foot=" + gestures.Methods.Foot
                    + ", hold=" + gestures.Methods.CursorHold);
                // правка первого контура T157b: подсказка экрана обучения — по маске шага,
                // слова про покачивание на шаге кива нет
                Assert(preGame.StatusLineText == GestureHints.GestureHint(false, nod: true, shake: false),
                    "шаг кивка: подсказка экрана собрана по маске шага",
                    "подсказка=" + preGame.StatusLineText);

                DriveGestures(WithHeadShift(practicePointing, 0.0, -0.10), 1); // кивок одним тиком: голова сразу возвращена
                Assert(preGame.CurrentTutorialStep == TutorialStep.SideArm, "кивок на учебной кнопке засчитан: открыт шаг второй руки",
                    "step=" + preGame.CurrentTutorialStep);
                Assert(preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.SideArm),
                    "шаг второй руки: текст своего шага", "заголовок=" + preGame.TutorialTitleText);
                // правка первого контура T157b: на шаге второй руки подсказка — только про руку
                // (второй способ в сборщике подсказок не называется, слова про голову из маски шага пропали)
                Assert(preGame.StatusLineText == GestureHints.GestureHintArmOnly,
                    "шаг второй руки: подсказка экрана собрана по маске шага",
                    "подсказка=" + preGame.StatusLineText);

                // шаг второй руки (S157, T157): учебная кнопка и курсор на шаге «да», нажатие
                // второй рукой — источник GestureDemo (как в GestureSideArmFootInputTests):
                // рука в стороне 90 градусов, подтверждение на ~18-м кадре
                shell.UpdateLayout();
                var sideArmAim = GestureAimAt(preGame.TutorialPracticeButton);
                var sideArmPointing = GesturePointAt(sideArmAim.X, sideArmAim.Y);
                DriveGestures(sideArmPointing, 12);
                Assert(preGame.TutorialCursorVisibility == Visibility.Visible
                        && ReferenceEquals(gestures.ActiveElement, preGame.TutorialPracticeButton),
                    "шаг второй руки: курсор на учебной кнопке",
                    "курсор=" + preGame.TutorialCursorVisibility + ", кнопка="
                    + (ReferenceEquals(gestures.ActiveElement, preGame.TutorialPracticeButton) ? "учебная" : "другая"));
                DriveGestures(GestureDemo.WithSideArm(sideArmPointing, 90.0), 20);
                Assert(preGame.CurrentTutorialStep == TutorialStep.Foot, "вторая рука на учебной кнопке засчитана: открыт шаг ноги",
                    "step=" + preGame.CurrentTutorialStep);
                Assert(preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Foot),
                    "шаг ноги: текст своего шага", "заголовок=" + preGame.TutorialTitleText);

                // шаг ноги (S157, T157): правая нога вперёд, подтверждение через ~1,2 с
                // удержания выдвижения (36-й кадр, как в GestureSideArmFootInputTests)
                shell.UpdateLayout();
                var footAim = GestureAimAt(preGame.TutorialPracticeButton);
                var footPointing = GesturePointAt(footAim.X, footAim.Y);
                DriveGestures(footPointing, 12);
                DriveGestures(GestureDemo.WithFootOut(footPointing, FootSide.Right, 0.30), 45);
                Assert(preGame.CurrentTutorialStep == TutorialStep.Hold, "нога на учебной кнопке засчитана: открыт шаг удержания",
                    "step=" + preGame.CurrentTutorialStep);
                Assert(preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Hold),
                    "шаг удержания: текст своего шага", "заголовок=" + preGame.TutorialTitleText);

                // шаг удержания (S157, T157): кивок кнопку не нажимает (маска шага сужена),
                // удержание курсора из настройки нажимает — шаг засчитан
                shell.UpdateLayout();
                var holdAim = GestureAimAt(preGame.TutorialPracticeButton);
                var holdPointing = GesturePointAt(holdAim.X, holdAim.Y);
                DriveGestures(holdPointing, 12);
                DriveGestures(WithHeadShift(holdPointing, 0.0, -0.10), 3);
                Assert(preGame.CurrentTutorialStep == TutorialStep.Hold,
                    "на шаге удержания кивок кнопку не нажимает: шаг остаётся",
                    "step=" + preGame.CurrentTutorialStep);
                DriveGestures(holdPointing, HoldTicks(1.5));
                Assert(preGame.CurrentTutorialStep == TutorialStep.Shake, "удержание на учебной кнопке засчитано: открыт шаг покачивания",
                    "step=" + preGame.CurrentTutorialStep);
                Assert(preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Shake),
                    "шаг покачивания: текст своего шага", "заголовок=" + preGame.TutorialTitleText);
                DriveGestures(GestureDemo.Stance(), 3);
                DriveGestures(GestureDemo.Shake(0.10), 5);
                DriveGestures(GestureDemo.Shake(-0.10), 15);
                Assert(preGame.CurrentTutorialStep == TutorialStep.Stop, "покачивание засчитано: открыт шаг остановки танца",
                    "step=" + preGame.CurrentTutorialStep);
                Assert(preGame.TutorialCursorVisibility == Visibility.Collapsed
                        && preGame.TutorialTitleText == GestureLeader.Title(TutorialStep.Stop)
                        && preGame.TutorialHoldText == "Держите " + TuningSettings.HoldWords(tuning.HoldSec)
                        && preGame.TutorialHoldVisibility == Visibility.Visible,
                    "шаг остановки: наставник в позе, счёт времени из настройки, курсора нет",
                    "курсор=" + preGame.TutorialCursorVisibility + ", заголовок=" + preGame.TutorialTitleText
                    + ", счёт=" + preGame.TutorialHoldText + ", виден=" + preGame.TutorialHoldVisibility);
                AssertScreenFits("обучение-остановка");

                // четвёртый шаг (S137, T109ze): в трекер обучения подаётся StopPoseDemo.Pose();
                // HoldSec — время удержания из настроек (T110ae4): шаг засчитан, обучение пройдено
                tutorialDemoFrame = StopPoseDemo.Pose();
                for (var i = 0; i < (int)((tuning.HoldSec + 1.5) * 30) && preGame.CurrentScreen == PreGameScreen.Tutorial; i++)
                {
                    StepTutorial(1.0 / 30.0); // удержание из настроек с запасом 1,5 с, тик 1/30 с
                }

                tutorialDemoFrame = null;
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "поза остановки держится время удержания из настроек: обучение пройдено, открыто главное меню",
                    "screen=" + preGame.CurrentScreen);
                Assert(profiles.Current != null && profiles.Current.TutorialDoneUtc != null, "после обучения профиль помнит, что оно пройдено",
                    "profile=" + (profiles.Current != null ? profiles.Current.Name : "нет"));
                Say("шаг=обучение-остановка экран=" + preGame.CurrentScreen);

                var savedProfiles = ProfileStore.Load(profilesPath);
                Assert(savedProfiles.Current != null && savedProfiles.Current.TutorialDoneUtc != null,
                    "отметка обучения записана в хранилище", "path=" + profilesPath);

                // S157, T157: после обучения маска способов возвращена к настройкам
                Assert(gestures.Methods.Nod == tuning.Nod && gestures.Methods.Shake == tuning.Shake
                        && gestures.Methods.SideArm == tuning.SideArm && gestures.Methods.Foot == tuning.Foot
                        && gestures.Methods.CursorHold == tuning.CursorHold,
                    "после обучения маска способов равна настройкам",
                    "nod=" + gestures.Methods.Nod + "/" + tuning.Nod + ", shake=" + gestures.Methods.Shake + "/" + tuning.Shake
                    + ", sideArm=" + gestures.Methods.SideArm + "/" + tuning.SideArm
                    + ", foot=" + gestures.Methods.Foot + "/" + tuning.Foot
                    + ", hold=" + gestures.Methods.CursorHold + "/" + tuning.CursorHold);
                // правка первого контура T157b: вид получил маску настроек обратно — подсказка
                // главного меню снова собрана по включателям (кивок и покачивание включены)
                Assert(preGame.StatusLineText == GestureHints.GestureHintMenu,
                    "после обучения подсказка экранов собрана по включателям из настроек",
                    "подсказка=" + preGame.StatusLineText);
                ApplyTuning(TuningSettings.Default); // включатели способов возвращены: шаги ниже идут с умолчанием (S156)

                // «Пропустить» отмечает обучение; выход иначе обучение не отмечает (S80)
                SelectProfile(profiles.Profiles.First(p => p.Name == "Аня").Id);
                OpenTutorial();
                var skipButton = FindButtonByText(preGame.GestureRoot!, "Пропустить");
                Assert(skipButton != null, "кнопка «Пропустить» найдена", "screen=" + preGame.CurrentScreen);
                skipButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && profiles.Current != null
                    && profiles.Current.Name == "Аня" && profiles.Current.TutorialDoneUtc != null,
                    "«Пропустить» отмечает обучение и открывает главное меню",
                    "screen=" + preGame.CurrentScreen + ", profile=" + (profiles.Current != null ? profiles.Current.Name : "нет"));

                SelectProfile(profiles.Profiles.First(p => p.Name == "Гость").Id);
                OpenTutorial();
                BackToLibrary(); // уход из обучения без «Пропустить»
                StepTutorial(1.0 / 30.0);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu && profiles.Current != null
                    && profiles.Current.Name == "Гость" && profiles.Current.TutorialDoneUtc == null,
                    "выход из обучения иначе обучение не отмечает",
                    "screen=" + preGame.CurrentScreen + ", profile=" + (profiles.Current != null ? profiles.Current.Name : "нет"));

                // S157, T157: обрыв обучения («назад») возвращает маску способов к настройкам
                Assert(gestures.Methods.Nod == tuning.Nod && gestures.Methods.Shake == tuning.Shake
                        && gestures.Methods.SideArm == tuning.SideArm && gestures.Methods.Foot == tuning.Foot
                        && gestures.Methods.CursorHold == tuning.CursorHold,
                    "выход из обучения возвращает маску способов к настройкам",
                    "nod=" + gestures.Methods.Nod + "/" + tuning.Nod + ", shake=" + gestures.Methods.Shake + "/" + tuning.Shake
                    + ", sideArm=" + gestures.Methods.SideArm + "/" + tuning.SideArm
                    + ", foot=" + gestures.Methods.Foot + "/" + tuning.Foot
                    + ", hold=" + gestures.Methods.CursorHold + "/" + tuning.CursorHold);

                // 1g-голос: основная фраза «связка пять» из звуковой фикстуры, без микрофона, открывает карточку
                // записи выбранного стиля со связкой 5 (trial-labels T87, T82); имя файла — из manifest.json.
                // Голос слушает на «Записях», поэтому перед фикстурой открываются записи «Локинг».
                // Нет модели, фикстуры или записи в манифесте: шаг пропущен
                preGame.SetGenre("LO");
                var voiceFixture = VoiceFixturePath("связка пять");
                if (voice.ModelPresent && voiceFixture != null && File.Exists(voiceFixture))
                {
                    var pcm = ReadWavPcm16(voiceFixture);
                    voice.FeedFixture(pcm, pcm.Length); // команда придёт в поток окна через очередь диспетчера
                    var heard = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(3));
                    Assert(heard && cardSeq == opts.Seq,
                        "фраза «связка пять» открывает карточку записи связки 5",
                        "screen=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq + ", genre=" + preGame.CurrentGenre);
                }
                else
                {
                    Say("шаг=голос пропущен: нет модели или фикстуры (" + (voiceFixture ?? "нет в манифесте") + ")");
                }

                // 1g-скорость: голос меняет скорость на карточке записи (S92, T93): «быстрее» 1.5 с
                // подсвеченной кнопкой 1.5×, «медленнее» 1.0, ещё «медленнее» 0.5, «обычная скорость» 1.0.
                // Нет модели или фикстур: шаг пропущен; карточку открывает сценарий (S145, T109lc)
                if (preGame.CurrentScreen != PreGameScreen.Record)
                {
                    OpenRecord(opts.Seq);
                    shell.UpdateLayout();
                }

                var fasterFixture = VoiceFixturePath("быстрее");
                var slowerFixture = VoiceFixturePath("медленнее");
                var normalFixture = VoiceFixturePath("обычная скорость");
                if (voice.ModelPresent && preGame.CurrentScreen == PreGameScreen.Record
                    && fasterFixture != null && File.Exists(fasterFixture)
                    && slowerFixture != null && File.Exists(slowerFixture)
                    && normalFixture != null && File.Exists(normalFixture))
                {
                    var faster = ReadWavPcm16(fasterFixture);
                    voice.FeedFixture(faster, faster.Length);
                    var spedUp = await WaitFor(() => Math.Abs(speedFactor - 1.5) <= 0.01, TimeSpan.FromSeconds(3));
                    shell.UpdateLayout();
                    var upButton = FindButtonByText(preGame.GestureRoot!, "1,5×");
                    Assert(spedUp && upButton != null
                            && upButton.Background is SolidColorBrush upBg && upBg.Color == GameStyle.AccentColor,
                        "«быстрее» даёт скорость 1.5 и подсвечивает 1.5×",
                        "speedFactor=" + speedFactor.ToString("0.0", inv)
                        + ", кнопка=" + (upButton == null
                            ? "нет"
                            : upButton.Background is SolidColorBrush b ? b.Color.ToString() : "не акцент"));

                    var slower = ReadWavPcm16(slowerFixture);
                    voice.FeedFixture(slower, slower.Length);
                    var slowedToNormal = await WaitFor(() => Math.Abs(speedFactor - 1.0) <= 0.01, TimeSpan.FromSeconds(3));
                    Assert(slowedToNormal, "«медленнее» даёт 1.0", "speedFactor=" + speedFactor.ToString("0.0", inv));

                    voice.FeedFixture(slower, slower.Length);
                    var slowedToHalf = await WaitFor(() => Math.Abs(speedFactor - 0.5) <= 0.01, TimeSpan.FromSeconds(3));
                    Assert(slowedToHalf, "ещё «медленнее» даёт 0.5", "speedFactor=" + speedFactor.ToString("0.0", inv));

                    var normal = ReadWavPcm16(normalFixture);
                    voice.FeedFixture(normal, normal.Length);
                    var backToNormal = await WaitFor(() => Math.Abs(speedFactor - 1.0) <= 0.01, TimeSpan.FromSeconds(3));
                    Assert(backToNormal, "«обычная скорость» возвращает 1.0", "speedFactor=" + speedFactor.ToString("0.0", inv));
                }
                else
                {
                    Say("шаг=скорость-голосом пропущен: нет модели, фикстур или карточки записи");
                }

                // 1g-ракурс: карточка записи и экран «Ракурс» (S145, S146, T109lc; соответствие
                // голоса T108e): строка состояния показывает положение, «Ракурс ›» открывает экран
                // положений (девять кнопок или меньше, только положения с файлом, выбранное
                // подсвечено), выбор закрывает экран и запоминает ракурс, «нет» головой ведёт на
                // карточку, голос «ракурс сзади» ставит положение 5 (спина), «ракурс спереди» —
                // 1 (лицо), «Старт» открывает файл камеры 1, повторная карточка помнит выбор.
                // Карточки нет (не открылась от «связка пять») — шаг пропущен; нет фикстур
                // «ракурс сзади»/«ракурс спереди» — пропущены голос и «Старт» после него, ракурс
                // остаётся на выбранном с экрана положении
                if (preGame.CurrentScreen == PreGameScreen.Record)
                {
                    string CardStatus() => preGame.RecordStatusText;
                    static string PositionButtonLabel(int position, CultureInfo labelInv) => position switch
                    {
                        1 => "1 Спереди",
                        3 => "3 Справа",
                        5 => "5 Сзади",
                        7 => "7 Слева",
                        _ => position.ToString("0", labelInv),
                    };

                    shell.UpdateLayout();
                    Say("шаг=ракурс статус=" + CardStatus());
                    Assert(CardStatus().Contains("Ракурс 1"),
                        "строка состояния карточки показывает умолчание 1 «актёр лицом в камеру»",
                        "текст=" + CardStatus());

                    // ряды карточки (S145): ступени скорости в ряду 1, «Старт» всегда в последней колонке
                    var speedStepButton = FindButtonByText(preGame.GestureRoot!, "1×");
                    Assert(speedStepButton != null && speedStepButton.Background is SolidColorBrush speedBrush
                            && speedBrush.Color == GameStyle.AccentColor,
                        "ступень «1×» ряда скорости подсвечена",
                        "кнопка=" + (speedStepButton == null ? "нет"
                            : speedStepButton.Background is SolidColorBrush b ? b.Color.ToString() : "не акцент"));

                    var cameraOpen = FindButtonByText(preGame.GestureRoot!, "Ракурс ›");
                    Assert(cameraOpen != null, "кнопка «Ракурс ›» найдена на карточке",
                        "screen=" + preGame.CurrentScreen);
                    cameraOpen!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.Camera && preGame.HeaderText == "Ракурс",
                        "«Ракурс ›» открывает экран положений",
                        "screen=" + preGame.CurrentScreen + ", header=" + preGame.HeaderText);
                    AssertScreenFits("экран ракурса");
                    Assert(preGame.CameraButtonCount <= 9
                            && preGame.CameraButtonCount == preGame.CameraPositions.Count,
                        "на «Ракурсе» показаны только положения с файлом, девять или меньше",
                        "кнопок=" + preGame.CameraButtonCount.ToString(inv)
                        + ", положений=" + preGame.CameraPositions.Count.ToString(inv));
                    var selectedCameraButton = FindButtonByText(preGame.GestureRoot!, "1 Спереди");
                    Assert(selectedCameraButton != null && selectedCameraButton.Background is SolidColorBrush selectedBrush
                            && selectedBrush.Color == GameStyle.AccentColor,
                        "на «Ракурсе» выбранное положение подсвечено",
                        "кнопка=" + (selectedCameraButton == null ? "нет"
                            : selectedCameraButton.Background is SolidColorBrush sb ? sb.Color.ToString() : "не акцент"));

                    // выбор закрывает экран и запоминает ракурс (S146): первое положение кроме
                    // выбранного (с файлом); его нет — возврат по покачиванию
                    var otherPosition = preGame.CameraPositions.FirstOrDefault(p => p != 1);
                    var otherButton = otherPosition > 0
                        ? FindButtonByText(preGame.GestureRoot!, PositionButtonLabel(otherPosition, inv))
                        : null;
                    if (otherButton != null)
                    {
                        otherButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        shell.UpdateLayout();
                        Assert(preGame.CurrentScreen == PreGameScreen.Record
                                && viewCamera == "c" + otherPosition.ToString("00", inv)
                                && CardStatus().Contains("Ракурс " + otherPosition.ToString("0", inv)),
                            "выбор положения закрывает экран «Ракурс» и запоминает ракурс",
                            "screen=" + preGame.CurrentScreen + ", camera=" + viewCamera
                            + ", статус=" + CardStatus());

                        // «нет» головой с «Ракурса» ведёт на карточку записи (S146)
                        cameraOpen = FindButtonByText(preGame.GestureRoot!, "Ракурс ›");
                        cameraOpen!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        Assert(preGame.CurrentScreen == PreGameScreen.Camera, "«Ракурс ›» снова открыла экран положений",
                            "screen=" + preGame.CurrentScreen);
                        OnGestureShake();
                        Assert(preGame.CurrentScreen == PreGameScreen.Record,
                            "покачивание с «Ракурса» ведёт на карточку записи", "screen=" + preGame.CurrentScreen);
                    }
                    else
                    {
                        Say("шаг=ракурс-выбор пропущен: доступно только одно положение");
                        OnGestureShake();
                        Assert(preGame.CurrentScreen == PreGameScreen.Record,
                            "покачивание с «Ракурса» ведёт на карточку записи", "screen=" + preGame.CurrentScreen);
                    }

                    var viewBackFixture = VoiceFixturePath("ракурс сзади");
                    var viewFrontFixture = VoiceFixturePath("ракурс спереди");
                    if (voice.ModelPresent && viewBackFixture != null && File.Exists(viewBackFixture)
                        && viewFrontFixture != null && File.Exists(viewFrontFixture))
                    {
                        var viewBack = ReadWavPcm16(viewBackFixture);
                        voice.FeedFixture(viewBack, viewBack.Length);
                        var voicedBack = await WaitFor(() => CardStatus().Contains("Ракурс 5"), TimeSpan.FromSeconds(3));
                        Assert(voicedBack, "«ракурс сзади» голосом ставит положение 5 (спина)", "текст=" + CardStatus());

                        var viewFront = ReadWavPcm16(viewFrontFixture);
                        voice.FeedFixture(viewFront, viewFront.Length);
                        var voicedFront = await WaitFor(() => CardStatus().Contains("Ракурс 1"), TimeSpan.FromSeconds(3));
                        Assert(voicedFront, "«ракурс спереди» голосом ставит положение 1 (лицо)", "текст=" + CardStatus());

                        var viewStart = FindButtonByText(preGame.GestureRoot!, "Старт");
                        Assert(viewStart != null, "кнопка «Старт» найдена для проверки ракурса",
                            "screen=" + preGame.CurrentScreen);
                        viewStart!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        HandlePreviewOffer("старт-ракурс"); // первый «Старт» запуска открывает предложение показа (S106, T109o2)
                        var viewOpened = await WaitFor(() => mediaOk && videoOk, TimeSpan.FromSeconds(6));
                        Assert(viewOpened && stage == Stage.Play, "«Старт» с карточки открывает игру после выбора ракурса",
                            "opened=" + viewOpened + ", stage=" + stage);
                        Say("шаг=старт-ракурс camera=" + currentCamera
                            + " файл=" + Path.GetFileName(currentVideoFile ?? string.Empty)
                            + " подпись=" + ((TextBlock)game.CameraTextElement).Text);
                        Assert(currentCamera == "c01", "открыта камера положения 1", "camera=" + (currentCamera ?? "нет"));
                        Assert(((TextBlock)game.CameraTextElement).Text == "Ракурс 1",
                            "подпись ракурса на игровом экране — положение 1",
                            "текст=" + ((TextBlock)game.CameraTextElement).Text);
                        Assert(currentVideoFile != null && currentVideoFile.Contains("c01"),
                            "открыт файл видео камеры 1", "файл=" + Path.GetFileName(currentVideoFile ?? "нет"));

                        BackToLibrary();
                        OpenRecord(opts.Seq);
                        Assert(preGame.CurrentScreen == PreGameScreen.Record && CardStatus().Contains("Ракурс 1"),
                            "повторная карточка записи помнит выбранное положение",
                            "screen=" + preGame.CurrentScreen + ", текст=" + CardStatus());

                        // «ракурс спереди» вернул ракурс к умолчанию 1 «актёр лицом в камеру» (T109b):
                        // дальнейшие шаги грузят файл камеры 1, как до выбора ракурса
                        Assert(CardStatus().Contains("Ракурс 1"), "ракурс на положении по умолчанию после выбора голосом",
                            "текст=" + CardStatus());
                    }
                    else
                    {
                        Say("шаг=ракурс-голосом пропущен: нет модели или фикстуры");
                    }
                }
                else
                {
                    Say("шаг=ракурс пропущен: нет карточки записи");
                }

                // 2: карточка записи запоминает seq
                var sessionBefore = session;
                OpenRecord(opts.Seq);
                Say("шаг=карточка cardSeq=" + cardSeq);
                Assert(cardSeq == opts.Seq, "карточка запомнила запись", "cardSeq=" + cardSeq + ", seq=" + opts.Seq);

                // 2b: покачивание головой на карточке записи: к записям стиля (S145, trial-gesture-menu S76)
                DriveGestures(GestureDemo.Stance(), 3);
                DriveGestures(GestureDemo.Shake(0.10), 5);
                DriveGestures(GestureDemo.Shake(-0.10), 15);
                Assert(preGame.CurrentScreen == PreGameScreen.Records,
                    "покачивание на карточке записи возвращает к записям стиля", "screen=" + preGame.CurrentScreen);

                OpenRecord(opts.Seq);
                Assert(preGame.CurrentScreen == PreGameScreen.Record && cardSeq == opts.Seq, "карточка записи открыта снова",
                    "screen=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq);

                // 3: кивок на «Старт» при выбранном ореоле нажимает кнопку: грузится запись и открывается
                // игровой экран (S75, редакция 2); без кивка наведение кнопку не нажимает
                shell.UpdateLayout();
                var startButton = FindButtonByText(preGame.GestureRoot!, "Старт");
                Assert(startButton != null, "кнопка «Старт» найдена для жеста", "screen=" + preGame.CurrentScreen);
                var startAimPoint = ZoneAim(CollectGestureTargets(preGame.GestureRoot!), startButton!, "жесты-карточка");
                var startPointing = GesturePointAt(startAimPoint.X, startAimPoint.Y);
                DriveGestures(startPointing, 10);
                gestureActivations.Clear();
                Assert(ReferenceEquals(gestures.ActiveElement, startButton) && gestures.HasTarget
                        && gestureActivations.Count == 0,
                    "наведение на «Старт» выбирает кнопку и не нажимает её",
                    "hasTarget=" + gestures.HasTarget + ", нажатий=" + gestureActivations.Count.ToString(inv));

                // 3b (T110ai1, S13, только с --journal): демо-поза наведения на «Старт» с углами
                // головы лежит в gestureDemoPose не меньше 1,3 с по системным часам, пока идут
                // тики окна; по журналу, прочитанному в этот момент, — такт sensor с курсором,
                // «цель Старт» и углами лица, строка state hover со значением «Старт» (строка
                // hover появляется на первом же тике после наведения: DriveGestures тики не порождает)
                if (opts.Journal)
                {
                    var hoverHoldUtc = DateTime.UtcNow;
                    gestureDemoPose = startPointing.WithHeadAngles(3.0, 4.0);
                    var held13 = await WaitFor(
                        () => (DateTime.UtcNow - hoverHoldUtc).TotalSeconds >= 1.3, TimeSpan.FromSeconds(10));
                    gestureDemoPose = null; // после ожидания поза снята: тики окна жесты дальше не ведут

                    // Пока у позы есть углы головы, трекер каждый кадр сбрасывает путь по положению
                    // головы (GestureTracker, ветка hasAngles: ResetPointState) — следующий кивок
                    // шага 3 идёт сдвигом головы в позе без углов, и первый кадр без углов ставил
                    // бы базу уже на опущенную голову: отклонения нет, кивка нет. Десять кадров
                    // позы наведения без углов возвращают базу пути на обычную высоту головы,
                    // как до шага 3b.
                    DriveGestures(startPointing, 10);
                    var startLabel = ElementLabels.Label(startButton!);
                    var sensorHover = false;
                    var hoverToStart = false;
                    foreach (var raw in ReadJournalLines(journal == null ? string.Empty : journal.Path))
                    {
                        var parsed = JournalLine.Parse(raw);
                        sensorHover |= parsed.Kind == "sensor" && parsed.Details.Contains("курсор")
                            && parsed.Details.Contains("цель " + startLabel)
                            && parsed.Details.Contains("голова: углы лица");
                        hoverToStart |= parsed.Kind == "state" && parsed.What == "hover" && parsed.To == startLabel;
                    }

                    Assert(held13, "наведение с углами головы продержалось 1,3 с по системным часам",
                        "held=" + held13.ToString(inv));
                    Assert(sensorHover, "в такте sensor есть курсор, «цель Старт» и «голова: углы лица»",
                        "sensor=" + sensorHover.ToString(inv));
                    Assert(hoverToStart, "есть строка state hover со значением «Старт»",
                        "hover=" + hoverToStart.ToString(inv));
                    Say("шаг=3b-журнал наведение=«" + startLabel + "» sensor=" + sensorHover.ToString(inv)
                        + " hover=" + hoverToStart.ToString(inv));
                }

                // 3c (T154a, S154): удержание курсора на «Старт» нажимает кнопку тем же путём,
                // что кивок — в журнале строка ввода hold и activate с суффиксом « [удержание]»
                // (S154, T110ah2b); повторного нажатия без ухода курсора нет (S154). Стойкой
                // перед удержанием сбрасываем недодержанное накопление шагов 3 и 3b
                DriveGestures(GestureDemo.Stance(), 3);
                var holdActivationsBefore = gestureActivations.Count;
                for (var ticks = 0; ticks < HoldTicks(0.5) && gestureActivations.Count == holdActivationsBefore; ticks += 10)
                {
                    DriveGestures(startPointing, 10); // наведение и держание; выход сразу после нажатия
                }

                Assert(gestureActivations.Count == holdActivationsBefore + 1
                        && ReferenceEquals(gestureActivations[gestureActivations.Count - 1], startButton),
                    "удержание курсора на «Старт» нажимает кнопку тем же путём, что кивок (S154)",
                    "нажатий=" + (gestureActivations.Count - holdActivationsBefore).ToString(inv)
                    + ", источник=" + gestures.LastConfirmSource);
                var holdRecheck = gestureActivations.Count;
                DriveGestures(startPointing, 25); // курсор не уходил: меньше нижней границы времени удержания
                Assert(gestureActivations.Count == holdRecheck,
                    "повторного нажатия удержанием без ухода курсора нет (S154)",
                    "нажатий=" + (gestureActivations.Count - holdRecheck).ToString(inv));
                if (opts.Journal)
                {
                    var holdStartLabel = ElementLabels.Label(startButton!);
                    var holdInput = false;
                    var holdActivate = false;
                    foreach (var raw in ReadJournalLines(journal == null ? string.Empty : journal.Path))
                    {
                        var parsed = JournalLine.Parse(raw);
                        holdInput |= parsed.Kind == "input" && parsed.What == "hold"
                            && parsed.Details.Contains("удержание курсора: " + holdStartLabel);
                        holdActivate |= parsed.Kind == "input" && parsed.What == "activate"
                            && parsed.Details.Contains("нажатие цели жестом: " + holdStartLabel)
                            && parsed.Details.EndsWith(" [удержание]", StringComparison.Ordinal);
                    }

                    Assert(holdInput, "в журнале строка ввода hold от удержания «Старта» (S154)", "hold=" + holdInput.ToString(inv));
                    Assert(holdActivate, "в журнале activate с суффиксом « [удержание]» (S154, T110ah2b)",
                        "activate=" + holdActivate.ToString(inv));
                    Say("шаг=3c-удержание наведение=«" + holdStartLabel + "» hold=" + holdInput.ToString(inv)
                        + " activate=" + holdActivate.ToString(inv));
                }

                // удержание «Старта» уже открыло предложение показа и ступень Play; прежний
                // кивок ниже и его проверки остаются как были: на ступени Play с отсчётом
                // жесты не читаются, кивок ничего не делает (S72)

                DriveGestures(WithHeadShift(startPointing, 0.0, -0.10), 3);
                previewOfferSeen |= HandlePreviewOffer("первый-старт"); // предложение показа у первого «Старта» запуска (S106, T109o2)
                Assert(previewOfferSeen, "первый «Старт» карточки открыл предложение показа",
                    "экран=" + preGame.CurrentScreen);
                Assert(stage == Stage.Play, "кивок на «Старт» открывает игровой экран",
                    "stage=" + stage + ", screen=" + preGame.CurrentScreen);
                var opened = await WaitFor(() => mediaOk && videoOk, TimeSpan.FromSeconds(6));
                Say("шаг=старт-из-карточки stage=" + stage + " mediaOk=" + mediaOk + " videoOk=" + videoOk
                    + " seq=" + opts.Seq + " track=" + Tr());
                Assert(opened, "видео открылось", "mediaOk=" + mediaOk + ", videoOk=" + videoOk);
                Assert(stage == Stage.Play, "ступень Play после «Старта»", "stage=" + stage);
                Assert(opts.Seq == cardSeq, "загружена запись карточки", "seq=" + opts.Seq + ", cardSeq=" + cardSeq);
                Assert(track != null, "эталон загружен", "track=" + Tr());
                Assert(playRoot.Visibility == Visibility.Visible, "игровой экран показан", "playRoot=" + playRoot.Visibility);
                Assert(preGame.Root.Visibility == Visibility.Collapsed, "экраны до трека скрыты", "Root=" + preGame.Root.Visibility);

                // 4: снимок игрового экрана с записью
                SavePng(RepoPath("data/preview/trial-regress-pregame.png"));

                // 4b: во время отсчёта попытки и трека жесты не читаются (S72)
                var playSteps = gestures.StepCount;
                DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 5);
                Assert(gestures.StepCount == playSteps, "во время отсчёта попытки и трека жесты не читаются",
                    "paused=" + paused + ", countdown=" + countdownRemaining + ", StepCount+" + (gestures.StepCount - playSteps).ToString(inv));

                // 5: на паузе удержание руки на «К трекам» ведёт назад к библиотеке (S72, S74-S75, T77), сенсор не перезапускается
                // отсчёт попытки закончился: на паузе жесты читаются (S72)
                await WaitFor(() => countdownRemaining <= 0, TimeSpan.FromSeconds(8));
                if (mediaOk && !paused)
                {
                    media.Pause();
                    Checks.StagePlay(PlaySteps.Paused);
                    UpdatePlayButton();
                }

                // 5b: на паузе команды скорости не действуют (S92): «быстрее» скорость не меняет,
                // остаётся 1.0; нет модели или фикстуры — шаг пропущен
                var pauseFaster = VoiceFixturePath("быстрее");
                if (voice.ModelPresent && pauseFaster != null && File.Exists(pauseFaster))
                {
                    var pcm = ReadWavPcm16(pauseFaster);
                    voice.FeedFixture(pcm, pcm.Length);
                    await Task.Delay(1500); // команда пришла бы через очередь диспетчера
                    Say("шаг=пауза-скорость speedFactor=" + speedFactor.ToString("0.0", inv));
                    Assert(Math.Abs(speedFactor - 1.0) <= 0.01, "на паузе «быстрее» скорость не меняет",
                        "speedFactor=" + speedFactor.ToString("0.0", inv));
                }
                else
                {
                    Say("шаг=пауза-скорость пропущен: нет модели или фикстуры");
                }

                // 5a: покачивание на паузе без открытого меню ракурса продолжает танец (S76, редакция 2)
                DriveGestures(GestureDemo.Stance(), 3);
                DriveGestures(GestureDemo.Shake(0.10), 5);
                DriveGestures(GestureDemo.Shake(-0.10), 15);
                Assert(!paused, "покачивание на паузе продолжает танец",
                    "paused=" + paused + ", countdown=" + countdownRemaining);
                if (mediaOk && !paused)
                {
                    media.Pause();
                    Checks.StagePlay(PlaySteps.Paused);
                    UpdatePlayButton();
                }

                // 5c: кивок на «К трекам» меню паузы при выбранном ореоле возвращает к экранам до
                // трека (S72, редакция 2; S103, S148 trial-layout-gesture.md): пауза клавишей
                // открывает меню паузы, его кнопки — цели жеста, полосы HUD целей не имеют
                shell.UpdateLayout();
                if (mediaOk && paused)
                {
                    TogglePlay(); // снять прямую паузу шага 5a: продолжение с места
                }

                await Task.Delay(200);
                SendKey(Key.Space); // пауза клавишей: меню паузы открыто (S103)
                await Task.Delay(300);
                Assert(paused && pauseMenuOpen, "меню паузы открыто для жеста",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);
                var tracksButton = FindButtonByText(game.PauseMenuRoot!, "К трекам");
                Assert(tracksButton != null, "кнопка «К трекам» меню паузы найдена для жеста",
                    "paused=" + paused + ", countdown=" + countdownRemaining);
                var tracksAimPoint = ZoneAim(CollectPauseGestureTargets(), tracksButton!, "жесты-пауза");
                var tracksPointing = GesturePointAt(tracksAimPoint.X, tracksAimPoint.Y);
                DriveGestures(tracksPointing, 10);
                Assert(ReferenceEquals(gestures.ActiveElement, tracksButton) && gestures.HasTarget,
                    "на паузе наведение выбирает «К трекам»",
                    "target=" + gestures.HasTarget);
                DriveGestures(WithHeadShift(tracksPointing, 0.0, -0.10), 3);
                Assert(stage == Stage.PreGame, "кивок на «К трекам» возвращает к экранам до трека", "stage=" + stage);
                Say("шаг=к-трекам stage=" + stage + " paused=" + paused + " session=" + (ReferenceEquals(session, sessionBefore) ? "тот же" : "другой"));
                Assert(stage == Stage.PreGame, "возврат на ступень PreGame", "stage=" + stage);
                Assert(paused, "видео на паузе", "paused=" + paused);
                Assert(preGame.Root.Visibility == Visibility.Visible, "экраны до трека видны", "Root=" + preGame.Root.Visibility);
                Assert(preGame.CurrentScreen == PreGameScreen.Menu, "«К трекам» открыло главное меню (S140)",
                    "screen=" + preGame.CurrentScreen);
                Assert(ReferenceEquals(session, sessionBefore), "сенсор не перезапускается",
                    "session=" + (ReferenceEquals(session, sessionBefore) ? "тот же" : "другой"));

                // 6: F4 — отладка с загруженной записью
                SetUiMode(UiMode.Debug);
                Say("шаг=отладка uiMode=" + uiMode + " playRoot=" + playRoot.Visibility + " track=" + Tr());
                Assert(uiMode == UiMode.Debug, "отладка включена", "uiMode=" + uiMode);
                Assert(playRoot.Visibility == Visibility.Visible, "игровой корень показан в отладке", "playRoot=" + playRoot.Visibility);
                Assert(preGame.Root.Visibility == Visibility.Collapsed, "экраны до трека скрыты в отладке", "Root=" + preGame.Root.Visibility);
                Assert(track != null, "запись осталась загруженной", "track=" + Tr());
                Assert(opts.Seq == cardSeq, "запись та же", "seq=" + opts.Seq + ", cardSeq=" + cardSeq);

                // 7: возврат в игру попадает на ту же ступень
                SetUiMode(UiMode.Game);
                Say("шаг=возврат-в-игру stage=" + stage + " Root=" + preGame.Root.Visibility);
                Assert(stage == Stage.PreGame, "возврат в игру на ступень PreGame", "stage=" + stage);
                Assert(preGame.Root.Visibility == Visibility.Visible, "экраны до трека видны", "Root=" + preGame.Root.Visibility);

                // 8: F11 переключает полный экран и обычное окно в обе стороны
                // (specs/player/trial-fullscreen.md, S2): стиль, изменение размера и состояние окна,
                // после второго F11 ширина содержимого как до переключения
                shell.UpdateLayout();
                var contentWidthBefore = shell.ActualWidth;
                var contentHeightBefore = shell.ActualHeight;
                SendKey(Key.F11);
                shell.UpdateLayout();
                Assert(WindowStyle == WindowStyle.None && ResizeMode == ResizeMode.NoResize
                        && WindowState == WindowState.Maximized,
                    "F11 включает полный экран",
                    "style=" + WindowStyle + ", resize=" + ResizeMode + ", state=" + WindowState);
                SendKey(Key.F11);
                shell.UpdateLayout();
                // фактический размер окна, как у реального пользователя (T110y3d): смена
                // состояния окна доезжает асинхронно, дальше шаги меряют площадь
                var windowRestored = await WaitFor(
                    () => Math.Abs(shell.ActualHeight - contentHeightBefore) <= 1.0,
                    TimeSpan.FromSeconds(3));
                Assert(windowRestored, "повторный F11 вернул прежнюю высоту площади",
                    "высота " + shell.ActualHeight.ToString("0.0", inv)
                    + " против " + contentHeightBefore.ToString("0.0", inv));
                Assert(WindowStyle == WindowStyle.SingleBorderWindow && ResizeMode == ResizeMode.CanResize
                        && WindowState == WindowState.Normal && Math.Abs(shell.ActualWidth - contentWidthBefore) <= 1.0,
                    "повторный F11 возвращает обычное окно той же ширины",
                    "style=" + WindowStyle + ", resize=" + ResizeMode + ", state=" + WindowState
                    + ", ширина " + shell.ActualWidth.ToString("0.0", inv)
                    + " против " + contentWidthBefore.ToString("0.0", inv));

                // тот же экран до игры при уменьшившемся окне: рамка следует за площадью
                // без смены экрана (T110y3d2)
                AssertScreenFits("после полного экрана");

                // 9: история попыток (specs/player/trial-history.md, раздел 2, T103c): профиль и история —
                // во временном каталоге, рабочий profiles.json и его история не читаются и не меняются.
                // Оценка задана руками (--no-sensor: скоринга нет), часы попытки — позиция носителя.
                var savedProfilesPath = profilesPath;
                var savedProfilesState = profiles;
                var savedAppliedProfileId = appliedProfileId;
                var historyDir = Path.Combine(Path.GetTempPath(), "player_trial_regress_history");
                var historyProfilesPath = Path.Combine(historyDir, "profiles.json");
                bool HasText(DependencyObject rootObject, string needle)
                {
                    var children = VisualTreeHelper.GetChildrenCount(rootObject);
                    for (var i = 0; i < children; i++)
                    {
                        var child = VisualTreeHelper.GetChild(rootObject, i);
                        if (child is TextBlock text && text.Text.Contains(needle))
                        {
                            return true;
                        }

                        if ((child is Visual || child is Visual3D) && HasText(child, needle))
                        {
                            return true;
                        }
                    }

                    return false;
                }

                int CountText(DependencyObject rootObject, string needle)
                {
                    var count = 0;
                    var children = VisualTreeHelper.GetChildrenCount(rootObject);
                    for (var i = 0; i < children; i++)
                    {
                        var child = VisualTreeHelper.GetChild(rootObject, i);
                        if (child is TextBlock text && text.Text.Contains(needle))
                        {
                            count++;
                        }

                        if (child is Visual || child is Visual3D)
                        {
                            count += CountText(child, needle);
                        }
                    }

                    return count;
                }

                try
                {
                    if (Directory.Exists(historyDir))
                    {
                        Directory.Delete(historyDir, true);
                    }

                    var historyProfile = UserProfile.Create("История", "#7FD3FF", DateTime.UtcNow);
                    ProfileStore.Save(historyProfilesPath,
                        new ProfileStoreState(new List<UserProfile> { historyProfile }, historyProfile.Id));
                    profilesPath = historyProfilesPath;
                    profiles = ProfileStore.Load(historyProfilesPath);
                    appliedProfileId = profiles.CurrentId;
                    preGame.SetProfiles(profiles);
                    var historyPath = Path.Combine(historyDir, "history", profiles.CurrentId + ".jsonl");
                    Say("шаг=история path=" + historyPath);
                    Assert(profiles.CurrentId != null, "временный профиль истории создан", "path=" + historyProfilesPath);

                    // 9a: оконченная попытка: финиш тем же путём, что конец трека, одна строка done=true
                    attemptOpen = true;
                    lastScore = new TrialScore(0.75, 0.72, 3, 0.8, 0.0);
                    coverageSum = 24.0;
                    coverageCount = 30;
                    if (mediaOk && !paused)
                    {
                        media.Pause();
                        Checks.StagePlay(PlaySteps.Paused);
                        UpdatePlayButton();
                    }

                    attemptFeature.FinishPlayback(); // драйвер 9a: метод фичи напрямую — событие на ступени PreGame строки не имеет (T111f3b4)
                    var finished = TrialHistory.Load(historyPath);
                    Say("шаг=история-финиш строк=" + finished.Count + (finished.Count > 0
                        ? " done=" + finished[0].Done
                            + " total=" + finished[0].Total01.ToString("0.###", inv)
                            + " errors=" + finished[0].Errors
                            + " speed=" + finished[0].Speed.ToString("0.###", inv)
                        : string.Empty));
                    Assert(finished.Count == 1 && finished[0].Done && finished[0].Seq == opts.Seq
                            && Math.Abs(finished[0].Total01 - 0.72) < 1e-9 && finished[0].Errors == 3
                            && Math.Abs(finished[0].Speed - speedFactor) < 1e-9,
                        "оконченная попытка записана одной строкой",
                        "строк=" + finished.Count + (finished.Count > 0
                            ? ", done=" + finished[0].Done
                                + ", total=" + finished[0].Total01.ToString("0.###", inv)
                                + ", errors=" + finished[0].Errors
                                + ", speed=" + finished[0].Speed.ToString("0.###", inv)
                                + " против " + speedFactor.ToString("0.###", inv)
                            : string.Empty));
                    Assert(finished.Count == 1 && Math.Abs(finished[0].Coverage01 - 0.8) < 1e-9,
                        "покрытие попытки — среднее за трек",
                        "coverage=" + (finished.Count > 0 ? finished[0].Coverage01.ToString("0.###", inv) : "?"));

                    // 9b: рестарт после оконченной строки не добавляет: запись погасила attemptOpen
                    RestartFromZero();
                    Assert(TrialHistory.Load(historyPath).Count == 1, "рестарт после записи строки не добавляет",
                        "строк=" + TrialHistory.Load(historyPath).Count);

                    // 9c: уход в библиотеку до трети танца строки не даёт
                    if (mediaOk && !paused)
                    {
                        media.Pause();
                        Checks.StagePlay(PlaySteps.Paused);
                        UpdatePlayButton();
                    }

                    attemptOpen = true;
                    lastScore = new TrialScore(0.75, 0.72, 3, 0.8, 0.0);
                    coverageSum = 24.0;
                    coverageCount = 30;
                    media.Position = TimeSpan.Zero;
                    var clockBeforeExit = ClockSeconds();
                    var danceSec = TrackDurationSec();
                    Say("шаг=история-выход clock=" + clockBeforeExit.ToString("0.00", inv)
                        + " танец=" + danceSec.ToString("0.00", inv)
                        + " треть=" + (danceSec / 3.0).ToString("0.00", inv));
                    BackToLibrary();
                    Assert(TrialHistory.Load(historyPath).Count == 1, "выход до трети танца строки не даёт",
                        "clock=" + clockBeforeExit.ToString("0.00", inv)
                        + ", строк=" + TrialHistory.Load(historyPath).Count);

                    // 9d: уход в библиотеку не меньше трети — строка done=false, sec не меньше трети
                    attemptOpen = true;
                    lastScore = new TrialScore(0.75, 0.72, 3, 0.8, 0.0);
                    coverageSum = 24.0;
                    coverageCount = 30;
                    media.Position = TimeSpan.FromSeconds(danceSec / 2.0);
                    var seeked = await WaitFor(() => ClockSeconds() >= danceSec / 3.0, TimeSpan.FromSeconds(3));
                    Assert(seeked, "носитель перемотан дальше трети танца",
                        "clock=" + ClockSeconds().ToString("0.00", inv)
                        + ", треть=" + (danceSec / 3.0).ToString("0.00", inv));
                    BackToLibrary();
                    var interrupted = TrialHistory.Load(historyPath);
                    Assert(interrupted.Count == 2 && !interrupted[1].Done && interrupted[1].Sec >= danceSec / 3.0 - 0.001,
                        "прерванная после трети записана неоконченной",
                        "строк=" + interrupted.Count + (interrupted.Count > 1
                            ? ", done=" + interrupted[1].Done
                                + ", sec=" + interrupted[1].Sec.ToString("0.00", inv)
                                + ", треть=" + (danceSec / 3.0).ToString("0.00", inv)
                            : string.Empty));

                    // 9f: карточка записи (S145, T109lg) после записанных попыток: строка состояния
                    // называет запись и сложность, «Ракурс ›» ряда 1 и «Старт» ряда 2 на месте;
                    // строка попыток с карточки убрана по S145, попытки читает экран «История» (S147)
                    EnsureHistory(); // история читается при первом показе карточки записи
                    Assert(history.Count == 2, "история профиля прочитана при первом показе карточки",
                        "строк=" + history.Count);
                    OpenRecord(opts.Seq);
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.Record
                        && preGame.RecordStatusText.Contains("Связка 5")
                        && preGame.RecordStatusText.Contains("Сложность")
                        && FindButtonByText(preGame.GestureRoot!, "Ракурс ›") != null
                        && FindButtonByText(preGame.GestureRoot!, "Старт") != null,
                        "карточка записи после попыток открыта: строка состояния называет запись и сложность, «Ракурс ›» и «Старт» на месте",
                        "screen=" + preGame.CurrentScreen + ", состояние=" + preGame.RecordStatusText);

                    // 9g: экран «История» (S147, T109ld): строки-карточки попыток, строк столько же,
                    // сколько попыток; «История» открывается плиткой «Профиля»; по дороге проверяется
                    // «Мерки»: таблица мерок, целей нет, кроме шапки
                    preGame.Show(PreGameScreen.Profile);
                    shell.UpdateLayout();
                    AssertScreenFits("профиль");
                    var measuresTile = FindButtonByText(preGame.GestureRoot!, "Мерки");
                    Assert(measuresTile != null, "кнопка «Мерки» на «Профиле» найдена",
                        "screen=" + preGame.CurrentScreen);
                    measuresTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.Measures,
                        "«Мерки» открывает таблицу мерок", "screen=" + preGame.CurrentScreen);
                    AssertScreenFits("мерки");
                    // целей нет, кроме шапки (S147): живой путь «Профиль» — «Мерки» чистит ряды
                    // (дефект критика T109ld2: плитки «Профиля» оставались целями жеста);
                    // профиль сценария носит имя «История», как плитка ряда 2, поэтому среди
                    // двух целей имя плашки носит ровно одна цель шапки (ProfilePlateText)
var measuresTargets = CollectGestureTargets(preGame.GestureRoot!);
Assert(measuresTargets.Count == 3
&& FindButtonByText(preGame.GestureRoot!, "Танцевать") == null
&& FindButtonByText(preGame.GestureRoot!, "Изменить") == null
&& FindButtonByText(preGame.GestureRoot!, "Удалить") == null
&& FindButtonByText(preGame.GestureRoot!, "Что потренировать") == null
&& measuresTargets.Count(t => t.Element is Button plateButton
&& ButtonContentText(plateButton) == preGame.ProfilePlateText) == 1,
"на «Мерках» целей жеста три шапки («Нет», «‹ Профиль», плашка профиля), плиток «Профиля» среди них нет",
                        "целей=" + measuresTargets.Count.ToString(inv)
                        + ", плашка=" + preGame.ProfilePlateText
                        + ", screen=" + preGame.CurrentScreen);
                    var measuresBack = FindButtonByText(preGame.GestureRoot!, "‹ Профиль");
                    Assert(measuresBack != null, "«‹ Профиль» шапки найдена на «Мерках»",
                        "screen=" + preGame.CurrentScreen);
                    measuresBack!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.CurrentScreen == PreGameScreen.Profile,
                        "«‹ Профиль» возвращается на «Профиль»", "screen=" + preGame.CurrentScreen);
                    var historyTile = FindButtonByText(preGame.GestureRoot!, "История");
                    Assert(historyTile != null, "кнопка «История» на «Профиле» найдена",
                        "screen=" + preGame.CurrentScreen);
                    historyTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.History,
                        "«История» открывает список попыток", "экран=" + preGame.CurrentScreen);
                    AssertScreenFits("история");
                    Assert(CountText(preGame.GestureRoot!, "Локинг · базовая связка 5 ·") == 2,
                        "в списке истории строк столько же, сколько попыток",
                        "строк=" + CountText(preGame.GestureRoot!, "Локинг · базовая связка 5 ·") + " из 2");
                    // стиль первым в названии строки (trial-labels, раздел 3, T103d2e):
                    // между временем и ступенью стоит название стиля (« · Локинг · базовая связка 5 · »)
                    Assert(CountText(preGame.GestureRoot!, " · Локинг · базовая связка 5 · ") == 2,
                        "в строке списка стиль стоит первым в названии",
                        "строк=" + CountText(preGame.GestureRoot!, " · Локинг · базовая связка 5 · ") + " из 2");

                    // 9h: попытка другой связки дополняет файл и список в памяти, экран «История»
                    // дополняется строкой; строка-карточка открывает карточку записи попытки (S147)
                    var savedSeq9 = opts.Seq;
                    opts = opts.WithSeq("gLO_sBM_cAll_d13_mLO2_ch01"); // базовая связка 2 есть в наборе регрессии
                    attemptOpen = true;
                    lastScore = new TrialScore(0.75, 0.66, 2, 0.8, 0.0);
                    coverageSum = 24.0;
                    coverageCount = 30;
                    AppendAttempt(done: true, sec: 60.0);
                    opts = opts.WithSeq(savedSeq9);
                    Assert(TrialHistory.Load(historyPath).Count == 3 && history.Count == 3,
                        "третья попытка дописана в файл и в список в памяти",
                        "файл=" + TrialHistory.Load(historyPath).Count + ", память=" + history.Count);
                    shell.UpdateLayout();
                    Assert(CountText(preGame.GestureRoot!, "Локинг · базовая связка 2 ·") == 1
                            && CountText(preGame.GestureRoot!, "Локинг · базовая связка 5 ·") == 2,
                        "экран «История» дополнился строкой новой попытки",
                        "св5=" + CountText(preGame.GestureRoot!, "Локинг · базовая связка 5 ·")
                        + ", св2=" + CountText(preGame.GestureRoot!, "Локинг · базовая связка 2 ·"));
                    // новые попытки сверху (S5, T103d2b): первая строка — самая свежая попытка
                    Assert(preGame.HistoryRowTexts.Count > 0
                            && preGame.HistoryRowTexts[0].IndexOf("Локинг · базовая связка 2", StringComparison.Ordinal) >= 0,
                        "первая строка истории — самая свежая попытка",
                        "первая=" + (preGame.HistoryRowTexts.Count > 0 ? preGame.HistoryRowTexts[0] : "нет"));
                    var combo5RowIndex = -1;
                    for (var i = 0; i < preGame.HistoryRowTexts.Count; i++)
                    {
                        if (preGame.HistoryRowTexts[i].IndexOf("Локинг · базовая связка 5", StringComparison.Ordinal) >= 0)
                        {
                            combo5RowIndex = i;
                            break;
                        }
                    }

                    Assert(combo5RowIndex >= 0 && combo5RowIndex < preGame.HistoryRowButtons.Count,
                        "строка-карточка связки 5 найдена на «Истории»",
                        "строк=" + preGame.HistoryRowTexts.Count.ToString(inv));
                    preGame.HistoryRowButtons[combo5RowIndex].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.Record && cardSeq == opts.Seq,
                        "строка-карточка истории открывает карточку записи",
                        "экран=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq);
                    preGame.Show(PreGameScreen.History); // назад к списку попыток
                    shell.UpdateLayout();

                    // 9i: демонстрационная история (S12, T103d2a): файл истории не читается и не
                    // меняется; файл временного хранилища — вместо рабочего, регрессия рабочий
                    // файл истории не трогает
                    var historyBytes9 = File.ReadAllBytes(historyPath);
                    var historyModified9 = File.GetLastWriteTimeUtc(historyPath);
                    demoHistory = true;
                    historyOwner = string.Empty; // смена признака — список перечитывается
                    EnsureHistory();
                    Assert(history.Count >= 20, "демонстрационная история построена", "попыток=" + history.Count);
                    var demoHasBr = false;
                    var demoNotToday = true;
                    foreach (var demoAttempt in history)
                    {
                        demoHasBr |= demoAttempt.Style == "BR";
                        demoNotToday &= demoAttempt.T.ToLocalTime().Date != DateTime.Now.Date;
                    }

                    Assert(demoHasBr && demoNotToday, "демонстрационная история — другой список, без сегодняшних попыток",
                        "брейк=" + demoHasBr + ", не сегодня=" + demoNotToday);
                    Assert(File.ReadAllBytes(historyPath).SequenceEqual(historyBytes9)
                            && File.GetLastWriteTimeUtc(historyPath) == historyModified9,
                        "демонстрационная история не читает и не меняет файл истории",
                        "файл=" + historyPath);
                    shell.UpdateLayout(); // строки-карточки демо-истории применяются раскладкой
                    // страницы по пять (S147, рамка T110y3a): на первой странице — пять свежих
                    // попыток, «Брейк · базовая связка 2» среди них (вторая сверху)
                    Assert(HasText(preGame.GestureRoot!, "Брейк · базовая связка 2"),
                        "экран «История» показывает демонстрационные попытки первой страницы",
                        "экран=" + preGame.CurrentScreen);
                    // листание у края ряда «Истории» (S149, T110y3a): рука за правым краем на
                    // высоте ряда (0,449 H) время удержания из настроек (T110ae4) — вторая
                    // страница; назад — за левый край
                    DriveGestures(GesturePointAt(1.06 * shell.ActualWidth, 0.449 * shell.ActualHeight), HoldTicks(1.5));
                    shell.UpdateLayout();
                    Assert(preGame.HistoryPage == 1
                            && HasText(preGame.GestureRoot!, "Брейк · продвинутая связка 3"),
                        "рука за правым краем время удержания из настроек переворачивает «Историю» на вторую страницу",
                        "страница=" + preGame.HistoryPage.ToString(inv)
                        + ", экран=" + preGame.CurrentScreen
                        + ", " + PagerState());
                    DriveGestures(GesturePointAt(shell.ActualWidth / 2.0, shell.ActualHeight / 2.0), 15); // взвод
                    DriveGestures(GesturePointAt(-0.06 * shell.ActualWidth, 0.449 * shell.ActualHeight), HoldTicks(1.5));
                    shell.UpdateLayout();
                    Assert(preGame.HistoryPage == 0, "рука за левым краем возвращает «Историю» на первую страницу",
                        "страница=" + preGame.HistoryPage.ToString(inv)
                        + ", " + PagerState());
                    shell.UpdateLayout();

                    // 9k: экран «Что потренировать» по демонстрационной истории (trial-history,
                    // разделы 4 и 6, T103d2b; S147, T109ld): строк столько, сколько дали правила
                    // (не больше трёх), в строках названия вариантов, причины и числа; строка-карточка
                    // первого варианта открывает карточку записи; в состоянии снимка клиент модели
                    // не запускался
                    preGame.Show(PreGameScreen.Profile);
                    shell.UpdateLayout();
                    var nextUpTile = FindButtonByText(preGame.GestureRoot!, "Что потренировать");
                    Assert(nextUpTile != null, "кнопка «Что потренировать» на «Профиле» найдена",
                        "screen=" + preGame.CurrentScreen);
                    nextUpTile!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.NextUp,
                        "«Что потренировать» открывает список вариантов", "экран=" + preGame.CurrentScreen);
                    AssertScreenFits("что потренировать");
                    var expectedPicks = Recommendations.Build(history, danceRefs!, DateTime.Now);
                    Assert(preGame.RecommendRowTexts.Count == expectedPicks.Count
                            && expectedPicks.Count > 0 && expectedPicks.Count <= 3,
                        "раздел «Что потренировать дальше» показывает столько строк, сколько дали правила",
                        "строк=" + preGame.RecommendRowTexts.Count + ", правилами=" + expectedPicks.Count);
                    var recommendRowsOk = true;
                    var recommendStyleFirst = true;
                    var recommendDetail = string.Empty;
                    foreach (var pick in expectedPicks)
                    {
                        var pickDance = FindDanceRef(pick.Seq);
                        var pickTitle = pickDance != null ? PreGameChrome.DanceRefTitle(pickDance) : pick.Seq;
                        var pickReason = Recommendations.RecommendationReasonText(pick.Reason);
                        var pickNumbers = pick.Attempts > 0 && !double.IsNaN(pick.LastTotal01)
                            ? "Последняя оценка " + (pick.LastTotal01 * 100.0).ToString("0", inv) + " %, попыток "
                                + pick.Attempts.ToString("0", inv)
                            : "ещё не танцевали";
                        var rowText = preGame.RecommendRowTexts.FirstOrDefault(t =>
                            t.StartsWith(pickTitle + ":", StringComparison.Ordinal));
                        var rowOk = rowText != null
                            && rowText.IndexOf(pickReason, StringComparison.Ordinal) >= 0
                            && rowText.IndexOf(pickNumbers, StringComparison.Ordinal) >= 0;
                        // стиль первым в названии (trial-labels, раздел 3, T103d2e):
                        // строка начинается с названия стиля и « · »
                        recommendStyleFirst &= pickDance == null || (rowText != null
                            && rowText.StartsWith(pickDance.GenreName + " · ", StringComparison.Ordinal));
                        recommendRowsOk &= rowOk;
                        recommendDetail += (rowOk ? "+" : "-") + pickTitle + "; ";
                    }

                    Assert(recommendRowsOk, "в строках рекомендаций есть названия, причины и числа", recommendDetail);
                    Assert(recommendStyleFirst, "в строках рекомендаций название начинается со стиля", recommendDetail);
                    Assert(preGame.HeaderText == "Что потренировать",
                        "заголовок шапки называет экран", "header=" + preGame.HeaderText);
                    Assert(advisor == null || (advisor.Status == AdvisorStatus.NotInstalled && !advisorEverOpened),
                        "в состоянии снимка клиент модели не запускался",
                        "статус=" + advisor?.Status.ToString() + ", запусков=" + advisorEverOpened);

                    // примечание по причине отказа модели (trial-history, раздел 5, T103d2c):
                    // «Модель не установлена.» оставляет строку «Модель не установлена: совет
                    // составлен по правилам.», любая другая причина снимает примечание
                    Assert(AdvisorFailNote("Модель не установлена.") == "Модель не установлена: совет составлен по правилам."
                            && AdvisorFailNote("Готовность не достигнута.") == string.Empty,
                        "примечание по причине отказа: не установлена остаётся, прочая снимается",
                        "не установлена=«" + AdvisorFailNote("Модель не установлена.") + "», прочая=«"
                            + AdvisorFailNote("Готовность не достигнута.") + "»");
                    var firstPickSeq = expectedPicks[0].Seq;
                    shell.UpdateLayout();
                    Assert(preGame.NextUpRowButtons.Count > 0,
                        "строка-карточка первого варианта найдена", "строк=" + preGame.NextUpRowButtons.Count.ToString(inv));
                    preGame.NextUpRowButtons[0].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(preGame.CurrentScreen == PreGameScreen.Record && cardSeq == firstPickSeq,
                        "строка-карточка варианта открывает карточку записи",
                        "экран=" + preGame.CurrentScreen + ", cardSeq=" + cardSeq + ", вариант=" + firstPickSeq);
                    preGame.Show(PreGameScreen.NextUp); // назад к вариантам

                    demoHistory = false;
                    historyOwner = string.Empty;
                    EnsureHistory();
                    Assert(history.Count == 3, "после снимка история снова читается из файла",
                        "строк=" + history.Count);

                    // 9l: пустая история — профиль временного хранилища без попыток. Правила ядра
                    // (trial-history, раздел 4, правило 5) при пустой истории дают «стиль ещё не
                    // пробовали» по непробованным стилям каталога — раздел показывает их с числами
                    // «ещё не танцевали». Строка «Пока нечего посоветовать» по спеке видна только
                    // когда вариантов нет — проверяется отдельной сборкой раздела без вариантов.
                    // (Ожидание брифа «при пустой истории — "Пока нечего посоветовать"» с правилом 5
                    // ядра расходится; ядро по брифу не меняется — записано в отчёт.)
                    var savedProfilesL = profiles;
                    var savedAppliedL = appliedProfileId;
                    var emptyProfile = UserProfile.Create("Пустой", "#FFC24A", DateTime.UtcNow);
                    profiles = new ProfileStoreState(new List<UserProfile> { emptyProfile }, emptyProfile.Id);
                    appliedProfileId = emptyProfile.Id;
                    preGame.SetProfiles(profiles);
                    historyOwner = string.Empty; // новый владелец — история перечитывается
                    EnsureHistory();
                    var emptyPicks = Recommendations.Build(history, danceRefs!, DateTime.Now);
                    Assert(history.Count == 0 && preGame.RecommendRowTexts.Count == emptyPicks.Count,
                        "при пустой истории строк рекомендаций столько, сколько дали правила",
                        "попыток=" + history.Count + ", строк=" + preGame.RecommendRowTexts.Count
                        + ", правилами=" + emptyPicks.Count);
                    Assert(emptyPicks.Count > 0 && emptyPicks.All(p => p.Reason == RecommendationReason.NewStyle),
                        "при пустой истории правила дают только «стиль ещё не пробовали»",
                        "вариантов=" + emptyPicks.Count
                        + ", причины=" + string.Join(",", emptyPicks.Select(p => p.Reason.ToString())));
                    Assert(preGame.RecommendRowTexts.All(t => t.IndexOf("ещё не танцевали", StringComparison.Ordinal) >= 0),
                        "у вариантов пустой истории вместо чисел «ещё не танцевали»",
                        "строк=" + preGame.RecommendRowTexts.Count);

                    // вариантов нет: «Пока нечего посоветовать: станцуйте любой танец», кнопок нет
                    preGame.SetRecommendations(new Recommendation[0], danceRefs!);
                    preGame.SetAdvice(string.Empty, null);
                    shell.UpdateLayout();
                    Assert(preGame.RecommendRowTexts.Count == 0
                            && HasText(preGame.GestureRoot!, "Пока нечего посоветовать: станцуйте любой танец"),
                        "без вариантов раздел пишет «Пока нечего посоветовать»",
                        "строк=" + preGame.RecommendRowTexts.Count);
                    Assert(CountText(preGame.GestureRoot!, "Открыть") == 0,
                        "без вариантов кнопок «Открыть» нет", "кнопок=" + CountText(preGame.GestureRoot!, "Открыть"));

                    profiles = savedProfilesL;
                    appliedProfileId = savedAppliedL;
                    preGame.SetProfiles(profiles);
                    historyOwner = string.Empty;
                    EnsureHistory();
                    Assert(history.Count == 3 && preGame.RecommendRowTexts.Count > 0,
                        "после пустого профиля история и варианты временного хранилища вернулись",
                        "строк=" + history.Count + ", вариантов=" + preGame.RecommendRowTexts.Count);

                    // 10: живая проверка модели (--live-advisor, trial-history, разделы 5 и 8, T103d2b):
                    // раздел показан по истории временного хранилища, один запрос к модели, исход до
                    // 150 секунд строкой журнала. Не уложилась в лимит или ответ не прошёл проверку —
                    // это результат замера, в вердикт регрессии он не входит; без флага шаг пропущен
                    if (opts.LiveAdvisor)
                    {
                        preGame.Show(PreGameScreen.NextUp); // варианты показаны на «Что потренировать» (S147, T109ld)
                        shell.UpdateLayout();
                        advisorLast = null;
                        AdvisorOpenAndAsk(); // один запрос на текущие варианты (раздел 5)
                        var liveAnswered = await WaitFor(() => advisorLast != null, TimeSpan.FromSeconds(150));
                        var outcome = advisorLast;
                        var outcomeText = outcome == null
                            ? "нет исхода"
                            : outcome.Text.Replace("\r", " ").Replace("\n", " ");
                        if (outcomeText.Length > 300)
                        {
                            outcomeText = outcomeText.Substring(0, 300);
                        }

                        string advisorLine;
                        if (outcome == null)
                        {
                            advisorLine = "нет исхода";
                        }
                        else
                        {
                            var checkText = outcome.Answered
                                ? outcome.CheckOk ? "прошла" : "не прошла: " + outcome.CheckReason
                                : "не проводилась";
                            advisorLine = (outcome.Answered ? "ответ" : "нет ответа")
                                + " " + outcome.Seconds.ToString("0.0", inv) + " с"
                                + " «" + outcomeText + "»"
                                + " проверка: " + checkText;
                        }

                        Say("ADVISOR: " + advisorLine);
                        Assert(liveAnswered && outcome != null, "модель дала исход до 150 секунд",
                            "исход=" + (outcome != null ? "есть" : "нет"));
                    }

                    // 9e: подтверждение удаления говорит про историю; удаление профиля удаляет файл истории
                    preGame.Show(PreGameScreen.Profile);
                    shell.UpdateLayout();
                    var detailsDelete = preGame.GestureRoot == null ? null : FindButtonByText(preGame.GestureRoot, "Удалить");
                    Assert(detailsDelete != null, "кнопка «Удалить» на экране профиля найдена",
                        "screen=" + preGame.CurrentScreen);
                    detailsDelete!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    shell.UpdateLayout();
                    Assert(preGame.CurrentScreen == PreGameScreen.ProfileDelete,
                        "«Удалить» открывает подтверждение удаления", "screen=" + preGame.CurrentScreen);
                    AssertScreenFits("удалить");
                    Assert(HasText(preGame.GestureRoot!, "История попыток профиля будет удалена."),
                        "подтверждение удаления говорит про историю попыток", "screen=" + preGame.CurrentScreen);
                    Assert(File.Exists(historyPath), "файл истории есть перед удалением профиля", "path=" + historyPath);
                    var confirmDelete = preGame.GestureRoot == null ? null : FindButtonByText(preGame.GestureRoot, "Удалить");
                    Assert(confirmDelete != null, "кнопка «Удалить» подтверждения найдена",
                        "screen=" + preGame.CurrentScreen);
                    confirmDelete!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    Assert(!File.Exists(historyPath), "удаление профиля удаляет файл истории",
                        "файл=" + (File.Exists(historyPath) ? "остался" : "удалён"));
                }
                finally
                {
                    profilesPath = savedProfilesPath;
                    profiles = savedProfilesState;
                    appliedProfileId = savedAppliedProfileId;
                    preGame.SetProfiles(profiles);
                    try
                    {
                        Directory.Delete(historyDir, true);
                    }
                    catch (Exception)
                    {
                        // временный каталог уже удалён или занят носителем
                    }
                }

            // T131b2: возврат в начало по новичку в центре (specs/player/trial-scene-players.md,
            // «Возврат в начало»). На экране стилей с выбранным профилем (сложение пикеру задано)
            // прогон подаёт синтетических людей вместо кадра (playerPickerFeed) и двигает время
            // пикера сам: сессии нет, до шага пикер кадров не получал — время идёт от нуля.
            // (а) человек с мерками профиля — игрок за 1,2 с; (б) он пропал, в центре (X = 0) 5,5 с
            // стоит другой (рост на 15 см больше, со сложением не совпадает) — возврат: экран входа,
            // текущего профиля нет, строка flow «… → PreGame.Login; Program; …»; (в) контроль: тот же
            // другой в стороне (X = 1,2) 5,5 с — экран не меняется. Окно потери игрока (PlayerLostSec
            // 1,5 с) прогон перескакивает: человек стоит непрерывно 5,5 с — больше NewcomerSec (5,0 с).
            preGame.Show(PreGameScreen.Styles);
            var known = profiles.Profiles.First(p => p.Name == "Аня");
            SelectProfile(known.Id); // сложение пикеру задано: ApplyProfiles → ApplyKnownBuilds (S131, T131b1)
            Assert(profiles.Current != null, "возврат: сложение пикеру задано выбранным профилем",
                "current=" + (profiles.Current != null ? profiles.Current.Name : "null"));
            preGame.Show(PreGameScreen.Styles); // шаг начинается на экране стилей
            var build = known.Reference;
            var taller = new BodyMeasures(build.HeightM + 0.15, build.ShoulderM, build.HipM,
                build.ArmM, build.LegM, build.TorsoM, build.ShoulderElevDeg);
            var pickerT = 0.0;
            playerPickerFeed = new List<PersonAt> { new PersonAt(401, 2.5, 0.0, 1.0, build) };
            for (; pickerT < 1.2; pickerT += 1.0 / 30.0)
            {
                UpdatePlayerPicker(pickerT); // (а): время двигает прогон
            }

            Assert(playerPicker.PlayerId == 401, "человек с мерками профиля стал игроком за 1,2 с",
                "playerId=" + (playerPicker.PlayerId?.ToString(inv) ?? "null"));

            playerPickerFeed = new List<PersonAt> { new PersonAt(402, 2.5, 0.0, 1.0, taller) };
            pickerT += 1.6; // окно потери игрока (1,5 с) перескочено: игрок пропал
            var newcomerStart = pickerT;
            for (; pickerT < newcomerStart + 5.5; pickerT += 1.0 / 30.0)
            {
                UpdatePlayerPicker(pickerT); // (б): человек в центре 5,5 с — возврат срабатывает среди тиков
            }

            Assert(preGame.CurrentScreen == PreGameScreen.Login, "новичок в центре возвращает на экран входа",
                "screen=" + preGame.CurrentScreen);
            Assert(profiles.Current == null, "после возврата текущего профиля нет",
                "current=" + (profiles.Current != null ? profiles.Current.Name : "null"));
            if (opts.Journal)
            {
                var programFlow = ReadJournalLines(journal == null ? string.Empty : journal.Path)
                    .Select(JournalLine.Parse)
                    .Any(l => l.Kind == "flow" && l.Details.Contains("→ PreGame.Login; Program;"));
                Assert(programFlow, "возврат записан строкой flow с источником Program",
                    "есть=" + programFlow.ToString(inv));
            }

            playerPickerFeed = new List<PersonAt> { new PersonAt(402, 2.5, 1.2, 1.0, taller) };
            var sideStart = pickerT;
            for (; pickerT < sideStart + 5.5; pickerT += 1.0 / 30.0)
            {
                UpdatePlayerPicker(pickerT); // (в): контроль — тот же человек стоит в стороне
            }

            Assert(preGame.CurrentScreen == PreGameScreen.Login, "человек в стороне (X = 1,2) возврата не вызывает",
                "screen=" + preGame.CurrentScreen);
            playerPickerFeed = null; // в конце шага прогон снимает подмену кадров (T131b2)

            // последний шаг: отладочная запись сеанса (T110ad2, контракт «Регрессия»):
            // с --journal файл журнала написан и каждая строка читается; без --journal журнал
            // выключен и число папок проверочных сеансов за прогон не изменилось
            if (opts.Journal)
            {
                // писатель журнала ещё жив (журнал закрывается в StopNow при Close): общий
                // метод читает с FileShare.ReadWrite — File.ReadAllLines на net48 даёт IOException
                var journalLines = ReadJournalLines(journal == null ? string.Empty : journal.Path);

                var truncated = 0;
                var kinds = new HashSet<string>();
                var hasScreen = false;
                var hoverLines = 0; // строк state hover (T110ai1)
                var activateStart = false; // строка activate с курсором и «цель Старт» (T110ai1)
                foreach (var raw in journalLines)
                {
                    var parsed = JournalLine.Parse(raw);
                    if (parsed.Truncated)
                    {
                        truncated++;
                    }

                    kinds.Add(parsed.Kind);
                    hasScreen |= parsed.Kind == "state" && parsed.What == "screen";
                    if (parsed.Kind == "state" && parsed.What == "hover")
                    {
                        hoverLines++; // наведение — строка state с именем hover (правка первого контура)
                    }

                    activateStart |= parsed.Kind == "input" && parsed.What == "activate"
                        && parsed.Details.Contains("курсор") && parsed.Details.Contains("цель Старт");
                }

                Assert(journal != null && journalLines.Count > 0, "журнал сеанса существует и непуст",
                    "path=" + (journal?.Path ?? "нет") + ", строк=" + journalLines.Count.ToString(inv));
                Assert(truncated == 0, "каждая строка журнала читается без обрыва",
                    "строк=" + journalLines.Count.ToString(inv) + ", оборванных=" + truncated.ToString(inv));
                Assert(kinds.Contains("start") && kinds.Contains("input") && kinds.Contains("state")
                        && kinds.Contains("event"), "есть строки start, input, state, event",
                    "start=" + kinds.Contains("start") + ", input=" + kinds.Contains("input")
                        + ", state=" + kinds.Contains("state") + ", event=" + kinds.Contains("event"));
                Assert(hasScreen, "среди состояний журнала есть screen", "screen=" + hasScreen.ToString(inv));
                Assert(activateStart, "в журнале есть строка activate с курсором и «цель Старт»",
                    "activate=" + activateStart.ToString(inv));
                Assert((journal?.Unexplained ?? 0) == 0, "в журнале сеанса нет необъяснённых смен",
                    "необъяснённых=" + (journal?.Unexplained ?? 0).ToString(inv)); // строгий шаг (T110ad4)
                Say("журнал: строк " + journalLines.Count.ToString(inv)
                    + ", необъяснённых смен " + (journal?.Unexplained ?? 0).ToString(inv)
                    + ", наведений " + hoverLines.ToString(inv));
            }
            else
            {
                var previewSessionsAfter = PreviewSessionDirCount();
                Assert(journal == null && previewSessionsAfter == previewSessionsBefore,
                    "без --journal журнал выключен и папки сеансов не появились",
                    "journal=" + (journal != null ? "есть" : "null") + ", папок было="
                        + previewSessionsBefore.ToString(inv) + ", стало=" + previewSessionsAfter.ToString(inv));
            }
            } // конец try сценария регрессии pregame

            catch (Exception ex)
            {
                Say("ASSERT сценарий упал: FAIL (" + ex.GetType().Name + ": " + ex.Message + ")");
                failures.Add("исключение: " + ex.GetType().Name + ": " + ex.Message);
            }

            // проверка «переходы без расхождений» (T111f2b3): с журналом — в нём нет строки
            // flow, в подробностях которой есть «окно осталось» (детектор ошибки таблицы,
            // правило «Временная линза» спеки trial-architecture); без журнала нечего проверять
            if (opts.Journal)
            {
                var flowLines = ReadJournalLines(journal == null ? string.Empty : journal.Path);
                var flowTotal = 0;
                var flowMismatch = 0;
                foreach (var raw in flowLines)
                {
                    var parsed = JournalLine.Parse(raw);
                    if (parsed.Kind != "flow")
                    {
                        continue;
                    }

                    flowTotal++;
                    if (parsed.Details.Contains("окно осталось"))
                    {
                        flowMismatch++;
                    }
                }

                Assert(flowMismatch == 0, "переходы без расхождений",
                    "строк flow=" + flowTotal.ToString(inv) + ", с «окно осталось»=" + flowMismatch.ToString(inv));
            }

            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс pregame: PASS."
                : "Регресс pregame: FAIL — " + failures[0]);
            saySink = null;
            Close();
        }
    }
}
