// INextUpAdvisorHost — поверхность окна для советника следующей записи: члены окна,
// которые NextUpAdvisor зовёт (T112a4-c); реализует MainWindow явными реализациями
// (MainWindow.Advisor.cs).
using System;

namespace DanceLab.Player
{
    /// <summary>Поверхность окна для советника следующей записи: признак автозапуска
    /// модели, клиент модели, выполнение действия в потоке интерфейса и отладка
    /// (NextUpAdvisor, T112a4-c); реализует MainWindow явными реализациями.</summary>
    internal interface INextUpAdvisorHost
    {
        /// <summary>Модель советов запускается сама только в обычной игре: в состояниях
        /// снимков и в регрессиях раздел отвечает шаблонной фразой (history, S12, T103d2b).</summary>
        bool AdvisorAutoEnabled { get; }

        /// <summary>Клиент локальной модели советов: запрос и применение ответа
        /// (history, раздел 5).</summary>
        AdvisorClient? Advisor { get; }

        /// <summary>Выполнить действие в потоке интерфейса окна (T112s-c6i): из потока
        /// интерфейса — прямой вызов, из другого потока — отложенный; планировщик остаётся
        /// у окна.</summary>
        void RunOnUi(Action action);

        /// <summary>Отладочная строка советчика в журнал окна.</summary>
        void SayDebug(string line);
    }
}
