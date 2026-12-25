// Features/ProfilesFeature.cs — фича профилей: список, создание, выбор, правка, удаление,
// сохранение (T111f5b). Вынос из MainWindow.Profiles.cs по шаблону выноса фичи
// (specs/player/trial-architecture.md, раздел «Фичи»): методы и поля области переехали слово
// в слово (подписи методов — только private→internal); зависимости — две узкие поверхности
// IProfilesView и IProfilesHost, журнал фича получает напрямую, чужие фичи — поверхности
// IHistoryActions, ILoginActions, ITutorialActions из конструктора (правило 9, T111f5b3).
// Вид реализует IProfilesView в PreGameChrome.Profiles.cs.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;

namespace PlayerTrial
{
    /// <summary>Поверхность показа фичи профилей: что фича показывает видом; реализует PreGameChrome
    /// (PreGameChrome.Profiles.cs). Ровно те члены, которые перенесённый код зовёт сегодня.</summary>
    internal interface IProfilesView
    {
        /// <summary>Обновляет плашку профиля и видимый экран профилей (S67, T68, T71).</summary>
        void SetProfiles(ProfileStoreState profiles);

        /// <summary>Показ экрана до игры (S66); второй параметр — перезапись мерок на экране профиля (S67).</summary>
        void Show(PreGameScreen screen, string? remeasureProfileId = null);

        /// <summary>Режим карточки создания профиля для места входа вдвоём (T107c2).</summary>
        void SetLoginDuoCreateMode(bool on);

        /// <summary>Экран, с которого открыты профили: куда ведёт «Назад» (S67).</summary>
        PreGameScreen ProfileReturnScreen { get; }
    }

    /// <summary>Поверхность окна на время переноса: члены окна вне области, которые зовёт
    /// перенесённый код (калибровка тела, сложения игроков, строка статуса). Сужается с
    /// каждым шагом, к T111f7 — пустая. Сброс калибровки — проходной член к фиче попытки:
    /// снимет задача владельцев флагов (T111f3-lite), поверхность IAttemptActions объявила
    /// бы файл AttemptFeature.cs.</summary>
    internal interface IProfilesHost
    {
        /// <summary>Сложения игроков — пикеру выбора игрока (S131, T131b1).</summary>
        void ApplyKnownBuilds();
    }

    /// <summary>Узкая поверхность фичи профилей для чужих фич (правило 9 шаблона выноса):
    /// сохранение хранилища и открытие/применение профилей. Реализует ProfilesFeature;
    /// обучение зовёт TutorialFeature, вход — LoginFeature (T111f5b3).</summary>
    internal interface IProfilesActions
    {
        /// <summary>Запись хранилища профилей в файл (S67): зовёт обучение после зачёта (S80).</summary>
        void SaveProfiles();

        /// <summary>Открывает экран профилей с текущего экрана (S67).</summary>
        void OpenProfiles();

        /// <summary>Применяет профили и места входа; openLibrary — открыть библиотеку (S67).</summary>
        void ApplyProfiles(bool openLibrary);
    }

    /// <summary>Фича профилей: владеет хранилищем профилей запуска и методами области
    /// (создание, выбор, правка, удаление, сохранение, закрытие, места входа вдвоём);
    /// показывает результат через IProfilesView, члены окна вне области зовёт через
    /// IProfilesHost, чужие фичи — через узкие поверхности из конструктора: история,
    /// вход и обучение (правило 9, T111f5b3).</summary>
    internal sealed class ProfilesFeature : IProfilesActions
    {
        private readonly IProfilesHost host;
        private readonly IProfilesView preGame;
        private readonly SessionJournal? journal;
        private readonly IHistoryActions history; // фича истории: чтение и удаление истории (T111f5b3)
        private readonly ILoginActions login;     // фича входа: панель входа вдвоём и мерки (T111f5b3)
        private readonly ITutorialActions tutorial; // фича обучения: пора и открытие (T111f5b3)
        private readonly Func<IRecordCardActions> cardFactory; // лениво: карточка зовёт профили в ответ (правило 9, T111f5b3-2)
        private readonly Func<IAttemptActions> attemptFactory; // лениво: ход танца (правило 9, T111f5b3-2)

        /// <summary>Поверхности чужих фич: resolving в момент вызова, не в конструкторе,
        /// чтобы ленивые свойства окна не зацикливались (правило 9, T111f5b3-2).</summary>
        private IRecordCardActions Card => cardFactory();
        private IAttemptActions Attempt => attemptFactory();

        internal ProfileStoreState profiles = ProfileStoreState.Empty;

        internal string profilesPath = string.Empty;

        internal string? appliedProfileId;

        internal string? remeasureProfileId;

        internal int? duoSlotChoosing;

        internal int? duoSlotCreating;

        internal readonly UserProfile?[] duoSlotProfiles = { null, null };

        internal readonly bool[] duoSoloAsked = { false, false };

        internal ProfilesFeature(IProfilesHost host, IProfilesView preGame, SessionJournal? journal,
            ITutorialActions tutorial, ILoginActions login, IHistoryActions history,
            Func<IRecordCardActions> card, Func<IAttemptActions> attempt)
        {
            this.host = host;
            this.preGame = preGame;
            this.journal = journal;
            this.tutorial = tutorial;
            this.login = login;
            this.history = history;
            this.cardFactory = card;
            this.attemptFactory = attempt;
        }

        // --- Явная реализация узкой поверхности для чужих фич (правило 9, T111f5b3): методы
        // остаются internal, члены поверхности ведут к ним. ---
        void IProfilesActions.SaveProfiles() => SaveProfiles();

        void IProfilesActions.OpenProfiles() => OpenProfiles();

        void IProfilesActions.ApplyProfiles(bool openLibrary) => ApplyProfiles(openLibrary);

        // Члены окна и чужих фич — через поверхности. Пересылки нужны, чтобы перенесённый
        // код остался слово в слово.
        private void EnsureHistory() => history.EnsureHistory();

        private void UpdateDuoLoginPanel() => login.UpdateDuoLoginPanel();

        private BodyMeasures? LoginMeasures() => login.LoginMeasures();

        private void DeleteHistoryFile(string profileId) => history.DeleteHistoryFile(profileId);

        private void ResetBodyCalibration() => Attempt.ResetBodyCalibration();

        internal bool TutorialDue() => tutorial.TutorialDue(); // T111f4: читают условие строки выбора профиля и действие

        private void OpenTutorial() => tutorial.OpenTutorial();

        private void SetStatus(string text) => Card.SetStatus(text);

        // === Методы области профилей: перенесены из MainWindow.Profiles.cs слово в слово (T111f5b). ===
        /// <summary>Профили открываются с того экрана, где их позвали (S67); история читается
        /// при первом показе экрана профиля (trial-history, раздел 6, T103d2a); открыт экран
        /// «Кто играет» (S147, T109ld).</summary>
        internal void OpenProfiles()
        {
            preGame.SetProfiles(profiles);
            EnsureHistory();
            preGame.Show(PreGameScreen.Profiles);
        }


        /// <summary>Новый профиль становится текущим, калибровка прежнего человека сбрасывается (S67);
        /// после ритуала на входе профиль получает мерки входа первой версией (S61). Если профиль
        /// создаётся для места входа вдвоём (T107c2): профиль попадает в список хранилища и
        /// закрепляется за местом, окно возвращается на вход вдвоём (туда же ведёт «Отмена»
        /// карточки, T107c3); для правого места текущим не становится, мерки правого в
        /// хранилище не пишутся.</summary>
        internal void CreateProfile(string name, string colorHex)
        {
            if (duoSlotCreating is int slot)
            {
                duoSlotCreating = null;
                preGame.SetLoginDuoCreateMode(false);
                var duoProfile = UserProfile.Create(name, colorHex, DateTime.UtcNow);
                var duoList = new List<UserProfile>(profiles.Profiles) { duoProfile };
                profiles = new ProfileStoreState(duoList, slot == 1 ? profiles.CurrentId : duoProfile.Id);
                SaveProfiles();
                preGame.SetProfiles(profiles);
                duoSlotProfiles[slot] = duoProfile;
                duoSoloAsked[slot] = false; // место сменило состояние — вопрос «войти одному?» снят (T110aa, S21)
                UpdateDuoLoginPanel();
                preGame.Show(PreGameScreen.Login);
                return;
            }

            var profile = UserProfile.Create(name, colorHex, DateTime.UtcNow);
            if (LoginMeasures() is { } login)
            {
                profile = profile.WithVersion(login);
            }

            var list = new List<UserProfile>(profiles.Profiles) { profile };
            profiles = new ProfileStoreState(list, profile.Id);
            ApplyProfiles(openLibrary: true);
        }


        internal void EditProfile(string id, string name, string colorHex)
        {
            var list = profiles.Profiles.Select(p => p.Id == id ? p.WithName(name).WithColor(colorHex) : p).ToList();
            profiles = new ProfileStoreState(list, profiles.CurrentId);
            ApplyProfiles(openLibrary: false);
        }


        /// <summary>«Выбрать»: профиль становится текущим, библиотека открывается заново (S67);
        /// после ритуала на входе мерки входа дописываются версией (S61). Если профиль выбирается
        /// для места входа вдвоём (T107c2): профиль закрепляется за этим местом вместе с мерками
        /// места, окно возвращается на вход вдвоём, хранилище и другой профиль не меняются.</summary>
        internal void SelectProfile(string id)
        {
            if (duoSlotChoosing is int slot)
            {
                duoSlotChoosing = null;
                var profile = profiles.Profiles.FirstOrDefault(p => p.Id == id);
                if (profile != null)
                {
                    duoSlotProfiles[slot] = profile;
                    duoSoloAsked[slot] = false; // место сменило состояние — вопрос «войти одному?» снят (T110aa, S21)
                    UpdateDuoLoginPanel();
                }

                preGame.Show(PreGameScreen.Login);
                return;
            }

            var login = LoginMeasures();
            var list = new List<UserProfile>(profiles.Profiles.Count);
            foreach (var p in profiles.Profiles)
            {
                if (p.Id != id)
                {
                    list.Add(p);
                    continue;
                }

                var selected = p.WithLastUsed(DateTime.UtcNow);
                if (login is { } measures)
                {
                    selected = selected.WithVersion(measures);
                }

                list.Add(selected);
            }

            profiles = new ProfileStoreState(list, id);
            ApplyProfiles(openLibrary: true);
        }


        internal void DeleteProfile(string id)
        {
            DeleteHistoryFile(id); // история принадлежит профилю и удаляется вместе с ним (trial-history, S4)
            var list = profiles.Profiles.Where(p => p.Id != id).ToList();
            profiles = new ProfileStoreState(list, profiles.CurrentId);
            ApplyProfiles(openLibrary: false);
        }


        /// <summary>Хранилище пишется, шапка и экран профиля обновляются; смена текущего профиля сбрасывает калибровку тела и открывает библиотеку (S67).</summary>
        internal void ApplyProfiles(bool openLibrary)
        {
            SaveProfiles();
            preGame.SetProfiles(profiles);
            var currentChanged = profiles.CurrentId != appliedProfileId;
            appliedProfileId = profiles.CurrentId;
            if (currentChanged)
            {
                ResetBodyCalibration();
            }

            host.ApplyKnownBuilds(); // сложения пикеру: текущий профиль или оба места вдвоём (S131, T131b1)

            if (openLibrary)
            {
                // после входа под профилем без пройденного обучения открывается обучение, если сенсор запущен (S80)
                if (TutorialDue())
                {
                    OpenTutorial();
                }
                else
                {
                    preGame.Show(PreGameScreen.Menu); // после входа открывается главное меню (S140)
                }
            }
        }


        internal void SaveProfiles()
        {
            try
            {
                ProfileStore.Save(profilesPath, profiles);
                journal?.Note("event", "профили сохранены: " + profiles.Profiles.Count.ToString(CultureInfo.InvariantCulture)
                    + " профилей"); // запись файла профилей (T110ad2, контракт «Явные причины»)
            }
            catch (Exception ex)
            {
                SetStatus("Профили не сохранены (" + profilesPath + "): " + ex.Message);
            }
        }


        /// <summary>Шаг списка «Кто играет» (T111f4, specs/player/trial-pregame-states.md,
        /// «Профили и редактор»): порядок тот же, что у CloseProfiles — идентификатор
        /// перезаписи мерок даёт Remeasure, выбираемое место — DuoSlot, адрес возврата
        /// Login — FromLogin, иначе Plain.</summary>
        internal string ListStep(PreGameScreen returnScreen)
        {
            if (remeasureProfileId != null)
            {
                return "Remeasure";
            }

            if (duoSlotChoosing != null)
            {
                return "DuoSlot";
            }

            return returnScreen == PreGameScreen.Login ? "FromLogin" : "Plain";
        }

        /// <summary>Шаг карточки профиля (T111f4, таблица шагов Profile): выбираемое
        /// место (duoSlotChoosing) задано даёт DuoSlot, иначе Plain — тот же признак,
        /// по которому SelectProfile различает выбор для места.</summary>
        internal string CardStep()
        {
            return duoSlotChoosing != null ? "DuoSlot" : "Plain";
        }

        /// <summary>«Назад» на экране профиля и «Отмена» перезаписи мерок (S67): отмена возвращает на экран профиля
        /// без записи, «Назад» — на экран, откуда открыты профили (при выборе для места входа
        /// вдвоём — на вход вдвоём без изменений, T107c2); сюда же ведёт «Отмена» карточки
        /// создания профиля для места входа вдвоём (T107c3).</summary>
        internal void CloseProfiles()
        {
            var cancelled = remeasureProfileId != null;
            remeasureProfileId = null;
            duoSlotChoosing = null;
            duoSlotCreating = null;
            preGame.SetLoginDuoCreateMode(false);
            preGame.Show(cancelled ? PreGameScreen.Profile : preGame.ProfileReturnScreen);
        }
    }
}
