using System;
using System.Collections.Generic;

namespace PocketGrove.Engine
{
    public sealed class PuzzleGame
    {
        private readonly PieceGenerator _generator;
        private readonly PieceDefinition?[] _tray = new PieceDefinition?[3];

        public PuzzleGame(
            uint seed,
            BoardState? board = null,
            IReadOnlyList<PieceDefinition>? initialTray = null)
        {
            Seed = seed;
            Board = board ?? new BoardState();
            _generator = new PieceGenerator(seed);

            if (initialTray == null)
            {
                ReplaceTray(_generator.GenerateTray());
            }
            else
            {
                if (initialTray.Count == 0 || initialTray.Count > _tray.Length)
                {
                    throw new ArgumentException("Initial tray must contain between one and three pieces.", nameof(initialTray));
                }

                for (var index = 0; index < initialTray.Count; index++)
                {
                    _tray[index] = initialTray[index] ?? throw new ArgumentException("Tray pieces cannot be null.", nameof(initialTray));
                }
            }

            IsGameOver = !HasAnyLegalMove();
        }

        public uint Seed { get; }

        public BoardState Board { get; }

        public IReadOnlyList<PieceDefinition?> Tray => _tray;

        public int Score { get; private set; }

        public int Combo { get; private set; }

        public int MoveCount { get; private set; }

        public bool IsGameOver { get; private set; }

        public MoveResult PlacePiece(int trayIndex, GridPosition origin)
        {
            if (IsGameOver)
            {
                throw new InvalidOperationException("The game is over.");
            }

            if (trayIndex < 0 || trayIndex >= _tray.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(trayIndex));
            }

            var piece = _tray[trayIndex] ?? throw new InvalidOperationException("The selected tray slot is empty.");
            var placement = Board.Place(piece, origin);

            Combo = placement.ClearedLineCount > 0 ? Combo + 1 : 0;
            var comboBonus = Combo > 1 ? (Combo - 1) * 5 : 0;
            var scoreDelta = placement.PlacedCellCount + (placement.ClearedLineCount * 10) + comboBonus;
            Score += scoreDelta;
            MoveCount++;
            _tray[trayIndex] = null;

            var trayRefreshed = false;
            if (TrayIsEmpty())
            {
                ReplaceTray(_generator.GenerateTray());
                trayRefreshed = true;
            }

            IsGameOver = !HasAnyLegalMove();
            return new MoveResult(piece, placement, scoreDelta, Score, Combo, trayRefreshed, IsGameOver);
        }

        public bool HasAnyLegalMove()
        {
            foreach (var piece in _tray)
            {
                if (piece != null && Board.HasPlacement(piece))
                {
                    return true;
                }
            }

            return false;
        }

        private bool TrayIsEmpty()
        {
            foreach (var piece in _tray)
            {
                if (piece != null)
                {
                    return false;
                }
            }

            return true;
        }

        private void ReplaceTray(IReadOnlyList<PieceDefinition> pieces)
        {
            if (pieces.Count != _tray.Length)
            {
                throw new ArgumentException("A generated tray must contain exactly three pieces.", nameof(pieces));
            }

            for (var index = 0; index < _tray.Length; index++)
            {
                _tray[index] = pieces[index];
            }
        }
    }
}

