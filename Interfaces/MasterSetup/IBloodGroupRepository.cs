using PaathGridSelfBackend.Entities.MasterSetup;

namespace PaathGridSelfBackend.Interfaces.MasterSetup
{
    public interface IBloodGroupRepository
    {
        List<BloodGroup> GetAll();
        BloodGroup? GetById(int id);
        void Add(BloodGroup bloodGroup);
        void Update(BloodGroup bloodGroup);
        void Delete(BloodGroup bloodGroup);
        void Save();
    }
}
