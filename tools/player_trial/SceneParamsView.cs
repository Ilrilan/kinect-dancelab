// T111f8pg3: таблица «Параметры сцены» — подвид PreGameChrome: построение колонок перенесено
// из конструктора класса слово в слово; таблица остаётся полем класса и приходит параметром.
// Подписок на события в куске нет. Спека: specs/player/trial-scene.md (S117, T109t1).

using System.Windows;
using System.Windows.Controls;

namespace PlayerTrial
{
    /// <summary>
    /// Таблица «Параметры сцены» (S117, T109t1) — подвид PreGameChrome (T111f8pg3): девять
    /// колонок — пять звёздных слотов и четыре нулевых зазора, чередование с первой звёздной;
    /// таблицу держит класс, содержимое и пересадку ведёт RebuildSceneParams.
    /// </summary>
    internal sealed class SceneParamsView
    {
        private readonly Grid _table;

        /// <summary>Построение колонок таблицы: sceneParamsTable — таблица из другой части
        /// класса; код перенесён слово в слово, порядок тот же.</summary>
        public SceneParamsView(Grid sceneParamsTable)
        {
            _table = sceneParamsTable;
            // «Параметры сцены» (S117, T109t1): таблица двумя блоками по семь строк — текст без
            // целей жеста; в рамке с полосой левый блок стоит от левого края первого слота,
            // правый от левого края четвёртого, ширина каждого два слота и зазор; колонки,
            // поля и пересадку в поле содержания ведёт RebuildSceneParams (T110y3b)
            for (var i = 0; i < 5; i++)
            {
                sceneParamsTable.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (i < 4)
                {
                    sceneParamsTable.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0) });
                }
            }
        }

        /// <summary>Таблица «Параметры сцены», пришедшая параметром.</summary>
        public Grid Table => _table;
    }
}
