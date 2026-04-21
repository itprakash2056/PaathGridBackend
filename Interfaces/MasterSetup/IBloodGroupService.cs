using PaathGridSelfBackend.DTOs.MasterSetup;
using PaathGridSelfBackend.Entities.MasterSetup;

namespace PaathGridSelfBackend.Interfaces.MasterSetup
{
    public interface IBloodGroupService
    {
        IEnumerable<BloodGroup> GetAll();
        BloodGroup? GetById(int id);    
        void Create(BloodGroupDto dto);
        bool Update(int id, BloodGroupDto dto);
        bool Delete(int id);
    }
}
