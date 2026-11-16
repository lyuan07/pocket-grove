using System;
using System.Collections.Generic;

namespace PocketGrove.Engine
{
    public sealed class BoardPlacementResult
    {
        public BoardPlacementResult(
            int placedCellCount,
            IReadOnlyList<int> clearedRows,
            IReadOnlyList<int> clearedColumns)
        {
            PlacedCellCount = placedCellCount;
            ClearedRows = clearedRows ?? throw new ArgumentNullException(nameof(clearedRows));
            ClearedColumns = clearedColumns ?? throw new ArgumentNullException(nameof(clearedColumns));
        }

        public int PlacedCellCount { get; }

        public IReadOnlyList<int> ClearedRows { get; }

        public IReadOnlyList<int> ClearedColumns { get; }

        public int ClearedLineCount => ClearedRows.Count + ClearedColumns.Count;
    }
}

