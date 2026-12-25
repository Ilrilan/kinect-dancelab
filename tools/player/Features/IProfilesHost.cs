// Features/IProfilesHost.cs — поверхность окна на время переноса: члены окна вне области,
// которые зовёт перенесённый код профилей (калибровка тела, сложения игроков, строка статуса).
// Вынесена из Features/ProfilesFeature.cs слово в слово (T111f8sl33, по образцу T111f8sl23),
// сигнатуры и доступность прежние.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна на время переноса: члены окна вне области, которые зовёт
    /// перенесённый код (калибровка тела, сложения игроков, строка статуса). Сужается с
    /// каждым шагом, к T111f7 — пустая. Сброс калибровки — проходной член к фиче попытки:
    /// снимет задача владельцев флагов (T111f3-lite), поверхность IAttemptActions объявила
    /// бы файл AttemptFeature.cs.</summary>
    internal interface IProfilesHost
    {
        /// <summary>Сложения игроков — пикеру выбора игрока (S131, T131b1).</summary>
        void ApplyKnownBuilds();
    }
}
