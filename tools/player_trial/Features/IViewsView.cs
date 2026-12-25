// Features/IViewsView.cs — поверхность показа фичи ракурсов на игровом экране (T111f8sl1):
// перенесена из ViewsFeature.cs без изменений (правило размеров: один тип в файле);
// реализует GameChrome, зовёт ViewsFeature.
namespace PlayerTrial
{
    /// <summary>Поверхность показа фичи на игровом экране (GameChrome): то, что фича показывает
    /// в игре — ракурс видео и зум кадра (specs/player/trial-architecture.md, шаблон выноса, п. 3:
    /// только члены, которые перенесённый код зовёт сегодня).</summary>
    internal interface IViewsView
    {
        /// <summary>Ракурс видео и камеры сцены (S13, S19): код камеры и оформление.</summary>
        void SetCamera(string camera, bool gameForm);

        /// <summary>Множитель кадра поверх авто-зума (S21, T12).</summary>
        void SetZoom(double zoom);
    }
}
