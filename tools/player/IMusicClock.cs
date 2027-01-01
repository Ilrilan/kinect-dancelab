// IMusicClock.cs — интерфейс часов носителя (T112s-b6-a, находка D5 критика SOLID,
// knowledge/status/reports/solid-d.md:15): состояние носителей принимает часы параметром
// конструктора вместо построения конкретного StopwatchLike (specs/player/architecture.md,
// зависимость от абстракции). Члены взяты ровно те, что зовут потребители часов хвоста
// музыки и резервных часов: чтение прошедшего времени, смена коэффициента скорости,
// рестарт с нуля.

namespace DanceLab.Player
{
    /// <summary>Часы носителя (T112s-b6-a): прошедшее время с конца файла в секундах,
    /// коэффициент скорости (S17), рестарт с нуля. Рабочая реализация — StopwatchLike.</summary>
    internal interface IMusicClock
    {
        double TotalSeconds { get; }

        void SetRate(double rate);

        void Restart();
    }
}
