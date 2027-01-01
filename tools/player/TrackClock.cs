// TrackClock.cs — часы трека окна: мастер-часы носителя (ClockSeconds), защита часов после
// «Сначала» (GuardRestartClock, T106h), строки таймлайна рестарта (RestartDiag) и реальное
// время между тиками сцены (SceneDt) как сущность (T111f8st3, specs/player/architecture.md,
// принцип 11): тела переехали из MainWindow.Startup.cs слово в слово. Состояние рестарта,
// носители и настройки окно отдаёт через узкую поверхность ITrackClockHost (реализует окно
// явно); личное состояние сущности: часы последнего тика сцены (sceneLastTickUtc) и память
// последней строки канала RestartDiag. Канал не пишет строку, совпадающую с последней
// записанной по номеру рестарта, имени и дополнению (память в четырёх приватных полях);
// обращение к закрытому каналу память очищает.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность окна для часов трека (T111f8st3): только члены, которые
    /// читают и пишут перенесённые тела (состояние рестарта и его часы, носители и их
    /// состояние, диагностика рестарта, счётчик исправлений).</summary>
    internal interface ITrackClockHost
    {
        /// <summary>Ожидание начальной позы (S104): часы трека стоят на нуле.</summary>
        bool StartGate { get; }
        /// <summary>Носитель готов.</summary>
        bool MediaOk { get; }
        /// <summary>Носитель видео играет.</summary>
        bool VideoOk { get; }
        /// <summary>Резервные часы при отсутствии носителя.</summary>
        StopwatchLike FallbackClock { get; }
        /// <summary>Перезагрузка носителя при смене ракурса (S19).</summary>
        bool SwitchingCamera { get; }
        /// <summary>Файл музыки закончился (S4, T98c).</summary>
        bool MusicEnded { get; }
        /// <summary>Позиция носителя в момент конца файла музыки.</summary>
        double MusicEndSeconds { get; }
        /// <summary>Часы от конца файла музыки.</summary>
        StopwatchLike MusicTailClock { get; }
        /// <summary>Позиция носителя: чтение в часах и записи в защите часов (T106h).</summary>
        TimeSpan MediaPosition { get; set; }
        /// <summary>Последняя прочитанная позиция видео (держится при смене ракурса, S19).</summary>
        double LastVideoSeconds { get; set; }
        /// <summary>Момент «Сначала», с которого часы трека защищаются (T106h).</summary>
        DateTime RestartClockGuardUtc { get; }
        /// <summary>Момент первого хода часов после «Сначала»; MinValue — часы ещё не пошли.</summary>
        DateTime RestartClockStartUtc { get; set; }
        /// <summary>Скорость звукового тракта (ступень).</summary>
        double SpeedFactor { get; }
        /// <summary>Счётчик исправлений защиты часов за прогон.</summary>
        int RestartClockFixes { get; set; }
        /// <summary>Диагностика рестарта активна (регрессия, часы в окне 2 с; также при флаге DiagForced, его ставит сегмент регрессии).</summary>
        bool RestartDiagActive { get; }
        /// <summary>Буфер строк диагностики рестарта: пишет сущность, сливает регрессия.</summary>
        List<string> RestartDiagLines { get; }
        /// <summary>Номер текущего рестарта с нуля (строки «диаг R#N»).</summary>
        int RestartDiagRun { get; }
        /// <summary>Секундомер диагностики рестарта.</summary>
        System.Diagnostics.Stopwatch RestartDiagClock { get; }
    }

    /// <summary>Часы трека окна (T111f8st3): мастер-часы носителя, защита часов после «Сначала»
    /// (T106h), накопитель строк таймлайна рестарта и реальное время между тиками сцены.
    /// Состояние окна — через ITrackClockHost; своё: часы последнего тика сцены (T109t3) и
    /// память последней строки канала RestartDiag (T112x). RestartDiag с правилом повтора:
    /// строка, совпадающая с последней записанной по номеру рестарта, имени и дополнению,
    /// не пишется (память в четырёх приватных полях); обращение к закрытому каналу память
    /// очищает.</summary>
    internal sealed class TrackClock
    {
        internal IClock Clock { get; set; } = SystemClock.Instance; // часы SceneDt и защиты часов рестарта (T112s-a7)

        private readonly ITrackClockHost host;
        private DateTime sceneLastTickUtc = DateTime.MinValue; // часы реального времени сцены: проверка и настройка (T109t3)
        private bool diagLineWritten; // есть ли в памяти последняя записанная строка канала RestartDiag (T112x)
        private int diagLineRun; // её номер рестарта: то же значение, которое строка ставит после R#
        private string diagLineWho = string.Empty; // её имя
        private string diagLineExtra = string.Empty; // её дополнение; время dt в память не входит (T112x)

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public TrackClock(ITrackClockHost host)
        {
            this.host = host;
        }

        /// <summary>Реальное время между тиками сцены — быстрой проверки (S114) и полной настройки
        /// (S112, S113), не больше 0.1 секунды на тик (T109t3): удержания считаются в секундах
        /// настенных, а не в тиках таймера. По образцу TutorialDt; зовётся один раз за тик OnTick,
        /// часы «от прошлого вызова» дважды за тик звать нельзя.</summary>
        internal double SceneDt()
        {
            var now = Clock.UtcNow;
            var dt = sceneLastTickUtc == DateTime.MinValue ? 0.0 : (now - sceneLastTickUtc).TotalSeconds;
            sceneLastTickUtc = now;
            return Math.Max(0.0, Math.Min(0.1, dt));
        }

        /// <summary>Строка таймлайна после «Сначала»: время от нажатия и событие-источник.
        /// Значения передаёт вызывающий код — метод сам не читает media.Position и
        /// speedMedia.Position: лишнее чтение в паузе переоткрытия меняет гонку (T106h).
        /// Строка пишется по смене состояния (T112x, specs/player/restart-diag-dedupe-change.md):
        /// повтор подряд — совпали номер рестарта, имя и дополнение — не пишется, время dt
        /// в сравнении не участвует; обращение к неактивному каналу строку не пишет и
        /// очищает память, поэтому первое обращение после открытия канала пишет снова.</summary>
        internal void RestartDiag(string who, string extra)
        {
            if (!host.RestartDiagActive)
            {
                diagLineWritten = false; // закрытый канал: память последней строки очищается (С3)
                return;
            }

            var run = host.RestartDiagRun; // одно чтение: то же значение в сравнении, памяти и строке
            if (diagLineWritten && diagLineRun == run
                && diagLineWho == who && diagLineExtra == extra)
            {
                return; // та же строка подряд: повтор не пишется (С1, С6)
            }

            diagLineWritten = true;
            diagLineRun = run;
            diagLineWho = who;
            diagLineExtra = extra;
            host.RestartDiagLines.Add("диаг R#" + run.ToString(CultureInfo.InvariantCulture)
                + " dt=" + host.RestartDiagClock.Elapsed.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture)
                + " " + who
                + (extra.Length > 0 ? " " + extra : string.Empty));
        }

        /// <summary>
        /// Мастер-часы (S1): позиция носителя — видео или музыки (specs/player/sound.md, раздел 2);
        /// при переключении ракурса (S19) позиция держится на последнем значении, чтобы призраки не
        /// прыгали на ноль, пока MediaElement перезагружает файл. После конца файла музыки (S4, T98c,
        /// раздел 3) — время конца файла плюс резервные часы, пущенные в этот момент с текущей
        /// скоростью; пауза их останавливает, продолжение пускает, смена скорости действует.
        /// </summary>
        internal double ClockSeconds() // internal: Regression/MusicPlaybackRegression.cs, MusicStageHalfRegression.cs, MusicSpeedGuardRegression.cs, MusicShortWavRegression.cs (T111f8sr)
        {
            if (host.StartGate)
            {
                // Ожидание начальной позы (S104, T109zg): часы трека стоят на нуле при любом
                // носителе — видео и музыка стоят на нуле сами, резервные часы маскируются,
                // чтобы призрак не танцевал, пока игрок встаёт в позу первого движения
                return 0;
            }

            if (!host.MediaOk)
            {
                return host.FallbackClock.TotalSeconds;
            }

            if (host.SwitchingCamera)
            {
                return host.LastVideoSeconds;
            }

            if (host.MusicEnded)
            {
                return host.MusicEndSeconds + host.MusicTailClock.TotalSeconds;
            }

            host.LastVideoSeconds = host.MediaPosition.TotalSeconds;
            return host.LastVideoSeconds;
        }

        /// <summary>Защита часов трека после «Сначала» у записи с музыкой (T106h): после
        /// переоткрытия на ступени не 1 носитель в первые доли секунды уводит позицию вперёд
        /// (скорость звукового тракта — обратная ступени, пока не применится SpeedRatio),
        /// часы прыгают к 0.5-0.8 с и все потребители времени трека — второй элемент, призрак,
        /// HUD — прыгают вместе с ними. В окне 2 с после «Сначала» позиция, опережающая линию
        /// «время с нуля часов × ступень» больше допуска 0.12 с, возвращается на линию.
        /// Отставание (мёртвое время до хода часов, ступень 2) не трогается: часы сами
        /// догоняют линию, когда носитель начинает играть. У видео путь Stop+Play стабилен —
        /// защита не нужна и не включается.</summary>
        internal void GuardRestartClock()
        {
            if (!host.MediaOk || host.VideoOk || host.SwitchingCamera || host.MusicEnded)
            {
                return;
            }

            var sinceRestart = (Clock.UtcNow - host.RestartClockGuardUtc).TotalSeconds;
            if (sinceRestart < 0 || sinceRestart > 2.0)
            {
                return;
            }

            var pos = host.MediaPosition.TotalSeconds;
            if (host.RestartClockStartUtc == DateTime.MinValue)
            {
                // часы ещё не пошли с нуля: запомнить момент первого хода (молчание до этого — норма)
                if (pos > 0.001)
                {
                    host.RestartClockStartUtc = Clock.UtcNow;
                }

                return;
            }

            var bound = (Clock.UtcNow - host.RestartClockStartUtc).TotalSeconds * Math.Abs(host.SpeedFactor) + 0.12;
            if (pos > bound)
            {
                var wasPos = pos;
                host.MediaPosition = TimeSpan.FromSeconds(bound - 0.12); // на линию: скачок переоткрытия
                host.RestartClockFixes++;
                RestartDiag("защита-часов", "clock_было=" + wasPos.ToString("0.000", CultureInfo.InvariantCulture)
                    + " clock_стало=" + (bound - 0.12).ToString("0.000", CultureInfo.InvariantCulture)
                    + " от_нуля=" + (Clock.UtcNow - host.RestartClockStartUtc).TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture));
            }
        }
    }
}
