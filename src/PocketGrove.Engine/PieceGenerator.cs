using System;

namespace PocketGrove.Engine
{
    public sealed class PieceGenerator
    {
        private readonly DeterministicRandom _random;

        public PieceGenerator(uint seed)
        {
            _random = new DeterministicRandom(seed);
        }

        public uint State => _random.State;

        public PieceDefinition[] GenerateTray()
        {
            var tray = new PieceDefinition[3];
            for (var index = 0; index < tray.Length; index++)
            {
                tray[index] = PieceLibrary.All[_random.NextInt(PieceLibrary.All.Count)];
            }

            return tray;
        }
    }
}

