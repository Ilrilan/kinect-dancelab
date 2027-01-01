// RecordCardSpeed.cs — смена скорости карточки записи (T111f8sl23, правило размеров файлов):
// метод OnSpeedChanged переехал из RecordCardFeature.cs слово в слово, поведение не меняется.
// С T111f12b значение скорости приходит методом SetSpeed(значение) — единственный способ
// смены у фичи; показ идёт операцией поверхности ShowSpeed (ползок и подпись отладочной
// панели). Повторный вызов с тем же значением ничего не делает (идемпотентность гасит эхо:
// показ записал значение в ползок, событие ползка снова зовёт метод). Члены окна фича читает
// через поверхность IRecordCardSpeedHost (T112a4-b2), ход танца и носители — через Func (resolving в момент
// вызова, как в конструкторе фичи).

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

namespace DanceLab.Player
{

    /// <summary>Смена скорости карточки записи (S17): SpeedRatio видео и коэффициент резервных
    /// часов, действует и во время воспроизведения (вынесено из RecordCardFeature, T111f8sl23).</summary>
    internal sealed class RecordCardSpeed
    {
        private readonly IRecordCardSpeedHost host;
        private readonly IRecordCardView preGame;
        private readonly IRecordCardGameView game;
        private readonly Func<IAttemptActions> attemptFactory; // лениво: носитель «стоит или идёт» — владелец AttemptFeature
        private readonly Func<IMediaActions> mediaFactory;     // лениво: звук скорости — владелец MediaFeature
        private readonly IRestartClockGuardOps guardOps;      // окно защиты часов — операция владельца (T112s-c10b)

        private IAttemptActions Attempt => attemptFactory();
        private IMediaActions Media => mediaFactory();

        /// <summary>Конструктор только запоминает переданное (шаблон выноса фичи).</summary>
        public RecordCardSpeed(IRecordCardSpeedHost host, IRecordCardView preGame, IRecordCardGameView game,
            Func<IAttemptActions> attempt, Func<IMediaActions> media, IRestartClockGuardOps guardOps)
        {
            this.host = host;
            this.preGame = preGame;
            this.game = game;
            this.attemptFactory = attempt;
            this.mediaFactory = media;
            this.guardOps = guardOps;
        }

        // --- члены окна, чьи имена зовёт перенесённый код (через host) ---
        private double speedFactor { get => host.SpeedFactor; set => host.SpeedFactor = value; }
        private int viewCount => host.ViewCount;
        private bool musicEnded => host.MusicEnded; // смена скорости MusicEnded только читает (T112a4-b)
        private ICarrierView media => host.Media; // вид носителя окна (T112s-c6a)
        private ICarrierView media2 => host.Media2; // вид второго носителя окна (T112s-c6a)
        private bool carrierHalted => Attempt.CarrierHalted; // данные носителя «стоит или идёт» у владельца — AttemptFeature (C1c-2), только чтение
        private bool mediaOk => host.MediaOk; // смена скорости MediaOk только читает (T112a4-b)
        private bool media2Ok => host.Media2Ok; // смена скорости Media2Ok только читает (T112a4-b)
        private void RecomputeStopPoseIntervals() => Attempt.RecomputeStopPoseIntervals();
        private void ApplySpeedSound() => Media.ApplySpeedSound();

        /// <summary>Скорость (S17, T111f12b): единственный способ смены у фичи. Округление до
        /// 0,1, зажим 0,2 … 2,0; при равном текущему значении сразу выход (идемпотентность
        /// гасит эхо показа в ползок). Значение идёт в игроков, часы и подпись через
        /// ShowSpeed поверхности окна.</summary>
        internal void SetSpeed(double value)
        {
            var v = Math.Round(value, 1);
            if (v < 0.2)
            {
                v = 0.2;
            }

            if (v > 2.0)
            {
                v = 2.0;
            }

            if (v == speedFactor)
            {
                return; // повторный вызов с тем же значением ничего не делает (эхо показа в ползок)
            }

            speedFactor = v;
            host.ShowSpeed(v, "x" + v.ToString("0.0", CultureInfo.InvariantCulture));
            game.SetSpeed(v);
            preGame.SetSpeed(v); // подсветка ряда «Скорость» на карточке записи следует за любой сменой (S92, T93)
            if (mediaOk)
            {
                media.Speed = v; // операция вида носителя (T112s-c6a)
                if (viewCount == DanceLab.Core.Profiles.ViewModes.Max && media2Ok)
                {
                    media2.Speed = v; // скорость действует на оба вида сразу (S131, T109zb, T112s-c6a)
                }
            }

            host.FallbackClock.SetRate(v);
            if (musicEnded)
            {
                // часы после конца файла: скорость действует и на них (S4, T98c); на паузе часы стоят
                host.MusicTailClock.SetRate(carrierHalted ? 0 : v);
            }

            guardOps.ClearRestartClockGuard(); // T106h2: линия защиты часов считается с новой скоростью; запись операцией владельца (T112s-c10b)
                               // за всё время от нуля и ложно вернула бы позицию назад при уменьшении
                               // скорости; скачок переоткрытия живёт в первых долях секунды, поэтому
                               // окно после смены скорости не нужно
            RecomputeStopPoseIntervals(); // порог интервалов позы масштабируется скоростью (контракт «Замер по каталогу»)
            ApplySpeedSound(); // смена скорости: применить или снять подготовленный звук (T106b);
                               // при смене ступени файл вариантов открывается заново, его позиция
                               // ставится на время трека с новой ступенью в MediaOpened и тиком
        }
    }
}
