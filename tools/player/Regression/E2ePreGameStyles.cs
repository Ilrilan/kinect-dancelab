// Regression/E2ePreGameStyles.cs — часть «до игры» набора e2e: обучение, стиль и записи
// (T112z-b1, довесок b1-b): шаги обучения жестами демо-человека с утверждением экрана
// Tutorial (образец PreGameTutorialStepsRegression), главное меню, «Танцевать», стили и
// записи голосом: страницы, девятнадцать стилей, фильтры, «связка N» (фикстура подаётся
// всегда, SKIP когда типа на вкладке нет), «выбрать профиль», «нет». После отказа шага
// путь продолжается с ближайшего достижимого экрана (бриф b1-b, пункт 3). Голос —
// фикстуры через FeedFixture, жесты — наведение и кивок; внутренних нажатий нет.
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Сегмент «обучение, стиль, записи» набора e2e: Tutorial шагами жестами,
    /// Styles и Records голосом и жестом до «Кто играет».</summary>
    internal sealed class E2ePreGameStyles
    {
        private static readonly string[] Styles =
        {
            "балетный джаз", "брейк", "ваак", "стрит", "крамп", "эль эй", "лок", "поп музыка",
            "хип хоп", "хаус", "урбан", "корейский поп", "микс", "китайский классический",
            "китайский народный", "классический джаз", "чарльстон", "тэп", "свободный стиль",
        };

        private readonly MainWindow window;
        private readonly E2eWalk walk;
        private readonly CultureInfo inv;

        public E2ePreGameStyles(MainWindow window, E2eWalk walk, CultureInfo inv)
        {
            this.window = window;
            this.walk = walk;
            this.inv = inv;
        }

        public async Task<bool> Run()
        {
            if (!walk.EnsureMenu())
            {
                return false; // SKIP «нет пути в меню» печатает EnsureMenu (T112z-b1-e, пункт Б)
            }

            await RunTutorial(); // отказ шага обучения: продолжение с меню (бриф T112z-b1-b, пункт 3)
            await RunStylesVoice();
            return await RunRecordsVoice();
        }

        /// <summary>Обучение: «Обучение» главного меню, семь шагов демо-человеком
        /// (PreGameTutorialStepsRegression.cs:81-196), каждый шаг утверждает экран Tutorial
        /// и номер шага (бриф T112z-b1-b, пункт 7), поза остановки завершает в меню.</summary>
        private async Task<bool> RunTutorial()
        {
            if (!await walk.GesturePressButton("Обучение", PreGameScreen.Tutorial, "«Обучение» главного меню"))
            {
                return false;
            }

            // Шаг Point: учебной кнопки в дереве окна нет: Point не шаг «да», полоса несёт
            // одну «Пропустить» (PreGameChrome.Tutorial.cs:157-168; Band.cs:164 чистит
            // панель, 170-181 возвращает только переданные кнопки) — наведение в центр
            // окна, как в образце PreGameTutorialStepsRegression.cs:71.
            var center = window.GesturePointAt(window.shell.ActualWidth / 2.0, window.shell.ActualHeight / 2.0);
            for (var i = 0; i < window.HoldTicks(0.5) && window.preGame.CurrentTutorialStep == TutorialStep.Point
                    && window.preGame.CurrentScreen == PreGameScreen.Tutorial; i++)
            {
                window.DriveGestures(center, 1); // рука поднята: курсор дольше удержания из настроек
                window.StepTutorial(1.0 / 30.0);
            }

            walk.StepFact(PreGameScreen.Tutorial, "жест",
                window.preGame.CurrentScreen == PreGameScreen.Tutorial && window.preGame.CurrentTutorialStep == TutorialStep.Nod,
                "наведение засчитано, шаг кивка");

            var aimed = AimConfirmStep(p => MainWindow.WithHeadShift(p, 0.0, -0.10), 1,
                TutorialStep.SideArm, "кивок на учебной кнопке, шаг второй руки")
                && AimConfirmStep(p => GestureDemo.WithSideArm(p, 90.0), 20,
                TutorialStep.Foot, "вторая рука засчитана, шаг ноги")
                && AimConfirmStep(p => GestureDemo.WithFootOut(p, FootSide.Right, 0.30), 45,
                TutorialStep.Hold, "нога засчитана, шаг удержания")
                && AimConfirmStep(null, window.HoldTicks(1.5),
                TutorialStep.Shake, "удержание засчитано, шаг покачивания");
            if (!aimed)
            {
                return false; // строка отказа уже в журнале (AimConfirmStep)
            }

            window.DriveGestures(GestureDemo.Stance(), 3);
            window.DriveGestures(GestureDemo.Shake(0.10), 5);
            window.DriveGestures(GestureDemo.Shake(-0.10), 15);
            walk.StepFact(PreGameScreen.Tutorial, "жест",
                window.preGame.CurrentScreen == PreGameScreen.Tutorial && window.preGame.CurrentTutorialStep == TutorialStep.Stop,
                "покачивание засчитано, шаг остановки");

            window.tutorial.tutorialDemoFrame = StopPoseDemo.Pose(); // поза остановки демо-человеком
            for (var i = 0; i < (int)((window.settingsState.Tuning.HoldSec + 1.5) * 30)
                    && window.preGame.CurrentScreen == PreGameScreen.Tutorial; i++)
            {
                window.StepTutorial(1.0 / 30.0);
            }

            window.tutorial.tutorialDemoFrame = null;
            window.shell.UpdateLayout();
            walk.StepFact(PreGameScreen.Menu, "жест", window.preGame.CurrentScreen == PreGameScreen.Menu,
                "обучение пройдено, главное меню");
            return window.preGame.CurrentScreen == PreGameScreen.Menu;
        }

        /// <summary>Наведение на учебную кнопку шага «да», подтверждение и строка шага:
        /// координаты считаются только пока кнопка стоит в визуальном дереве окна
        /// (IsDescendantOf(shell), того же требует TransformToAncestor, Drivers.cs:49;
        /// причина снятия кнопки: комментарий в RunTutorial); вне дерева: строка отказа
        /// и false. Подтверждение null — удержание курсора из настройки.</summary>
        private bool AimConfirmStep(Func<ReconstructedPose, ReconstructedPose>? confirm, int ticks,
            TutorialStep next, string nextDetail)
        {
            var practice = window.preGame.TutorialPracticeButton;
            if (practice == null || !practice.IsDescendantOf(window.shell))
            {
                walk.StepFact(PreGameScreen.Tutorial, "жест", false, nextDetail, "учебной кнопки в дереве окна нет");
                return false;
            }

            window.shell.UpdateLayout();
            var aim = window.GestureAimAt(practice);
            var pose = window.GesturePointAt(aim.X, aim.Y);
            if (confirm != null)
            {
                window.DriveGestures(pose, 12);
                window.DriveGestures(confirm(pose), ticks); // кивок, вторая рука или нога
            }
            else
            {
                window.DriveGestures(pose, ticks); // удержание курсора из настройки
            }

            walk.StepFact(PreGameScreen.Tutorial, "жест",
                window.preGame.CurrentScreen == PreGameScreen.Tutorial && window.preGame.CurrentTutorialStep == next,
                nextDetail);
            return true;
        }

        /// <summary>«Танцевать» в стиль; страницы и стили голосом, между стилями возврат
        /// покачиванием (Cancel «Записей» ведёт на «Стиль», PlayerFlow.Screens.cs:36-37).</summary>
        private async Task<bool> RunStylesVoice()
        {
            if (!await OpenStyles())
            {
                return false;
            }

            await walk.Voice("следующая страница", PreGameScreen.Styles, "страница стиля вперёд",
                () => window.preGame.StylesPage == 1);
            await walk.Voice("предыдущая страница", PreGameScreen.Styles, "страница стиля назад",
                () => window.preGame.StylesPage == 0);

            for (var i = 0; i < Styles.Length; i++)
            {
                if (!await walk.Voice(Styles[i], PreGameScreen.Records, "стиль") && !await OpenStyles())
                {
                    return false;
                }

                if (i < Styles.Length - 1 && window.preGame.CurrentScreen == PreGameScreen.Records)
                {
                    await walk.GestureShake(PreGameScreen.Styles, "возврат на «Стиль»");
                }
            }

            return window.preGame.CurrentScreen == PreGameScreen.Records;
        }

        /// <summary>«Танцевать» из меню: открытие стиля и повтор после отказа шага (пункт 5 брифа).</summary>
        private async Task<bool> OpenStyles()
        {
            if (!walk.EnsureMenu())
            {
                return false;
            }

            var dance = walk.RequireButton("Танцевать", PreGameScreen.Menu, "«Танцевать» главного меню");
            return dance != null && await walk.GesturePress(dance, PreGameScreen.Styles, "«Танцевать» главного меню");
        }

        /// <summary>Записи «Локинга»: фильтры голосом, «связка N» по наличию типа на вкладке,
        /// «нет» голосом на «Стиль». Вкладку класса продукт строит только с числом карточек
        /// больше нуля (RecordTabsBuilder.cs): вкладки нет — SKIP «нет данных нужного рода»
        /// (T112z-b1-e, пункт Г; у «Локинга» прогон 236 базовая вкладка пуста), вкладка есть,
        /// а команда не сработала — FAIL (кандидат в дефект продукта).</summary>
        private async Task<bool> RunRecordsVoice()
        {
            var ui = new CatalogUi(window);
            if (window.preGame.CurrentScreen != PreGameScreen.Records
                && window.preGame.CurrentScreen != PreGameScreen.Styles && !await OpenStyles())
            {
                return false; // продолжение невозможно: стиль из меню не открылся
            }

            if (window.preGame.CurrentScreen == PreGameScreen.Records
                && !await walk.GestureShake(PreGameScreen.Styles, "возврат на «Стиль» после стилей"))
            {
                return false;
            }

            if (!await walk.Voice("лок", PreGameScreen.Records, "голос «лок» к записям «Локинга»"))
            {
                return false;
            }

            await walk.VoiceTab(ui, "базовые", RecordTabsBuilder.ClassTabNames[0], "вкладка базовых");
            await walk.VoiceTab(ui, "продвинутые", RecordTabsBuilder.ClassTabNames[1], "вкладка продвинутых");
            await walk.VoiceTab(ui, "полные", RecordTabsBuilder.ClassTabNames[2], "вкладка полных");
            await walk.VoiceTab(ui, "базовые", RecordTabsBuilder.ClassTabNames[0], "возврат на базовые");

            for (var n = 0; n <= 5; n++)
            {
                await VoiceLink(n);
            }

            await walk.Voice("нет", PreGameScreen.Styles, "«нет» с записей на стиль");
            if (window.preGame.CurrentScreen != PreGameScreen.Styles)
            {
                await walk.GestureShake(PreGameScreen.Styles, "возврат на «Стиль» покачиванием");
            }

            return true;
        }

        /// <summary>«связка N» (бриф T112z-b1-b, пункт 2): фикстура подаётся всегда; тип есть
        /// на вкладке базовых — карточка открывается и закрывается покачиванием; типа нет —
        /// шаг SKIP «тип N на вкладке нет», а не OK (клетка-выбор Record.OpenType, T111f11a);
        /// команда всё же сменила экран — возврат покачиванием, следующие связки не с чужого места
        /// (заметка 4 review-t112zb1b).</summary>
        private async Task VoiceLink(int n)
        {
            var hasType = window.catalog.Any(e => !e.Full && !e.Advanced
                && e.GenreCode == window.preGame.CurrentGenre && e.TypeNo == n.ToString(inv));
            if (hasType)
            {
                var opened = await walk.Voice("связка " + LinkWords[n], PreGameScreen.Record,
                    "«связка " + n.ToString(inv) + "» открывает карточку");
                if (opened)
                {
                    await walk.GestureShake(PreGameScreen.Records, "возврат с карточки");
                }

                return;
            }

            var movedTo = await walk.VoiceSkip("связка " + LinkWords[n], PreGameScreen.Records,
                "тип " + n.ToString(inv) + " на вкладке нет");
            if (movedTo != null && movedTo != PreGameScreen.Records)
            {
                await walk.GestureShake(PreGameScreen.Records, "возврат с неожиданной карточки после SKIP");
            }
        }

        private static readonly string[] LinkWords = { "ноль", "один", "два", "три", "четыре", "пять" };

    }
}
