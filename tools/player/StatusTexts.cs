// Текст строки состояния экранов до трека (T110y1b, словарь specs/player/labels.md) —
// чистая функция (образец: GestureHints). Вынесена из PreGameChrome.cs — задача T111f8l,
// правило о размерах файлов (specs/player/architecture.md, «Размеры и размещение»).

using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;

namespace DanceLab.Player
{
    /// <summary>Текст строки подсказки экранов до трека (T110y1b, T111f8l): на экранах рамки
    /// пустое значение показывает подсказку жестов (на главном меню — без «и назад»); особое
    /// сообщение экрана заменяет её, после сброса сообщения подсказка возвращается. Вне рамки
    /// (вход, жестов нет) пусто значит пусто. Чистая функция: состояние вида (текущий экран,
    /// шаг полной настройки, признак рамки, включённые способы подтверждения) — параметры,
    /// зовёт PreGameChrome.SetStatusLine.</summary>
    internal static class StatusTexts
    {
        /// <summary>Текст строки подсказки (T110y1b, словарь specs/player/labels.md):
        /// на экранах рамки пустое значение показывает подсказку жестов; особое сообщение
        /// экрана возвращается как есть. Вне рамки пусто значит пусто.</summary>
        internal static string Resolve(string text, PreGameScreen currentScreen,
            SceneSetupStep sceneSetupStep, bool bandFrame, ConfirmMethods confirmMethods)
        {
            // шаг показов полной настройки: целей жеста нет, курсор спрятан — пустая строка
            // не заменяется подсказкой жестов (правка первого контура T110y3f)
            if (currentScreen == PreGameScreen.SceneSetup && sceneSetupStep == SceneSetupStep.Points)
            {
                return text;
            }

            // шаг места полной настройки (S128, T110af3c, пункт 15 брифа): кивок и покачивание
            // ничего не делают, кнопок-целей для головы нет — вместо общей подсказки жестов
            // только слова про руку; непустое сообщение шага возвращается как есть
            if (currentScreen == PreGameScreen.SceneSetup && sceneSetupStep == SceneSetupStep.Place
                && string.IsNullOrEmpty(text))
            {
                return GestureHints.GestureHintArmOnly;
            }

            // «Истории» и «Что потренировать» (ux-profiles 2, бриф T112z-e3-a): подпись экрана
            // и подсказка ввода показываются вместе, в двух строках
            if ((currentScreen == PreGameScreen.History || currentScreen == PreGameScreen.NextUp)
                && !string.IsNullOrEmpty(text))
            {
                return text + "\n" + GestureHints.HintTextFor(currentScreen, confirmMethods);
            }

            // «Мерки» (ux-profiles 2, бриф T112z-e3-a, S147): кнопок в поле нет, слова про
            // кнопку и кивок не показываются, остаётся покачивание
            if (currentScreen == PreGameScreen.Measures && string.IsNullOrEmpty(text))
            {
                return GestureHints.GestureHintShakeOnly(confirmMethods.Shake);
            }

            if (!bandFrame || !string.IsNullOrEmpty(text))
            {
                return text;
            }

            return GestureHints.HintTextFor(currentScreen, confirmMethods); // подсказка по включённым способам (S156, T156)
        }
    }
}
