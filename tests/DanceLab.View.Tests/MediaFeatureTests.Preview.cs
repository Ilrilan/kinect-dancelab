// T111f5b (+ дополнение): безоконная проверка фичи «носители» (specs/player/trial-architecture.md,
// раздел «Фичи», «Шаблон выноса фичи», шаг 6): фича с подставными поверхностями — записывающие
// заглушки IMediaView и IMediaHost; после вызова метода фичи заглушки записали ожидаемые вызовы
// вида и окна с ожидаемыми аргументами, состояние окна (поля области живут в окне) изменилось
// как в сегодняшнем коде. Методы, работающие с медиа, устройствами и таймерами
// (EnsureMusicOpenedAsync, ApplySpeedSound, TrackSpeedSound, Pos, Dur), без окна не проверяются.
// Фича создаётся и вызывается в одном STA-потоке StaRunner (владение WPF), окно не создаётся.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using DanceLab.Core.Profiles;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class MediaFeatureTests : IDisposable
    {
        /// <summary>Факт 3: «Посмотреть» (S106) — показ начинается командой хода (T111f3-lite):
        /// фича носителей зовёт BeginPreview и сразу ShowPreGame(false); носители вида и финала,
        /// меню и отсчёта больше не касаются — всё это внутри команды владельца.</summary>
        [Fact]
        public void StartPreview_ShowsPreviewStateAndCalls()
        {
            Run((feature, view, host, attempt) =>
            {
                feature.StartPreview();
                Assert.True(host.PreviewMode); // владелец включил режим показа (вид); признак хода с C1c-1 выводится из шага автомата
                Assert.Equal(new[] { "BeginPreview" }, attempt.Calls);
                Assert.Equal(new[] { "ShowPreGame False" }, Login.Calls); // показ — поверхность входа (T111f5b3-2)
                Assert.Empty(host.Calls);
                Assert.Empty(view.Calls); // SetPreview, отсчёт и финал — часть команды BeginPreview
            });
        }

        /// <summary>Факт 4: конец показа (S106) — команда PreviewEnded и состояние снято, экран
        /// «Показ закончен»; в состоянии снимков история не пишется (S12), часы хвоста музыки
        /// не тронуты (музыка не закончилась).</summary>
        [Fact]
        public void StopPreviewByButton_EndsPreviewWithExpectedCalls()
        {
            Run((feature, view, host, attempt) =>
            {
                host.DemoHistoryValue = true; // состояние снимков: история в памяти, файл не пишется (S12)
                feature.StartPreview();
                host.MediaOkValue = true; // носитель открыт: конец показа ставит его на паузу командой хода
                view.Calls.Clear();
                host.Calls.Clear();
                attempt.Calls.Clear();
                Login.Calls.Clear();
                host.ClockSecondsValue = 12.25;
                feature.StopPreviewByButton();
                Assert.False(host.PreviewMode);
                Assert.Equal(new[] { "PreviewEnded", "Hold", "UpdatePlayButton" }, attempt.Calls); // конец показа, пауза и кнопка на прежних местах
                Assert.Equal(new[] { "HideAllOverlays" }, view.Calls);
                Assert.Equal(new[] { "ShowPreGame True" }, Login.Calls); // показ — поверхность входа (T111f5b3-2)
                Assert.Equal(new[] { "ShowPreviewDoneScreen" }, host.Calls);
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("SetTailClockRate")); // musicEnded=false: часы не тронуты
                Assert.DoesNotContain(host.Calls, c => c.StartsWith("PreviewHistoryUpdated"));
            });
        }

        /// <summary>Факт 5: кнопка «Остановить показ» — действие строки PreviewEnd без охраны по
        /// признаку показа (C1c-1): строка есть только у шага Preview, к моменту действия автомат
        /// уже ушёл на экран после показа. Тело зовёт конец показа при любом признаке носителя;
        /// носитель закрыт — паузы нет (охрана носителя осталась в ядре EndPreview).</summary>
        [Fact]
        public void StopPreviewByButton_CallsEndPreviewWithoutGuard()
        {
            Run((feature, view, host, attempt) =>
            {
                host.DemoHistoryValue = true; // состояние снимков: история в памяти, файл не пишется (S12)
                feature.StopPreviewByButton();
                Assert.False(host.PreviewMode);
                Assert.Equal(new[] { "PreviewEnded", "UpdatePlayButton" }, attempt.Calls); // конец показа и кнопка; Hold нет: носитель закрыт
                Assert.Equal(new[] { "HideAllOverlays" }, view.Calls);
                Assert.Equal(new[] { "ShowPreGame True" }, Login.Calls); // показ — поверхность входа (T111f5b3-2)
                Assert.Equal(new[] { "ShowPreviewDoneScreen" }, host.Calls);
            });
        }
    }
}
