namespace DanceLab.Core.Play
{
    // T111f8sa2: вынесено из PlayerPicker.cs без изменений кода (тип Slot -> PickerSlot,
    // ClearSlot стал методом Clear).

    /// <summary>Состояние одного слота — игрока или второго игрока.</summary>
    internal sealed class PickerSlot
    {
        /// <summary>Идентификатор человека слота; пуст — слота нет (потерян или ещё не найден).</summary>
        public int? Id;

        /// <summary>Слот был и потерян: игра ждёт.</summary>
        public bool Lost;

        /// <summary>Время последнего кадра, где человек слота был виден.</summary>
        public double LastSeenSec;

        /// <summary>Последнее место человека слота (по последнему кадру, где он был виден).</summary>
        public PersonAt Place;

        /// <summary>Место уже видено (есть с чем сравнивать высоту).</summary>
        public bool HasPlace;

        /// <summary>С какого времени человека нет; якорь допуска на потерю.</summary>
        public double? MissingSince;

        /// <summary>Очистка слота; место остаётся — по нему сравнивается рост новичка.</summary>
        public void Clear()
        {
            Id = null;
            Lost = false;
            MissingSince = null;
        }
    }
}
