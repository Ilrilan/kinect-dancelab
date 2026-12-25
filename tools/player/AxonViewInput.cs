using System;
using System.Windows;
using System.Windows.Input;

namespace DanceLab.Player
{
    /// <summary>
    /// Ввод вращения вида аксонометрии (S118), вынесен из SceneCanvas (T111f8ea6): клавиши и
    /// мышь вращают вид. Стрелки влево/вправо меняют азимут, вверх/вниз наклон; перетаскивание
    /// мышью вращает вид за курсором с фокусом и захватом мыши на холсте. Состояние типа —
    /// точка захвата мыши; цели ввода (флаг аксонометрии, поворот RotateAxon, фокус и захват
    /// мыши холста) передаются конструктором. Методы возвращают признак обработанного ввода
    /// для e.Handled тонкого вызова холста.
    /// </summary>
    internal sealed class AxonViewInput
    {
        private readonly bool axon;
        private readonly Action<double, double> rotate;
        private readonly Action focus;
        private readonly Action captureMouse;
        private readonly Func<bool> isMouseCaptured;
        private readonly Action releaseMouse;

        /// <summary>Точка захвата мыши для вращения вида; захвата нет — null.</summary>
        private Point? dragOrigin;

        public AxonViewInput(
            bool axonMode,
            Action<double, double> rotateAxon,
            Action focusOwner,
            Action captureMouseOwner,
            Func<bool> ownerMouseCaptured,
            Action releaseMouseOwner)
        {
            axon = axonMode;
            rotate = rotateAxon;
            focus = focusOwner;
            captureMouse = captureMouseOwner;
            isMouseCaptured = ownerMouseCaptured;
            releaseMouse = releaseMouseOwner;
        }

        /// <summary>Клавиши вращают вид аксонометрии (S118): стрелки влево/вправо — азимут,
        /// вверх/вниз — наклон; шаг 10 и 5 градусов. Клавиша обработана — true.</summary>
        public bool KeyDown(Key key)
        {
            if (!axon)
            {
                return false;
            }

            switch (key)
            {
                case Key.Left:
                    rotate(-10.0, 0.0);
                    return true;
                case Key.Right:
                    rotate(10.0, 0.0);
                    return true;
                case Key.Up:
                    rotate(0.0, 5.0);
                    return true;
                case Key.Down:
                    rotate(0.0, -5.0);
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Нажатие левой кнопки мыши (S118): точка захвата запоминается, холст
        /// получает фокус и захват мыши. Обработано — true.</summary>
        public bool Press(Point position)
        {
            if (!axon)
            {
                return false;
            }

            dragOrigin = position;
            focus();
            captureMouse();
            return true;
        }

        /// <summary>Перетаскивание мыши с зажатой левой кнопкой (S118): вид вращается за
        /// курсором, 0,4 градуса на пиксель, по вертикали навстречу; точка захвата следует
        /// за курсором. Обработано — true.</summary>
        public bool Drag(Point position)
        {
            if (!axon || dragOrigin == null || !isMouseCaptured())
            {
                return false;
            }

            rotate((position.X - dragOrigin.Value.X) * 0.4, -(position.Y - dragOrigin.Value.Y) * 0.4);
            dragOrigin = position;
            return true;
        }

        /// <summary>Отпускание левой кнопки мыши (S118): точка захвата сбрасывается, захват
        /// мыши снят. Обработано — true.</summary>
        public bool Release()
        {
            if (!axon)
            {
                return false;
            }

            dragOrigin = null;
            if (isMouseCaptured())
            {
                releaseMouse();
            }

            return true;
        }
    }
}
