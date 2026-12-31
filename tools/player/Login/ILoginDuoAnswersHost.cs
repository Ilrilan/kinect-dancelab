// T112a5-c (specs/player/arch-critic-t109-change.md, секция T112a5): поверхность входа
// по потребителю LoginDuoAnswers — состав по facts-t112a5-login-host.md, вопрос 5.

using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Поверхность входа потребителя LoginDuoAnswers (T112a5-c, ответы мест и
    /// вход сторон): режим и число игроков, места входа вдвоём; ответ мест пишет выбор
    /// места и перезапись мерок.</summary>
    internal interface ILoginDuoAnswersHost
    {
        bool Duo { get; set; }
        int PlayersCount { get; set; }
        string? RemeasureProfileId { get; set; }
        ProfileMatch[] DuoRitualMatch { get; }
        UserProfile?[] DuoSlotProfiles { get; }
        bool[] DuoSoloAsked { get; }
        bool[] DuoRitualFinished { get; }
        int? DuoSlotChoosing { get; set; }
        int? DuoSlotCreating { get; set; }
    }
}
