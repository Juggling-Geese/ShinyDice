using Game.Dice.Crew;

namespace Game.GameMat
{
    /// <summary>
    /// Represents a <see cref="CargoHold"/>
    /// </summary>
    public class CargoHold : GameMatCrewContainer
    {
        /// <summary>
        /// Creates a <see cref="CargoHold"/>
        /// </summary>
        public CargoHold()
        {
        }

        public CargoHold(CrewDice crew) : base(crew)
        {
        }

        /// <summary>
        /// The crew locked in the cargo hold by Saffron
        /// </summary>
        public CrewDice Crew => _crew;
    }
}
