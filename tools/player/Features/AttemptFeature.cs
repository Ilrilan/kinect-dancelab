// Features/AttemptFeature.cs — ход танца (запуск, пауза, отсчёт, ожидание позы, поза остановки,
// итоги, экрани паузы) как фича (T111f5b, specs/player/architecture.md, раздел «Фичи»,
// шаблон выноса фичи): состояние и методы области переехали из MainWindow.Play.cs и
// MainWindow.PlayGate.cs слово в слово (принцип 11). Окно и вид общаются с фичей через две
// узкие поверхности: IAttemptView — показ (реализует GameChrome, GameChrome.Attempt.cs),
// IAttemptHost — члены окна вне области (реализует MainWindow явными реализациями).
// T111f8af6: сборку графа объектов (флаги хода, держатели поверхностей, сущности) ведёт корень
// композиции AttemptParts (Features/AttemptParts.cs); фича создаёт его одной строкой, держит
// в поле parts, реализует IAttemptCoreActions для держателей и оставляет фасад прежним.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;
using DanceLab.View;

namespace DanceLab.Player
{

    /// <summary>Фича хода танца: живой ход и HUD, пауза и продолжить, попытка и отсчёт, ожидание
    /// начальной позы, поза остановки, итоги, экрани паузы, следящий кадр и калибровка одного
    /// игрока (specs/player/dance-flow.md; T111f5b). Устройства (журнал, носители,
    /// следящий кадр, пикер, трекеры позы) фича получает напрямую; личное состояние игроков —
    /// через узкие поверхности IAttemptBody/IAttemptDuoRun (T111f5b2: адаптеры окна вместо
    /// вложенных типов окна), остальные члены окна — через IAttemptHost. Контролы вида фиче
    /// не передаются (T111f5e, правило 9 шаблона): весь показ — через IAttemptView.</summary>
    internal sealed class AttemptFeature : IAttemptActions, IAttemptCoreActions
    {
        private readonly AttemptParts parts; // корень композиции (T111f8af6): сборка и сущности хода танца

        /// <summary>Корень композиции для проверок проводки часов (T112s-a9): AttemptParts
        /// присваивает переданные часы своим сущностям, читает тест без окна.</summary>
        internal AttemptParts Parts => parts; // internal: тесты часов рестарта (T112s-a9)
        private readonly CarrierState carrierState; // держатель состояния носителей, владелец — окно (T111f8y)
        private readonly ICarrierView media; // вид носителя окна (T112s-c6d)
        private readonly DispatcherTimer countdownTimer;

        // --- члены окна вне области, которые перенесённые тела зовут по именам: чтение и запись
        // через поверхность, имена сохранены — перенесённые тела не менялись (как в TutorialFeature) ---
        private bool mediaOk => carrierState.MediaOk;
        private int countdownRemaining { get => parts.State.CountdownRemaining; set => parts.State.CountdownRemaining = value; }
        private bool musicEnded { get => carrierState.MusicEnded; set => carrierState.MusicEnded = value; }

        // --- состояние области (перенесено из MainWindow.cs: строки полей одной области удалены
        // из главного файла окна; поле переезжает, если его пользователи — только файлы этой
        // области и инициализатор не зависит от членов окна) ---
        private readonly PlayState state = new PlayState(); // данные попытки (T111f8t): семь признаков хода с C1c выводятся из шага автомата и данных носителя (AttemptFlags)
        internal GhostLengths ghostLen => parts.UserDisplay.GhostLen; // пропорции призрака; поле переехало в UserBodyDisplay (T111f8sl15); читает Duo (duoZone) через пересылку, только чтение (T112a4-a2)

        // --- владельцы флагов хода танца (T111f3-lite): семь признаков с C1c только читаются — они выводятся
        // из шага автомата и данных носителя (AttemptFlags); данные носителя пишут команды IAttemptActions ---
        internal bool Paused => parts.Flags.Paused;
        internal bool PreviewMode => parts.Flags.PreviewMode;
        internal int CountdownRemaining { get => countdownRemaining; set => countdownRemaining = value; }
        internal bool ResumeCountdown => parts.Flags.ResumeCountdown;
        internal bool StopPoseRollback => parts.Flags.StopPoseRollback;
        internal bool StartGate => parts.Flags.StartGate;
        internal bool FinalShown => parts.Flags.FinalShown;
        internal bool PauseMenuOpen => parts.Flags.PauseMenuOpen;
        internal double StopPoseStartClock => parts.State.StopPoseStartClock; // чтение окна и регрессий, правило 10

        /// <summary>Конструктор фичи запоминает нужные фече объекты и строит корень композиции
        /// AttemptParts (T111f8af6): сборку флагов хода, держателей поверхностей и сущностей
        /// ведёт он; контролы вида не передаются (T111f5e): показ — через IAttemptView.</summary>
        public AttemptFeature(IAttemptHost host,
            IAttemptView game,
            SessionJournal? journal,
            RestartState restartState,
            CarrierState carrierState,
            ICarrierView media,
            ICarrierView media2,
            ICarrierView speedMedia,
            FrameFollower follower,
            PlayerPicker playerPicker,
            IAttemptBody soloBody,
            IAttemptDuoRun[] duoPlayers,
            StopPoseTracker[] stopPoseTrackers,
            StopPoseParams stopPoseParams,
            DispatcherTimer countdownTimer,
            Func<IRecordCardActions> card,
            Func<IMediaActions> mediaActions,
            Func<IHistoryActions> history,
            Func<ILoginActions> login,
            Func<IViewsActions> views,
            Func<ISceneActions> scene,
            IAttemptFlow flow, IClock? clock = null)
        {
            this.carrierState = carrierState;
            this.media = media;
            this.countdownTimer = countdownTimer;
            parts = new AttemptParts(host, game, journal, restartState, carrierState, media, media2,
                speedMedia, follower, playerPicker, soloBody, duoPlayers, stopPoseTrackers,
                stopPoseParams, countdownTimer, card, mediaActions, history, login, views, scene,
                flow, core: this, clock);
        }

        /// <summary>Шаг кадра видео (S21, T12 → T22 → S34): тело — в VideoFrameStep (T111f8sl15);
        /// возвращает итоговый зум, панораму и рамку танцора; видео не готово — зум слайдера,
        /// нули и невалидная рамка.</summary>
        internal (double Zoom, double PanX, double PanY, ScreenBox Box) StepVideoFrame(double t) => parts.VideoFrame.Step(t);


        /// <summary>Обёртка тика (поведение не изменилось): шаг следящего кадра без использования результата.</summary>
        internal void UpdateVideoFrame(double t) => _ = StepVideoFrame(t);


        /// <summary>Живой пользователь: ближайший к сенсору, калибровка, канонизация, скоринг,
        /// краска костей с гейтом покрытия, мгновенный процент позы для паузы (S22); при игре
        /// вдвоём тик уходит в UpdateLiveDuo. Тело — в AttemptLiveRun (T111f8af3).</summary>
        internal void UpdateLive(double t) => parts.LiveRun.UpdateLive(t);

        /// <summary>Код одного игрока (specs/player/duel.md, раздел 4 «Ход попытки», T107d):
        /// калибровка, пол, канонизация, оценка, накопление покрытия и сравнение для краски.
        /// Тело — в AttemptLiveRun (T111f8af3).</summary>
        internal AttemptComparison? StepUserBody(IAttemptBody body, double t, ReconstructedPose? pose,
            IReadOnlyDictionary<string, LimbLengths>? lengths, CanonicalFrame? readyFrame,
            long deviceTimeUs, double profileLegM, out CanonicalFrame? userFrame, bool score = true)
            => parts.LiveRun.StepUserBody(body, t, pose, lengths, readyFrame, deviceTimeUs, profileLegM, out userFrame, score);

        /// <summary>Пользователя нет: без призрака и без процента позы в HUD паузы.
        /// Тело — в AttemptLiveRun (T111f8af3).</summary>
        internal void ResetUserDisplay() => parts.LiveRun.ResetUserDisplay();

        /// <summary>Смена трекера сбрасывает калибровку ноги и оценку пола (T19): авто-рестарт
        /// сессии триала этот сброс не вызывает. Тело — в AttemptLiveRun (T111f8af3).</summary>
        internal void ResetBodyCalibration() => parts.LiveRun.ResetBodyCalibration();

        /// <summary>Табло отладки и паузы (S15, T18, S22). Тело — в AttemptHudOps (T111f8af3).</summary>
        internal void UpdateHud(double t) => parts.HudOps.UpdateHud(t);

        /// <summary>Игровой экран (S53, S54): время трека и оценка теми же числами, что HUD
        /// отладки; только в игровом оформлении. Тело — в AttemptHudOps (T111f8af3).</summary>
        internal void UpdateGameChrome(double t) => parts.HudOps.UpdateGameChrome(t);

        /// <summary>Статус калибровки длин ног в HUD (T18, аудит P1.7). Тело — в AttemptHudOps
        /// (T111f8af3).</summary>
        internal string? LegHudLine(CultureInfo inv, bool seen) => parts.HudOps.LegHudLine(inv, seen);


        /// <summary>Обновить состояние экранов ракурсов паузы (T109le): подсветка, «Второй ›»,
        /// ряды после смены второго ракурса или числа ракурсов при открытом экране.</summary>
        internal void RefreshPauseCameraScreens() => parts.PauseScreens.RefreshPauseCameraScreens();


        /// <summary>Закрыть экраны ракурсов паузы (S148, T109le): возврат в меню паузы,
        /// если оно было открыто; зовут выбор положения, «нет» головой, уход из записи, отказ
        /// носителя и смена оформления. Шаг не пишет (B7c): на ступени Play его пишет автомат
        /// по строке (Cancel, Press PauseScreensClose, выбор ракурса) либо по событию
        /// PauseScreensClosed, когда экраны закрывает само окно; вне ступени Play записи шага нет.</summary>
        internal void ClosePauseCameraScreens() => parts.PauseScreens.ClosePauseCameraScreens();

        /// <summary>Ядро закрытия экранов ракурсов паузы (T111f3c1a): прежнее тело без
        /// перехода; зовут вход и чужие группы (постановка и снятие паузы, рестарт,
        /// старт попытки, конец носителя, уход из записи).</summary>
        private void ClosePauseCameraScreensCore() => parts.PauseScreens.ClosePauseCameraScreensCore();

        /// <summary>Ядро открытия экрана положений (B5): прежние строки входа слово в слово;
        /// зовут совместимый вход и действия по эффекту. Шаг не пишет: его пишет автомат.</summary>

        /// <summary>Действие строки «PauseCameraOpen» на паузе (B5): экран положений открывается
        /// на уже стоящей паузе. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PauseCameraOpen() => parts.PauseScreens.PauseCameraOpen();

        /// <summary>Действие строки «экран положений» на идущем треке (B5): пауза с меню и экран
        /// положений, тем же порядком, что «◉» (S103, T109le3). Шаг не пишет: его пишет автомат.</summary>
        internal void PauseAndOpenPauseCamera() => parts.PauseScreens.PauseAndOpenPauseCamera();

        /// <summary>Действие строки «PauseCameraClose» (B5): закрыть экраны ракурсов паузы,
        /// возврат в меню паузы. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PauseCameraClose() => parts.PauseScreens.PauseCameraClose();

        /// <summary>Условия строк «экран положений» (B5): только читают.</summary>
        internal bool GameUi() => parts.PauseScreens.GameUi();

        internal bool CameraScreensOnPlay() => parts.PauseScreens.CameraScreensOnPlay();


        // --- Тонкие методы экранов паузы (T111f3b3, спека play-states.md, «Действия»):
        // шаг уже решён таблицей, никаких проверок состояния — только операция вида. ---

        /// <summary>Действие PauseViewsOpen (S146, S148): экран «Ракурсы эталона» поверх экрана
        /// положений — операция вида OpenPauseViews. С задачи B5 шаг пишет автомат по строке,
        /// метод шага не пишет.</summary>
        internal void OpenPauseViewsScreen() => parts.PauseScreens.OpenPauseViewsScreen();

        /// <summary>Действия PauseViewsClose и Cancel шага PauseViews (S146, T111f3b3):
        /// возврат с «Ракурсов эталона» на экран положений — операция вида. С задачи B5
        /// шаг пишет автомат по строке, метод шага не пишет.</summary>
        internal void ClosePauseViewsToCamera() => parts.PauseScreens.ClosePauseViewsToCamera();

        /// <summary>Действие PauseSecondRowOpen (S146, T111f3b3): ряд второго ракурса —
        /// операция вида OpenPauseSecondRow.</summary>
        internal void OpenPauseSecondRow() => parts.PauseScreens.OpenPauseSecondRow();

        /// <summary>Действие PauseMainRow (S146, T111f3b3): возврат в основной ряд —
        /// операция вида OpenPauseMainRow.</summary>
        internal void OpenPauseMainRow() => parts.PauseScreens.OpenPauseMainRow();

        /// <summary>Действие PauseCameraPage (S146, T110y2, T111f3b3): листание экрана
        /// положений, шаг +1 (PageNext) или −1 (PagePrev) — операция вида.</summary>
        internal void TurnPauseCameraPage(int step) => parts.PauseScreens.TurnPauseCameraPage(step);

        /// <summary>Состояние хода, которое ставят проверки и снимки (T111f3c1b, спека
        /// play-states.md, «Этап T111f3c1»): пишет ровно то, что писали водители снятыми
        /// установщиками IGameChecks, и больше ничего — без носителей, вида и журнала. Признаки хода
        /// выводятся из шага автомата (AttemptFlags, C1c-1): метод ставит данные носителя по шагу
        /// (C1c-2: на шагах, где носитель стоит, — стоит, иначе идёт; в показе данные не меняются) и на
        /// ступени Play остаток отсчёта для шага Countdown, поэтому принимает и шаги, где носитель стоит
        /// (меню паузы, экраны паузы, ожидание позы): их ставят снимки состояний перед прямым открытием
        /// вида. Шаг автомата не пишет: его пишет окно (IGameChecks.StagePlay) тем же единственным
        /// методом записи FlowMachine.Jump (с задачи C2 изменения автомата, specs/player/
        /// architecture-change.md, прямо из окна). Шаги с суффиксом .Stop и прочие имена —
        /// ArgumentException: их ставит только автомат по строке. Тело — в AttemptStageOps (T111f8af5).</summary>
        internal void StagePlay(string step) => parts.StageOps.StagePlay(step);


        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Продолжение идёт одним путём с «Продолжить» меню (S102): пауза,
        /// поставленная позой остановки, — откат на момент начала позы и отсчёт «Приготовиться»
        /// (ResumeFromPause); пауза без позы — с места, без отката и без отсчёта. На финале и
        /// на конце трека прежний путь TogglePlay: Space там рестартует с нуля (T20).
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void PlayOrResume() => parts.Playback.PlayOrResume();


        /// <summary>Меню паузы (S103): открыть или закрыть. Открывается на любой паузе трека;
        /// отметка отката задаётся отдельно (только у паузы позой остановки, S102). При открытии
        /// строка подсказки получает свой текст паузы, без «и назад» (S148, T110y1b).
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void SetPauseMenu(bool open) => parts.Playback.SetPauseMenu(open);

        /// <summary>Ядро меню паузы (T111f3c1a): прежнее тело без перехода; зовут вход
        /// и чужие группы (продолжение, рестарт, старт попытки, показ, загрузка записи).
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void SetPauseMenuCore(bool open) => parts.Playback.SetPauseMenuCore(open);


        /// <summary>
        /// «Продолжить» в меню паузы (S102, S103): с отметкой отката — носитель ставится на момент
        /// начала позы (для видео media.Position; для музыки тем же путём, что перемотка, с
        /// закрытием окна защиты часов, specs/player/sound.md, раздел 4), затем короткий
        /// отсчёт 3 секунды «Приготовиться» и продолжение; отметка снимается. Без отметки —
        /// продолжение с места паузы, как раньше (вход TogglePlay, переход внутри него).
        /// Шаг не пишет (B7d): охраны и действие по эффекту.
        /// Тело — в AttemptPlayback (T111f8w).
        /// </summary>
        internal void ResumeFromPause() => parts.Playback.ResumeFromPause();


        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Шаг не пишет (B7d): охраны и ядра действий по эффекту.
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void TogglePlay(bool fromStopPose = false) => parts.Playback.TogglePlay(fromStopPose);


        /// <summary>Действие по эффекту строки «Pause» (B1); тело в AttemptPlayback.</summary>
        internal void Pause() => parts.Playback.Pause();

        /// <summary>Действие по эффекту строки «Resume» (B1); тело в AttemptPlayback.</summary>
        internal void Resume() => parts.Playback.Resume();

        /// <summary>Действие по эффекту строки «ResumeTail» (B1); тело в AttemptPlayback.</summary>
        internal void ResumeTail() => parts.Playback.ResumeTail();

        /// <summary>Действие по эффекту строки «ResumeWithRollback» (B1); тело в AttemptPlayback.</summary>
        internal void ResumeWithRollback() => parts.Playback.ResumeWithRollback();

        /// <summary>Действие по эффекту строки «RestartFromEnd» (B1): продолжение с конца файла —
        /// подготовка продолжения и пуск с нуля действием Restart задачи B2; fromStep — прежний шаг
        /// строки для диагностики рестарта (C1c-2). Тело — в AttemptStageOps (T111f8af5).</summary>
        internal void RestartFromEnd(string fromStep = "") => parts.StageOps.RestartFromEnd(fromStep);

        /// <summary>Действие по эффекту строки «PrepareEnd» (B1); тело в AttemptPlayback.</summary>
        internal void PrepareEnd() => parts.Playback.PrepareEnd();

        /// <summary>Действие по эффекту строки «PrepareEndTail» (B1); тело в AttemptPlayback.</summary>
        internal void PrepareEndTail() => parts.Playback.PrepareEndTail();

        /// <summary>Действие по эффекту строки «PrepareEndRestart» (B1); тело в AttemptPlayback; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void PrepareEndRestart(string fromStep = "") => parts.Playback.PrepareEndRestart(fromStep);

        /// <summary>Действие по эффекту строки «PrepareEndHalted» (B1); тело в AttemptPlayback.</summary>
        internal void PrepareEndHalted() => parts.Playback.PrepareEndHalted();

        /// <summary>Действие по эффекту строки «PauseByStopPose» (B3): отметка отката и диагностика
        /// позы остановки, пауза с меню; показа здесь нет — его на шаге Preview ведёт действие
        /// PreviewEndByPose (B4); причину «поза остановки танца» ставит координатор (C1b).
        /// Тело — в AttemptStageOps (T111f8af5).</summary>
        internal void PauseByStopPose(int playerIndex) => parts.StageOps.PauseByStopPose(playerIndex);


        /// <summary>Текст кнопки плей/пауза всегда синхронен состоянию (кнопка и Space меняют одно и то же).
        /// Тело — в AttemptPlayback (T111f8w).</summary>
        internal void UpdatePlayButton() => parts.Playback.UpdatePlayButton();


        /// <summary>
        /// Конец носителя (specs/player/sound.md, раздел 3, T91): пауза и итоговый экран одним
        /// путём для конца видео (MediaEnded) и конца движения у музыки (тик окна). Пауза ставится
        /// явно: у музыки тик ловит конец движения раньше естественного конца файла; постановка на
        /// паузу законченного носителя (музыка короче движения, S4) ошибкой не является. У музыки,
        /// дошедшей до конца движения после конца файла, часы трека останавливаются вместе с носителем.
        /// Тело — в AttemptPlayback (T111f8w).
        /// </summary>
        internal void FinishPlayback() => parts.Playback.FinishPlayback();
        internal void AttemptFinish() => parts.Playback.AttemptFinish(); // действие по эффекту (B4)
        internal void PreviewEndByCarrier() => parts.Playback.PreviewEndByCarrier(); // действие по эффекту (B4)



        /// <summary>Попытка по программе (S14, S66): «Старт» карточки записи, «Сразу танцевать»,
        /// «Танцевать» после показа; пауза видео и обратный отсчёт 3-5 с поверх сцены, по нулю
        /// рестарт с нуля. Тела — те же, что у действий строк Start (B2): StartHeld или Start по
        /// условию начала (S104). Шаг пишется до тела (B7a, C1c-2): программный переход в шаг ядра
        /// рестарта — WaitStartPose или Countdown — стоит первым оператором, тело читает уже новый шаг.
        /// Тело — в AttemptStageOps (T111f8af5).</summary>
        internal void StartAttempt() => parts.StageOps.StartAttempt();

        /// <summary>Действие по эффекту строки «Start» ступени Play (B2); тело в AttemptRestart.</summary>
        internal void Start() => parts.Restart.Start();

        /// <summary>Действие по эффекту строки «StartHeld» ступени Play (B2); тело в AttemptRestart;
        /// fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void StartHeld(string fromStep = "") => parts.Restart.StartHeld(fromStep);



        internal void PreviewCountdownEnd() => parts.Restart.PreviewCountdownEnd(); // действие по эффекту (B4)

        /// <summary>Действие по эффекту строки «CountdownTickStep» (B2); тело в AttemptRestart.</summary>
        internal void CountdownTickStep() => parts.Restart.CountdownTickStep();

        /// <summary>Действие по эффекту строки «CountdownEnd» (B2); тело в AttemptRestart; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void CountdownEnd(string fromStep = "") => parts.Restart.CountdownEnd(fromStep);


        /// <summary>
        /// Финальный экран (T20, аудит P1.9): с оценкой — «Трек пройден», итоговый процент (Total01,
        /// крупно), грубые ошибки, среднее покрытие за трек (AttemptScore.Coverage — последний кадр,
        /// поэтому среднее копится по оценённым кадрам) и длительность (ClockSeconds на момент
        /// MediaEnded). Без оценки (lastScore null: --no-sensor, сенсор не видел танцора) — карточка
        /// «Трек закончен» с подсказкой, что делать дальше (S28): в игре «Подключите сенсор, чтобы
        /// получить оценку» и пояснение про «Старт» и «К трекам» (specs/player/labels.md,
        /// раздел 5), в отладке тексты прежние. Шаг не пишет (B7c): на ступени Play в Final автомат
        /// ведёт по концу носителя (AttemptFinish); драйверы проверок и снимки зовут метод напрямую
        /// и ставят шаг через IGameChecks.StagePlay(Final).
        /// </summary>
        internal void ShowFinalOverlay() => parts.FinalOverlay.ShowFinalOverlayByMode();

        /// <summary>Ядро показа итога по режиму игры (T111f3c1a): вдвоём — две колонки
        /// (duel, T107d), иначе — одиночная карточка; перехода не пишет — зовут вход
        /// и чужая группа (конец носителя).</summary>
        private void ShowFinalOverlayByMode() => parts.FinalOverlay.ShowFinalOverlayByMode();






        /// <summary>«К трекам» итоговой карточки (S151, T110y4): тот же путь в библиотеку, что
        /// у «К трекам» финала (S66, T70); голосом «к трекам» зовёт его же. Своего перехода
        /// не пишет (T111f3c1a): ядро прятанья — чужая группа, шаг решит следующий вход.</summary>
        internal void FinalToTracks() => parts.FinalOverlay.FinalToTracks();


        /// <summary>Прятать финальный экран: повтор («Старт», R, Space на конце) и «К трекам»;
        /// смена ракурса оверлей сознательно не прячет (T20, решение ПМ). Шаг не пишет (B7c):
        /// на ступени Play в нужный шаг ведёт автомат по строке (Restart, Start, Retry, ToTracks);
        /// драйверы проверок ставят шаг после вызова через IGameChecks.StagePlay.</summary>
        internal void HideFinalOverlay() => parts.FinalOverlay.HideFinalOverlayCore();

        /// <summary>Ядро прятанья финального экрана (T111f3c1a): прежнее тело без перехода;
        /// зовут вход и чужие группы (рестарт, старт попытки, «К трекам», показ).</summary>
        private void HideFinalOverlayCore() => parts.FinalOverlay.HideFinalOverlayCore();


        /// <summary>«Сначала» (значок ⟳, клавиша R, кнопка меню паузы, голос «сначала»). Через
        /// ожидание начальной позы (S104): вызовы пользователя идут с <paramref name="viaStartGate"/>
        /// = true — при сенсорной сессии трек остаётся стоять на нуле, идёт ожидание позы
        /// track.Sample(0), отсчёт попытки начнётся после него; без сенсора ожидания нет, поведение
        /// прежнее (S105). Вход для экранов до игры, загрузки записи и регрессий: шаг не пишет (B7d-2),
        /// на ступени Play рестарт ведёт автомат по строке.
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        internal void RestartFromZero(bool viaStartGate = false) => parts.Restart.RestartFromZero(viaStartGate);

        /// <summary>Действие по эффекту строки «Restart» ступени Play (B2); тело в AttemptRestart; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void Restart(string fromStep = "") => parts.Restart.Restart(fromStep);

        /// <summary>Действие по эффекту строки «RestartHeld» ступени Play (B2); тело в AttemptRestart; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void RestartHeld(string fromStep = "") => parts.Restart.RestartHeld(fromStep);

        /// <summary>Действие по эффекту строки «RestartCountdown» ступени Play (B2); тело в AttemptRestart; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void RestartCountdown(string fromStep = "") => parts.Restart.RestartCountdown(fromStep);

        /// <summary>Обёртка ядра рестарта по прежним условиям (B2, B7d-2): без шага и без возврата
        /// имени шага; зовут явная реализация IPlaybackOwner (TogglePlay на конце трека) и
        /// IAttemptActions.BeginPreview; на ступени Play шаг ведёт автомат по строке.
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        private void RestartFromZeroCore(bool viaStartGate = false) => parts.Restart.RestartFromZeroCore(viaStartGate);

        /// <summary>
        /// Тик позы остановки фичи (S101, S107): собирает кадры игроков в буфер наблюдателя
        /// StopPoseWatcher (тот же экземпляр от тика к тику, T111f8c, T111f8ad) —
        /// тем же каноническим кадром, что идёт в оценку (IAttemptBody.LastFrame из StepUserBody).
        /// По результату тика: вне идущего трека (не пауза, не отсчёт, не итоговая карточка) и на
        /// отрезках эталона — сброс трекеров, при срабатывании — событие StopPoseFired в автомат (B3), иначе —
        /// показ индикатора (S107, T110p): плашка с числом секунд до паузы ведёт видом
        /// (IAttemptView.SetStopPoseHold). Тело — в AttemptStopPoseOps (T111f8af1).
        /// </summary>
        internal void UpdateStopPoseTick(double t) => parts.StopPoseOps.UpdateStopPoseTick(t);


        /// <summary>Действие строки «PreviewEndByPose» (B4): поза остановки останавливает показ
        /// (S106, T109o2): конец показа без итога; причину «поза остановки танца» ставит
        /// координатор (C1b). Шаг не пишет: его пишет автомат по строке.
        /// Тело — в AttemptStopPoseOps (T111f8af1).</summary>
        internal void PreviewEndByPose() => parts.StopPoseOps.PreviewEndByPose();



        /// <summary>Сброс всех трекеров позы остановки: удержание и срабатывание начинаются заново.
        /// Индикатор позы прячется тем же сбросом: пауза, отсчёт, итоговая карточка, ожидание
        /// начальной позы, показ, срабатывание и загрузка записи зовут этот сброс (S107, T110p).
        /// Тело — в AttemptStopPoseOps (T111f8af1).</summary>
        internal void ResetStopPoseTrackers() => parts.StopPoseOps.ResetStopPoseTrackers();


        /// <summary>Интервалы эталона, где позу остановки держит сам танцор записи: считаются при
        /// загрузке записи и при смене скорости (контракт «Замер по каталогу»); порог удержания
        /// масштабируется скоростью внутри Find. Владелец интервалов — StopPoseWatcher (T111f8c).
        /// Тело — в AttemptStopPoseOps (T111f8af1).</summary>
        internal void RecomputeStopPoseIntervals() => parts.StopPoseOps.RecomputeStopPoseIntervals();


        /// <summary>Часы трека внутри эталонного интервала позы: распознавание на отрезке не работает.
        /// Тело — в AttemptStopPoseOps (T111f8af1).</summary>
        internal bool InReferenceStopPose(double t) => parts.StopPoseOps.InReferenceStopPose(t);


        /// <summary>Ожидание начальной позы включается, когда есть источник позы: сеанс сенсора,
        /// признак демонстрации сеанса или демонстрационный кадр ожидания (член HasPoseSource
        /// поверхности IAttemptStartGateHost, T112a6-b).
        /// Тело — в AttemptStartGateOps (T111f8af2).</summary>
        internal bool StartGateWanted() => parts.StartGateOps.StartGateWanted();

        /// <summary>Условие строки «CountdownRunning» спеки изменения (этап B, задача B2):
        /// таймер отсчёта попытки идёт; только читает.</summary>
        internal bool CountdownRunning() => countdownTimer.IsEnabled;

        /// <summary>Условие строки «CountdownNotLastTick» спеки изменения (этап B, задача B2):
        /// после тика отсчёт ещё не нулевой (остаток больше 1); только читает.</summary>
        internal bool CountdownNotLastTick() => countdownRemaining > 1;

        /// <summary>Условие строки «CarrierOpen» (B1): носитель открыт; только читает.</summary>
        internal bool CarrierOpen() => mediaOk;

        /// <summary>Условие строки «CarrierClosed» (B1): носитель не открыт; только читает.</summary>
        internal bool CarrierClosed() => !mediaOk;

        /// <summary>Условие строки «CarrierAtEnd» (B1): носитель на конце файла (T23); только читает.</summary>
        internal bool CarrierAtEnd() => media.HasDuration && MediaQuirks.IsAtEnd(media.Position, media.Duration); // прежнее: IsAtEnd(media.Position, media.NaturalDuration) = HasTimeSpan && ... (ревью T112s-c6d)

        /// <summary>Условие строки «MusicEnded» (B1): музыка кончилась, идёт хвост (S4, T98c); только читает.</summary>
        internal bool MusicEnded() => musicEnded;

        /// <summary>Условие строки «CarrierMoving» (B1): носитель идёт, не на паузе; только читает.</summary>
        internal bool CarrierMoving() => !parts.Flags.Paused;


        /// <summary>Удержание «встал» начинается заново у каждого игрока.
        /// Тело — в AttemptStartGateOps (T111f8af2).</summary>
        internal void ResetStartGateHold() => parts.StartGateOps.ResetStartGateHold();


        /// <summary>
        /// Тик ожидания начальной позы (S104-S105): сравнение кадров игроков с позой
        /// track.Sample(0), непрерывное удержание каждого игрока и строки подсказки ведёт
        /// StartGateWatcher (T111f8h) — результат тика значением; без сенсора кадр игрока —
        /// синтетический startGateDemoFrame. Здесь — решения о ходе танца: надпись и подсказка
        /// живут, пока идёт ожидание; полосу удержания ведёт SetStartGateProgress (доля —
        /// время, которое условие держится, к времени удержания из настроек, правило
        /// удержаний, T110v, specs/player/settings.md, T110ae2); когда условие
        /// удержано у каждого игрока, ожидание закрывается и идёт обычный отсчёт попытки
        /// (по его конце RestartFromZero пускает трек с нуля). Экран ожидания рисует
        /// GameChrome (надпись, подсказка, полоса), целей жеста он не создаёт.
        /// Тело — в AttemptStartGateOps (T111f8af2).
        /// </summary>
        internal void UpdateStartGateTick() => parts.StartGateOps.UpdateStartGateTick();


        /// <summary>Выход из ожидания начальной позы и полный отсчёт попытки — действие
        /// CountdownRestart строки WaitStartPose | StartPoseHeld (S104, T111f3b4): тело —
        /// прежние строки места удержания слово в слово, в прежнем порядке; зовёт регистрация
        /// действия в окне и двойник поверхности в проверках, внутри фичи вызовов нет.
        /// Шаг не пишет: цель Countdown ставит автомат по строке (B2).
        /// Тело — в AttemptRestart (T111f8x2).</summary>
        internal void CountdownRestart() => parts.Restart.CountdownRestart();

        // --- IAttemptActions: команды хода танца чужим фичам и окну (T111f3-lite). С T111f8af4
        // тела команд — в сущности AttemptFlowCommands, явные реализации — однострочные переходники;
        // носители (media.Pause() и другие) остаются у зовущих на своих местах. С C1c-2 команды
        // пишут данные носителя «стоит или идёт» (CarrierState.Halted): признак паузы хода из шага
        // автомата и этих данных выводит AttemptFlags ---
        bool IAttemptActions.CarrierHalted => carrierState.Halted;
        void IAttemptActions.Hold() => carrierState.Halted = true;
        void IAttemptActions.ResetForNewRecord() => parts.Commands.ResetForNewRecord();

        void IAttemptActions.LeaveToPreGame() => parts.Commands.LeaveToPreGame();

        void IAttemptActions.BeginPreview() => parts.Commands.BeginPreview();

        void IAttemptActions.PreviewEnded() => parts.Commands.PreviewEnded();

        void IAttemptActions.ResumeOrHold(bool resume) => parts.Commands.ResumeOrHold(resume);

        bool IAttemptActions.HoldAtZero(bool previewScreenOpen) => parts.Commands.HoldAtZero(previewScreenOpen);

        bool IAttemptActions.ApplyStepToCarrier() => parts.Commands.ApplyStepToCarrier();

        // --- Дополнение поверхности (T111f5b3-2): методы, которые чужие фичи зовут у хода
        // танца через проходные члены своих хостов. ---
        void IAttemptActions.UpdatePlayButton() => UpdatePlayButton();

        void IAttemptActions.StartAttempt() => StartAttempt();

        void IAttemptActions.HideFinalOverlay() => HideFinalOverlay();

        void IAttemptActions.RecomputeStopPoseIntervals() => RecomputeStopPoseIntervals();

        // --- Интервалы эталона позы остановки: владелец — наблюдатель StopPoseWatcher (T111f8c)
        // в сущности AttemptStopPoseOps (T111f8af1). Зовёт окно — пересылка для регрессий
        // (Regression/UiRegression.cs, Regression/DuoRegression.cs). ---
        internal IReadOnlyList<(double FromSec, double ToSec)> StopPoseIntervals => parts.StopPoseOps.StopPoseIntervals;

        internal void SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) => parts.StopPoseOps.SetStopPoseIntervals(intervals);

        IReadOnlyList<(double FromSec, double ToSec)> IAttemptActions.StopPoseIntervals => parts.StopPoseOps.StopPoseIntervals;

        void IAttemptActions.SetStopPoseIntervals(IReadOnlyList<(double FromSec, double ToSec)> intervals) => parts.StopPoseOps.SetStopPoseIntervals(intervals);

        void IAttemptActions.RestartFromZero() => RestartFromZero();

        void IAttemptActions.ClosePauseCameraScreens() => ClosePauseCameraScreens();

        void IAttemptActions.ResetBodyCalibration() => ResetBodyCalibration();

        // --- Состояние попытки (T112a4-a): владелец — фича попытки; зовут загрузчик карточки
        // и фича истории; тела — в сущностях AttemptOwnerHost и UserBodyDisplay ---
        void IAttemptActions.ResetAttemptState() => parts.Owner.ResetAttemptState();

        GhostLengths IAttemptActions.SetAttemptTrack(CanonicalTrack track)
        {
            parts.Owner.SetTrackScorer(track); // оценщик по эталону и параметрам попытки
            return parts.UserDisplay.SetTrackGhostLengths(track); // длины призрака по эталону — призраку и холстам второй сцены
        }

        bool IAttemptActions.AttemptOpen => parts.Owner.AttemptOpen;

        AttemptScore? IAttemptActions.LastScore => parts.Owner.LastScore;

        double IAttemptActions.CoverageSum => parts.Owner.CoverageSum;

        int IAttemptActions.CoverageCount => parts.Owner.CoverageCount;

        void IAttemptActions.CloseAttempt() => parts.Owner.CloseAttempt();

        // --- IAttemptCoreActions: ядро хода танца для держателей поверхностей (T111f8af6):
        // AttemptParts передаёт их держателям лямбдами core.X; по одной строке на член ---
        void IAttemptCoreActions.RestartFromZeroCore(bool viaStartGate) => RestartFromZeroCore(viaStartGate);
        void IAttemptCoreActions.ClosePauseCameraScreensCore() => ClosePauseCameraScreensCore();
        void IAttemptCoreActions.ShowFinalOverlayByMode() => ShowFinalOverlayByMode();
        void IAttemptCoreActions.HideFinalOverlayCore() => HideFinalOverlayCore();
        void IAttemptCoreActions.SetPauseMenuCore(bool open) => SetPauseMenuCore(open);
        void IAttemptCoreActions.UpdatePlayButton() => UpdatePlayButton();
        bool IAttemptCoreActions.StartGateWanted() => StartGateWanted();
        void IAttemptCoreActions.TogglePlay() => TogglePlay();
        void IAttemptCoreActions.ResetStopPoseTrackers() => ResetStopPoseTrackers();
        void IAttemptCoreActions.ResetStartGateHold() => ResetStartGateHold();
        void IAttemptCoreActions.StartHeld() => StartHeld();
        void IAttemptCoreActions.Start() => Start();
    }
}
