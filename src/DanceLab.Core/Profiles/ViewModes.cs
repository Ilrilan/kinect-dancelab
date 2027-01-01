// Profiles/ViewModes.cs — единственный источник знания о числе ракурсов эталона (S130,
// находка O2, T112s-b5): один или два, третьего значения в источнике нет. Зажим числа
// (AppearanceSettings, SecondViewController.SetViewCount), надписи кнопок «Один ракурс»
// и «Два ракурса» (CameraRowsBuilder, PreGameChrome.Camera), голос ViewsTwo/ViewsOne и
// начальные значения показа читают отсюда; литералы 1 и 2 в игроке не дублируются
// (specs/player/architecture.md: единый источник истины).

using System.Collections.Generic;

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

        /// <summary>Зажим числа ракурсов: два для 2, один для всего остального (S130).</summary>
        public static int Clamp(int count)
        {
            return count == Max ? Max : Min;
        }

        /// <summary>Надпись кнопки числа ракурсов: «Два ракурса» для 2, «Один ракурс» для 1;
        /// строки прежние, источником становится эта функция.</summary>
        public static string Label(int count)
        {
            return count == Max ? "Два ракурса" : "Один ракурс";
        }
    }
}
