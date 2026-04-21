using PaathGridSelfBackend.Entities.MasterSetup;

namespace PaathGridSelfBackend.Interfaces.MasterSetup
{
    public interface IGenderRepository
    {
        List<Gender> GetAll();
        Gender? GetById(int id);
        void Add(Gender gender);
        void Update(Gender gender);
        void Delete(Gender gender);
        void Save();
    }
}