using System;
using System.Collections.Generic;
using PocketGrove.Engine;

namespace PocketGrove.Engine.Tests
{
    internal static class Program
    {
        private static readonly List<string> Passed = new List<string>();

        private static int Main()
        {
            try
            {
                Run("same seed produces same trays", SameSeedProducesSameTrays);
                Run("invalid placement leaves board unchanged", InvalidPlacementLeavesBoardUnchanged);
                Run("diagonal piece occupies only diagonal cells", DiagonalPieceOccupiesOnlyDiagonalCells);
                Run("completed row clears and scores", CompletedRowClearsAndScores);
                Run("completed column clears and scores", CompletedColumnClearsAndScores);
                Run("row and column clear simultaneously", RowAndColumnClearSimultaneously);
                Run("consecutive clears earn and reset combo", ConsecutiveClearsEarnAndResetCombo);
                Run("tray refreshes after third piece", TrayRefreshesAfterThirdPiece);
                Run("game over requires no legal remaining piece", GameOverRequiresNoLegalRemainingPiece);
                Run("recorded editor run reaches game over", RecordedEditorRunReachesGameOver);
                Run("zero seed is rejected", ZeroSeedIsRejected);

                Console.WriteLine($"PASS: {Passed.Count} deterministic puzzle-engine scenarios.");
                foreach (var scenario in Passed)
                {
                    Console.WriteLine($"  - {scenario}");
                }

                return 0;
            }
            catch (Exception error)
            {
                Console.Error.WriteLine($"FAIL: {error.Message}");
                Console.Error.WriteLine(error);
                return 1;
            }
        }

        private static void SameSeedProducesSameTrays()
        {
            var left = new PieceGenerator(123456u);
            var right = new PieceGenerator(123456u);

            for (var trayIndex = 0; trayIndex < 20; trayIndex++)
            {
                var leftTray = left.GenerateTray();
                var rightTray = right.GenerateTray();
                for (var pieceIndex = 0; pieceIndex < 3; pieceIndex++)
                {
                    Equal(leftTray[pieceIndex].Id, rightTray[pieceIndex].Id, "Piece sequence diverged.");
                }
            }
        }

        private static void InvalidPlacementLeavesBoardUnchanged()
        {
            var board = new BoardState(occupied: new[] { new GridPosition(0, 0) });
            False(board.CanPlace(PieceLibrary.Single, new GridPosition(0, 0)), "Overlap should be rejected.");
            False(board.CanPlace(PieceLibrary.Single, new GridPosition(-1, 0)), "Out-of-bounds placement should be rejected.");

            Throws<InvalidOperationException>(() => board.Place(PieceLibrary.Single, new GridPosition(0, 0)));
            Equal(1, board.OccupiedCellCount(), "Rejected placement changed the board.");
        }

        private static void DiagonalPieceOccupiesOnlyDiagonalCells()
        {
            var board = new BoardState();
            board.Place(PieceLibrary.DiagonalDownRight, new GridPosition(2, 3));

            Equal(2, board.OccupiedCellCount(), "Diagonal piece should occupy exactly two cells.");
            True(board.IsOccupied(new GridPosition(2, 3)), "Diagonal piece is missing its upper-left cell.");
            True(board.IsOccupied(new GridPosition(3, 4)), "Diagonal piece is missing its lower-right cell.");
            False(board.IsOccupied(new GridPosition(2, 4)), "Diagonal piece filled its upper-right gap.");
            False(board.IsOccupied(new GridPosition(3, 3)), "Diagonal piece filled its lower-left gap.");
        }

        private static void CompletedRowClearsAndScores()
        {
            var occupied = new List<GridPosition>();
            for (var column = 0; column < 7; column++)
            {
                occupied.Add(new GridPosition(0, column));
            }

            var game = new PuzzleGame(
                7u,
                new BoardState(occupied: occupied),
                new[] { PieceLibrary.Single });

            var result = game.PlacePiece(0, new GridPosition(0, 7));

            Equal(1, result.Placement.ClearedRows.Count, "Expected one completed row.");
            Equal(0, result.Placement.ClearedColumns.Count, "Expected no completed column.");
            Equal(11, result.ScoreDelta, "Unexpected score for one placed cell and one cleared line.");
            Equal(0, game.Board.OccupiedCellCount(), "Cleared row still contains occupied cells.");
            Equal(1, result.Combo, "First clearing move should start combo one.");
        }

        private static void CompletedColumnClearsAndScores()
        {
            var occupied = new List<GridPosition>();
            for (var row = 0; row < 7; row++)
            {
                occupied.Add(new GridPosition(row, 0));
            }

            var game = new PuzzleGame(
                11u,
                new BoardState(occupied: occupied),
                new[] { PieceLibrary.Single });

            var result = game.PlacePiece(0, new GridPosition(7, 0));

            Equal(0, result.Placement.ClearedRows.Count, "Expected no completed row.");
            Equal(1, result.Placement.ClearedColumns.Count, "Expected one completed column.");
            Equal(11, result.ScoreDelta, "Unexpected score for one placed cell and one cleared column.");
            Equal(0, game.Board.OccupiedCellCount(), "Cleared column still contains occupied cells.");
            Equal(1, result.Combo, "First column-clearing move should start combo one.");
        }

        private static void RowAndColumnClearSimultaneously()
        {
            var occupied = new List<GridPosition>();
            for (var index = 1; index < 8; index++)
            {
                occupied.Add(new GridPosition(0, index));
                occupied.Add(new GridPosition(index, 0));
            }

            var game = new PuzzleGame(
                13u,
                new BoardState(occupied: occupied),
                new[] { PieceLibrary.Single });

            var result = game.PlacePiece(0, new GridPosition(0, 0));

            Equal(1, result.Placement.ClearedRows.Count, "Expected one completed row.");
            Equal(1, result.Placement.ClearedColumns.Count, "Expected one completed column.");
            Equal(21, result.ScoreDelta, "Unexpected simultaneous-clear score.");
            Equal(0, game.Board.OccupiedCellCount(), "Simultaneous clear left occupied cells.");
        }

        private static void ConsecutiveClearsEarnAndResetCombo()
        {
            var occupied = new List<GridPosition>();
            for (var column = 0; column < 7; column++)
            {
                occupied.Add(new GridPosition(0, column));
                occupied.Add(new GridPosition(1, column));
            }

            var game = new PuzzleGame(
                33u,
                new BoardState(occupied: occupied),
                new[] { PieceLibrary.Single, PieceLibrary.Single, PieceLibrary.Single });

            var first = game.PlacePiece(0, new GridPosition(0, 7));
            var second = game.PlacePiece(1, new GridPosition(1, 7));
            var third = game.PlacePiece(2, new GridPosition(2, 0));

            Equal(11, first.ScoreDelta, "First clear score is incorrect.");
            Equal(1, first.Combo, "First clear should start combo one.");
            Equal(16, second.ScoreDelta, "Second consecutive clear should include a five-point bonus.");
            Equal(2, second.Combo, "Second consecutive clear should advance combo two.");
            Equal(1, third.ScoreDelta, "Non-clearing placement should score only the placed cell.");
            Equal(0, third.Combo, "Non-clearing placement should reset the combo.");
        }

        private static void TrayRefreshesAfterThirdPiece()
        {
            var game = new PuzzleGame(
                99u,
                initialTray: new[] { PieceLibrary.Single, PieceLibrary.Single, PieceLibrary.Single });

            False(game.PlacePiece(0, new GridPosition(0, 0)).TrayRefreshed, "Tray refreshed after one piece.");
            False(game.PlacePiece(1, new GridPosition(0, 1)).TrayRefreshed, "Tray refreshed after two pieces.");
            True(game.PlacePiece(2, new GridPosition(0, 2)).TrayRefreshed, "Tray did not refresh after three pieces.");

            for (var index = 0; index < 3; index++)
            {
                True(game.Tray[index] != null, "Refreshed tray contains an empty slot.");
            }
        }

        private static void GameOverRequiresNoLegalRemainingPiece()
        {
            var occupied = new List<GridPosition>();
            for (var row = 0; row < 8; row++)
            {
                for (var column = 0; column < 8; column++)
                {
                    if (row != 7 || column != 7)
                    {
                        occupied.Add(new GridPosition(row, column));
                    }
                }
            }

            var square = PieceLibrary.All[5];
            var blocked = new PuzzleGame(21u, new BoardState(occupied: occupied), new[] { square });
            True(blocked.IsGameOver, "Game should be over when the remaining piece cannot fit.");

            var playable = new PuzzleGame(21u, new BoardState(occupied: occupied), new[] { PieceLibrary.Single });
            False(playable.IsGameOver, "Game should continue when one remaining piece fits.");
        }

        private static void RecordedEditorRunReachesGameOver()
        {
            var game = new PuzzleGame(2025121447u);
            var moves = new[]
            {
                (TrayIndex: 2, Row: 2, Column: 1),
                (TrayIndex: 1, Row: 6, Column: 3),
                (TrayIndex: 0, Row: 1, Column: 4),
                (TrayIndex: 1, Row: 4, Column: 6),
                (TrayIndex: 0, Row: 4, Column: 1),
                (TrayIndex: 2, Row: 5, Column: 0),
                (TrayIndex: 1, Row: 3, Column: 3),
                (TrayIndex: 0, Row: 0, Column: 6),
                (TrayIndex: 2, Row: 0, Column: 2),
                (TrayIndex: 1, Row: 7, Column: 3)
            };

            foreach (var move in moves)
            {
                game.PlacePiece(move.TrayIndex, new GridPosition(move.Row, move.Column));
            }

            True(game.IsGameOver, "Recorded editor run did not reach game over.");
            Equal(10, game.MoveCount, "Recorded editor run ended after an unexpected number of moves.");
            Equal(25, game.Score, "Recorded editor run ended with an unexpected score.");
        }

        private static void ZeroSeedIsRejected()
        {
            Throws<ArgumentOutOfRangeException>(() => new PieceGenerator(0));
        }

        private static void Run(string name, Action test)
        {
            test();
            Passed.Add(name);
        }

        private static void True(bool condition, string message)
        {
            if (!condition)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static void False(bool condition, string message)
        {
            True(!condition, message);
        }

        private static void Equal<T>(T expected, T actual, string message)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new InvalidOperationException($"{message} Expected {expected}; received {actual}.");
            }
        }

        private static void Throws<TException>(Action action)
            where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException)
            {
                return;
            }

            throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
        }
    }
}
