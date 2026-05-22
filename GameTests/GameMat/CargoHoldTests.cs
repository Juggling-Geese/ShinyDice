using FluentAssertions;

using Game.Dice.Crew;
using Game.GameMat;

using Xunit;

namespace GameTests.GameMat
{
    public class CargoHoldTests
    {
        [Fact]
        public void CargoHold_Crew_IsEmptyWhenDefaultConstructed()
        {
            var cargoHold = new CargoHold();

            cargoHold.Crew.Outlaws.Should().BeEmpty();
            cargoHold.Crew.Passengers.Should().BeEmpty();
        }

        [Fact]
        public void CargoHold_Crew_ExposesAddedDice()
        {
            var malDie = new OutlawDie(OutlawName.Mal);
            var riverDie = new PassengerDie(PassengerName.River);
            var crew = new CrewDice(new List<CrewDie> { malDie, riverDie });

            var cargoHold = new CargoHold(crew);

            cargoHold.Crew.Outlaws.Should().Contain(d => d.OutlawName == OutlawName.Mal);
            cargoHold.Crew.Passengers.Should().Contain(d => d.PassengerName == PassengerName.River);
        }

        [Fact]
        public void CargoHold_Add_UpdatesCrewProperty()
        {
            var cargoHold = new CargoHold();
            var jayneDie = new OutlawDie(OutlawName.Jayne);

            cargoHold.Add(jayneDie);

            cargoHold.Crew.Outlaws.Should().Contain(d => d.OutlawName == OutlawName.Jayne);
        }
    }
}
