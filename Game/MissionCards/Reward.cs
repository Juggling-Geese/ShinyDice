namespace Game.MissionCards
{
    /// <summary>
    /// Represents a <see cref="Reward"/>
    /// </summary>
    /// <param name="reward">The description of the reward</param>
    /// <param name="victoryPoints">The VP value of the reward</param>
    public class Reward(string reward, int victoryPoints = 0)
    {
        /// <summary>
        /// Creates a <see cref="Reward"/>
        /// </summary>
        public Reward() : this(String.Empty)
        {
        }

        /// <summary>
        /// The description
        /// </summary>
        public string Description { get; set; } = reward;

        /// <summary>
        /// The Victory Points earned for completing this mission
        /// </summary>
        public int VictoryPoints { get; set; } = victoryPoints;

        /// <inherit />
        public override bool Equals(object? obj)
        {
            var reward = obj as Reward;

            if (reward is null) return false;

            if (Description != reward.Description) return false;
            if (VictoryPoints != reward.VictoryPoints) return false;

            return true;
        }
    }
}
