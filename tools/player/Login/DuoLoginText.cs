// Login/DuoLoginText.cs — чистые вычисления входа вдвоём (T111f8k, specs/player/architecture.md,
// задача T111f8, перечень сущностей Features/LoginFeature.cs): строки мест, род занятия места,
// кнопки места, канонический кадр тела места, тела кадра для раскладки по местам. Тела
// перенесены из LoginFeature.cs слово в слово; отличия — имена полей и параметров (таблица
// в отчёте T111f8k). Показ панели и команды остаются во фиче (Features/LoginFeature.cs).
using System;
using System.Collections.Generic;
using System.Globalization;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.View;
using DuoSlotButtons = DanceLab.Player.DuoSlotButtons;

namespace DanceLab.Player
{
    /// <summary>Чистые вычисления входа вдвоём (duel, раздел 4, T107c2, T110aa): без вида
    /// и окна — состояние места считается от переданных данных (счёт окончен, закреплённый
    /// профиль, совпадение, последний вид места).</summary>
    internal static class DuoLoginText
    {
        /// <summary>Кнопки места по результату счёта (duel, раздел 4, T107c2): до конца счёта
        /// кнопок нет; с закреплённым или узнанным профилем — «Войти одному»; предложение —
        /// «Это я» и «Выбрать профиль»; без узнавания — «Выбрать профиль» и «Новый профиль».</summary>
        internal static DuoSlotButtons DuoSlotButtonsFor(bool finished, UserProfile? pinned, ProfileMatch match)
        {
            if (!finished)
            {
                return DuoSlotButtons.None;
            }

            if (pinned != null)
            {
                return DuoSlotButtons.Solo;
            }

            if (match.Profile == null)
            {
                return DuoSlotButtons.Choose;
            }

            return match.Similarity >= ProfileMatcher.KnownAt ? DuoSlotButtons.Solo : DuoSlotButtons.Confirm;
        }

        /// <summary>Вид места для правила ответов (T110aa): те же состояния, что у кнопок места
        /// (DuoSlotButtonsFor) — счёт, профиль, предложение, без совпадения.</summary>
        internal static DuoPlaceKind DuoPlaceKindFor(bool finished, UserProfile? pinned, ProfileMatch match)
        {
            if (!finished)
            {
                return DuoPlaceKind.Counting;
            }

            if (pinned != null)
            {
                return DuoPlaceKind.Profile;
            }

            if (match.Profile == null)
            {
                return DuoPlaceKind.NoMatch;
            }

            return match.Similarity >= ProfileMatcher.KnownAt ? DuoPlaceKind.Profile : DuoPlaceKind.Suggest;
        }

        /// <summary>Строка места входа вдвоём (duel, раздел 4, T107c, T107c2): «Слева:/Справа:»,
        /// далее состояние счёта и результат узнавания — имя профиля (закреплённого или узнанного),
        /// «похоже, вы Имя» или просьба выбрать. slot и poses — последние виды и позы мест (DuoLogin).</summary>
        internal static string DuoLineText(int side, RitualState state, bool finished, bool soloAsked,
            UserProfile? pinned, ProfileMatch match, SlotView slot,
            IReadOnlyDictionary<int, ReconstructedPose> poses)
        {
            var prefix = side == 0 ? "Слева: " : "Справа: ";
            if (finished)
            {
                // вопрос «войти одному?» показан в строке места (T110aa, S21): кивок этого места
                // входит одним, повторное покачивание снимает вопрос
                if (soloAsked)
                {
                    return prefix + "войти одному? Кивните — да, покачайте — нет";
                }

                if (pinned != null)
                {
                    return prefix + pinned.Name;
                }

                if (match.Profile == null)
                {
                    return prefix + "выберите профиль";
                }

                return match.Similarity >= ProfileMatcher.KnownAt
                    ? prefix + match.Profile.Name
                    : prefix + "похоже, вы " + match.Profile.Name;
            }

            ReconstructedPose? pose = null;
            if (slot.Id is int bodyId)
            {
                poses.TryGetValue(bodyId, out pose);
            }

            if (pose == null)
            {
                return prefix + "встаньте на место";
            }

            if (state.Phase == RitualPhase.Settle)
            {
                return prefix + (LoginRitualRule.LegsMissing(pose) ? "отойдите на шаг назад" : "повторяйте за призраком");
            }

            if (state.Count > 0)
            {
                return prefix + "счёт " + state.Count.ToString(CultureInfo.InvariantCulture) + " из 3";
            }

            return prefix + "повторяйте за призраком";
        }

        /// <summary>Поза тела места в каноническом виде для силуэта сцены (T107c); тела нет — null.</summary>
        internal static CanonicalFrame? SlotUserFrame(SlotView slot, Dictionary<int, ReconstructedPose> poses, double floor)
        {
            if (!(slot.Id is int bodyId) || !poses.TryGetValue(bodyId, out var pose))
            {
                return null;
            }

            try
            {
                return Canonicalizer.ToCanonical(pose, null, 0.85, floor);
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Тела кадра для PlayerSlots (specs/player/duel.md, раздел 4, T107c): единственное
        /// место окна со знаком горизонтали. X = -Topology.ScreenXSign(trackerId) * x корня — игра
        /// рисует вид от сенсора без зеркала, так что игрок, стоящий слева от напарника, если
        /// смотреть на экран, даёт X меньше; Z — расстояние корня от сенсора.
        /// </summary>
        internal static List<BodySpot> CollectBodySpots(SkeletonFrame frame, string trackerId)
        {
            var rootJoint = Topology.Root(trackerId);
            var sign = Topology.ScreenXSign(trackerId);
            var spots = new List<BodySpot>(frame.Users.Count);
            foreach (var u in frame.Users)
            {
                foreach (var j in u.Joints)
                {
                    if (j.Name == rootJoint && !double.IsNaN(j.X) && !double.IsNaN(j.Z))
                    {
                        spots.Add(new BodySpot(u.Id, -sign * j.X, Math.Abs(j.Z)));
                        break;
                    }
                }
            }

            return spots;
        }

        /// <summary>Строка сходства для отладочного вывода: «сходство 0,87»; place — пустая строка (соло) или «слева » / «справа ».</summary>
        public static string SimilarityLine(string place, ProfileMatch match) =>
            "сходство " + place + match.Similarity.ToString("0.00", CultureInfo.InvariantCulture);

        /// <summary>Строка узнавания для журнала окна (T110ad2, контракт «Явные причины»): «узнавание: соло профиль … сходство … → узнан»;
        /// place — «соло», «слева», «справа»; решение узнавания — ProfileMatcher.IsKnown.</summary>
        public static string RecognitionLine(string place, ProfileMatch match) =>
            "узнавание: " + place + " профиль " + (match.Profile?.Name ?? "нет")
            + " сходство " + match.Similarity.ToString("0.00", CultureInfo.InvariantCulture)
            + " → " + (ProfileMatcher.IsKnown(match) ? "узнан" : "не узнан");

        public const string NoSensorHeading = "Сенсор не подключён";
        public const string NoSensorNote = "Выберите профиль, чтобы смотреть треки без оценки. Для оценки подключите сенсор и запустите окно заново";
        // пробел перед «оба» неразрывный (U+00A0): перенос не оставляет слово висеть (ux-login 5, T112z-e3-a)
        public const string DuoHeading = "Вход вдвоём: повторяйте за призраком\u00A0оба";
        public const string DuoDoneHeading = "Счёт окончен";
        public const string DuoTimedOutHeading = "Не получилось, повторим";
        public const string AnswerHint = "Отвечайте головой за своё место. Кивок — да: это вы, новый профиль, играть вдвоём. Покачивание — нет: выбрать профиль, спросить „войти одному“";

        /// <summary>Заголовок блока входа вдвоём: без сенсора причину называет сам экран (как в одиночном входе).</summary>
        public static string PanelHeading(bool noSensor) => noSensor ? NoSensorHeading : DuoHeading;

        /// <summary>Итоговый заголовок после счёта обоих мест (ux-login 5, бриф T112z-e3-a):
        /// по фазе, как в сольо-ветке (LoginBlockUpdater): таймаут хоть одного места —
        /// «Не получилось, повторим», иначе «Счёт окончен»; пока счёт идёт — заголовок
        /// про повторение за призраком. Итоговых формулировок нет в словаре
        /// specs/player/labels.md: тексты добавлены в код, строку словаря ведёт ведущий
        /// после слияния.</summary>
        public static string DuoFinalHeading(bool finished0, RitualPhase phase0, bool finished1, RitualPhase phase1)
        {
            if (!finished0 || !finished1)
            {
                return DuoHeading;
            }

            return phase0 == RitualPhase.TimedOut || phase1 == RitualPhase.TimedOut ? DuoTimedOutHeading : DuoDoneHeading;
        }

        /// <summary>Пояснение блока входа вдвоём: подсказка про ответ головой (T110aa, S25) — когда хоть одно место закончило счёт.</summary>
        public static string PanelNote(bool noSensor, bool anyFinished) => noSensor ? NoSensorNote : (anyFinished ? AnswerHint : string.Empty);

        /// <summary>Предложение входа по числу людей (duel, T110z1): null — ничего не менять (двое и больше, счёт не окончен,
        /// отказ уже был); иначе «Войти вдвоём» и вопрос. Отказ сбрасывается только при людях меньше двух — это решает фича.</summary>
        public static (bool JoinOffer, bool ConfirmOffer)? DuoOfferFor(int people, bool soloDone, bool declined, bool noRemeasure)
        {
            if (people < 2)
            {
                return (false, false); // вопрос и «Войти вдвоём» скрыты
            }

            if (soloDone)
            {
                return (true, false); // «Войти вдвоём» рядом с кнопками результата, вопрос не показывается (S1)
            }

            return declined ? null : (false, noRemeasure); // вопрос без самопереключения (T110z1)
        }
    }
}
