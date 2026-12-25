// Features/VoiceGate.cs — голосовой канал: разрешение слушания по экранам до игры и паузе (S84),
// индикатор голоса в шапке (S86), последняя фраза на паузе (S88), переключение клавишей V и
// кнопкой микрофона (S90), голосовая команда в единый вход (S87, T111f2b3). Сущность вынесена
// из MainWindow.Input.cs слово в слово (T111f8in2, specs/player/architecture.md,
// принцип 11); состояние окна сущность читает через узкую поверхность IVoiceGateHost; старый
// маршрут голосовых команд (LegacyVoiceCommand, StepSpeedVoice) остаётся в окне до T111f4k.
using DanceLab.Core.Flow;
using DanceLab.Voice;

namespace DanceLab.Player
{
    /// <summary>Узкая поверхность окна для голосового канала (T111f8in2): только члены,
    /// которые читают и пишут перенесённые тела (разведка facts-input-members, G4).</summary>
    internal interface IVoiceGateHost
    {
        /// <summary>Часы индикатора голоса стоят: снимок состояния остаётся как нарисован (S88).</summary>
        bool VoiceFrozen { get; }
        /// <summary>Режим оформления: голос слушает только в «Игре» (S84).</summary>
        UiMode UiMode { get; }
        /// <summary>Ступень окна: меню до игры или пауза попытки.</summary>
        Stage Stage { get; }
        /// <summary>Экран до игры: перечень экранов слушания.</summary>
        PreGameScreen CurrentScreen { get; }
        /// <summary>Шаги-вопросы экрана: экран входа, сцены и настроек (T111f4b3); шаг читает реестр.</summary>
        bool VoiceQuestionStep(PreGameScreen screen);
        /// <summary>Попытка на паузе (S151).</summary>
        bool IsPaused { get; }
        /// <summary>Отсчёт попытки: слушание на паузе без отсчёта.</summary>
        int CountdownRemaining { get; }
        /// <summary>Журнал сессии: строки событий и переключений.</summary>
        SessionJournal? Journal { get; }
        /// <summary>Разрешение микрофона — включатель источника в общем входе (T111f2b2).</summary>
        bool Microphone { get; set; }
        /// <summary>Индикатор голоса в шапке (S86).</summary>
        void SetVoice(VoiceStatus status, double level01, string lastPhrase);
        /// <summary>Последняя фраза на паузе: пластина под таблеткой «Пауза» (S88).</summary>
        void ShowVoicePhrase(string? phrase);
        /// <summary>Контроллер голоса: слушатель и его состояние.</summary>
        VoiceController Voice { get; }
        /// <summary>Голосовая команда в общий вход (S87): команда идёт тем же путём, что кнопка.</summary>
        void SendVoiceCommand(VoiceCommand command);
    }

    /// <summary>Голосовой канал (specs/player/voice-menu.md, S84-S90): разрешение слушания
    /// по экранам и паузе, индикатор в шапке, переключение, маршрут команды в единый вход.
    /// Окно не пишется: тип зовёт только членов поверхности IVoiceGateHost.</summary>
    internal sealed class VoiceGate
    {
        private readonly IVoiceGateHost host;

        /// <summary>Конструктор только запоминает переданное (шаблон выноса, п. 2).</summary>
        public VoiceGate(IVoiceGateHost host)
        {
            this.host = host;
        }

        /// <summary>Голос слушает в меню и на паузе (S84): экраны стиля, записей, карточки записи
        /// и профиля, экраны-вопросы входа и сцены («да» и «нет», S87) либо пауза без отсчёта
        /// и без итоговой карточки; шаги экранов-вопросов сцены и настроек перечисляет
        /// VoiceQuestionStep (T111f4b3); индикатор показывает уровень и последнюю фразу.</summary>
        internal void UpdateVoice()
        {
            if (host.VoiceFrozen)
            {
                return; // часы индикатора стоят: снимок состояния остаётся как нарисован (S88)
            }

            var allowed = host.UiMode == UiMode.Game
                && (host.Stage == Stage.PreGame
                    ? host.CurrentScreen == PreGameScreen.Records || host.CurrentScreen == PreGameScreen.Styles
                        || host.CurrentScreen == PreGameScreen.Record
                        || ProfilesLibrary.IsProfileScreen(host.CurrentScreen)
                        || host.VoiceQuestionStep(PreGameScreen.Login) // экран входа: шаги-вопросы голоса (T111f4, поправка 25.12.2026 11:20)
                        || host.VoiceQuestionStep(host.CurrentScreen) // шаги-вопросы сцены и настроек: перечень VoiceQuestionStep (T111f4b3)
                    : host.IsPaused && host.CountdownRemaining <= 0); // пауза и итоговая карточка (S151, T110y4)
            host.Voice.SetAllowed(allowed);
            if (host.Voice.Status == VoiceStatus.Listening)
            {
                host.SetVoice(VoiceStatus.Listening, host.Voice.Level01, host.Voice.LastPhrase);
            }

            // на паузе шапки нет: последняя фраза показывается пластиной под таблеткой «Пауза» (S88)
            host.ShowVoicePhrase(host.Stage == Stage.Play && host.IsPaused ? host.Voice.LastPhrase : null);
        }


        /// <summary>Индикатор голоса в шапке (S86).</summary>
        internal void OnVoiceStatusChanged(VoiceStatus status)
        {
            host.Journal?.Note("event", "голос: " + status); // смена состояния голоса (T110ad2, S6; NoModel/NoDevice — те же строки)
            host.SetVoice(status, host.Voice.Level01, host.Voice.LastPhrase);
        }


        /// <summary>Клавиша V и кнопка микрофона: голос включается и выключается (S90).
        /// Голос, выключенный в настройках игры (S156, T156), не переключается.</summary>
        internal void ToggleVoice()
        {
            if (!host.Voice.VoiceAllowed)
            {
                return; // выключен в «Настройках»: клавиша V и кнопка микрофона не действуют (S156)
            }

            host.Voice.Enabled = !host.Voice.Enabled;
            host.Microphone = host.Voice.Enabled; // включатель источника — в общий вход (T111f2b2)
            host.Journal?.Input("voice-toggle", host.Voice.Enabled ? "вкл" : "выкл"); // выключение микрофона (S4, T110ad2, контракт «Ввод»)
        }


        /// <summary>Голосовая команда вызывает то же действие, что и кнопка текущего экрана (S87); чужая команда ничего не делает.
        /// Проверки зовут тот же путь, что событие голоса (T111f2b3).</summary>
        internal void OnVoiceCommand(VoiceCommand command)
        {
            host.SendVoiceCommand(command);
        }
    }
}
