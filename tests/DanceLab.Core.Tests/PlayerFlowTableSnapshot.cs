// T111f4b4 (часть 1): единственное место с буквальными числами и перечнями таблицы
// переходов (specs/player/trial-pregame-states.md): правка семейства касается только
// его строк; общие тесты правил чисел не переписывают. Три списка, по одной строке
// на элемент:
// - Variants: экран до игры (сумма вариантов строки экрана и строк шагов экрана) или
//   состояние прочих ступеней: группа, число вариантов, число ключей с несколькими
//   вариантами;
// - PathBridges: клетки-мосты пути: экран и цель кнопки;
// - LegacyBridges: старые мосты: экран и перечень «команда:действие» строк Legacy….
// Сверку снимка с настоящей таблицей ведёт PlayerFlowTableSnapshotTests.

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

        /// <summary>Клетка-мост пути: экран и цель кнопки.</summary>
        internal readonly record struct PathBridge(PreGameScreen Screen, string Target);

        /// <summary>Старые мосты экрана: перечень «команда:действие» через точку с запятой.</summary>
        internal readonly record struct LegacyBridgesRow(PreGameScreen Screen, string Rows);

        internal static readonly GroupVariants[] Variants =
        {
            new("Login", 192, 0),
            new("Menu", 7, 0),
            new("Styles", 4, 0),
            new("Records", 7, 0),
            new("Record", 10, 2),
            new("Camera", 19, 0),
            new("Views", 5, 0),
            new("Profiles", 30, 0),
            new("Profile", 27, 0),
            new("ProfileEdit", 35, 0),
            new("ProfileColours", 4, 0),
            new("ProfileDelete", 5, 0),
            new("History", 4, 0),
            new("NextUp", 4, 0),
            new("Measures", 3, 0),
            new("PreviewOffer", 6, 1),
            new("PreviewDone", 6, 1),
            new("Tutorial", 56, 12),
            new("SceneCheck", 42, 0),
            new("SceneParams", 48, 0),
            new("SceneSetup", 37, 1),
            new("Scene3d", 3, 0),
            new("Settings", 13, 0),
            new("Stub", 3, 0),
            new("WaitStartPose", 9, 2),
            new("Countdown", 9, 3),
            new("Prepare", 12, 3),
            new("Playing", 10, 2),
            new("Paused", 21, 5),
            new("Paused.Stop", 21, 5),
            new("PauseMenu", 21, 5),
            new("PauseMenu.Stop", 21, 5),
            new("PauseCamera", 27, 6),
            new("PauseCamera.Stop", 27, 6),
            new("PauseViews", 21, 5),
            new("PauseViews.Stop", 21, 5),
            new("Final", 11, 4),
            new("Preview", 8, 2),
        };

        internal static readonly PathBridge[] PathBridges =
        {
            new(PreGameScreen.Login, Targets.LoginThisIsMe),
            new(PreGameScreen.Login, Targets.DuoPlay),
            new(PreGameScreen.Login, Targets.DuoSoloPrefix),
            new(PreGameScreen.Login, Targets.ProfileClose),
            new(PreGameScreen.Profiles, Targets.ProfileClose),
            new(PreGameScreen.ProfileEdit, Targets.ProfileSave),
            new(PreGameScreen.ProfileEdit, Targets.ProfileEditCancel),
            new(PreGameScreen.Profile, Targets.ProfileSelectPrefix),
            new(PreGameScreen.SceneCheck, Targets.SceneCheckSkipped),
        };

        internal static readonly LegacyBridgesRow[] LegacyBridges =
        {
            new(PreGameScreen.Login, "Confirm:LegacyHeadYes; Cancel:LegacyHeadNo"),
            new(PreGameScreen.SceneCheck, "Confirm:LegacyHeadYes; Cancel:LegacyHeadNo"),
            new(PreGameScreen.SceneParams, "Confirm:LegacyHeadYes"),
            new(PreGameScreen.Profiles, "Cancel:LegacyCloseProfiles; Back:LegacyCloseProfiles"),
            new(PreGameScreen.ProfileEdit, "Cancel:LegacyCancelEditor; Back:LegacyCancelEditor"),
        };

        /// <summary>Старые мосты развёрнутым списком (экран, команда, действие): разбор
        /// перечней LegacyBridges, общий для тестов правил.</summary>
        internal static IReadOnlyList<(PreGameScreen Screen, CommandKind Kind, string Action)> LegacyRows()
        {
            var rows = new List<(PreGameScreen, CommandKind, string)>();
            foreach (var line in LegacyBridges)
            {
                foreach (var pair in line.Rows.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var parts = pair.Trim().Split(':');
                    rows.Add((line.Screen, (CommandKind)Enum.Parse(typeof(CommandKind), parts[0], true), parts[1]));
                }
            }

            return rows;
        }
    }
}
