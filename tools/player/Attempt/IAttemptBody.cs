// T111f8p (T111f8, specs/player/architecture.md): контракт IAttemptBody фичи попытки — вынесен из AttemptFeature.cs слово в слово.

using DanceLab.Core.Canonical;

namespace DanceLab.Player
{
    /// <summary>Личное состояние человека (UserBody — закрытый вложенный тип окна): ровно те члены,
    /// которые перенесённый код читает и пишет (замер поиском T111f5b2, таблица в отчёте задачи;
    /// калибровка тела — одним членом Calibration, T111f8i). Окно отдаёт адаптер над вложенным
    /// классом (MainWindow.Play.cs).</summary>
    internal interface IAttemptBody
    {
        /// <summary>Разворот направления взгляда живой позы (S39): состояние через кадры; Reset при
        /// рестарте с нуля и при пропаже пользователя (новое появление — направление заново);
        /// соло — разворот из soloBody, у игрока пары свой (T107d).</summary>
        HeadingUnwrapper Heading { get; }

        /// <summary>Сущность «калибровка тела» (S61, T111f8i): буферы длин, готовность, длина ноги,
        /// словарь длин — внутри типа; применение результата (призрак в соло) — во фиче.</summary>
        BodyCalibration Calibration { get; }
        AttemptScorer? Scorer { get; set; }
        AttemptScore? LastScore { get; set; }
        double LastScoredT { get; set; }

        /// <summary>Попытка в ходу (history, раздел 2): фича поднимает и закрывает, чтение —
        /// операции IAttemptActions (T112a4-a).</summary>
        bool AttemptOpen { get; set; }

        double CoverageSum { get; set; }
        int CoverageCount { get; set; }

        /// <summary>Кадр последнего тика кода игрока: его же кормится распознавание позы остановки.</summary>
        CanonicalFrame? LastFrame { get; set; }
    }
}
