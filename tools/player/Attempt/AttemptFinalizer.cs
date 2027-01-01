// Attempt/AttemptFinalizer.cs — итог попытки и конец носителя (T111f8sl10, разбор
// Attempt/AttemptPlayback.cs): тела ShowFinalCore, AttemptFinish, PreviewEndByCarrier и
// FinishPlayback перенесены из AttemptPlayback.cs слово в слово. Поверхность прежняя:
// внутренние методы остаются на AttemptPlayback и зовут этот тип. Обновление кнопки
// плей/паузы приходит параметром updatePlayButton (остаётся на AttemptPlayback).
using System;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Итог попытки и конец носителя (T111f8sl10): конец носителя одним путём для конца
    /// видео и конца движения у музыки (ShowFinalCore), действие AttemptFinish, конец показа
    /// PreviewEndByCarrier и совместимый вход FinishPlayback для экранов до игры. Тела
    /// перенесены из AttemptPlayback.cs слово в слово.</summary>
    internal sealed class AttemptFinalizer
    {
        private readonly SessionJournal? journal;
        private readonly ICarrierView media, media2, speedMedia; // виды носителей окна (T112s-c6d)
        private readonly CarrierState carrier;
        private readonly PlayState state;
        private readonly AttemptFlags flags;
        private readonly IPlaybackOwner owner;
        private readonly Func<IHistoryActions> history; // история пишется попыткой напрямую (правило 9, T112s-b11)
        private readonly Action updatePlayButton; // кнопка плей/пауза остаётся на AttemptPlayback

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public AttemptFinalizer(SessionJournal? journal, ICarrierView media, ICarrierView media2, ICarrierView speedMedia,
            CarrierState carrier, PlayState state, AttemptFlags flags, IPlaybackOwner owner, Func<IHistoryActions> history, Action updatePlayButton)
        {
            this.journal = journal;
            this.media = media;
            this.media2 = media2;
            this.speedMedia = speedMedia;
            this.carrier = carrier;
            this.state = state;
            this.flags = flags;
            this.owner = owner;
            this.history = history;
            this.updatePlayButton = updatePlayButton;
        }

        /// <summary>Ядро итога попытки (B4): конец носителя (specs/player/sound.md, раздел 3,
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

            if (owner.ViewCount == DanceLab.Core.Profiles.ViewModes.Max && owner.Media2Ok)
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
            history().AppendAttemptsForAll(done: true, sec: state.FinalDurationSec); // оконченная попытка в историю (history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            owner.ClosePauseCameraScreensCore(); // конец трека закрывает экраны ракурсов: итог не остаётся под ними (S103, T109le3)
            owner.ShowFinalOverlayByMode(); // с оценкой — итоги (T20), без оценки — карточка «Трек закончен» (S28); вдвоём — две колонки (T107d)
        }

        /// <summary>Действие строки «AttemptFinish» (B4): итог попытки. Шаг не пишет: его пишет
        /// автомат по строке (Final); причину «конец трека» ставит координатор (C1b).</summary>
        internal void AttemptFinish()
        {
            ShowFinalCore();
            updatePlayButton();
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
            updatePlayButton();
        }
    }
}
