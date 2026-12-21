// GameChrome.Views.cs — объявление поверхности показа IViewsView для фичи ракурсов (T111f5b,
// specs/player/trial-architecture.md, шаблон выноса фичи, п. 3). Файл GameChrome.cs общий с
// параллельными задачами и не правится: класс уже partial, интерфейс объявлен в новой частице.
namespace PlayerTrial
{
    internal sealed partial class GameChrome : IViewsView
    {
    }
}
