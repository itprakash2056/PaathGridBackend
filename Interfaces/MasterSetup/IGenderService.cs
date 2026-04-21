using PaathGridSelfBackend.DTOs.MasterSetup;
using PaathGridSelfBackend.Entities.MasterSetup;

namespace PaathGridSelfBackend.Interfaces.MasterSetup
{
    public interface IGenderService
    {
        IEnumerable<Gender> GetAll();
        Gender? GetById(int id);
        void Create(GenderDto dto);
        bool Update(int id, GenderDto dto);
        bool Delete(int id);
    }
}