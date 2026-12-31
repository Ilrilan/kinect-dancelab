// Regression/PreGameLoginRegression.cs — сегмент «Вход/ритуал + быстрая проверка» прогона
// pregame (К16-d, нарезка водителей регрессий, specs/player/architecture.md): старт на
// PreGame, ритуал до Done, профиль «Демо», мерки, быстрая проверка «1 из 3». Код сегмента
// перенесён слово в слово (К16, строка T111f8y–T111f8af); обращение к членам окна — через
// window, к журналу проверок — через checks, к помощникам интерфейса — через ui,
// к помощникам показов сцены — через demos.

using System;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Profiles;
using DanceLab.Core.Scene;

namespace DanceLab.Player
{
    /// <summary>Сегмент «Вход/ритуал + быстрая проверка» прогона pregame: старт на экранах
    /// до трека, ритуал демо-профиля до Done, вход по приветствию, сохранение сцены ритуалом,
    /// быстрая проверка на демо-лучах до счётчика «1 из 3» и раскладка её экрана.</summary>
    internal sealed class PreGameLoginRegression
    {
        private readonly MainWindow window;
        private readonly RegressionChecks checks;
        private readonly PreGameUiChecks ui;
        private readonly PreGameSceneDemos demos;
        private readonly CultureInfo inv;

        public PreGameLoginRegression(MainWindow window, RegressionChecks checks, PreGameUiChecks ui, PreGameSceneDemos demos, CultureInfo inv)
        {
            this.window = window;
            this.checks = checks;
            this.ui = ui;
            this.demos = demos;
            this.inv = inv;
        }

        public async Task Run()
        {
            // 1: старт на экранах до трека без записи
            await Task.Delay(1000);
            checks.Say("шаг=старт stage=" + window.stage + " track=" + ui.Tr() + " cardSeq=" + (window.cardSeq.Length == 0 ? "пусто" : window.cardSeq));
            checks.Assert(window.stage == Stage.PreGame, "старт на ступени PreGame", "stage=" + window.stage);
            checks.Assert(window.preGame.Root.Visibility == Visibility.Visible, "экраны до трека видны", "Root=" + window.preGame.Root.Visibility);
            checks.Assert(window.hudShell.PlayRoot.Visibility == Visibility.Collapsed, "игровой экран скрыт", "playRoot=" + window.hudShell.PlayRoot.Visibility);
            checks.Assert(window.track == null, "запись не загружена", "track=" + ui.Tr());

            // 1b-0: тик окна ведёт ритуал (S58): на экране входа записи нет, один OnTick продвигает часы ритуала
            window.ritualState.RitualDemo = true;
            window.ritualState.RitualLastTickUtc = DateTime.UtcNow.AddMilliseconds(-40.0);
            window.OnTick();
            checks.Assert(window.ritualState.RitualT > 0.03, "тик окна ведёт ритуал на экране входа без записи",
                "ritualT=" + window.ritualState.RitualT.ToString("0.000", inv));

            // 1b-1: человека нет — призрак стоит и не считает (S59, S63): две секунды без человека
            window.ritualState.RitualDemo = false;
            window.ShowLogin();
            for (var spent = 0.0; spent < 2.0; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0);
            }

            checks.Assert(window.ritualState.LastRitualState.Phase == RitualPhase.Waiting && window.ritualState.LeaderT == 0.0, "без человека призрак не считает",
                "phase=" + window.ritualState.LastRitualState.Phase + ", leaderT=" + window.ritualState.LeaderT.ToString("0.00", inv));

            // 1b-1-проверка: панели «Эталон» и «Вы» целиком в площади (T110g2)
            ui.AssertLoginPanelsInArea();

            // 1b: демо проходит ритуал и узнаётся (S59-S63): прогон до Done шагом 1/30 с без
            // задержек, граница от констант ритуала (T110v); счёт призрака начинается с
            // появлением человека: выход из стойки на секунде часов призрака
            window.ritualState.RitualDemo = true;
            window.ShowLogin();
            var leftSettleAt = -1.0;
            for (var spent = 0.0; spent < window.RitualDemoLimitSec; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0);
                if (leftSettleAt < 0 && window.ritualState.LastRitualState.Phase == RitualPhase.ArmsOut)
                {
                    leftSettleAt = window.ritualState.LeaderT;
                }

                if (window.ritualState.LastRitualState.Phase == RitualPhase.Done)
                {
                    break; // дальше часы ведёт блок приветствия (1c)
                }
            }

            checks.Say("шаг=ритуал phase=" + window.ritualState.LastRitualState.Phase + " count=" + window.ritualState.LastRitualState.Count
                + " match=" + (window.ritualState.RitualMatch.Profile != null ? window.ritualState.RitualMatch.Profile.Name : "null")
                + " similarity=" + window.ritualState.RitualMatch.Similarity.ToString("0.000", inv)
                + " versions=" + (window.profiles.Current != null ? window.profiles.Current.Versions.Count.ToString(inv) : "нет")
                + " leaderT-стойка=" + leftSettleAt.ToString("0.00", inv));
            checks.Assert(window.ritualState.LastRitualState.Phase == RitualPhase.Done, "демо проходит ритуал до Done", "phase=" + window.ritualState.LastRitualState.Phase);
            checks.Assert(window.ritualState.LastRitualState.Count == 3, "ритуал считает три счёта", "count=" + window.ritualState.LastRitualState.Count);
            checks.Assert(window.ritualState.RitualMatch.Profile != null && window.ritualState.RitualMatch.Profile.Name == "Демо",
                "узнан профиль «Демо»", "match=" + (window.ritualState.RitualMatch.Profile != null ? window.ritualState.RitualMatch.Profile.Name : "null"));
            checks.Assert(window.ritualState.RitualMatch.Similarity >= ProfileMatcher.KnownAt, "сходство не ниже порога узнавания",
                "similarity=" + window.ritualState.RitualMatch.Similarity.ToString("0.000", inv) + ", KnownAt=" + ProfileMatcher.KnownAt.ToString("0.00", inv));
            checks.Assert(leftSettleAt >= 0.9 && leftSettleAt <= 1.1, "счёт призрака начинается с появлением человека",
                "leaderT на выходе из стойки=" + leftSettleAt.ToString("0.00", inv));

            // 1b-1-проверка «Это вы?» (T110g3, specs/player/pre-game.md): экран входа
            // приводится к предложению (сходство «Демо» между KnownAt и SuggestAt, как в
            // StateChange_RebuildsRow) и проверяется «кнопки ряда входа внутри площади»;
            // после проверки ряд возвращён в состояние до шага (Done с узнаванием)
            CheckLoginSuggestRowInArea();

            // 1c: вход выполняется сам по приветствию (S60, S61): ещё до 2.1 секунды — профиль текущий,
            // мерки дописаны версией, главное меню открыто, хранилище сохранено
            for (var spent = 0.0; spent < 2.1 && window.preGame.CurrentScreen == PreGameScreen.Login; spent += 1.0 / 30.0)
            {
                window.StepRitual(1.0 / 30.0);
            }

            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.Menu, "вход выполнен сам по приветствию: открыто главное меню",
                "screen=" + window.preGame.CurrentScreen);
            checks.Assert(window.profiles.Current != null && window.profiles.Current.Name == "Демо", "«Демо» стал текущим профилем",
                "current=" + (window.profiles.Current != null ? window.profiles.Current.Name : "null"));
            checks.Assert(window.profiles.Current != null && window.profiles.Current.Versions.Count == 2, "мерки дописаны версией (versions=2)",
                "versions=" + (window.profiles.Current != null ? window.profiles.Current.Versions.Count.ToString(inv) : "нет"));
            checks.Assert(File.Exists(window.Profiles.profilesPath), "хранилище сохранено во временный файл", "path=" + window.Profiles.profilesPath);
            window.ritualState.RitualDemo = false;

            // 1c-сцена (specs/player/scene.md, S111, T109s): ритуал сохранил направление и
            // точку игрока в файл сцены этого запуска (в регрессии data/preview/scene-demo.json);
            // в демо-позе корень (0; 0,95; 0), корпус лицом +Z — азимут 0; пола в демо-кадре нет
            var savedScene = SceneStore.Load(window.settingsState.ScenePath).Current;
            checks.Assert(File.Exists(window.settingsState.ScenePath), "файл сцены сохранён после ритуала", "path=" + window.settingsState.ScenePath);
            checks.Assert(!double.IsNaN(savedScene.FacingDeg) && Math.Abs(savedScene.FacingDeg) < 1.0,
                "ритуал сохранил направление корпуса в сцене",
                "facingDeg=" + savedScene.FacingDeg.ToString("0.0", inv));
            checks.Assert(savedScene.PlayerStart != null
                && Math.Abs(savedScene.PlayerStart.Value.X) < 0.05
                && Math.Abs(savedScene.PlayerStart.Value.Y - 0.95) < 0.05
                && Math.Abs(savedScene.PlayerStart.Value.Z) < 0.05,
                "ритуал сохранил точку игрока в сцене",
                "playerStart=" + (savedScene.PlayerStart == null
                    ? "нет"
                    : "(" + savedScene.PlayerStart.Value.X.ToString("0.00", inv) + "; "
                        + savedScene.PlayerStart.Value.Y.ToString("0.00", inv) + "; "
                        + savedScene.PlayerStart.Value.Z.ToString("0.00", inv) + ")"));
            checks.Assert(savedScene.Floor == null, "в демо-прогоне пол из кадра не пишется",
                "floor=" + (savedScene.Floor == null ? "нет" : "есть"));

            // 1c-проверка (specs/player/scene.md, S114, T109s): быстрая проверка на демо-лучах
            // проходит три точки (левый верхний квадрант, правый нижний, центр) и пишет среднюю
            // ошибку в сцену; после успеха открыто главное меню. Сцены в регрессии нет — проверка
            // идёт по демо-сцене, как и курсор жеста (S115)
            window.StartSceneCheck();
            window.shell.UpdateLayout();
            checks.Assert(window.preGame.CurrentScreen == PreGameScreen.SceneCheck, "быстрая проверка открыта",
                "screen=" + window.preGame.CurrentScreen);
            checks.Assert(window.preGame.SceneCheckCounterText == "1 из 3", "счётчик показывает «1 из 3»",
                "counter=" + window.preGame.SceneCheckCounterText);

            // раскладка проверки в рамке (S114, T110y3b; правка T110y3f): целей четыре (шапка
            // с «Нет» и «Позже» в полосе, S155/T155), «Позже» — кнопка полосы из одной кнопки, макет —
            // наибольший прямоугольник 16:9 левых трёх слотов поля содержания
            var checkTargets = window.CollectGestureTargets(window.preGame.GestureRoot!);
            checks.Assert(checkTargets.Count == 4, "на быстрой проверке целей жеста четыре: шапка, «Нет» и «Позже»",
                "целей=" + checkTargets.Count.ToString(inv));
            var checkLater = window.preGame.SceneCheckLaterButton;
            checks.Assert(checkLater != null, "кнопка «Позже» быстрой проверки найдена",
                "screen=" + window.preGame.CurrentScreen);
            var laterBounds = checkLater != null
                ? checkLater.TransformToAncestor(window.shell).TransformBounds(new Rect(checkLater.RenderSize))
                : Rect.Empty;
            // кнопка полосы из одной кнопки (T110y3f): слот StripMath.Slots(1, W, H, false),
            // высота полосы BandHeightFrac·H, верх полосы BandTopFrac·H
            var checkLaterSlot = StripMath.Slots(1, window.shell.ActualWidth, window.shell.ActualHeight, false)[0];
            checks.Assert(laterBounds.Height > 0
                    && Math.Abs(laterBounds.Top - (StripMath.BandTopFrac * window.shell.ActualHeight)) < 1.0
                    && Math.Abs(laterBounds.Height - (StripMath.BandHeightFrac * window.shell.ActualHeight)) < 1.0
                    && Math.Abs(laterBounds.Width - checkLaterSlot.Width) < 1.0,
                "«Позже» на проверке — кнопка полосы из одной кнопки",
                "кнопка=" + laterBounds.Width.ToString("0", inv) + "x" + laterBounds.Height.ToString("0", inv)
                + " на " + laterBounds.Top.ToString("0", inv)
                + ", слот полосы=" + checkLaterSlot.Width.ToString("0", inv) + "x"
                + (StripMath.BandHeightFrac * window.shell.ActualHeight).ToString("0", inv)
                + " на " + (StripMath.BandTopFrac * window.shell.ActualHeight).ToString("0", inv));
            demos.CheckMock = window.preGame.SceneCheckViewRect();
            // левые три слота поля содержания (T110y3f): слоты StripMath.Row(5, W, H, false),
            // ширина области slots[2].Right − slots[0].X, поле по вертикали 0,154-0,690 H
            var checkSlots = StripMath.Row(5, window.shell.ActualWidth, window.shell.ActualHeight, false);
            var checkRegionWidth = checkSlots[2].Right - checkSlots[0].X;
            // холст внутри акцентной рамки 2 px с каждой стороны (как в безоконном тесте
            // SceneCheckScreen_InGestureGrid): прямоугольник макета на 4 px меньше расчётного 16:9
            var fieldBottom = 1.0 - (0.033 + StripMath.BandGapFrac + StripMath.BandHeightFrac + 0.062); // главное поле с полосой, как в BandFrame.ApplyBandFrameMetrics: 0,690 H
            var checkMockHeight = Math.Min((fieldBottom - 0.154) * window.shell.ActualHeight, checkRegionWidth * 9.0 / 16.0) - 4.0;
            checks.Assert(!demos.CheckMock.IsEmpty
                    && Math.Abs(demos.CheckMock.Height - checkMockHeight) < 1.0
                    && Math.Abs(demos.CheckMock.Width / demos.CheckMock.Height - (16.0 / 9.0)) < 0.01
                    && demos.CheckMock.Left >= checkSlots[0].X - 1.0 && demos.CheckMock.Right <= checkSlots[2].Right + 1.0
                    && Math.Abs((demos.CheckMock.Left + demos.CheckMock.Right) / 2.0 - (checkSlots[0].X + (checkRegionWidth / 2.0))) < 1.0
                    && Math.Abs((demos.CheckMock.Top + demos.CheckMock.Bottom) / 2.0 - ((0.154 + fieldBottom) / 2.0 * window.shell.ActualHeight)) < 1.0,
                "макет проверки — 16:9 левых трёх слотов поля содержания",
                "макет=" + demos.CheckMock.Left.ToString("0", inv) + "," + demos.CheckMock.Top.ToString("0", inv)
                + " " + demos.CheckMock.Width.ToString("0", inv) + "x" + demos.CheckMock.Height.ToString("0", inv)
                + ", область=" + checkRegionWidth.ToString("0", inv) + "x" + ((fieldBottom - 0.154) * window.shell.ActualHeight).ToString("0", inv)
                + " (левый край " + checkSlots[0].X.ToString("0", inv) + ")");
        }

        /// <summary>Проверка «кнопки ряда входа внутри площади» в состоянии «Это вы?» (T110g3,
        /// specs/player/pre-game.md): ряд из трёх кнопок («Это я», «Выбрать профиль»,
        /// «Новый профиль») целиком в площади и в блоке состояния; после проверки ряд возвращён
        /// в состояние до шага, чтобы вход по приветствию шёл как прежде.</summary>
        private void CheckLoginSuggestRowInArea()
        {
            var savedState = window.ritualState.LastRitualState;
            var savedMatch = window.ritualState.RitualMatch;
            var suggestSimilarity = (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0;
            window.preGame.SetRitual(savedState, new ProfileMatch(savedMatch.Profile, suggestSimilarity), string.Empty);
            window.shell.UpdateLayout(); // раскладка ряда, как в соседних шагах проверки
            var state = LoginScreenProbe.StateBounds(window.preGame);
            var itIsMe = LoginButtonBounds(LoginScreenProbe.ButtonByText(window.preGame, "Это я"));
            var pick = LoginButtonBounds(LoginScreenProbe.ButtonByText(window.preGame, "Выбрать профиль"));
            var newProfile = LoginButtonBounds(LoginScreenProbe.ButtonByText(window.preGame, "Новый профиль"));
            window.preGame.SetRitual(savedState, savedMatch, string.Empty); // ряд как до шага
            checks.Assert(!state.IsEmpty && !itIsMe.IsEmpty && !pick.IsEmpty && !newProfile.IsEmpty,
                "в «Это вы?» ряд из трёх кнопок построен",
                "блок размечен=" + !state.IsEmpty + ", «Это я»=" + !itIsMe.IsEmpty
                + ", «Выбрать профиль»=" + !pick.IsEmpty + ", «Новый профиль»=" + !newProfile.IsEmpty);
            checks.Assert(ui.InPlayArea(itIsMe) && ui.InPlayArea(pick) && ui.InPlayArea(newProfile),
                "кнопки ряда входа внутри площади",
                "«Это я»=" + itIsMe.ToString(inv) + ", «Выбрать профиль»=" + pick.ToString(inv)
                + ", «Новый профиль»=" + newProfile.ToString(inv));
            checks.Assert(Inside(itIsMe, state) && Inside(pick, state) && Inside(newProfile, state),
                "кнопки ряда входа внутри блока состояния",
                "блок=" + state.ToString(inv) + ", «Это я»=" + itIsMe.ToString(inv)
                + ", «Выбрать профиль»=" + pick.ToString(inv) + ", «Новый профиль»=" + newProfile.ToString(inv));
        }

        /// <summary>Границы кнопки ряда входа в координатах корня экранов до трека (T110g3);
        /// кнопки нет — пустой прямоугольник.</summary>
        private Rect LoginButtonBounds(Button? button)
        {
            return button != null
                ? button.TransformToAncestor(window.preGame.Root).TransformBounds(new Rect(button.RenderSize))
                : Rect.Empty;
        }

        /// <summary>Границы целиком внутри площади с допуском 0,5 пикселя (T110g3).</summary>
        private static bool Inside(Rect bounds, Rect area)
        {
            return !bounds.IsEmpty && !area.IsEmpty
                && bounds.Left >= area.Left - 0.5 && bounds.Top >= area.Top - 0.5
                && bounds.Right <= area.Right + 0.5 && bounds.Bottom <= area.Bottom + 0.5;
        }
    }
}
