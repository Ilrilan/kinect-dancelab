// MainWindow.Ritual.cs — ритуал входа: StepRitual, панель входа вдвоём.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = DanceLab.Player.PreGameChrome.DuoSlotButtons;

namespace DanceLab.Player
{
    internal sealed partial class MainWindow : Window
    {

        // --- Пересылки (шаблон выноса, пункт 5): методы зовутся из других областей окна и из проверок ---
        internal void StepRitual(double dt) => login.StepRitual(dt); // internal: Regression/PreGameLoginRegression (К16-d)
        internal void StepRitualDuo(double dt) => login.StepRitualDuo(dt); // internal: Regression/DuoLoginEntranceRegression (T111f8sr)
        internal void UpdateDuoLoginPanel() => login.UpdateDuoLoginPanel(); // internal: Regression/DuoLoginHeadAnswersRegression (T111f8sr)
    }
}
