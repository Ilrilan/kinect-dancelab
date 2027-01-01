// Profiles/ViewModes.cs — единственный источник знания о числе ракурсов эталона (S130,
// находка O2, T112s-b5, правки по ревью T112s-b5): один или два, третьего значения в
// источнике нет. Через члены класса идут: зажим числа (AppearanceSettings,
// SecondViewController.SetViewCount, RecordCardState.SetViewsState,
// PauseCameraScreens.SetState), надписи кнопок «Один ракурс» и «Два ракурса» и ряд
// кнопок числа из All (CameraRowsBuilder, PreGameChrome.Camera), голос
// ViewsTwo/ViewsOne и сравнения числа ракурсов с границей в показе, раскладке,
// разборе --views и ведении носителей игрока. Литералы 1 и 2 остаются в начальных
// значениях умолчания «один ракурс» (AppearanceSettings, SecondViewController,
// PauseCameraScreens), в аргументах вызовов SetViewCount и SetViewsCount у снимков
// (StartupRecordShots, GameScreenShots) и в регрессиях и тестах
// (specs/player/architecture.md: единый источник истины).

using System.Collections.Generic;
using System.Linq;

namespace DanceLab.Core.Profiles
{
    /// <summary>Число ракурсов эталона (S130, specs/player/reference-views.md): только один
    /// или два, третьего значения нет. Зажим числа, надписи кнопок и цели голоса берут
    /// значения здесь.</summary>
    public static class ViewModes
    {
        /// <summary>Минимальное число ракурсов: один (S130).</summary>
        public const int Min = 1;

        /// <summary>Максимальное число ракурсов: два; третий не реализуется.</summary>
        public const int Max = 2;

        /// <summary>Все допустимые числа ракурсов, только чтение.</summary>
        public static readonly IReadOnlyList<int> All = new[] { Min, Max };

        /// <summary>Зажим числа ракурсов: значение из All, всё остальное даёт один (S130).</summary>
        public static int Clamp(int count)
        {
            return All.Contains(count) ? count : Min;
        }

        /// <summary>Надпись кнопки числа ракурсов: «Два ракурса» для 2, «Один ракурс» для 1;
        /// строки прежние, источником становится эта функция.</summary>
        public static string Label(int count)
        {
            return count == Max ? "Два ракурса" : "Один ракурс";
        }
    }
}
