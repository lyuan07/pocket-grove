using System;
using System.Collections.Generic;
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
                EveryPieceTypeHasADistinctColor();
                Console.WriteLine("PASS: 4 Unity-adapter scenarios.");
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

        private static void EveryPieceTypeHasADistinctColor()
        {
            var colors = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var piece in PieceLibrary.All)
            {
                var color = PieceColorPalette.GetHexColor(piece.Id);
                True(colors.Add(color), $"Piece {piece.Id} reused palette color {color}.");
            }

            Equal("#4D96FF", PieceColorPalette.GetHexColor("l-3"), "The right-facing L should be blue.");
            Equal("#55C98A", PieceColorPalette.GetHexColor("l-3-mirror"), "The left-facing L should be green.");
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
