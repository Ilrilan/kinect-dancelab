// T111f8ai (T111f8, шаг Л-1, specs/player/architecture.md): контракт ILoginHost —
// перенесено слово в слово из Features/LoginFeature.cs (разбор arch-facts-login-scene-setup-split.md, Л-1).
// T112a5-c (specs/player/arch-critic-t109-change.md, секция T112a5): остаётся объединением
// пяти поверхностей входа по потребителям; повторно объявляет те члены LoginFeature, имя
// которых объявлено в нескольких поверхностях (доступ через ILoginHost без повтора
// неоднозначен, CS0229) или которым нужен доступ шире, чем даёт каждая поверхность
// (сеттер); Duo, PlayersCount и DuoDemoLeftId сняты с повтора (T112a5-c3).

using System;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;

namespace DanceLab.Player
{
    /// <summary>Объединение поверхностей входа (T112a5-c, T112a5-c3): наследует пять
    /// поверхностей по потребителям (ILoginReturnHost, ILoginSoloStepHost, ILoginDuoAnswersHost,
    /// ILoginEntryStepHost, ILoginDuoStepHost) и повторно объявляет пять членов: Session,
    /// RitualFinished и RitualMeasures объявлены в нескольких поверхностях (доступ через
    /// ILoginHost без повтора неоднозначен), RemeasureProfileId нужен с сеттером; Profiles —
    /// только на чтение, записи хранилища идут операциями владельца (T112s-c5);
    /// остальные члены LoginFeature наследуются от поверхностей; его принимает LoginFeature
    /// и передаёт хост под-шагам. Реализуется окном явной реализацией интерфейса.</summary>
    internal interface ILoginHost : ILoginReturnHost, ILoginSoloStepHost, ILoginDuoAnswersHost, ILoginEntryStepHost, ILoginDuoStepHost
    {
        Options Opts { get; }
        new PlayerSession? Session { get; }
        CanonicalTrack? Track { get; }
        new ProfileStoreState Profiles { get; }
        new bool RitualFinished { get; set; }
        new BodyMeasures? RitualMeasures { get; set; }
        new string? RemeasureProfileId { get; set; }
        int? DuoDemoRightBodyId { get; set; }
        string DuoHeaderText();
        void FillDemoPlayer(int index, PlayerSide side, UserProfile? profile);
    }
}
