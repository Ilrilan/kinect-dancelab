// GameChrome.RecordCard.cs — частица вида игры с поверхностью фичи карточки записи
// (T111f5b, specs/player/trial-architecture.md, шаблон выноса фичи). Файл GameChrome.cs общий
// с параллельными задачами и не правится; интерфейс вида IRecordCardGameView объявлен
// в Features/RecordCardFeature.cs, члены у GameChrome уже есть.
namespace PlayerTrial
{
    internal sealed partial class GameChrome : IRecordCardGameView
    {
    }
}
