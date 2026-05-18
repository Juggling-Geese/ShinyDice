using FluentAssertions;

using Game.Dice.Core;
using Game.Dice.Crew;
using Game.Dice.Foes;
using Game.MissionCards;

using Xunit;

namespace GameTests.MissionCards
{
    public class MissionCardTests
    {
        [Fact]
        public void MeetsRequirements_ReturnsTrue_WhenRequiredDieIsInRoll()
        {
            var riverDie = new PassengerDie(PassengerName.River);

            var rolledDice = new RolledDice(0, 0, 0);
            rolledDice.CrewDice = new CrewDice(new List<CrewDie> { riverDie });
            rolledDice.FoeDice = new FoeDice();

            var card = new MissionCard { Requirements = new List<Die> { riverDie } };

            card.MeetsRequirements(rolledDice).Should().BeTrue();
        }

        [Fact]
        public void MeetsRequirements_ReturnsFalse_WhenRequiredDieIsNotInRoll()
        {
            var riverDie = new PassengerDie(PassengerName.River);
            var simonDie = new PassengerDie(PassengerName.Simon);

            var rolledDice = new RolledDice(0, 0, 0);
            rolledDice.CrewDice = new CrewDice(new List<CrewDie> { simonDie });
            rolledDice.FoeDice = new FoeDice();

            var card = new MissionCard { Requirements = new List<Die> { riverDie } };

            card.MeetsRequirements(rolledDice).Should().BeFalse();
        }

        [Fact]
        public void MeetsRequirements_ReturnsTrue_WhenNoRequirements()
        {
            var rolledDice = new RolledDice(0, 0, 0);

            var card = new MissionCard { Requirements = new List<Die>() };

            card.MeetsRequirements(rolledDice).Should().BeTrue();
        }

        [Fact]
        public void MeetsRequirements_ReturnsTrue_WhenFoeDieRequirementMet()
        {
            var niskaDie = new FoeDie(FoeName.Niska);

            var rolledDice = new RolledDice(0, 0, 0);
            rolledDice.FoeDice = new FoeDice(new List<FoeDie> { niskaDie });
            rolledDice.CrewDice = new CrewDice();

            var card = new MissionCard { Requirements = new List<Die> { niskaDie } };

            card.MeetsRequirements(rolledDice).Should().BeTrue();
        }

        [Fact]
        public void MeetsRequirements_ReturnsFalse_WhenOnlyOneOfTwoDuplicateRequirementsIsMet()
        {
            var riverDie1 = new PassengerDie(PassengerName.River);
            var riverDie2 = new PassengerDie(PassengerName.River);

            var rolledDice = new RolledDice(0, 0, 0);
            rolledDice.CrewDice = new CrewDice(new List<CrewDie> { riverDie1 });
            rolledDice.FoeDice = new FoeDice();

            // requires two River dice but only one is rolled
            var card = new MissionCard { Requirements = new List<Die> { riverDie1, riverDie2 } };

            card.MeetsRequirements(rolledDice).Should().BeFalse();
        }
    }
}
