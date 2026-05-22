using Game.GameMat;
using Game.Player;

namespace Game
{
    /// <summary>
    /// Represents a game of Firefly: Shiny Dice.
    /// 1–5 players, 3 rounds, most VP wins.
    /// </summary>
    public class FireflyGame
    {
        public const int TotalRounds = 3;
        public const int MinPlayers = 1;
        public const int MaxPlayers = 5;

        public FireflyGame(IEnumerable<Player.Player> players)
        {
            Players = players.ToList();

            if (Players.Count < MinPlayers || Players.Count > MaxPlayers)
                throw new ArgumentOutOfRangeException(nameof(players), $"Player count must be between {MinPlayers} and {MaxPlayers}.");

            CurrentRound = 1;
            CurrentPlayerIndex = 0;
            Mat = new Mat();
        }

        /// <summary>
        /// All players in turn order
        /// </summary>
        public IReadOnlyList<Player.Player> Players { get; }

        /// <summary>
        /// Current round number (1–3)
        /// </summary>
        public int CurrentRound { get; private set; }

        /// <summary>
        /// Index into Players for whose turn it currently is
        /// </summary>
        public int CurrentPlayerIndex { get; private set; }

        /// <summary>
        /// The active player
        /// </summary>
        public Player.Player CurrentPlayer => Players[CurrentPlayerIndex];

        /// <summary>
        /// The shared game board for the current turn
        /// </summary>
        public Mat Mat { get; private set; }

        /// <summary>
        /// Whether the game has ended (all 3 rounds complete)
        /// </summary>
        public bool IsGameOver => CurrentRound > TotalRounds;

        /// <summary>
        /// Advances to the next player's turn, incrementing the round when all players have gone.
        /// Resets the board for the new turn.
        /// </summary>
        public void AdvanceTurn()
        {
            CurrentPlayerIndex++;

            if (CurrentPlayerIndex >= Players.Count)
            {
                CurrentPlayerIndex = 0;
                CurrentRound++;
            }

            if (!IsGameOver)
                Mat = new Mat();
        }

        /// <summary>
        /// Returns players ranked by TotalVP descending.
        /// Call only after IsGameOver is true.
        /// </summary>
        public IEnumerable<Player.Player> GetFinalStandings()
        {
            return Players.OrderByDescending(p => p.TotalVP);
        }
    }
}
