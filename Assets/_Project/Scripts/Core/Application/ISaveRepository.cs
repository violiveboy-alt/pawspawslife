using AnimaLife.Domain;

namespace AnimaLife.Application
{
    /// <summary>Persistence boundary. Implementations decide where and how saves are stored.</summary>
    public interface ISaveRepository<TPayload>
    {
        void Save(string slot, SaveEnvelope<TPayload> envelope);
        SaveEnvelope<TPayload> Load(string slot);
        bool Exists(string slot);
        bool Delete(string slot);
    }
}