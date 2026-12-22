// Attempt/AttemptPlayback.cs — управление воспроизведением (T111f8w, specs/player/trial-architecture.md,
// задача T111f8, строка T111f8t–T111f8x): плей/пауза, меню паузы, продолжение с откатом и конец
// носителя — семь методов, перенесённые из Features/AttemptFeature.cs слово в слово. Таблица замен
// (T111f8w): флаги хода — свойства держателя PlayState (state.*), члены узла и чужие группы —
// узкая поверхность IPlaybackOwner (owner.*), которую реализует фича. Фича остаётся владельцем
// связей: шаг автомата по-прежнему пишется только StepTo фичи (через owner.StepTo).
using System;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>Узкая поверхность владельца (фичи) для AttemptPlayback (T111f8w, правило 9 шаблона
    /// выноса, образец IRecordCardClock): ровно те члены, которые зовут перенесённые тела. Реализует
    /// AttemptFeature явными реализациями (одна строка на член).</summary>
    internal interface IPlaybackOwner
    {
        bool MediaOk { get; }

        bool Media2Ok { get; }

        bool VideoOk { get; }

        bool MusicEnded { get; }

        double SpeedFactor { get; }

        int ViewCount { get; }

        double StopPoseStartClock { get; }

        DateTime RestartClockGuardUtc { set; }

        string? SpeedSoundFile { get; }

        double SpeedSoundStep { get; }

        bool SpeedSoundOpened { get; }

        UiMode UiMode { get; }

        string MenuHintText { get; }

        IAttemptClock MusicTailClock { get; }

        string Pos();

        double ClockSeconds();

        void EndPreview(bool done, double sec);

        void AppendAttemptsForAll(bool done, double sec);

        void RestartDiag(string who, string extra);

        void StepTo(string step);

        void StepByFlags();

        string RestartFromZeroCore(bool viaStartGate = false);

        void ClosePauseCameraScreensCore();

        void ShowFinalOverlayByMode();
    }

    /// <summary>Управление воспроизведением (T111f8w): кнопки и клавиша «плей/пауза», меню паузы,
    /// «Продолжить» с откатом позы остановки и конец носителя. Состояние хода — в держателе
    /// PlayState; узел, чужие группы и шаг автомата — через IPlaybackOwner (шаг пишет только
    /// StepTo фичи).</summary>
    internal sealed class AttemptPlayback
    {
        private readonly IAttemptView game; // поверхность показа; имя прежнее — тела методов не менялись
        private readonly PlayState state;   // держатель флагов хода (T111f8t)
        private readonly MediaElement media, media2, speedMedia;
        private readonly DispatcherTimer countdownTimer;
        private readonly SessionJournal? journal;
        private readonly IPlaybackOwner owner; // узкая поверхность владельца (фичи) — правило 9 шаблона выноса

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public AttemptPlayback(IAttemptView game, PlayState state, MediaElement media, MediaElement media2,
            MediaElement speedMedia, DispatcherTimer countdownTimer, SessionJournal? journal, IPlaybackOwner owner)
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

        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Продолжение идёт одним путём с «Продолжить» меню (S102): пауза,
        /// поставленная позой остановки, — откат на момент начала позы и отсчёт «Приготовиться»
        /// (ResumeFromPause); пауза без позы — с места, без отката и без отсчёта. На финале и
        /// на конце трека прежний путь TogglePlay: Space там рестартует с нуля (T20).</summary>
        internal void PlayOrResume()
        {
            if (state.Paused && !state.FinalShown)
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
        /// строка подсказки получает свой текст паузы, без «и назад» (S148, T110y1b). Вход
        /// (T111f3c1a): в конце группы — переход, открытие → PauseMenu, закрытие → шаг по полям.</summary>
        internal void SetPauseMenu(bool open)
        {
            SetPauseMenuCore(open);
            if (open) { owner.StepTo(PlaySteps.PauseMenu); return; } // открытие: меню паузы (S103)
            owner.StepByFlags(); // закрытие: шаг решают оставшиеся поля (экраны, пауза)
        }

        /// <summary>Ядро меню паузы (T111f3c1a): прежнее тело без перехода; зовут вход
        /// и чужие группы (продолжение, рестарт, старт попытки, показ, загрузка записи).</summary>
        internal void SetPauseMenuCore(bool open)
        {
            state.PauseMenuOpen = open;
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
        /// Вход (T111f3c1a): охраны — без перехода; откат в конце группы → Prepare.
        /// </summary>
        internal void ResumeFromPause()
        {
            if (state.StartGate)
            {
                return; // ожидание начальной позы (S104): «продолжить» не работает, трек ждёт позу
            }
            if (!state.Paused || state.FinalShown || state.CountdownRemaining > 0)
            {
                return; // продолжение — только с паузы трека без отсчёта и без итога
            }

            if (!state.StopPoseRollback)
            {
                TogglePlay();
                return;
            }

            state.StopPoseRollback = false; // отметка снимается (S102)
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
            state.ResumeCountdown = true;
            state.CountdownRemaining = 3;
            game.SetCountdown(state.CountdownRemaining);
            game.SetCountdownOverlay(owner.UiMode != UiMode.Game); // в игре отсчёт рисует игровой слой
            game.ShowCountdown(state.CountdownRemaining);
            game.ShowPrepare("Приготовиться");
            countdownTimer.Stop(); // повторное «Продолжить» во время отсчёта перезапускает отсчёт
            countdownTimer.Start();
            owner.StepTo(PlaySteps.Prepare); // «приготовиться» и отсчёт 3 с (S102)
        }


        /// <summary>Кнопки и клавиша «плей/пауза» (S102): на паузе — продолжение, на идущем
        /// треке — пауза. Вход (T111f3c1a): охраны — без перехода; продолжение → Playing
        /// (ветка конца трека — шаг ядра RestartFromZeroCore), пауза → PauseMenu.</summary>
        internal void TogglePlay(bool fromStopPose = false)
        {
            if (!owner.MediaOk)
            {
                return;
            }

            if (state.StartGate || state.PreviewMode)
            {
                return; // ожидание начальной позы (S104) и показ (S106): пуск и пауза не работают
            }

            if (state.Paused && state.ResumeCountdown)
            {
                return; // отсчёт «Приготовиться» не перебивается паузой-продолжением (S102): по его конце TogglePlay сам продолжит
            }

            if (state.Paused)
            {
                state.StopPoseRollback = false; // продолжение без «Продолжить» с отката: отметку снимает любой пуск
                SetPauseMenuCore(false);
                owner.ClosePauseCameraScreensCore(); // продолжение закрывает экраны ракурсов паузы (T109le)

                // конец файла музыки (S4, T98c): продолжение пускает часы трека с места конца файла;
                // сам носитель остаётся на конце — Play() с конца сразу даёт MediaEnded и сбросил бы часы.
                // Итоговый экран не трогаем: Space на итоге ведёт в ветку IsAtEnd (рестарт с нуля)
                if (owner.MusicEnded && !state.FinalShown)
                {
                    owner.MusicTailClock.SetRate(owner.SpeedFactor);
                    state.Paused = false;
                    owner.StepTo(PlaySteps.Playing); // часы пошли с места конца файла (S4, T98c)
                    UpdatePlayButton();
                    return;
                }

                // после MediaEnded Play() продолжает с конца и сразу кончается: начинаем с нуля
                // (порог и сравнение с NaturalDuration — в MediaQuirks.IsAtEnd, T23)
                if (MediaQuirks.IsAtEnd(media.Position, media.NaturalDuration))
                {
                    owner.StepTo(owner.RestartFromZeroCore()); // шаг, который вернуло ядро рестарта (T111f3c1a)
                    return;
                }

                media.Play();
                state.Paused = false;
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

                owner.StepTo(PlaySteps.Playing); // продолжение с места паузы (S102)
            }
            else
            {
                state.StopPoseRollback = fromStopPose; // отметка отката только у паузы позой остановки (S102)
                media.Pause();
                state.Paused = true;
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
                owner.StepTo(PlaySteps.PauseMenu); // пауза трека открывает меню (S103)
            }

            UpdatePlayButton();
        }


        /// <summary>Текст кнопки плей/пауза всегда синхронен состоянию (кнопка и Space меняют одно и то же).</summary>
        internal void UpdatePlayButton()
        {
            game.SetPlayButton(state.Paused);
            game.SetPlaying(!state.Paused);
            game.SetPaused(state.Paused);
        }


        /// <summary>
        /// Конец носителя (specs/player/trial-sound.md, раздел 3, T91): пауза и итоговый экран одним
        /// путём для конца видео (MediaEnded) и конца движения у музыки (тик окна). Пауза ставится
        /// явно: у музыки тик ловит конец движения раньше естественного конца файла; постановка на
        /// паузу законченного носителя (музыка короче движения, S4) ошибкой не является. У музыки,
        /// дошедшей до конца движения после конца файла, часы трека останавливаются вместе с носителем.
        /// </summary>
        internal void FinishPlayback()
        {
            journal?.Reason("конец трека"); // пауза и итог не от ввода (T110ad2, контракт «Явные причины»)
            if (state.PreviewMode)
            {
                owner.EndPreview(done: true, sec: owner.ClockSeconds()); // конец носителя останавливает показ (S106, T109o2); без перехода — выход из показа ведёт окно (T111f3c1a)
                return;
            }

            journal?.Note("event", "попытка окончена"); // конец попытки (T110ad2)
            if (owner.MediaOk && !state.Paused)
            {
                media.Pause();
            }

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

            state.Paused = true;
            state.FinalDurationSec = owner.ClockSeconds(); // длительность трека на конец (T20)
            owner.AppendAttemptsForAll(done: true, sec: state.FinalDurationSec); // оконченная попытка в историю (trial-history, раздел 2; вдвоём — по записи игроку каждому, T107d)
            owner.ClosePauseCameraScreensCore(); // конец трека закрывает экраны ракурсов: итог не остаётся под ними (S103, T109le3)
            owner.ShowFinalOverlayByMode(); // с оценкой — итоги (T20), без оценки — карточка «Трек закончен» (S28); вдвоём — две колонки (T107d)
            owner.StepTo(PlaySteps.Final); // итог попытки (T20, S28; T111f3c1a)
            UpdatePlayButton();
        }
    }
}
