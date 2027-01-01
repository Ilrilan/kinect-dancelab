// PreviewFlow — сущность «показ записи» (S106), вынесенная из MediaFeature.cs при дроблении
// по правилу размеров владельца (T111f8sd8): «Посмотреть», конец показа по позе, кнопке или
// концу носителя, строки истории preview. Код перенесён слово в слово; состояние окна фича
// читает через IMediaHost, показ — через IMediaView (реализует GameChrome), ход танца, вход
// и история — лениво через фабрики, как в исходной фиче.
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Сущность показа записи (S106, T111f8sd8): начало показа, конец по позе,
    /// кнопке или концу носителя, запись строк истории preview (по игроку вдвоём).</summary>
    internal sealed class PreviewFlow
    {
        private readonly IMediaHost host;
        private readonly IMediaView game;
        private readonly Func<IAttemptActions> attemptFactory; // лениво: ход танца зовёт носители в ответ (правило 9, T111f3-lite)
        private readonly Func<ILoginActions> loginFactory;     // лениво: вход (правило 9, T111f5b3-2)
        private readonly Func<IHistoryActions> historyFactory; // лениво: история (правило 9, T111f5b3-2)
        private readonly MediaElement media;   // носитель: поле окна, передано в конструктор

        /// <summary>Фича хода танца: resolving в момент вызова, не в конструкторе (как Func&lt;IProfilesActions&gt;).</summary>
        private IAttemptActions Attempt => attemptFactory();

        /// <summary>Поверхности чужих фич: resolving в момент вызова, не в конструкторе,
        /// чтобы ленивые свойства окна не зацикливались (правило 9, T111f5b3-2).</summary>
        private ILoginActions Login => loginFactory();
        private IHistoryActions History => historyFactory();

        internal PreviewFlow(IMediaHost host, IMediaView game, MediaElement media,
            Func<IAttemptActions> attempt, Func<ILoginActions> login, Func<IHistoryActions> history)
        {
            this.host = host;
            this.game = game;
            this.attemptFactory = attempt;
            this.loginFactory = login;
            this.historyFactory = history;
            this.media = media;
        }

        /// <summary>
        /// Режим показа (S106): «Посмотреть» открывает ступень Play без отсчёта и без ожидания
        /// начальной позы — носитель идёт с нуля (RestartFromZero), оценка, подсчёт и призрак
        /// игрока отключены (UpdateLive/UpdateLiveDuo с score: false), курсор жеста не
        /// показывается (трек идёт, целей нет), на игровом экране надпись «Показ» и кнопка
        /// «Остановить показ». Распознаётся только поза остановки. Конец показа — поза, кнопка
        /// или конец носителя: EndPreview с экраном «Показ закончен» и строкой истории preview.
        /// </summary>
        internal void StartPreview()
        {
            Attempt.BeginPreview(); // ход танца: финал, меню, отсчёт и трекеры сброшены, носитель с нуля, показ включён (T111f3-lite)
            Login.ShowPreGame(false);
        }

        /// <summary>Действие строки «PreviewEnd» (S106): тот же конец показа, что поза остановки.
        /// Без охраны по признаку показа (C1c-1): признак выводится из шага автомата, а к моменту
        /// действия автомат уже ушёл с шага Preview на экран после показа; строка есть только у шага
        /// Preview, поэтому отдельная охрана не нужна. Прямых вызовов вне таблицы нет.</summary>
        internal void StopPreviewByButton()
        {
            EndPreview(done: false, sec: host.ClockSeconds());
        }

        /// <summary>
        /// Конец показа (S106): носитель ставится на паузу, пишется строка истории с Preview true
        /// и итогом 0 (просмотренный и прерванный показ попыткой не считаются), открывается экран
        /// «Показ закончен» — «Танцевать» начинает попытку через ожидание начальной позы,
        /// «К трекам» ведёт в главное меню.
        /// </summary>
        internal void EndPreview(bool done, double sec)
        {
            Attempt.PreviewEnded(); // ход танца: режим показа выключен (T111f3-lite)
            WritePreviewRows(sec, done);
            if (host.MediaOk && !Attempt.CarrierHalted)
            {
                media.Pause();
                Attempt.Hold(); // пауза — команда хода (T111f3-lite)
            }

            if (host.ViewCount == ViewModes.Max && host.Media2Ok)
            {
                host.Media2.Pause(); // конец показа: носитель стоит — второй вид на паузе (S131)
            }

            if (host.SpeedSoundFile != null)
            {
                host.SpeedMedia.Pause(); // конец показа: и второй стоит (T106b)
            }

            if (host.MusicEnded)
            {
                host.SetTailClockRate(0); // часы после конца файла музыки останавливаются (S4, T98c)
            }

            Attempt.UpdatePlayButton();
            game.HideAllOverlays();
            Login.ShowPreGame(true);
            host.ShowPreviewDoneScreen();
        }

        /// <summary>Запись показа в историю (S106, T109o2): строка попытки с Preview true и
        /// итогом 0; в показатели танца и сводки она не входит (ядро T109o1), но отмечает запись
        /// показанной — предложение показа для этой записи больше не открывается. Вдвоём — по
        /// строке каждому игроку, как попытки (duel, T107d). Состояния снимков с
        /// демо-историей файл не пишут.</summary>
        internal void WritePreviewRows(double sec, bool done)
        {
            if (host.DemoHistory)
            {
                return; // состояния снимков: демо-история в памяти, файл не читается и не меняется (S12)
            }

            if (host.DuoAttemptOn())
            {
                foreach (var profileId in host.DuoProfileIds())
                {
                    WritePreviewRow(profileId, sec, done);
                }

                return;
            }

            WritePreviewRow(host.Profiles.CurrentId, sec, done);
        }

        /// <summary>Часы всемирного времени (D2, T112s-a8): штамп строки истории preview.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Строка показа одного профиля (S106, T109o2): тот же разбор полей, что у
        /// попытки (CatalogHistoryFields), итог 0, попытка в ходу не поднимается. Ошибка записи
        /// (диск, права) игру не прерывает — отладочная печать, как у попытки.</summary>
        internal void WritePreviewRow(string? profileId, double sec, bool done)
        {
            if (host.DemoHistory || string.IsNullOrEmpty(profileId))
            {
                return;
            }

            var owner = profileId!; // не пусто: проверено выше, как в AppendAttemptCore
            try
            {
                History.CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);
                var attempt = new AttemptRecord(
                    Clock.UtcNow, host.Opts.Seq, style, level, typeNo, title,
                    0.0, 0, 0.0, sec, host.SpeedFactor, done, preview: true);
                AttemptHistory.Append(History.HistoryPath(owner), attempt);
                // строка дописывается и в список в памяти окна ([history.md](history.md), раздел 6):
                // карточка записи и предложение показа видят её без перечитывания файла
                if (host.HistoryOwner == owner)
                {
                    var updated = new List<AttemptRecord>(host.History) { attempt };
                    host.History = updated;
                    host.PreviewHistoryUpdated(host.History);
                }
            }
            catch (Exception ex)
            {
                host.SayDebug(host.UiMode == UiMode.Game
                    ? "История показа не сохранилась."
                    : "История показа не сохранилась. " + ex.Message);
            }
        }
    }
}
