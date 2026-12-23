// Applies approved-pool rules without accessing scenes or treating candidates as approved seeds.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EscapeTheOffice.Randomization
{
    public enum SeedMode { DevelopmentCandidate, ApprovedRandom, ApprovedCustom }

    public static class SeedPolicy
    {
        public static bool TryParseSeed(string text, out int seed)
        {
            return int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out seed) && seed >= 0;
        }

        private static int[] ValidatePool(IEnumerable<int> pool)
        {
            if (pool == null) throw new ArgumentException("Approved Seed Pool is required.");
            var values = pool.ToArray();
            if (values.Length == 0) throw new ArgumentException("Approved Seed Pool is empty.");
            if (values.Any(x => x < 0) || values.Distinct().Count() != values.Length)
                throw new ArgumentException("Approved Seed Pool contains invalid or duplicate seeds.");
            Array.Sort(values);
            return values;
        }

        public static int SelectApprovedSeed(IEnumerable<int> pool, int? previousSeed, Func<int, int> chooseIndex)
        {
            var values = ValidatePool(pool);
            if (values.Length > 1 && previousSeed.HasValue)
                values = values.Where(x => x != previousSeed.Value).ToArray();
            if (chooseIndex == null) throw new ArgumentNullException(nameof(chooseIndex));
            int index = chooseIndex(values.Length);
            if (index < 0 || index >= values.Length) throw new ArgumentOutOfRangeException(nameof(chooseIndex));
            return values[index];
        }

        public static int ResolveCustomSeed(string text, IEnumerable<int> pool, bool developmentCandidate)
        {
            int seed;
            if (!TryParseSeed(text, out seed)) throw new ArgumentException("Invalid non-negative int seed.");
            if (!developmentCandidate && !ValidatePool(pool).Contains(seed))
                throw new ArgumentException("Custom Seed is not approved.");
            return seed;
        }

        // This only preserves data identity; it does not reset inventory, puzzles or the scene.
        public static RunConfiguration ConfigurationForRestart(RunConfiguration current)
        {
            if (current == null) throw new ArgumentNullException(nameof(current));
            return current;
        }
    }
}
