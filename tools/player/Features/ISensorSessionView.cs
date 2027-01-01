// Features/ISensorSessionView.cs — узкая поверхность показа панелей сеанса сенсора
// (T112s-c8a, правило 9 шаблона specs/player/architecture.md): операции ShowViews и
// ShowSceneView переехали из ISensorSessionHost. Реализует MainWindow явными реализациями
// в MainWindow.Capture.cs — элементы панелей принадлежат окну; потребитель
// SensorSessionController получает поверхность параметром конструктора.
namespace DanceLab.Player
{
    /// <summary>Показ панелей видов и сцены сенсора (S16, T112s-c8a): два знания показа
    /// вместо передачи элементов окна контроллеру.</summary>
    internal interface ISensorSessionView
    {
        /// <summary>Показать или скрыть панели видов (режим игры/сцены, S16): одно знание показа.</summary>
        void ShowViews(bool visible);

        /// <summary>Показать или скрыть панель сцены сенсора (S16): одно знание показа.</summary>
        void ShowSceneView(bool visible);
    }
}
