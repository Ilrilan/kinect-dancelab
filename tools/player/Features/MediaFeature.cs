// MediaFeature — фича «носители» (видео, музыка, скорость) и показ (specs/player/architecture.md,
// раздел «Фичи», T111f5b): методы области переехали из MainWindow.Media.cs слово в слово
// (принципы 1, 2, 4, 5, 7, 11). Дробление по правилу размеров владельца (T111f8sd8): изолированные
// сущности вынесены в свои типы — показ записи PreviewFlow, подготовленный звук скорости
// SpeedSoundController, поиск файлов MediaFiles; поверхности IMediaView/IMediaHost/IMediaActions —
// в одноимённые файлы. Имена и сигнатуры членов фичи прежние (их читают окно, чужие фичи и тесты):
// тела живут в сущностях, члены ведут к ним одной строкой. Здесь остаются раскладка по наличию
// видео, сторож музыки и позиция/длительность носителя для лога. Поведение не меняется.
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Фича «носители»: поиск и открытие видео и музыки, сторож музыки, показ записи,
    /// подготовленный звук ступеней скорости, раскладка по наличию видео. Поведение не менялось:
    /// методы перенесены слово в слово, состояние — через IMediaHost; тела вынесенных сущностей —
    /// в PreviewFlow, SpeedSoundController и MediaFiles (T111f8sd8).</summary>
    internal sealed class MediaFeature : IMediaActions
    {
        private readonly IMediaHost host;
        private readonly Func<IRecordCardActions> cardFactory; // лениво: карточка зовёт носители в ответ (правило 9, T111f5b3-2)
        private readonly ICarrierView media;   // вид носителя окна (T112s-c6d), передан в конструктор
        private readonly ISecondSceneView secondScene; // вид второго вида: операции раскладки вместо элементов окна (T112s-c6e)

        // Сущности файла (T111f8sd8): показ записи, подготовленный звук скорости, поиск файлов.
        private readonly PreviewFlow preview;
        private readonly SpeedSoundController speed;
        private readonly MediaFiles files; // хранилище поиска файлов строит окно, фича получает параметром (T112s-c6c)

        /// <summary>Поверхность карточки записи: resolving в момент вызова, не в конструкторе,
        /// чтобы ленивые свойства окна не зацикливались (правило 9, T111f5b3-2).</summary>
        private IRecordCardActions Card => cardFactory();

        internal MediaFeature(IMediaHost host, IMediaView game, ICarrierView media, ISecondSceneView secondScene,
            TextBlock soundValue, Func<IAttemptActions> attempt, Func<IRecordCardActions> card,
            Func<IHistoryActions> history, Func<ILoginActions> login, MediaFiles files, IClock? clock = null)
        {
            this.host = host;
            this.cardFactory = card;
            this.media = media;
            this.secondScene = secondScene;
            var opsClock = clock ?? SystemClock.Instance; // часы окна (T112s-a9)
            preview = new PreviewFlow(host, game, media, attempt, login, history);
            preview.Clock = opsClock; // показ записи живёт на часах окна (T112s-a9)
            speed = new SpeedSoundController(host, media, soundValue, attempt);
            speed.Clock = opsClock; // звук скорости живёт на часах окна (T112s-a9)
            this.files = files;
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3-2): методы
        // остаются internal, члены поверхности ведут к ним. ---
        string IMediaActions.Pos() => Pos();

        void IMediaActions.EndPreview(bool done, double sec) => EndPreview(done, sec);

        void IMediaActions.ApplyVideoLayout() => ApplyVideoLayout();

        Task IMediaActions.EnsureMusicOpenedAsync(int generation, string musicPath) => EnsureMusicOpenedAsync(generation, musicPath);

        void IMediaActions.ApplySpeedSound() => ApplySpeedSound();

        string? IMediaActions.FindVideo(string? fileName) => FindVideo(fileName);

        string? IMediaActions.FindMusic(string seq) => FindMusic(seq);

        string? IMediaActions.MusicFromCatalog(string seq) => MusicFromCatalog(seq);

        void IMediaActions.ResetForNewRecord() => ResetForNewRecord();

        /// <summary>Сброс носителей прежней записи при загрузке новой (T112s-c3, правило 10
        /// эталона): эффекты перенесены из RecordCardLoader.ResetPreviousRecord слово в слово,
        /// состав и порядок не менялись; место операции в общем сбросе записи держит загрузчик.
        /// Файл и коррекции второго вида — область ракурсов, сюда не входят (T112s-c3).</summary>
        internal void ResetForNewRecord()
        {
            RemoveSpeedSound(); // запись сменилась: второй элемент останавливается и закрывается (T106b)
            host.Media2Ok = false; // носитель второго вида: источник выбирает ApplySecondViewSource при загрузке новой записи (T109zb)
            host.Media2.Stop();
            host.Media2.Close();
            host.Media2.Open(null); // снятие источника операцией вида (T112s-c6d)
            host.MediaOk = false;
            host.VideoOk = false;
            host.PendingRestore = null; // новая запись: слот прежней не восстановит позицию на новой (T112y-b2-b)
            host.PendingResume = false;
            host.MusicEnded = false; // новая запись: часы трека от носителя, а не от конца прежней музыки (S4, T98c)
            host.CurrentMusicFile = null;
            host.MediaGeneration++;
        }

        /// <summary>
        /// Раскладка игровой сцены по наличию видео (T96, specs/player/catalog.md, раздел 8):
        /// есть видео — видео в колонке 0, призрак в колонке 1, обе панели видимы; нет видео — призрак
        /// занимает обе колонки views (колонка 0, протяжение 2), панель видео скрыта. Кнопка ракурса
        /// и подпись «Ракурс» видны у любой записи (T108b, раздел 13).
        /// </summary>
        internal void ApplyVideoLayout()
        {
            if (host.VideoOk)
            {
                Grid.SetColumn(host.VideoPanel, 0);
                Grid.SetColumnSpan(host.VideoPanel, 1);
                secondScene.SetGhostPanelColumn(1, 1); // панель сцены операцией вида (T112s-c6e)
                host.VideoPanel.Visibility = Visibility.Visible;
                secondScene.ShowGhostPanel(true);
            }
            else
            {
                Grid.SetColumn(host.VideoPanel, 0);
                Grid.SetColumnSpan(host.VideoPanel, 1);
                secondScene.SetGhostPanelColumn(0, 2); // призрак занимает обе колонки views операцией вида (T112s-c6e)
                host.VideoPanel.Visibility = Visibility.Collapsed;
                secondScene.ShowGhostPanel(true);
            }

            // панель второго вида (S136): видна только при двух ракурсах, у любой записи —
            // с видео (окно носителя) и без (второй призрак); в парной игре лежит в средней
            // колонке вместе с панелью сцены (UpdateDuoLayout); видима операцией вида (T112s-c6e)
            secondScene.ShowSecondViewPanel(host.ViewCount == ViewModes.Max);
        }

        /// <summary>
        /// Сторож открытия музыки (specs/player/sound.md, T91): MediaElement на файлах без видео
        /// изредка зависает на открытии — метаданные читаются (HasAudio, NaturalDuration), события
        /// MediaOpened и MediaFailed не приходят, позиция не идёт (замер минимальным пробником
        /// 2026-12-16: около половины запусков); повторное открытие надёжно исправляет. До 5 попыток
        /// с шагом 3 с; сдаётся, если запись сменилась или носитель открылся. Видео не касается.
        /// </summary>
        internal async Task EnsureMusicOpenedAsync(int generation, string musicPath)
        {
            for (var attempt = 2; attempt <= 5 && generation == host.MediaGeneration; attempt++)
            {
                await Task.Delay(TimeSpan.FromSeconds(3));
                if (host.MediaOk || generation != host.MediaGeneration)
                {
                    return;
                }

                media.Close();
                media.Open(new Uri(musicPath)); // открытие операцией вида (T112s-c6d)
                media.Play();
                Card.SetStatus(host.UiMode == UiMode.Game
                    ? "Музыка не открылась, открываю заново."
                    : "Музыка не открылась за 3 с (была попытка " + (attempt - 1) + "), открываю заново: " + musicPath);
            }

            // после пятого повторного открытия даём ещё 3 с; носитель не открылся и запись не сменилась —
            // сообщаем, попытка пойдёт без музыки
            await Task.Delay(TimeSpan.FromSeconds(3));
            if (host.MediaOk || generation != host.MediaGeneration)
            {
                return;
            }

            Card.SetStatus(host.UiMode == UiMode.Game
                ? "Музыка не открылась. Попытка пойдёт без звука."
                : "Музыка не открылась за 15 с, пять попыток: " + musicPath);
        }

        // --- Показ записи (S106): тело сущности в PreviewFlow (T111f8sd8); имена прежние —
        // их зовут окно, ход танца и тесты. ---
        internal void StartPreview() => preview.StartPreview();

        internal void StopPreviewByButton() => preview.StopPreviewByButton();

        internal void EndPreview(bool done, double sec) => preview.EndPreview(done, sec);

        internal void WritePreviewRows(double sec, bool done) => preview.WritePreviewRows(sec, done);

        internal void WritePreviewRow(string? profileId, double sec, bool done) => preview.WritePreviewRow(profileId, sec, done);

        // --- Подготовленный звук скорости (T106b): тело сущности в SpeedSoundController. ---
        internal void ApplySpeedSound() => speed.ApplySpeedSound();

        internal void RemoveSpeedSound() => speed.RemoveSpeedSound();

        internal void TrackSpeedSound() => speed.TrackSpeedSound();

        internal double? SpeedSoundStep() => speed.SpeedSoundStep();

        internal static string SpeedStepDir(double step) => SpeedSoundController.SpeedStepDir(step);

        internal string? SpeedSoundName() => speed.SpeedSoundName();

        internal void UpdateSoundStatusLine() => speed.UpdateSoundStatusLine();

        // --- Поиск файлов записи: тело сущности в MediaFiles. ---
        internal string? FindVideo(string? fileName) => files.FindVideo(fileName);

        internal string? FindMusic(string seq) => files.FindMusic(seq);

        internal string? MusicFromCatalog(string seq) => files.MusicFromCatalog(seq);

        /// <summary>Позиция видео в секундах для лога.</summary>
        internal string Pos() => media.Position.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture);

        /// <summary>Длительность трека (NaturalDuration) для лога; без TimeSpan — «нет».</summary>
        internal string Dur() => media.HasDuration // прежнее: media.NaturalDuration.HasTimeSpan (ревью T112s-c6d)
            ? media.Duration.TotalSeconds.ToString("0.00", CultureInfo.InvariantCulture) // прежнее: media.NaturalDuration.TimeSpan.TotalSeconds
            : "нет";
    }
}
