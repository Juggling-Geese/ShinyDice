using FluentAssertions;

using Game.Player;

using Xunit;

namespace GameTests.Players
{
    public class PlayerTests
    {
        [Fact]
        public void Player_BankedVP_DefaultsToZero()
        {
            var player = new Player();

            player.BankedVP.Should().Be(0);
        }

        [Fact]
        public void Player_CurrentTurnVP_DefaultsToZero()
        {
            var player = new Player();

            player.CurrentTurnVP.Should().Be(0);
        }

        [Fact]
        public void Player_TotalVP_SumsBankedAndCurrentTurn()
        {
            var player = new Player { BankedVP = 10, CurrentTurnVP = 5 };

            player.TotalVP.Should().Be(15);
        }

        [Fact]
        public void Player_TotalVP_IsZeroWhenBothAreZero()
        {
            var player = new Player();

            player.TotalVP.Should().Be(0);
        }

        [Fact]
        public void Player_LayLow_BanksCurrentTurnVP()
        {
            var player = new Player { BankedVP = 5, CurrentTurnVP = 7 };

            // simulate Lay Low
            player.BankedVP += player.CurrentTurnVP;
            player.CurrentTurnVP = 0;

            player.BankedVP.Should().Be(12);
            player.CurrentTurnVP.Should().Be(0);
            player.TotalVP.Should().Be(12);
        }

        [Fact]
        public void Player_FailedTurn_LosesCurrentTurnVPButPreservesBankedVP()
        {
            var player = new Player { BankedVP = 10, CurrentTurnVP = 5 };

            // simulate failed turn (foes not cleared)
            player.CurrentTurnVP = 0;

            player.BankedVP.Should().Be(10);
            player.TotalVP.Should().Be(10);
        }
    }
}
