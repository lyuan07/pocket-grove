using System;
using System.Collections.Generic;

namespace PocketGrove.Engine
{
    public sealed class BoardState
    {
        private readonly bool[,] _occupied;

        public BoardState(int height = 8, int width = 8, IEnumerable<GridPosition>? occupied = null)
        {
            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height));
            }

            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width));
            }

            Height = height;
            Width = width;
            _occupied = new bool[height, width];

            if (occupied == null)
            {
                return;
            }

            foreach (var cell in occupied)
            {
                EnsureInside(cell);
                _occupied[cell.Row, cell.Column] = true;
            }
        }

        public int Height { get; }

        public int Width { get; }

        public bool IsOccupied(GridPosition position)
        {
            EnsureInside(position);
            return _occupied[position.Row, position.Column];
        }

        public bool CanPlace(PieceDefinition piece, GridPosition origin)
        {
            if (piece == null)
            {
                throw new ArgumentNullException(nameof(piece));
            }

            foreach (var relative in piece.Cells)
            {
                var row = origin.Row + relative.Row;
                var column = origin.Column + relative.Column;
                if (row < 0 || row >= Height || column < 0 || column >= Width)
                {
                    return false;
                }

                if (_occupied[row, column])
                {
                    return false;
                }
            }

            return true;
        }

        public bool HasPlacement(PieceDefinition piece)
        {
            if (piece == null)
            {
                throw new ArgumentNullException(nameof(piece));
            }

            for (var row = 0; row < Height; row++)
            {
                for (var column = 0; column < Width; column++)
                {
                    if (CanPlace(piece, new GridPosition(row, column)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public BoardPlacementResult Place(PieceDefinition piece, GridPosition origin)
        {
            if (!CanPlace(piece, origin))
            {
                throw new InvalidOperationException("The piece cannot be placed at the requested origin.");
            }

            foreach (var relative in piece.Cells)
            {
                _occupied[origin.Row + relative.Row, origin.Column + relative.Column] = true;
            }

            var completedRows = FindCompletedRows();
            var completedColumns = FindCompletedColumns();
            Clear(completedRows, completedColumns);

            return new BoardPlacementResult(piece.Cells.Count, completedRows, completedColumns);
        }

        public int OccupiedCellCount()
        {
            var count = 0;
            for (var row = 0; row < Height; row++)
            {
                for (var column = 0; column < Width; column++)
                {
                    if (_occupied[row, column])
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private List<int> FindCompletedRows()
        {
            var rows = new List<int>();
            for (var row = 0; row < Height; row++)
            {
                var complete = true;
                for (var column = 0; column < Width; column++)
                {
                    if (!_occupied[row, column])
                    {
                        complete = false;
                        break;
                    }
                }

                if (complete)
                {
                    rows.Add(row);
                }
            }

            return rows;
        }

        private List<int> FindCompletedColumns()
        {
            var columns = new List<int>();
            for (var column = 0; column < Width; column++)
            {
                var complete = true;
                for (var row = 0; row < Height; row++)
                {
                    if (!_occupied[row, column])
                    {
                        complete = false;
                        break;
                    }
                }

                if (complete)
                {
                    columns.Add(column);
                }
            }

            return columns;
        }

        private void Clear(IReadOnlyList<int> rows, IReadOnlyList<int> columns)
        {
            foreach (var row in rows)
            {
                for (var column = 0; column < Width; column++)
                {
                    _occupied[row, column] = false;
                }
            }

            foreach (var column in columns)
            {
                for (var row = 0; row < Height; row++)
                {
                    _occupied[row, column] = false;
                }
            }
        }

        private void EnsureInside(GridPosition position)
        {
            if (position.Row < 0 || position.Row >= Height || position.Column < 0 || position.Column >= Width)
            {
                throw new ArgumentOutOfRangeException(nameof(position), $"Position {position} is outside the board.");
            }
        }
    }
}

