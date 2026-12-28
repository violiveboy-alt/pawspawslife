namespace AnimaLife.Domain
{
    public interface ITickSystem
    {
        int Order { get; }
        void Tick(SimulationTick currentTick);
    }
}
