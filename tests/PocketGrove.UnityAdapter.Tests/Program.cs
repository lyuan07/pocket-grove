using System;
using PocketGrove.Engine;
using PocketGrove.UnityAdapter;

namespace PocketGrove.UnityAdapter.Tests
{
    internal static class Program
    {
        private static int Main()
        {
            try
            {
                MapsSingleCellToBoardOrigin();
                MapsMultiCellPieceFromItsCenter();
                RejectsPieceThatWouldCrossBoardEdge();
                Console.WriteLine("PASS: 3 Unity-adapter scenarios.");
                return 0;
            }
            catch (Exception error)
            {
                Console.Error.WriteLine($"FAIL: {error.Message}");
                return 1;
            }
        }

        private static void MapsSingleCellToBoardOrigin()
        {
            var mapper = new BoardCoordinateMapper(100, 200, 50);
            True(mapper.TryMapPieceCenter(125, 225, 1, 1, out var origin), "Expected a legal board position.");
            Equal(new GridPosition(0, 0), origin, "Single cell mapped to the wrong origin.");
        }

        private static void MapsMultiCellPieceFromItsCenter()
        {
            var mapper = new BoardCoordinateMapper(100, 200, 50);
            True(mapper.TryMapPieceCenter(300, 375, 2, 2, out var origin), "Expected a legal multi-cell position.");
            Equal(new GridPosition(3, 3), origin, "Multi-cell piece mapped to the wrong origin.");
        }

        private static void RejectsPieceThatWouldCrossBoardEdge()
        {
            var mapper = new BoardCoordinateMapper(100, 200, 50);
            False(mapper.TryMapPieceCenter(500, 575, 2, 2, out _), "Piece crossing the board edge should be rejected.");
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
            if (!Equals(expected, actual))
            {
                throw new InvalidOperationException($"{message} Expected {expected}; received {actual}.");
            }
        }
    }
}
