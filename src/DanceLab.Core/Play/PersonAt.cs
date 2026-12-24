using DanceLab.Core.Profiles;

namespace DanceLab.Core.Play
{
    // T111f8sa2: вынесено из PlayerPicker.cs без изменений кода.

    /// <summary>Человек в кадре (specs/player/trial-scene-players.md, «Ядро», редакция 3):
    /// идентификатор трекера, глубина корневого сустава, боковое смещение и высота корня
    /// (в системе сенсора, вверх) в метрах и мерки человека по кадру. Null или невалидные
    /// мерки — в кадре не хватает суставов.</summary>
    public readonly struct PersonAt
    {
        public PersonAt(int id, double depthM, double x, double y, BodyMeasures? measures)
        {
            Id = id;
            DepthM = depthM;
            X = x;
            Y = y;
            Measures = measures;
        }

        /// <summary>Постоянный идентификатор человека от сенсора, живёт между кадрами.</summary>
        public int Id { get; }

        /// <summary>Глубина корневого сустава, метры.</summary>
        public double DepthM { get; }

        /// <summary>Боковое смещение, метры.</summary>
        public double X { get; }

        /// <summary>Высота корня в системе сенсора (вверх), метры.</summary>
        public double Y { get; }

        /// <summary>Мерки человека по кадру; null или невалидные — суставов не хватило.</summary>
        public BodyMeasures? Measures { get; }
    }
}
