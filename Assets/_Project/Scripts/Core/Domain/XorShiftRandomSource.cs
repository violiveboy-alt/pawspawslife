using System;

namespace AnimaLife.Domain
{
    /// <summary>A small deterministic PRNG. Not intended for cryptographic use.</summary>
    public sealed class XorShiftRandomSource : IRandomSource
    {
        private ulong _state;

        public XorShiftRandomSource(ulong seed)
        {
            _state = seed == 0UL ? 0x9E3779B97F4A7C15UL : seed;
        }

        public ulong NextUInt64()
        {
            ulong value = _state;
            value ^= value >> 12;
            value ^= value << 25;
            value ^= value >> 27;
            _state = value;
            return value * 2685821657736338717UL;
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), "Maximum must be greater than minimum.");

            ulong range = (ulong)((long)maxExclusive - minInclusive);
            ulong limit = ulong.MaxValue - (ulong.MaxValue % range);
            ulong sample;
            do
            {
                sample = NextUInt64();
            } while (sample >= limit);

            return (int)(minInclusive + (long)(sample % range));
        }

        public double NextDouble()
        {
            return (NextUInt64() >> 11) * (1.0 / 9007199254740992.0);
        }
    }
}
