// IRecordCardGameView.cs — поверхность показа фичи «карточка записи» на игровом экране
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

    /// <summary>Поверхность показа фичи: игровой экран (GameChrome, файл вида общий с
    /// параллельными задачами — интерфейс он объявляет в частице GameChrome.RecordCard.cs).
    /// Ровно те члены, которые зовёт перенесённый код сегодня.</summary>
    internal interface IRecordCardGameView
    {
        void SetTrack(string title);
        void SetPreview(bool on);
        void SetSpeed(double speed);
        void HideAllOverlays();

        // фигура человека у призрака и второй сцены (S135, T109ze-a2): тот же канал, каким
        // фича попытки кормит холсты (game.SetGhostUser), чтобы человек исчезал в обеих сценах
        void SetGhostUser(DanceLab.Core.Canonical.CanonicalFrame? frame, double[]? deviationRad);
    }
}
