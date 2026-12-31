// SceneParamsTableContent.cs — постройка содержания таблицы «Параметров сцены»: текст для
// проверок регрессии, два блока по семь строк (S117, T109t4) и ссылки на ячейки строки
// высоты сенсора (S133). Вынесено из PreGameChrome.SceneParams.cs без изменения поведения
// (T111f8sl28, правило о размерах файлов).

using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace DanceLab.Player
{
    /// <summary>Постройка содержания таблицы параметров (S117, T109t4; колонки S140, T109t5b):
    /// текст «имя значение пометка | …» для проверок регрессии, левый блок от первого слота,
    /// правый от четвёртого, ссылки на ячейки строки высоты сенсора. Вынесено из
    /// PreGameChrome.SceneParams.cs без изменения поведения (T111f8sl28).</summary>
    internal static class SceneParamsTableContent
    {
        /// <summary>Текст таблицы и два блока по строкам: левый — первые семь строк, правый —
        /// остальные; колонки блоков ставятся по краям слотов (T110y3b); ссылки на ячейки
        /// строки высоты сенсора берутся из правого блока, если строка в нём, иначе из левого.</summary>
        internal static (string Text, Grid Left, Grid Right, TextBlock? SensorValue, TextBlock? SensorMark) Build(
            List<(string Name, string Value, string Mark)> rows, double fontPx, string sensorHeightRowName)
        {
            var textParts = new List<string>();
            foreach (var row in rows)
            {
                textParts.Add(row.Name + " " + row.Value + " " + row.Mark);
            }

            var left = new (string Name, string Value, string Mark)[7];
            rows.CopyTo(0, left, 0, left.Length);
            var leftBlock = BuildBlock(left, fontPx, sensorHeightRowName);
            Grid.SetColumn(leftBlock.Table, 0); // левый край первого слота (T110y3b)
            var right = new (string Name, string Value, string Mark)[rows.Count - 7];
            rows.CopyTo(7, right, 0, right.Length);
            var rightBlock = BuildBlock(right, fontPx, sensorHeightRowName);
            Grid.SetColumn(rightBlock.Table, 2); // левый край четвёртого слота (T110y3b)
            return (string.Join(" | ", textParts), leftBlock.Table, rightBlock.Table,
                rightBlock.SensorValue ?? leftBlock.SensorValue,
                rightBlock.SensorMark ?? leftBlock.SensorMark);
        }
        /// <summary>Блок таблицы величин (S117, T109t4; колонки S140, T109t5b): по строке на
        /// величину; имя по левому краю, значение по правому краю колонки значений блока,
        /// пометка «измерено»/«внесено» тусклым правее значения; целей жеста в таблице нет.
        /// Колонки имён и значений по самому длинному тексту блока (Auto), пометка занимает
        /// остаток; шрифт подбирает FitSceneParamsFonts.</summary>
        internal static (Grid Table, TextBlock? SensorValue, TextBlock? SensorMark) BuildBlock(
            (string Name, string Value, string Mark)[] rows, double fontPx, string sensorHeightRowName)
        {
            var table = new Grid
            {
                Margin = new Thickness(0, 8, 0, 4),
                VerticalAlignment = VerticalAlignment.Center, // по центру поля: пустого места под таблицей нет (ux-scene, замечание 2, T112z-e3-b)
                IsHitTestVisible = false, // таблица текстовая: целей жеста и нажатий в ней нет
            };
            // имя и значение по самому длинному тексту блока, пометка занимает остаток
            // (S140, T109t5b: доли 1,5 : 0,75 : 0,55 резали значения слева)
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            table.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            TextBlock? sensorValue = null;
            TextBlock? sensorMark = null;
            for (var i = 0; i < rows.Length; i++)
            {
                table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                // имена ярче серого (ux-scene, замечание 2, T112z-e3-b): читаются с двух-трёх метров
                var name = GameStyle.MakeText(rows[i].Name, fontPx, GameStyle.Solid(GameStyle.TextColor));
                name.Margin = new Thickness(0, 1, 8, 1);
                name.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(name, i);
                Grid.SetColumn(name, 0);
                table.Children.Add(name);
                var value = GameStyle.MakeText(rows[i].Value, fontPx, GameStyle.Solid(GameStyle.TextColor), semiBold: true);
                value.Margin = new Thickness(0, 1, 8, 1);
                value.HorizontalAlignment = HorizontalAlignment.Right; // правый край колонки значений блока
                value.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(value, i);
                Grid.SetColumn(value, 1);
                table.Children.Add(value);
                var mark = GameStyle.MakeText(rows[i].Mark, fontPx, GameStyle.Solid(GameStyle.DimColor));
                mark.Margin = new Thickness(0, 1, 0, 1);
                mark.HorizontalAlignment = HorizontalAlignment.Left; // правее значения
                mark.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(mark, i);
                Grid.SetColumn(mark, 2);
                table.Children.Add(mark);
                if (rows[i].Name == sensorHeightRowName)
                {
                    // выбор ступеней высоты (S133) переписывает тексты этой строки до сохранения
                    sensorValue = value;
                    sensorMark = mark;
                }
            }

            return (table, sensorValue, sensorMark);
        }
    }
}
