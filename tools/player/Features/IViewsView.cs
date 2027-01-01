// Features/IViewsView.cs — поверхность показа фичи ракурсов на игровом экране (T111f8sl1):
// перенесена из ViewsFeature.cs без изменений (правило размеров: один тип в файле);
// реализует GameChrome, зовёт ViewsFeature.
namespace DanceLab.Player
{
    /// <summary>Поверхность показа фичи на игровом экране (GameChrome): то, что фича показывает
    /// в игре — ракурс видео и зум кадра, кольцо ракурсов и азимут призрака (часть
    /// IAngleRingView, T112s-c8a) (specs/player/architecture.md, шаблон выноса, п. 3:
    /// только члены, которые перенесённый код зовёт сегодня).</summary>
    internal interface IViewsView : IAngleRingView
    {
        /// <summary>Ракурс видео и камеры сцены (S13, S19): код камеры и оформление.</summary>
        void SetCamera(string camera, bool gameForm);

        /// <summary>Множитель кадра поверх авто-зума (S21, T12).</summary>
        void SetZoom(double zoom);
    }
}
