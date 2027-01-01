// Features/ISceneLayerView.cs — узкая поверхность слоя сцены (T112s-c7, критик D второго
// круга, находка 1; правило 9 шаблона выноса, specs/player/architecture.md:265): ровно
// операции, которые SceneFeature зовёт у полотна. Реализует сам класс вида SceneCanvas
// (как хром реализует IAttemptView); типов окна в сигнатурах нет.

using System.Collections.Generic;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Слой живой сцены (полотно SceneCanvas): идентификатор трекера, скелеты
    /// людей и пол — операции показа сцены (S16, S15).</summary>
    internal interface ISceneLayerView
    {
        /// <summary>Идентификатор трекера слоя (попадает в подписи вида).</summary>
        string TrackerId { get; set; }

        /// <summary>Скелеты всех людей кадра в слой (S16).</summary>
        void SetUsers(IReadOnlyList<(int id, ReconstructedPose pose)> newUsers);

        /// <summary>Пол слоя, м; ready — пол измерен, а не в оценке (S15).</summary>
        void SetFloor(double floorMeters, bool ready);
    }
}
