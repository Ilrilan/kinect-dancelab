// Ключи тура: --tour / --tour-set (включение тура, производный каталог и выключенный
// сенсор, ApplyFlags) и списки тура --tour-times / --tour-zooms (ApplyLists). Вынесено
// из OptionsParser.Parse слово в слово (T111f7f-a, шаг дробления OptionsParser.Parse);
// списки чисел тура в DoubleList.Parse.
using System;

namespace DanceLab.Player
{
    /// <summary>Ключи тура (S34, T42): ApplyFlags включает тур вместо --shot,
    /// ApplyLists разбирает моменты в секундах и множители «Кадр».</summary>
    internal static class OptionsTour
    {
        /// <summary>--tour &lt;каталог&gt;: тур, каталог листов и отчётов; --tour-set &lt;файл&gt;:
        /// тур по списку записей; сенсор в туре не стартует.</summary>
        internal static void ApplyFlags(string[] args, Options o)
        {
            // --tour <каталог> (S34): тур вместо --shot, каталог листов и отчётов; путь сохраняется
            // как есть (относительный считается от корня репозитория), сенсор в туре не стартует
            o.Tour = OptionsParser.Opt(args, "--tour");

            // --tour-set <файл> (T42): тур по списку записей; без --tour каталог тура по умолчанию
            o.TourSet = OptionsParser.Opt(args, "--tour-set");
            if (o.TourSet != null && o.Tour == null)
            {
                o.Tour = "data/preview/tour";
            }

            if (o.Tour != null)
            {
                o.NoSensor = true;
            }
        }

        /// <summary>--tour-times &lt;с,с,...&gt;: моменты в секундах, только положительные конечные;
        /// --tour-zooms &lt;мн,мн,...&gt;: множители «Кадр», зажаты в отрезок 1..3.</summary>
        internal static void ApplyLists(string[] args, Options o)
        {
            // --tour-times <с,с,...> (S34): моменты в секундах, только положительные конечные
            var tourTimes = DoubleList.Parse(OptionsParser.Opt(args, "--tour-times"));
            tourTimes.RemoveAll(v => v <= 0);
            if (tourTimes.Count > 0)
            {
                o.TourTimes = tourTimes;
            }

            // --tour-zooms <мн,мн,...> (S34): множители «Кадр», зажаты в отрезок 1..3
            var tourZooms = DoubleList.Parse(OptionsParser.Opt(args, "--tour-zooms"));
            for (var i = 0; i < tourZooms.Count; i++)
            {
                tourZooms[i] = Math.Min(3.0, Math.Max(1.0, tourZooms[i]));
            }

            if (tourZooms.Count > 0)
            {
                o.TourZooms = tourZooms;
            }
        }
    }
}
