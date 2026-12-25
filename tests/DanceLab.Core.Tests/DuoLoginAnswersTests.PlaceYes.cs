using System;
using System.Collections.Generic;
using DanceLab.Core.Play;
using Xunit;

namespace DanceLab.Core.Tests
{
    /// <summary>
    /// Правило ответов входа вдвоём (specs/player/trial-login-no-mouse-change.md, «Ядро», S18-S23):
    /// отдельный тест на каждую строку таблицы — все виды мест для «да» и «нет»; вопрос
    /// «войти одному?» и его снятие; приоритет вопроса над «Играть вдвоём»; «да» без места при
    /// двух готовых, при одном вопросе, при двух вопросах, при вопросе с неготовым и с готовым
    /// напарником; «нет» без места при одном законченном и при двух; место Counting не отвечает.
    /// </summary>
    public partial class DuoLoginAnswersTests
    {
        // --- Ответ места: «да» (таблица: Suggest, NoMatch, Profile, Counting, SoloAsked) ---

        [Fact]
        public void PlaceYes_Counting_DoesNothing()
        {
            var action = Decide(Counting(), Counting(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void PlaceYes_BothReady_PlaysDuo()
        {
            var action = Decide(Ready(), Ready(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.PlayDuo, action.Kind);
            Assert.Null(PlaceOf(action)); // действие общее: играет вдвоём
        }

        [Fact]
        public void PlaceYes_ProfileSecondNotReady_DoesNothing()
        {
            var action = Decide(Ready(), Counting(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.None, action.Kind);
        }

        [Fact]
        public void PlaceYes_Suggest_AcceptsSuggested()
        {
            var action = Decide(Suggest(), Counting(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.AcceptSuggested, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void PlaceYes_NoMatch_OpensNewProfile()
        {
            var action = Decide(NoMatch(), Counting(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.NewProfile, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }

        [Fact]
        public void PlaceYes_SoloAsked_EntersSolo()
        {
            var action = Decide(Ready(soloAsked: true), Counting(), PlayerSide.Left, yes: true);
            Assert.Equal(DuoLoginActionKind.EnterSolo, action.Kind);
            Assert.Equal(PlayerSide.Left, PlaceOf(action));
        }
    }
}
