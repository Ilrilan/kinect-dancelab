// Поверхность показа фичи «носители» — вынесена из MediaFeature.cs при дроблении по правилу
// размеров владельца (T111f8sd8, один тип в файле). Объявление слово в слово; реализует GameChrome
// (GameChrome.Media.cs).
namespace DanceLab.Player
{
    /// <summary>Поверхность показа фичи «носители»: ровно те члены вида, которые переносимый код
    /// зовёт сегодня (шаблон выноса, шаг 3; принцип 5). Реализует GameChrome.</summary>
    internal interface IMediaView
    {
        void ShowCountdown(int? seconds);
        void ShowPrepare(string? text);
        void SetPreview(bool on);
        void HideAllOverlays();
    }
}
