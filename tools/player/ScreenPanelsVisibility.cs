// ScreenPanelsVisibility.cs — показ и скрытие фиксированных панелей по экрану. Вынесено из
// PreGameChrome.Show (T111f8sl27, specs/player/architecture.md): блок видимостей панелей
// перенесён слово в слово. С T112s-b3 набор панелей экрана читает из таблицы дескрипторов
// ScreenTable (принцип 7); правило шага точек и постоянная подсказка остаются здесь.
// С T112s-c2 панели приходят одним словарём «только на чтение» PanelId → UIElement,
// зарегистрированным в одном месте (PreGameChrome.Navigation.cs); полноту словаря
// стерегёт конструктор — новая панель требует член PanelId, построение и одну строку
// регистрации.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>
    /// Показ и скрытие фиксированных панелей по экрану (S140): у экранов до трека есть набор
    /// постоянных панелей, видимость каждой определяется текущим экраном (T111f8sl27). Панели
    /// приходят словарём PanelId → UIElement (T112s-c2); тип состояния не держит, строится
    /// на вызов.
    /// </summary>
    internal sealed class ScreenPanelsVisibility
    {
        private readonly IReadOnlyDictionary<PanelId, UIElement> panels;
        private readonly TextBlock statusHint;

        /// <summary>Набор панелей экранов до трека; видимость каждой ставит Show. Ключи словаря
        /// обязаны покрывать все члены PanelId (T112s-c2): иначе новая панель требует правок
        /// сверх одной строки регистрации, и это молча проходит.</summary>
        public ScreenPanelsVisibility(IReadOnlyDictionary<PanelId, UIElement> panels, TextBlock statusHint)
        {
            if (panels == null)
            {
                throw new ArgumentNullException(nameof(panels)); // внятная ошибка вместо NullReferenceException (ревью T112s-c2)
            }

            PanelId[] missing = Enum.GetValues(typeof(PanelId)).Cast<PanelId>()
                .Where(id => !panels.ContainsKey(id))
                .ToArray();
            if (missing.Length > 0)
            {
                throw new ArgumentException(
                    $"Словарь панелей неполон, нет панелей: {string.Join(", ", missing)}.", nameof(panels));
            }

            this.panels = panels;
            this.statusHint = statusHint;
        }

        /// <summary>Ставит видимости панелей по набору из дескриптора (T112s-b3); подсказка
        /// видна всегда; слой точек и верхняя строка показаны только на «Полной настройке
        /// сцены» на шаге точек.</summary>
        public void Show(PreGameScreen screen, SceneSetupStep sceneSetupStep)
        {
            IReadOnlyList<PanelId> visible = ScreenTable.Describe(screen).VisiblePanels;
            bool pointsStep = sceneSetupStep == SceneSetupStep.Points;
            foreach (KeyValuePair<PanelId, UIElement> pair in panels)
            {
                pair.Value.Visibility = VisibilityFor(pair.Key, visible, pointsStep);
            }

            statusHint.Visibility = Visibility.Visible; // подсказка видна и на «Изменить» (правка T110y2f)
        }

        /// <summary>Видимость одной панели по вычисленному набору (T112s-c2): панель из набора
        /// видима; слой точек и верхняя строка вне шага точек скрыты Hidden (прежнее поведение),
        /// прочие вне набора — Collapsed.</summary>
        private static Visibility VisibilityFor(PanelId id, IReadOnlyList<PanelId> visible, bool pointsStep)
        {
            bool pointsOnly = id == PanelId.PointsLayer || id == PanelId.TopStrip;
            bool shown = visible.Contains(id) && (!pointsOnly || pointsStep);
            if (shown)
            {
                return Visibility.Visible;
            }

            return pointsOnly ? Visibility.Hidden : Visibility.Collapsed;
        }
    }
}
