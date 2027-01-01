// T111f4b4 (часть 1): единственное место с буквальными числами и перечнями таблицы
// переходов (specs/player/pregame-states.md): правка семейства касается только
// его строк; общие тесты правил чисел не переписывают. Список Variants: экран до игры
// (сумма вариантов строки экрана и строк шагов экрана) или состояние прочих ступеней:
// группа, число вариантов, число ключей с несколькими вариантами. Перечень старых
// мостов LegacyBridges снят (T111f4k2: строка экрана Login с мостами LegacyHeadYes и
// LegacyHeadNo удалена, строк Legacy… в таблице нет; факт «строк Legacy нет» держит
// FlowTests.Bridges). Сверку снимка с настоящей таблицей ведёт PlayerFlowTableSnapshotTests.

namespace DanceLab.Core.Tests
{
    using System;
    using System.Collections.Generic;
    using DanceLab.Core.Flow;

    internal static class PlayerFlowTableSnapshot
    {
        /// <summary>Варианты группы: экран до игры (строка экрана плюс его шаги) или
        /// состояние ступени Play.</summary>
        internal readonly record struct GroupVariants(string Group, int Variants, int MultiVariantKeys);

        internal static readonly GroupVariants[] Variants =
        {
            new("Login", 285, 37),
            new("Menu", 8, 1),
            new("Styles", 6, 0),
            new("Records", 11, 1),
            new("Record", 19, 3),
            new("Camera", 25, 0),
            new("Views", 6, 1),
            new("Profiles", 77, 3),
            new("Profile", 27, 1),
            new("ProfileEdit", 33, 2),
            new("ProfileColours", 4, 0),
            new("ProfileDelete", 5, 0),
            new("History", 6, 0),
            new("NextUp", 6, 0),
            new("Measures", 3, 0),
            new("PreviewOffer", 6, 1),
            new("PreviewDone", 7, 1), // T112z-r1: ToTracks на PreviewDone ведёт в Menu, плюс один вариант
            new("Tutorial", 56, 12),
            new("SceneCheck", 32, 1),
            new("SceneParams", 22, 0),
            new("SceneSetup", 37, 1),
            new("Scene3d", 3, 0),
            new("Settings", 13, 0),
            new("Stub", 3, 0),
            new("WaitStartPose", 10, 2),
            new("Countdown", 10, 3),
            new("Prepare", 13, 3),
            new("Playing", 11, 2),
            new("Paused", 21, 5),
            new("Paused.Stop", 21, 5),
            new("PauseMenu", 21, 5),
            new("PauseMenu.Stop", 21, 5),
            new("PauseCamera", 27, 6),
            new("PauseCamera.Stop", 27, 6),
            new("PauseViews", 21, 5),
            new("PauseViews.Stop", 21, 5),
            new("Final", 11, 4),
            new("Preview", 9, 2),
        };
    }
}
