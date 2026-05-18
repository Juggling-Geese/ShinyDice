using FluentAssertions;

using Game.Dice.Core;
using Game.Dice.Crew;
using Game.GameMat;

using Xunit;

namespace GameTests.GameMat
{
    public class SuppliesTests
    {
        [Fact]
        public void Supplies_Count_ReturnsZeroWhenEmpty()
        {
            var supplies = new Supplies();

            supplies.Count.Should().Be(0);
        }

        [Fact]
        public void Supplies_Count_OnlyCountsSupplyFaceDice()
        {
            var supplyOutlaw = new OutlawDie(OutlawName.Supplies);
            var nonSupplyOutlaw = new OutlawDie(OutlawName.Mal);
            var supplyPassenger = new PassengerDie(PassengerName.Supplies);
            var crew = new CrewDice(new List<CrewDie> { supplyOutlaw, nonSupplyOutlaw, supplyPassenger });

            var supplies = new Supplies(crew);

            supplies.Count.Should().Be(2);
        }

        [Fact]
        public void Supplies_Dice_ReturnsSupplyDiceOnly()
        {
            var supplyDie = new OutlawDie(OutlawName.Supplies);
            var nonSupplyDie = new OutlawDie(OutlawName.Jayne);
            var crew = new CrewDice(new List<CrewDie> { supplyDie, nonSupplyDie });

            var supplies = new Supplies(crew);

            supplies.Dice.Should().HaveCount(1);
            supplies.Dice.Should().AllSatisfy(d => d.IsSupply());
        }

        [Fact]
        public void Supplies_Add_FiltersNonSupplyDice()
        {
            var supplies = new Supplies();
            var supplyDie = new OutlawDie(OutlawName.Supplies);
            var nonSupplyDie = new OutlawDie(OutlawName.Wash);

            supplies.Add(supplyDie, nonSupplyDie);

            supplies.Count.Should().Be(1);
        }

        [Fact]
        public void Supplies_Count_ReflectsAddedDice()
        {
            var supplies = new Supplies();
            var supplyDie1 = new OutlawDie(OutlawName.Supplies);
            var supplyDie2 = new PassengerDie(PassengerName.Supplies);

            supplies.Add(supplyDie1);
            supplies.Add(supplyDie2);

            supplies.Count.Should().Be(2);
        }
    }
}
