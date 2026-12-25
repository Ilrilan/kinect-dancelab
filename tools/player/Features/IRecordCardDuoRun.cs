// IRecordCardDuoRun.cs — игрок пары для фичи «карточка записи» (T111f8sl23, правило размеров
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

    /// <summary>Игрок пары (PlayerRun — закрытый вложенный тип окна): ровно те члены, которые
    /// зовёт перенесённый код — карточка (ProfileId) и история (T111f5b2: запись попытки игрока
    /// читает его оценку и накопители и гасит «попытку в ходу»).</summary>
    internal interface IRecordCardDuoRun
    {
        string? ProfileId { get; }

        bool AttemptOpen { get; set; }

        AttemptScore? LastScore { get; }

        double CoverageSum { get; }

        int CoverageCount { get; }
    }
}
