// Features/CameraCodes.cs — коды и азимуты камер области ракурсов (T111f8sl1): номер положения
// из кода, азимут камеры 3D-сцены, подпись кнопки по оформлению и условие «ракурс доступен».
// Вынесено из ViewsFeature.cs слово в слово (YawRad, CameraNumber, AngleButtonLabel,
// AngleAvailable); прежнее состояние окна, которое читал AngleAvailable (videoOk,
// currentVideoFile), передаётся параметрами. ViewsFeature и MainWindow.YawRad сохраняют
// прежние имена и сигнатуры через пересыльщики.
using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace PlayerTrial
{
    /// <summary>Чистые помощники ракурсов (S13, S19, S24, B5): ничего не помнят и не трогают окно;
    /// состояния им хватает параметрами.</summary>
    internal static class CameraCodes
    {
        // Азимуты: шаг и знак (поля области ракурсов, перенесены из MainWindow.cs — T111f5b; потребитель — YawRad ниже, проверки Regression и Shots зовут YawRad через пересылку)
        private const double CameraYawStepDeg = 40.0;

        /// <summary>
        /// Знак азимутов сцены: -1, подобран по данным. Реальные относительные азимуты AIST++ (setting7_1):
        /// c01 +180, c02 +135, c03 +92, c04 +42, c06 -45, c07 -89, c08 -135 — знак -1 даёт yaw = +40..+160 для
        /// c01..c04 и -40..-160 для c06..c09, совпадающие с видео (сверка формы скелета с keypoints2d; знак +1
        /// расходится по всем камерам).
        /// </summary>
        private const double CameraYawSign = -1.0;


        /// <summary>Азимут камеры для 3D-сцены (S19): c05 = 0°, шаг 40° по номеру; знак согласован с видео на снимках E4.</summary>
        internal static double YawRad(string cam)
        {
            var n = int.Parse(cam.Substring(1), CultureInfo.InvariantCulture);
            return CameraYawSign * ((n - 5) * CameraYawStepDeg) * Math.PI / 180.0;
        }


        /// <summary>Номер положения из кода «c0N»; чужой код — умолчание 1 «актёр лицом в камеру»
        /// (T108c, T109b).</summary>
        internal static int CameraNumber(string? camera)
        {
            return camera != null && camera.Length >= 2
                && int.TryParse(camera.Substring(1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)
                && n >= 1 && n <= 9 ? n : 1;
        }


        /// <summary>Подпись ракурса на кнопке кольца (specs/player/trial-labels.md, раздел 3): в игре число без ведущего нуля («5»), как «Ракурс 5» на верхней полосе; в отладке код («c05»).</summary>
        internal static string AngleButtonLabel(string cam, UiMode uiMode)
        {
            if (uiMode != UiMode.Game)
            {
                return cam;
            }

            return int.TryParse(cam.TrimStart('c'), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number)
                ? number.ToString(CultureInfo.InvariantCulture)
                : cam;
        }


        /// <summary>Условие строки «ракурс доступен» (B5): зеркалит охранные возвраты SwitchAngle
        /// по тем же данным: пустой код; запись без видео: всегда; нет текущего файла, в имени нет
        /// кода камеры, нет папки или файла другого ракурса: нет; текущий ракурс: да (выбор
        /// закрывает экраны, S55). Текущий файл видео передаёт вызывающий.</summary>
        internal static bool AngleAvailable(string cam, bool videoOk, string? currentVideoFile)
        {
            if (string.IsNullOrEmpty(cam))
            {
                return false;
            }

            if (!videoOk)
            {
                return true;
            }

            if (currentVideoFile == null)
            {
                return false;
            }

            var name = Path.GetFileName(currentVideoFile);
            var m = Regex.Match(name, "c\\d\\d");
            if (!m.Success)
            {
                return false;
            }

            if (m.Value == cam)
            {
                return true;
            }

            var dir = Path.GetDirectoryName(currentVideoFile);
            if (string.IsNullOrEmpty(dir))
            {
                return false;
            }

            return File.Exists(Path.Combine(dir, name.Remove(m.Index, m.Length).Insert(m.Index, cam)));
        }
    }
}
