// Independently proves each local board contract by permutation/parity checks and witness replay.
using System;
using System.Collections.Generic;
using System.Linq;

namespace EscapeTheOffice.Randomization
{
    public static class LogoPuzzleValidator
    {
        public static int Manhattan(IReadOnlyList<int> cells)
        {
            int total = 0;
            for (int i = 0; i < cells.Count; i++)
                if (cells[i] != 0) total += Math.Abs(i / 3 - (cells[i] - 1) / 3) + Math.Abs(i % 3 - (cells[i] - 1) % 3);
            return total;
        }
        public static IReadOnlyList<string> Validate(LogoPuzzleConfiguration configuration)
        {
            var errors = new List<string>();
            if (configuration == null) { errors.Add("Logo puzzle configuration is required."); return errors; }
            var cells = configuration.InitialCells;
            if (cells == null || cells.Count != 9 || !cells.OrderBy(x => x).SequenceEqual(Enumerable.Range(0, 9)))
            { errors.Add("Logo puzzle must contain exactly one of each tile 0–8."); return errors; }
            if (cells.SequenceEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 0 })) errors.Add("Initial logo puzzle cannot be solved.");
            int inversions = 0;
            for (int i = 0; i < 9; i++) for (int j = i + 1; j < 9; j++)
                if (cells[i] != 0 && cells[j] != 0 && cells[i] > cells[j]) inversions++;
            if (inversions % 2 != 0) errors.Add("Logo puzzle parity is unsolvable.");
            int distance = Manhattan(cells);
            if (distance < 8 || distance > 12) errors.Add("Logo puzzle Manhattan distance must be 8–12.");
            if (configuration.Attempts < 0 || configuration.Attempts > 32 ||
                (!configuration.UsedFallback && configuration.Attempts == 0) ||
                configuration.FallbackIndex < -1 || configuration.FallbackIndex >= 4)
                errors.Add("Logo puzzle generation evidence is invalid.");
            if (configuration.Witness == null || configuration.Witness.Count != 18)
            { errors.Add("Logo puzzle requires an 18-move legal witness."); return errors; }
            var replay = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 0 }; int empty = 8, previousEmpty = -1;
            foreach (int index in configuration.Witness)
            {
                if (index < 0 || index >= 9 || index == previousEmpty ||
                    Math.Abs(index / 3 - empty / 3) + Math.Abs(index % 3 - empty % 3) != 1)
                { errors.Add("Logo puzzle witness contains an illegal or reversing move."); return errors; }
                replay[empty] = replay[index]; replay[index] = 0; previousEmpty = empty; empty = index;
            }
            if (!replay.SequenceEqual(cells)) errors.Add("Logo puzzle witness does not produce its stored layout.");
            return errors;
        }
    }
}
