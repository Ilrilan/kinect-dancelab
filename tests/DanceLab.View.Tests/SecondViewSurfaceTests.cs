// SecondViewSurfaceTests.cs — операции раскладки поверхности второго вида без окна
// (T112s-c6b, ревью п. 4): UpdateSecondView читает раскладку через ISecondSceneView
// и пишет размеры тем же видом; ожидания считает та же функция SecondViewLayout —
// факт проверяет проводку «чтение вида → контроллер → запись вида». Элементов WPF нет,
// StaRunner не нужен. Утверждения читают записи заглушки: нули по умолчанию дают падение
// (вдвое меньше вызовов или нулевые размеры), тест умеет падать. Высота центра 60:
// предел парной игры (две трети, 40) ниже высоты содержимого (73,75) — ужатие связано;
// контроллер, игнорирующий SecondViewInDuoCenter/DuoCenterHeight, даёт другие размеры
// и факт падает (правка после слияния, ревью T112s-c6b).

using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public class SecondViewSurfaceTests
    {
        [Fact]
        public void UpdateSecondView_PassesLayoutReads_ToSizeWrites()
        {
            var host = new ViewsPaneHost();
            var view = new StubSecondSceneView
            {
                SecondViewVisible = true,
                ViewsVisible = true,
                DuoViewsVisible = false,
                SecondViewInDuoCenter = true,
                DuoCenterHeight = 60.0, // ужатие в парной игре связано (ревью после слияния)
                GhostAreaWidth = 400.0,
                GhostAreaHeight = 300.0
            };
            var media = new FakeMedia();
            var controller = new SecondViewController(host, view, () => media);
            controller.ViewCount = 2;
            ((StubCarrierView)host.Media2).Visible = false; // частей одна: соло

            controller.UpdateSecondView();

            var layout = SecondViewLayout.Compute(400.0, 300.0, 1, 60.0); // та же функция раскладки (S5, T109ze-a2)
            Assert.True(layout.Width > 0, "раскладка должна дать размер: иначе факт ничего не проверяет");
            Assert.Equal(1, view.SizeWrites);
            Assert.Equal(layout.Width, view.LastWidth); // ширину и высоту панели ставит вместе
            Assert.Equal(layout.PartHeight + SecondViewLayout.FrameBorderPx, view.LastHeight);
            Assert.Equal(1, view.GhostHeightWrites);
            Assert.Equal(layout.PartHeight, view.LastGhostHeight); // высота призрака равна высоте части
        }
    }
}
