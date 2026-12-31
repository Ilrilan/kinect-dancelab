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
    /// ступень окна и состояние профилей; Profiles пишет сам LoginReturn.</summary>
    internal interface ILoginReturnHost
    {
        Stage Stage { get; }
        ProfileStoreState Profiles { get; set; }
    }
}
