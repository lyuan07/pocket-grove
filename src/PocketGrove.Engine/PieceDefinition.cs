using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace PocketGrove.Engine
{
    public sealed class PieceDefinition
    {
        private readonly ReadOnlyCollection<GridPosition> _cells;

        public PieceDefinition(string id, params GridPosition[] cells)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("A piece ID is required.", nameof(id));
            }

            if (cells == null || cells.Length == 0)
            {
                throw new ArgumentException("A piece must contain at least one cell.", nameof(cells));
            }

            var seen = new HashSet<GridPosition>();
            foreach (var cell in cells)
            {
                if (cell.Row < 0 || cell.Column < 0)
                {
                    throw new ArgumentException("Piece coordinates must be nonnegative.", nameof(cells));
                }

                if (!seen.Add(cell))
                {
                    throw new ArgumentException($"Piece contains duplicate cell {cell}.", nameof(cells));
                }
            }

            Id = id;
            _cells = Array.AsReadOnly((GridPosition[])cells.Clone());
        }

        public string Id { get; }

        public IReadOnlyList<GridPosition> Cells => _cells;

        public override string ToString()
        {
            return Id;
        }
    }
}

