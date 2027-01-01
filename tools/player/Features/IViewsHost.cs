// Features/IViewsHost.cs — поверхность окна для фичи ракурсов (T111f8sl1): перенесена из
// ViewsFeature.cs (правило размеров: один тип в файле); реализуется окном
// явной реализацией интерфейса в MainWindow.Views.cs. T112s-c8 (правило 9 шаблона):
// Canvas AngleRing и GhostCanvas Ghost заменены операциями вида по данным; T112s-c8a:
// операции кольца и азимут переехали в узкую часть IAngleRingView поверхности IViewsView.
using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна на время переноса (шаблон выноса фичи, п. 3): общее состояние
    /// приложения и члены окна вне области, которые перенесённый код зовёт; сужается с каждым
    /// шагом, к T111f7 — пустая. Реализуется окном явной реализацией интерфейса. Имена членов —
    /// в PascalCase (T111f5b2); поля окна за поверхностью остаются с прежними именами.</summary>
    internal interface IViewsHost
    {
        // члены окна вне области
        void RestartDiag(string who, string extra);

        /// <summary>Показ кадра (T111f12c): фича записывает значение в ползок «Кадр»
        /// и подпись отладочной панели.</summary>
        void ShowZoom(double value, string text);

        /// <summary>Правило окна ShowSecondSceneLayers (T112a8-a): ставит видимость обоих
        /// слоёв игроков второй сцены (S137, T109ze-a7).</summary>
        void ShowSecondSceneLayers();

        // общее состояние приложения (читают и пишут разные области)
        Grid Views { get; }
        Grid DuoViews { get; }
        Grid GhostPanel { get; }
        Grid DuoCenter { get; }
        Grid SecondViewPanel { get; }
        TextBlock SecondViewLabel { get; }
        List<Button> RingButtons { get; }
        ICarrierView Media { get; } // вид носителя за поверхностью (T112s-c6d)
        ICarrierView Media2 { get; }
        GhostCanvas SecondGhost { get; }

        /// <summary>Холсты второй сцены (T112a3): список собран окном один раз, порядок:
        /// призрак эталона, слой левого игрока, слой правого игрока.</summary>
        IReadOnlyList<GhostCanvas> SecondSceneCanvases { get; }
        bool VideoOk { get; }
        bool MediaOk { get; }
        bool Paused { get; }
        bool MusicEnded { get; }
        bool SwitchingCamera { get; set; }
        bool PendingResume { get; set; }
        TimeSpan? PendingRestore { get; set; }
        DateTime RestartClockGuardUtc { get; set; }
        string? ViewCamera { get; set; }
        string? CurrentVideoFile { get; set; }
        string? CurrentVideoFile2 { get; set; }
        bool Media2Ok { get; set; }
        int SecondViewCorrections { get; set; }
        string CardSeq { get; }
        string AppearancePath { get; }
        List<RecordEntry> Catalog { get; }
        UiMode UiMode { get; }
        Brush Text { get; }
        Brush RingIdle { get; }
        Brush RingActive { get; }
        Brush RingActiveText { get; }
    }
}
