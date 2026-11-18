using System;
using PocketGrove.Engine;

namespace PocketGrove.UnityAdapter
{
    public sealed class BoardCoordinateMapper
    {
        public BoardCoordinateMapper(
            float left,
            float top,
            float cellSize,
            int rows = 8,
            int columns = 8)
        {
            if (cellSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cellSize));
            }

            if (rows <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(rows));
            }

            if (columns <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(columns));
            }

            Left = left;
            Top = top;
            CellSize = cellSize;
            Rows = rows;
            Columns = columns;
        }

        public float Left { get; }

        public float Top { get; }

        public float CellSize { get; }

        public int Rows { get; }

        public int Columns { get; }

        public bool TryMapPieceCenter(
            float pointerX,
            float pointerY,
            int pieceRows,
            int pieceColumns,
            out GridPosition origin)
        {
            if (pieceRows <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pieceRows));
            }

            if (pieceColumns <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pieceColumns));
            }

            var topLeftX = pointerX - (pieceColumns * CellSize * 0.5f);
            var topLeftY = pointerY - (pieceRows * CellSize * 0.5f);
            var column = (int)Math.Round((topLeftX - Left) / CellSize, MidpointRounding.AwayFromZero);
            var row = (int)Math.Round((topLeftY - Top) / CellSize, MidpointRounding.AwayFromZero);

            origin = new GridPosition(row, column);
            return row >= 0 &&
                   column >= 0 &&
                   row + pieceRows <= Rows &&
                   column + pieceColumns <= Columns;
        }
    }
}
