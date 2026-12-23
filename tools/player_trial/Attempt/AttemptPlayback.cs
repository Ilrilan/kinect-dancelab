// Attempt/AttemptPlayback.cs — управление воспроизведением (T111f8w, specs/player/trial-architecture.md,
// задача T111f8, строка T111f8t–T111f8x): плей/пауза, меню паузы, продолжение с откатом и конец
// носителя. Таблица замен (T111f8w): данные попытки — свойства держателя PlayState (state.*),
// признаки хода — читальщик AttemptFlags (flags.*), данные носителя «стоит или идёт» — держатель
// CarrierState (carrier.*), члены узла и чужие группы — узкая поверхность IPlaybackOwner
// (owner.*), которую реализует фича.
// С задач B1, B3 и B7d (изменение specs/player/trial-architecture-change.md) у действий по
// эффекту (Pause, PauseFromStopPose, Resume и семейство PrepareEnd) тело делает один эффект и
// шаг не пишет: его пишет автомат по строке; входы (PlayOrResume, ResumeFromPause, TogglePlay,
// SetPauseMenu, FinishPlayback) остались для экранов до игры и снимков и шаг тоже не пишут.
using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Управление воспроизведением (T111f8w): кнопки и клавиша «плей/пауза», меню паузы,
    /// «Продолжить» с откатом позы остановки и конец носителя. Состояние хода — в держателе
    /// PlayState; узел и чужие группы — через IPlaybackOwner. Действия по эффекту (B1, B3)
    /// делают один эффект и шаг не пишут; шаг на ступени Play пишет только автомат.</summary>
    internal sealed class AttemptPlayback
    {
        private readonly IAttemptView game; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly PlayState state;   // данные попытки (T111f8t)
        private readonly AttemptFlags flags; // семь признаков хода из шага автомата и данных носителя (C1c-1, C1c-2)
        private readonly CarrierState carrier; // данные носителя «стоит или идёт»: пишут операции носителя этого класса (C1c-2)
        private readonly MediaElement media, media2, speedMedia;
        private readonly DispatcherTimer countdownTimer;
        private readonly SessionJournal? journal;
        private readonly IPlaybackOwner owner; // узкая поверхность владельца (фичи) — правило 9 шаблона выноса

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public AttemptPlayback(IAttemptView game, PlayState state, AttemptFlags flags, CarrierState carrier, MediaElement media, MediaElement media2,
            MediaElement speedMedia, DispatcherTimer countdownTimer, SessionJournal? journal, IPlaybackOwner owner)
        {
            this.game = game;
            this.state = state;
            this.flags = flags;
            this.carrier = carrier;
            this.media = media;
            this.media2 = media2;
            this.speedMedia = speedMedia;
            this.countdownTimer = countdownTimer;
            this.journal = journal;
            this.owner = owner;
        }

        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Продолжение идёт одним путём с «Продолжить» меню (S102): пауза,
        /// поставленная позой остановки, — откат на момент начала позы и отсчёт «Приготовиться»
        /// (ResumeFromPause); пауза без позы — с места, без отката и без отсчёта. На финале и
        /// на конце трека прежний путь TogglePlay: Space там рестартует с нуля (T20). Вход для
        /// экранов до игры и снимков (клавиша Space и кнопка отладочной панели вне ступени Play);
        /// шаг не пишет (B7d): на ступени Play идут команды автомата и его действия по эффекту.</summary>
        internal void PlayOrResume()
        {
            if (flags.Paused && !flags.FinalShown)
            {
                ResumeFromPause();
            }
            else
            {
                TogglePlay();
            }
        }


        /// <summary>Меню паузы (S103): открыть или закрыть. Открывается на любой паузе трека;
        /// отметка отката задаётся отдельно (только у паузы позой остановки, S102). При открытии
        /// строка подсказки получает свой текст паузы, без «и назад» (S148, T110y1b). Вход для
        /// экранов до игры и снимков: равен ядру, шаг не пишет (B7d); на ступени Play меню паузы
        /// открывают и закрывают команды автомата и его действия по эффекту.</summary>
        internal void SetPauseMenu(bool open)
        {
            SetPauseMenuCore(open);
        }

        /// <summary>Ядро меню паузы (T111f3c1a): прежнее тело без перехода; зовут вход
        /// и чужие группы (продолжение, рестарт, старт попытки, показ, загрузка записи).</summary>
        internal void SetPauseMenuCore(bool open)
        {
            // признак «меню паузы открыто» выводится из шага автомата (C1c-1): здесь пишется только вид
            if (open)
            {
                game.SetPauseMenuHint(owner.MenuHintText); // свой текст паузы, без «и назад» (S148, T110y1b)
            }

            game.SetPauseMenu(open);
        }


        /// <summary>
        /// «Продолжить» в меню паузы (S102, S103): с отметкой отката — носитель ставится на момент
        /// начала позы (для видео media.Position; для музыки тем же путём, что перемотка, с
        /// закрытием окна защиты часов, specs/player/trial-sound.md, раздел 4), затем короткий
        /// отсчёт 3 секунды «Приготовиться» и продолжение; отметка снимается. Без отметки —
        /// продолжение с места паузы, как раньше (вход TogglePlay, переход внутри него).
        /// Вход для экранов до игры и снимков: охраны и действие по эффекту (ResumeWithRollback);
        /// шаг не пишет (B7d): на ступени Play продолжение ведёт автомат по строке.
        /// </summary>
        internal void ResumeFromPause()
        {
            if (flags.StartGate)
            {
                return; // ожидание начальной позы (S104): «продолжить» не работает, трек ждёт позу
            }
            if (!flags.Paused || flags.FinalShown || state.CountdownRemaining > 0)
            {
                return; // продолжение — только с паузы трека без отсчёта и без итога
            }

            if (!flags.StopPoseRollback)
            {
                TogglePlay();
                return;
            }

            ResumeWithRollback(); // откат и отсчёт «Приготовиться»: тело действия строки (S102)
        }


        /// <summary>Ядро подготовки продолжения (B1): меню и экраны ракурсов паузы закрываются;
        /// отметку отката снимает шаг, куда строка ведёт автомат до действия (C1c-1). Зовут
        /// действия продолжения и фича для RestartFromEnd. Шаг не пишет: его пишет автомат.</summary>
        internal void ResumePrep()
        {
            // отметку отката снимает шаг: действия продолжения ведут в Prepare или Playing (C1c-1)
            SetPauseMenuCore(false);
            owner.ClosePauseCameraScreensCore(); // продолжение закрывает экраны ракурсов паузы (T109le)
        }

        /// <summary>Ядро пуска носителя (B1): продолжение с места паузы — носитель и второй
        /// вид играются, ускоренное звучание сразу на время трека. Шаг не пишет: его пишет
        /// автомат по строке.</summary>
        private void ResumeCarrier()
        {
            media.Play();
            carrier.Halted = false;
            if (owner.ViewCount == 2 && owner.Media2Ok)
            {
                media2.Position = media.Position; // продолжение с места паузы для обоих видов (S131)
                media2.Play();
            }

            if (owner.SpeedSoundFile != null && owner.SpeedSoundOpened)
            {
                // продолжение действует на оба (T106b): второй сразу на время трека и играется
                var expectedResume = owner.ClockSeconds() / owner.SpeedSoundStep;
                speedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expectedResume));
                owner.RestartDiag("продолжение", "ожидаемая=" + expectedResume.ToString("0.000", CultureInfo.InvariantCulture));
                speedMedia.Play();
            }
        }

        /// <summary>Ядро хвоста музыки (B1): часы трека идут с места конца файла (S4, T98c),
        /// сам носитель остаётся на конце. Шаг не пишет: его пишет автомат по строке.</summary>
        private void ResumeTailCarrier()
        {
            owner.MusicTailClock.SetRate(owner.SpeedFactor);
            carrier.Halted = false;
        }

        /// <summary>Ядро паузы (B1): отметка отката задаётся входом, носитель и часы хвоста
        /// останавливаются, меню паузы открывается (S103), экраны ракурсов закрываются
        /// (T109le3). Шаг не пишет: его пишет автомат по строке.</summary>
        private void PauseCore(bool fromStopPose)
        {
            // отметка отката — суффикс .Stop шага PauseMenu.Stop строки позы остановки (C1c-1); здесь только носитель и вид
            media.Pause();
            carrier.Halted = true;
            if (owner.ViewCount == 2 && owner.Media2Ok)
            {
                media2.Pause(); // пауза действует на оба вида (S131, T109zb)
            }

            if (owner.SpeedSoundFile != null)
            {
                speedMedia.Pause(); // пауза действует на оба (T106b)
            }

            if (owner.MusicEnded)
            {
                owner.MusicTailClock.SetRate(0); // пауза останавливает и часы после конца файла (S4, T98c)
            }

            SetPauseMenuCore(true); // меню паузы открывается на любой паузе трека (S103)
            owner.ClosePauseCameraScreensCore(); // постановка паузы закрывает экраны ракурсов, если были открыты (S103, T109le3: клавиша, кнопка и поза остановки при открытом экране)
            UpdatePlayButton();
        }

        /// <summary>Ядро конца отсчёта «Приготовиться» (B1): последний тик — число скрыто,
        /// часы остановлены; отметку «Приготовиться» снимает шаг, куда строка ведёт автомат до
        /// действия (C1c-1). Зовут действия PrepareEnd*. Шаг не пишет: его пишет автомат по
        /// строке; причину «часы: отсчёт» ставит координатор до смены шага (C1b).</summary>
        internal void PrepareEndCore()
        {
            state.CountdownRemaining--;
            countdownTimer.Stop();
            game.SetCountdownOverlay(false); // отсчёт кончился: оверлей скрыт
            game.ShowCountdown(null);
            game.ShowPrepare(null); // текст «Приготовиться» скрыт
        }


        /// <summary>Действие строки «Pause» (B1): пауза с меню паузы (S102, S103). Шаг не
        /// пишет: его пишет автомат по строке.</summary>
        internal void Pause()
        {
            PauseCore(fromStopPose: false);
        }

        /// <summary>Действие строки «PauseByStopPose» (B3): пауза с меню и отметкой отката
        /// (S101, S102). Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PauseFromStopPose()
        {
            PauseCore(fromStopPose: true);
        }

        /// <summary>Действие строки «Resume» (B1): продолжение с места паузы (S102). Шаг не
        /// пишет: его пишет автомат по строке.</summary>
        internal void Resume()
        {
            ResumePrep();
            ResumeCarrier();
            UpdatePlayButton();
        }

        /// <summary>Действие строки «ResumeTail» (B1): продолжение, когда музыка кончилась:
        /// часы хвоста идут с места конца файла (S4, T98c). Шаг не пишет: его пишет автомат
        /// по строке.</summary>
        internal void ResumeTail()
        {
            ResumePrep();
            ResumeTailCarrier();
            UpdatePlayButton();
        }

        /// <summary>Действие строки «ResumeWithRollback» (B1): продолжение с откатом паузы
        /// позы остановки — носитель на момент начала позы (для видео media.Position; для
        /// музыки тем же путём, что перемотка, с закрытием окна защиты часов,
        /// specs/player/trial-sound.md, раздел 4) и отсчёт «Приготовиться» (S102). Шаг не
        /// пишет: его пишет автомат по строке.</summary>
        internal void ResumeWithRollback()
        {
            var target = Math.Max(0.0, owner.StopPoseStartClock);
            if (owner.MediaOk)
            {
                media.Position = TimeSpan.FromSeconds(target);
                if (owner.ViewCount == 2 && owner.Media2Ok)
                {
                    media2.Position = TimeSpan.FromSeconds(target); // откат действует на оба вида (S131, T109zb)
                }

                if (!owner.VideoOk)
                {
                    // пользовательская перемотка обязана закрывать окно защиты часов (trial-sound.md,
                    // раздел 4): иначе защита вернёт носитель с точки отката на линию от нуля
                    owner.RestartClockGuardUtc = DateTime.MinValue;
                }
            }

            owner.RestartDiag("продолжить-откат", "clock=" + owner.Pos() + "s");
            SetPauseMenuCore(false); // меню уходит, идёт отсчёт «Приготовиться» (ядро: своя группа записей, T111f3c1a)
            owner.ClosePauseCameraScreensCore(); // экраны ракурсов паузы тоже (T109le)
            // отметка «Приготовиться» — шаг Prepare, его ставит автомат по строке (C1c-1)
            state.CountdownRemaining = 3;
            game.SetCountdown(state.CountdownRemaining);
            game.SetCountdownOverlay(owner.UiMode != UiMode.Game); // в игре отсчёт рисует игровой слой
            game.ShowCountdown(state.CountdownRemaining);
            game.ShowPrepare("Приготовиться");
            countdownTimer.Stop(); // повторное «Продолжить» во время отсчёта перезапускает отсчёт
            countdownTimer.Start();
        }

        /// <summary>Действие строки «PrepareEnd» (B1): конец отсчёта «Приготовиться» и обычный
        /// пуск с места (S102). Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PrepareEnd()
        {
            PrepareEndCore();
            ResumeCarrier();
            UpdatePlayButton();
        }

        /// <summary>Действие строки «PrepareEndTail» (B1): конец отсчёта, когда музыка
        /// кончилась, — часы хвоста идут с места конца файла (S4, T98c). Шаг не пишет: его
        /// пишет автомат по строке.</summary>
        internal void PrepareEndTail()
        {
            PrepareEndCore();
            ResumeTailCarrier();
            UpdatePlayButton();
        }

        /// <summary>Действие строки «PrepareEndRestart» (B1): конец отсчёта на конце носителя —
        /// подготовка продолжения и пуск с нуля (T23). Шаг не пишет: его пишет автомат
        /// по строке; fromStep — прежний шаг строки для диагностики рестарта (C1c-2).</summary>
        internal void PrepareEndRestart(string fromStep = "")
        {
            PrepareEndCore();
            ResumePrep();
            owner.RestartFromZeroByEffect(fromStep);
        }

        /// <summary>Действие строки «PrepareEndHalted» (B1): конец отсчёта при закрытом
        /// носителе — пуск не нужен, трек остаётся на паузе. Шаг не пишет: его пишет автомат
        /// по строке.</summary>
        internal void PrepareEndHalted()
        {
            PrepareEndCore();
        }


        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Вход для экранов до игры и снимков (клавиша Space и кнопка отладочной
        /// панели вне ступени Play): ветки зовут ядра действий по эффекту и не дублируют тела;
        /// шаг вход не пишет (B7d), у действий таблицы шаг пишет автомат.</summary>
        internal void TogglePlay(bool fromStopPose = false)
        {
            if (!owner.MediaOk)
            {
                return;
            }

            if (flags.StartGate || flags.PreviewMode)
            {
                return; // ожидание начальной позы (S104) и показ (S106): пуск и пауза не работают
            }

            if (flags.Paused && flags.ResumeCountdown)
            {
                return; // отсчёт «Приготовиться» не перебивается паузой-продолжением (S102): по его конце TogglePlay сам продолжит
            }

            if (flags.Paused)
            {
                ResumePrep();

                // конец файла музыки (S4, T98c): продолжение пускает часы трека с места конца файла;
                // сам носитель остаётся на конце — Play() с конца сразу даёт MediaEnded и сбросил бы часы.
                // Итоговый экран не трогаем: Space на итоге ведёт в ветку IsAtEnd (рестарт с нуля)
                if (owner.MusicEnded && !flags.FinalShown)
                {
                    ResumeTailCarrier();
                    UpdatePlayButton();
                    return;
                }

                // после MediaEnded Play() продолжает с конца и сразу кончается: начинаем с нуля
                // (порог и сравнение с NaturalDuration — в MediaQuirks.IsAtEnd, T23)
                if (MediaQuirks.IsAtEnd(media.Position, media.NaturalDuration))
                {
                    owner.RestartFromZeroCore(); // рестарт с нуля (T23)
                    return;
                }

                ResumeCarrier();
                UpdatePlayButton();
            }
            else
            {
                PauseCore(fromStopPose);
            }
        }


        /// <summary>Текст кнопки плей/пауза всегда синхронен состоянию (кнопка и Space меняют одно и то же).
        /// Вход совместимый, до B7: по автомату идут действия по эффекту.</summary>
        internal void UpdatePlayButton()
        {
            game.SetPlayButton(flags.Paused);
            game.SetPlaying(!flags.Paused);
            game.SetPaused(flags.Paused);
        }


        /// <summary>Ядро итога попытки (B4): конец носителя (specs/player/trial-sound.md, раздел 3,
        /// T91) одним путём для конца видео (MediaEnded) и конца движения у музыки (тик окна). Пауза
        /// ставится явно: у музыки тик ловит конец движения раньше естественного конца файла; постановка
        /// на паузу законченного носителя (музыка короче движения, S4) ошибкой не является. У музыки,
        /// дошедшей до конца движения после конца файла, часы трека
        /// останавливаются вместе с носителем. Ядро шага не пишет; причину «конец трека» ставит
        /// координатор до смены шага (C1b), совместимый вход FinishPlayback ставит её сам. Зовут
        /// действие по эффекту и совместимый вход.</summary>
        private void ShowFinalCore()
        {
            journal?.Note("event", "попытка окончена"); // конец попытки (T110ad2)
            media.Pause(); // безусловная остановка (C1c-2): повторная остановка безопасна

            if (owner.ViewCount == 2 && owner.Media2Ok)
            {
                media2.Pause(); // конец: носитель стоит — второй вид на паузе (S131, T109zb)
            }

            if (owner.SpeedSoundFile != null)
            {
                speedMedia.Pause(); // конец: носитель стоит — второй на паузе (T106b)
            }

            if (owner.MusicEnded)
            {
                owner.MusicTailClock.SetRate(0); // итог: часы трека стоят, как у видео на паузе (S4, T98c)
            }

            carrier.Halted = true;
            state.FinalDurationSec = owner.ClockSeconds(); // длительность трека на конец (T20)
            owner.AppendAttemptsForAll(done: true, sec: state.FinalDurationSec); // оконченная попытка в историю (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            owner.ClosePauseCameraScreensCore(); // конец трека закрывает экраны ракурсов: итог не остаётся под ними (S103, T109le3)
            owner.ShowFinalOverlayByMode(); // с оценкой — итоги (T20), без оценки — карточка «Трек закончен» (S28); вдвоём — две колонки (T107d)
        }

        /// <summary>Действие строки «AttemptFinish» (B4): итог попытки. Шаг не пишет: его пишет
        /// автомат по строке (Final); причину «конец трека» ставит координатор (C1b).</summary>
        internal void AttemptFinish()
        {
            ShowFinalCore();
            UpdatePlayButton();
        }

        /// <summary>Действие строки «PreviewEndByCarrier» (B4): конец носителя останавливает показ
        /// (S106, T109o2): конец показа с итогом «просмотрен»; причину «конец трека» ставит
        /// координатор (C1b). Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PreviewEndByCarrier()
        {
            owner.EndPreview(done: true, sec: owner.ClockSeconds()); // конец носителя останавливает показ (S106, T109o2)
        }

        /// <summary>Конец носителя для экранов до игры (прямой вызов драйвера регрессии):
        /// прежний выбор по признаку показа и тело итога; шаг не пишет (B7d). По автомату идут
        /// действия по эффекту AttemptFinish и PreviewEndByCarrier; причину «конец трека» ставит
        /// сам перед ядром: по таблице её ставит координатор (C1b).</summary>
        internal void FinishPlayback()
        {
            journal?.Reason("конец трека"); // прямой вход вне таблицы ставит причину сам (C1b): по таблице её ставит координатор до смены шага
            if (flags.PreviewMode)
            {
                PreviewEndByCarrier();
                return;
            }

            ShowFinalCore(); // итог попытки (T20, S28)
            UpdatePlayButton();
        }
    }
}
