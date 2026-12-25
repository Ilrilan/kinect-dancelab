using System.Collections.Generic;
using System.Windows;
using DanceLab.Core.Gestures;
using DanceLab.Player;

namespace DanceLab.View.Tests
{
    /// <summary>Снимок раскладки экрана «Кнопки снизу» (T111f8u7, из LayoutBandRecordsTests):
    /// общий тип помощников группы, читается тестами всех групп LayoutBandRecordsTests.</summary>
    internal sealed class BandLayout
    {
        public PreGameChrome Chrome = null!;
        public double Width;
        public double Height;

        /// <summary>Границы целей полосы (Tag «band-target» ниже 0,7 высоты нет —
        /// полоса снизу) в порядке сбора.</summary>
        public List<Zone> BandBounds = new List<Zone>();

        /// <summary>Границы целей ряда содержания (Tag «band-target» выше 0,7 высоты).</summary>
        public List<Zone> RowBounds = new List<Zone>();

        /// <summary>Fits по зонам полосы (BuildStrip).</summary>
        public bool StripFits;

        /// <summary>Fits по зонам ряда (BuildStrip).</summary>
        public bool RowFits;

        /// <summary>Прямоугольники видимых плашек шапки (T110y1b).</summary>
        public List<Rect> HeaderPlateRects = new List<Rect>();

        /// <summary>Прямоугольник поля содержания в координатах площади.</summary>
        public Rect ContentRect;

        /// <summary>Прямоугольники видимых колец индикатора листания (T110y1b).</summary>
        public List<Rect> RingRects = new List<Rect>();

        /// <summary>Число детей поля содержания (снято внутри STA: дерево чужого потока).</summary>
        public int ContentChildCount;

        /// <summary>Есть ли Border-карточка в поле содержания (снято внутри STA).</summary>
        public bool HasContentBorder;

        /// <summary>Левый край панели наставника в координатах площади (снят внутри
        /// STA); null — панель не видна (T110y3g).</summary>
        public double? MentorLeft;

        /// <summary>Правый край панели наставника в координатах площади (T110y3e).</summary>
        public double? MentorRight;

        /// <summary>Прямоугольники заголовка, пояснения и точек шагов обучения
        /// в координатах площади (сняты внутри STA; T110y3e).</summary>
        public Rect? TutorialTitleRect;
        public Rect? TutorialCaptionRect;
        public Rect? TutorialDotsRect;

        /// <summary>Прямоугольник подписи оставшихся шагов обучения в координатах
        /// площади (снят внутри STA; S157, T157).</summary>
        public Rect? TutorialStepsLeftRect;

        /// <summary>Текст подписи оставшихся шагов (снят внутри STA; S157, T157).</summary>
        public string TutorialStepsLeftText = string.Empty;

        /// <summary>Заливка точек по индексу (снята внутри STA; S157, T157):
        /// true — точка пройденная (залита).</summary>
        public List<bool> TutorialDotsFilled = new List<bool>();
    }
}
