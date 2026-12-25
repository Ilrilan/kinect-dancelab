// IRecordCardActions.cs — узкая поверхность фичи «карточка записи» для чужих фич
// (T111f8sl23, правило размеров файлов): интерфейс переехал из RecordCardFeature.cs слово
// в слово, сигнатуры не меняются, поведение не меняется.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;

namespace DanceLab.Player
{

    /// <summary>Узкая поверхность фичи карточки записи для чужих фич (правило 9 шаблона выноса,
    /// T111f5b3-2): строка состояния, «К трекам» и запись для заголовка трека. Реализует
    /// RecordCardFeature явно; зовут попытка, носители, профили, ракурсы, настройка и история.</summary>
    internal interface IRecordCardActions
    {
        /// <summary>Строка состояния под окном (S25).</summary>
        void SetStatus(string text);

        /// <summary>«К трекам»: уход с попытки в библиотеку (S66, S140).</summary>
        void BackToLibrary();

        /// <summary>Запись для заголовка трека (T98c).</summary>
        RecordEntry? TitleEntry(string seq);
    }
}
