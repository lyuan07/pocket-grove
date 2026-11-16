using System;

namespace PocketGrove.Engine
{
    public sealed class MoveResult
    {
        public MoveResult(
            PieceDefinition piece,
            BoardPlacementResult placement,
            int scoreDelta,
            int totalScore,
            int combo,
            bool trayRefreshed,
            bool isGameOver)
        {
            Piece = piece ?? throw new ArgumentNullException(nameof(piece));
            Placement = placement ?? throw new ArgumentNullException(nameof(placement));
            ScoreDelta = scoreDelta;
            TotalScore = totalScore;
            Combo = combo;
            TrayRefreshed = trayRefreshed;
            IsGameOver = isGameOver;
        }

        public PieceDefinition Piece { get; }

        public BoardPlacementResult Placement { get; }

        public int ScoreDelta { get; }

        public int TotalScore { get; }

        public int Combo { get; }

        public bool TrayRefreshed { get; }

        public bool IsGameOver { get; }
    }
}

