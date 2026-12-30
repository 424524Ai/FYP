// Provides isolated PCG-XSH-RR 64/32 generation and unbiased bounded choices.
// C# adaptation of pcg-c-basic: Copyright 2014 Melissa O'Neill.
// Modified for this project: C# types, checked-input guards and explicit unchecked arithmetic.
// Licensed under Apache-2.0; see docs/licenses/pcg-c-basic-LICENSE.txt.
// Source: https://github.com/imneme/pcg-c-basic/blob/master/pcg_basic.c
using System;

namespace EscapeTheOffice.Randomization
{
    public sealed class DeterministicRandom
    {
        // Version 2 preserves streams 54/55 and adds independent department data on 56.
        public const ulong PasswordStream = 54UL;
        public const ulong PlacementStream = 55UL;
        public const ulong DepartmentStream = 56UL;
        public const ulong LogoStream = 57UL;
        private ulong state;
        private readonly ulong increment;

        public DeterministicRandom(ulong initialState, ulong stream)
        {
            unchecked
            {
                state = 0;
                increment = (stream << 1) | 1UL;
                NextUInt();
                state += initialState;
                NextUInt();
            }
        }

        public static DeterministicRandom ForSeed(int seed, ulong stream)
        {
            if (seed < 0) throw new ArgumentOutOfRangeException(nameof(seed));
            return new DeterministicRandom((ulong)seed, stream);
        }

        public uint NextUInt()
        {
            unchecked
            {
                ulong oldState = state;
                state = oldState * 6364136223846793005UL + increment;
                uint shifted = (uint)(((oldState >> 18) ^ oldState) >> 27);
                int rotation = (int)(oldState >> 59);
                return (shifted >> rotation) | (shifted << ((-rotation) & 31));
            }
        }

        public uint NextBounded(uint bound)
        {
            if (bound == 0) throw new ArgumentOutOfRangeException(nameof(bound));
            // Reject the incomplete range instead of introducing modulo bias.
            uint threshold = unchecked(0U - bound) % bound;
            while (true)
            {
                uint value = NextUInt();
                if (value >= threshold) return value % bound;
            }
        }
    }
}
