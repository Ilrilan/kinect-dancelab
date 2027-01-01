// Features/AttemptLiveRun.cs — живой тик фичи попытки (ход одного игрока: калибровка,
// канонизация, скоринг, краска костей с гейтом покрытия, мгновенный процент позы, сброс
// показа тела и сброс калибровки) как сущность (T111f8af3, specs/player/architecture.md,
// правило о выделенных сущностях): тела переехали из Features/AttemptFeature.cs слово в слово
// (принцип 11). Данные фичи и окна сущность читает через узкую поверхность IAttemptLiveHost
// (реализует AttemptFeature), показ — через IGhostUserView; данные попытки (PlayState), флаги
// хода (AttemptFlags), личное состояние человека (IAttemptBody), показ тела (UserBodyDisplay)
// и пикер игрока переданы конструктором, сцена — ленивая фабрика (правило 9).
using System;
using System.Collections.Generic;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи и окна для живого тика (T111f8af3): только члены,
    /// которые читают перенесённые тела. Правило покрытия и оценка позы приходят от фичи
    /// (правило 9 шаблона выноса), длина ноги — от профиля игрока.</summary>
    internal interface IAttemptLiveHost
    {
        /// <summary>Сенсорная сессия; null — сенсора нет.</summary>
        PlayerSession? Session { get; }
        /// <summary>Настройка игры: без сенсора живого хода нет.</summary>
        Options Opts { get; }
        /// <summary>Эталонный трек записи.</summary>
        CanonicalTrack? Track { get; }
        /// <summary>Игра вдвоём: тик уходит в UpdateLiveDuo.</summary>
        bool DuoAttemptOn();
        /// <summary>Ход попытки вдвоём (duel, T107d).</summary>
        void UpdateLiveDuo(double t);
        /// <summary>Гейт подсветки (T14/P0.4, хвост E12): валидных костей достаточно.</summary>
        bool CoverageOk(AttemptComparison comparison);
        /// <summary>Мгновенный процент позы: та же кривая мёртвой зоны/насыщения, что у скорера (S22).</summary>
        double PoseScore01(double meanDevRad);
        /// <summary>Длина ноги из профиля игрока (S61, T72b): без своей калибровки — нога профиля.</summary>
        double ProfileLegM();
    }

    /// <summary>Живой тик фичи попытки (T111f8af3): ход одного игрока — калибровка, пол,
    /// канонизация, оценка, краска костей с гейтом покрытия, мгновенный процент позы для паузы
    /// (S22); сброс показа без человека и сброс калибровки при смене трекера. Данные фичи и
    /// окна — через IAttemptLiveHost, показ — через IGhostUserView (принцип 11,
    /// specs/player/architecture.md).</summary>
    internal sealed class AttemptLiveRun
    {
        private readonly IAttemptLiveHost host;
        private readonly IGhostUserView game; // фигура пользователя у призрака: SetGhostUser
        private readonly PlayState state;
        private readonly AttemptFlags flags;
        private readonly IAttemptBody soloBody;
        private readonly UserBodyDisplay userDisplay;
        private readonly PlayerPicker playerPicker;
        private readonly Func<ISceneActions> sceneFactory; // лениво: сцена зовёт ход танца в ответ (правило 9, T111f5b3-2)

        /// <summary>Часы живого хода (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public AttemptLiveRun(IAttemptLiveHost host, IGhostUserView game, PlayState state, AttemptFlags flags,
            IAttemptBody soloBody, UserBodyDisplay userDisplay, PlayerPicker playerPicker, Func<ISceneActions> sceneFactory)
        {
            this.host = host;
            this.game = game;
            this.state = state;
            this.flags = flags;
            this.soloBody = soloBody;
            this.userDisplay = userDisplay;
            this.playerPicker = playerPicker;
            this.sceneFactory = sceneFactory;
        }

        // --- члены прежнего окружения фичи, чтение через переданные поверхности: имена
        // сохранены — перенесённые тела не менялись ---
        private PlayerSession? session => host.Session;
        private Options opts => host.Opts;
        private CanonicalTrack? track => host.Track;
        private AttemptScorer? scorer => soloBody.Scorer;
        private DateTime? lastUserSeen { get => state.LastUserSeen; set => state.LastUserSeen = value; }
        private double livePose01 { get => state.LivePose01; set => state.LivePose01 = value; }   // мгновенный процент позы для HUD паузы (S22), пересчёт каждый кадр
        private bool livePoseValid { get => state.LivePoseValid; set => state.LivePoseValid = value; }  // гейт покрытия для «поза: NN%» (T14/P0.4): ниже — «поза: —»
        private bool DuoAttemptOn() => host.DuoAttemptOn();
        private void UpdateLiveDuo(double t) => host.UpdateLiveDuo(t);
        private bool CoverageOk(AttemptComparison comparison) => host.CoverageOk(comparison);
        private double PoseScore01(double meanDevRad) => host.PoseScore01(meanDevRad);
        private double ProfileLegM() => host.ProfileLegM();
        private void CollectFloorSample(ReconstructedPose pose, long deviceTimeUs) => Scene.CollectFloorSample(pose, deviceTimeUs);
        private ISceneActions Scene => sceneFactory();

        /// <summary>Живой пользователь: ближайший к сенсору (минимум |z| корня), калибровка, канонизация, скоринг,
        /// краска костей с гейтом покрытия, мгновенный процент позы для паузы (S22). Сам код одного
        /// игрока — StepUserBody (T107d), общий с попыткой вдвоём; при игре вдвоём тик уходит в
        /// UpdateLiveDuo.</summary>
        internal void UpdateLive(double t)
        {
            if (DuoAttemptOn())
            {
                UpdateLiveDuo(t); // ход попытки вдвоём (duel, T107d)
                return;
            }

            var s = session;
            if (opts.NoSensor || s == null)
            {
                ResetUserDisplay();
                return;
            }

            if (track == null || scorer == null) { ResetUserDisplay(); return; } // ступень PreGame: записи нет (S66, T70)

            var frame = s.Latest;
            if (frame == null || frame.Users.Count == 0)
            {
                ResetUserDisplay();
                return;
            }

            var userId = playerPicker.PlayerId; // игрок — выход пикера (S131, T131b1), не «ближайший к сенсору»
            if (userId == null || !s.TryGetUser(userId.Value, out var pose, out var lengths))
            {
                ResetUserDisplay();
                return;
            }

            // поза человека: калибровка, пол, канонизация, оценка, покрытие, сравнение — код одного
            // игрока (T107d); соло подаёт личное состояние окна soloBody и ногу профиля; в показе
            // (S106, T109o2) оценка не ведётся — кадр нужен только позе остановки
            var comparison = StepUserBody(soloBody, t, pose, lengths, null, frame.DeviceTimeUs, ProfileLegM(),
                out var userFrame, score: !flags.PreviewMode);
            if (flags.PreviewMode)
            {
                game.SetGhostUser(null, null); // призрак игрока в показе отключён (S106)
                return;
            }

            if (comparison == null || userFrame == null)
            {
                ResetUserDisplay();
                return;
            }

            // гейт подсветки (T14/P0.4, хвост E12): валидных костей меньше MinCoverageBones — кадр
            // без краски, призрак пользователя остаётся нейтральным
            var covered = CoverageOk(comparison);
            game.SetGhostUser(userFrame, covered ? comparison.BoneDeviationRad : null);

            // мгновенный процент позы (S22): та же кривая мёртвой зоны/насыщения, что у скорера,
            // но по текущему кадру без окна истории; живёт только для отображения в HUD паузы
            livePose01 = PoseScore01(comparison.MeanDeviationRad);
            livePoseValid = covered;

            if (comparison.Coverage > 0)
            {
                lastUserSeen = Clock.UtcNow;
            }
        }


        /// <summary>
        /// Код одного игрока (specs/player/duel.md, раздел 4 «Ход попытки», T107d): калибровка
        /// длин костей, пол, канонизация, оценка, накопление покрытия и сравнение для краски. Личное
        /// для человека — в body (калибровка, буферы, разворот взгляда, счётчик, последняя оценка,
        /// накопители, «попытка в ходу»), общее на кадр — на окне (пол floorYm и его калибровка).
        /// На вход: поза человека и его длины костей, а для демонстрации без сенсора — готовый
        /// канонический кадр readyFrame вместо них; длина ноги из профиля игрока и время трека.
        /// Оценка обновляется на новый момент времени трека и не на паузе, как у одиночной игры.
        /// Возвращает сравнение последнего кадра для краски и канонический кадр для призрака;
        /// null — кадра не было. Тело шага — в UserBodyStep.Step (T111f8u).
        /// </summary>
        internal AttemptComparison? StepUserBody(IAttemptBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score = true)
        {
            return UserBodyStep.Step(() => track, body, t, pose, lengths, readyFrame, deviceTimeUs, profileLegM, flags.Paused, score,
                CollectFloorSample, () => Scene.FloorYm, ReferenceEquals(body, soloBody) ? FollowSoloCalibration : null, out userFrame, Clock);
        }

        /// <summary>Применение закрытой калибровки соло (T111f8u): тело — в UserBodyDisplay
        /// (T111f8sl15); проверка ReferenceEquals(body, soloBody) вычисляется при вызове
        /// пересылки, а не после Collect: обе чистые.</summary>
        private void FollowSoloCalibration(CalibrationResult done) => userDisplay.FollowSoloCalibration(done);


        /// <summary>Пользователя нет: без призрака и без процента позы в HUD паузы; разворот
        /// направления взгляда сбрасывается, кадр игрока сбрасывается. Тело — в UserBodyDisplay
        /// (T111f8sl15).</summary>
        internal void ResetUserDisplay() => userDisplay.ResetUserDisplay();


        /// <summary>Смена трекера сбрасывает калибровку ноги и оценку пола (T19): авто-рестарт
        /// сессии триала этот сброс не вызывает. Тело — в UserBodyDisplay (T111f8sl15).</summary>
        internal void ResetBodyCalibration() => userDisplay.ResetBodyCalibration();
    }
}
