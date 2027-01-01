// Features/IAngleRingView.cs — узкая часть поверхности показа фичи ракурсов: операции
// кольца ракурсов и азимут камеры призрака (T112s-c8a, правило 9 шаблона
// specs/player/architecture.md). Часть составной поверхности IViewsView (образец:
// Attempt/AttemptViewParts.cs); реализует GameChrome (GameChrome.Views.cs). Элементы
// (холст кольца, кнопки, призрак) принадлежат окну и передаются виду один раз
// (UseAngleRingElements, вызов в конструкторе окна, MainWindow.cs:323, принцип 10 «окно собирает части»).

using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Операции вида кольца ракурсов (T112s-c8a): холст и кнопки остаются у окна
    /// до первого показа — окно передаёт их виду один раз методом UseAngleRingElements,
    /// дальше фича зовёт операции по данным; азимут камеры призрака — одно знание
    /// (GhostCanvas.CameraYawRad) с одной операцией для обоих потребителей.</summary>
    internal interface IAngleRingView
    {
        /// <summary>Очистить кольцо ракурсов: убрать кнопки кольца с холста и очистить их список.</summary>
        void ClearAngleRing();

        /// <summary>Добавить кнопку ракурса по данным: код камеры, подпись, позиция на холсте,
        /// признак выбранной и действие выбора (замыкается на SwitchAngle).</summary>
        void AddAngleRingButton(string cam, string label, double left, double top, bool selected, Action<string> picked);

        /// <summary>Азимут камеры сцены призрака (S18): пишет GhostCanvas.CameraYawRad.</summary>
        void SetGhostCameraYaw(double yawRad);

        /// <summary>Подсветка выбранной кнопки кольца по данным (T112s-c8c): кнопка с кодом
        /// камеры, равным camera, получает стиль выбранной, остальные — стиль остальных.</summary>
        void SelectAngleRingButton(string camera);
    }
}
