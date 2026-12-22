// Attempt/AttemptRestart.cs — отсчёт и рестарт попытки (T111f8x2, specs/player/trial-architecture.md,
// задача T111f8, строка T111f8t–T111f8x): действия по эффекту строк рестарта и старта и
// совместимые входы (до B7) — старт попытки, полный отсчёт попытки и его тик, рестарт
// с нуля и выход из ожидания начальной позы, перенесённые из Features/AttemptFeature.cs.
// Таблица замен (T111f8x2): флаги хода — свойства держателя PlayState (state.*), состояние
// узла, чужие группы и шаг — узкая поверхность IRestartOwner (owner.*), которую реализует
// фича. С этапа B, задачи B2 (изменение specs/player/trial-architecture-change.md) исход
// команды выбирает условие строки таблицы, тело действия делает один эффект и шаг не
// пишет: шаг по строке пишет автомат; совместимые входы (кнопки окна, клавиши,
// IAttemptActions, TogglePlay на конце трека, регрессии) считают исход по прежним
// условиям и пишут шаг через owner.StepTo до задачи B7.
using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Отсчёт и рестарт попытки (T111f8x2): действия по эффекту и совместимые
    /// входы — старт попытки, полный отсчёт попытки и его тик, рестарт с нуля и выход
    /// из ожидания начальной позы. Состояние хода — в держателе PlayState; узел, чужие
    /// группы и шаг автомата — через IRestartOwner; с B2 тела действий шаг не пишут,
    /// шаг по строке пишет автомат.</summary>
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


        /// <summary>Общие строки старта попытки (B2): журнал «попытка», прятанье финального
        /// экрана, закрытые меню и экраны паузы, отметки сняты, носители на паузу — без
        /// выбора исхода и без шага; зовут действия Start и StartHeld и совместимый вход
        /// StartAttempt. Чтение state.Paused здесь — охрана идемпотентной операции над
        /// носителем (не ставить на паузу дважды), не выбор эффекта.</summary>
        private void StartCore()
        {
            journal?.Note("event", "попытка: " + (owner.Track != null ? owner.Seq : "без записи")
                + ", игроки " + owner.AttemptPlayersText()); // начало попытки (T110ad2, контракт «Явные причины»)
            owner.HideFinalOverlayCore(); // T20: новый заход — финального экрана быть не должно (ядро: своя группа, T111f3c1a)
            owner.SetPauseMenuCore(false); // старт попытки закрывает меню паузы (S103)
            owner.ClosePauseCameraScreensCore(); // и экраны ракурсов паузы (T109le)
            state.StopPoseRollback = false; // попытка начнётся с нуля: отметка отката не нужна (S102)
            state.ResumeCountdown = false; // старт попытки перебивает отсчёт «Приготовиться», если шёл
            game.ShowPrepare(null);
            if (owner.MediaOk && !state.Paused)
            {
                media.Pause();
                state.Paused = true;
                owner.UpdatePlayButton();
            }

            if (owner.ViewCount == 2 && owner.Media2Ok)
            {
                media2.Pause(); // старт попытки: носитель на паузе — оба вида стоят (S131)
            }

            if (owner.SpeedSoundFile != null)
            {
                speedMedia.Pause(); // старт попытки: носитель на паузе — и второй (T106b)
            }
        }

        /// <summary>Попытка (S14): пауза видео и обратный отсчёт 3-5 с поверх сцены; по нулю рестарт с нуля (скорер тоже сбрасывается).
        /// Кнопка «Старт» финального экрана (T20) идёт сюда же: оверлей прячится до отсчёта.
        /// Вход совместимый, до B7 (B2): по автомату идут действия Start и StartHeld; остаются
        /// для кнопок attemptButton и finalRetryButton, событий PreviewDanceSelected,
        /// PreviewDoneDanceSelected, FinalRetry, IAttemptActions.StartAttempt и строки
        /// Preview | Start. Промежуточный шаг по полям после постановки носителей на паузу
        /// (до пуска или перезапуска отсчёта), затем шаг ядра рестарта — WaitStartPose —
        /// или Countdown.</summary>
        internal void StartAttempt()
        {
            StartCore();
            owner.StepByFlags(); // промежуточный шаг по полям после постановки носителя на паузу (до пуска или перезапуска отсчёта)
            if (owner.StartGateWanted())
            {
                // Начало через ожидание начальной позы (S104, T109n): носитель на нуле и стоит,
                // отсчёт попытки начнётся после того, как поза track.Sample(0) удержана;
                // без сенсора ожидания нет — обычный отсчёт, как раньше (S105)
                owner.StepTo(RestartFromZeroCore(viaStartGate: true)); // шаг, который вернуло ядро (T111f3c1a)
                return;
            }

            RestartAttemptCountdownCore(); // повторный клик во время отсчёта перезапускает отсчёт
            owner.StepTo(PlaySteps.Countdown); // отсчёт попытки (S14)
        }


        /// <summary>Тик отсчёта: до нуля — рестарт с нуля (или продолжение с отката по отсчёту
        /// «Приготовиться»). Тело — в AttemptRestart (T111f8x2). По автомату сюда ведёт только
        /// тик шагов Prepare и Preview; тик шага Countdown ведут действия CountdownTickStep
        /// и CountdownEnd (B2).</summary>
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
                state.ResumeCountdown = false;
                game.ShowPrepare(null);
                owner.TogglePlay(); // конец отсчёта «Приготовиться»: продолжение с места отката (S102)
                return;
            }

            RestartFromZero();
        }

        /// <summary>Действие строки «CountdownTickStep» (B2): тик отсчёта попытки, остаток ещё
        /// не нулевой — новое число на табло и кольце (S14); таймер не трогается. Шаг не
        /// пишет: его пишет автомат по строке.</summary>
        internal void CountdownTickStep()
        {
            state.CountdownRemaining--;
            game.SetCountdown(state.CountdownRemaining);
            game.ShowCountdown(state.CountdownRemaining);
        }

        /// <summary>Действие строки «CountdownEnd» (B2): нуль отсчёта попытки — пуск с нуля
        /// (S14): часы остановлены, оверлей скрыт, пауза снята, оценка сброшена. Шаг не
        /// пишет: его пишет автомат по строке.</summary>
        internal void CountdownEnd()
        {
            state.CountdownRemaining--;
            countdownTimer.Stop();
            journal?.Reason("часы: отсчёт"); // возобновление и рестарт по нулю отсчёта — не ввод (T110ad2, контракт «Явные причины»)
            game.SetCountdownOverlay(false); // отсчёт кончился: оверлей скрыт
            game.ShowCountdown(null);
            RestartCore(RestartOutcome.Playing);
        }

        /// <summary>Действие строки «PreviewCountdownEnd» (B4): нуль отсчёта поверх показа (S106):
        /// часы остановлены, оверлей скрыт; показ не меняется, «Сначала» в показе не работает
        /// (T109o2). Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PreviewCountdownEnd()
        {
            state.CountdownRemaining--;
            countdownTimer.Stop();
            journal?.Reason("часы: отсчёт"); // рестарт по нулю отсчёта — не ввод (T110ad2, контракт «Явные причины»)
            game.SetCountdownOverlay(false); // отсчёт кончился: оверлей скрыт
            game.ShowCountdown(null);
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
        }

        /// <summary>Совместимая обёртка ядра рестарта, до B7 (B2): по прежним условиям
        /// считает исход — ожидание позы сильнее идущего отсчёта — зовёт ядро и возвращает
        /// имя шага; шаг по-прежнему пишут вызывающие (RestartFromZero, TogglePlay на конце
        /// трека, BeginPreview, IPlaybackOwner). Тело ядра — в RestartCore.</summary>
        internal string RestartFromZeroCore(bool viaStartGate = false)
        {
            var gateHere = viaStartGate && owner.StartGateWanted();
            var outcome = gateHere ? RestartOutcome.WaitStartPose
                : (countdownTimer.IsEnabled ? RestartOutcome.Countdown : RestartOutcome.Playing);
            RestartCore(outcome);
            return gateHere ? PlaySteps.WaitStartPose : (outcome == RestartOutcome.Countdown ? PlaySteps.Countdown : PlaySteps.Playing);
        }

        /// <summary>Действие строки «Restart» (B2): пуск попытки с нуля и продолжение танца
        /// (S14). Шаг не пишет: его пишет автомат по строке.</summary>
        internal void Restart()
        {
            RestartCore(RestartOutcome.Playing);
        }

        /// <summary>Действие строки «RestartHeld» (B2): рестарт через ожидание начальной позы
        /// (S104, T109n): носитель на нуле и стоит, отсчёт попытки начнётся после удержания
        /// позы. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void RestartHeld()
        {
            RestartCore(RestartOutcome.WaitStartPose);
        }

        /// <summary>Действие строки «RestartCountdown» (B2): «Сначала» во время отсчёта
        /// (T109m5): полный отсчёт попытки заново, тики прежнего не долетают. Шаг не пишет:
        /// его пишет автомат по строке.</summary>
        internal void RestartCountdown()
        {
            RestartCore(RestartOutcome.Countdown);
        }

        /// <summary>Действие строки «StartHeld» (B2): начало попытки через ожидание начальной
        /// позы (S104, T109n): чужие группы старта, носители на паузе, отсчёт попытки
        /// начнётся после удержания позы. Шаг не пишет: его пишет автомат по строке.</summary>
        internal void StartHeld()
        {
            StartCore();
            RestartCore(RestartOutcome.WaitStartPose);
        }

        /// <summary>Действие строки «Start» (B2): начало попытки отсчётом (S14); повторный
        /// вызов во время отсчёта перезапускает отсчёт (T109m5). Шаг не пишет: его пишет
        /// автомат по строке.</summary>
        internal void Start()
        {
            StartCore();
            RestartAttemptCountdownCore();
        }

        /// <summary>Ядро рестарта с нуля (T111f3c1a, B2): тело прежнего RestartFromZeroCore
        /// слово в слово; исход задаёт строка таблицы по условию, тело его не вычисляет;
        /// шаг не пишет: его написал автомат по строке (B2); зовут действия по эффекту
        /// (Restart, RestartHeld, RestartCountdown, CountdownEnd) и совместимая обёртка
        /// RestartFromZeroCore.</summary>
        private void RestartCore(RestartOutcome outcome)
        {
            // «Сначала» во время отсчёта (T109m5): перезапускает отсчёт попытки с полного значения —
            // трек стоит на нуле, тики прежнего отсчёта не долетают, по конце отсчёта пуск с нуля
            // ровно один; до правки устаревший тик звал RestartFromZero повторно посреди танца
            // исход «идёт отсчёт попытки» задаёт строка таблицы по условию (B2), тело его не вычисляет
            var duringCountdown = outcome == RestartOutcome.Countdown;
            // Ожидание начальной позы (S104, T109n): носитель ставится на нуль и стоит, как в ветке
            // перезапущенного отсчёта, но вместо отсчёта — ожидание позы track.Sample(0)
            // исход «нужно ожидание позы» задаёт строка таблицы по условию (B2), тело его не вычисляет
            var gateHere = outcome == RestartOutcome.WaitStartPose;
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
            state.StopPoseRollback = false; // отметка отката живёт до «Продолжить»: рестарт её снимает
            state.ResumeCountdown = false; // рестарт перебивает отсчёт «Приготовиться», если шёл
            game.ShowPrepare(null);
            owner.ResetStopPoseTrackers(); // удержание позы начинается заново на новой попытке (S101)
            owner.MusicEnded = false; // рестарт с нуля снова играет музыку с начала (S4, T98c)
            owner.ResetStartGateHold(); // удержание позы ожидания начинается заново (S104)
            state.StartGate = gateHere; // рестарт и пуск по концу отсчёта гейт закрывают
            if (stoppedAtZero)
            {
                state.Paused = true; // трек стоит на нуле до конца отсчёта (T109m5) или выхода из ожидания позы (T109n)
            }
            else
            {
                state.Paused = false;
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
                // Полный отсчёт попытки заново (T109m5): по его конце действие CountdownEnd
                // даёт единственный пуск с нуля
                RestartAttemptCountdownCore(); // ядро: шаг не пишет, его написал автомат по строке (B2)
            }

            owner.UpdatePlayButton();
        }

        /// <summary>Выход из ожидания начальной позы и полный отсчёт попытки — действие
        /// CountdownRestart строки WaitStartPose | StartPoseHeld (S104, T111f3b4): тело —
        /// прежние строки места удержания слово в слово, в прежнем порядке; зовёт регистрация
        /// действия в окне и двойник поверхности в проверках, внутри фичи вызовов нет.
        /// Шаг не пишет: цель Countdown ставит автомат по строке (B2).</summary>
        internal void CountdownRestart()
        {
            state.StartGate = false; // условие выполнено: обычный отсчёт попытки (S104), по его конце RestartFromZero
            game.ShowStartGate(false);
            owner.ResetStartGateHold();
            if (!owner.MediaOk)
            {
                owner.FallbackClock.Restart(); // часы резерва снова с нуля: отсчёт после ожидания без скачка времени (T109zg)
            }

            RestartAttemptCountdownCore(); // ядро отсчёта: своя группа записей (T111f3c1a)
        }

        /// <summary>Исход рестарта, который выбрала строка таблицы по условию (B2): пуск
        /// с нуля, ожидание начальной позы или перезапуск отсчёта попытки; тело исход
        /// не вычисляет.</summary>
        private enum RestartOutcome
        {
            Playing,
            WaitStartPose,
            Countdown,
        }
    }
}
