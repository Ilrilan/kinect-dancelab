// T111f8p (T111f8, specs/player/architecture.md): контракт IAttemptClock фичи попытки — вынесен из AttemptFeature.cs слово в слово.

namespace DanceLab.Player
{
    /// <summary>Часы трека окна (реализация StopwatchLike под интерфейсом IMusicClock): ровно те члены,
    /// которые перенесённый код зовёт (замер T111f5b2: SetRate у musicTailClock — 3, Restart
    /// у fallbackClock — 2; образец IRecordCardClock). Окно отдаёт адаптеры над часами состояния
    /// (MainWindow.Play.cs), конкретный тип часов фиче не виден.</summary>
    internal interface IAttemptClock
    {
        /// <summary>Сменить коэффициент скорости часов без скачка времени.</summary>
        void SetRate(double rate);

        /// <summary>Часы с нуля.</summary>
        void Restart();
    }
}
