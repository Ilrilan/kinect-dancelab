// GameChrome.Views.cs — объявление поверхности показа IViewsView для фичи ракурсов (T111f5b,
// specs/player/architecture.md, шаблон выноса фичи, п. 3). Файл GameChrome.cs общий с
// параллельными задачами и не правится: класс уже partial, интерфейс объявлен в новой частице.
namespace DanceLab.Player
{
    internal sealed partial class GameChrome : IViewsView
    {
    }
}
