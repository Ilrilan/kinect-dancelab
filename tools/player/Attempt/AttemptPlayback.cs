// Attempt/AttemptPlayback.cs — управление воспроизведением (T111f8w, specs/player/architecture.md,
// задача T111f8, строка T111f8t–T111f8x): плей/пауза, меню паузы, продолжение с откатом и конец
// носителя. Таблица замен (T111f8w): данные попытки — свойства держателя PlayState (state.*),
// признаки хода — читальщик AttemptFlags (flags.*), данные носителя «стоит или идёт» — держатель
// CarrierState (carrier.*), члены узла и чужие группы — узкая поверхность IPlaybackOwner
// (owner.*), которую реализует фича.
// С задач B1, B3 и B7d (изменение specs/player/architecture-change.md) у действий по
// эффекту (Pause, PauseFromStopPose, Resume и семейство PrepareEnd) тело делает один эффект и
// шаг не пишет: его пишет автомат по строке; входы (PlayOrResume, ResumeFromPause, TogglePlay,
// SetPauseMenu, FinishPlayback) остались для экранов до игры и снимков и шаг тоже не пишут.
// Задача T111f8sl10 (правило размеров): изолированные группы вынесены в соседние файлы слово
// в слово — итог попытки и конец носителя (AttemptFinalizer.cs), операции носителя
// «стоит или идёт» (CarrierOps.cs), отсчёт «Приготовиться» (PrepareCountdown.cs), входы
// экранов до игры (PlayEntries.cs). Имена и сигнатуры членов AttemptPlayback прежние: входы
// и действия зовут фича и автомат, тела делегируют новым типам.
using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Управление воспроизведением (T111f8w): кнопки и клавиша «плей/пауза», меню паузы,
    /// «Продолжить» с откатом позы остановки и конец носителя. Состояние хода — в держателе
    /// PlayState; узел и чужие группы — через IPlaybackOwner. Действия по эффекту (B1, B3)
    /// делают один эффект и шаг не пишут; шаг на ступени Play пишет только автомат. С задачи
    /// T111f8sl10 тела изолированных групп живут в соседних типах; здесь входы, меню паузы,
    /// подготовка продолжения, кнопка и композиция действий.</summary>
    internal sealed class AttemptPlayback
    {
        private readonly IAttemptPlaybackView game; // кнопка и признаки хода: SetPlayButton, SetPlaying, SetPaused
        private readonly IAttemptPlayMenuView menu; // меню паузы: SetPauseMenuHint, SetPauseMenu
        private readonly PlayState state;   // данные попытки (T111f8t)
        private readonly AttemptFlags flags; // семь признаков хода из шага автомата и данных носителя (C1c-1, C1c-2)
        private readonly CarrierState carrier; // данные носителя «стоит или идёт»: пишут операции носителя этого класса (C1c-2)
        private readonly ICarrierView media, media2, speedMedia; // виды носителей окна (T112s-c6d)
        private readonly DispatcherTimer countdownTimer;
        private readonly SessionJournal? journal;
        private readonly IPlaybackOwner owner; // узкая поверхность владельца (фичи) — правило 9 шаблона выноса
        private readonly AttemptFinalizer finalizer; // итог попытки и конец носителя (T111f8sl10)
        private readonly CarrierOps carrierOps; // операции носителя «стоит или идёт» (T111f8sl10)
        private readonly PrepareCountdown countdown; // отсчёт «Приготовиться» (T111f8sl10)
        private readonly PlayEntries entries; // входы экранов до игры (T111f8sl10)

        /// <summary>Конструктор запоминает переданное и собирает вынесенные группы (T111f8sl10).</summary>
        public AttemptPlayback(IAttemptPlaybackView game, IAttemptPlayMenuView menu, IAttemptCountdownView prepareCountdownView, PlayState state, AttemptFlags flags, CarrierState carrier, ICarrierView media, ICarrierView media2,
            ICarrierView speedMedia, DispatcherTimer countdownTimer, SessionJournal? journal, IPlaybackOwner owner, Func<IHistoryActions> history)
        {
            this.game = game;
            this.menu = menu;
            this.state = state;
            this.flags = flags;
            this.carrier = carrier;
            this.media = media;
            this.media2 = media2;
            this.speedMedia = speedMedia;
            this.countdownTimer = countdownTimer;
            this.journal = journal;
            this.owner = owner;
            this.finalizer = new AttemptFinalizer(journal, media, media2, speedMedia, carrier, state, flags, owner, history, UpdatePlayButton); // историю пишет IHistoryActions напрямую (T112s-b11)
            this.carrierOps = new CarrierOps(media, media2, speedMedia, carrier, owner, () => SetPauseMenuCore(true), UpdatePlayButton);
            this.countdown = new PrepareCountdown(prepareCountdownView, state, media, media2, countdownTimer, owner, owner, () => SetPauseMenuCore(false)); // guardOps — тот же owner: IPlaybackOwner наследует IRestartClockGuardOps (T112s-c10a)
            this.entries = new PlayEntries(flags, state, media, owner, carrierOps, countdown, ResumePrep, UpdatePlayButton);
        }

        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Продолжение идёт одним путём с «Продолжить» меню (S102): пауза,
        /// поставленная позой остановки, — откат на момент начала позы и отсчёт «Приготовиться»
        /// (ResumeFromPause); пауза без позы — с места, без отката и без отсчёта. На финале и
        /// на конце трека прежний путь TogglePlay: Space там рестартует с нуля (T20). Вход для
        /// экранов до игры и снимков (клавиша Space и кнопка отладочной панели вне ступени Play);
        /// шаг не пишет (B7d): на ступени Play идут команды автомата и его действия по эффекту.
        /// Тело перенесено в PlayEntries (T111f8sl10).</summary>
        internal void PlayOrResume()
        {
            entries.PlayOrResume();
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
                menu.SetPauseMenuHint(owner.MenuHintText); // свой текст паузы, без «и назад» (S148, T110y1b)
            }

            menu.SetPauseMenu(open);
        }

        /// <summary>
        /// «Продолжить» в меню паузы (S102, S103): с отметкой отката — носитель ставится на момент
        /// начала позы (для видео media.Position; для музыки тем же путём, что перемотка, с
        /// закрытием окна защиты часов, specs/player/sound.md, раздел 4), затем короткий
        /// отсчёт 3 секунды «Приготовиться» и продолжение; отметка снимается. Без отметки —
        /// продолжение с места паузы, как раньше (вход TogglePlay, переход внутри него).
        /// Вход для экранов до игры и снимков: охраны и действие по эффекту (ResumeWithRollback);
        /// шаг не пишет (B7d): на ступени Play продолжение ведёт автомат по строке. Тело
        /// перенесено в PlayEntries (T111f8sl10).
        /// </summary>
        internal void ResumeFromPause()
        {
            entries.ResumeFromPause();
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

        /// <summary>Ядро конца отсчёта «Приготовиться» (B1): последний тик — число скрыто,
        /// часы остановлены; отметку «Приготовиться» снимает шаг, куда строка ведёт автомат до
        /// действия (C1c-1). Зовут действия PrepareEnd*. Шаг не пишет: его пишет автомат по
        /// строке; причину «часы: отсчёт» ставит координатор до смены шага (C1b). Тело
        /// перенесено в PrepareCountdown (T111f8sl10).</summary>
        internal void PrepareEndCore()
        {
            countdown.PrepareEndCore();
        }

        /// <summary>Действие строки «Pause» (B1): пауза с меню паузы (S102, S103). Шаг не
        /// пишет: его пишет автомат по строке. Ядро — CarrierOps.PauseCore (T111f8sl10).</summary>
        internal void Pause()
        {
            carrierOps.PauseCore(fromStopPose: false);
        }

        /// <summary>Действие строки «PauseByStopPose» (B3): пауза с меню и отметкой отката
        /// (S101, S102). Шаг не пишет: его пишет автомат по строке. Ядро — CarrierOps.PauseCore
        /// (T111f8sl10).</summary>
        internal void PauseFromStopPose()
        {
            carrierOps.PauseCore(fromStopPose: true);
        }

        /// <summary>Действие строки «Resume» (B1): продолжение с места паузы (S102). Шаг не
        /// пишет: его пишет автомат по строке. Пуск носителя — CarrierOps.ResumeCarrier
        /// (T111f8sl10).</summary>
        internal void Resume()
        {
            ResumePrep();
            carrierOps.ResumeCarrier();
            UpdatePlayButton();
        }

        /// <summary>Действие строки «ResumeTail» (B1): продолжение, когда музыка кончилась:
        /// часы хвоста идут с места конца файла (S4, T98c). Шаг не пишет: его пишет автомат
        /// по строке. Пуск хвоста — CarrierOps.ResumeTailCarrier (T111f8sl10).</summary>
        internal void ResumeTail()
        {
            ResumePrep();
            carrierOps.ResumeTailCarrier();
            UpdatePlayButton();
        }

        /// <summary>Действие строки «ResumeWithRollback» (B1): продолжение с откатом паузы
        /// позы остановки — носитель на момент начала позы (для видео media.Position; для
        /// музыки тем же путём, что перемотка, с закрытием окна защиты часов,
        /// specs/player/sound.md, раздел 4) и отсчёт «Приготовиться» (S102). Шаг не
        /// пишет: его пишет автомат по строке. Тело перенесено в PrepareCountdown
        /// (T111f8sl10).</summary>
        internal void ResumeWithRollback()
        {
            countdown.ResumeWithRollback();
        }

        /// <summary>Действие строки «PrepareEnd» (B1): конец отсчёта «Приготовиться» и обычный
        /// пуск с места (S102). Шаг не пишет: его пишет автомат по строке.</summary>
        internal void PrepareEnd()
        {
            PrepareEndCore();
            carrierOps.ResumeCarrier();
            UpdatePlayButton();
        }

        /// <summary>Действие строки «PrepareEndTail» (B1): конец отсчёта, когда музыка
        /// кончилась, — часы хвоста идут с места конца файла (S4, T98c). Шаг не пишет: его
        /// пишет автомат по строке.</summary>
        internal void PrepareEndTail()
        {
            PrepareEndCore();
            carrierOps.ResumeTailCarrier();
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
        /// шаг вход не пишет (B7d), у действий таблицы шаг пишет автомат. Тело перенесено
        /// в PlayEntries (T111f8sl10).</summary>
        internal void TogglePlay(bool fromStopPose = false)
        {
            entries.TogglePlay(fromStopPose);
        }

        /// <summary>Текст кнопки плей/пауза всегда синхронен состоянию (кнопка и Space меняют одно и то же).
        /// Вход совместимый, до B7: по автомату идут действия по эффекту.</summary>
        internal void UpdatePlayButton()
        {
            game.SetPlayButton(flags.Paused);
            game.SetPlaying(!flags.Paused);
            game.SetPaused(flags.Paused);
        }

        /// <summary>Действие строки «AttemptFinish» (B4): итог попытки. Шаг не пишет: его пишет
        /// автомат по строке (Final); причину «конец трека» ставит координатор (C1b). Тело
        /// перенесено в AttemptFinalizer (T111f8sl10).</summary>
        internal void AttemptFinish()
        {
            finalizer.AttemptFinish();
        }

        /// <summary>Действие строки «PreviewEndByCarrier» (B4): конец носителя останавливает показ
        /// (S106, T109o2): конец показа с итогом «просмотрен»; причину «конец трека» ставит
        /// координатор (C1b). Шаг не пишет: его пишет автомат по строке. Тело перенесено
        /// в AttemptFinalizer (T111f8sl10).</summary>
        internal void PreviewEndByCarrier()
        {
            finalizer.PreviewEndByCarrier();
        }

        /// <summary>Конец носителя для экранов до игры (прямой вызов драйвера регрессии):
        /// прежний выбор по признаку показа и тело итога; шаг не пишет (B7d). По автомату идут
        /// действия по эффекту AttemptFinish и PreviewEndByCarrier; причину «конец трека» ставит
        /// сам перед ядром: по таблице её ставит координатор (C1b). Тело перенесено
        /// в AttemptFinalizer (T111f8sl10).</summary>
        internal void FinishPlayback()
        {
            finalizer.FinishPlayback();
        }
    }
}
