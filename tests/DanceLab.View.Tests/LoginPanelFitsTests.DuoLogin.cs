using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Profiles;
using DanceLab.Core.Settings;
using DanceLab.Player;
using DanceLab.Core.Flow;
using Xunit;
using Xunit.Abstractions;

namespace DanceLab.View.Tests
{
    /// <summary>
    /// Безоконная проверка доводки экрана входа (T110g2, specs/player/pre-game.md, S122):
    /// во входе вдвоём блок состояния стоит правее рамки сцены и не наезжает на неё (дефект A:
    /// прежде рамка сцены простиралась на все три колонки, боковые панели были скрыты, и блок
    /// состояния занимал всю ширину поверх сцены); в одиночном входе подписи «Эталон»/«Вы» и
    /// обе рамки целиком в экране входа — верх подписи и низ рамки с запасом не меньше нуля
    /// (дефект B: на площади 715 высоты панели обрезались сверху и снизу, высота холстов
    /// считается от доступной высоты строк 2-6); на большом окне (1920 на 1080) высота холстов
    /// сцены равна прежней сцене 520. В «Это вы?» ряд из трёх кнопок переносится по ширине блока
    /// состояния (T110g3): на площади 1265 на 715 «Новый профиль» на второй строке, все три
    /// кнопки целиком в блоке состояния, на 1920 на 1080 — одна строка. Экран строится в корне
    /// Grid через обёртку игровой площади (PlayArea.Layout, как окно и LoginLayoutTests);
    /// окно не создаётся и не показывается.
    /// </summary>
    public partial class LoginPanelFitsTests
    {
        private readonly ITestOutputHelper output;

        public LoginPanelFitsTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        /// <summary>Вход вдвоём (дефект A, S122): блок состояния правее рамки сцены — левый край
        /// блока не меньше правого края рамки, наложение нулевое.</summary>
        [Fact]
        public void DuoLogin_StateBlockRightOfSceneFrame()
        {
            Rect stateBounds = Rect.Empty, frameBounds = Rect.Empty;
            LoginBuild.Build(1320.0, 780.0, chrome => chrome.SetLoginDuo(true), (chrome, _) =>
            {
                stateBounds = LoginScreenProbe.StateBounds(chrome);
                frameBounds = LoginScreenProbe.DuoSceneFrameBounds(chrome);
                output.WriteLine($"state {stateBounds}, duo frame {frameBounds}");
            });

            Assert.False(stateBounds.IsEmpty, "блок состояния не размечен");
            Assert.False(frameBounds.IsEmpty, "рамка сцены входа вдвоём не размечена");
            Assert.True(stateBounds.Left >= frameBounds.Right - 0.5,
                "блок состояния наезжает на сцену: блок " + stateBounds.ToString()
                + ", рамка " + frameBounds.ToString());
        }
    }
}
