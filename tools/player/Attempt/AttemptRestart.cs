// Attempt/AttemptRestart.cs — отсчёт и рестарт попытки (T111f8x2, specs/player/architecture.md,
// задача T111f8, строка T111f8t–T111f8x): действия по эффекту строк рестарта и старта —
// старт попытки, тики и конец отсчёта попытки, рестарт с нуля и выход из ожидания начальной
// позы — и вход рестарта для экранов до игры, перенесённые из Features/AttemptFeature.cs.
// Таблица замен (T111f8x2): данные попытки — свойства держателя PlayState (state.*), признаки
// хода — читальщик AttemptFlags (flags.*), данные носителя «стоит или идёт» — держатель
// CarrierState (carrier.*), состояние узла и чужие группы — узкая поверхность IRestartOwner
// (owner.*), которую реализует
// фича. С этапа B, задачи B2 (изменение specs/player/architecture-change.md) исход
// команды выбирает условие строки таблицы, тело действия делает один эффект и шаг не
// пишет: шаг по строке пишет автомат. Вход RestartFromZero (кнопки и клавиши окна вне
// ступени Play, IAttemptActions, TogglePlay на конце трека, загрузка записи, регрессии)
// считает исход по прежним условиям и шаг тоже не пишет (B7d-2); совместимые входы,
// писавшие шаг сами (RestartAttemptCountdown, CountdownTick), сняты.
using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Отсчёт и рестарт попытки (T111f8x2): действия по эффекту — старт попытки,
    /// тики и конец отсчёта попытки, рестарт с нуля и выход из ожидания начальной позы —
    /// и вход рестарта для экранов до игры. Состояние хода — в держателе PlayState; узел и
    /// чужие группы — через IRestartOwner; с B2 тела действий шаг не пишут, шаг по строке
    /// пишет автомат.</summary>
    internal sealed class AttemptRestart
    {
        private readonly IAttemptCountdownView game; // отсчёт: ShowCountdown, ShowPrepare, SetCountdown, SetCountdownOverlay
        private readonly IStartGateShowView gate; // ворота: ShowStartGate (остальные члены ворот класс не зовёт)
        private readonly PlayState state;   // данные попытки (T111f8t)
        private readonly AttemptFlags flags; // семь признаков хода из шага автомата и данных носителя (C1c-1, C1c-2)
        private readonly CarrierState carrier; // данные носителя «стоит или идёт»: пишут операции носителя этого класса (C1c-2)
        private readonly ICarrierView media, media2, speedMedia; // виды носителей окна (T112s-c6d)
        private readonly DispatcherTimer countdownTimer;
        private readonly SessionJournal? journal;
        private readonly IRestartOwner owner; // узкая поверхность владельца (фичи) — правило 9 шаблона выноса
        private readonly Func<IHistoryActions> history; // история пишется попыткой напрямую (правило 9, T112s-b11)
        private readonly Func<IRecordCardActions> card; // строка статуса рестарта идёт в карточку (правило 9, T112s-b11)

        /// <summary>Часы рестарта (T112s-a9): окно передаёт их через AttemptParts при создании.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public AttemptRestart(IAttemptCountdownView countdown, IStartGateShowView gate, PlayState state, AttemptFlags flags, CarrierState carrier, ICarrierView media,
            ICarrierView media2, ICarrierView speedMedia, DispatcherTimer countdownTimer, SessionJournal? journal, IRestartOwner owner,
            Func<IHistoryActions> history, Func<IRecordCardActions> card)
        {
            this.game = countdown;
            this.gate = gate;
            this.state = state;
            this.flags = flags;
            this.carrier = carrier;
            this.media = media;
            this.media2 = media2;
            this.speedMedia = speedMedia;
            this.countdownTimer = countdownTimer;
            this.journal = journal;
            this.owner = owner;
            this.history = history;
            this.card = card;
        }


        /// <summary>Ядро отсчёта попытки (T111f3c1a): прежнее тело без перехода; зовут действия
        /// и чужие группы (старт попытки, рестарт, выход из ожидания позы); шаг не пишет.</summary>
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
        /// выбора исхода и без шага; зовут действия Start и StartHeld и программный вход
        /// AttemptFeature.StartAttempt (B7a). Остановка носителя безусловная (C1c-2): повторная
        /// остановка безопасна, охрана по данным носителя не нужна.</summary>
        private void StartCore()
        {
            journal?.Note("event", "попытка: " + (owner.Track != null ? owner.Seq : "без записи")
                + ", игроки " + owner.AttemptPlayersText()); // начало попытки (T110ad2, контракт «Явные причины»)
            owner.HideFinalOverlayCore(); // T20: новый заход — финального экрана быть не должно (ядро: своя группа, T111f3c1a)
            owner.SetPauseMenuCore(false); // старт попытки закрывает меню паузы (S103)
            owner.ClosePauseCameraScreensCore(); // и экраны ракурсов паузы (T109le)
            // отметка отката и отсчёт «Приготовиться» — признаки шага: попытка начинается не с Prepare и без суффикса .Stop (C1c-1)
            game.ShowPrepare(null);
            media.Pause(); // безусловная остановка носителя (C1c-2)
            carrier.Halted = true;
            owner.UpdatePlayButton();

            if (owner.ViewCount == DanceLab.Core.Profiles.ViewModes.Max && owner.Media2Ok)
            {
                media2.Pause(); // старт попытки: носитель на паузе — оба вида стоят (S131)
            }

            if (owner.SpeedSoundFile != null)
            {
                speedMedia.Pause(); // старт попытки: носитель на паузе — и второй (T106b)
            }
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
        /// пишет: его пишет автомат по строке; причину «часы: отсчёт» ставит координатор до
        /// смены шага (C1b); fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void CountdownEnd(string fromStep = "")
        {
            state.CountdownRemaining--;
            countdownTimer.Stop();
            game.SetCountdownOverlay(false); // отсчёт кончился: оверлей скрыт
            game.ShowCountdown(null);
            RestartCore(RestartOutcome.Playing, fromStep);
        }

        /// <summary>Действие строки «PreviewCountdownEnd» (B4): нуль отсчёта поверх показа (S106):
        /// часы остановлены, оверлей скрыт; показ не меняется, «Сначала» в показе не работает
        /// (T109o2). Шаг не пишет: его пишет автомат по строке; причину «часы: отсчёт» ставит
        /// координатор до смены шага (C1b).</summary>
        internal void PreviewCountdownEnd()
        {
            state.CountdownRemaining--;
            countdownTimer.Stop();
            game.SetCountdownOverlay(false); // отсчёт кончился: оверлей скрыт
            game.ShowCountdown(null);
        }


        /// <summary>«Сначала» (значок ⟳, клавиша R, кнопка меню паузы, голос «сначала»). Через
        /// ожидание начальной позы (S104): вызовы пользователя идут с <paramref name="viaStartGate"/>
        /// = true — при сенсорной сессии трек остаётся стоять на нуле, идёт ожидание позы
        /// track.Sample(0), отсчёт попытки начнётся после него; без сенсора ожидания нет, поведение
        /// прежнее (S105). Вход для экранов до игры, загрузки записи и регрессий: шаг не пишет
        /// (B7d-2), на ступени Play рестарт ведёт автомат по строке.</summary>
        internal void RestartFromZero(bool viaStartGate = false)
        {
            if (flags.PreviewMode) { return; } // показ (S106, T109o2): «Сначала» в режиме показа не работает
            RestartFromZeroCore(viaStartGate);
        }

        /// <summary>Обёртка ядра рестарта по прежним условиям (B2, B7d-2): исход — ожидание позы
        /// сильнее идущего отсчёта — считают вход RestartFromZero, TogglePlay на конце трека и
        /// IAttemptActions.BeginPreview; шага обёртка не пишет и имени шага не возвращает: на
        /// ступени Play шаг ведёт автомат по строке. Тело ядра — в RestartCore.</summary>
        internal void RestartFromZeroCore(bool viaStartGate = false)
        {
            var gateHere = viaStartGate && owner.StartGateWanted();
            var outcome = gateHere ? RestartOutcome.WaitStartPose
                : (countdownTimer.IsEnabled ? RestartOutcome.Countdown : RestartOutcome.Playing);
            RestartCore(outcome);
        }

        /// <summary>Действие строки «Restart» (B2): пуск попытки с нуля и продолжение танца
        /// (S14). Шаг не пишет: его пишет автомат по строке; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void Restart(string fromStep = "")
        {
            RestartCore(RestartOutcome.Playing, fromStep);
        }

        /// <summary>Действие строки «RestartHeld» (B2): рестарт через ожидание начальной позы
        /// (S104, T109n): носитель на нуле и стоит, отсчёт попытки начнётся после удержания
        /// позы. Шаг не пишет: его пишет автомат по строке; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void RestartHeld(string fromStep = "")
        {
            RestartCore(RestartOutcome.WaitStartPose, fromStep);
        }

        /// <summary>Действие строки «RestartCountdown» (B2): «Сначала» во время отсчёта
        /// (T109m5): полный отсчёт попытки заново, тики прежнего не долетают. Шаг не пишет:
        /// его пишет автомат по строке; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void RestartCountdown(string fromStep = "")
        {
            RestartCore(RestartOutcome.Countdown, fromStep);
        }

        /// <summary>Действие строки «StartHeld» (B2): начало попытки через ожидание начальной
        /// позы (S104, T109n): чужие группы старта, носители на паузе, отсчёт попытки
        /// начнётся после удержания позы. Шаг не пишет: его пишет автомат по строке; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void StartHeld(string fromStep = "")
        {
            StartCore();
            RestartCore(RestartOutcome.WaitStartPose, fromStep);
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
        /// RestartFromZeroCore; fromStep — прежний шаг строки, вход без строки передаёт пустое имя.</summary>
        private void RestartCore(RestartOutcome outcome, string fromStep = "")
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
                // T106h: старт окна диагностики «Сначала» — состояние до каких-либо изменений;
                // прежний шаг строки передаёт окно (C1c-2): автомат уже пишет в цель строки до действия,
                // а пауза выводится из шага; вход без строки печатает прочерк
                owner.RestartDiagClock.Restart();
                owner.NextRestartDiagRun(); // новый прогон диагностики — операция владельца (T112s-c10a)
                var dinv = CultureInfo.InvariantCulture;
                owner.RestartDiagLines.Add("диаг R#" + owner.RestartDiagRun.ToString(dinv) + " нажатие clock="
                    + owner.ClockSeconds().ToString("0.000", dinv) + " mediaOk=" + owner.MediaOk + " videoOk=" + owner.VideoOk
                    + " step=" + (fromStep.Length > 0 ? fromStep : "-") + " musicEnded=" + owner.MusicEnded
                    + " speedOpened=" + owner.SpeedSoundOpened + " speedStep=" + owner.SpeedSoundStep.ToString("0.0", dinv)
                    + " mediaRatio=" + media.Speed.ToString("0.00", dinv)); // скорость вида (T112s-c6d)
            }

            history().AppendAttemptsForAll(done: false, sec: owner.ClockSeconds()); // прерванная попытка до сброса оценки (history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            owner.HideFinalOverlayCore(); // T20: R, Space на конце, конец отсчёта попытки — финал прячет рестарт (ядро: своя группа, T111f3c1a)
            owner.SetPauseMenuCore(false); // рестарт закрывает меню паузы (S103): паузы больше нет
            owner.ClosePauseCameraScreensCore(); // и экраны ракурсов паузы (T109le)
            // отметку отката и отсчёт «Приготовиться» снимает шаг, куда строка ведёт рестарт (C1c-1)
            game.ShowPrepare(null);
            owner.ResetStopPoseTrackers(); // удержание позы начинается заново на новой попытке (S101)
            owner.ClearMusicEnded(); // рестарт с нуля снова играет музыку с начала (S4, T98c); операция владельца (T112s-c10a)
            owner.ResetStartGateHold(); // удержание позы ожидания начинается заново (S104)
            if (stoppedAtZero)
            {
                carrier.Halted = true; // трек стоит на нуле до конца отсчёта (T109m5) или выхода из ожидания позы (T109n)
            }
            else
            {
                carrier.Halted = false;
            }

            owner.ResetScoreFields(closeAttempt: false); // сброс оценки прерванной попытки (T112a4-a): единый метод со сменой записи
            owner.SetTrackScorer(owner.Track); // оценщик по треку: трека нет — прежний оценщик (поведение прежнее)

            owner.SoloBody.Heading.Reset(); // разворот взгляда живой позы (S39) начинается заново

            if (owner.DuoAttemptOn())
            {
                // закрепление игроков по местам на попытке и их счётчики (duel,
                // раздел 4 «Ход попытки», T107d); счётчики пары созданы выше по track
                owner.StartDuoAttempt();
            }

            RestartMedia.FromZero(owner, media, media2, speedMedia, card, stoppedAtZero, Clock); // перезапуск носителей с нуля (T111f8x1), часы окна (T112s-a9)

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
            // ожидание позы закрыл автомат: строка ведёт в Countdown (C1c-1)
            gate.ShowStartGate(false);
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
