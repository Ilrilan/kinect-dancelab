
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using DanceLab.Core.Flow;
using DanceLab.Voice;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Коллекция без параллельности: создание MainWindow держит статические
    /// незамороженные кисти окна (thread affinity), параллельные с STA-потоками создания
    /// окна и работы с ним дают гонку стилей WPF — проверка окна идёт вне параллельной фазы.</summary>
    [CollectionDefinition("MainWindowSerial", DisableParallelization = true)]
    public class MainWindowSerialCollection
    {
    }
}
