// Features/GesturePosePicker.cs — выбор позы человека для жестов: ближайший к сенсору на
// вопросе «Играем вдвоём?», тело места на экранах профилей и создании, тело занятого места
// в игре вдвоём, человек пикера в одиночной игре; места для duo-ветки (пауза попытки или
// меню жестов) и часы мест меню. Сущность вынесена из MainWindow.Input.cs слово в слово
// (T111f8in2, specs/player/architecture.md, принцип 11); состояние окна сущность
// читает через узкую поверхность IGesturePoseHost. T112s-b11: пятна мест приходят фабрикой
// (шов вместо члена IGesturePoseHost), по умолчанию LoginFeature.CollectBodySpots.
using System;
using System.Collections.Generic;
using DanceLab.Capture;
using DanceLab.Core.Flow;
using DanceLab.Core.Play;
using DanceLab.Core.Reconstruction;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность окна для выбора позы жестов (T111f8in2): только члены,
    /// которые читают перенесённые тела (разведка facts-input-members, G1).</summary>
    internal interface IGesturePoseHost
    {
        /// <summary>Сессия сенсора: последний кадр и тело по идентификатору.</summary>
        PlayerSession? Session { get; }
        /// <summary>Экран до игры: вопрос «Играем вдвоём?» и ветка входа.</summary>
        PreGameScreen CurrentScreen { get; }
        /// <summary>На экране входа предложен ответ «Играем вдвоём?» (T110z1).</summary>
        bool LoginDuoConfirmOffer { get; }
        /// <summary>Вход вдвоём включён (T110aa).</summary>
        bool LoginDuoMode { get; }
        /// <summary>Место, ждущее выбор профиля на экране профилей: 0 — левое, 1 — правое.</summary>
        int? DuoSlotChoosing { get; }
        /// <summary>Место, ждущее новый профиль на карточке создания: 0 — левое, 1 — правое.</summary>
        int? DuoSlotCreating { get; }
        /// <summary>Места входа: тела экранов профилей для места.</summary>
        PlayerSlots LoginSlots { get; }
        /// <summary>Места попытки: пауза попытки вдвоём.</summary>
        PlayerSlots AttemptSlots { get; }
        /// <summary>Места меню жестов: экраны до трека.</summary>
        PlayerSlots GestureMenuSlots { get; }
        /// <summary>Игра вдвоём (T107f).</summary>
        bool Duo { get; }
        /// <summary>Идентификатор человека пикера (S131, T131b1).</summary>
        int? GesturePersonId { get; }
        /// <summary>Ступень окна: на Play места берутся из попытки.</summary>
        Stage Stage { get; }
        /// <summary>Ближайший к сенсору человек кадра (CapturePeople).</summary>
        int NearestUserId(SkeletonFrame frame, string trackerId);
    }

    /// <summary>Выбор позы человека для жестов (duel, S10, T107f; вход вдвоём и экраны
    /// профилей — T110aa; человек пикера — S131, T131b1): тело для тика жестов по состоянию
    /// входа и игры; места для duo-ветки ведёт здесь же счётчик часов меню.</summary>
    internal sealed class GesturePosePicker
    {
        private readonly IGesturePoseHost host;
        private readonly Func<SkeletonFrame, string, List<BodySpot>> collectBodySpots; // источник пятен мест: та же сигнатура, что LoginFeature.CollectBodySpots (T112s-b11)

        /// <summary>Часы мест жестов, секунды: монотонные, для EmptySinceSec мест меню.</summary>
        private double gestureMenuSec;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2); фабрика пятен
        /// не передана — пятна мест собирает LoginFeature.CollectBodySpots.</summary>
        public GesturePosePicker(IGesturePoseHost host, Func<SkeletonFrame, string, List<BodySpot>>? collectBodySpots = null)
        {
            this.host = host;
            this.collectBodySpots = collectBodySpots ?? LoginFeature.CollectBodySpots;
        }

        /// <summary>
        /// Поза для жестов (duel, S10, T107f). Экран входа с вопросом «Играем вдвоём?»
        /// (duel, T110z1, S15): ближайший к сенсору человек, и при двух и больше
        /// людях в кадре — ответ головой читается у того, кто ближе. Вход вдвоём
        /// (duel, T110aa, S18): null — кивок и покачивание мест ведут
        /// смотрители голов (StepRitualDuo), главный слой жестов головы не читает, двойной счёт
        /// повторил бы нажатие. Экраны профилей для места (duel, T110aa,
        /// S24): тело этого места, и при двух людях в кадре; тела места в кадре нет — null.
        /// Игра вдвоём (duel, S10, T107f): тело занятого места — левого, если оно занято,
        /// иначе правого; места идут через PlayerSlots.Update на тиках меню (пауза попытки —
        /// attemptSlots, его каждый тик ведёт UpdateLiveDuo; экраны до трека — gestureMenuSlots).
        /// Прочее (S131, T131b1): жесты читаются у человека пикера — поле gesturePersonId,
        /// его каждый тик пишет UpdatePlayerPicker (PlayerPicker.PlayerId); обе дороги (поток
        /// интерфейса и hold == false) читают одно поле. Нет сессии, кадра или человека: null.
        /// </summary>
        // hold: ложь — вызывающий не в потоке интерфейса; поле пишет только UpdatePlayerPicker, читается одинаково (T131b1)
        internal ReconstructedPose? NearestPoseForGestures(bool hold = true)
        {
            var s = host.Session;
            var frame = s?.Latest;
            if (s == null || frame == null || frame.Users.Count == 0)
            {
                return null;
            }

            // вопрос «Играем вдвоём?» (duel, T110z1, S15): ответ головой читается у
            // того, кто ближе к сенсору, — и при двух и больше людях в кадре
            if (host.CurrentScreen == PreGameScreen.Login && host.LoginDuoConfirmOffer)
            {
                var confirmUserId = host.NearestUserId(frame, s.TrackerId);
                return confirmUserId >= 0 && s.TryGetUser(confirmUserId, out var confirmPose, out _) ? confirmPose : null;
            }

            // вход вдвоём (T110aa, S18): главный слой жестов головы не читает — кивок и
            // покачивание мест ведут смотрители голов (StepRitualDuo), двойной счёт
            // повторил бы нажатие; курсора на входе всё равно нет (GestureRoot пуст)
            if (host.LoginDuoMode && host.DuoSlotChoosing == null && host.DuoSlotCreating == null)
            {
                return null;
            }

            // экраны профилей для места (T110aa, S24): курсор ведёт рука игрока этого места
            // и при двух людях в кадре; тела места в кадре нет — null
            if (host.DuoSlotChoosing != null || host.DuoSlotCreating != null)
            {
                var slot = (host.DuoSlotChoosing ?? host.DuoSlotCreating)!.Value;
                var slotBodyId = host.LoginSlots.Slots[slot].Id;
                return slotBodyId != null && s.TryGetUser(slotBodyId.Value, out var slotPose, out _) ? slotPose : null;
            }

            if (host.Duo && frame.Users.Count >= 2)
            {
                var duoBodyId = DuoGestureBody.IdFor(GestureDuoSlotViews());
                return duoBodyId != null && s.TryGetUser(duoBodyId.Value, out var duoPose, out _)
                    ? duoPose
                    : null;
            }

            // без duo: жесты читаются у человека пикера (S131, T131b1) — поле gesturePersonId
            // каждый тик пишет UpdatePlayerPicker (PlayerPicker.PlayerId); обе дороги (поток
            // интерфейса и hold == false) читают одно и то же значение поля
            var personId = host.GesturePersonId;
            return personId != null && s.TryGetUser(personId.Value, out var pose, out _) ? pose : null;
        }


        /// <summary>Места для выбора позы жестов при duo (S10, T107f): на паузе попытки — места
        /// attemptSlots (каждый тик ведёт UpdateLiveDuo, крепление попытки держится), на экранах
        /// до трека — тела кадра через gestureMenuSlots, тот же PlayerSlots.Update на тиках меню.</summary>
        internal IReadOnlyList<SlotView> GestureDuoSlotViews()
        {
            if (host.Stage == Stage.Play)
            {
                return host.AttemptSlots.Slots;
            }

            var s = host.Session!;
            var frame = s.Latest;
            gestureMenuSec += 1.0 / 30.0;
            return host.GestureMenuSlots.Update(frame != null ? collectBodySpots(frame, s.TrackerId) : new List<BodySpot>(), gestureMenuSec);
        }
    }
}
