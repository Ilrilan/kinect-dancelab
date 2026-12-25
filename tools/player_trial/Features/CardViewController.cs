// Features/CardViewController.cs — ракурсы карточки записи и хранилище выбора (T111f8sl1):
// доступные положения «Ракурса» карточки, подпись и ряды экранов «Ракурс»/«Ракурсы эталона»,
// выбор положения карточки и второго ракурса, меню числа ракурсов, голосовой выбор, сохранение
// в хранилище оформления. Вынесено из ViewsFeature.cs слово в слово (CardViewCameras,
// UpdateCardViewCamera, PickCardView, SetViewsCount, PickSecondView, SaveAppearance,
// VoiceViewAngle); число ракурсов и второй ракурс читаются у SecondViewController,
// переключение ракурса на паузе — через делегат SwitchAngle, который ставит ViewsFeature.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Ракурсы карточки записи (раздел 13, T108c; S145, S146, T109lc) и хранилище
    /// выбора ракурсов (S130, T109zc): экраны до игры видят положения с файлами и сохранённый
    /// выбор, выборы переживают перезапуск.</summary>
    internal sealed class CardViewController
    {
        private readonly IViewsHost host;
        private readonly IViewsPreGameView preGame;
        private readonly SecondViewController secondView;
        private readonly Func<IRecordCardActions> cardFactory;   // лениво: карточка зовёт ракурсы в ответ (правило 9, T111f5b3-2)
        private readonly Action<string> switchAngle;             // переключение ракурса на паузе — тот же путь, что кнопка кольца (T111f8sl1)

        internal CardViewController(IViewsHost host, IViewsPreGameView preGame,
            SecondViewController secondView, Func<IRecordCardActions> card, Action<string> switchAngle)
        {
            this.host = host;
            this.preGame = preGame;
            this.secondView = secondView;
            this.cardFactory = card;
            this.switchAngle = switchAngle;
        }

        // --- Поверхность окна и соседей: то, что перенесённый код зовёт. Имена шимов — как
        // поля окна, чтобы перенесённые тела остались слово в слово (шаблон выноса фичи, п. 3). ---
        private void SetStatus(string text) => cardFactory().SetStatus(text);
        private void SetViewCount(int count) => secondView.SetViewCount(count);
        private void ApplySecondViewSource() => secondView.ApplySecondViewSource();
        private int viewCount => secondView.ViewCount;
        private string secondViewCamera { get => secondView.SecondViewCamera; set => secondView.SecondViewCamera = value; }
        private string cardSeq => host.CardSeq;
        private string appearancePath => host.AppearancePath;
        private List<RecordEntry> catalog => host.Catalog;
        private UiMode uiMode => host.UiMode;
        private string? viewCamera { get => host.ViewCamera; set => host.ViewCamera = value; }
        private static int CameraNumber(string? camera) => CameraCodes.CameraNumber(camera);

        // --- Перенесённые члены области (ViewsFeature.cs → сюда, слово в слово, T111f8sl1) ---

        /// <summary>
        /// Доступные положения ракурса исполнения cardSeq для карточки записи (specs/player/trial-catalog.md,
        /// раздел 13, T108c): с видео — камеры с файлами, правило живёт в RecordEntry.VideoCameras
        /// (имя data/aist/video/10M/&lt;Seq с заменой cAll→c0N&gt;.mp4); записи нет или видео нет —
        /// все девять.
        /// </summary>
        internal List<int> CardViewCameras()
        {
            var entry = catalog.FirstOrDefault(e => e.Seq == cardSeq);
            var withVideo = entry?.VideoCameras();
            if (withVideo == null || withVideo.Count == 0)
            {
                var cameras = new List<int>();
                for (var i = 1; i <= 9; i++)
                {
                    cameras.Add(i);
                }

                return cameras;
            }

            return new List<int>(withVideo);
        }


        /// <summary>Подпись и положения «Ракурса» карточки (раздел 13, T108c; S145, S146, T109lc):
        /// выбранный игроком ракурс вне доступных положений — показывается и запоминается
        /// умолчание c01 «актёр лицом в камеру» (T109b); зовётся при открытии карточки, смене
        /// исполнения, выборе на экране «Ракурс», голосе и смене оформления.</summary>
        internal void UpdateCardViewCamera()
        {
            var available = CardViewCameras();
            var number = CameraNumber(viewCamera);
            if (!available.Contains(number))
            {
                number = 1;
                viewCamera = "c01";
            }

            preGame.SetCameraPositions(available); // экран «Ракурс» показывает положения с файлом (S146)
            preGame.SetViewCamera("c" + number.ToString("00", CultureInfo.InvariantCulture), available.Count, uiMode == UiMode.Game);
            preGame.SetViewsState(viewCount, secondViewCamera); // состояние ракурсов из хранилища (S130, T109zc)
        }


        /// <summary>Выбор положения на экране «Ракурс» (S146, T109lc): запоминает ракурс попытки;
        /// ничего не грузит — выбор сработает при «Старте» через загрузку записи. Экран закрывает
        /// сама панель.</summary>
        internal void PickCardView(int number)
        {
            viewCamera = "c" + number.ToString("00", CultureInfo.InvariantCulture);
            UpdateCardViewCamera();
        }


        /// <summary>Кнопки «Один ракурс»/«Два ракурса» экрана «Ракурсы эталона» и голос
        /// «два ракурса»/«один ракурс» (S130, S134, T109zc, T109zc2): число ракурсов ведёт панель
        /// и носитель второго вида (SetViewCount), выбор сохраняется в хранилище сразу и переживает
        /// перезапуск; карточке записи и экранам «Ракурс»/«Ракурсы эталона» состояние отдаёт
        /// SetViewsState внутри UpdateCardViewCamera.</summary>
        internal void SetViewsCount(int count)
        {
            SetViewCount(count);
            SaveAppearance();
            UpdateCardViewCamera();
        }


        /// <summary>Положение в ряду второго ракурса (S132, S134, T109zc): второй ракурс запоминается,
        /// сохраняется сразу и источник второго вида подменяется тем же методом, что при загрузке
        /// записи; экран «Ракурс» остаётся открытым.</summary>
        internal void PickSecondView(int number)
        {
            if (number < 1 || number > 9)
            {
                return;
            }

            secondViewCamera = "c" + number.ToString("00", CultureInfo.InvariantCulture);
            SaveAppearance();
            ApplySecondViewSource(); // файл второй камеры или призрак текущей записи
            UpdateCardViewCamera();
        }


        /// <summary>Сохранение настройки ракурсов (S130, T109zc): сразу в хранилище, переживает
        /// перезапуск. Неудача записи не мешает работе — сообщается в строке состояния отладки.</summary>
        private void SaveAppearance()
        {
            try
            {
                AppearanceStore.Save(appearancePath, new AppearanceSettings(viewCount, secondViewCamera));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                SetStatus(uiMode == UiMode.Game
                    ? "Настройку ракурсов сохранить не удалось."
                    : "Настройку ракурсов сохранить не удалось: " + appearancePath + " (" + e.Message + ")");
            }
        }


        /// <summary>Ракурс голосом (S93, specs/player/trial-voice-menu.md, T108c): на карточке записи
        /// запоминает выбор и обновляет подпись (положение недоступно — без действия), на паузе
        /// переключает сразу тем же путём, что кнопка кольца (меню при этом закрывается).</summary>
        internal void VoiceViewAngle(int number, bool onPause)
        {
            if (number < 1 || number > 9)
            {
                return;
            }

            var cam = "c" + number.ToString("00", CultureInfo.InvariantCulture);
            if (onPause)
            {
                switchAngle(cam); // недоступное положение SwitchAngle молча пропускает
                return;
            }

            var available = CardViewCameras();
            if (!available.Contains(number))
            {
                return;
            }

            viewCamera = cam;
            preGame.SetViewCamera(cam, available.Count, uiMode == UiMode.Game);
        }
    }
}
