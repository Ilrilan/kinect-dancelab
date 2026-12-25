// Features/AngleRing.cs — кольцо кнопок ракурсов (T111f8sl1): построение ряда кнопок c01..c09
// по файлу видео или без него, позиции из CameraRing.Layout, подсветка выбранной кнопки.
// Вынесено из ViewsFeature.cs слово в слово (PopulateAngles, AddRingButton, StyleRingButton);
// текущий ракурс живёт здесь, окно читает и пишет его через ViewsFeature.CurrentCamera,
// переключение ракурса остаётся во ViewsFeature и правит подсветку через StyleRingButton.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DanceLab.View;

namespace PlayerTrial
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
        private List<Button> ringButtons => host.RingButtons;
        private Canvas angleRing => host.AngleRing;
        private GhostCanvas ghost => host.Ghost;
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
        /// specs/player/trial-catalog.md, раздел 13) — все девять положений, наличие файлов не проверяется.</summary>
        internal void PopulateAngles(string? videoPath)
        {
            foreach (var b in ringButtons)
            {
                angleRing.Children.Remove(b);
            }

            ringButtons.Clear();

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

                ghost.CameraYawRad = YawRad(currentCamera);
                return;
            }

            var name = Path.GetFileName(videoPath);
            var dir = Path.GetDirectoryName(videoPath);
            var m = Regex.Match(name, "c\\d\\d");
            if (!m.Success || string.IsNullOrEmpty(dir))
            {
                return;
            }

            currentCamera = m.Value;
            game.SetCamera(currentCamera, uiMode == UiMode.Game);
            for (var i = 1; i <= 9; i++)
            {
                var cam = "c" + i.ToString("00", CultureInfo.InvariantCulture);
                var candidate = name.Remove(m.Index, m.Length).Insert(m.Index, cam);
                if (!File.Exists(Path.Combine(dir, candidate)))
                {
                    continue; // недоступная камера не рисуется вовсе
                }

                AddRingButton(cam);
            }

            ghost.CameraYawRad = YawRad(currentCamera);
            viewCamera = currentCamera; // выбор игрока следует за камерой открытого файла (раздел 13, T108b)
        }


        /// <summary>Кнопка ракурса на кольце: позиция = ракурс (S24), раскладка из CameraRing.Layout —
        /// вид сверху (T108e), c05 внизу (спина), кнопки не перекрываются, между соседними зазор.</summary>
        private void AddRingButton(string cam)
        {
            var (left, top) = CameraRing.Layout(int.Parse(cam.Substring(1), CultureInfo.InvariantCulture));
            var button = new Button
            {
                Content = AngleButtonLabel(cam),
                Width = CameraRing.ButtonW,
                Height = CameraRing.ButtonH,
                FontSize = 11,
                Padding = new Thickness(0),
                Tag = cam,
            };
            StyleRingButton(button, cam == currentCamera);
            Canvas.SetLeft(button, left);
            Canvas.SetTop(button, top);
            button.Click += (s, e) => anglePicked(cam);
            angleRing.Children.Add(button);
            ringButtons.Add(button);
        }

        /// <summary>Цвета кнопки камеры (S24): выбранная — RingActive с тёмной подписью, остальная — RingIdle со светлой.</summary>
        internal void StyleRingButton(Button button, bool selected)
        {
            button.Background = selected ? RingActive : RingIdle;
            button.Foreground = selected ? RingActiveText : Text;
        }
    }
}
