// LoginRitualState.cs — состояние ритуала одиночного входа: фаза и прогресс, совпадение
// с профилями, подсказка окна, счёт руководителя; вынесено из части PreGameChrome.Login.cs
// (T111f8lg2, specs/player/trial-architecture.md, строка T111f8sa): каждая часть становится
// своим классом, держатель оставляет тонкие переходники. Тела перенесены слово в слово,
// обращения к членам класса идут через chrome. (образец T111f8lg1: DuoLoginStateView);
// состояние ритуала живёт в самом типе, элементы экрана остаются в PreGameChrome
// и приходят через chrome.

using System.Windows;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>
    /// Состояние ритуала одиночного входа (S63, T72a, S122, T110g): фаза и прогресс,
    /// совпадение с профилями, подсказка окна, счёт и подпись руководителя, поданный
    /// руководитель. Держатель PreGameChrome зовёт через переходники; состояние, которое
    /// читают другие типы, открыто свойствами; установщики четырёх свойств внутренние, их
    /// пишет свойство-переходник класса для тестов (FlowLoginSoloStepsTests).
    /// </summary>
    internal sealed class LoginRitualState
    {
        private readonly PreGameChrome chrome;

        public LoginRitualState(PreGameChrome chrome)
        {
            this.chrome = chrome;
        }

        /// <summary>Состояние ритуала из последнего SetRitual (S63, T72a).</summary>
        private RitualState ritualState = new RitualState(RitualPhase.Waiting, 0, 0.0, null, null, false);
        /// <summary>Совпадение мерок с профилями из последнего SetRitual (S63, T72a).</summary>
        private ProfileMatch ritualMatch = new ProfileMatch(null, 0.0);
        /// <summary>Подсказка окна из последнего SetRitual: показывается вместо приглашения (S63, T72a).</summary>
        private string ritualHint = string.Empty;
        /// <summary>Счёт руководителя из последнего SetRitualScene (S63, T72a).</summary>
        private int leaderCount;
        /// <summary>Подпись счёта руководителя из последнего SetRitualScene (S63, T72a).</summary>
        private string leaderCaption = string.Empty;
        /// <summary>Руководитель последнего SetRitualScene (S122, T110g): после смены ширины панелей
        /// статичный вид переигрывается, если руководитель уже подан.</summary>
        private CanonicalFrame? ritualLeader;
        /// <summary>Состояние ритуала: читают блок состояния входа и расчёт шага окна (T111f8lg2);
        /// внутренний установщик — для свойства-переходника класса с прежним именем, которое
        /// по имени пишут тесты шага окна (FlowLoginSoloStepsTests).</summary>
        public RitualState RitualState { get => ritualState; internal set => ritualState = value; }
        /// <summary>Совпадение мерок с профилями: читает блок состояния входа (T111f8lg2);
        /// внутренний установщик — для свойства-переходника класса с прежним именем, которое
        /// по имени пишут тесты шага окна (FlowLoginSoloStepsTests).</summary>
        public ProfileMatch RitualMatch { get => ritualMatch; internal set => ritualMatch = value; }
        /// <summary>Подсказка окна: читает блок состояния входа (T111f8lg2).</summary>
        public string RitualHint => ritualHint;
        /// <summary>Счёт руководителя: читают блок состояния входа и вид входа вдвоём
        /// (T111f8lg2); пишет вид входа вдвоём — счёт общий с одиночным входом (T107c).</summary>
        public int LeaderCount { get => leaderCount; internal set => leaderCount = value; }
        /// <summary>Подпись счёта руководителя: читают блок состояния входа и вид входа вдвоём (T111f8lg2).</summary>
        public string LeaderCaption { get => leaderCaption; internal set => leaderCaption = value; }
        /// <summary>Руководитель подан последним SetRitualScene (S122, T110g): читает
        /// расчёт размеров панелей входа (T111f8lg2).</summary>
        public bool HasLeader => ritualLeader != null;
        /// <summary>Шаг экрана входа для читателя шага окна (T111f4, specs/player/trial-pregame-states.md,
        /// «Шаги экранов», таблица «Вход (экран Login)»): те же значения, что ключ ряда кнопок
        /// (RebuildLoginButtons): перезапись мерок — Remeasure, вопрос вдвоём — Question, вход
        /// вдвоём — Duo, иначе фаза счёта с совпадением (Done.*, TimedOut.*), без сенсора —
        /// NoSensor, счёт — Counting.</summary>
        internal string LoginStep
        {
            get
            {
                if (chrome.remeasureMode)
                {
                    return "Remeasure"; // режим перезаписи (S67)
                }

                if (chrome.LoginDuoConfirmOffer)
                {
                    return "Question"; // вопрос «Играем вдвоём?» (trial-duel-change, T110z1)
                }

                if (chrome.LoginDuoMode)
                {
                    return "Duo"; // вход вдвоём (trial-duel, раздел 4, T107c2)
                }

                var (_, known, suggest) = LoginFeature.LoginMatch(ritualState, ritualMatch, chrome.remeasureMode);
                if (ritualState.Phase == RitualPhase.Done)
                {
                    return known ? "Done.Known" : suggest ? "Done.Suggest" : "Done.None";
                }

                if (ritualState.Phase == RitualPhase.TimedOut)
                {
                    return known ? "TimedOut.Known" : suggest ? "TimedOut.Suggest" : "TimedOut.None";
                }

                return !chrome.sensorRunning ? "NoSensor" : "Counting";
            }
        }
        /// <summary>
        /// Сцена входа (specs/player/trial-pre-game.md, S63, T72a, S122, T110g): призрак-руководитель
        /// в панели «Эталон», силуэт человека в панели «Вы», счёт руководителя. Руководитель подаётся
        /// в оба холста (в панели «Вы» он невидим и задаёт камеру), человек — только в панель «Вы»;
        /// в панели «Эталон» игрока нет. Один статичный вид: фигура ростом 1,9 м вписана в высоту
        /// сцены с полями 8 процентов, пол на 92 процентах высоты, камера на корне призрака
        /// по центру холста. Без кадра человека в панели «Вы» виден спокойный текст «Встаньте
        /// перед сенсором».
        /// </summary>
        public void SetRitualScene(CanonicalFrame leader, CanonicalFrame? user, int count, string caption)
        {
            chrome.loginLeaderScene.SetReference(leader);
            chrome.loginLeaderScene.SetUser(null, null); // в панели «Эталон» игрока нет (S122, T110g)
            chrome.loginUserScene.SetReference(leader); // невидимый эталон: цель камеры, ReferenceOpacity 0
            chrome.loginUserScene.SetUser(user, null);
            ritualLeader = leader;
            LoginScenePanels.ApplyLoginSceneView(chrome);
            chrome.loginStandText.Visibility = user == null ? Visibility.Visible : Visibility.Collapsed;
            leaderCount = count;
            leaderCaption = caption;
            if (chrome.CurrentScreen == PreGameScreen.Login)
            {
                chrome.UpdateLogin();
            }
        }
        /// <summary>Состояние ритуала и совпадение с профилями: обновляет блок состояния входа (S63, T72a).</summary>
        public void SetRitual(RitualState state, ProfileMatch match, string hint)
        {
            ritualState = state;
            ritualMatch = match;
            ritualHint = hint;
            if (chrome.CurrentScreen == PreGameScreen.Login)
            {
                chrome.UpdateLogin();
            }
        }
    }
}
