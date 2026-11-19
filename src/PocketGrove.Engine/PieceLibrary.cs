using System.Collections.Generic;

namespace PocketGrove.Engine
{
    public static class PieceLibrary
    {
        public static readonly PieceDefinition Single = new PieceDefinition(
            "single",
            new GridPosition(0, 0));

        public static readonly PieceDefinition DiagonalDownRight = new PieceDefinition(
            "diagonal-down-right-2",
            new GridPosition(0, 0),
            new GridPosition(1, 1));

        private static readonly PieceDefinition[] Pieces =
        {
            Single,
            new PieceDefinition("domino-horizontal", new GridPosition(0, 0), new GridPosition(0, 1)),
            new PieceDefinition("domino-vertical", new GridPosition(0, 0), new GridPosition(1, 0)),
            new PieceDefinition("tri-horizontal", new GridPosition(0, 0), new GridPosition(0, 1), new GridPosition(0, 2)),
            new PieceDefinition("tri-vertical", new GridPosition(0, 0), new GridPosition(1, 0), new GridPosition(2, 0)),
            new PieceDefinition("square-2", new GridPosition(0, 0), new GridPosition(0, 1), new GridPosition(1, 0), new GridPosition(1, 1)),
            new PieceDefinition("l-3", new GridPosition(0, 0), new GridPosition(1, 0), new GridPosition(1, 1)),
            new PieceDefinition("l-3-mirror", new GridPosition(0, 1), new GridPosition(1, 0), new GridPosition(1, 1)),
            new PieceDefinition("line-4-horizontal", new GridPosition(0, 0), new GridPosition(0, 1), new GridPosition(0, 2), new GridPosition(0, 3)),
            new PieceDefinition("line-4-vertical", new GridPosition(0, 0), new GridPosition(1, 0), new GridPosition(2, 0), new GridPosition(3, 0)),
            new PieceDefinition("t-4", new GridPosition(0, 0), new GridPosition(0, 1), new GridPosition(0, 2), new GridPosition(1, 1)),
            DiagonalDownRight
        };

        public static IReadOnlyList<PieceDefinition> All => Pieces;
    }
}
