using System;
using System.Collections.Generic;

namespace DanceLab.Core.Play
{
    /// <summary>Вид места входа вдвоём (specs/player/trial-login-no-mouse-change.md, «Ядро»):
    /// Counting — счёт не окончен, Profile — узнан или за местом закреплён профиль,
    /// Suggest — предложение («похоже, вы»), NoMatch — без совпадения («выберите профиль»).</summary>
    public enum DuoPlaceKind
    {
        /// <summary>Счёт не окончен: место не отвечает.</summary>
        Counting,

        /// <summary>Профиль узнан или закреплён за местом.</summary>
        Profile,

        /// <summary>Предложение: «похоже, вы Имя».</summary>
        Suggest,

        /// <summary>Без совпадения: «выберите профиль».</summary>
        NoMatch,
    }

    /// <summary>Действие правила ответов входа вдвоём (specs/player/trial-login-no-mouse-change.md,
    /// «Ядро»); исполняется теми же методами окна, что и кнопки места.</summary>
    public enum DuoLoginActionKind
    {
        /// <summary>Действия нет.</summary>
        None,

        /// <summary>Начать игру вдвоём (кивок готового места, голос «да» при двух готовых).</summary>
        PlayDuo,

        /// <summary>Показать в строке места вопрос «войти одному?» (покачивание места с профилем).</summary>
        AskSolo,

        /// <summary>Войти одним этим игроком (кивок на вопросе «войти одному?», голос «да» при единственном вопросе).</summary>
        EnterSolo,

        /// <summary>«Это я»: предложенный профиль закрепляется за местом.</summary>
        AcceptSuggested,

        /// <summary>«Выбрать профиль»: экран профилей для места.</summary>
        ChooseProfile,

        /// <summary>«Новый профиль»: карточка создания для места.</summary>
        NewProfile,
    }

    /// <summary>Состояние одного места входа вдвоём: вид и флаг показанного вопроса
    /// «войти одному?» (specs/player/trial-login-no-mouse-change.md, «Ядро»).</summary>
    public sealed class DuoPlaceState
    {
        public DuoPlaceState(DuoPlaceKind kind, bool soloAsked)
        {
            Kind = kind;
            SoloAsked = soloAsked;
        }

        /// <summary>Вид места.</summary>
        public DuoPlaceKind Kind { get; }

        /// <summary>В строке места показан вопрос «войти одному?».</summary>
        public bool SoloAsked { get; }
    }

    /// <summary>Результат правила: действие и место (или пусто — действие общее или голос
    /// не нашёл однозначного адресата; None несёт место, когда вопрос «войти одному?»
    /// снимается у конкретного места).</summary>
    public sealed class DuoLoginAction
    {
        public DuoLoginAction(DuoLoginActionKind kind, PlayerSide? place)
        {
            Kind = kind;
            Place = place;
        }

        /// <summary>Вид действия.</summary>
        public DuoLoginActionKind Kind { get; }

        /// <summary>Место действия; пусто — действия нет или оно общее.</summary>
        public PlayerSide? Place { get; }
    }

    /// <summary>
    /// Правило ответов входа вдвоём — чистая функция без WPF и сенсора
    /// (specs/player/trial-login-no-mouse-change.md, «Ядро», S18-S23): каждый отвечает
    /// головой за своё место; голос «да» и «нет» действует только там, где ответ
    /// однозначен. Тест — на каждую строку таблицы (DuoLoginAnswersTests).
    /// </summary>
    public static class DuoLoginAnswers
    {
        /// <summary>
        /// Одно решение: <paramref name="places"/> — состояние обоих мест (левое, правое),
        /// <paramref name="place"/> — место ответившего или пусто (голос, ответ без места),
        /// <paramref name="yes"/> — «да» или «нет».
        /// </summary>
        public static DuoLoginAction Decide(IReadOnlyList<DuoPlaceState> places, PlayerSide? place, bool yes)
        {
            if (places.Count != 2)
            {
                return new DuoLoginAction(DuoLoginActionKind.None, null);
            }

            return place != null
                ? DecideOfPlace(places, place.Value, yes)
                : DecideOfVoice(places, yes);
        }

        /// <summary>Ответ места k (S18-S22): кивок и покачивание читаются у тела своего места.</summary>
        private static DuoLoginAction DecideOfPlace(IReadOnlyList<DuoPlaceState> places, PlayerSide place, bool yes)
        {
            var self = places[place == PlayerSide.Left ? 0 : 1];
            if (yes)
            {
                // Вопрос «войти одному?» отвечает раньше, чем «Играть вдвоём» (S22).
                if (self.SoloAsked)
                {
                    return new DuoLoginAction(DuoLoginActionKind.EnterSolo, place);
                }

                if (places[0].Kind == DuoPlaceKind.Profile && places[1].Kind == DuoPlaceKind.Profile)
                {
                    return new DuoLoginAction(DuoLoginActionKind.PlayDuo, null);
                }

                return self.Kind switch
                {
                    DuoPlaceKind.Suggest => new DuoLoginAction(DuoLoginActionKind.AcceptSuggested, place),
                    DuoPlaceKind.NoMatch => new DuoLoginAction(DuoLoginActionKind.NewProfile, place),
                    _ => new DuoLoginAction(DuoLoginActionKind.None, place),
                };
            }

            if (self.SoloAsked)
            {
                return new DuoLoginAction(DuoLoginActionKind.None, place); // вопрос снимается (S21)
            }

            return self.Kind switch
            {
                DuoPlaceKind.Profile => new DuoLoginAction(DuoLoginActionKind.AskSolo, place),
                DuoPlaceKind.Suggest => new DuoLoginAction(DuoLoginActionKind.ChooseProfile, place),
                DuoPlaceKind.NoMatch => new DuoLoginAction(DuoLoginActionKind.ChooseProfile, place),
                _ => new DuoLoginAction(DuoLoginActionKind.None, place),
            };
        }

        /// <summary>Ответ без места — голос «да» и «нет» (S23): действует только там, где ответ
        /// однозначен, иначе ничего не делает.</summary>
        private static DuoLoginAction DecideOfVoice(IReadOnlyList<DuoPlaceState> places, bool yes)
        {
            if (yes)
            {
                // Единственное место с вопросом «войти одному?», когда второе ещё не готово, —
                // входит одним; вопроса два или вопрос при готовом напарнике — голос молчит (S23).
                var asked = IndexIf(places, p => p.SoloAsked);
                var anyAsked = places[0].SoloAsked || places[1].SoloAsked;
                if (asked != null)
                {
                    var other = places[1 - asked.Value];
                    if (other.Kind != DuoPlaceKind.Profile)
                    {
                        return new DuoLoginAction(DuoLoginActionKind.EnterSolo, asked.Value == 0 ? PlayerSide.Left : PlayerSide.Right);
                    }

                    return new DuoLoginAction(DuoLoginActionKind.None, null);
                }

                // Два готовых места без вопроса — игра вдвоём.
                if (!anyAsked && places[0].Kind == DuoPlaceKind.Profile && places[1].Kind == DuoPlaceKind.Profile)
                {
                    return new DuoLoginAction(DuoLoginActionKind.PlayDuo, null);
                }

                // Единственное ждущее место («похоже, вы» или «выберите профиль») — как «да» этого места.
                var waiting = IndexIf(places, p => p.Kind == DuoPlaceKind.Suggest || p.Kind == DuoPlaceKind.NoMatch);
                if (waiting != null)
                {
                    var side = waiting.Value == 0 ? PlayerSide.Left : PlayerSide.Right;
                    return places[waiting.Value].Kind == DuoPlaceKind.Suggest
                        ? new DuoLoginAction(DuoLoginActionKind.AcceptSuggested, side)
                        : new DuoLoginAction(DuoLoginActionKind.NewProfile, side);
                }

                return new DuoLoginAction(DuoLoginActionKind.None, null);
            }

            // «Нет»: единственное закончившее счёт место — как «нет» этого места; закончены
            // оба или ни одного — голос молчит (S23).
            var finished = IndexIf(places, p => p.Kind != DuoPlaceKind.Counting);
            if (finished == null)
            {
                return new DuoLoginAction(DuoLoginActionKind.None, null);
            }

            var sideFinished = finished.Value == 0 ? PlayerSide.Left : PlayerSide.Right;
            var self = places[finished.Value];
            if (self.SoloAsked)
            {
                return new DuoLoginAction(DuoLoginActionKind.None, sideFinished); // «нет» снимает вопрос (S21)
            }

            return self.Kind switch
            {
                DuoPlaceKind.Profile => new DuoLoginAction(DuoLoginActionKind.AskSolo, sideFinished),
                DuoPlaceKind.Suggest => new DuoLoginAction(DuoLoginActionKind.ChooseProfile, sideFinished),
                DuoPlaceKind.NoMatch => new DuoLoginAction(DuoLoginActionKind.ChooseProfile, sideFinished),
                _ => new DuoLoginAction(DuoLoginActionKind.None, sideFinished),
            };
        }

        /// <summary>Единственный индекс места, удовлетворяющий условию; иначе — пусто.</summary>
        private static int? IndexIf(IReadOnlyList<DuoPlaceState> places, Func<DuoPlaceState, bool> match)
        {
            int? found = null;
            for (var i = 0; i < places.Count; i++)
            {
                if (!match(places[i]))
                {
                    continue;
                }

                if (found != null)
                {
                    return null; // таких мест два: ответ неоднозначен
                }

                found = i;
            }

            return found;
        }
    }
}
