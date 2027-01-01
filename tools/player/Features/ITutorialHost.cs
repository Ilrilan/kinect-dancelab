// Features/ITutorialHost.cs — поверхность окна на время переноса: члены окна вне области обучения.
// Вынесена из TutorialFeature.cs, T111f8tf1, правило размеров файлов.
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Settings;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна на время переноса (шаблон выноса, п. 3): члены окна вне области обучения,
    /// которые перенесённый код зовёт сегодня; сужается с каждым шагом, к T111f7 — пустая.</summary>
    internal interface ITutorialHost
    {
        /// <summary>Режим окна: обучение существует только в UiMode.Game.</summary>
        UiMode UiMode { get; }

        /// <summary>Ступень игры: обучение живёт на ступени PreGame.</summary>
        Stage Stage { get; }

        /// <summary>Сенсорная сессия: обучение открывается только при запущенной (S80).</summary>
        PlayerSession? Session { get; }

        /// <summary>Хранилище профилей: чтение для проверки S80; зачёт обучения пишет владелец
        /// профилей через ReplaceProfile (T112s-c5).</summary>
        ProfileStoreState Profiles { get; }

        /// <summary>Пол сцены: канонизация силуэта человека (S81).</summary>
        double FloorYm { get; }

        /// <summary>Опции запуска: в регрессиях и на снимках наставник молчит (S6).</summary>
        Options Opts { get; }

        /// <summary>Настройка игры: удержание шага наведения (S80, T110ae2).</summary>
        TuningSettings Tuning { get; }

        /// <summary>Ближайший человек по жестовым целям: силуэт обучения (S81).</summary>
        ReconstructedPose? NearestPoseForGestures();
    }
}
