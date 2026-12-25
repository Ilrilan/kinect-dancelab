using System;
using System.Globalization;
using System.Windows;
using DanceLab.Core.Reconstruction;

namespace PlayerTrial
{
    /// <summary>Снимок курсора окна для строк журнала (T111f2a): показ курсора, координаты,
    /// выбранная цель и число ореолов. Размер окна — в состоянии журнала (последний Step).</summary>
    internal readonly struct CursorJournalSnapshot
    {
        public CursorJournalSnapshot(bool visible, double x, double y, bool hasTarget, FrameworkElement? element, int haloCount)
        {
            Visible = visible;
            X = x;
            Y = y;
            HasTarget = hasTarget;
            Element = element;
            HaloCount = haloCount;
        }

        /// <summary>Курсор показан.</summary>
        public bool Visible { get; }

        /// <summary>Координата курсора, пиксели окна.</summary>
        public double X { get; }

        /// <summary>Координата курсора, пиксели окна.</summary>
        public double Y { get; }

        /// <summary>Под курсором выбранная цель.</summary>
        public bool HasTarget { get; }

        /// <summary>Выбранный элемент или null.</summary>
        public FrameworkElement? Element { get; }

        /// <summary>Число ореолов целей.</summary>
        public int HaloCount { get; }
    }

    /// <summary>
    /// Строки журнала о курсоре и голове (T111f2a, T110ai1): по принципу владельца слоя жестов
    /// (specs/player/trial-architecture.md, принципы 2 и 3) строки о курсоре, голове и наведении
    /// пишет сам слой. Часть курсора и строка состояния курсора, строка головы и размах головы
    /// между тактами sensor, значение наблюдателя hover. Вынесено из GestureController при
    /// дроблении файла (T111f8, задача T111f8sk3).
    /// </summary>
    internal sealed class GestureJournalState
    {
        // размер окна последних вызовов Step (T111f2a): доли окна в строках журнала
        private double lastStepWidth;
        private double lastStepHeight;

        // углы головы позы, поданной в Step на этом тике (T111f2a из окна, T110ai1): запоминаются
        // в начале Step — обработчики жестов зовутся из Step и читают их в журнале; NaN — углов нет
        private double journalHeadYawDeg = double.NaN;
        private double journalHeadPitchDeg = double.NaN;

        // размах углов головы между написанными тактами sensor (T110ai1): копится по пробам тиков,
        // когда человек виден (LastPointing с PersonVisible); сбрасывается, когда Heartbeat
        // вернул true (строка написана)
        private double hbHeadPitchMin = double.PositiveInfinity;
        private double hbHeadPitchMax = double.NegativeInfinity;
        private double hbHeadYawMin = double.PositiveInfinity;
        private double hbHeadYawMax = double.NegativeInfinity;
        private int hbHeadAngleFrames;   // кадры с человеком и углами лица
        private int hbHeadNoAngleFrames; // кадры с человеком без углов лица

        // проба головы тика (правка первого контура T110ai1, T111f2a): ставится только реальным
        // Step — на тиках без Step (жесты выключены, заморожены, Reset) размах не копится
        private bool journalHeadTickSet;
        private bool journalHeadTickPersonVisible;
        private double journalHeadTickYawDeg = double.NaN;
        private double journalHeadTickPitchDeg = double.NaN;

        /// <summary>Размер окна последнего вызова Step (T111f2a): доли окна в строках журнала.</summary>
        public void RememberStepSize(double width, double height)
        {
            lastStepWidth = width;
            lastStepHeight = height;
        }

        /// <summary>Запомнить углы головы позы перед кадром трекера (T110ai1, T111f2a):
        /// обработчики жестов зовутся из Step и читают их через HeadPart.</summary>
        public void RememberPose(ReconstructedPose? pose)
        {
            journalHeadYawDeg = pose?.HeadYawDeg ?? double.NaN;
            journalHeadPitchDeg = pose?.HeadPitchDeg ?? double.NaN;
        }

        /// <summary>Проба головы тика для такта sensor (правка первого контура T110ai1, T111f2a):
        /// ставится в Step после кадра трекера — человек виден по LastPointing этого Step, углы —
        /// запомненные RememberPose позы, поданной в Step. Потребляется WriteSensorLine:
        /// на тиках без Step размах не копится.</summary>
        public void SampleHeadTick(bool personVisible)
        {
            journalHeadTickSet = true;
            journalHeadTickPersonVisible = personVisible;
            journalHeadTickYawDeg = journalHeadYawDeg;
            journalHeadTickPitchDeg = journalHeadPitchDeg;
        }

        /// <summary>Строка такта sensor (T111f2a, T110ad2, T110ai1): вступление от окна
        /// (baseDetails — «кадров/с …, людей N»), часть курсора и часть головы добавляет
        /// владелец; журналу отдаётся Heartbeat — sensor не чаще раза в секунду. Накопитель
        /// размаха сбрасывается, только если строка написана (Heartbeat вернул true);
        /// журнала нет — ничего не делает.</summary>
        public void WriteSensorLine(SessionJournal? journal, string baseDetails, CursorJournalSnapshot cursor)
        {
            if (journal == null)
            {
                return;
            }

            // размах головы между написанными тактами (T110ai1): только из пробы тика — тика,
            // где Step реально вызван, по человеку этого Step
            if (journalHeadTickSet && journalHeadTickPersonVisible)
            {
                if (!double.IsNaN(journalHeadTickPitchDeg) && !double.IsNaN(journalHeadTickYawDeg))
                {
                    hbHeadPitchMin = Math.Min(hbHeadPitchMin, journalHeadTickPitchDeg);
                    hbHeadPitchMax = Math.Max(hbHeadPitchMax, journalHeadTickPitchDeg);
                    hbHeadYawMin = Math.Min(hbHeadYawMin, journalHeadTickYawDeg);
                    hbHeadYawMax = Math.Max(hbHeadYawMax, journalHeadTickYawDeg);
                    hbHeadAngleFrames++;
                }
                else
                {
                    hbHeadNoAngleFrames++;
                }
            }

            journalHeadTickSet = false; // проба потреблена: до следующего Step размах не копится (T111f2a)
            var written = journal.Heartbeat(baseDetails + CursorPart(cursor) + HeadRangePart());
            if (written)
            {
                hbHeadPitchMin = double.PositiveInfinity;
                hbHeadPitchMax = double.NegativeInfinity;
                hbHeadYawMin = double.PositiveInfinity;
                hbHeadYawMax = double.NegativeInfinity;
                hbHeadAngleFrames = 0;
                hbHeadNoAngleFrames = 0;
            }
        }

        /// <summary>Часть курсора такта sensor (T110ai1): видимый курсор — доли окна и пиксели,
        /// цель под курсором или «цели нет»; скрытый — часть опущена. Размер окна — параметры
        /// width и height последнего вызова Step (T111f2a).</summary>
        public string CursorPart(CursorJournalSnapshot cursor)
        {
            var inv = CultureInfo.InvariantCulture;
            return cursor.Visible
                ? " курсор " + (cursor.X / Math.Max(1.0, lastStepWidth)).ToString("0.000", inv)
                    + "," + (cursor.Y / Math.Max(1.0, lastStepHeight)).ToString("0.000", inv)
                    + ", пикс " + Math.Round(cursor.X).ToString("0", inv)
                    + "," + Math.Round(cursor.Y).ToString("0", inv)
                    + (cursor.HasTarget ? ", цель " + ElementLabels.Label(cursor.Element!) : ", цели нет")
                : string.Empty;
        }

        /// <summary>Часть головы такта sensor (T110ai1): размах наклона и поворота за секунду
        /// по кадрам с человеком; были и кадры без углов — «, без углов K кадров»; только кадры
        /// без углов — «положение головы»; кадров с человеком не было — часть опущена.</summary>
        public string HeadRangePart()
        {
            var inv = CultureInfo.InvariantCulture;
            if (hbHeadAngleFrames > 0)
            {
                return ", голова: углы лица, наклон " + hbHeadPitchMin.ToString("0.0", inv)
                    + "…" + hbHeadPitchMax.ToString("0.0", inv)
                    + ", поворот " + hbHeadYawMin.ToString("0.0", inv)
                    + "…" + hbHeadYawMax.ToString("0.0", inv)
                    + (hbHeadNoAngleFrames > 0
                        ? ", без углов " + hbHeadNoAngleFrames.ToString(inv) + " кадров"
                        : string.Empty);
            }

            return hbHeadNoAngleFrames > 0 ? ", голова: положение головы, углов лица нет" : string.Empty;
        }

        /// <summary>Строка состояния курсора для строк журнала (T110ai1, контракт «Окно», T111f2a):
        /// показан — пиксели и доли окна, цель под курсором или «цели нет», число целей;
        /// скрыт — «курсор скрыт, целей 0».</summary>
        public string CursorLine(CursorJournalSnapshot cursor)
        {
            var inv = CultureInfo.InvariantCulture;
            if (!cursor.Visible)
            {
                return "курсор скрыт, целей 0";
            }

            return "курсор " + Math.Round(cursor.X).ToString("0", inv)
                + " пикс, " + Math.Round(cursor.Y).ToString("0", inv) + " пикс ("
                + (cursor.X / Math.Max(1.0, lastStepWidth)).ToString("0.000", inv) + "; "
                + (cursor.Y / Math.Max(1.0, lastStepHeight)).ToString("0.000", inv) + "), "
                + (cursor.HasTarget ? "цель " + ElementLabels.Label(cursor.Element!) : "цели нет")
                + ", целей " + cursor.HaloCount.ToString(inv);
        }

        /// <summary>Голова для строк журнала (T110ai1, T111f2a): углы позы, поданной в Step
        /// на этом тике; один знак, инвариантная культура; углов в позе нет — «голова: углов нет».</summary>
        public string HeadPart()
        {
            if (double.IsNaN(journalHeadYawDeg) || double.IsNaN(journalHeadPitchDeg))
            {
                return "голова: углов нет";
            }

            var inv = CultureInfo.InvariantCulture;
            return "голова наклон " + journalHeadPitchDeg.ToString("0.0", inv)
                + "°, поворот " + journalHeadYawDeg.ToString("0.0", inv) + "°";
        }

        /// <summary>Значение наблюдателя hover (T110ai1, T111f2a): подпись выбранной цели,
        /// иначе «нет»; причина строк наведения — «курсор жеста», поэтому Unexplained их не считает.</summary>
        public string HoverValue(bool hasTarget, FrameworkElement? element)
        {
            return hasTarget ? ElementLabels.Label(element!) : "нет";
        }
    }
}
