// SettingsMethod.cs — метод подтверждения включателя экрана настроек (S156, T156).
// Перенос из PreGameChrome (T111f7b, specs/player/architecture.md).

namespace DanceLab.Player
{
    /// <summary>Метод подтверждения включателя экрана настроек (S156, T156): событие окна
    /// SettingsMethodToggled несёт метод и новое значение; границы («нельзя выключить всё»)
    /// решает окно.</summary>
    internal enum SettingsMethod
    {
        Nod,
        Shake,
        SideArm,
        Foot,
        CursorHold,
        Voice,
    }
}
