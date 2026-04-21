using PaathGridSelfBackend.Entities.MasterSetup;
using PaathGridSelfBackend.DTOs.MasterSetup;
namespace PaathGridSelfBackend.Interfaces.MasterSetup
{
    public interface ISalutionService
    {
        IEnumerable<Salution> GetAll();
        Salution? GetById(int id);     
        void Create(SalutionDto dto);
        bool Update(int id, SalutionDto dto);
        bool Delete(int id);
    }
}
