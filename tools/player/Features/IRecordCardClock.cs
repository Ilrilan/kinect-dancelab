// IRecordCardClock.cs — часы окна для фичи «карточка записи» (T111f8sl23, правило размеров
// файлов): интерфейс переехал из RecordCardFeature.cs слово в слово, сигнатуры не меняются,
// поведение не меняется.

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

    /// <summary>Часы окна (реализация StopwatchLike под интерфейсом IMusicClock): ровно те члены,
    /// которые зовёт перенесённый код (Restart, SetRate).</summary>
    internal interface IRecordCardClock
    {
        void Restart();
        void SetRate(double rate);
    }
}
