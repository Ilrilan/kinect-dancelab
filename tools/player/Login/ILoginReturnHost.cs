// T112a5-c (specs/player/arch-critic-t109-change.md, секция T112a5): поверхность входа
// по потребителю LoginReturn — состав по facts-t112a5-login-host.md, вопрос 5.

using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность входа потребителя LoginReturn (T112a5-c, возврат в начало):
    /// ступень окна и состояние профилей на чтение; текущего снимает операция ClearCurrent
    /// владельца профилей (T112s-c5).</summary>
    internal interface ILoginReturnHost
    {
        Stage Stage { get; }
        ProfileStoreState Profiles { get; }
    }
}
