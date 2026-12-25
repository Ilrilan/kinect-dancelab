// ScreenRebuilds.cs — таблица перестроек по экрану. Вынесено из PreGameChrome.Show
// (T111f8sl27, specs/player/trial-architecture.md): перечень Rebuild-вызовов одной смены
// экрана; таблицу перестроек хозяин задаёт словарём при создании.

using System;
using System.Collections.Generic;
using DanceLab.Core.Flow;

namespace PlayerTrial
{
    /// <summary>
    /// Перестройки по экрану (S140): показ экрана до трека заканчивается перестройкой его
    /// панелей; экраны без панели (вход, заглушка) перестройки не требуют (T111f8sl27).
    /// </summary>
    internal sealed class ScreenRebuilds
    {
        private readonly IReadOnlyDictionary<PreGameScreen, Action> rebuilds;

        /// <summary>Таблица «экран — перестройка»: перестройки — закрытые методы хозяина.</summary>
        public ScreenRebuilds(IReadOnlyDictionary<PreGameScreen, Action> rebuilds)
        {
            this.rebuilds = rebuilds;
        }

        /// <summary>Запускает перестройку экрана; для экрана без перестройки ничего не делает.</summary>
        public void Run(PreGameScreen screen)
        {
            if (rebuilds.TryGetValue(screen, out var rebuild))
            {
                rebuild();
            }
        }
    }
}
