// T111f8ai (T111f8, шаг Л-1, specs/player/architecture.md): контракт ILoginView —
// перенесено слово в слово из Features/LoginFeature.cs (разбор arch-facts-login-scene-setup-split.md, Л-1).

using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DuoSlotButtons = DanceLab.Player.DuoSlotButtons;

namespace DanceLab.Player
{
    /// <summary>Поверхность показа фичи входа (шаблон выноса, T111f5b, пункт 3): ровно те члены
    /// PreGameChrome, которые перенесённый код входа зовёт сегодня. Реализует вид.</summary>
    internal interface ILoginView
    {
        System.Windows.FrameworkElement Root { get; }
        void RefreshBandFrame();
        void SetRitualScene(CanonicalFrame leader, CanonicalFrame? user, int count, string caption);
        void SetRitual(RitualState state, ProfileMatch match, string hint);
        void Show(PreGameScreen screen, string? remeasureProfileId = null);
        void SetSensor(bool running);
        void SetLoginDuoCreateMode(bool on);
        void SetDuoConfirmOffer(bool on);
        void SetLoginDuo(bool on);
        void SetDuoJoinOffer(bool on);
        PreGameScreen CurrentScreen { get; }
        bool LoginDuoMode { get; }
        void SetRitualSceneDuo(CanonicalFrame leader, CanonicalFrame? left, CanonicalFrame? right, int count, string caption);
        void SetRitualDuo(string heading, string note, string leftLine, double leftProgress01,
            DuoSlotButtons leftButtons, string rightLine, double rightProgress01,
            DuoSlotButtons rightButtons, bool playVisible);
        void SetDuoHeader(bool on, string text);
        void SetPlayersSwitch(bool duo, int playersCount);
        void OpenNewProfileScreen();
        PreGameScreen ProfileReturnScreen { get; }
        /// <summary>Показать или скрыть корень игры (T112s-c8a): операция вида вместо члена
        /// ILoginEntryStepHost; элемент (HudShellView.PlayRoot) окно передаёт хрому один раз
        /// (UseGameRoot).</summary>
        void ShowGameRoot(bool on);
    }
}
