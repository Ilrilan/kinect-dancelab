// Features/IViewsPreGameView.cs — поверхность показа фичи ракурсов на экранах до игры
// (T111f8sl1): перенесена из ViewsFeature.cs без изменений (правило размеров: один тип
// в файле); реализует PreGameChrome, зовёт ViewsFeature.
using System.Collections.Generic;

namespace DanceLab.Player
{
    /// <summary>Поверхность показа фичи на экранах до игры (PreGameChrome): экран «Ракурс» карточки
    /// и экран «Ракурсы эталона» (S130, S146, T109lc). Только члены, которые перенесённый код зовёт.</summary>
    internal interface IViewsPreGameView
    {
        /// <summary>Доступные положения ракурса исполнения (раздел 13, T108c, S146).</summary>
        void SetCameraPositions(IReadOnlyList<int> positions);

        /// <summary>Подпись и выбор положения «Ракурса» карточки (раздел 13, T108c, S145).</summary>
        void SetViewCamera(string camera, int availableCount, bool gameForm);

        /// <summary>Число ракурсов и второй ракурс из хранилища (S130, S132, T109zc).</summary>
        void SetViewsState(int viewCount, string secondCamera);
    }
}
