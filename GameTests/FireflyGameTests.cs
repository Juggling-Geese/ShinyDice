using FluentAssertions;

using Game;

using Xunit;

namespace GameTests
{
    public class FireflyGameTests
    {
        private static Game.Player.Player MakePlayer(string name, int bankedVP = 0) =>
            new Game.Player.Player { Name = name, BankedVP = bankedVP };

        [Fact]
        public void FireflyGame_Ctor_SetsInitialState()
        {
            var game = new FireflyGame(new[] { MakePlayer("Alice"), MakePlayer("Bob") });

            game.Players.Should().HaveCount(2);
            game.CurrentRound.Should().Be(1);
            game.CurrentPlayerIndex.Should().Be(0);
            game.IsGameOver.Should().BeFalse();
        }

        [Fact]
        public void FireflyGame_CurrentPlayer_ReturnsFirstPlayerInitially()
        {
            var alice = MakePlayer("Alice");
            var game = new FireflyGame(new[] { alice, MakePlayer("Bob") });

            game.CurrentPlayer.Name.Should().Be("Alice");
        }

        [Fact]
        public void FireflyGame_Ctor_Throws_WhenNoPlayers()
        {
            var action = () => new FireflyGame(Array.Empty<Game.Player.Player>());

            action.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Fact]
        public void FireflyGame_Ctor_Throws_WhenTooManyPlayers()
        {
            var players = Enumerable.Range(1, 6).Select(i => MakePlayer($"P{i}"));

            var action = () => new FireflyGame(players);

            action.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Fact]
        public void FireflyGame_Ctor_AcceptsMinAndMaxPlayerCounts()
        {
            var onePlayer = () => new FireflyGame(new[] { MakePlayer("Solo") });
            var fivePlayers = () => new FireflyGame(Enumerable.Range(1, 5).Select(i => MakePlayer($"P{i}")).ToList());

            onePlayer.Should().NotThrow();
            fivePlayers.Should().NotThrow();
        }

        [Fact]
        public void FireflyGame_AdvanceTurn_MovesToNextPlayer()
        {
            var game = new FireflyGame(new[] { MakePlayer("Alice"), MakePlayer("Bob") });

            game.AdvanceTurn();

            game.CurrentPlayerIndex.Should().Be(1);
            game.CurrentPlayer.Name.Should().Be("Bob");
            game.CurrentRound.Should().Be(1);
        }

        [Fact]
        public void FireflyGame_AdvanceTurn_IncrementsRoundWhenAllPlayersHaveGone()
        {
            var game = new FireflyGame(new[] { MakePlayer("Alice"), MakePlayer("Bob") });

            game.AdvanceTurn(); // Bob's turn
            game.AdvanceTurn(); // back to Alice, round 2

            game.CurrentPlayerIndex.Should().Be(0);
            game.CurrentRound.Should().Be(2);
        }

        [Fact]
        public void FireflyGame_AdvanceTurn_ResetsMatForNewTurn()
        {
            var game = new FireflyGame(new[] { MakePlayer("Alice") });
            var firstMat = game.Mat;

            game.AdvanceTurn();

            game.Mat.Should().NotBeSameAs(firstMat);
        }

        [Fact]
        public void FireflyGame_IsGameOver_FalseBeforeThreeRoundsComplete()
        {
            var game = new FireflyGame(new[] { MakePlayer("Alice") });

            game.IsGameOver.Should().BeFalse();
            game.AdvanceTurn(); // round 2
            game.IsGameOver.Should().BeFalse();
            game.AdvanceTurn(); // round 3
            game.IsGameOver.Should().BeFalse();
        }

        [Fact]
        public void FireflyGame_IsGameOver_TrueAfterAllRoundsComplete()
        {
            var game = new FireflyGame(new[] { MakePlayer("Alice") });

            game.AdvanceTurn(); // round 2
            game.AdvanceTurn(); // round 3
            game.AdvanceTurn(); // game over

            game.IsGameOver.Should().BeTrue();
        }

        [Fact]
        public void FireflyGame_GetFinalStandings_OrdersByTotalVPDescending()
        {
            var alice = MakePlayer("Alice", bankedVP: 10);
            var bob = MakePlayer("Bob", bankedVP: 25);
            var charlie = MakePlayer("Charlie", bankedVP: 15);
            var game = new FireflyGame(new[] { alice, bob, charlie });

            var standings = game.GetFinalStandings().ToList();

            standings[0].Name.Should().Be("Bob");
            standings[1].Name.Should().Be("Charlie");
            standings[2].Name.Should().Be("Alice");
        }

        [Fact]
        public void FireflyGame_GetFinalStandings_IncludesCurrentTurnVPInRanking()
        {
            var alice = MakePlayer("Alice", bankedVP: 10);
            alice.CurrentTurnVP = 20;
            var bob = MakePlayer("Bob", bankedVP: 25);
            var game = new FireflyGame(new[] { alice, bob });

            var standings = game.GetFinalStandings().ToList();

            standings[0].Name.Should().Be("Alice"); // 30 total vs Bob's 25
        }
    }
}
