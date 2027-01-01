// Features/UserBodyDisplay.cs — сброс и показ тела человека (T111f8sl15, задача T111f8
// «Размеры файлов», specs/player/architecture.md, правило о размерах файлов): тела
// FollowSoloCalibration, ResetUserDisplay и ResetBodyCalibration вынесены из
// Features/AttemptFeature.cs слово в слово; владелец пропорций призрака ghostLen переехал
// сюда, фича читает и пишет их через свойство-пересылку с прежним именем (его зовут окно,
// карточка записи и Duo). Показ — через IAttemptView, личное состояние человека —
// IAttemptBody, данные попытки — PlayState, трек и сцена — ленивые делегаты (правило 9).
using System;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Сброс и показ тела человека (T111f8sl15): применение закрытой калибровки соло
    /// к пропорциям призрака, сброс показа без человека и сброс калибровки при смене трекера;
    /// тела прежних методов фичи попытки слово в слово.</summary>
    internal sealed class UserBodyDisplay
    {
        private readonly IAttemptStageView game;
        private readonly IAttemptBody soloBody;
        private readonly PlayState state;
        private readonly Func<CanonicalTrack?> trackProvider;
        private readonly Func<ISceneActions> sceneProvider;

        // --- личное состояние одиночной игры: пропорции призрака переехали из фичи, начальное
        // значение прежнее ---
        private GhostLengths ghostLen = GhostLengths.FromLeg(0.8); // пропорции призрака; поле переехало из окна (T111f5b); читает Duo через пересылку фичи, только чтение (T112a4-a2)

        /// <summary>Пропорции призрака (S123, T110g): пересылка фичи с прежним именем ghostLen;
        /// только чтение: длины ставит сам класс (SetTrackGhostLengths, FollowSoloCalibration).</summary>
        internal GhostLengths GhostLen => ghostLen;

        /// <summary>Конструктор запоминает переданное (шаблон выноса, п. 2).</summary>
        internal UserBodyDisplay(IAttemptStageView game, IAttemptBody soloBody, PlayState state,
            Func<CanonicalTrack?> trackProvider, Func<ISceneActions> sceneProvider)
        {
            this.game = game;
            this.soloBody = soloBody;
            this.state = state;
            this.trackProvider = trackProvider;
            this.sceneProvider = sceneProvider;
        }

        // --- члены прежнего окружения фичи, чтение через переданные поверхности ---
        private HeadingUnwrapper userHeading => soloBody.Heading;
        private CanonicalTrack? track => trackProvider();
        private ISceneActions Scene => sceneProvider();

        /// <summary>Применение закрытой калибровки соло (T111f8u): три прежние строки блока
        /// StepUserBody слово в слово. Проверка ReferenceEquals(body, soloBody) вычисляется при
        /// вызове пересылки, а не после Collect: обе чистые, порядок наблюдаемых действий не меняется.</summary>
        internal void FollowSoloCalibration(CalibrationResult done)
        {
            // соло: длины призрака следуют за калибровкой человека, как раньше; в игре вдвоём
            // центральный призрак эталона от калибровки игроков не зависит (зоны — T107e)
            ghostLen = GhostLengths.FromLeg(done.LegM);
            ghostLen.UpperArm = done.UpperArm > 0 ? done.UpperArm : ghostLen.UpperArm;
            ghostLen.LowerArm = done.LowerArm > 0 ? done.LowerArm : ghostLen.LowerArm;
            game.SetGhostLengths(ghostLen);
        }

        /// <summary>Пользователя нет: без призрака и без процента позы в HUD паузы; разворот
        /// направления взгляда сбрасывается — при новом появлении направление начинается заново;
        /// кадр игрока сбрасывается, чтобы поза остановки не держалась на застывшем кадре.</summary>
        internal void ResetUserDisplay()
        {
            game.SetGhostUser(null, null);
            soloBody.LastFrame = null;
            state.LivePose01 = 0;        // прежнее livePose01 = 0: поле переехало в PlayState (T111f8t)
            state.LivePoseValid = false; // прежнее livePoseValid = false
            userHeading.Reset();
        }

        /// <summary>Смена трекера сбрасывает калибровку ноги и оценку пола (T19): длины костей и лодыжки
        /// переживают перезапуск сессии, но конвенции суставов и координат у трекеров разные. Авто-рестарт
        /// сессии триала этот сброс НЕ вызывает.</summary>
        internal void ResetBodyCalibration()
        {
            soloBody.Calibration.Reset();
            Scene.ResetFloor();
            if (track != null)
            {
                game.SetGhostLengths(SetTrackGhostLengths(track));
            }
        }

        /// <summary>Длины призрака по треку (T112a4-a): то же выражение, что ставит ResetBodyCalibration;
        /// возвращённые длины идут призраку и холстам второй сцены (IAttemptActions.SetAttemptTrack).</summary>
        internal GhostLengths SetTrackGhostLengths(CanonicalTrack track)
        {
            ghostLen = GhostLengths.FromLeg(track.LegLengthM);
            return ghostLen;
        }
    }
}
