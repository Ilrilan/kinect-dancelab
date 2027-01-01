// Features/AttemptHudOps.cs — надписи экрана фичи попытки (табло отладки и паузы UpdateHud,
// игровой экран UpdateGameChrome, строка калибровки ног LegHudLine) как сущность (T111f8af3,
// specs/player/architecture.md, правило о выделенных сущностях): тела переехали из
// Features/AttemptFeature.cs слово в слово (принцип 11). Данные фичи и окна сущность читает
// через узкую поверхность IAttemptHudHost (реализует AttemptFeature), показ — через
// IAttemptHudOpsView (узкая поверхность по потребителю); данные попытки (PlayState), флаги хода
// (AttemptFlags) и личное состояние
// человека (IAttemptBody) переданы конструктором, носитель (вид ICarrierView, T112s-c6d) — как у фичи,
// сцена — ленивая фабрика (правило 9).
using System;
using System.Globalization;
using System.Windows.Controls;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи и окна для надписей экрана (T111f8af3): только члены,
    /// которые читают перенесённые тела. Носитель передан конструктором видом ICarrierView
    /// (T112s-c6d): тело UpdateGameChrome читает длительность носителя через вид.</summary>
    internal interface IAttemptHudHost
    {
        /// <summary>Оформление окна: игровой экран только в UiMode.Game (S53, S54).</summary>
        UiMode UiMode { get; }
        /// <summary>Сенсорная сессия; null — сенсора нет.</summary>
        PlayerSession? Session { get; }
        /// <summary>Настройка игры: без сенсора табло показывает «без сенсора».</summary>
        Options Opts { get; }
        /// <summary>Эталонный трек записи: длительность без видео — последний кадр эталона.</summary>
        CanonicalTrack? Track { get; }
        /// <summary>Носитель открыт: длительность видео из NaturalDuration.</summary>
        bool MediaOk { get; }
        /// <summary>Носитель стоит («стоит или идёт», T112z-e5): идёт — цифра отсчёта не рисуется.</summary>
        bool CarrierHalted { get; }
        /// <summary>Скорость носителя: показывается на игровом экране.</summary>
        double SpeedFactor { get; }
    }

    /// <summary>Надписи экрана фичи попытки (T111f8af3): табло отладки и паузы (UpdateHud),
    /// игровой экран (UpdateGameChrome, S53-S54), строка калибровки ног (LegHudLine, T18).
    /// Данные фичи и окна — через IAttemptHudHost, показ — через IAttemptHudOpsView
    /// (принцип 11, specs/player/architecture.md).</summary>
    internal sealed class AttemptHudOps
    {
        private readonly IAttemptHudHost host;
        private readonly IAttemptHudOpsView game; // показ: объект в HudTexts.ShowHud и ShowChrome, ShowCountdown
        private readonly PlayState state;
        private readonly AttemptFlags flags;
        private readonly IAttemptBody soloBody;
        private readonly ICarrierView media; // вид носителя окна (T112s-c6d)
        private readonly Func<ISceneActions> sceneFactory; // лениво: сцена зовёт ход танца в ответ (правило 9, T111f5b3-2)

        /// <summary>Часы надписей экрана (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public AttemptHudOps(IAttemptHudHost host, IAttemptHudOpsView game, PlayState state, AttemptFlags flags,
            IAttemptBody soloBody, ICarrierView media, Func<ISceneActions> sceneFactory)
        {
            this.host = host;
            this.game = game;
            this.state = state;
            this.flags = flags;
            this.soloBody = soloBody;
            this.media = media;
            this.sceneFactory = sceneFactory;
        }

        // --- члены прежнего окружения фичи, чтение через переданные поверхности: имена
        // сохранены — перенесённые тела не менялись ---
        private UiMode uiMode => host.UiMode;
        private PlayerSession? session => host.Session;
        private Options opts => host.Opts;
        private CanonicalTrack? track => host.Track;
        private bool mediaOk => host.MediaOk;
        private double speedFactor => host.SpeedFactor;
        private AttemptScore? lastScore => soloBody.LastScore;
        private DateTime? lastUserSeen => state.LastUserSeen;
        private double livePose01 => state.LivePose01;   // мгновенный процент позы для HUD паузы (S22)
        private bool livePoseValid => state.LivePoseValid; // гейт покрытия для «поза: NN%» (T14/P0.4): ниже — «поза: —»
        private string FloorHudLine(CultureInfo inv) => Scene.FloorHudLine(inv);
        private ISceneActions Scene => sceneFactory();

        internal void UpdateHud(double t)
        {
            var inv = CultureInfo.InvariantCulture;
            var seen = lastUserSeen.HasValue && (Clock.UtcNow - lastUserSeen.Value).TotalSeconds <= 1.0;
            HudTexts.ShowHud(game, t, opts.NoSensor || session == null, seen, FloorHudLine(inv), LegHudLine(inv, seen),
                lastScore, flags.Paused, livePoseValid, livePose01);
        }


        /// <summary>
        /// Игровой экран (S53, S54): время трека и оценка теми же числами, что HUD отладки; только в игровом оформлении.
        /// Длительность: NaturalDuration видео, без него последний кадр эталона. Оценка показывается, когда сенсор
        /// работает и скорер дал результат (без «не вижу», чтобы число не мигало).
        /// </summary>
        internal void UpdateGameChrome(double t)
        {
            if (uiMode != UiMode.Game)
            {
                return;
            }

            double duration = 0;
            if (mediaOk && media.HasDuration) // прежнее: mediaOk && media.NaturalDuration.HasTimeSpan (ревью T112s-c6d)
            {
                duration = media.Duration.TotalSeconds; // прежнее: media.NaturalDuration.TimeSpan.TotalSeconds
            }
            else if (track != null && track.Frames.Count > 0)
            {
                duration = track.Frames[track.Frames.Count - 1].TSec;
            }

            var score = lastScore;
            if (!host.CarrierHalted)
            {
                // цифра отсчёта на идущем треке не рисуется (S102, T112z-e5, ux-game-solo
                // замечание 5): носитель пошёл — остатка отсчёта на экране нет ни в одном кадре
                game.ShowCountdown(null);
            }

            HudTexts.ShowChrome(game, t, duration, score, !opts.NoSensor && session != null && score != null,
                flags.Paused, speedFactor);
        }


        internal string? LegHudLine(CultureInfo inv, bool seen) =>
            HudTexts.LegLine(inv, opts.NoSensor || session == null, seen, soloBody.Calibration, Clock);
    }
}
