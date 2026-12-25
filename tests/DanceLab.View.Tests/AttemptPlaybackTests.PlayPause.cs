// T111f8w: AttemptPlayback без окна (spec T111f8w): сущность строится со StubAttemptView, новым
// PlayState, записывающим владельцем RecordingOwner (IPlaybackOwner) и настоящим DispatcherTimer;
// носители — настоящие MediaElement без источника (с B1 факты ведут ветки паузы и пуска:
// Play/Pause без источника безопасны), журнал передан как null! (заглушка) — охраны тел
// гарантируют, что журнал не пишется. Все факты — без загрузки носителей.
// С задачи C1c-1 изменения автомата (specs/player/trial-architecture-change.md) шесть признаков хода
// (показ, итог, ожидание позы, отсчёт «Приготовиться», отметка отката, меню паузы) выводятся из шага
// автомата классом AttemptFlags: тест ставит шаг двойнику потока до вызова тела, как автомат.

using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Flow;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Управление воспроизведением без окна (T111f8w): плей/пауза, меню паузы, конец носителя.</summary>
    public partial class AttemptPlaybackTests
    {

        /// <summary>Факт 1: кнопка плей/пауза синхронна паузе — при паузе и без неё.</summary>
        [Fact]
        public void UpdatePlayButton_ReflectsPaused() => Run((playback, view, _, state, carrier, flow, flags) =>
        {
            carrier.Halted = true;
            playback.UpdatePlayButton();
            Assert.Equal(new[] { "SetPlayButton True", "SetPlaying False", "SetPaused True" }, view.Calls);
            carrier.Halted = false;
            view.Calls.Clear();
            playback.UpdatePlayButton();
            Assert.Equal(new[] { "SetPlayButton False", "SetPlaying True", "SetPaused False" }, view.Calls);
        });

        /// <summary>Факт 4: охраны TogglePlay (носитель, ожидание позы, показ, отсчёт «Приготовиться») —
        /// ни одного вызова вида и владельца; шаги этих состояний отметки отката не несут (C1c-1).</summary>
        [Fact]
        public void TogglePlay_Guards_Quiet() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            playback.TogglePlay(); // носитель не открыт (MediaOk = false)
            owner.MediaOk = true;
            flow.Step = PlaySteps.WaitStartPose; // ожидание начальной позы: шаг автомата
            playback.TogglePlay(); // ожидание начальной позы
            flow.Step = PlaySteps.Preview; // показ
            playback.TogglePlay(); // показ
            carrier.Halted = true; flow.Step = PlaySteps.Prepare; // отсчёт «Приготовиться» (S102): шаг Prepare даёт признак
            playback.TogglePlay(); // отсчёт «Приготовиться» не перебивается
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            Assert.False(flags.StopPoseRollback); // записи флагов нет: ни один из шагов отметки отката не несёт
        });

        /// <summary>Факт 5: маршрутизация PlayOrResume — ожидание позы без вызовов, пауза с откатом
        /// уходит в продолжение (отсчёт «Приготовиться»), пауза с итогом — в TogglePlay (тихо).
        /// Признаки хода — шаги автомата до действия (C1c-1).</summary>
        [Fact]
        public void PlayOrResume_RoutesByState() => Run((playback, view, owner, state, carrier, flow, flags) =>
        {
            carrier.Halted = true; flow.Step = PlaySteps.WaitStartPose;
            playback.PlayOrResume(); // ожидание начальной позы: возврат без вызовов
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
            flow.Step = PlaySteps.PauseMenu + PlaySteps.StopSuffix; // пауза позой остановки: шаг несёт отметку отката
            playback.PlayOrResume(); // продолжение с откатом: отсчёт «Приготовиться» (носитель не тронут)
            flow.Step = PlaySteps.Prepare; // строка ResumeWithRollback ведёт в Prepare до действия: шаг даёт признак «Приготовиться»
            Assert.True(flags.ResumeCountdown);
            Assert.Equal(3, state.CountdownRemaining);
            view.Calls.Clear(); owner.Calls.Clear();
            carrier.Halted = true; flow.Step = PlaySteps.Final; // пауза с итогом
            playback.PlayOrResume(); // пауза с итогом: TogglePlay молчит по охране носителя
            Assert.Empty(view.Calls);
            Assert.Empty(owner.Calls);
        });
    }
}
