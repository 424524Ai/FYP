// Owns immutable initial cells and a reproducible legal-move witness; never stores player progress.
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EscapeTheOffice.Randomization
{
    public sealed class LogoPuzzleConfiguration
    {
        public IReadOnlyList<int> InitialCells { get; }
        public IReadOnlyList<int> Witness { get; }
        public int Attempts { get; }
        public int FallbackIndex { get; }
        public bool UsedFallback => FallbackIndex >= 0;
        public LogoPuzzleConfiguration(IEnumerable<int> cells, IEnumerable<int> witness, int attempts, int fallbackIndex = -1)
        {
            InitialCells = cells == null ? null : new ReadOnlyCollection<int>(cells.ToArray());
            Witness = witness == null ? null : new ReadOnlyCollection<int>(witness.ToArray());
            Attempts = attempts; FallbackIndex = fallbackIndex;
        }
    }
}
