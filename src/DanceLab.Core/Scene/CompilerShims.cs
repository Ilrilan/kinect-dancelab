using System;

namespace System.Runtime.CompilerServices
{
    /// <summary>
    /// Шим для record-типов на net48 (specs/player/trial-scene.md, Contract): позиционные record
    /// используют init-аксессоры, компилятор C# 10 ищет этот тип-маркер.
    /// </summary>
    internal static class IsExternalInit
    {
    }
}
