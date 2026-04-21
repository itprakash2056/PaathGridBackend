using PaathGridSelfBackend.Entities.MasterSetup;
namespace PaathGridSelfBackend.Interfaces.MasterSetup
{
    public interface ISalutionRepository
    {
        List<Salution> GetAll();
        Salution? GetById(int id);
        void Add(Salution salution);
        void Update(Salution salution);
        void Delete(Salution salution);
        void Save();
    }
}
