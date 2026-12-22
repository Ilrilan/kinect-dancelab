// Attempt/AttemptRestart.cs — отсчёт и рестарт попытки (T111f8x2, specs/player/trial-architecture.md,
// задача T111f8, строка T111f8t–T111f8x): старт попытки, полный отсчёт попытки и его тик, рестарт
// с нуля и выход из ожидания начальной позы — семь методов, перенесённые из
// Features/AttemptFeature.cs слово в слово. Таблица замен (T111f8x2): флаги хода — свойства
// держателя PlayState (state.*), состояние узла, чужие группы и шаг — узкая поверхность
// IRestartOwner (owner.*), которую реализует фича. Фича остаётся владельцем связей: шаг автомата
// по-прежнему пишется только StepTo фичи (через owner.StepTo).
using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Отсчёт и рестарт попытки (T111f8x2): старт попытки, полный отсчёт попытки и его
    /// тик, рестарт с нуля и выход из ожидания начальной позы. Состояние хода — в держателе
    /// PlayState; узел, чужие группы и шаг автомата — через IRestartOwner (шаг пишет только
    /// StepTo фичи).</summary>
    internal sealed class AttemptRestart
    {
        private readonly IAttemptView game; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly PlayState state;   // держатель флагов хода (T111f8t)
        private readonly MediaElement media, media2, speedMedia;
        private readonly DispatcherTimer countdownTimer;
        private readonly SessionJournal? journal;
        private readonly IRestartOwner owner; // узкая поверхность владельца (фичи) — правило 9 шаблона выноса

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public AttemptRestart(IAttemptView game, PlayState state, MediaElement media, MediaElement media2,
            MediaElement speedMedia, DispatcherTimer countdownTimer, SessionJournal? journal, IRestartOwner owner)
        {
            this.game = game;
            this.state = state;
            this.media = media;
            this.media2 = media2;
            this.speedMedia = speedMedia;
            this.countdownTimer = countdownTimer;
            this.journal = journal;
            this.owner = owner;
        }

        /// <summary>Полный отсчёт попытки заново (S14, T109m5): число секунд из «Отсчёт», текст и
        /// кольцо с полного значения, таймер перезапускается — тики прежнего отсчёта не долетают.
        /// Вход (T111f3c1a): в конце группы — переход Countdown.</summary>
        internal void RestartAttemptCountdown()
        {
            RestartAttemptCountdownCore();
            owner.StepTo(PlaySteps.Countdown); // отсчёт попытки 3-5 с (S14)
        }

        /// <summary>Ядро отсчёта попытки (T111f3c1a): прежнее тело без перехода; зовут вход
        /// и чужие группы (старт попытки, рестарт, выход из ожидания позы).</summary>
        private void RestartAttemptCountdownCore()
        {
            var idx = owner.CountdownIndex;
            state.CountdownRemaining = idx == 0 ? 3 : idx == 1 ? 4 : 5;
            game.SetCountdown(state.CountdownRemaining);
            game.SetCountdownOverlay(owner.UiMode != UiMode.Game); // в игре отсчёт рисует игровой слой
            game.ShowCountdown(state.CountdownRemaining);
            countdownTimer.Stop(); // старые тики прежнего отсчёта не долетают (T109m5)
            countdownTimer.Start();
        }


        /// <summary>Попытка (S14): пауза видео и обратный отсчёт 3-5 с поверх сцены; по нулю рестарт с нуля (скорер тоже сбрасывается).
        /// Кнопка «Старт» финального экрана (T20) идёт сюда же: оверлей прячится до отсчёта.
        /// Вход (T111f3c1a): промежуточный переход Paused после постановки на паузу (носитель
        /// стоит до отсчёта), затем шаг ядра рестарта — WaitStartPose — или Countdown.</summary>
        internal void StartAttempt()
        {
            journal?.Note("event", "попытка: " + (owner.Track != null ? owner.Seq : "без записи")
                + ", игроки " + owner.AttemptPlayersText()); // начало попытки (T110ad2, контракт «Явные причины»)
            owner.HideFinalOverlayCore(); // T20: новый заход — финального экрана быть не должно (ядро: своя группа, T111f3c1a)
            owner.SetPauseMenuCore(false); // старт попытки закрывает меню паузы (S103)
            owner.ClosePauseCameraScreensCore(); // и экраны ракурсов паузы (T109le)
            // отметка отката и отсчёт «Приготовиться» сняты: попытка начнётся с нуля (S102; T111f3c2b: явные значения в переходе ниже)
            game.ShowPrepare(null);
            if (owner.MediaOk && !state.Paused)
            {
                media.Pause();
                state.Held = true;
                owner.UpdatePlayButton();
            }

            owner.StepByFlags(state.Flags(game.PauseViewsOpen, game.PauseCameraOpen) with { StopPoseRollback = false, PauseMenuOpen = false, FinalShown = false }); // промежуточный шаг по полям после постановки носителя на паузу (до пуска или перезапуска отсчёта); откат, меню и итог закрыты группой выше (T111f3c2b)
            if (owner.ViewCount == 2 && owner.Media2Ok)
            {
                media2.Pause(); // старт попытки: носитель на паузе — оба вида стоят (S131)
            }

            if (owner.SpeedSoundFile != null)
            {
                speedMedia.Pause(); // старт попытки: носитель на паузе — и второй (T106b)
            }

            if (owner.StartGateWanted())
            {
                // Начало через ожидание начальной позы (S104, T109n): носитель на нуле и стоит,
                // отсчёт попытки начнётся после того, как поза track.Sample(0) удержана;
                // без сенсора ожидания нет — обычный отсчёт, как раньше (S105)
                owner.StepTo(RestartFromZeroCore(viaStartGate: true)); // шаг, который вернуло ядро (T111f3c1a)
                owner.UpdatePlayButton(); // после перехода: кнопка читает признак нового шага (T111f3c2b)
                return;
            }

            RestartAttemptCountdownCore(); // повторный клик во время отсчёта перезапускает отсчёт
            owner.StepTo(PlaySteps.Countdown); // отсчёт попытки (S14)
        }


        internal void CountdownTick()
        {
            state.CountdownRemaining--;
            if (state.CountdownRemaining > 0)
            {
                game.SetCountdown(state.CountdownRemaining);
                game.ShowCountdown(state.CountdownRemaining);
                return;
            }

            countdownTimer.Stop();
            journal?.Reason("часы: отсчёт"); // возобновление и рестарт по нулю отсчёта — не ввод (T110ad2, контракт «Явные причины»)
            game.SetCountdownOverlay(false); // отсчёт кончился: оверлей скрыт
            game.ShowCountdown(null);
            if (state.ResumeCountdown)
            {
                game.ShowPrepare(null);
                owner.ResumeAfterPrepareCountdown(); // конец отсчёта «Приготовиться»: продолжение с места отката (S102)
                return;
            }

            RestartFromZero();
        }


        /// <summary>«Сначала» (значок ⟳, клавиша R, кнопка меню паузы, голос «сначала») и путь пуска
        /// по концу отсчёта попытки. Через ожидание начальной позы (S104): вызовы пользователя идут
        /// с <paramref name="viaStartGate"/> = true — при сенсорной сессии трек остаётся стоять на
        /// нуле, идёт ожидание позы track.Sample(0), отсчёт попытки начнётся после него; без сенсора
        /// ожидания нет, поведение прежнее (S105). Внутренний вызов по концу отсчёта (CountdownTick)
        /// идёт без гейта: он и есть пуск после ожидания.</summary>
        internal void RestartFromZero(bool viaStartGate = false)
        {
            if (state.PreviewMode) { return; } // показ (S106, T109o2): «Сначала» в режиме показа не работает; без перехода (T111f3c1a)
            owner.StepTo(RestartFromZeroCore(viaStartGate)); // шаг, который вернуло ядро (T111f3c1a)
            owner.UpdatePlayButton(); // после перехода: кнопка читает признак нового шага (T111f3c2b)
        }

        /// <summary>Ядро рестарта с нуля (T111f3c1a): прежнее тело без перехода, возвращает шаг
        /// по своим условиям — WaitStartPose (через ожидание позы), Countdown (отсчёт
        /// перезапущен) или Playing (пуск с нуля); зовут вход и чужие группы (TogglePlay на
        /// конце трека, старт попытки, показ перед носителем).</summary>
        internal string RestartFromZeroCore(bool viaStartGate = false)   // была private: стала internal, её зовёт фича для группы воспроизведения (T111f8x2)
        {
            // «Сначала» во время отсчёта (T109m5): перезапускает отсчёт попытки с полного значения —
            // трек стоит на нуле, тики прежнего отсчёта не долетают, по конце отсчёта пуск с нуля
            // ровно один; до правки устаревший тик звал RestartFromZero повторно посреди танца
            var duringCountdown = countdownTimer.IsEnabled;
            // Ожидание начальной позы (S104, T109n): носитель ставится на нуль и стоит, как в ветке
            // перезапущенного отсчёта, но вместо отсчёта — ожидание позы track.Sample(0)
            var gateHere = viaStartGate && owner.StartGateWanted();
            var stoppedAtZero = duringCountdown || gateHere;
            if (owner.Regress != null)
            {
                // T106h: старт окна диагностики «Сначала» — состояние до каких-либо изменений
                owner.RestartDiagClock.Restart();
                owner.RestartDiagRun++;
                var dinv = CultureInfo.InvariantCulture;
                owner.RestartDiagLines.Add("диаг R#" + owner.RestartDiagRun.ToString(dinv) + " нажатие clock="
                    + owner.ClockSeconds().ToString("0.000", dinv) + " mediaOk=" + owner.MediaOk + " videoOk=" + owner.VideoOk
                    + " paused=" + state.Paused + " musicEnded=" + owner.MusicEnded
                    + " speedOpened=" + owner.SpeedSoundOpened + " speedStep=" + owner.SpeedSoundStep.ToString("0.0", dinv)
                    + " mediaRatio=" + media.SpeedRatio.ToString("0.00", dinv));
            }

            owner.AppendAttemptsForAll(done: false, sec: owner.ClockSeconds()); // прерванная попытка до сброса оценки (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            owner.HideFinalOverlayCore(); // T20: R, Space на конце, конец отсчёта попытки — финал прячет рестарт (ядро: своя группа, T111f3c1a)
            owner.SetPauseMenuCore(false); // рестарт закрывает меню паузы (S103): паузы больше нет
            owner.ClosePauseCameraScreensCore(); // и экраны ракурсов паузы (T109le)
            // отметка отката снята рестартом (жила до «Продолжить», S102); отсчёт «Приготовиться» перебит: читается из шага (T111f3c2b)
            game.ShowPrepare(null);
            owner.ResetStopPoseTrackers(); // удержание позы начинается заново на новой попытке (S101)
            owner.MusicEnded = false; // рестарт с нуля снова играет музыку с начала (S4, T98c)
            owner.ResetStartGateHold(); // удержание позы ожидания начинается заново (S104)
            state.Gate = gateHere; // рестарт и пуск по концу отсчёта гейт закрывают
            if (stoppedAtZero)
            {
                state.Held = true; // трек стоит на нуле до конца отсчёта (T109m5) или выхода из ожидания позы (T109n)
            }
            else
            {
                state.Held = false;
            }

            owner.SoloBody.LastScore = null;
            owner.SoloBody.LastScoredT = double.NaN;
            owner.SoloBody.CoverageSum = 0;
            owner.SoloBody.CoverageCount = 0;
            if (owner.Track != null)
            {
                owner.SoloBody.Scorer = new TrialScorer(owner.Track, owner.TrialParams);
            }

            owner.SoloBody.Heading.Reset(); // разворот взгляда живой позы (S39) начинается заново

            if (owner.DuoAttemptOn())
            {
                // закрепление игроков по местам на попытке и их счётчики (trial-duel,
                // раздел 4 «Ход попытки», T107d); счётчики пары созданы выше по track
                owner.StartDuoAttempt();
            }

            RestartMedia.FromZero(owner, media, media2, speedMedia, stoppedAtZero); // перезапуск носителей с нуля (T111f8x1)

            if (gateHere)
            {
                // Отсчёт отменён: ожидание начальной позы (S104) — отсчёт попытки начнётся,
                // когда поза будет удержана (UpdateStartGateTick), тики прежнего не долетают
                countdownTimer.Stop();
                state.CountdownRemaining = 0;
                game.SetCountdownOverlay(false); // ожидание позы: отсчёта нет, оверлей скрыт
                game.ShowCountdown(null);
            }
            else if (duringCountdown)
            {
                // Полный отсчёт попытки заново (T109m5): по его конце CountdownTick зовёт
                // RestartFromZero ещё раз — уже вне отсчёта, тот даёт единственный пуск с нуля
                RestartAttemptCountdownCore(); // ядро: переход пишет вход RestartFromZero (T111f3c1a)
            }

            // кнопка обновляется после перехода во входах (T111f3c2b): до перехода признак паузы читается по старому шагу
            return gateHere ? PlaySteps.WaitStartPose : (duringCountdown ? PlaySteps.Countdown : PlaySteps.Playing); // шаг по условиям ядра (T111f3c1a)
        }

        /// <summary>Выход из ожидания начальной позы и полный отсчёт попытки — действие
        /// CountdownRestart строки WaitStartPose | StartPoseHeld (S104, T111f3b4): тело —
        /// прежние строки места удержания слово в слово, в прежнем порядке; зовёт регистрация
        /// действия в окне и двойник поверхности в проверках, внутри фичи вызовов нет.
        /// Вход (T111f3c1a): в конце группы — переход Countdown.</summary>
        internal void CountdownRestart()
        {
            state.Gate = false; // условие выполнено: обычный отсчёт попытки (S104), по его конце RestartFromZero
            game.ShowStartGate(false);
            owner.ResetStartGateHold();
            if (!owner.MediaOk)
            {
                owner.FallbackClock.Restart(); // часы резерва снова с нуля: отсчёт после ожидания без скачка времени (T109zg)
            }

            RestartAttemptCountdownCore(); // ядро отсчёта: своя группа записей (T111f3c1a)
            owner.StepTo(PlaySteps.Countdown); // ожидание сменилось отсчётом попытки (S104)
        }
    }
}
