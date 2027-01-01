// Features/AngleRing.cs — кольцо кнопок ракурсов (T111f8sl1): построение ряда кнопок c01..c09
// по файлу видео или без него, позиции из CameraRing.Layout, подсветка выбранной кнопки.
// Вынесено из ViewsFeature.cs слово в слово (PopulateAngles, AddRingButton, StyleRingButton);
// текущий ракурс живёт здесь, окно читает и пишет его через ViewsFeature.CurrentCamera,
// переключение ракурса остаётся во ViewsFeature и правит подсветку через StyleRingButton.
// T112s-c8 (правило 9 шаблона): холст кольца и призрак фиче не передаются — фича зовёт
// операции вида ClearAngleRing, AddAngleRingButton и SetGhostCameraYaw; T112s-c8a: операции
// в части IAngleRingView поверхности IViewsView, кнопку строит вид по данным; ракурс камеры
// призрака — одно знание с одной операцией для обоих потребителей (PopulateAngles здесь
// и SwitchAngle во ViewsFeature).
using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>Кольцо кнопок камер вокруг «танцора» (S13, S24): только построение ряда
    /// и подсветка кнопок.</summary>
    internal sealed class AngleRing
    {
        private readonly IViewsHost host;
        private readonly IViewsView game;
        private readonly Action<string> anglePicked; // клик по кнопке — переключение ракурса во ViewsFeature (T111f8sl1)

        internal AngleRing(IViewsHost host, IViewsView game, Action<string> anglePicked)
        {
            this.host = host;
            this.game = game;
            this.anglePicked = anglePicked;
        }

        /// <summary>Текущий ракурс (S13): код камеры открытой записи. Пишут окно при старте
        /// (LoadRecord, --camera) и SwitchAngle во ViewsFeature.</summary>
        internal string? CurrentCamera { get; set; }

        // --- Поверхность окна: то, что перенесённый код зовёт. Имена шимов — как поля окна,
        // чтобы перенесённые тела остались слово в слово (шаблон выноса фичи, п. 3). ---
        private string? currentCamera { get => CurrentCamera; set => CurrentCamera = value; }
        private UiMode uiMode => host.UiMode;
        private string? viewCamera { get => host.ViewCamera; set => host.ViewCamera = value; }
        private Brush Text => host.Text;
        private Brush RingIdle => host.RingIdle;
        private Brush RingActive => host.RingActive;
        private Brush RingActiveText => host.RingActiveText;
        private static double YawRad(string cam) => CameraCodes.YawRad(cam);
        private string AngleButtonLabel(string cam) => CameraCodes.AngleButtonLabel(cam, uiMode);

        // --- Перенесённые члены области (ViewsFeature.cs → сюда, слово в слово, T111f8sl1) ---

        /// <summary>Ракурсы (S13): кольцо кнопок c01..c09 вокруг «танцора», подпись кнопки — по оформлению.
        /// С видео — только камеры с существующим файлом; без видео (videoPath == null, T108b,
        /// specs/player/catalog.md, раздел 13) — все девять положений, наличие файлов не проверяется.</summary>
        internal void PopulateAngles(string? videoPath)
        {
            game.ClearAngleRing();

            if (videoPath == null)
            {
                // запись без видео: currentCamera задал вызывающий (LoadRecord: выбор игрока, --camera
                // или умолчание «актёр лицом в камеру» c01, T109b)
                currentCamera ??= "c01";
                game.SetCamera(currentCamera, uiMode == UiMode.Game);
                for (var i = 1; i <= 9; i++)
                {
                    AddRingButton("c" + i.ToString("00", CultureInfo.InvariantCulture));
                }

                game.SetGhostCameraYaw(YawRad(currentCamera));
                return;
            }

            var name = Path.GetFileName(videoPath);
            var dir = Path.GetDirectoryName(videoPath);
            var code = CarrierFiles.CameraCode(name);
            if (code == null || string.IsNullOrEmpty(dir))
            {
                return;
            }

            currentCamera = code;
            game.SetCamera(currentCamera, uiMode == UiMode.Game);
            for (var i = 1; i <= 9; i++)
            {
                var cam = "c" + i.ToString("00", CultureInfo.InvariantCulture);
                if (!CarrierFiles.ViewFileExists(videoPath, CarrierFiles.WithCameraCode(name, cam)))
                {
                    continue; // недоступная камера не рисуется вовсе
                }

                AddRingButton(cam);
            }

            game.SetGhostCameraYaw(YawRad(currentCamera));
            viewCamera = currentCamera; // выбор игрока следует за камерой открытого файла (раздел 13, T108b)
        }


        /// <summary>Кнопка ракурса на кольце: позиция = ракурс (S24), раскладка из CameraRing.Layout —
        /// вид сверху (T108e), c05 внизу (спина), кнопки не перекрываются, между соседними зазор.
        /// Кнопку строит вид из данных операции AddAngleRingButton (T112s-c8a).</summary>
        private void AddRingButton(string cam)
        {
            var (left, top) = CameraRing.Layout(int.Parse(cam.Substring(1), CultureInfo.InvariantCulture));
            game.AddAngleRingButton(cam, AngleButtonLabel(cam), left, top, cam == currentCamera, anglePicked);
        }

        /// <summary>Цвета кнопки камеры (S24): выбранная — RingActive с тёмной подписью, остальная — RingIdle со светлой.</summary>
        internal void StyleRingButton(Button button, bool selected)
        {
            button.Background = selected ? RingActive : RingIdle;
            button.Foreground = selected ? RingActiveText : Text;
        }
    }
}
