// MainWindow.Profiles.cs — экран профилей: создание, выбор, правка, удаление, сохранение.
// Механический перенос из MainWindow.cs (T111f5a1, specs/player/trial-architecture.md,
// принципы 6 и 11): класс стал partial, члены переехали слово в слово, порядок сохранён.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using DanceLab.Capture;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Gestures;
using DanceLab.Core.Play;
using DanceLab.Core.Profiles;
using DanceLab.Core.Reconstruction;
using DanceLab.Core.Scene;
using DanceLab.Core.Settings;
using DanceLab.View;
using DanceLab.Voice;
using DuoSlotButtons = PlayerTrial.PreGameChrome.DuoSlotButtons;

namespace PlayerTrial
{
    internal sealed partial class MainWindow : Window
    {

        /// <summary>Профили открываются с того экрана, где их позвали (S67); история читается
        /// при первом показе экрана профиля (trial-history, раздел 6, T103d2a); открыт экран
        /// «Кто играет» (S147, T109ld).</summary>
        private void OpenProfiles()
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
        private void CreateProfile(string name, string colorHex)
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


        private void EditProfile(string id, string name, string colorHex)
        {
            var list = profiles.Profiles.Select(p => p.Id == id ? p.WithName(name).WithColor(colorHex) : p).ToList();
            profiles = new ProfileStoreState(list, profiles.CurrentId);
            ApplyProfiles(openLibrary: false);
        }


        /// <summary>«Выбрать»: профиль становится текущим, библиотека открывается заново (S67);
        /// после ритуала на входе мерки входа дописываются версией (S61). Если профиль выбирается
        /// для места входа вдвоём (T107c2): профиль закрепляется за этим местом вместе с мерками
        /// места, окно возвращается на вход вдвоём, хранилище и другой профиль не меняются.</summary>
        private void SelectProfile(string id)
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


        private void DeleteProfile(string id)
        {
            DeleteHistoryFile(id); // история принадлежит профилю и удаляется вместе с ним (trial-history, S4)
            var list = profiles.Profiles.Where(p => p.Id != id).ToList();
            profiles = new ProfileStoreState(list, profiles.CurrentId);
            ApplyProfiles(openLibrary: false);
        }


        /// <summary>Хранилище пишется, шапка и экран профиля обновляются; смена текущего профиля сбрасывает калибровку тела и открывает библиотеку (S67).</summary>
        private void ApplyProfiles(bool openLibrary)
        {
            SaveProfiles();
            preGame.SetProfiles(profiles);
            var currentChanged = profiles.CurrentId != appliedProfileId;
            appliedProfileId = profiles.CurrentId;
            if (currentChanged)
            {
                ResetBodyCalibration();
            }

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


        private void SaveProfiles()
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


        /// <summary>«Назад» на экране профиля и «Отмена» перезаписи мерок (S67): отмена возвращает на экран профиля
        /// без записи, «Назад» — на экран, откуда открыты профили (при выборе для места входа
        /// вдвоём — на вход вдвоём без изменений, T107c2); сюда же ведёт «Отмена» карточки
        /// создания профиля для места входа вдвоём (T107c3).</summary>
        private void CloseProfiles()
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
