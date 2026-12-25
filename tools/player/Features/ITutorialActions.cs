// Features/ITutorialActions.cs — узкая поверхность фичи обучения для чужих фич: пора ли обучение и его открытие.
// Вынесена из TutorialFeature.cs, T111f8tf1, правило размеров файлов.
namespace DanceLab.Player
{
    /// <summary>Узкая поверхность фичи обучения для чужих фич (правило 9 шаблона выноса):
    /// пора ли обучение и его открытие. Реализует TutorialFeature; профили зовут
    /// ProfilesFeature (T111f5b3).</summary>
    internal interface ITutorialActions
    {
        /// <summary>Обучение ещё не пройдено и пора его показать (S80).</summary>
        bool TutorialDue();

        /// <summary>Открывает обучение (S80).</summary>
        void OpenTutorial();
    }
}
