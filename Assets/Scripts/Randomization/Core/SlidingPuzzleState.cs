// Keeps mutable run progress separate from the immutable initial configuration and UI lifetime.
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EscapeTheOffice.Randomization
{
    public sealed class SlidingPuzzleState
    {
        private readonly int[] initial, current;
        public IReadOnlyList<int> Cells { get; }
        public bool IsCompleted { get; private set; }
        public int EmptyIndex => Array.IndexOf(current, 0);
        public SlidingPuzzleState(LogoPuzzleConfiguration configuration)
        {
            var errors = LogoPuzzleValidator.Validate(configuration);
            if (errors.Count != 0) throw new ArgumentException(string.Join(" ", errors));
            initial = configuration.InitialCells.ToArray(); current = (int[])initial.Clone();
            Cells = new ReadOnlyCollection<int>(current);
        }
        public bool TryMove(int index)
        {
            int empty = EmptyIndex;
            if (IsCompleted || index < 0 || index >= 9 || current[index] == 0 ||
                Math.Abs(index / 3 - empty / 3) + Math.Abs(index % 3 - empty % 3) != 1) return false;
            current[empty] = current[index]; current[index] = 0;
            IsCompleted = current.SequenceEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 0 });
            return true;
        }
        public bool Reset()
        {
            if (IsCompleted) return false;
            Array.Copy(initial, current, 9); return true;
        }
    }
}
