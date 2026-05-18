using FluentAssertions;

using Game.MissionCards;

using Xunit;

namespace GameTests.MissionCards
{
    public class RewardTests
    {
        [Fact]
        public void Reward_VictoryPoints_DefaultsToZero()
        {
            var reward = new Reward("Some reward");

            reward.VictoryPoints.Should().Be(0);
        }

        [Fact]
        public void Reward_VictoryPoints_CanBeSetViaConstructor()
        {
            var reward = new Reward("Gain 2 VP", victoryPoints: 2);

            reward.VictoryPoints.Should().Be(2);
        }

        [Fact]
        public void Reward_Equals_ReturnsFalse_WhenVictoryPointsDiffer()
        {
            var a = new Reward("Same description", victoryPoints: 1);
            var b = new Reward("Same description", victoryPoints: 2);

            a.Equals(b).Should().BeFalse();
        }

        [Fact]
        public void Reward_Equals_ReturnsTrue_WhenDescriptionAndVPMatch()
        {
            var a = new Reward("Gain 3 VP", victoryPoints: 3);
            var b = new Reward("Gain 3 VP", victoryPoints: 3);

            a.Equals(b).Should().BeTrue();
        }

        [Fact]
        public void Reward_Equals_ReturnsFalse_WhenDescriptionDiffers()
        {
            var a = new Reward("Reward A", victoryPoints: 1);
            var b = new Reward("Reward B", victoryPoints: 1);

            a.Equals(b).Should().BeFalse();
        }
    }
}
