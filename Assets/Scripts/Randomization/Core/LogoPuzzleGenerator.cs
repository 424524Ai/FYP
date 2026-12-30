// Bounded legal walks use only PCG32 stream 57; four certified paths avoid a single fixed fallback.
using System;
using System.Collections.Generic;
using System.Linq;

namespace EscapeTheOffice.Randomization
{
    public static class LogoPuzzleGenerator
    {
        public const int MaximumAttempts = 32;
        public const int ScrambleMoves = 18;
        public const int FallbackCount = 4;
        private static readonly int[][] fallbackWitnesses =
        {
            new[]{5,2,1,0,3,6,7,8,5,2,1,0,3,4,5,8,7,6},
            new[]{7,4,5,2,1,0,3,6,7,8,5,4,7,6,3,4,1,0},
            new[]{5,2,1,4,5,2,1,4,5,8,7,6,3,4,7,6,3,4},
            new[]{5,2,1,4,5,2,1,0,3,4,7,6,3,4,7,6,3,4}
        };

        // A lower attempt budget is useful for deterministic development/testing of the fallback path.
        public static LogoPuzzleConfiguration Generate(int seed, int attemptBudget = MaximumAttempts)
        {
            if (attemptBudget < 0 || attemptBudget > MaximumAttempts) throw new ArgumentOutOfRangeException(nameof(attemptBudget));
            var random = DeterministicRandom.ForSeed(seed, DeterministicRandom.LogoStream);
            for (int attempt = 1; attempt <= attemptBudget; attempt++)
            {
                var cells = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 0 }; int empty = 8, previous = -1;
                var witness = new List<int>();
                for (int move = 0; move < ScrambleMoves; move++)
                {
                    // Fixed Up, Right, Down, Left order; no scene discovery, hash ordering or global RNG.
                    var candidates = new[] { empty - 3, empty + 1, empty + 3, empty - 1 }.Where(i =>
                        i >= 0 && i < 9 && i != previous && Math.Abs(i / 3 - empty / 3) + Math.Abs(i % 3 - empty % 3) == 1).ToArray();
                    int next = candidates[(int)random.NextBounded((uint)candidates.Length)];
                    cells[empty] = cells[next]; cells[next] = 0; previous = empty; empty = next; witness.Add(next);
                }
                var candidate = new LogoPuzzleConfiguration(cells, witness, attempt);
                if (LogoPuzzleValidator.Validate(candidate).Count == 0) return candidate;
            }
            int fallback = (int)random.NextBounded(FallbackCount);
            var path = fallbackWitnesses[fallback]; var board = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 0 }; int blank = 8;
            foreach (int next in path) { board[blank] = board[next]; board[next] = 0; blank = next; }
            var result = new LogoPuzzleConfiguration(board, path, attemptBudget, fallback);
            var errors = LogoPuzzleValidator.Validate(result);
            if (errors.Count != 0) throw new InvalidOperationException(string.Join(" ", errors));
            return result;
        }
    }
}
