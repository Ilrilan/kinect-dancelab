using System.Collections.Generic;
using DanceLab.Core.Profiles;

namespace DanceLab.Core.Play
{
    // T111f8sa2: изолированные части логики вынесены в BuildMatcher (совпадение сложения),
    // PickerSlot (состояние слота), SlotKeeper (удержание и потеря), EntranceSelector
    // (выбор на входе), NewcomerWatcher (новичок), FrameOps (помощники кадра), PersonAt.
    // Здесь остались константы (публичная поверхность), свойства и дирижирование.

    /// <summary>
    /// Выбор игрока — единственный владелец решения, кто игрок, кто второй, потеряны ли они
    /// и не стоит ли в центре новичок (specs/player/trial-scene-players.md, «Ядро»).
    /// Чистый класс: без окна, устройств, файлов и событий; время входит аргументом. Кадры
    /// подаются по одному через Update. Известные сложения (ноль, один или два набора
    /// мерок) задаёт игра методом SetKnownBuilds после выбора профилей и ритуала. Когда
    /// сложения заданы, игрок и второй игрок опознаются только по совпадению мерок:
    /// медиана валидных мерок человека за BuildCompareSec против известного сложения,
    /// ProfileMatcher.Similarity не меньше PlayerBuildMatchAt (кто узнан на входе, тот
    /// и совпал в игре); не совпавшие люди игрой не замечаются, где бы ни стояли. Каждый
    /// держится, пока он в кадре; пропуск не дольше PlayerLostSec ничего не меняет; дольше —
    /// потеря (PlayerLost / DuoLost), игра ждёт вернувшегося совпавшего. Пока игрока нет,
    /// человек, не совпадающий со сложениями, стоящий в центре зоны (|X| не больше
    /// CenterHalfWidthM) дольше NewcomerSec, — новичок (NewcomerId), игра возвращает его
    /// в начало. Когда сложения не заданы (вход, ритуал): игрок — ближайший к сенсору
    /// человек в зоне (|X| не больше ZoneHalfWidthM), непрерывно PlayerEnterSec; держится,
    /// пока в кадре; потерян — снова берёт ближайшего в зоне. Кандидат на второго — другой
    /// человек не дальше игрока чем на DuoMaxGapM по глубине, непрерывно DuoEnterSec.
    /// Время идёт вперёд по аргументу; если tSec меньше прошлого вызова (перемотка) —
    /// сброс наблюдений, равный Reset: известные сложения остаются, их меняет только
    /// SetKnownBuilds. Без этого перемотка незаметно перевела бы пикер на правило входа
    /// «ближайший в зоне», и посторонний мог бы стать игроком.
    /// </summary>
    public sealed class PlayerPicker
    {
        /// <summary>Свой не виден дольше этого времени — потерян, игра ждёт (с).</summary>
        public const double PlayerLostSec = 1.5;

        /// <summary>Половина ширины зоны входа по боковому смещению (м).</summary>
        public const double ZoneHalfWidthM = 0.80;

        /// <summary>Половина ширины центра зоны, где ищут новичка (м).</summary>
        public const double CenterHalfWidthM = 0.60;

        /// <summary>Сколько непрерывно стоять в центре, чтобы стать новичком (с).</summary>
        public const double NewcomerSec = 5.0;

        /// <summary>Насколько ниже последнего места ещё считается стоящим (м).</summary>
        public const double PlayerStandTolM = 0.25;

        /// <summary>Окно валидных мерок человека для сравнения со сложением (с).</summary>
        public const double BuildCompareSec = 1.0;

        /// <summary>Сходство мерок со сложением, с которого человек совпал: то же число,
        /// что ProfileMatcher.KnownAt — кто узнан на входе, тот и совпал в игре.</summary>
        public const double PlayerBuildMatchAt = ProfileMatcher.KnownAt;

        /// <summary>Сколько непрерывно нужно стоять в зоне на входе, чтобы стать игроком (с).</summary>
        public const double PlayerEnterSec = 2.0;

        /// <summary>Насколько по глубине кандидат на второго может отставать от игрока (м).</summary>
        public const double DuoMaxGapM = 0.8;

        /// <summary>Сколько непрерывно нужно стоять рядом, чтобы стать кандидатом на второго (с).</summary>
        public const double DuoEnterSec = 1.0;

        private readonly PickerSlot _player = new PickerSlot();
        private readonly PickerSlot _duo = new PickerSlot();

        // Окна мерок и известные сложения; Reset и перемотка их сложения не трогают.
        private readonly BuildMatcher _builds = new BuildMatcher();

        private readonly SlotKeeper _keeper;
        private readonly EntranceSelector _entrance = new EntranceSelector();
        private readonly NewcomerWatcher _newcomer;

        private double _lastTSec;
        private bool _hasTime;

        /// <summary>Хранители слота и новичка смотрят окна мерок через общий BuildMatcher.</summary>
        public PlayerPicker()
        {
            _keeper = new SlotKeeper(_builds);
            _newcomer = new NewcomerWatcher(_builds);
        }

        /// <summary>Игрок; пуст — игрока нет (на входе ещё не выбран или потерян).</summary>
        public int? PlayerId => _player.Id;

        /// <summary>Второй игрок (сложения заданы) или кандидат на второго (вход); пуст — нет.</summary>
        public int? DuoId => _duo.Id;

        /// <summary>Сложения заданы, а игрока нет дольше PlayerLostSec: игра ждёт.</summary>
        public bool PlayerLost => _player.Lost;

        /// <summary>То же для второго игрока (при двух сложениях).</summary>
        public bool DuoLost => _duo.Lost;

        /// <summary>Новичок в центре зоны, пока игрока нет; пуст — новичка нет.</summary>
        public int? NewcomerId => _newcomer.NewcomerId;

        /// <summary>Игра задаёт известные сложения (мерки Reference выбранных профилей):
        /// ноль (вход), одно (играет один) или два (вдвоём); вызывается после выбора
        /// профилей и ритуала «три счёта».</summary>
        public void SetKnownBuilds(IReadOnlyList<BodyMeasures> builds)
        {
            _builds.SetKnownBuilds(builds);

            // Новые сложения: слоты пересобираются по совпадению, счёты и новичок обнуляются.
            _player.Clear();
            _duo.Clear();
            _entrance.Reset();
            _newcomer.Reset();
        }

        /// <summary>Сброс наблюдений: слоты игрока и второго, счёты входа, новичок и окна
        /// мерок обнулены. Известные сложения остаются — их меняет только SetKnownBuilds;
        /// перемотка времени внутри Update делает то же, что Reset.</summary>
        public void Reset()
        {
            _player.Clear();
            _duo.Clear();
            _entrance.Reset();
            _newcomer.Reset();
            _builds.Reset();
            _hasTime = false;
        }

        /// <summary>Один кадр: люди кадра с временем tSec (секунды, вперёд).</summary>
        public void Update(double tSec, IReadOnlyList<PersonAt> people)
        {
            if (_hasTime && tSec < _lastTSec)
            {
                // Перемотка: время пошло назад — полный сброс, кадр идёт как первый.
                Reset();
            }

            _hasTime = true;
            _lastTSec = tSec;

            var frame = FrameOps.DistinctById(people);
            _builds.Update(tSec, frame);

            if (_builds.BuildCount > 0)
            {
                _keeper.Update(tSec, frame, _player, 0, _duo.Id);
                _keeper.Update(tSec, frame, _duo, 1, _player.Id);
            }
            else
            {
                _entrance.Update(tSec, frame, _player, _duo);
            }

            _newcomer.Update(tSec, frame, _player, _duo);
        }
    }
}
