using FluentAssertions;

using Game.Dice.Crew;
using Game.GameMat;

using Xunit;

namespace GameTests.GameMat
{
    public class SerenityTests
    {
        [Fact]
        public void Serenity_Crew_ExposesOutlaws()
        {
            var malDie = new OutlawDie(OutlawName.Mal);
            var jayneDie = new OutlawDie(OutlawName.Jayne);
            var crew = new CrewDice(new List<CrewDie> { malDie, jayneDie });

            var serenity = new Serenity(crew);

            serenity.Crew.Outlaws.Should().HaveCount(2);
            serenity.Crew.Outlaws.Should().Contain(d => d.OutlawName == OutlawName.Mal);
            serenity.Crew.Outlaws.Should().Contain(d => d.OutlawName == OutlawName.Jayne);
        }

        [Fact]
        public void Serenity_Crew_ExposesPassengers()
        {
            var riverDie = new PassengerDie(PassengerName.River);
            var bookDie = new PassengerDie(PassengerName.Book);
            var crew = new CrewDice(new List<CrewDie> { riverDie, bookDie });

            var serenity = new Serenity(crew);

            serenity.Crew.Passengers.Should().HaveCount(2);
            serenity.Crew.Passengers.Should().Contain(d => d.PassengerName == PassengerName.River);
            serenity.Crew.Passengers.Should().Contain(d => d.PassengerName == PassengerName.Book);
        }

        [Fact]
        public void Serenity_Crew_IsEmptyWhenDefaultConstructed()
        {
            var serenity = new Serenity();

            serenity.Crew.Outlaws.Should().BeEmpty();
            serenity.Crew.Passengers.Should().BeEmpty();
        }
    }
}
