// Запись сеанса кнопкой «Запись» — вынесена из MainWindow.Capture.cs при дроблении по правилу
// размеров владельца (T111f8cv1, один тип в файле). Тела ToggleRecord и StopRecorder перенесены
// слово в слово; нужное от окна приходит через ISessionRecorderHost (MainWindow реализует
// интерфейс явно, по одной строке на член, хост подаётся параметром метода, как solver.Solve(this)).
using System;
using System.IO;
using DanceLab.Capture;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для записи сеанса (T111f8cv1): сеанс (идёт ли запись и
    /// Key/Source/Version), opts.Seq, строка состояния, RepoRoot, текст кнопки записи.</summary>
    internal interface ISessionRecorderHost
    {
        /// <summary>Сеанс сенсора; null — сенсор не запущен, запись невозможна.</summary>
        PlayerSession? session { get; }
        string Seq { get; } // opts.Seq — имя сценария записи
        void SetStatus(string text);
        string RepoRoot();
        string recordButtonText { set; } // текст кнопки записи («Запись» / «Стоп записи»)
    }

    /// <summary>Запись сеанса кнопкой «Запись» (T111f8cv1): состояние LiveRecorder и обе операции
    /// кнопки; каталог записи окно отдаёт через RepoRoot, имя сценария — через Seq.</summary>
    internal sealed class SessionRecorder
    {
        private LiveRecorder? recorder;

        /// <summary>Часы всемирного времени (D2, T112s-a8): имя каталога сессии через местный штамп.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Запись сессии по кнопке (контракт player, Integration): data/captures/&lt;время&gt;_&lt;трекер&gt;_trial_&lt;секвенция&gt;.</summary>
        internal void ToggleRecord(ISessionRecorderHost host)
        {
            if (recorder == null)
            {
                var s = host.session;
                if (s == null)
                {
                    host.SetStatus("Запись невозможна: сенсор не запущен.");
                    return;
                }

                var dir = Path.Combine(host.RepoRoot(), "data", "captures", LocalStamp.Text(Clock.UtcNow, "yyyyMMdd-HHmmss") + "_" + s.Key + "_trial_" + host.Seq);
                recorder = LiveRecorder.Start(s.Source, dir, "trial_" + host.Seq, s.Version, s.Key == "nuitrack-ai" ? "CNN_HPE" : null);
                host.recordButtonText = "Стоп записи";
                host.SetStatus("Запись: " + recorder.Path);
                return;
            }

            var frames = StopRecorder(host);
            host.SetStatus("Запись остановлена: " + frames + " кадров.");
        }

        internal int StopRecorder(ISessionRecorderHost host)
        {
            var r = recorder;
            recorder = null;
            host.recordButtonText = "Запись";
            try
            {
                return r?.Stop() ?? 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
