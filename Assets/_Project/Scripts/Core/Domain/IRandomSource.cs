namespace AnimaLife.Domain
{
    public interface IRandomSource
    {
        ulong NextUInt64();
        int NextInt(int minInclusive, int maxExclusive);
        double NextDouble();
    }
}
