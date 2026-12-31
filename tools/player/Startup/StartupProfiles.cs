// StartupProfiles (T111f8st1, вынесен из MainWindow.Startup.cs): выбор хранилища профилей
// по плану старта. Дробление длинного файла (T111f8, правило размеров).
using System;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Выбор хранилища профилей при старте окна: демо-хранилище снимков или рабочий файл.</summary>
    internal static class StartupProfiles
    {
        // состояния снимков и демо берут демо-хранилище в памяти (S68): рабочий файл не читается и не пишется;
        // для login, login-count, login-new и login-timeout-new профиля «Демо» нет, для login-known, login-timeout и login-remeasure есть, но не текущий (S68, T72b);
        // без состояния — рабочий файл, как раньше; --players 2 и регрессия duo — демо-хранилище
        // (duel, S12, T107c): в нём есть «Аня» и «Гость», игроки демонстрации вдвоём
        internal static ProfileStoreState Load(string? preGameState, Options opts, string profilesPath,
            Func<ProfileStoreState> duoDemoProfiles) => preGameState == null
            ? opts.Regress == "duo" || opts.Players == 2
                ? DemoProfiles.Build(withDemo: false, demoCurrent: false)
                : ProfileStore.Load(profilesPath)
            : preGameState == "login" || preGameState == "login-count" || preGameState == "login-new"
                || preGameState == "login-timeout-new" || preGameState == "login-duo"
                || preGameState == "login-duo-confirm" // вопрос «Играем вдвоём?»: на входе ещё никто не вошёл (T110z1)
                || preGameState == "login-duo-result" || preGameState == "game-duo"
                || preGameState == "game-duo-lost" || preGameState == "two-views-duo"
                || preGameState == "pause-duo" || preGameState == "final-duo"
                ? DemoProfiles.Build(withDemo: false, demoCurrent: false)
                : preGameState == "login-known" || preGameState == "login-timeout" || preGameState == "ritual-timeout"
                || preGameState == "login-remeasure" || preGameState == "login-suggest"
                    ? DemoProfiles.Build(withDemo: true, demoCurrent: false)
                    : preGameState == "record-duo"
                        ? duoDemoProfiles()
                        : DemoProfiles.Build(withDemo: true, demoCurrent: true);
    }
}
