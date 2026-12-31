// Regression/E2ePreGameProfiles.cs — часть «до игры» набора e2e: «Кто играет» и поддерево
// профиля (T112z-b1): карточка игрока, «Изменить», «Цвет ›» и выбор пятна, «назад» голосом,
// «История», «Что потренировать», «Мерки», «Удалить» с «Отмена», «Новый профиль», выход
// покачиваниями к меню. Голос и жесты реального ввода, внутренних нажатий нет.
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using DanceLab.Core.Flow;

namespace DanceLab.Player
{
    /// <summary>Сегмент «профили и поддерево профиля» набора e2e: вход голосом
    /// «выбрать профиль», экраны Profiles, Profile, ProfileEdit, ProfileColours,
    /// ProfileDelete, History, NextUp, Measures и возвраты.</summary>
    internal sealed class E2ePreGameProfiles
    {
        private readonly MainWindow window;
        private readonly E2eWalk walk;
        private readonly CultureInfo inv;

        public E2ePreGameProfiles(MainWindow window, E2eWalk walk, CultureInfo inv)
        {
            this.window = window;
            this.walk = walk;
            this.inv = inv;
        }

        /// <summary>Вход на «Кто играет» голосом «выбрать профиль» (Press Profile.Open
        /// голосом, VoiceInput.Translate) и весь маршрут поддерева; возврат — Records.</summary>
        public async Task<bool> Run()
        {
            if (!walk.EnsureMenu())
            {
                return false; // SKIP «нет пути в меню» печатает EnsureMenu (T112z-b1-e, пункт Б)
            }

            var dance = walk.RequireButton("Танцевать", PreGameScreen.Menu, "«Танцевать» для «выбрать профиль»");
            if (dance == null || !await walk.GesturePress(dance, PreGameScreen.Styles, "«Танцевать» для «выбрать профиль»"))
            {
                return walk.EnsureMenu(); // отказ шага: продолжение с меню, «Кто играет» недостижимо (бриф b1-b, пункт 3)
            }

            if (!await walk.Voice("выбрать профиль", PreGameScreen.Profiles, "голос «выбрать профиль»"))
            {
                return walk.EnsureMenu(); // отказ голоса: возврат в меню, поддерево недостижимо (бриф b1-b, пункт 3)
            }

            await RunSubtree();
            return await RunExit();
        }

        /// <summary>Поддерево: карточка игрока, правка, цвет, история, рекомендации, мерки,
        /// удаление с отменой, «Новый профиль» со списка; отказ шага не прерывает путь.</summary>
        private async Task RunSubtree()
        {
            var profileId = window.profiles.Profiles.First().Id;
            if (!await walk.GesturePressTarget(Targets.ProfileCard(profileId), PreGameScreen.Profile, "карточка игрока"))
            {
                walk.EnsureMenu();
                return;
            }

            if (!await walk.GesturePressButton("Изменить", PreGameScreen.ProfileEdit, "«Изменить»"))
            {
                walk.EnsureMenu();
                return;
            }

            if (!await walk.GesturePressButton("Цвет ›", PreGameScreen.ProfileColours, "«Цвет ›»"))
            {
                walk.EnsureMenu();
                return;
            }

            if (!await walk.GesturePressTarget(Targets.ProfileColour(0), PreGameScreen.ProfileEdit,
                    "пятно палитры возвращает на «Изменить»"))
            {
                walk.EnsureMenu();
                return;
            }

            await walk.Voice("назад", PreGameScreen.Profile, "«назад» с «Изменить»");
            if (await walk.GesturePressButton("История", PreGameScreen.History, "«История»"))
            {
                await walk.GestureShake(PreGameScreen.Profile, "возврат с истории");
            }

            if (await walk.GesturePressButton("Что потренировать", PreGameScreen.NextUp, "«Что потренировать»"))
            {
                await walk.GestureShake(PreGameScreen.Profile, "возврат с рекомендаций");
            }

            if (await walk.GesturePressButton("Мерки", PreGameScreen.Measures, "«Мерки»"))
            {
                await walk.GestureShake(PreGameScreen.Profile, "возврат с мерок");
            }

            if (await walk.GesturePressButton("Удалить", PreGameScreen.ProfileDelete, "«Удалить» открывает подтверждение")
                && window.preGame.CurrentScreen == PreGameScreen.ProfileDelete)
            {
                await walk.GesturePressButton("Отмена", PreGameScreen.Profile, "«Отмена» подтверждения");
            }

            if (window.preGame.CurrentScreen != PreGameScreen.Profiles)
            {
                await walk.GesturePressButton("‹ Кто играет", PreGameScreen.Profiles, "«‹ Кто играет» шапки");
            }

            if (await walk.GesturePressButton("Новый профиль", PreGameScreen.ProfileEdit, "«Новый профиль» списка")
                && window.preGame.CurrentScreen == PreGameScreen.ProfileEdit)
            {
                await walk.GestureShake(PreGameScreen.Profiles, "«Отмена» редактора создания");
            }
        }

        /// <summary>Выход из «Кто играет» покачиванием: закрытие туда, откуда открыт список
        /// (голос «выбрать профиль» с «Стиля»), дальше покачивания к главному меню.</summary>
        private async Task<bool> RunExit()
        {
            if (window.preGame.CurrentScreen != PreGameScreen.Profiles)
            {
                if (!walk.EnsureMenu())
                {
                    return false;
                }

                return true;
            }

            await walk.GestureShake(PreGameScreen.Styles, "закрытие «Кто играет» к месту открытия");
            return walk.EnsureMenu();
        }
    }
}
