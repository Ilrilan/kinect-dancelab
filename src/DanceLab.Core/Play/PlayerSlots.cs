using System;
using System.Collections.Generic;

namespace DanceLab.Core.Play
{
    /// <summary>Сторона игрового места (specs/player/trial-duel.md, раздел Contract 1): левое или правое.</summary>
    public enum PlayerSide
    {
        /// <summary>Левое место: зона слева на экране.</summary>
        Left,

        /// <summary>Правое место: зона справа на экране.</summary>
        Right,
    }

    /// <summary>Тело кадра (specs/player/trial-duel.md, раздел Contract 1): человек с постоянным идентификатором трекера.</summary>
    public sealed class BodySpot
    {
        public BodySpot(int id, double x, double z)
        {
            Id = id;
            X = x;
            Z = z;
        }

        /// <summary>Постоянный идентификатор тела от сенсора, живёт между кадрами, пока тело трекается.</summary>
        public int Id { get; }

        /// <summary>Положение по горизонтали в зеркальном виде, метры: меньше — левее на экране.</summary>
        public double X { get; }

        /// <summary>Расстояние до сенсора, метры.</summary>
        public double Z { get; }
    }

    /// <summary>Состояние одного места после кадра (specs/player/trial-duel.md, раздел Contract 1).</summary>
    public sealed class SlotView
    {
        /// <summary>Пустое место: тела нет, координаты NaN.</summary>
        public static SlotView Empty(PlayerSide side)
        {
            return new SlotView(side, null, double.NaN, double.NaN, null);
        }

        public SlotView(PlayerSide side, int? id, double x, double z, double? emptySinceSec)
        {
            Side = side;
            Id = id;
            X = x;
            Z = z;
            EmptySinceSec = emptySinceSec;
        }

        /// <summary>Сторона места.</summary>
        public PlayerSide Side { get; }

        /// <summary>Идентификатор тела места; null — место пустое.</summary>
        public int? Id { get; }

        /// <summary>Положение тела по горизонтали в зеркальном виде, метры; NaN, если место пустое.</summary>
        public double X { get; }

        /// <summary>Расстояние тела до сенсора, метры; NaN, если место пустое.</summary>
        public double Z { get; }

        /// <summary>Время кадра (секунды), с которого место пустое; null, если место занято.</summary>
        public double? EmptySinceSec { get; }

        /// <summary>Место занято телом.</summary>
        public bool IsOccupied => Id != null;
    }

    /// <summary>
    /// Раскладка тел кадра по двум местам — левому и правому (specs/player/trial-duel.md,
    /// раздел Contract 1, «Крепление игроков за местами», вариант A). Места закреплены
    /// за идентификаторами тел: занятое место держит тело своего идентификатора, каким бы
    /// ни стало его положение; пустое место берёт свободное тело своей стороны; когда оба
    /// места пустые и тел два и больше, берутся два ближайших по Z. Экран как зеркало:
    /// X меньше — левее на экране. Кадры подаются по одному через Update.
    /// </summary>
    public sealed class PlayerSlots
    {
        private SlotView[] _slots =
        {
            SlotView.Empty(PlayerSide.Left),
            SlotView.Empty(PlayerSide.Right),
        };

        /// <summary>Состояние мест после последнего кадра (левое, правое); до первого кадра оба места пустые.</summary>
        public IReadOnlyList<SlotView> Slots => _slots;

        /// <summary>
        /// Один кадр: раскладывает тела по местам и запоминает результат до следующего кадра.
        /// Повторяющийся идентификатор во входе берётся первым вхождением.
        /// </summary>
        public IReadOnlyList<SlotView> Update(IReadOnlyList<BodySpot> bodies, double nowSec)
        {
            // Правило 4: повторяющийся Id во входе — первое вхождение.
            var frame = new List<BodySpot>();
            var seen = new HashSet<int>();
            for (var i = 0; i < bodies.Count; i++)
            {
                var body = bodies[i];
                if (body != null && seen.Add(body.Id))
                {
                    frame.Add(body);
                }
            }

            // Правило 1: каждое занятое место держит тело своего идентификатора, каким бы
            // ни стало его положение; тела нет — место пустеет с этого кадра (правило
            // «с которого место пустое» держится, пока место пустое).
            var leftBody = TakeBody(frame, _slots[0].Id);
            var rightBody = TakeBody(frame, _slots[1].Id);

            var leftEmptySince = leftBody == null ? (_slots[0].EmptySinceSec ?? nowSec) : (double?)null;
            var rightEmptySince = rightBody == null ? (_slots[1].EmptySinceSec ?? nowSec) : (double?)null;

            // Свободные тела: не занятые другим местом.
            var free = new List<BodySpot>();
            for (var i = 0; i < frame.Count; i++)
            {
                var body = frame[i];
                if (leftBody == null || body.Id != leftBody.Id)
                {
                    if (rightBody == null || body.Id != rightBody.Id)
                    {
                        free.Add(body);
                    }
                }
            }

            if (leftBody == null || rightBody == null)
            {
                // Правило 3: оба места пустые и тел два и больше — два ближайших по Z,
                // левым становится тело с меньшим X (при равенстве — меньший Id).
                if (leftBody == null && rightBody == null && free.Count >= 2)
                {
                    free.Sort(CompareByZThenId);
                    var first = free[0];
                    var second = free[1];
                    if (IsBefore(first, second))
                    {
                        leftBody = first;
                        rightBody = second;
                    }
                    else
                    {
                        leftBody = second;
                        rightBody = first;
                    }

                    leftEmptySince = null;
                    rightEmptySince = null;
                }
                else
                {
                    // Правило 2: пустое место берёт свободное тело своей стороны; при одном
                    // свободном теле и двух пустых местах левое место разбирается первым.
                    if (leftBody == null)
                    {
                        // Для левого: наименьший X среди тел левее тела правого места
                        // (если правое пусто — среди тел с X меньше нуля).
                        var bound = rightBody != null ? rightBody.X : 0.0;
                        leftBody = PickForLeft(free, bound);
                        if (leftBody != null)
                        {
                            leftEmptySince = null;
                        }
                    }

                    if (rightBody == null)
                    {
                        // Для правого — зеркально: наибольший X среди тел правее тела
                        // левого места (если левое пусто — среди тел с X больше нуля).
                        var bound = leftBody != null ? leftBody.X : 0.0;
                        rightBody = PickForRight(free, bound);
                        if (rightBody != null)
                        {
                            rightEmptySince = null;
                        }
                    }
                }
            }

            _slots = new[]
            {
                ViewOf(PlayerSide.Left, leftBody, leftEmptySince),
                ViewOf(PlayerSide.Right, rightBody, rightEmptySince),
            };
            return _slots;
        }

        /// <summary>Тело кадра с данным идентификатором или null.</summary>
        private static BodySpot? TakeBody(List<BodySpot> frame, int? id)
        {
            if (id == null)
            {
                return null;
            }

            for (var i = 0; i < frame.Count; i++)
            {
                if (frame[i].Id == id.Value)
                {
                    return frame[i];
                }
            }

            return null;
        }

        /// <summary>Для левого места: тело с наименьшим X (при равенстве — меньший Id) среди тел левее bound.</summary>
        private static BodySpot? PickForLeft(List<BodySpot> bodies, double bound)
        {
            BodySpot? best = null;
            for (var i = 0; i < bodies.Count; i++)
            {
                var body = bodies[i];
                if (body.X < bound && (best == null || IsBefore(body, best)))
                {
                    best = body;
                }
            }

            return best;
        }

        /// <summary>Для правого места: тело с наибольшим X (при равенстве — меньший Id) среди тел правее bound.</summary>
        private static BodySpot? PickForRight(List<BodySpot> bodies, double bound)
        {
            BodySpot? best = null;
            for (var i = 0; i < bodies.Count; i++)
            {
                var body = bodies[i];
                if (body.X > bound && (best == null || IsAfter(body, best)))
                {
                    best = body;
                }
            }

            return best;
        }

        /// <summary>Первый должен попасть на левое место: меньший X, при равенстве — меньший Id.</summary>
        private static bool IsBefore(BodySpot a, BodySpot b)
        {
            return a.X < b.X || (a.X == b.X && a.Id < b.Id);
        }

        /// <summary>Первый должен попасть на правое место: больший X, при равенстве — меньший Id.</summary>
        private static bool IsAfter(BodySpot a, BodySpot b)
        {
            return a.X > b.X || (a.X == b.X && a.Id < b.Id);
        }

        /// <summary>Порядок выбора двух ближайших к сенсору: Z по возрастанию, при равенстве — меньший Id.</summary>
        private static int CompareByZThenId(BodySpot a, BodySpot b)
        {
            if (a.Z != b.Z)
            {
                return a.Z < b.Z ? -1 : 1;
            }

            return a.Id.CompareTo(b.Id);
        }

        /// <summary>Состояние места из тела кадра; тела нет — пустое место с временем потери.</summary>
        private static SlotView ViewOf(PlayerSide side, BodySpot? body, double? emptySinceSec)
        {
            return body == null
                ? new SlotView(side, null, double.NaN, double.NaN, emptySinceSec)
                : new SlotView(side, body.Id, body.X, body.Z, null);
        }
    }
}
