// T111f8p (T111f8, specs/player/trial-architecture.md): контракт IAttemptClock фичи попытки — вынесен из AttemptFeature.cs слово в слово.

namespace PlayerTrial
{
    /// <summary>Часы трека окна (StopwatchLike — закрытый вложенный тип окна): ровно те члены,
    /// которые перенесённый код зовёт (замер T111f5b2: SetRate у musicTailClock — 3, Restart
    /// у fallbackClock — 2; образец IRecordCardClock). Окно отдаёт адаптеры над вложенным классом
    /// (MainWindow.Play.cs), тип окна фиче не виден.</summary>
    internal interface IAttemptClock
    {
        /// <summary>Сменить коэффициент скорости часов без скачка времени.</summary>
        void SetRate(double rate);

        /// <summary>Часы с нуля.</summary>
        void Restart();
    }
}
