// Разбор аргументов командной строки игры: чистая логика ключей, без окна.
// Вынесено из tools/player/Options.cs слово в слово (T111f8sg6, шаг дробления
// Options.cs); точка входа Options.Parse с прежней сигнатурой вызывает OptionsParser.Parse.
// Валидация --game-state живёт в ShotStates.Apply, списки чисел тура в DoubleList.Parse.
// Группы ключей со своей логикой вынесены в отдельные классы (T111f7f-a): OptionsReplay,
// OptionsRegress, OptionsJournal, OptionsTour, OptionsHeadless; Parse держит простые
// ключи и порядок шагов — очерёдность ошибок ParseError не менялась.
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DanceLab.Player
{
    /// <summary>Разбор ключей запуска в Options (specs/player/player.md Contract).</summary>
    internal static class OptionsParser
    {
        public static Options Parse(string[] args)
        {
            var o = new Options();
            o.Seq = Opt(args, "--seq") ?? Options.DefaultSeq;
            var tracker = Opt(args, "--tracker");
            if (tracker == "nuitrack" || tracker == "nuitrack-native" || tracker == "nuitrack-ai")
            {
                o.Tracker = tracker;
            }

            var mode = Opt(args, "--mode");
            if (mode == "probe" || mode == "scene")
            {
                o.Mode = mode;
            }

            // --ui game|debug (S50): оформление окна; другое значение — игнор
            var ui = Opt(args, "--ui");
            if (ui == "game" || ui == "debug")
            {
                o.Ui = ui;
            }

            var gameState = Opt(args, "--game-state");
            if (gameState != null)
            {
                ShotStates.Apply(o, gameState);
            }

            // --players 1|2 (duel S12, T107c): 2 включает игру вдвоём с демонстрационными
            // профилями без сенсора и без входа; 1 или без аргумента — как сегодня
            if (int.TryParse(Opt(args, "--players"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var players)
                && players >= 1 && players <= 2)
            {
                o.Players = players;
            }

            // --camera cXX (или просто номер): стартовый ракурс видео и 3D-сцены
            o.Camera = ParseCamera(args, "--camera") ?? o.Camera;

            // --views 1|2 (specs/player/reference-views.md, S130, T109zb): число ракурсов эталона
            // поверх appearance.json, для регрессий и снимков; другое значение — игнор
            if (int.TryParse(Opt(args, "--views"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var views)
                && views >= DanceLab.Core.Profiles.ViewModes.Min && views <= DanceLab.Core.Profiles.ViewModes.Max)
            {
                o.Views = views;
            }

            // --camera2 cXX (или просто номер): камера второго вида эталона поверх appearance.json
            // (S132, T109zb), для регрессий и снимков; вне диапазона — игнор
            o.Camera2 = ParseCamera(args, "--camera2") ?? o.Camera2;

            o.NoSensor = Array.IndexOf(args, "--no-sensor") >= 0;
            o.RitualDemo = Array.IndexOf(args, "--ritual-demo") >= 0; // демо-ритуал без сенсора (S71, T72b)

            if (!OptionsReplay.Apply(args, o)) return o;

            // --fullscreen (specs/player/fullscreen.md, S3): полный экран при любом запуске со снимком; без значения
            o.FullScreen = Array.IndexOf(args, "--fullscreen") >= 0;

            // --zoom число (1.0..3.0): стартовый зум кадра (S21) без слайдера; вне диапазона — игнор
            if (double.TryParse(Opt(args, "--zoom"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var zoom) && zoom >= 1.0 && zoom <= 3.0)
            {
                o.Zoom = zoom;
            }

            // --speed число (раздел 2 specs/player/sound.md, T106e): стартовая скорость
            // до открытия записи, как выбор ступени в ряду «Скорость» карточки записи; нечисловое и
            // неположительное значение — игнор (диапазон зажмёт слайдер, как у ручного выбора)
            if (double.TryParse(Opt(args, "--speed"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var speed) && speed > 0)
            {
                o.Speed = speed;
            }

            o.ShotPath = Opt(args, "--shot");
            if (double.TryParse(Opt(args, "--shot-after"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var after) && after > 0)
            {
                o.ShotAfterSec = after;
            }

            if (!OptionsRegress.Apply(args, o)) return o;
            OptionsTour.ApplyFlags(args, o);
            OptionsHeadless.Apply(args, o);

            // --live-advisor (T103d2b): живая проверка модели советом в регрессии pregame
            o.LiveAdvisor = Array.IndexOf(args, "--live-advisor") >= 0;

            if (!OptionsJournal.Apply(args, o)) return o;

            // --profiles <файл> (S68/T71): хранилище профилей запуска; путь сохраняется как есть
            // (относительный считается от корня репозитория), без аргумента — ProfileStore.DefaultPath
            o.Profiles = Opt(args, "--profiles");

            OptionsHeadless.ApplyScanWindow(args, o);
            OptionsTour.ApplyLists(args, o);

            return o;
        }

        /// <summary>Значение ключа <paramref name="name"/>: следующий элемент args или null,
        /// если ключа нет или он стоит последним без значения.</summary>
        internal static string? Opt(string[] args, string name)
        {
            var i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }

        /// <summary>Общая часть ключей --camera и --camera2 (T111f7f-a): значение вида cXX
        /// или просто номер в диапазоне 1..9; возвращает готовое имя «cNN» или null —
        /// ключа нет или значение вне диапазона (тогда поле не меняется).</summary>
        private static string? ParseCamera(string[] args, string key)
        {
            var camera = Opt(args, key);
            var cm = string.IsNullOrEmpty(camera) ? null : Regex.Match(camera, "c?(\\d{1,2})");
            if (cm != null && cm.Success && int.TryParse(cm.Groups[1].Value, out var camN) && camN >= 1 && camN <= 9)
            {
                return "c" + camN.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
            }

            return null;
        }
    }
}
