// Regression/DuoRegression.cs — автоматическая проверка duo (RunDuoRegression).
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

        /// <summary>
        /// Регрессионный сценарий входа вдвоём (specs/player/trial-duel.md, раздел 4, T107c,
        /// T107c2, --regress duo, один запуск окна): окно стартует на демо-входе вдвоём (без
        /// сенсора) — до конца счёта у строк мест кнопок нет; после двух завершённых счётов
        /// «Играть вдвоём» входит в библиотеку с duo и двумя именами в шапке; переключатель
        /// игроков меняет playersCount; «Войти одному» входит одним; одиночный демо-вход
        /// пустых строк и duo ложного не даёт; правый без совпадения — «выберите профиль»,
        /// «Выбрать профиль» и «Новый профиль», созданный профиль закрепляется за местом;
        /// правый с предложением — «Это я» открывает «Играть вдвоём»; «Выбрать профиль» с
        /// «Назад» возвращает на вход вдвоём с сохранёнными строками, выбор «Гость» закрепляет
        /// его за правым местом; рамка сцены входа вдвоём целиком внутри колонки сцены.
        /// Попытка вдвоём: счётчики с нуля, стороны по местам, оценки через 6 секунд
        /// различаются не меньше чем на 3 п.п.; игровой экран на три части (T107e): ширины
        /// колонок DuoLayout равны и в сумме дают ширину области, над зонами имена и
        /// различающиеся проценты; итог двумя колонками; история двух профилей; в одиночной
        /// попытке боковых зон нет; на записи без видео (gLO_sFM_cAll_d14_mLO1_ch09) обе зоны
        /// на месте, в центре призрак эталона.
        /// Хранилище профилей сценария — во временном каталоге. Каждый шаг пишет в лог
        /// data/preview/trial-regress-duo.log; вердикт — в последней строке RESULT и статусе.
        /// </summary>
        private async Task RunDuoRegression()
        {
            var inv = CultureInfo.InvariantCulture;
            var log = new RegressionLog(RepoPath("data/preview/trial-regress-duo.log"), TimeSpan.FromMinutes(10), () => Environment.Exit(0));
            var failures = new List<string>();
            void Say(string line) => log.Say(line);
            void Assert(bool ok, string name, string detail)
            {
                log.StepName = name;
                Say("ASSERT " + name + ": " + (ok ? "PASS" : "FAIL") + " (" + detail + ")");
                if (!ok)
                {
                    failures.Add(name + " (" + detail + ")");
                }
            }

            ApplyTuning(TuningSettings.Default); // страховка от грязного демо-файла настроек: прогон начинается с умолчания (T110ae4)
            bool HasText(DependencyObject rootObject, string needle) // по образцу регрессии pregame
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

            Say("regress duo: старт (seq=" + opts.Seq + ", no-sensor=" + opts.NoSensor + ", players="
                + opts.Players.ToString(inv) + ")");

            // хранилище для сценария — во временном каталоге (T107c2): входы сценария пишут
            // SaveProfiles, рабочий файл профилей и data/preview не трогаются
            profilesPath = Path.Combine(Path.GetTempPath(), "player_trial_regress_duo", "profiles.json");
            Directory.CreateDirectory(Path.GetDirectoryName(profilesPath)!);
            if (File.Exists(profilesPath))
            {
                File.Delete(profilesPath);
            }

            profiles = DemoProfiles.Build(withDemo: false, demoCurrent: false);
            appliedProfileId = profiles.CurrentId;
            preGame.SetProfiles(profiles);
            try
            {
                var step = 1.0 / 30.0;

                // Новые шаги T110z1 (trial-duel-change, S13-S16): вопрос «Играем вдвоём?» на
                // одиночном входе с двумя людьми в кадре; вход вдвоём только после явного «да».
                // Демо-вход с зацепкой LoginDemoPeople: число людей на входе подменено двойкой,
                // тики входа идут как в живом окне (UpdateLoginMode + StepRitual, шаг 0,04 с).
                duoLoginDemo = false;
                SwitchLoginMode(toDuo: false); // старт новых шагов из одиночного входа: отказ и вопрос сброшены
                LoginDemoPeople = 2;
                void DuoTick(int ticks) // тик окна: UpdateRitual с фиксированным шагом 0,04 с (T110v)
                {
                    for (var i = 0; i < ticks; i++)
                    {
                        ritualLastTickUtc = DateTime.UtcNow.AddMilliseconds(-40.0);
                        UpdateRitual();
                    }
                }

                // 1 (T110z1): двое в кадре без ответа — вход остаётся одиночным, вопрос показан,
                // строк места нет (S14: без ответа ничего не переключается)
                DuoTick(60);
                shell.UpdateLayout();
                Say("шаг=двое-без-ответа duoMode=" + preGame.LoginDuoMode
                    + " offer=" + preGame.LoginDuoConfirmOffer
                    + " left=" + preGame.LoginDuoLeftLine + " right=" + preGame.LoginDuoRightLine);
                Assert(!preGame.LoginDuoMode && preGame.LoginDuoConfirmOffer
                        && preGame.LoginDuoLeftLine.Length == 0 && preGame.LoginDuoRightLine.Length == 0,
                    "двое в кадре без ответа: вход остаётся одиночным",
                    "duoMode=" + preGame.LoginDuoMode + ", offer=" + preGame.LoginDuoConfirmOffer
                    + ", left=" + preGame.LoginDuoLeftLine + ", right=" + preGame.LoginDuoRightLine);

                // 2 (T110z1): на входе показан вопрос «Играем вдвоём?» — заголовок и подсказка
                // точные, кнопки «Да, вдвоём» и «Нет, один» видны, ответ «да» и «нет» задан,
                // экран входа помещается в площадь (S16)
                shell.UpdateLayout();
                Say("шаг=вопрос heading=«" + preGame.LoginDuoConfirmHeading + "» note=«"
                    + preGame.LoginDuoConfirmNote + "» yes=" + (preGame.LoginDuoConfirmButton != null)
                    + " no=" + (preGame.LoginDuoDeclineButton != null));
                Assert(preGame.LoginDuoConfirmHeading == "В кадре двое. Играем вдвоём?"
                        && preGame.LoginDuoConfirmNote == "Кивните — да, покачайте головой — нет. Поодиношке — пусть второй выйдет из кадра",
                    "на входе показан вопрос «Играем вдвоём?» с заголовком и подсказкой",
                    "heading=«" + preGame.LoginDuoConfirmHeading + "», note=«"
                    + preGame.LoginDuoConfirmNote + "»");
                Assert(preGame.LoginDuoConfirmButton != null && preGame.LoginDuoDeclineButton != null
                        && preGame.HeadAnswer.Yes != null && preGame.HeadAnswer.No != null,
                    "у вопроса видны «Да, вдвоём» и «Нет, один», ответ «да» и «нет» задан",
                    "yes=" + (preGame.LoginDuoConfirmButton != null) + ", no=" + (preGame.LoginDuoDeclineButton != null)
                    + ", head=" + (preGame.HeadAnswer.Yes != null) + "/" + (preGame.HeadAnswer.No != null));
                var (confirmAreaW, confirmAreaH, _) = PlayArea.Layout(playAreaHost.ActualWidth, playAreaHost.ActualHeight);
                shell.UpdateLayout();
                Assert(preGame.Root.ActualWidth <= confirmAreaW + 0.5 && preGame.Root.ActualHeight <= confirmAreaH + 0.5,
                    "вход с вопросом помещается в площадь",
                    "root=" + preGame.Root.ActualWidth.ToString("0", inv) + "x"
                    + preGame.Root.ActualHeight.ToString("0", inv) + ", площадь="
                    + confirmAreaW.ToString("0", inv) + "x" + confirmAreaH.ToString("0", inv));

                // 3 (T110z1): голос «да» на вопросе включает вход вдвоём (S84, S87): тот же
                // прямой путь OnVoiceCommand, что в регрессии pregame на экранах-вопросах;
                // AnswerHead сам различает экраны-вопросы
                OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
                var duoStarted = await WaitFor(() => preGame.LoginDuoMode, TimeSpan.FromSeconds(3));
                Assert(duoStarted && !preGame.LoginDuoConfirmOffer,
                    "голос «да» на вопросе включает вход вдвоём",
                    "duoMode=" + preGame.LoginDuoMode + ", offer=" + preGame.LoginDuoConfirmOffer);

                // 4 (T110z1): голос «нет» закрывает вопрос, вход остаётся одиночным (S13): шаг
                // начинается с возврата в одиночный вход, отказ запоминается, ещё тридцать тиков
                // вопрос не возвращается, экрану передана подсказка про двоих
                SwitchLoginMode(toDuo: false);
                DuoTick(1); // вопрос снова показан: двое в кадре, отказа нет
                shell.UpdateLayout();
                OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
                await WaitFor(() => !preGame.LoginDuoConfirmOffer, TimeSpan.FromSeconds(3));

                DuoTick(30); // ещё тридцать тиков: вопрос не возвращается, пока в кадре двое (S13)
                shell.UpdateLayout();
                Assert(!preGame.LoginDuoConfirmOffer && !preGame.LoginDuoMode
                        && HasText(preGame.Root, "В кадре двое, пусть останется один"),
                    "голос «нет» закрывает вопрос, вход остаётся одиночным",
                    "offer=" + preGame.LoginDuoConfirmOffer + ", duoMode=" + preGame.LoginDuoMode
                    + ", подсказка=" + HasText(preGame.Root, "В кадре двое, пусть останется один"));

                // 5 (T110z1): второй вышел из кадра — вопрос закрылся сам (S14)
                LoginDemoPeople = 1;
                DuoTick(2);
                Say("шаг=второй-вышел offer=" + preGame.LoginDuoConfirmOffer);
                Assert(!preGame.LoginDuoConfirmOffer && !preGame.LoginDuoMode,
                    "второй вышел из кадра — вопрос закрылся сам",
                    "offer=" + preGame.LoginDuoConfirmOffer + ", duoMode=" + preGame.LoginDuoMode);

                // 6 (T110z1): снова двое — вопрос показан снова (S14)
                LoginDemoPeople = 2;
                DuoTick(2);
                Say("шаг=снова-двое offer=" + preGame.LoginDuoConfirmOffer);
                Assert(preGame.LoginDuoConfirmOffer && !preGame.LoginDuoMode,
                    "снова двое — вопрос показан снова",
                    "offer=" + preGame.LoginDuoConfirmOffer + ", duoMode=" + preGame.LoginDuoMode);

                // 7 (T110z1): кивок на вопросе включает вход вдвоём (S15) — тем же способом, каким
                // pregame подаёт кивок на входе без курсора: демо-поза со сдвигом головы (S121)
                gestures.Reset();
                DriveGestures(GestureDemo.Stance(), 30); // стойка: часы трекера идут, жеста нет
                DriveGestures(WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
                Say("шаг=кивок duoMode=" + preGame.LoginDuoMode + " offer=" + preGame.LoginDuoConfirmOffer);
                Assert(preGame.LoginDuoMode && !preGame.LoginDuoConfirmOffer,
                    "кивок на вопросе включает вход вдвоём",
                    "duoMode=" + preGame.LoginDuoMode + ", offer=" + preGame.LoginDuoConfirmOffer);

                // возврат прежних шагов: демо-вход вдвоём включается как прежде (T107c2)
                LoginDemoPeople = -1;
                duoLoginDemo = true;
                SwitchLoginMode(toDuo: false);

                // 1: на входе вдвоём видны обе строки «Слева:» и «Справа:», у строк мест кнопок
                // нет, рамка сцены входа вдвоём внутри колонки сцены (S1, T107c2)
                await Task.Delay(1000);
                for (var spent = 0.0; spent < 2.0; spent += step)
                {
                    StepRitualDuo(step);
                }

                shell.UpdateLayout();
                Say("шаг=вход left=" + preGame.LoginDuoLeftLine + " right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoLeftLine.StartsWith("Слева:", StringComparison.Ordinal),
                    "на входе видна строка «Слева:»", "left=" + preGame.LoginDuoLeftLine);
                Assert(preGame.LoginDuoRightLine.StartsWith("Справа:", StringComparison.Ordinal),
                    "на входе видна строка «Справа:»", "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoPlayButton == null
                        && preGame.LoginDuoSideButton(0, "Войти одному") == null
                        && preGame.LoginDuoSideButton(1, "Войти одному") == null
                        && preGame.LoginDuoSideButton(0, "Это я") == null
                        && preGame.LoginDuoSideButton(1, "Это я") == null
                        && preGame.LoginDuoSideButton(0, "Выбрать профиль") == null
                        && preGame.LoginDuoSideButton(1, "Выбрать профиль") == null
                        && preGame.LoginDuoSideButton(0, "Новый профиль") == null
                        && preGame.LoginDuoSideButton(1, "Новый профиль") == null,
                    "до конца счёта у строк мест кнопок нет",
                    "left=" + preGame.LoginDuoLeftLine + ", right=" + preGame.LoginDuoRightLine);
                var frameBounds = preGame.LoginDuoSceneFrameBounds;
                Assert(!frameBounds.IsEmpty && frameBounds.Left >= -0.5
                        && frameBounds.Right <= preGame.LoginSceneColumnWidth + 0.5,
                    "рамка сцены входа вдвоём внутри колонки сцены",
                    "frame=" + frameBounds.ToString(inv) + ", columnWidth="
                    + preGame.LoginSceneColumnWidth.ToString("0.0", inv));

                // блок состояния правее сцены и не наезжает на неё (T110g2, S122): прежде рамка
                // простиралась на все три колонки, и блок состояния рисовался поверх сцены
                var stateBounds = preGame.LoginStateBounds;
                Assert(!stateBounds.IsEmpty && !frameBounds.IsEmpty
                        && stateBounds.Left >= frameBounds.Right - 0.5,
                    "блок состояния входа вдвоём правее сцены и не наезжает на неё",
                    "state=" + stateBounds.ToString(inv) + ", frame=" + frameBounds.ToString(inv));

                // строки мест и кнопки входа вдвоём внутри площади (T110g2, S122)
                var duoRowsBounds = preGame.LoginDuoRowsBounds;
                Assert(!duoRowsBounds.IsEmpty && duoRowsBounds.Left >= -0.5 && duoRowsBounds.Top >= -0.5
                        && duoRowsBounds.Right <= preGame.Root.ActualWidth + 0.5
                        && duoRowsBounds.Bottom <= preGame.Root.ActualHeight + 0.5,
                    "строки мест и кнопки входа вдвоём внутри площади",
                    "rows=" + duoRowsBounds.ToString(inv) + ", root="
                    + preGame.Root.ActualWidth.ToString("0", inv) + "x"
                    + preGame.Root.ActualHeight.ToString("0", inv));

                // 2: демо-люди заканчивают счёт — появляется «Играть вдвоём» (S1);
                // граница от констант ритуала (T110v)
                var playVisible = false;
                for (var spent = 0.0; spent < RitualDemoLimitSec && !playVisible; spent += step)
                {
                    StepRitualDuo(step);
                    playVisible = preGame.LoginDuoPlayButton != null;
                }

                Say("шаг=счёт left=" + preGame.LoginDuoLeftLine + " right=" + preGame.LoginDuoRightLine
                    + " play=" + (playVisible ? "видна" : "нет"));
                Assert(playVisible, "после двух завершённых счётов видна кнопка «Играть вдвоём»",
                    "left=" + preGame.LoginDuoLeftLine + ", right=" + preGame.LoginDuoRightLine);

                // 3: «Играть вдвоём» входит в библиотеку с duo и двумя именами в шапке (S2);
                // у «Гость» до входа одна версия мерок (T107c3)
                var guestVersionsBefore = profiles.Profiles.First(p => p.Name == "Гость").Versions.Count;
                preGame.LoginDuoPlayButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=играть-вдвоём duo=" + duo + " screen=" + preGame.CurrentScreen
                    + " plate=" + preGame.ProfilePlateText
                    + " left=" + duoPlayers[0].Name + " right=" + duoPlayers[1].Name
                    + " current=" + (profiles.Current != null ? profiles.Current.Name : "нет"));
                Assert(duo && playersCount == 2 && preGame.CurrentScreen == PreGameScreen.Menu
                        && stage == Stage.PreGame,
                    "«Играть вдвоём» вошёл в главное меню с duo и playersCount 2",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen + ", stage=" + stage);
                Assert(duoPlayers[0].Name == "Аня" && duoPlayers[1].Name == "Гость"
                        && duoPlayers[0].Side == PlayerSide.Left && duoPlayers[1].Side == PlayerSide.Right
                        && duoPlayers[0].ProfileId != null && duoPlayers[1].ProfileId != null
                        && duoPlayers[0].Measures != null && duoPlayers[1].Measures != null,
                    "оба PlayerRun заполнены: Аня слева, Гость справа, с профилями и меркками",
                    "left=" + duoPlayers[0].Name + "/" + duoPlayers[0].Side
                    + ", right=" + duoPlayers[1].Name + "/" + duoPlayers[1].Side);
                Assert(profiles.Current != null && profiles.Current.Name == "Аня",
                    "левый игрок стал текущим в хранилище",
                    "current=" + (profiles.Current != null ? profiles.Current.Name : "нет"));
                Assert(preGame.ProfilePlateText == "Аня и Гость",
                    "шапка называет обоих", "plate=" + preGame.ProfilePlateText);
                var guestAfter = profiles.Profiles.First(p => p.Name == "Гость");
                Assert(guestAfter.Versions.Count == guestVersionsBefore + 1,
                    "мерки правого места дописались версией в «Гость»",
                    "версий у «Гость»=" + guestAfter.Versions.Count.ToString(inv)
                    + " (до: " + guestVersionsBefore.ToString(inv) + ")");

                // 4: карточка записи: цели «Один»/«Вдвоём» видны при duo и меняют playersCount (S3;
                // S145, T109lc)
                OpenRecord(opts.Seq);
                shell.UpdateLayout();
                Say("шаг=карточка один=" + (preGame.PlayersOneButton?.Visibility.ToString() ?? "нет")
                    + ", двое=" + (preGame.PlayersTwoButton?.Visibility.ToString() ?? "нет")
                    + ", screen=" + preGame.CurrentScreen);
                Assert(preGame.PlayersOneButton != null && preGame.PlayersOneButton.Visibility == Visibility.Visible
                        && preGame.PlayersTwoButton != null && preGame.PlayersTwoButton.Visibility == Visibility.Visible,
                    "при duo на карточке видны цели «Один» и «Вдвоём»",
                    "кнопка1=" + (preGame.PlayersOneButton?.Visibility.ToString() ?? "нет")
                    + ", кнопка2=" + (preGame.PlayersTwoButton?.Visibility.ToString() ?? "нет")
                    + ", screen=" + preGame.CurrentScreen);
                preGame.PlayersOneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(playersCount == 1, "«Один» ставит playersCount 1", "playersCount=" + playersCount.ToString(inv));
                preGame.PlayersTwoButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(playersCount == 2, "«Вдвоём» возвращает playersCount 2", "playersCount=" + playersCount.ToString(inv));

                // 4a: карточка при duo умещается в сетку и несёт «Ракурс ›» (S145, T109lc); проверка
                // ширины ряда 240 ушла с прежним рядом «Игроки и ракурс» (раздел 13, T108c)
                shell.UpdateLayout();
                Say("шаг=карточка-ракурс кнопка=" + (preGame.RecordCameraButton != null ? "есть" : "нет"));
                Assert(preGame.RecordCameraButton != null && preGame.RecordCameraButton.Visibility == Visibility.Visible,
                    "на карточке при duo есть кнопка «Ракурс ›»",
                    "кнопка=" + (preGame.RecordCameraButton != null ? preGame.RecordCameraButton.Visibility.ToString() : "нет"));

                // 5: «Войти одному» — одиночный вход, целей «Один»/«Вдвоём» на карточке нет (S11;
                // содержание trial-duel остаётся: переключатель виден только при duo, S145, T109lc)
                ShowLogin();
                for (var spent = 0.0; spent < 1.0; spent += step)
                {
                    StepRitualDuo(step);
                }

                shell.UpdateLayout();
                preGame.LoginDuoLeftSoloButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=войти-одному duo=" + duo + " screen=" + preGame.CurrentScreen);
                Assert(!duo && playersCount == 1 && preGame.CurrentScreen == PreGameScreen.Menu,
                    "«Войти одному» вошёл одним: duo ложно, главное меню открыто",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);
                OpenRecord(opts.Seq);
                shell.UpdateLayout();
                Assert(preGame.PlayersOneButton == null && preGame.PlayersTwoButton == null,
                    "после входа одного целей «Один»/«Вдвоём» на карточке нет (ряда нет, T110y2)",
                    "кнопка1=" + (preGame.PlayersOneButton?.Visibility.ToString() ?? "нет")
                    + ", кнопка2=" + (preGame.PlayersTwoButton?.Visibility.ToString() ?? "нет"));

                // 6: одиночный демо-вход (ritualDemo без duoLoginDemo): строки «Слева» пустые,
                // duo ложно, вход ведёт одиночный путь (S11, T107c2)
                duoLoginDemo = false;
                SwitchLoginMode(toDuo: false);
                ritualLastTickUtc = DateTime.UtcNow.AddMilliseconds(-40.0);
                UpdateRitual(); // как тик окна: демо без вдвоём — вход ведёт одиночный путь
                Say("шаг=демо-вход-один left=" + preGame.LoginDuoLeftLine + " duo=" + duo
                    + " duoMode=" + preGame.LoginDuoMode);
                Assert(!duo && !preGame.LoginDuoMode && preGame.LoginDuoLeftLine.Length == 0,
                    "одиночный демо-вход даёт пустые строки «Слева» и duo ложно",
                    "left=" + preGame.LoginDuoLeftLine + ", duo=" + duo
                    + ", duoMode=" + preGame.LoginDuoMode);
                duoLoginDemo = true;

                // 7: правый без совпадения (T107c2): строка «выберите профиль», у правого кнопки
                // «Выбрать профиль» и «Новый профиль», у левого «Войти одному», «Играть вдвоём» нет
                duoDemoMatchKind = DuoDemoMatchKind.RightNoMatch;
                ShowLogin();
                var bothFinished = false;
                for (var spent = 0.0; spent < RitualDemoLimitSec && !bothFinished; spent += step)
                {
                    StepRitualDuo(step);
                    bothFinished = duoRitualFinished[0] && duoRitualFinished[1];
                }

                shell.UpdateLayout();
                Say("шаг=правый-без-совпадения left=" + preGame.LoginDuoLeftLine + " right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoRightLine.StartsWith("Справа: выберите профиль", StringComparison.Ordinal),
                    "правый без совпадения: строка начинается с «Справа: выберите профиль»",
                    "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoSideButton(1, "Выбрать профиль") != null
                        && preGame.LoginDuoSideButton(1, "Новый профиль") != null,
                    "у правого места есть «Выбрать профиль» и «Новый профиль»",
                    "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoSideButton(0, "Войти одному") != null,
                    "у левого места есть «Войти одному»", "left=" + preGame.LoginDuoLeftLine);
                Assert(preGame.LoginDuoPlayButton == null,
                    "«Играть вдвоём» без профиля правого места нет",
                    "right=" + preGame.LoginDuoRightLine);

                // 8: «Новый профиль» правого: «Отмена» карточки возвращает на вход вдвоём без
                // изменений (T107c3), повторное открытие и «Сохранить» — профиль в списке
                // хранилища, текущим не стал, место получает профиль, «Играть вдвоём» появилась (T107c2)
                preGame.LoginDuoSideButton(1, "Новый профиль")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Say("шаг=новый-профиля screen=" + preGame.CurrentScreen);
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                    "«Новый профиль» правого открыл экран «Изменить»", "screen=" + preGame.CurrentScreen);
                var rightLineBeforeCard = preGame.LoginDuoRightLine;
                (preGame.ProfileCancelButtonElement as Button)?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Say("шаг=отмена-карточки screen=" + preGame.CurrentScreen + " duoMode=" + preGame.LoginDuoMode
                    + " right=" + preGame.LoginDuoRightLine);
                Assert(preGame.CurrentScreen == PreGameScreen.Login && preGame.LoginDuoMode
                        && preGame.LoginDuoRightLine == rightLineBeforeCard,
                    "«Отмена» карточки создания вернула на вход вдвоём без изменений",
                    "screen=" + preGame.CurrentScreen + ", duoMode=" + preGame.LoginDuoMode
                    + ", right=" + preGame.LoginDuoRightLine + " (до: " + rightLineBeforeCard + ")");
                preGame.LoginDuoSideButton(1, "Новый профиль")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileEdit,
                    "повторное «Новый профиль» снова открыло «Изменить»", "screen=" + preGame.CurrentScreen);
                CreateProfile("Тест", "#7FD3FF"); // как «Сохранить» карточки (образец — регрессия pregame)
                shell.UpdateLayout();
                Say("шаг=создан-тест current=" + (profiles.Current != null ? profiles.Current.Name : "нет")
                    + " right=" + preGame.LoginDuoRightLine
                    + " play=" + (preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
                Assert(profiles.Profiles.Any(p => p.Name == "Тест")
                        && profiles.Current != null && profiles.Current.Name == "Аня",
                    "«Новый профиль» правого попал в список, текущим не стал",
                    "тест=" + (profiles.Profiles.Any(p => p.Name == "Тест") ? "есть" : "нет")
                    + ", current=" + (profiles.Current != null ? profiles.Current.Name : "нет"));
                Assert(preGame.CurrentScreen == PreGameScreen.Login && preGame.LoginDuoMode,
                    "«Новый профиль» правого вернул на вход вдвоём",
                    "screen=" + preGame.CurrentScreen + ", duoMode=" + preGame.LoginDuoMode);
                Assert(preGame.LoginDuoRightLine == "Справа: Тест",
                    "созданный профиль закрепился за правым местом",
                    "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoPlayButton != null,
                    "после закрепления профиля правого «Играть вдвоём» появилась",
                    "right=" + preGame.LoginDuoRightLine);

                // 9: правый с предложением (T107c2): строка «похоже, вы …», есть «Это я»,
                // после нажатия «Играть вдвоём» появилась
                duoDemoMatchKind = DuoDemoMatchKind.RightSuggest;
                ShowLogin();
                bothFinished = false;
                for (var spent = 0.0; spent < RitualDemoLimitSec && !bothFinished; spent += step)
                {
                    StepRitualDuo(step);
                    bothFinished = duoRitualFinished[0] && duoRitualFinished[1];
                }

                shell.UpdateLayout();
                Say("шаг=правый-с-предложением right=" + preGame.LoginDuoRightLine
                    + " play=" + (preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
                Assert(preGame.LoginDuoRightLine.StartsWith("Справа: похоже, вы", StringComparison.Ordinal),
                    "правый с предложением: строка начинается с «Справа: похоже, вы»",
                    "right=" + preGame.LoginDuoRightLine);
                var me = preGame.LoginDuoSideButton(1, "Это я");
                Assert(me != null, "у правого места есть «Это я»", "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoPlayButton == null,
                    "до «Это я» кнопки «Играть вдвоём» нет", "right=" + preGame.LoginDuoRightLine);
                me?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert(preGame.LoginDuoPlayButton != null,
                    "после «Это я» кнопка «Играть вдвоём» появилась",
                    "right=" + preGame.LoginDuoRightLine);

                // 10: «Выбрать профиль» правого (T107c2): «Назад» с экрана профилей возвращает
                // на вход вдвоём с сохранёнными строками; выбор «Гость» закрепляет его за правым местом
                duoDemoMatchKind = DuoDemoMatchKind.RightNoMatch;
                ShowLogin();
                bothFinished = false;
                for (var spent = 0.0; spent < RitualDemoLimitSec && !bothFinished; spent += step)
                {
                    StepRitualDuo(step);
                    bothFinished = duoRitualFinished[0] && duoRitualFinished[1];
                }

                shell.UpdateLayout();
                preGame.LoginDuoSideButton(1, "Выбрать профиль")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Profiles,
                    "«Выбрать профиль» правого открыл «Кто играет»", "screen=" + preGame.CurrentScreen);
                var rightLineBefore = preGame.LoginDuoRightLine;
                var profilesBack = FindButtonByText(preGame.GestureRoot!, "‹ Назад"); // шапка, экран возврата вход
                Assert(profilesBack != null, "«‹ Назад» шапки найдена на «Кто играет»",
                    "screen=" + preGame.CurrentScreen);
                profilesBack!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=назад screen=" + preGame.CurrentScreen + " right=" + preGame.LoginDuoRightLine);
                Assert(preGame.CurrentScreen == PreGameScreen.Login && preGame.LoginDuoMode
                        && preGame.LoginDuoRightLine == rightLineBefore,
                    "«Назад» с экрана профилей вернул на вход вдвоём с сохранёнными строками",
                    "screen=" + preGame.CurrentScreen + ", duoMode=" + preGame.LoginDuoMode
                    + ", right=" + preGame.LoginDuoRightLine + " (до: " + rightLineBefore + ")");
                preGame.LoginDuoSideButton(1, "Выбрать профиль")?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                SelectProfile(profiles.Profiles.First(p => p.Name == "Гость").Id); // как клик «Выбрать» (образец — pregame)
                shell.UpdateLayout();
                Say("шаг=выбран-гость right=" + preGame.LoginDuoRightLine
                    + " play=" + (preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
                Assert(preGame.LoginDuoRightLine == "Справа: Гость",
                    "выбранный «Гость» закрепился за правым местом",
                    "right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoPlayButton != null,
                    "с профилями обоих мест «Играть вдвоём» появилась",
                    "right=" + preGame.LoginDuoRightLine);

                // --- Новые шаги T110aa (trial-login-no-mouse-change, S17-S27): ответ головой
                // за своё место и голосом. Состояния мест шаги ставят так же, как прежние
                // шаги 7-10: duoDemoMatchKind и прогон счёта. Кивок и покачивание места
                // подаются зацепкой DriveDuoHead с позами GestureDemo.Stance() и сдвигом
                // головы (как в шаге 7 T110z1): 30 тиков стойки ставят базу и остужают
                // кулдаун трекера, 3 тика с головой на 10 см ниже — кивок, по 9 тиков в
                // стороны — покачивание; шаг тика 1/30 с, как у DriveGestures.
                void DuoCount(DuoDemoMatchKind kind) // счёт мест до конца обоих (образец — шаги 7-10)
                {
                    duoDemoMatchKind = kind;
                    ShowLogin();
                    bothFinished = false;
                    for (var spent = 0.0; spent < RitualDemoLimitSec && !bothFinished; spent += step)
                    {
                        StepRitualDuo(step);
                        bothFinished = duoRitualFinished[0] && duoRitualFinished[1];
                    }

                    shell.UpdateLayout();
                }

                void DuoNod(int side) // кивок места: стойка ставит базу, голова на 10 см ниже — кивок
                {
                    DriveDuoHead(side, GestureDemo.Stance(), 30);
                    DriveDuoHead(side, WithHeadShift(GestureDemo.Stance(), 0.0, -0.10), 3);
                }

                void DuoShake(int side) // покачивание места: стойка ставит базу, в стороны по 10 см
                {
                    DriveDuoHead(side, GestureDemo.Stance(), 30);
                    DriveDuoHead(side, GestureDemo.Shake(0.10), 9);
                    DriveDuoHead(side, GestureDemo.Shake(-0.10), 9);
                }

                // T110aa-1 (S23): на входе вдвоём задан ответ голосом «да» и «нет»; здесь оба
                // места готовы после прежнего шага 10, голос «нет» ничего не делает (закончены оба)
                Assert(preGame.HeadAnswer.Yes != null && preGame.HeadAnswer.No != null,
                    "на входе вдвоём задан ответ голосом: «да» и «нет»",
                    "head=" + (preGame.HeadAnswer.Yes != null) + "/" + (preGame.HeadAnswer.No != null));
                OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Login && preGame.LoginDuoMode
                        && preGame.LoginDuoPlayButton != null,
                    "голос «нет» при двух готовых местах ничего не делает",
                    "screen=" + preGame.CurrentScreen + ", duoMode=" + preGame.LoginDuoMode
                    + ", play=" + (preGame.LoginDuoPlayButton != null));

                // T110aa-2 (S19): кивок правого места с предложением подтверждает «Это я»
                DuoCount(DuoDemoMatchKind.RightSuggest);
                Assert(preGame.LoginDuoSideButton(1, "Это я") != null && preGame.LoginDuoPlayButton == null,
                    "правое место с предложением до кивка: «Это я» есть, «Играть вдвоём» нет",
                    "right=" + preGame.LoginDuoRightLine + ", play=" + (preGame.LoginDuoPlayButton != null));
                DuoNod(1);
                Say("шаг=кивок-предложение right=" + preGame.LoginDuoRightLine
                    + " play=" + (preGame.LoginDuoPlayButton != null ? "видна" : "нет"));
                Assert(preGame.LoginDuoPlayButton != null,
                    "кивок места с предложением подтверждает «Это я»",
                    "right=" + preGame.LoginDuoRightLine + ", play=" + (preGame.LoginDuoPlayButton != null));

                // T110aa-3 (S19): покачивание места с предложением открывает выбор профиля этого места
                DuoCount(DuoDemoMatchKind.RightSuggest);
                DuoShake(1);
                Assert(preGame.CurrentScreen == PreGameScreen.Profiles && duoSlotChoosing == 1,
                    "покачивание места с предложением открывает выбор профиля для этого места",
                    "screen=" + preGame.CurrentScreen + ", choosing=" + duoSlotChoosing?.ToString(inv));
                CloseProfiles(); // как «‹ Назад»: возврат на вход вдвоём (T107c2)

                // T110aa-4 (S20): кивок места без совпадения открывает создание профиля этого места
                DuoCount(DuoDemoMatchKind.RightNoMatch);
                DuoNod(1);
                Assert(preGame.CurrentScreen == PreGameScreen.ProfileEdit && duoSlotCreating == 1,
                    "кивок места без совпадения открывает создание профиля для этого места",
                    "screen=" + preGame.CurrentScreen + ", creating=" + duoSlotCreating?.ToString(inv));
                (preGame.ProfileCancelButtonElement as Button)?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                shell.UpdateLayout();

                // T110aa-5 (S20): покачивание места без совпадения открывает выбор профиля
                Assert(preGame.CurrentScreen == PreGameScreen.Login && preGame.LoginDuoMode,
                    "«Отмена» карточки вернула на вход вдвоём, правое место без совпадения",
                    "screen=" + preGame.CurrentScreen + ", right=" + preGame.LoginDuoRightLine);
                DuoShake(1);
                Assert(preGame.CurrentScreen == PreGameScreen.Profiles && duoSlotChoosing == 1,
                    "покачивание места без совпадения открывает выбор профиля",
                    "screen=" + preGame.CurrentScreen + ", choosing=" + duoSlotChoosing?.ToString(inv));
                CloseProfiles();

                // T110aa-6 (S21): покачивание места с профилем показывает вопрос «войти одному?»
                // и не входит: строка места с вопросом, игра не начата
                DuoCount(DuoDemoMatchKind.RightSuggest);
                DuoNod(1); // «Это я»: «Гость» закреплён за правым местом
                Assert(preGame.LoginDuoPlayButton != null,
                    "правое место с профилем после кивка: «Играть вдвоём» видна",
                    "right=" + preGame.LoginDuoRightLine + ", play=" + (preGame.LoginDuoPlayButton != null));
                DuoShake(1);
                Say("шаг=вопрос-войти-одному right=" + preGame.LoginDuoRightLine);
                Assert(preGame.LoginDuoRightLine == "Справа: войти одному? Кивните — да, покачайте — нет"
                        && preGame.CurrentScreen == PreGameScreen.Login && !duo,
                    "покачивание места с профилем показывает вопрос «войти одному» и не входит",
                    "right=" + preGame.LoginDuoRightLine + ", screen=" + preGame.CurrentScreen + ", duo=" + duo);

                // T110aa-7 (S21): повторное покачивание снимает вопрос
                DuoShake(1);
                Assert(preGame.LoginDuoRightLine == "Справа: Гость" && preGame.CurrentScreen == PreGameScreen.Login,
                    "повторное покачивание снимает вопрос «войти одному»",
                    "right=" + preGame.LoginDuoRightLine + ", screen=" + preGame.CurrentScreen);

                // T110aa-8 (S21, S22): кивок на вопросе «войти одному» входит этим игроком
                DuoShake(1); // вопрос снова
                DuoNod(1); // кивок этого места: вопрос отвечает раньше «Играть вдвоём»
                Assert(!duo && playersCount == 1 && preGame.CurrentScreen == PreGameScreen.Menu,
                    "кивок на вопросе «войти одному» входит этим игроком",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);

                // T110aa-9 (S22): при двух готовых местах кивок игрока слева начинает игру вдвоём
                DuoCount(DuoDemoMatchKind.Normal);
                Assert(preGame.LoginDuoPlayButton != null,
                    "два готовых места: «Играть вдвоём» видна",
                    "left=" + preGame.LoginDuoLeftLine + ", right=" + preGame.LoginDuoRightLine);
                DuoNod(0);
                Assert(duo && playersCount == 2 && preGame.CurrentScreen == PreGameScreen.Menu,
                    "при двух готовых местах кивок игрока слева начинает игру вдвоём",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);

                // T110aa-10 (S22): при двух готовых местах кивок игрока справа начинает игру вдвоём
                DuoCount(DuoDemoMatchKind.Normal);
                DuoNod(1);
                Assert(duo && playersCount == 2 && preGame.CurrentScreen == PreGameScreen.Menu,
                    "при двух готовых местах кивок игрока справа начинает игру вдвоём",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);

                // T110aa-11 (S23): голос «да» при двух готовых местах начинает игру вдвоём
                DuoCount(DuoDemoMatchKind.Normal);
                OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
                Assert(duo && playersCount == 2 && preGame.CurrentScreen == PreGameScreen.Menu,
                    "голос «да» при двух готовых местах начинает игру вдвоём",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);

                // T110aa-12 (S23): голос «да» относится к единственному месту с вопросом — входит
                // одним; в демо левое место всегда узнано (DemoDuoMatch), поэтому готовность
                // левого места снимается зацепкой напрямую, как duoDemoMatchKind у прежних шагов
                DuoCount(DuoDemoMatchKind.RightSuggest);
                DuoNod(1); // «Гость» закреплён за правым местом
                DuoShake(1); // вопрос «войти одному?» у правого
                duoRitualFinished[0] = false;
                duoSlotProfiles[0] = null;
                UpdateDuoLoginPanel();
                shell.UpdateLayout();
                OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
                Assert(!duo && playersCount == 1 && preGame.CurrentScreen == PreGameScreen.Menu,
                    "голос «да» относится к единственному месту с вопросом",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen + ", right=" + preGame.LoginDuoRightLine);

                // T110aa-13 (S23): голос ничего не делает, когда у обоих мест предложение (однозначного
                // адресата нет): экран входа, строки не изменились; предложение слева ставится
                // зацепкой напрямую — в демо левое место всегда узнано
                DuoCount(DuoDemoMatchKind.RightSuggest);
                duoSlotProfiles[0] = null;
                duoRitualMatch[0] = new ProfileMatch(
                    profiles.Profiles.First(p => p.Name == "Аня"),
                    (ProfileMatcher.KnownAt + ProfileMatcher.SuggestAt) / 2.0);
                UpdateDuoLoginPanel();
                shell.UpdateLayout();
                var leftLinesBefore = preGame.LoginDuoLeftLine;
                var rightLinesBefore = preGame.LoginDuoRightLine;
                OnVoiceCommand(new VoiceCommand("да", 1.0, 0.0, VoiceAction.Yes, null, null));
                OnVoiceCommand(new VoiceCommand("нет", 1.0, 0.0, VoiceAction.No, null, null));
                shell.UpdateLayout();
                Assert(preGame.CurrentScreen == PreGameScreen.Login && preGame.LoginDuoMode && !duo
                        && preGame.LoginDuoLeftLine == leftLinesBefore
                        && preGame.LoginDuoRightLine == rightLinesBefore,
                    "голос ничего не делает, когда адресата два",
                    "screen=" + preGame.CurrentScreen + ", duo=" + duo
                    + ", left=" + preGame.LoginDuoLeftLine + " (до: " + leftLinesBefore + ")"
                    + ", right=" + preGame.LoginDuoRightLine + " (до: " + rightLinesBefore + ")");

                // T110aa-14 (S25): на входе вдвоём с законченным счётом показана подсказка
                // про ответ головой
                Assert(HasText(preGame.Root, "Отвечайте головой за своё место"),
                    "на входе вдвоём с законченным счётом показана подсказка про ответ головой",
                    "подсказка=" + HasText(preGame.Root, "Отвечайте головой за своё место"));

                // восстановление прежнего шага 11: оба места с профилями, «Играть вдвоём» видна
                DuoCount(DuoDemoMatchKind.Normal);
                Assert(preGame.LoginDuoPlayButton != null && preGame.CurrentScreen == PreGameScreen.Login,
                    "восстановление после шагов T110aa: оба места с профилями",
                    "screen=" + preGame.CurrentScreen + ", play=" + (preGame.LoginDuoPlayButton != null));

                // 11: попытка вдвоём в игре без сенсора (trial-duel, раздел 4, T107d, часть 2):
                // «Играть вдвоём» — библиотека, карточка записи, «Старт» — игра; попытка с нуля
                // клавишей R, по образцу регрессий music и ui
                preGame.LoginDuoPlayButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=игра-вдвоём-вход duo=" + duo + " screen=" + preGame.CurrentScreen
                    + " stage=" + stage);
                Assert(duo && playersCount == 2 && preGame.CurrentScreen == PreGameScreen.Menu,
                    "«Играть вдвоём» открыл главное меню перед попыткой",
                    "duo=" + duo + ", playersCount=" + playersCount.ToString(inv)
                    + ", screen=" + preGame.CurrentScreen);
                OpenRecord(opts.Seq);
                var cardShown = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                Assert(cardShown, "карточка записи открыта перед попыткой", "screen=" + preGame.CurrentScreen);
                // в игру — теми же шагами, что делает «Старт» карточки (StartFromCard: LoadRecord +
                // ShowPreGame(false)), но без отсчёта: в демо носитель к «Старту» ещё не открыт,
                // счёт шёл бы во время отсчёта, и «Сначала» в его конце записала бы прерванную
                // попытку; попытка стартует клавишей R, по образцу регрессий music и ui
                LoadRecord(opts.Seq);
                ShowPreGame(false);
                var mediaReady = await WaitFor(() => mediaOk, TimeSpan.FromSeconds(15));
                Say("шаг=игра stage=" + stage + " track=" + (track != null ? "загружен" : "нет")
                    + " mediaOk=" + mediaOk + " videoOk=" + videoOk);
                Assert(stage == Stage.Play && track != null && mediaReady,
                    "запись загружена, игра открыта",
                    "stage=" + stage + ", track=" + (track != null ? "загружен" : "нет")
                    + ", mediaOk=" + mediaOk + ", videoOk=" + videoOk);

                // попытка с нуля: R рестартует носитель и заново закрепляет игроков, счётчики пустые;
                // проверки идут сразу после клавиши — демо-счёт начинается с первого же тика
                Checks.StagePlay(paused ? PlaySteps.Paused : PlaySteps.Playing); // игра открыта без отсчёта: автомат ставится на шаг, который описывают флаги окна, прямо перед клавишей R; строку Restart ведёт автомат (C0)
                SendKey(Key.R);
                Assert(ClockSeconds() < 1.0, "после старт-R время трека меньше секунды",
                    "clock=" + ClockSeconds().ToString("0.000", inv));
                Assert(duoPlayers[0].Scorer != null && duoPlayers[1].Scorer != null
                        && duoPlayers[0].LastScore == null && duoPlayers[1].LastScore == null
                        && duoPlayers[0].CoverageCount == 0 && duoPlayers[1].CoverageCount == 0
                        && !duoPlayers[0].AttemptOpen && !duoPlayers[1].AttemptOpen,
                    "попытка стартует с нуля: счётчики игроков новые, оценки и накопители пустые",
                    "scorers=" + (duoPlayers[0].Scorer != null).ToString(inv) + "/" + (duoPlayers[1].Scorer != null).ToString(inv)
                    + ", coverage=" + duoPlayers[0].CoverageCount.ToString(inv) + "/" + duoPlayers[1].CoverageCount.ToString(inv)
                    + ", open=" + duoPlayers[0].AttemptOpen + "/" + duoPlayers[1].AttemptOpen);
                Assert(duoPlayers[0].Side == PlayerSide.Left && duoPlayers[1].Side == PlayerSide.Right
                        && duoPlayers[0].BodyId == DuoDemoLeftId && duoPlayers[1].BodyId == DuoDemoRightId
                        && attemptSlots.Slots[0].Id == DuoDemoLeftId && attemptSlots.Slots[1].Id == DuoDemoRightId,
                    "стороны закреплены: Аня слева, Гость справа",
                    "left=" + duoPlayers[0].Side + "/тело " + duoPlayers[0].BodyId
                    + ", right=" + duoPlayers[1].Side + "/тело " + duoPlayers[1].BodyId
                    + ", места=" + attemptSlots.Slots[0].Id?.ToString(inv) + "/" + attemptSlots.Slots[1].Id?.ToString(inv));
                await Task.Delay(300);
                Say("шаг=старт(R) clock=" + ClockSeconds().ToString("0.000", inv)
                    + " left=" + duoPlayers[0].Name + "@" + duoPlayers[0].Side + "/тело " + duoPlayers[0].BodyId
                    + " right=" + duoPlayers[1].Name + "@" + duoPlayers[1].Side + "/тело " + duoPlayers[1].BodyId);

                // 6 секунд игры: у обоих есть оценка, итоги различаются не меньше чем на 3
                // процентных пункта (правый — эталон на 2 с раньше, T107e: сдвиг скорера с окном
                // 0.35 с отставание не догоняет)
                await Task.Delay(6000);
                var leftScore = duoPlayers[0].LastScore;
                var rightScore = duoPlayers[1].LastScore;
                Say("шаг=6-секунд left=" + (leftScore != null ? (leftScore.Total01 * 100).ToString("0.0", inv) + "%" : "нет")
                    + " right=" + (rightScore != null ? (rightScore.Total01 * 100).ToString("0.0", inv) + "%" : "нет")
                    + " clock=" + ClockSeconds().ToString("0.00", inv));
                Assert(leftScore != null && rightScore != null,
                    "через 6 секунд игры у обоих игроков есть оценка",
                    "left=" + (leftScore != null).ToString(inv) + ", right=" + (rightScore != null).ToString(inv));
                Assert(leftScore != null && rightScore != null
                        && Math.Abs(leftScore.Total01 - rightScore.Total01) >= 0.03,
                    "оценки игроков различаются не меньше чем на 3 процентных пункта",
                    "left=" + (leftScore != null ? (leftScore.Total01 * 100).ToString("0.0", inv) : "нет")
                    + "%, right=" + (rightScore != null ? (rightScore.Total01 * 100).ToString("0.0", inv) : "нет") + "%");

                // часть 3, игровой экран на три части, попытка ещё идёт (trial-duel, S4-S6, T107e):
                // duoViews вместо views, ширины колонок DuoLayout, метки зон с именами и процентами
                shell.UpdateLayout();
                var leftWidth = duoLeftZone.ActualWidth;
                var centerWidth = duoCenter.ActualWidth;
                var rightWidth = duoRightZone.ActualWidth;
                var areaWidth = duoViews.ActualWidth;
                Say("шаг=три-колонки duoViews=" + duoViews.Visibility + " left=" + leftWidth.ToString("0.0", inv)
                    + " center=" + centerWidth.ToString("0.0", inv) + " right=" + rightWidth.ToString("0.0", inv)
                    + " area=" + areaWidth.ToString("0.0", inv)
                    + " метки=" + game.ZoneScoreLine(0) + " / " + game.ZoneScoreLine(1));
                Assert(duoViews.Visibility == Visibility.Visible && views.Visibility == Visibility.Collapsed
                        && areaWidth > 100,
                    "на игровом экране вдвоём сетка трёх колонок вместо views",
                    "duoViews=" + duoViews.Visibility + ", views=" + views.Visibility
                    + ", area=" + areaWidth.ToString("0.0", inv));
                Assert(Math.Abs(leftWidth - centerWidth) <= 1.0 && Math.Abs(centerWidth - rightWidth) <= 1.0
                        && Math.Abs((leftWidth + centerWidth + rightWidth) - areaWidth) <= 1.0,
                    "ширины трёх частей равны в пределах 1 пикселя и в сумме дают ширину области",
                    "left=" + leftWidth.ToString("0.0", inv) + ", center=" + centerWidth.ToString("0.0", inv)
                    + ", right=" + rightWidth.ToString("0.0", inv)
                    + ", area=" + areaWidth.ToString("0.0", inv));
                if (viewCount == 2)
                {
                    // второй вид в парной игре (S131, T109zb): панель лежит в средней колонке
                    // поверх сцены, ширина — 45 процентов ширины средней колонки
                    shell.UpdateLayout();
                    Assert(ghostPanel.Parent == duoCenter && secondViewPanel.Visibility == Visibility.Visible,
                        "в парной игре панель второго вида в средней колонке",
                        "родитель-сцены=" + (ghostPanel.Parent == duoCenter ? "duoCenter" : "views")
                        + ", панель=" + secondViewPanel.Visibility);
                    var expectedPanelW = duoCenter.ActualWidth * 0.45;
                    Assert(Math.Abs(secondViewPanel.Width - expectedPanelW) <= 1.0,
                        "ширина панели второго вида — 45% ширины средней колонки",
                        "ширина=" + secondViewPanel.Width.ToString("0.0", inv)
                        + ", ожидалась=" + expectedPanelW.ToString("0.0", inv));
                    // панель второго вида поверх видео (S131, S132, T109zg): отдельный ребёнок
                    // средней колонки, по порядку наложения выше панели видео и видима; не выше
                    // трети высоты колонки, в правом нижнем углу — призраков игроков боковых
                    // зон не закрывает
                    Assert(secondViewPanel.Parent == duoCenter
                            && duoCenter.Children.IndexOf(secondViewPanel) > duoCenter.Children.IndexOf(videoPanel)
                            && secondViewPanel.Visibility == Visibility.Visible,
                        "в парной игре панель второго вида в средней колонке поверх панели видео",
                        "родитель=" + (secondViewPanel.Parent == duoCenter
                            ? "duoCenter"
                            : secondViewPanel.Parent?.GetType().Name ?? "null")
                        + ", порядок=" + duoCenter.Children.IndexOf(secondViewPanel).ToString(inv) + ">"
                        + duoCenter.Children.IndexOf(videoPanel).ToString(inv)
                        + ", панель=" + secondViewPanel.Visibility);
                    Assert(secondViewPanel.Height <= duoCenter.ActualHeight / 3.0 + 1.0,
                        "панель второго вида не выше трети высоты средней колонки",
                        "высота=" + secondViewPanel.Height.ToString("0.0", inv) + ", треть="
                        + (duoCenter.ActualHeight / 3.0).ToString("0.0", inv));
                    Say("шаг=второй-вид-вдуо панель=" + secondViewPanel.Visibility
                        + " ширина=" + secondViewPanel.Width.ToString("0.0", inv)
                        + " центр=" + duoCenter.ActualWidth.ToString("0.0", inv)
                        + " media2Ok=" + media2Ok + " второй=" + secondViewCorrections.ToString(inv));
                }
                var leftPct = Math.Round((duoPlayers[0].LastScore?.Running01 ?? 0) * 100);
                var rightPct = Math.Round((duoPlayers[1].LastScore?.Running01 ?? 0) * 100);
                Assert(game.ZoneScoreLine(0).Contains("Аня")
                        && Regex.IsMatch(game.ZoneScoreLine(0), @"\d+%")
                        && game.ZoneScoreLine(1).Contains("Гость")
                        && Regex.IsMatch(game.ZoneScoreLine(1), @"\d+%")
                        && Math.Abs(leftPct - rightPct) >= 3,
                    "над зонами имена и проценты, различаются не меньше чем на 3 процентных пункта",
                    "left=" + game.ZoneScoreLine(0) + ", right=" + game.ZoneScoreLine(1)
                    + ", пункты=" + Math.Abs(leftPct - rightPct).ToString("0", inv));

                // часть 4, T107f: плашка «Совпадение» шапки скрыта вдвоём, верх призрака эталона
                // в зоне не срезан краем холста и отстоит от верха не меньше чем на 4 пикселя
                // (запись с видео)
                var videoZoneLeftBounds = zoneGhostLeft.ReferenceBounds();
                var videoZoneRightBounds = zoneGhostRight.ReferenceBounds();
                Say("шаг=плашка-и-масштаб plate=" + game.ScorePlateElement.Visibility
                    + " верх-л=" + (videoZoneLeftBounds.IsEmpty ? "нет" : videoZoneLeftBounds.Top.ToString("0.0", inv))
                    + " верх-п=" + (videoZoneRightBounds.IsEmpty ? "нет" : videoZoneRightBounds.Top.ToString("0.0", inv))
                    + " высота-зоны=" + zoneGhostLeft.ActualHeight.ToString("0.0", inv));
                Assert(game.ScorePlateElement.Visibility == Visibility.Collapsed,
                    "в игре вдвоём плашка «Совпадение» шапки скрыта",
                    "plate=" + game.ScorePlateElement.Visibility);
                Assert(!videoZoneLeftBounds.IsEmpty && !videoZoneRightBounds.IsEmpty
                        && videoZoneLeftBounds.Top >= 4 && videoZoneRightBounds.Top >= 4,
                    "верх призрака эталона в зоне ниже верха холста не меньше чем на 4 пикселя (с видео)",
                    "left=" + (videoZoneLeftBounds.IsEmpty ? "нет" : videoZoneLeftBounds.Top.ToString("0.0", inv))
                    + ", right=" + (videoZoneRightBounds.IsEmpty ? "нет" : videoZoneRightBounds.Top.ToString("0.0", inv)));

                // итог вдвоём: естественный конец носителя — MediaEnded — FinishPlayback. Перемотку
                // не делать (правило опасной перемотки, T110ad6: три зависания 20.12.2026):
                // носитель 7 секунд кончается сам меньше чем через секунду после «6 секунд игры»
                var lastT = track!.Frames[track.Frames.Count - 1].TSec;
                var finished = await WaitFor(() => finalShown, TimeSpan.FromSeconds(10));
                Say("шаг=итог finalShown=" + finalShown + " clock=" + ClockSeconds().ToString("0.00", inv)
                    + " эталон=" + lastT.ToString("0.00", inv));
                Assert(finished, "конец движения показывает итог вдвоём",
                    "finalShown=" + finalShown + ", clock=" + ClockSeconds().ToString("0.00", inv)
                    + ", эталон=" + lastT.ToString("0.00", inv));
                var leftTotal = (duoPlayers[0].LastScore!.Total01 * 100).ToString("0", inv) + "%";
                var rightTotal = (duoPlayers[1].LastScore!.Total01 * 100).ToString("0", inv) + "%";
                Say("шаг=итог-колонки left=" + leftTotal + " (" + game.DuoColumnName(0) + ") right="
                    + rightTotal + " (" + game.DuoColumnName(1) + ")");
                Assert(!string.Equals(leftTotal, rightTotal, StringComparison.Ordinal)
                        && game.DuoColumnName(0) == "Аня" && game.DuoColumnName(1) == "Гость"
                        && game.DuoColumnBig(0) == leftTotal && game.DuoColumnBig(1) == rightTotal,
                    "карточка итога содержит два имени и два различающихся итога",
                    "left=" + game.DuoColumnName(0) + " " + game.DuoColumnBig(0)
                    + ", right=" + game.DuoColumnName(1) + " " + game.DuoColumnBig(1));
                Assert(HasText(game.Overlay, "Аня") && HasText(game.Overlay, "Гость")
                        && HasText(game.Overlay, leftTotal) && HasText(game.Overlay, rightTotal),
                    "колонки итога показаны в оверлее",
                    "Аня=" + HasText(game.Overlay, "Аня").ToString(inv)
                    + ", Гость=" + HasText(game.Overlay, "Гость").ToString(inv)
                    + ", left=" + HasText(game.Overlay, leftTotal).ToString(inv)
                    + ", right=" + HasText(game.Overlay, rightTotal).ToString(inv));
                Assert(HasText(finalCard, "Аня") && HasText(finalCard, leftTotal)
                        && HasText(finalCard, rightTotal),
                    "отладочная карточка показывает те же две колонки",
                    "Аня=" + HasText(finalCard, "Аня").ToString(inv)
                    + ", left=" + HasText(finalCard, leftTotal).ToString(inv)
                    + ", right=" + HasText(finalCard, rightTotal).ToString(inv));

                // T110y4: итоговая карточка с полосой из двух кнопок внизу (S151, редакция 3):
                // «Старт» и «К трекам» стоят в полосе итогов, кнопок 180 на 44 на карточке нет;
                // целей жеста на итогах — две кнопки полосы (больше целей на итогах не было);
                // нижняя полоса HUD на итогах скрыта, верхняя видна
                shell.UpdateLayout();
                Assert(finalShown && game.FinalShown
                        && game.Bottom.Visibility == Visibility.Collapsed
                        && game.Top.Visibility == Visibility.Visible,
                    "итог вдвоём скрывает нижнюю полосу HUD, верхняя видна",
                    "final=" + finalShown + ", Bottom=" + game.Bottom.Visibility
                    + ", Top=" + game.Top.Visibility);
                var duoFinalStart = FindButtonByText(game.FinalBandRoot!, "Старт");
                var duoFinalTracks = FindButtonByText(game.FinalBandRoot!, "К трекам");
                Assert(duoFinalStart != null && duoFinalTracks != null,
                    "итог вдвоём: «Старт» и «К трекам» найдены в полосе итогов",
                    "старт=" + (duoFinalStart != null) + ", к-трекам=" + (duoFinalTracks != null));
                var duoFinalTargets = CollectPauseGestureTargets(); // реальный путь окна (S151)
                Assert(duoFinalTargets.Count == 2,
                    "целей жеста на итогах — две кнопки полосы",
                    "целей=" + duoFinalTargets.Count);

                // выход в главное меню тем же путём, что кнопка «К трекам» финальной карточки (S140)
                duoFinalTracks!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var backInMenu = await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Menu && stage == Stage.PreGame, TimeSpan.FromSeconds(3));
                Say("шаг=к-трекам screen=" + preGame.CurrentScreen + " stage=" + stage);
                Assert(backInMenu, "выход в главное меню тем же путём, что кнопка «К трекам»",
                    "screen=" + preGame.CurrentScreen + ", stage=" + stage);

                // история временного хранилища: два файла <id>.jsonl, по одной записи, профили разные
                // (запись mLO5 длится 7 секунд — оконченная попытка пишется без правила трети)
                var duoHistoryDir = Path.Combine(Path.GetDirectoryName(profilesPath)!, "history");
                var leftId = duoPlayers[0].ProfileId;
                var rightId = duoPlayers[1].ProfileId;
                var leftFile = Path.Combine(duoHistoryDir, leftId + ".jsonl");
                var rightFile = Path.Combine(duoHistoryDir, rightId + ".jsonl");
                var leftLines = File.Exists(leftFile) ? File.ReadAllLines(leftFile) : Array.Empty<string>();
                var rightLines = File.Exists(rightFile) ? File.ReadAllLines(rightFile) : Array.Empty<string>();
                Say("шаг=история left=" + (File.Exists(leftFile) ? leftLines.Length.ToString(inv) : "нет")
                    + " right=" + (File.Exists(rightFile) ? rightLines.Length.ToString(inv) : "нет")
                    + " id-л=" + leftId + " id-п=" + rightId);
                Assert(leftId != rightId && File.Exists(leftFile) && File.Exists(rightFile)
                        && leftLines.Length == 1 && rightLines.Length == 1,
                    "в истории два файла профилей с одной записью каждый",
                    "id разные=" + (leftId != rightId).ToString(inv)
                    + ", left=" + (File.Exists(leftFile) ? leftLines.Length.ToString(inv) : "нет")
                    + ", right=" + (File.Exists(rightFile) ? rightLines.Length.ToString(inv) : "нет"));
                Assert(leftId == profiles.Profiles.First(p => p.Name == "Аня").Id
                        && rightId == profiles.Profiles.First(p => p.Name == "Гость").Id,
                    "файлы истории названы идентификаторами профилей игроков",
                    "left=Аня? " + (leftId == profiles.Profiles.First(p => p.Name == "Аня").Id).ToString(inv)
                    + ", right=Гость? " + (rightId == profiles.Profiles.First(p => p.Name == "Гость").Id).ToString(inv));

                // 12: одиночная попытка при playersCount 1 (S11, T107d): два счётчика не заводятся,
                // история не растёт — запись одна, у каждого профиля своя
                OpenRecord(opts.Seq);
                await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                preGame.PlayersOneButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Say("шаг=игроки-1 playersCount=" + playersCount.ToString(inv));
                Assert(playersCount == 1, "переключатель «Один» ставит playersCount 1",
                    "playersCount=" + playersCount.ToString(inv));
                var leftScorerBefore = duoPlayers[0].Scorer;
                var rightScorerBefore = duoPlayers[1].Scorer;
                var leftLastBefore = duoPlayers[0].LastScore;
                var rightLastBefore = duoPlayers[1].LastScore;
                LoadRecord(opts.Seq); // в игру теми же шагами, что «Старт» карточки, без отсчёта (см. шаг 11)
                ShowPreGame(false);
                var inGameSolo = await WaitFor(() => stage == Stage.Play && track != null, TimeSpan.FromSeconds(12));
                Checks.StagePlay(paused ? PlaySteps.Paused : PlaySteps.Playing); // игра открыта без отсчёта: автомат ставится на шаг, который описывают флаги окна, прямо перед клавишей R; строку Restart ведёт автомат (C0)
                SendKey(Key.R);
                await Task.Delay(2000);
                shell.UpdateLayout();
                Say("шаг=соло-попытка stage=" + stage + " clock=" + ClockSeconds().ToString("0.00", inv)
                    + " leftScorer=" + ReferenceEquals(duoPlayers[0].Scorer, leftScorerBefore).ToString(inv)
                    + " rightScorer=" + ReferenceEquals(duoPlayers[1].Scorer, rightScorerBefore).ToString(inv)
                    + " duoViews=" + duoViews.Visibility);
                Assert(inGameSolo && ReferenceEquals(duoPlayers[0].Scorer, leftScorerBefore)
                        && ReferenceEquals(duoPlayers[1].Scorer, rightScorerBefore)
                        && ReferenceEquals(duoPlayers[0].LastScore, leftLastBefore)
                        && ReferenceEquals(duoPlayers[1].LastScore, rightLastBefore),
                    "в одиночной попытке два счётчика не заводятся",
                    "stage=" + stage
                    + ", счётчики=" + ReferenceEquals(duoPlayers[0].Scorer, leftScorerBefore).ToString(inv)
                    + "/" + ReferenceEquals(duoPlayers[1].Scorer, rightScorerBefore).ToString(inv)
                    + ", оценки=" + ReferenceEquals(duoPlayers[0].LastScore, leftLastBefore).ToString(inv)
                    + "/" + ReferenceEquals(duoPlayers[1].LastScore, rightLastBefore).ToString(inv));
                Assert(duoViews.Visibility == Visibility.Collapsed && views.Visibility == Visibility.Visible,
                    "в одиночной игре боковых зон нет: views вместо сетки трёх колонок",
                    "duoViews=" + duoViews.Visibility + ", views=" + views.Visibility);
                Assert(game.ScorePlateElement.Visibility == Visibility.Visible,
                    "в одиночной попытке плашка «Совпадение» шапки видна",
                    "plate=" + game.ScorePlateElement.Visibility);
                userInput.Submit(new FlowCommand(CommandKind.ToTracks, null, FlowSource.Pointer)); // тот же путь, что «К трекам»: команда автомата (C0)
                var leftLinesSolo = File.Exists(leftFile) ? File.ReadAllLines(leftFile) : Array.Empty<string>();
                var rightLinesSolo = File.Exists(rightFile) ? File.ReadAllLines(rightFile) : Array.Empty<string>();
                Say("шаг=соло-история open=" + attemptOpen + " left=" + leftLinesSolo.Length
                    + " right=" + rightLinesSolo.Length + " screen=" + preGame.CurrentScreen);
                Assert(!attemptOpen && leftLinesSolo.Length == 1 && rightLinesSolo.Length == 1,
                    "история при одиночной попытке не растёт: запись одна — у каждого профиля",
                    "attemptOpen=" + attemptOpen + ", left=" + leftLinesSolo.Length.ToString(inv)
                    + ", right=" + rightLinesSolo.Length.ToString(inv));

                // 13: игровая попытка вдвоём на записи без видео (trial-duel, S4-S5, T107e):
                // в центре призрак эталона без призрака пользователя, обе зоны на месте.
                // Видимую проверку центра делает снимок game-duo-no-video.png (раздел 5 спеки).
                // Запись без видео — gLO_sFM_cAll_d14_mLO1_ch09 («Танцор 14 · без видео»,
                // так же её использует регрессия каталога); у mLO1_ch01 из брифа видеофайл
                // есть в data/aist/video/10M, она запись С видео
                OpenRecord(opts.Seq);
                await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                preGame.PlayersTwoButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                const string noVideoSeq = "gLO_sFM_cAll_d14_mLO1_ch09";
                LoadRecord(noVideoSeq);
                ShowPreGame(false);
                var noVideoReady = await WaitFor(() => stage == Stage.Play && track != null, TimeSpan.FromSeconds(12));
                Checks.StagePlay(paused ? PlaySteps.Paused : PlaySteps.Playing); // игра открыта без отсчёта: автомат ставится на шаг, который описывают флаги окна, прямо перед клавишей R; строку Restart ведёт автомат (C0)
                SendKey(Key.R);
                await Task.Delay(2000);
                shell.UpdateLayout();
                var noVideoBounds = ghost.ReferenceBounds();
                Say("шаг=без-видео videoOk=" + videoOk + " duoViews=" + duoViews.Visibility
                    + " videoPanel=" + videoPanel.Visibility + " ghostPanel=" + ghostPanel.Visibility
                    + " эталон=" + (!noVideoBounds.IsEmpty).ToString(inv)
                    + " метки=" + game.ZoneScoreLine(0) + " / " + game.ZoneScoreLine(1));
                Assert(noVideoReady && !videoOk,
                    "запись без видео загружена", "videoOk=" + videoOk + ", stage=" + stage);
                Assert(!noVideoBounds.IsEmpty,
                    "в центре призрак эталона", "bounds=" + noVideoBounds.ToString(inv));
                Assert(duoViews.Visibility == Visibility.Visible
                        && duoLeftZone.Visibility == Visibility.Visible
                        && duoRightZone.Visibility == Visibility.Visible
                        && ghostPanel.Visibility == Visibility.Visible
                        && videoPanel.Visibility == Visibility.Collapsed,
                    "обе зоны на месте, в центре сцена с эталоном вместо видео",
                    "duoViews=" + duoViews.Visibility
                    + ", зоны=" + duoLeftZone.Visibility + "/" + duoRightZone.Visibility
                    + ", центр=" + ghostPanel.Visibility + "/" + videoPanel.Visibility);
                if (viewCount == 2)
                {
                    // второй вид у записи без видео (S133, T109zb): второй призрак под углом
                    // второй камеры, носитель второго вида не открывается
                    Assert(secondViewPanel.Visibility == Visibility.Visible
                            && media2.Visibility == Visibility.Collapsed
                            && secondGhost.Visibility == Visibility.Visible
                            && !media2Ok && currentVideoFile2 == null,
                        "у записи без видео второй вид — призрак второй камеры",
                        "панель=" + secondViewPanel.Visibility + ", media2=" + media2.Visibility
                        + ", призрак=" + secondGhost.Visibility + ", media2Ok=" + media2Ok);
                    Assert(Math.Abs(secondGhost.CameraYawRad - YawRad(secondViewCamera)) < 1e-9,
                        "второй призрак повёрнут на камеру второго вида",
                        "yaw=" + secondGhost.CameraYawRad.ToString("0.000", inv)
                        + ", ожидался=" + YawRad(secondViewCamera).ToString("0.000", inv)
                        + ", камера=" + secondViewCamera);
                }
                Assert(game.ZoneScoreLine(0).Contains("Аня")
                        && game.ZoneScoreLine(1).Contains("Гость"),
                    "метки зон называют игроков", "left=" + game.ZoneScoreLine(0)
                    + ", right=" + game.ZoneScoreLine(1));

                // ракурсы без видео в игре вдвоём (T108b, specs/player/trial-catalog.md, раздел 13):
                // кнопка ракурса видна, выбор положения 1 поворачивает центральный эталон,
                // зоны игроков остаются фронтальными
                Assert(game.CameraButtonElement.Visibility == Visibility.Visible,
                    "кнопка ракурса видна у записи без видео", "кнопка=" + game.CameraButtonElement.Visibility);
                var zoneLeftYawBefore = zoneGhostLeft.CameraYawRad;
                var zoneRightYawBefore = zoneGhostRight.CameraYawRad;
                SwitchAngle("c01");
                shell.UpdateLayout();
                Say("шаг=ракурс-без-видео yaw=" + ghost.CameraYawRad.ToString("0.000", inv)
                    + " подпись=" + ((TextBlock)game.CameraTextElement).Text
                    + " зоны=" + zoneGhostLeft.CameraYawRad.ToString("0.000", inv)
                    + "/" + zoneGhostRight.CameraYawRad.ToString("0.000", inv));
                Assert(ghost.CameraYawRad == YawRad("c01"),
                    "выбор положения 1 поворачивает центральный эталон",
                    "yaw=" + ghost.CameraYawRad.ToString("0.000", inv) + " против " + YawRad("c01").ToString("0.000", inv));
                Assert(zoneGhostLeft.CameraYawRad == zoneLeftYawBefore && zoneGhostRight.CameraYawRad == zoneRightYawBefore,
                    "зоны игроков остались фронтальными",
                    "left=" + zoneGhostLeft.CameraYawRad.ToString("0.000", inv) + " против " + zoneLeftYawBefore.ToString("0.000", inv)
                    + ", right=" + zoneGhostRight.CameraYawRad.ToString("0.000", inv) + " против " + zoneRightYawBefore.ToString("0.000", inv));

                // часть 4, T107f: верх призрака эталона в зоне — и на записи без видео
                var noVideoZoneLeftBounds = zoneGhostLeft.ReferenceBounds();
                var noVideoZoneRightBounds = zoneGhostRight.ReferenceBounds();
                Say("шаг=масштаб-без-видео верх-л=" + (noVideoZoneLeftBounds.IsEmpty ? "нет" : noVideoZoneLeftBounds.Top.ToString("0.0", inv))
                    + " верх-п=" + (noVideoZoneRightBounds.IsEmpty ? "нет" : noVideoZoneRightBounds.Top.ToString("0.0", inv))
                    + " высота-зоны=" + zoneGhostLeft.ActualHeight.ToString("0.0", inv));
                Assert(!noVideoZoneLeftBounds.IsEmpty && !noVideoZoneRightBounds.IsEmpty
                        && noVideoZoneLeftBounds.Top >= 4 && noVideoZoneRightBounds.Top >= 4,
                    "верх призрака эталона в зоне ниже верха холста не меньше чем на 4 пикселя (без видео)",
                    "left=" + (noVideoZoneLeftBounds.IsEmpty ? "нет" : noVideoZoneLeftBounds.Top.ToString("0.0", inv))
                    + ", right=" + (noVideoZoneRightBounds.IsEmpty ? "нет" : noVideoZoneRightBounds.Top.ToString("0.0", inv)));

                // T109le: поза остановки игрока в игре вдвоём (S101, S103): синтетический кадр
                // StopPoseDemo.Pose() в трекеры игроков — срабатывание любого ставит паузу
                // с меню паузы; продолжение тем же путём, что и одному
                Assert(mediaOk, "у записи без видео открыт носитель (музыка) для паузы позой",
                    "mediaOk=" + mediaOk + ", media=" + (media.Source != null ? "есть" : "нет"));
                Say("шаг=дуо-поза интервалов=" + stopPoseIntervals.Count.ToString(inv));
                speedSlider.Value = 1.0;
                media.Position = TimeSpan.Zero;
                var duoRewound = await WaitFor(() => ClockSeconds() <= 0.3, TimeSpan.FromSeconds(3));
                Assert(duoRewound, "носитель duo на нуле перед позой остановки",
                    "clock=" + ClockSeconds().ToString("0.000", inv) + "s, paused=" + paused);
                var duoStopClock = ClockSeconds();
                stopPoseDemoFrame = StopPoseDemo.Pose();
                var duoStopFired = await WaitFor(() => paused && stopPoseRollback && pauseMenuOpen, TimeSpan.FromSeconds(10));
                Assert(duoStopFired, "поза остановки игрока вдвоём ставит паузу с меню паузы",
                    "paused=" + paused + ", откат=" + stopPoseRollback + ", menu=" + pauseMenuOpen
                    + ", интервалов=" + stopPoseIntervals.Count.ToString(inv));
                Assert(Math.Abs(stopPoseStartClock - duoStopClock) <= 0.5,
                    "отметка отката duo — часы трека на начало позы",
                    "начало=" + stopPoseStartClock.ToString("0.000", inv) + ", старт=" + duoStopClock.ToString("0.000", inv));
                shell.UpdateLayout();
                var duoMenuTargets = CollectPauseGestureTargets();
                Assert(duoMenuTargets.Count == 5 && duoMenuTargets.All(t => t.Element is Button)
                    && ReferenceEquals(duoMenuTargets[0].Element, game.NoButton),
                    "в меню паузы вдвоём целей пять: «Нет» шапки первой и четыре кнопки меню (S155)",
                    "целей=" + duoMenuTargets.Count.ToString(inv));
                var duoResumeButton = FindButtonByText(game.PauseMenuRoot!, "Продолжить");
                duoResumeButton!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); // откат к началу позы (S102)
                stopPoseDemoFrame = null;
                await Task.Delay(300);
                var duoResumed = await WaitFor(() => !paused && !pauseMenuOpen, TimeSpan.FromSeconds(8));
                Assert(duoResumed, "после «Продолжить» попытка вдвоём продолжилась",
                    "paused=" + paused + ", menu=" + pauseMenuOpen);

                // 14: выбор позы для жестов при duo (S10, T107f) — функция выбора напрямую:
                // левое место занято — тело левого, левое пустое — тело правого, оба пусты — null
                var viewsBothOccupied = new[]
                {
                    new SlotView(PlayerSide.Left, 11, -0.6, 2.5, null),
                    new SlotView(PlayerSide.Right, 12, 0.6, 2.5, null),
                };
                var viewsLeftEmpty = new[]
                {
                    SlotView.Empty(PlayerSide.Left),
                    new SlotView(PlayerSide.Right, 12, 0.6, 2.5, null),
                };
                var viewsBothEmpty = new[]
                {
                    SlotView.Empty(PlayerSide.Left),
                    SlotView.Empty(PlayerSide.Right),
                };
                Say("шаг=жесты-выбор оба=" + DuoGestureBody.IdFor(viewsBothOccupied)?.ToString(inv)
                    + " лев-пуст=" + DuoGestureBody.IdFor(viewsLeftEmpty)?.ToString(inv)
                    + " оба-пуст=" + (DuoGestureBody.IdFor(viewsBothEmpty)?.ToString(inv) ?? "null"));
                Assert(DuoGestureBody.IdFor(viewsBothOccupied) == 11
                        && DuoGestureBody.IdFor(viewsLeftEmpty) == 12
                        && DuoGestureBody.IdFor(viewsBothEmpty) == null,
                    "выбор позы жестов при duo: левое место занято — поза левого, левое пустое — поза правого",
                    "оба=" + DuoGestureBody.IdFor(viewsBothOccupied)?.ToString(inv)
                    + ", лев-пуст=" + DuoGestureBody.IdFor(viewsLeftEmpty)?.ToString(inv)
                    + ", оба-пуст=" + (DuoGestureBody.IdFor(viewsBothEmpty)?.ToString(inv) ?? "null"));

                // демонстрационный кадр на полу (S12, T107f2): DemoFrameOnFloor опускает высоту
                // корня на поправку, остальные поля те же, исходный кадр не изменён (клон массивов)
                var floorBones = new double[CanonicalFrame.BoneCount * 3];
                for (var b = 0; b < floorBones.Length; b++)
                {
                    floorBones[b] = 0.01 * b - 0.12;
                }

                var floorValid = new bool[CanonicalFrame.BoneCount];
                floorValid[2] = true;
                var floorFrame = new CanonicalFrame(1.25, floorBones, floorValid,
                    0.1, 0.2, 0.3, -0.4, 0.5, 0.9, 0.7, 0.05, new double[] { 1, 0, 0, 0, 1, 0, 0, 0, 1 });
                var onFloor = DemoFrameOnFloor(floorFrame, 0.4);
                var onFloorBonesSame = onFloor.Bones.SequenceEqual(floorFrame.Bones)
                    && onFloor.BoneValid.SequenceEqual(floorFrame.BoneValid);
                onFloor.Bones[0] += 5; // правка копии не должна задеть исходный кадр
                Say("шаг=демо-пол корень=" + onFloor.RootHeight.ToString("0.000", inv)
                    + " исходник=" + floorFrame.RootHeight.ToString("0.000", inv)
                    + " кости-те-же=" + onFloorBonesSame.ToString(inv)
                    + " исходник-цел=" + (floorFrame.Bones[0] == floorBones[0]).ToString(inv));
                Assert(Math.Abs(onFloor.RootHeight - (floorFrame.RootHeight - 0.4)) < 1e-9
                        && onFloor.TSec == floorFrame.TSec
                        && onFloor.RootForward == floorFrame.RootForward
                        && onFloor.RootSide == floorFrame.RootSide
                        && onFloor.HeadingRad == floorFrame.HeadingRad
                        && onFloor.TorsoLeanRad == floorFrame.TorsoLeanRad
                        && onFloorBonesSame
                        && floorFrame.Bones[0] == floorBones[0],
                    "DemoFrameOnFloor: высота корня минус поправка, остальные поля те же, исходный кадр не изменён",
                    "корень=" + onFloor.RootHeight.ToString("0.000", inv)
                    + ", исходник=" + floorFrame.RootHeight.ToString("0.000", inv)
                    + ", кости-те-же=" + onFloorBonesSame.ToString(inv)
                    + ", исходник-цел=" + (floorFrame.Bones[0] == floorBones[0]).ToString(inv));

                // 15: потеря и возврат игрока (S8, T107f, часть 4): новая попытка вдвоём, оба
                // с оценкой, правое демонстрационное тело убирается — сразу подсказки нет,
                // через полторы секунды подсказка видна, процент и накопитель правого заморожены,
                // накопитель левого растёт; возврат с новым идентификатором — подсказка скрыта,
                // оценка правого обновляется, попытка продолжается (попытка не началась заново)
                OpenRecord(opts.Seq);
                await WaitFor(() => preGame.CurrentScreen == PreGameScreen.Record, TimeSpan.FromSeconds(2));
                preGame.PlayersTwoButton?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                LoadRecord(opts.Seq); // в игру теми же шагами, что «Старт» карточки, без отсчёта (см. шаг 11)
                ShowPreGame(false);
                var lossReady = await WaitFor(() => stage == Stage.Play && track != null, TimeSpan.FromSeconds(12));
                Checks.StagePlay(paused ? PlaySteps.Paused : PlaySteps.Playing); // игра открыта без отсчёта: автомат ставится на шаг, который описывают флаги окна, прямо перед клавишей R; строку Restart ведёт автомат (C0)
                SendKey(Key.R);
                await Task.Delay(2500); // оба игрока с оценкой
                var lossPrepared = duoPlayers[0].LastScore != null && duoPlayers[1].LastScore != null;
                // поправка пола на демонстрационном кадре (T107f2): поза левого игрока — эталон
                // в текущий момент, его кадр — тот же кадр с корнем минус referenceGroundShift;
                // замер на начале шага потери, когда оба игрока уже с оценкой
                var floorShiftMeasured = track!.Sample(duoPlayers[0].LastScoredT).RootHeight
                    - duoPlayers[0].LastFrame!.RootHeight;
                Say("шаг=поправка-пола поле=" + referenceGroundShift.ToString("0.000000", inv)
                    + " замер=" + floorShiftMeasured.ToString("0.000000", inv)
                    + " t=" + duoPlayers[0].LastScoredT.ToString("0.00", inv));
                Assert(Math.Abs(floorShiftMeasured - referenceGroundShift) < 1e-6,
                    "демонстрационный кадр игрока на полу: высота корня меньше эталона на поправку пола",
                    "замер=" + floorShiftMeasured.ToString("0.000000", inv)
                    + ", поле=" + referenceGroundShift.ToString("0.000000", inv));
                var rightScoreFrozen = duoPlayers[1].LastScore;
                var rightCovFrozen = duoPlayers[1].CoverageCount;
                var leftCovBeforeLoss = duoPlayers[0].CoverageCount;
                SetDuoDemoRightBody(null); // правое тело убрано (S8, T107f)
                await Task.Delay(300); // сразу после пропажи: меньше секунды
                shell.UpdateLayout();
                Say("шаг=потеря-сразу stage=" + stage + " clock=" + ClockSeconds().ToString("0.00", inv)
                    + " готов=" + lossReady + "/" + lossPrepared
                    + " подсказка-п=" + game.ZoneHintElement(1).Visibility
                    + " метка-п=" + game.ZoneScoreLine(1));
                Assert(lossReady && lossPrepared,
                    "перед потерей у обоих игроков есть оценка",
                    "готов=" + lossReady + ", оценки=" + lossPrepared);
                Assert(game.ZoneHintElement(1).Visibility == Visibility.Collapsed,
                    "сразу после пропажи подсказки правого нет",
                    "подсказка=" + game.ZoneHintElement(1).Visibility);
                await Task.Delay(1500); // место правого пустеет дольше секунды
                shell.UpdateLayout();
                Say("шаг=потеря-через-1.5с clock=" + ClockSeconds().ToString("0.00", inv)
                    + " подсказка-п=" + game.ZoneHintElement(1).Visibility
                    + " метка-п=" + game.ZoneScoreLine(1)
                    + " покрытие=" + duoPlayers[0].CoverageCount.ToString(inv) + "/" + duoPlayers[1].CoverageCount.ToString(inv));
                Assert(game.ZoneHintElement(1).Visibility == Visibility.Visible,
                    "через полторы секунды пустого места подсказка правого видна",
                    "подсказка=" + game.ZoneHintElement(1).Visibility);
                Assert(ReferenceEquals(duoPlayers[1].LastScore, rightScoreFrozen)
                        && duoPlayers[1].CoverageCount == rightCovFrozen,
                    "процент правого замирает, накопитель покрытия правого не растёт",
                    "оценка та же=" + ReferenceEquals(duoPlayers[1].LastScore, rightScoreFrozen).ToString(inv)
                    + ", покрытие-п=" + duoPlayers[1].CoverageCount.ToString(inv)
                    + " (до: " + rightCovFrozen.ToString(inv) + ")");
                Assert(duoPlayers[0].CoverageCount > leftCovBeforeLoss,
                    "накопитель покрытия левого растёт",
                    "покрытие-л=" + duoPlayers[0].CoverageCount.ToString(inv)
                    + " (до потери: " + leftCovBeforeLoss.ToString(inv) + ")");
                SetDuoDemoRightBody(DuoDemoReturnId); // возврат с новым идентификатором (S8, T107f)
                var leftCovAtReturn = duoPlayers[0].CoverageCount;
                var clockAtReturn = ClockSeconds();
                await Task.Delay(1000);
                shell.UpdateLayout();
                Say("шаг=возврат clock=" + ClockSeconds().ToString("0.00", inv)
                    + " подсказка-п=" + game.ZoneHintElement(1).Visibility
                    + " метка-п=" + game.ZoneScoreLine(1)
                    + " тело-п=" + attemptSlots.Slots[1].Id?.ToString(inv)
                    + " покрытие=" + duoPlayers[0].CoverageCount.ToString(inv) + "/" + duoPlayers[1].CoverageCount.ToString(inv));
                Assert(game.ZoneHintElement(1).Visibility == Visibility.Collapsed
                        && attemptSlots.Slots[1].Id == DuoDemoReturnId,
                    "после возврата тела с новым идентификатором подсказка скрыта, место держит новое тело",
                    "подсказка=" + game.ZoneHintElement(1).Visibility
                    + ", тело=" + attemptSlots.Slots[1].Id?.ToString(inv));
                Assert(!ReferenceEquals(duoPlayers[1].LastScore, rightScoreFrozen)
                        && duoPlayers[1].CoverageCount > rightCovFrozen,
                    "оценка правого снова обновляется, покрытие растёт",
                    "оценка новая=" + (!ReferenceEquals(duoPlayers[1].LastScore, rightScoreFrozen)).ToString(inv)
                    + ", покрытие-п=" + duoPlayers[1].CoverageCount.ToString(inv)
                    + " (до потери: " + rightCovFrozen.ToString(inv) + ")");
                Assert(duoPlayers[0].CoverageCount > leftCovAtReturn && ClockSeconds() > clockAtReturn,
                    "попытка не началась заново: накопитель левого не обнулился, время трека не сбросилось",
                    "покрытие-л=" + duoPlayers[0].CoverageCount.ToString(inv)
                    + " (на возврате: " + leftCovAtReturn.ToString(inv) + ")"
                    + ", clock=" + ClockSeconds().ToString("0.00", inv)
                    + " (на возврате: " + clockAtReturn.ToString("0.00", inv) + ")");

                // 16: «Сначала» при отсутствующем игроке (S8, T107f2): StartDuoAttempt обнуляет
                // LostSinceSec, поэтому сразу после перезапуска подсказки нет, через полторы
                // секунды она видна; время пустоты места EmptySinceSec переживает «Сначала» —
                // по нему подсказка горела бы сразу или не успевала за короткий трек.
                // Часы трека после R идут с нуля, запись 7 с — проверки успевают
                SendKey(Key.R); // попытка с начала
                SetDuoDemoRightBody(null); // правый игрок отсутствует с самого начала попытки
                await Task.Delay(300); // сразу после «Сначала»: потери меньше секунды
                shell.UpdateLayout();
                Say("шаг=сначала-сразу clock=" + ClockSeconds().ToString("0.00", inv)
                    + " подсказка-п=" + game.ZoneHintElement(1).Visibility
                    + " потеря-п=" + (duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
                Assert(game.ZoneHintElement(1).Visibility == Visibility.Collapsed,
                    "сразу после «Сначала» при отсутствующем игроке подсказка правого скрыта",
                    "подсказка=" + game.ZoneHintElement(1).Visibility
                    + ", потеря-п=" + (duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
                await Task.Delay(1500); // потеря правого игрока дольше секунды
                shell.UpdateLayout();
                Say("шаг=сначала-через-1.5с clock=" + ClockSeconds().ToString("0.00", inv)
                    + " подсказка-п=" + game.ZoneHintElement(1).Visibility
                    + " потеря-п=" + (duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
                Assert(game.ZoneHintElement(1).Visibility == Visibility.Visible,
                    "через полторы секунды после «Сначала» подсказка правого видна",
                    "подсказка=" + game.ZoneHintElement(1).Visibility
                    + ", потеря-п=" + (duoPlayers[1].LostSinceSec?.ToString("0.00", inv) ?? "null"));
                SetDuoDemoRightBody(DuoDemoRightId); // демонстрация возвращается к исходным телам
            }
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

            ApplyTuning(TuningSettings.Default); // демо-файл настроек возвращён к умолчанию (T110ae4)
            log.Dispose();
            Say("RESULT: " + (failures.Count == 0 ? "PASS" : "FAIL: " + string.Join("; ", failures)));
            SetStatus(failures.Count == 0
                ? "Регресс duo: PASS."
                : "Регресс duo: FAIL — " + failures[0]);
            Close();
        }
    }
}
