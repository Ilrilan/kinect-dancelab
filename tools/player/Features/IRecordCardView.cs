// IRecordCardView.cs — поверхность показа фичи «карточка записи» на экранах до игры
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

    /// <summary>Поверхность показа фичи: экраны до игры (PreGameChrome). Ровно те члены,
    /// которые зовёт перенесённый код сегодня (принцип 5).</summary>
    internal interface IRecordCardView
    {
        void SetRecord(RecordEntry entry);
        void SetTakes(IReadOnlyList<RecordEntry> takes, RecordEntry current);
        void Show(PreGameScreen screen, string? remeasureProfileId = null);
        void SetSpeed(double speed);
        /// <summary>Строка состояния карточки (S25): длинные сообщения обрезаются строкой,
        /// полный текст живёт в подсказке — два знания за один показ (T112s-c8a).</summary>
        void ShowStatus(string text, string toolTip);
    }
}
