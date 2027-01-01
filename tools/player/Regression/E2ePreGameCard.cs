// Regression/E2ePreGameCard.cs — часть «до игры» набора e2e: карточка записи и показ
// (T112z-b1): «лок» голосом к записям «Локинга», карточка жестом, скорость и ракурсы
// голосом (S92, S93; образец PreGameVoiceSpeedAngleRegression), «Ракурс ›» и «Ракурсы ›»
// жестом, «назад» голосом, «старт» голосом в предложение показа, «Посмотреть» жестом и
// остановка показа позой остановки (образец UiPreviewStopRegression.cs:60-64).
using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Threading.Tasks;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Сегмент «карточка записи и показ» набора e2e: скорость, «ракурс N»,
    /// «два/один ракурс», экраны Camera и Views, предложение показа и «Показ закончен».</summary>
    internal sealed class E2ePreGameCard
    {
        private static readonly string[] Angles =
        {
            "ракурс один", "ракурс два", "ракурс три", "ракурс четыре", "ракурс пять",
            "ракурс шесть", "ракурс семь", "ракурс восемь", "ракурс девять",
            "ракурс спереди", "ракурс сзади", "ракурс слева", "ракурс справа",
        };

        private static readonly int[] AngleNumbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 1, 5, 7, 3 };

        private readonly MainWindow window;
        private readonly E2eWalk walk;
        private readonly CultureInfo inv;

        public E2ePreGameCard(MainWindow window, E2eWalk walk, CultureInfo inv)
        {
            this.window = window;
            this.walk = walk;
            this.inv = inv;
        }

        public async Task<bool> Run()
        {
            // первый шаг сегмента: сцена в среде соответствует режиму входа (T112z-b1-e-f,
            // пункт 1): соло демо-ритуал входа ведёт сцену (LoginSoloStep.cs:146-149,
            // SceneCheckFeature.cs:100-115, S111) — HasScene истинно законно; вдвоём ритуал
            // сцену не ведёт, после снятия подмены сегмента сцены её нет. Отказ различает
            // «подмена не снята» и «состояние среды не соответствует режиму»; в соло подмена
            // не выполняется (сцену ставит ритуал входа), «подмена не снята» там недостижима
            // — причина отказа соло всегда «состояние среды не соответствует режиму»
            // (T112z-b1-e-g, пункт 4-в), текст «подмена не снята» печатается только когда
            // подмена осталась (RestoreScene сбрасывает признак при снятии, пункт 4-б);
            // член тот же, что читает продукт (HasScene => SceneKnown,
            // PreGameChrome.SceneParams.cs:158)
            var sceneSet = window.preGame.HasScene;
            var solo = window.opts.Players != 2;
            var sceneMatches = sceneSet == solo;
            walk.StepFact(PreGameScreen.Menu, "среда", sceneMatches,
                "сцена в среде: " + (sceneSet ? "есть" : "нет") + ", режим " + (solo ? "соло" : "вдвоём"),
                sceneMatches ? null
                    : sceneSet && !solo && walk.SceneSubstituted ? "подмена не снята" : "состояние среды не соответствует режиму");
            if (!walk.EnsureMenu())
            {
                return false; // SKIP «нет пути в меню» печатает EnsureMenu (T112z-b1-e, пункт Б)
            }

            if (!await OpenCard())
            {
                return false;
            }

            await RunVoice();
            return await RunViewsAndPreview();
        }

        /// <summary>«Танцевать», «лок» голосом, карточка записи сочетания помощником E2eComboCard
        /// (вкладка класса и страницы «Записей», как у пользователя; T112z-b1-e-h, пункты 2 и 6):
        /// чужая запись под подписью «карточка записи жестом» не открывается, карточки нет —
        /// отказ помощника (SKIP здесь запрещён). Каталог в среде есть (PrepareE2eRun →
        /// RecordCatalog.LoadGame); записи --seq в каталоге нет только на прямом пути (--seq вне
        /// каталога): загрузка по идентификатору остаётся единственным исключением из запрета
        /// внутренних вызовов (бриф T112z-b1, пункт 2); признак видео — от записи тем же
        /// источником, что у продукта (track.Video, RecordCardLoader.cs:124), не константа
        /// (T112z-b1-e-f, пункт 2).</summary>
        private async Task<bool> OpenCard()
        {
            var dance = walk.RequireButton("Танцевать", PreGameScreen.Menu, "«Танцевать» главного меню");
            if (dance == null)
            {
                return false; // FAIL с именем кнопки и экраном печатает RequireButton (пункт 4)
            }

            if (!await walk.GesturePress(dance, PreGameScreen.Styles, "«Танцевать» главного меню"))
            {
                return false;
            }

            if (!await walk.Voice("лок", PreGameScreen.Records, "голос «лок» открывает записи"))
            {
                return false;
            }

            if (window.catalog.All(e => e.Seq != window.opts.Seq))
            {
                window.LoadRecord(window.opts.Seq);
                return walk.StepDirectLoad("загрузка записи по идентификатору", duo: false,
                    window.track?.Video != null);
            }

            var combo = await E2eComboCard.FindAsync(window, walk, inv, "карточка записи жестом");
            if (combo == null)
            {
                return false; // строку отказа с вкладкой, страницами и заголовками печатает помощник
            }

            walk.CardCarry = combo; // карточка сочетания для части «игра» (T112z-b1-e-i, решение 3)
            return await walk.GesturePress(combo.Element, PreGameScreen.Record, "карточка записи жестом");
        }

        /// <summary>Голос на карточке: скорость («медленнее», «быстрее», «обычная скорость»),
        /// «ракурс N» и ориентации, «два ракурса» и «один ракурс» (манифест фикстур).</summary>
        private async Task RunVoice()
        {
            await walk.Voice("медленнее", PreGameScreen.Record, "«медленнее» даёт 0.5",
                () => Math.Abs(window.speedFactor - 0.5) <= 0.01);
            await walk.Voice("быстрее", PreGameScreen.Record, "«быстрее» даёт 1.0",
                () => Math.Abs(window.speedFactor - 1.0) <= 0.01);
            await walk.Voice("быстрее", PreGameScreen.Record, "«быстрее» даёт 1.5",
                () => Math.Abs(window.speedFactor - 1.5) <= 0.01);
            await walk.Voice("обычная скорость", PreGameScreen.Record, "«обычная скорость» даёт 1.0",
                () => Math.Abs(window.speedFactor - 1.0) <= 0.01);

            for (var i = 0; i < Angles.Length; i++)
            {
                var number = AngleNumbers[i];
                await walk.Voice(Angles[i], PreGameScreen.Record, "положение ракурса",
                    () => window.preGame.RecordStatusText.Contains("Ракурс " + number.ToString(inv)));
            }

            // записи манифеста вносит ведущий (data/ вне гита): нет фикстуры — отказ шага,
            // записи в отчёт «Пробелы ввода» (бриф T112z-b1, пункты 3 и 6)
            await walk.Voice("два ракурса", PreGameScreen.Record, "«два ракурса» ставит два",
                () => window.viewsFeature.ViewCount == 2);
            await walk.Voice("один ракурс", PreGameScreen.Record, "«один ракурс» ставит один",
                () => window.viewsFeature.ViewCount == 1);

            // T112z-r5-b, S92 (specs/player/voice-menu.md:39): «медленнее» подаётся на
            // карточке записи до первого «старта»: скорость 0.5 действует на попытку,
            // которая стартует, и проверяется уже в игре (E2eGamePause.cs). Применение
            // ждёт помощник Voice (AwaitAppliedAndYield), фиксированных пауз нет.
            await walk.Voice("медленнее", PreGameScreen.Record, "«медленнее» даёт 0.5 перед «стартом»",
                () => Math.Abs(window.speedFactor - 0.5) <= 0.01);
        }

        /// <summary>«Ракурс ›» и «Ракурсы ›» жестом, «назад» голосом, «старт» голосом в
        /// предложение показа, ответ на предложение («Посмотреть» для сочетаний --views 1,
        /// «Сразу танцевать» для --views 2 — T112z-b1-e-i, решение 3), остановка позой,
        /// «К трекам» с итога показа.</summary>
        private async Task<bool> RunViewsAndPreview()
        {
            await walk.GesturePressButton("Ракурс ›", PreGameScreen.Camera, "«Ракурс ›» открывает экран положений");
            if (window.preGame.CurrentScreen == PreGameScreen.Camera)
            {
                // «Ракурсы ›» стоит на второй странице «Ракурса» (положения 6-9 и кнопка,
                // PreGameChrome.Camera.cs:117, :146); страницы листает голос «следующая
                // страница» — фраза листания словаря (PageNext, VoicePhraseTable.cs, T110x2a);
                // «дальше» в словаре — вариант «продолжить» (Resume), страниц не листает
                if (walk.Button("Ракурсы ›") == null
                    && !await walk.Voice("следующая страница", PreGameScreen.Camera, "страница «Ракурса» вперёд",
                        () => walk.Button("Ракурсы ›") != null))
                {
                    return false; // отказ с именем шага печатает Voice (замечание 11 review-t112zb1eh)
                }

                await walk.GesturePressButton("Ракурсы ›", PreGameScreen.Views, "«Ракурсы ›» открывает ракурсы эталона");
            }

            await walk.Voice("назад", PreGameScreen.Camera, "«назад» с ракурсов эталона");
            if (window.preGame.CurrentScreen == PreGameScreen.Camera)
            {
                await walk.GestureShake(PreGameScreen.Record, "покачивание с положений на карточку");
            }

            // «старт» подаётся только при открытом экране карточки (T112z-b1-e-i, решение 2):
            // факт экрана, а не тишина; покачивание карточку не открыло — отказ без подачи
            var cardOpen = window.preGame.CurrentScreen == PreGameScreen.Record;
            walk.StepFact(PreGameScreen.Record, "жест", cardOpen, "карточка записи открыта перед «стартом»",
                cardOpen ? null : "покачивание не открыло карточку");
            if (!cardOpen)
            {
                walk.EnsureMenu();
                return false;
            }

            var started = await walk.Voice("старт", PreGameScreen.PreviewOffer, "«старт» открывает предложение показа");
            if (!started)
            {
                walk.EnsureMenu();
                return false;
            }

            if (window.opts.Views == 2)
            {
                // ответ «Сразу танцевать» (T112z-b1-e-i, решение 3): сочетания --views 2 идут
                // с предложения прямо в ожидание начальной позы, показ пропускают; попытку
                // продолжает часть «игра» с открытой карточкой (walk.CardCarry)
                window.startGateSessionDemo = true;
                walk.Say("e2e: подмена среды: суррогат сессии: ожидание начальной позы открывается без сенсора (T109zg)");
                var now = walk.RequireButton("Сразу танцевать", PreGameScreen.PreviewOffer, "«Сразу танцевать» предложения");
                // строку шага печатает GesturePressGame (E2eGameWalk.cs:85), второй строки нет
                var gate = now != null && await walk.GesturePressGame(now, "start-gate",
                    "«Сразу танцевать» предложения: ожидание начальной позы",
                    () => window.startGate && window.paused, 5.0, "суррогат сессии (сенсора нет)");
                if (!gate)
                {
                    window.startGateSessionDemo = false;
                    walk.EnsureMenu();
                    return false;
                }

                walk.SkipFact(PreGameScreen.PreviewOffer, "жест", "показ пропущен: попытка начата с предложения",
                    "«Посмотреть»: показ идёт");
                walk.SkipFact(PreGameScreen.PreviewOffer, "жест", "показ пропущен: попытка начата с предложения",
                    "поза остановки остановила показ");
                walk.SkipFact(PreGameScreen.PreviewOffer, "жест", "показ пропущен: попытка начата с предложения",
                    "«к трекам» голосом с «Показа закончен»");
                return true; // попытка открыта: часть «игра» продолжает её с walk.CardCarry
            }

            var watch = walk.Button("Посмотреть");
            if (watch == null)
            {
                walk.StepFact(PreGameScreen.PreviewOffer, "жест", false, "кнопки «Посмотреть» нет");
                walk.EnsureMenu();
                return false;
            }

            window.shell.UpdateLayout();
            var aim = window.GestureAimAt(watch);
            var pose = window.GesturePointAt(aim.X, aim.Y);
            window.DriveGestures(pose, 30);
            window.DriveGestures(MainWindow.WithHeadShift(pose, 0.0, -0.10), 3);
            var playing = await MainWindow.WaitFor(() => window.stage == Stage.Play && window.previewMode && !window.paused,
                TimeSpan.FromSeconds(5));
            walk.StepFact(PreGameScreen.PreviewOffer, "жест", playing, "«Посмотреть»: показ идёт");

            window.stopPoseDemoFrame = StopPoseDemo.Pose(); // поза остановки завершает показ (T109o2)
            var done = await MainWindow.WaitFor(() => !window.previewMode
                && window.preGame.CurrentScreen == PreGameScreen.PreviewDone, TimeSpan.FromSeconds(5));
            window.stopPoseDemoFrame = null;
            walk.StepFact(PreGameScreen.PreviewDone, "жест", done, "поза остановки остановила показ");

            if (done)
            {
                // «к трекам» голосом с «Показа закончен» (бриф T112z-b1-b, пункт 8): шагом
                // жестом «К трекам» перед ним не пользуемся; продукт не принимает команду
                // вне игры — отказ, ожидаемый кандидат в дефекты, путь не обходится
                await walk.Voice("к трекам", PreGameScreen.Menu, "«к трекам» голосом с «Показа закончен»");
            }

            walk.EnsureMenu();
            return true;
        }
    }
}
