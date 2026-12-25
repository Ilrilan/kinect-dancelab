using System;
using System.Collections.Generic;
using DanceLab.Core.Profiles;
using Xunit;

namespace DanceLab.Core.Tests
{
    public partial class AdvisorPromptsTests
    {
        /// <summary>Каталог фикстуры: два стиля с попытками и Чарльстон без попыток (для правила 5).</summary>
        internal static IReadOnlyList<DanceRef> Catalog()
        {
            return new List<DanceRef>
            {
                new DanceRef("b3", "LO", "Локинг", false, false, "3", 154.5, "Metallic Funk"),
                new DanceRef("a3", "LO", "Локинг", true, false, "3", 160.0, "Lock It Up"),
                new DanceRef("f1", "LO", "Локинг", false, true, "", 210.0, "Locking Grand Finale"),
                new DanceRef("f2", "LO", "Локинг", false, true, "", 205.0, "Locking Encore"),
                new DanceRef("c1", "CH", "Чарльстон", false, false, "1", 148.0, "Charleston Bounce"),
                new DanceRef("j1", "JB", "Джаз", false, false, "1", 132.0, "Jazz Roots")
            };
        }

        /// <summary>История фикстуры: локинг с ростом и освоенный полный танец, убывающий джаз, продвинутая сегодня.</summary>
        internal static IReadOnlyList<AttemptRecord> History()
        {
            return new List<AttemptRecord>
            {
                A("f1", DateTime.Now.AddDays(-16), 0.90),
                A("f1", DateTime.Now.AddDays(-15), 0.92),
                A("f1", DateTime.Now.AddDays(-14), 0.95),
                A("b3", DateTime.Now.AddDays(-7), 0.55),
                A("b3", DateTime.Now.AddDays(-5), 0.70),
                A("j1", DateTime.Now.AddDays(-4), 0.60),
                A("j1", DateTime.Now.AddDays(-3), 0.54),
                A("a3", DateTime.Now, 0.50)
            };
        }

        /// <summary>Оконченная попытка фикстуры; стиль и название берутся по seq.</summary>
        internal static AttemptRecord A(string seq, DateTime t, double total)
        {
            var style = seq == "c1" ? "CH" : seq == "j1" ? "JB" : "LO";
            var title = seq switch
            {
                "b3" => "Metallic Funk",
                "a3" => "Lock It Up",
                "f1" => "Locking Grand Finale",
                "f2" => "Locking Encore",
                "c1" => "Charleston Bounce",
                _ => "Jazz Roots"
            };
            return new AttemptRecord(t, seq, style, "basic", "3", title, total, 1, 0.8, 120.0, 1.0, true);
        }

        /// <summary>Пользовательский образец и названия вариантов фикстуры (общие для проверок ответа).</summary>
        internal static (string UserPrompt, IReadOnlyList<string> Names) Fixture()
        {
            var history = History();
            var catalog = Catalog();
            var summary = AttemptHistory.Summary(history);
            var picks = Recommendations.Build(history, catalog, DateTime.Now.Date);
            return (AdvisorPrompts.BuildUserPrompt(summary, history, picks, catalog), PickNames(picks, catalog));
        }

        /// <summary>Названия вариантов по каталогу в порядке списка.</summary>
        internal static IReadOnlyList<string> PickNames(IReadOnlyList<Recommendation> picks,
            IReadOnlyList<DanceRef> catalog)
        {
            var names = new List<string>();
            foreach (var pick in picks)
            {
                foreach (var dance in catalog)
                {
                    if (dance.Seq == pick.Seq)
                    {
                        names.Add(AdvisorPrompts.RecommendationName(dance));
                        break;
                    }
                }
            }

            return names;
        }
    }
}
