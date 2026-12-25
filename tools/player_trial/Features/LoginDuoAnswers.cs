// LoginDuoAnswers.cs — ответы мест и вход сторон (T111f8lf3, specs/player/trial-architecture.md,
// перечень сущностей Features/LoginFeature.cs). Тела перенесены из Features/LoginFeature.cs
// слово в слово: ответы мест ApplyDuoAnswer, AskSolo, DuoLost, DuoSlotProfilePinned,
// StepDuoHead и вход сторон EnterSolo, AcceptDuoSlot, OpenDuoSlotProfiles,
// OpenDuoSlotNewProfile. Тип получает ILoginHost целиком, ILoginView, IPreGameFlow,
// журнал и объект DuoLogin (поле остаётся у фичи, объект передаётся конструктором);
// методы, оставшиеся у фичи (панель вдвоём, сброс входа вдвоём, вход, ступени, смена
// режима, открытие профилей), приходят одним параметром-поверхностью IDuoAnswersActions,
// который фича реализует явно. Поведение игры не меняется.
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;

namespace PlayerTrial
{
    /// <summary>Поверхность фичи входа для ответов мест (T111f8lf3): методы, которые остаются
    /// у фичи, — панель вдвоём (ведёт LoginDuoStep, T111f8lf2), сброс входа вдвоём, вход,
    /// ступени, смена режима входа и открытие профилей. Один параметр-поверхность вместо
    /// списка делегатов: перенесённая группа связана шестью вызовами фичи.</summary>
    internal interface IDuoAnswersActions
    {
        /// <summary>Пересчёт блока состояния входа вдвоём (панель — LoginDuoStep, T111f8lf2).</summary>
        void UpdateDuoLoginPanel();

        /// <summary>Сброс входа вдвоём (trial-duel, раздел 4, T107c).</summary>
        void ResetDuoLogin();

        /// <summary>Вход выполнен: профиль становится текущим, библиотека и проверка сцены (S60, S61).</summary>
        void EnterAs(UserProfile profile, BodyMeasures? measures);

        /// <summary>Экраны до трека вместо игрового экрана (specs/player/trial-pre-game.md, S69, T68).</summary>
        void ShowPreGame(bool on);

        /// <summary>Смена режима входа (trial-duel, раздел 4, T107c2).</summary>
        void SwitchLoginMode(bool toDuo);

        /// <summary>Открытие экрана профилей.</summary>
        void OpenProfiles();
    }

    /// <summary>Ответы мест и вход сторон (T111f8lf3): что происходит, когда игрок отвечает
    /// «да» или «нет» на место входа вдвоём и когда стороны закрепляются. Решение принимает
    /// DuoLogin (DuoLoginAnswers.Decide), журнал и показ — здесь; методы, оставшиеся у фичи,
    /// зовутся через IDuoAnswersActions. Показ — через ILoginView, общее состояние окна —
    /// через ILoginHost, счёт мест — переданный объект DuoLogin.</summary>
    internal sealed class LoginDuoAnswers
    {
        private readonly ILoginHost host;
        private readonly ILoginView preGame;
        private readonly IPreGameFlow flow; // раковина событий до игры: исходы счёта подают события (T111f4)
        private readonly SessionJournal? journal;
        private readonly DuoLogin duoLogin; // вход вдвоём: места, счёт, ответы мест (T111f8k); поле фичи передаётся конструктором
        private readonly IDuoAnswersActions feature; // методы, оставшиеся у фичи: панель, сброс, вход, ступени, режим, профили (T111f8lf3)

        public LoginDuoAnswers(ILoginHost host, ILoginView preGame, IPreGameFlow flow,
            SessionJournal? journal, DuoLogin duoLogin, IDuoAnswersActions feature)
        {
            this.host = host;
            this.preGame = preGame;
            this.flow = flow;
            this.journal = journal;
            this.duoLogin = duoLogin;
            this.feature = feature;
        }

        // --- Общее состояние окна: читается и пишется через ILoginHost (шаблон выноса, пункт 3) ---
        private bool duo { get => host.Duo; set => host.Duo = value; }
        private int playersCount { get => host.PlayersCount; set => host.PlayersCount = value; }
        private string? remeasureProfileId { get => host.RemeasureProfileId; set => host.RemeasureProfileId = value; }
        private ProfileMatch[] duoRitualMatch => host.DuoRitualMatch;
        private UserProfile?[] duoSlotProfiles => host.DuoSlotProfiles;
        private bool[] duoSoloAsked => host.DuoSoloAsked;
        private bool[] duoRitualFinished => host.DuoRitualFinished;
        private int? duoSlotChoosing { get => host.DuoSlotChoosing; set => host.DuoSlotChoosing = value; }
        private int? duoSlotCreating { get => host.DuoSlotCreating; set => host.DuoSlotCreating = value; }

        /// <summary>Ответ «да»/«нет» места входа вдвоём или без места — голос (T110aa, S18-S23):
        /// решение принимает DuoLogin (DuoLoginAnswers.Decide), исход исполняет строка таблицы:
        /// команда Press с источником Program на цель кнопки места (T111f4, вход вдвоём,
        /// «Механизм» п.8, поправка 25.12.2026 11:20); журнал и показ — здесь (T111f8k).
        /// None при показанном вопросе снимает вопрос (S21), команды нет.</summary>
        internal void ApplyDuoAnswer(int? place, bool yes)
        {
            journal?.Input(yes ? "nod" : "shake", place == 0 ? "место: слева"
                : place == 1 ? "место: справа" : "место: не указано"); // ответ места головой (T110ad2, контракт «Ввод»)
            var places = new[]
            {
                new DuoPlaceState(DuoLoginText.DuoPlaceKindFor(duoRitualFinished[0], duoSlotProfiles[0], duoRitualMatch[0]), duoSoloAsked[0]),
                new DuoPlaceState(DuoLoginText.DuoPlaceKindFor(duoRitualFinished[1], duoSlotProfiles[1], duoRitualMatch[1]), duoSoloAsked[1]),
            };
            var action = duoLogin.Answer(place, yes, places);
            switch (action.Kind)
            {
                case DuoLoginActionKind.PlayDuo:
                    flow.Emit(CommandKind.Press, Targets.DuoPlay);
                    break;
                case DuoLoginActionKind.EnterSolo:
                    flow.Emit(CommandKind.Press, Targets.DuoSolo(action.Place!.Value.ToString()));
                    break;
                case DuoLoginActionKind.AskSolo:
                    flow.Emit(CommandKind.Press, Targets.DuoAskSolo(action.Place!.Value.ToString()));
                    break;
                case DuoLoginActionKind.AcceptSuggested:
                    flow.Emit(CommandKind.Press, Targets.DuoSlotAccept(action.Place!.Value.ToString()));
                    break;
                case DuoLoginActionKind.ChooseProfile:
                    flow.Emit(CommandKind.Press, Targets.DuoSlotProfile(action.Place!.Value.ToString()));
                    break;
                case DuoLoginActionKind.NewProfile:
                    flow.Emit(CommandKind.Press, Targets.DuoSlotNewProfile(action.Place!.Value.ToString()));
                    break;
                default:
                    // «нет» при вопросе снимает вопрос (S21): None несёт место в действии
                    if (action.Place is PlayerSide askedSide && duoSoloAsked[askedSide == PlayerSide.Left ? 0 : 1])
                    {
                        duoSoloAsked[askedSide == PlayerSide.Left ? 0 : 1] = false;
                        feature.UpdateDuoLoginPanel();
                    }

                    break;
            }
        }

        /// <summary>Действие Duo.AskSolo строки Press Duo.AskSolo:&lt;место&gt; (T111f4, вход
        /// вдвоём): флаг вопроса места и обновление панели — тело прежней ветки AskSolo.</summary>
        internal void AskSolo(PlayerSide side)
        {
            duoSoloAsked[side == PlayerSide.Left ? 0 : 1] = true;
            feature.UpdateDuoLoginPanel(); // строка места получает текст «войти одному? …» (S21)
        }

        /// <summary>Действие Login.DuoLost строки события LoginOutcome с условием
        /// RitualBodiesLost (T111f4, вход вдвоём): тела мест пропали — вход вдвоём
        /// выключается, тело прежней ветки SwitchedSolo.</summary>
        internal void DuoLost()
        {
            feature.SwitchLoginMode(toDuo: false);
        }

        /// <summary>Условия DuoSoloTutorialDue, DuoSoloSceneCheckNoScreen и DuoSoloSceneCheckWanted строки Press Duo.Solo:&lt;место&gt; (T111f4, вход
        /// вдвоём, поправка 25.12.2026 11:20): за местом закреплён профиль; читает данные,
        /// ничего не меняет.</summary>
        internal bool DuoSlotProfilePinned(PlayerSide side)
        {
            return duoSlotProfiles[side == PlayerSide.Left ? 0 : 1] != null;
        }

        /// <summary>Один тик смотрителя головы места (T110aa): сработавший кивок — «да» места,
        /// покачивание — «нет». Смотритель — DuoLogin, исполнение ответа — здесь (T111f8k).</summary>
        internal void StepDuoHead(int side, double dtSec, ReconstructedPose? pose)
        {
            var (nod, shake) = duoLogin.StepDuoHead(side, dtSec, pose);
            if (nod)
            {
                ApplyDuoAnswer(side, yes: true);
            }

            if (shake)
            {
                ApplyDuoAnswer(side, yes: false);
            }
        }

        /// <summary>«Войти одному» под именем места (trial-duel, раздел 4, T107c, T107c2): вход
        /// одного, как сегодня — закреплённый профиль места входит со своими мерками, без
        /// профиля окно открывает главное меню (S140).</summary>
        internal void EnterSolo(PlayerSide side)
        {
            var i = side == PlayerSide.Left ? 0 : 1;
            // закрепление и мерки читаются до ResetDuoLogin: сброс входа их обнуляет
            var profile = duoSlotProfiles[i];
            var measures = duoLogin.DuoRitualMeasures[i];
            duo = false;
            playersCount = 1;
            feature.ResetDuoLogin();
            preGame.SetDuoHeader(false, string.Empty);
            preGame.SetPlayersSwitch(false, playersCount);
            if (profile != null)
            {
                feature.EnterAs(profile, measures);
            }
            else
            {
                remeasureProfileId = null;
                preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                feature.ShowPreGame(true);
            }
        }

        /// <summary>«Это я» под строкой места (trial-duel, раздел 4, T107c2): предложенный
        /// профиль закрепляется за местом, кнопки сменяются на «Войти одному». Профиль предлагает
        /// DuoLogin, записи и панель — здесь (T111f8k).</summary>
        internal void AcceptDuoSlot(PlayerSide side)
        {
            var profile = duoLogin.AcceptDuoSlot(side, duoRitualMatch);
            if (profile == null)
            {
                return;
            }

            var i = side == PlayerSide.Left ? 0 : 1;
            duoSlotProfiles[i] = profile;
            duoSoloAsked[i] = false; // место сменило состояние — вопрос «войти одному?» снят (T110aa, S21)
            feature.UpdateDuoLoginPanel();
        }

        /// <summary>«Выбрать профиль» под строкой места (trial-duel, раздел 4, T107c2): экран
        /// профилей, как одноимённая кнопка одиночного входа; выбранный профиль закрепляется
        /// за этим местом (SelectProfile), «Назад» возвращает на вход вдвоём без изменений.</summary>
        internal void OpenDuoSlotProfiles(PlayerSide side)
        {
            duoSlotChoosing = side == PlayerSide.Left ? 0 : 1;
            feature.OpenProfiles();
        }

        /// <summary>«Новый профиль» под строкой места (trial-duel, раздел 4, T107c2): карточка
        /// нового профиля, как в одиночном входе; сохранённый профиль закрепляется за местом
        /// (CreateProfile), «Отмена» карточки и возврат — на вход вдвоём (T107c3).</summary>
        internal void OpenDuoSlotNewProfile(PlayerSide side)
        {
            duoSlotCreating = side == PlayerSide.Left ? 0 : 1;
            preGame.SetLoginDuoCreateMode(true);
            preGame.OpenNewProfileScreen();
        }
    }
}
