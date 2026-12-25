// T111f5c: безоконная проверка фичи «история попыток, рекомендации и советчик»
// (specs/player/architecture.md, раздел «Фичи», «Шаблон выноса фичи», п. 6): фича с
// подставными поверхностями — записывающие заглушки IHistoryView и IHistoryHost; после метода
// фичи заглушки записали ожидаемые вызовы вида и окна с ожидаемыми аргументами, состояние
// фичи изменилось как в сегодняшнем коде, файл истории пишется и читается во временном
// каталоге. Методы, работающие с моделью советчика по сети и таймерами, без окна не
// проверяются: AdvisorAskAsync (запрос к модели и применение ответа), AdvisorOpenAndAsk после
// ранних возвратов (запуск процесса модели), AdvisorOnSectionShown при включённом
// авто-советчике. Окно и WPF-видео не создаются; Dispatcher подставляется заглушкой.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Threading;
using DanceLab.Core.Canonical;
using DanceLab.Core.Flow;
using DanceLab.Core.Profiles;
using DanceLab.Player;
using Xunit;

namespace DanceLab.View.Tests
{
    public partial class HistoryFeatureTests : IDisposable
    {
        /// <summary>Факт: пересчёт вариантов по истории и каталогу — раздел получает варианты
        /// и пояснение сразу (trial-history, разделы 4-5, T103d2b); танцы каталога строятся
        /// по записям, название — как показывает карточка записи.</summary>
        [Fact]
        public void RefreshRecommendations_BuildsRefsAndShowsPicks()
        {
            host.CatalogValue.Add(new RecordEntry("gZZ_sBM_cAll_d14", "ZZ", advanced: false, typeNo: "14", source: "smpl"));
            var pid = SetCurrentProfile("Игрок один");
            AttemptHistory.Append(host.HistoryFile(pid), Attempt());

            feature.EnsureHistory(); // читает историю и пересчитывает варианты

            Assert.Single(view.SetRecommendationsArgs);
            var (picks, refs) = view.SetRecommendationsArgs[0];
            Assert.True(picks.Count > 0, "варианты по истории построены");
            Assert.Single(refs);
            Assert.Equal("gZZ_sBM_cAll_d14", refs[0].Seq);
            Assert.Equal("ZZ", refs[0].GenreName); // название — как показывает карточка записи
            Assert.Single(view.SetAdviceArgs);
            Assert.Null(view.SetAdviceArgs[0].Note); // авто-советчик выключен — примечания нет
        }

        /// <summary>Факт: название танца карточкой записи — у связки название стиля, у полного
        /// танца песня или «Танец N» (trial-history, раздел 4).</summary>
        [Fact]
        public void DanceRefCardTitle_FormatsByEntryKind()
        {
            var fullWithTitle = new RecordEntry("gLO_fd052", "LO", advanced: false, typeNo: "fd052", source: "smpl", full: true, title: "GoodTimes");
            var fullNoTitle = new RecordEntry("gLO_fd053", "LO", advanced: false, typeNo: "fd053", source: "smpl", full: true);
            var basic = new RecordEntry("gLO_sBM_cAll_d14", "ZZ", advanced: false, typeNo: "14", source: "smpl");

            Assert.Equal("GoodTimes", HistoryFeature.DanceRefCardTitle(fullWithTitle));
            Assert.Equal("Танец fd053", HistoryFeature.DanceRefCardTitle(fullNoTitle));
            Assert.Equal("ZZ", HistoryFeature.DanceRefCardTitle(basic)); // неизвестный код — сам код
        }

        /// <summary>Факт: поля строки истории из каталога (trial-history, раздел 2, T103c):
        /// стиль, класс, номер и название — как показывает карточка записи.</summary>
        [Fact]
        public void CatalogHistoryFields_FromCatalogEntry()
        {
            var advanced = new RecordEntry("gLO_sFM_c01_r01", "LO", advanced: true, typeNo: "01", source: "smpl", dancer: "01");
            card.TitleEntryValue = advanced; // запись — поверхность карточки (T111f5b3-2)

            feature.CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);

            Assert.Equal("LO", style);
            Assert.Equal("advanced", level);
            Assert.Equal("01", typeNo);
            Assert.Equal("Локинг", title); // у связки — название стиля (LO — известный код)
        }

        /// <summary>Факт: записи нет ни в одном каталоге — разбор имени seq, как в
        /// GameTrackTitle (CatalogHistoryFields).</summary>
        [Fact]
        public void CatalogHistoryFields_FromSeqNameWhenNoEntry()
        {
            card.TitleEntryValue = null; // opts.Seq по умолчанию: gLO_sBM_cAll_d14_mLO5_ch02

            feature.CatalogHistoryFields(out var style, out var level, out var typeNo, out var title);

            Assert.Equal("LO", style); // "gLO" без ведущей g
            Assert.Equal("basic", level); // sBM — не sFM
            Assert.Equal("5", typeNo); // цифры пятой части имени seq (mLO5)
            Assert.Equal(string.Empty, title);
        }
    }
}
