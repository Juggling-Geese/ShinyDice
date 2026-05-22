using FluentAssertions;

using Game.Dice.Crew;
using Game.Dice.Foes;
using Game.GameMat;

using Xunit;

namespace GameTests.GameMat
{
    public class MatTests
    {
        private static Mat MatWithCrew(params CrewDie[] dice)
        {
            var crew = new CrewDice(dice.Cast<CrewDie>().ToList());
            return new Mat(new FoeDice(), crew);
        }

        [Fact]
        public void SendToCargoHold_ReturnsTrue_WhenDieIsInSerenity()
        {
            var malDie = new OutlawDie(OutlawName.Mal);
            var mat = MatWithCrew(malDie);

            mat.SendToCargoHold(malDie).Should().BeTrue();
        }

        [Fact]
        public void SendToCargoHold_RemovesDieFromSerenity()
        {
            var malDie = new OutlawDie(OutlawName.Mal);
            var mat = MatWithCrew(malDie);

            mat.SendToCargoHold(malDie);

            mat.Serenity.Crew.Outlaws.Should().NotContain(d => d.OutlawName == OutlawName.Mal);
        }

        [Fact]
        public void SendToCargoHold_AddsDieToCargoHold()
        {
            var malDie = new OutlawDie(OutlawName.Mal);
            var mat = MatWithCrew(malDie);

            mat.SendToCargoHold(malDie);

            mat.CargoHold.Crew.Outlaws.Should().Contain(d => d.OutlawName == OutlawName.Mal);
        }

        [Fact]
        public void SendToCargoHold_ReturnsFalse_WhenDieIsNotInSerenity()
        {
            var mat = new Mat();
            var malDie = new OutlawDie(OutlawName.Mal);

            mat.SendToCargoHold(malDie).Should().BeFalse();
        }

        [Fact]
        public void SendToCargoHold_DoesNotAddToCargoHold_WhenDieNotInSerenity()
        {
            var mat = new Mat();
            var malDie = new OutlawDie(OutlawName.Mal);

            mat.SendToCargoHold(malDie);

            mat.CargoHold.Crew.Outlaws.Should().BeEmpty();
        }

        [Fact]
        public void SendToCargoHold_WorksForPassengerDie()
        {
            var riverDie = new PassengerDie(PassengerName.River);
            var mat = MatWithCrew(riverDie);

            mat.SendToCargoHold(riverDie).Should().BeTrue();

            mat.Serenity.Crew.Passengers.Should().NotContain(d => d.PassengerName == PassengerName.River);
            mat.CargoHold.Crew.Passengers.Should().Contain(d => d.PassengerName == PassengerName.River);
        }
    }
}
