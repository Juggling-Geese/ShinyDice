namespace Game.Player
{
    public class Player
    {
        public string Name { get; set; } = string.Empty;
        public Color Color { get; set; } = Color.White;

        /// <summary>
        /// VP banked from completed turns (Lay Low)
        /// </summary>
        public int BankedVP { get; set; } = 0;

        /// <summary>
        /// VP accumulated this turn — lost if foes are not cleared; merged into BankedVP on Lay Low
        /// </summary>
        public int CurrentTurnVP { get; set; } = 0;

        /// <summary>
        /// Total VP for display purposes
        /// </summary>
        public int TotalVP => BankedVP + CurrentTurnVP;

        public int Supplies { get; set; } = 0;
    }
}
