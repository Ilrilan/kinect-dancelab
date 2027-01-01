// SpeedSoundController — сущность «подготовленный звук ступеней скорости» (T106b), вынесенная
// из MediaFeature.cs при дроблении по правилу размеров владельца (T111f8sd8): применение и
// снятие подготовленного звука одним методом, сторож открытия второго элемента, тик следования
// за временем трека, игровая ступень и каталог скорости, имя файла вариантов, подпись звука
// в отладочной полосе. Код перенесён слово в слово; состояние носителей хранит окно через
// IMediaHost (держатель CarrierState), ход танца — лениво через фабрику.
using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Сущность подготовленного звука скорости (T106b, T111f8sd8): второй элемент
    /// SpeedMedia открывает файл вариантов ступени, носитель беззвучен; сторож открытия и
    /// тик следования за временем трека.</summary>
    internal sealed class SpeedSoundController
    {
        private const double SpeedSoundOpenTimeoutSec = 3.0; // как шаг сторожа музыки
        private const int SpeedSoundOpenRetries = 5;         // как лимит сторожа музыки

        private readonly IMediaHost host;
        private readonly Func<IAttemptActions> attemptFactory; // лениво: ход танца зовёт носители в ответ (правило 9, T111f3-lite)
        private readonly ICarrierView media;   // вид носителя окна (T112s-c6d), передан в конструктор
        private readonly TextBlock soundValue; // подпись звука: поле окна (инициализатор зовёт Text окна)

        /// <summary>Часы сторожа открытия (T112s-a6): единый источник времени; тесты подставляют свои.</summary>
        internal IClock Clock { get; set; } = SystemClock.Instance;

        /// <summary>Фича хода танца: resolving в момент вызова, не в конструкторе (как Func&lt;IProfilesActions&gt;).</summary>
        private IAttemptActions Attempt => attemptFactory();

        internal SpeedSoundController(IMediaHost host, ICarrierView media, TextBlock soundValue,
            Func<IAttemptActions> attempt)
        {
            this.host = host;
            this.attemptFactory = attempt;
            this.media = media;
            this.soundValue = soundValue;
        }

        /// <summary>Применить или снять подготовленный звук — один метод на признак и все переходы,
        /// чтобы состояния не разошлись (T106b). Подготовленный звук активен, когда скорость равна
        /// игровой ступени не 1 (в пределах 0,001 против GameChrome.SpeedSteps) и файл вариантов
        /// существует: носитель беззвучен (IsMuted), host.SpeedMedia открывает файл вариантов со
        /// скоростью 1. Ступень 1 или скорость вне ступеней, файла нет, запись сменилась, второй
        /// элемент не открылся (MediaFailed или таймаут) — второй останавливается и закрывается,
        /// носитель снова звучит (S10, S12). Повторный вызов с той же целью (та же запись и та же
        /// ступень) ничего не переоткрывает, поэтому безопасен на каждом тике.</summary>
        internal void ApplySpeedSound()
        {
            var step = SpeedSoundStep();
            string? file = null;
            if (step.HasValue)
            {
                var name = SpeedSoundName();
                if (name != null)
                {
                    var candidate = Path.Combine(host.RepoRoot(), "data", "derived", "music-speed",
                        SpeedStepDir(step.Value), name + ".wav");
                    if (File.Exists(candidate))
                    {
                        file = candidate;
                    }
                }
            }

            var applied = host.SpeedSoundFile != null && file != null
                && host.SpeedSoundFile == file
                && Math.Abs(host.SpeedSoundStep - step!.Value) <= 0.001;
            var failedTarget = file != null && host.SpeedSoundFailedFile == file
                && Math.Abs(host.SpeedSoundFailedStep - step!.Value) <= 0.001;
            if (file == null || failedTarget)
            {
                RemoveSpeedSound(); // не ступень, нет файла, запись сменилась, не открылся (S10, S12)
                return;
            }

            if (!applied)
            {
                // новая цель (запись, ступень или файл вариантов): открыть заново со скоростью 1
                // (скорость не трогаем: у нового элемента она и так 1, а установка до открытия
                // уводит загрузку в MediaFailed — найдено прогоном T106b 18.12.2026)
                host.SpeedSoundRetries = 0;
                host.SpeedSoundOpened = false;
                host.SpeedSoundAppliedUtc = Clock.UtcNow;
                host.SpeedSoundFailMessage = null;
                host.SpeedSoundFile = file;
                host.SpeedSoundStep = step!.Value;
                // Close сейчас, Source — на следующем тике: смена носителя без паузы не открывает
                // файл (квирк MediaElement, находка T106b 18.12.2026); тик доведёт открытие
                host.SpeedMedia.Close();
                host.SpeedSoundPendingSource = file;
            }
            else if (!host.SpeedSoundOpened
                && (Clock.UtcNow - host.SpeedSoundAppliedUtc).TotalSeconds > SpeedSoundOpenTimeoutSec)
            {
                if (host.SpeedSoundRetries < SpeedSoundOpenRetries)
                {
                    // события открытия нет — переоткрываем, как сторож музыки (T91): Close,
                    // Source следующим тиком; после лимита цель помечается неудачей
                    host.SpeedSoundRetries++;
                    host.SpeedSoundAppliedUtc = Clock.UtcNow;
                    host.SpeedSoundFailMessage = "нет события открытия за 3 с, переоткрываю " + host.SpeedSoundRetries.ToString(CultureInfo.InvariantCulture);
                    host.SpeedMedia.Close();
                    host.SpeedSoundPendingSource = file;
                }
                else
                {
                    // открытие не случилось за таймаут и лимит: носитель звучит (S10),
                    // та же цель больше не переоткрывается, чтобы не зациклить тик
                    host.SpeedSoundFailedFile = file;
                    host.SpeedSoundFailedStep = step!.Value;
                    host.SpeedSoundFailMessage = "нет события открытия за 3 с ×" + SpeedSoundOpenRetries.ToString(CultureInfo.InvariantCulture);
                    RemoveSpeedSound();
                    return;
                }
            }

            media.IsMuted = true; // носитель беззвучен, звучит подготовленный файл (S9)
            UpdateSoundStatusLine();
        }

        /// <summary>Снять подготовленный звук (T106b, S10, S12): второй элемент останавливается
        /// и закрывается, носитель снова звучит. Идемпотентен: без активного подготовленного
        /// звука ничего не трогает.</summary>
        internal void RemoveSpeedSound()
        {
            if (host.SpeedSoundFile == null && host.SpeedMedia.Source == null && !media.IsMuted)
            {
                UpdateSoundStatusLine();
                return;
            }

            host.SpeedSoundFile = null;
            host.SpeedSoundStep = 1.0;
            host.SpeedSoundOpened = false;
            host.SpeedSoundRetries = 0;
            host.SpeedSoundPendingSource = null;
            host.SpeedMedia.Stop();
            host.SpeedMedia.Close();
            host.SpeedMedia.Open(null); // снятие источника операцией вида (T112s-c6d)
            media.IsMuted = false; // носитель снова звучит
            UpdateSoundStatusLine();
        }

        /// <summary>Тик ведения подготовленного звука (T106b, S9): сначала ApplySpeedSound —
        /// признак и переходы одним методом (запись сменилась, ступень сменилась, файл исчез);
        /// дальше второй элемент следует за временем трека. Его позиция равна времени трека,
        /// делённому на ступень: файл вариантов ступени s растянут 1/s (длится srcDur/s), его
        /// позиция v содержит исходник в точке v·s, поэтому слышимый момент совпадает с треком
        /// при v = t/s; расхождение больше 0,1 секунды — позиция устанавливается. Носитель
        /// играет, а второй стоит — второй запускается; носитель стоит (пауза, конец, ветка
        /// хвоста часов после MediaEnded музыки, носитель не открылся) — второй на паузе.
        /// Программные установки позиции носителя (тур, состояния снимков) подхватываются тем
        /// же исправлением на тике.</summary>
        internal void TrackSpeedSound()
        {
            // отложенное открытие (квирк смены носителя) — до ApplySpeedSound: Source ставится
            // тиком, следующим за закрытием, чтобы конвейер успел освободиться
            if (host.SpeedSoundPendingSource != null)
            {
                var pending = host.SpeedSoundPendingSource;
                host.SpeedSoundPendingSource = null;
                host.SpeedMedia.Open(new Uri(pending)); // открытие операцией вида (T112s-c6d)
                host.SpeedMedia.Play();
                host.RestartDiag("тик-пуск-второго", "файл=" + Path.GetFileName(pending));
            }

            ApplySpeedSound();
            if (host.SpeedSoundFile == null || !host.SpeedSoundOpened)
            {
                return; // не активен или ещё открывается
            }

            if (!host.MediaOk || Attempt.CarrierHalted || host.MusicEnded)
            {
                host.RestartDiag("тик-пауза-второго", string.Empty);
                host.SpeedMedia.Pause(); // носитель стоит — второй стоит (у хвоста часов файл уже закончился)
                return;
            }

            var expected = host.ClockSeconds() / host.SpeedSoundStep;
            if (Math.Abs(host.SpeedMedia.Position.TotalSeconds - expected) > 0.1)
            {
                var wasPos = host.SpeedMedia.Position.TotalSeconds;
                host.RestartDiag("тик-поправка", "clock=" + host.ClockSeconds().ToString("0.000", CultureInfo.InvariantCulture)
                    + " ожидаемая=" + expected.ToString("0.000", CultureInfo.InvariantCulture)
                    + " была=" + wasPos.ToString("0.000", CultureInfo.InvariantCulture)
                    + " станет=" + Math.Max(0.0, expected).ToString("0.000", CultureInfo.InvariantCulture));
                host.SpeedMedia.Position = TimeSpan.FromSeconds(Math.Max(0.0, expected));
            }

            // носитель играет: второй играет тоже; у конца своего файла стоит (дальше тишина, S4)
            if (!host.SpeedMedia.HasDuration || !MediaQuirks.IsAtEnd(host.SpeedMedia.Position, host.SpeedMedia.Duration)) // прежнее: !IsAtEnd(..., NaturalDuration) = !HasTimeSpan || ... (ревью T112s-c6d)
            {
                host.SpeedMedia.Play();
            }
        }

        /// <summary>Игровая ступень текущей скорости (T106b): совпадение с GameChrome.SpeedSteps
        /// в пределах 0,001; ступень 1 и скорости отладочного ползунка вне ступеней — null
        /// (подготовленный звук не активен, звук носителя с изменением тона, S10).</summary>
        internal double? SpeedSoundStep()
        {
            foreach (var (_, step) in GameChrome.SpeedSteps)
            {
                if (Math.Abs(host.SpeedFactor - step) <= 0.001)
                {
                    return Math.Abs(step - 1.0) <= 0.001 ? null : step;
                }
            }

            return null;
        }

        /// <summary>Каталог ступени (T106b): имена каталогов с точкой (0.5), инвариантно к
        /// культуре и без хвостового нуля: 0.5 -> «0.5», 1.5 -> «1.5», 2 -> «2».</summary>
        internal static string SpeedStepDir(double step) => step.ToString("0.##", CultureInfo.InvariantCulture);

        /// <summary>Имя файла вариантов записи (T106b, контракт 1): запись с музыкой файлом —
        /// имя файла музыки без каталога и расширения; запись с видео — имя пьесы mXXN из имени
        /// записи тем же регулярным выражением, что в FindMusic. Имени нет — null.</summary>
        internal string? SpeedSoundName()
        {
            if (host.CurrentMusicFile != null)
            {
                return Path.GetFileNameWithoutExtension(host.CurrentMusicFile);
            }

            var m = Regex.Match(host.Opts.Seq, "(?:^|_)(m[A-Z]{2}\\d)(?:_|$)");
            return m.Success ? m.Groups[1].Value : null;
        }

        /// <summary>Подпись звука в отладочной полосе (T106b, S10): «Звук: подготовленный файл,
        /// 0,5×» при активном подготовленном звуке, «Звук носителя, тон изменён» на скорости
        /// не 1 без файла, на ступени 1 подписи нет.</summary>
        internal void UpdateSoundStatusLine()
        {
            string text;
            if (host.SpeedSoundFile != null)
            {
                text = "Звук: подготовленный файл, " + SpeedStepDir(host.SpeedSoundStep).Replace('.', ',') + "×";
            }
            else if (Math.Abs(host.SpeedFactor - 1.0) > 0.001)
            {
                text = "Звук носителя, тон изменён";
            }
            else
            {
                text = string.Empty; // ступень 1: подписи нет
            }

            if (soundValue.Text != text)
            {
                soundValue.Text = text;
            }
        }
    }
}
