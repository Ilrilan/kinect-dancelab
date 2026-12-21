// T111f5a2: поверхность проверок IGameChecks без окна (specs/player/trial-architecture.md,
// «Размеры и размещение» — абзац про IGameChecks, принцип 5): окно объявляет интерфейс в строке
// класса и реализует каждый член явно. Поведение записей (поле действительно меняется) без окна
// не проверяется: единственная реализация поверхности — окно, а окно в тестах не создаётся;
// члены поверхности — только запись поля, логики в них нет. Проверки идут отражением по типу
// MainWindow: тип только загружается, экземпляра нет.

using System;
using System.Linq;
using System.Reflection;
using PlayerTrial;
using Xunit;

namespace DanceLab.View.Tests
{
    /// <summary>Поверхность проверок IGameChecks: подключение окна к поверхности, без создания окна.</summary>
    public class GameChecksTests
    {
        [Fact]
        public void Window_Implements_GameChecks()
        {
            Assert.Contains(typeof(IGameChecks), typeof(MainWindow).GetInterfaces());
        }

        /// <summary>Все члены поверхности реализованы самим окном (явная реализация интерфейса):
        /// карта интерфейса ведёт в методы MainWindow, объявленные в его файлах областей.</summary>
        [Fact]
        public void InterfaceMap_EveryMember_ImplementedByWindow()
        {
            var map = typeof(MainWindow).GetInterfaceMap(typeof(IGameChecks));
            var members = new[] { "SetPaused", "SetPreviewMode", "SetCountdownRemaining", "SetMediaOk", "SetMusicEnded", "SetGesturesFrozen" };
            Assert.Equal(members.Length, map.InterfaceMethods.Length);
            foreach (var name in members)
            {
                var i = Array.FindIndex(map.InterfaceMethods, m => m.Name == name);
                Assert.True(i >= 0, "члена нет на поверхности: " + name);
                Assert.Equal(typeof(MainWindow), map.TargetMethods[i].DeclaringType);
            }
        }

        /// <summary>На поверхности нет лишних членов сверх шести записей водителей (принцип 5:
        /// «все ли потребители используют все его члены?»).</summary>
        [Fact]
        public void Interface_HasNoExtraMembers()
        {
            var members = typeof(IGameChecks).GetMethods();
            Assert.Equal(6, members.Length);
            Assert.All(members, m => Assert.True(m.ReturnType == typeof(void)));
        }
    }
}
