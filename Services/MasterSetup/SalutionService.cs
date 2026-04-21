using PaathGridSelfBackend.DTOs.MasterSetup;
using PaathGridSelfBackend.Entities.MasterSetup;
using PaathGridSelfBackend.Interfaces.MasterSetup;
namespace PaathGridSelfBackend.Services.MasterSetup;

    public class SalutionService : ISalutionService
    {
        private readonly ISalutionRepository _repo;
        public SalutionService(ISalutionRepository repo)
        {
            _repo = repo;
        }
        public IEnumerable<Salution> GetAll() => _repo.GetAll();
        public Salution? GetById(int id) => _repo.GetById(id);
        public void Create(SalutionDto dto)
        {
            var all = _repo.GetAll();
            bool nameExists = all.Any(x => x.SalutionName.ToLower() == dto.SalutionName.ToLower());
            bool orderExists = all.Any(x => x.DisplayOrder.ToString().ToLower() == dto.DisplayOrder.ToString().ToLower());
            if (nameExists)
                throw new Exception("SalutionName already exists.");
            if (orderExists)
                throw new Exception("DisplayOrder already exists.");
            var entity = new Salution
            {
                SalutionName = dto.SalutionName,
                SalutionDescription = dto.SalutionDescription,
                DisplayOrder = dto.DisplayOrder,
                IsActive = dto.IsActive
            };
            _repo.Add(entity);
            _repo.Save();
        }
        public bool Update(int id, SalutionDto dto)
        {
            var entity = _repo.GetById(id);
            if (entity == null) return false;

            var all = _repo.GetAll();
            bool nameExists = all.Any(x => x.SalutionName.ToLower() == dto.SalutionName.ToLower() && x.Id != id);
            bool orderExists = all.Any(x => x.DisplayOrder.ToString().ToLower() == dto.DisplayOrder.ToString().ToLower());

            if (nameExists)
                throw new Exception("SalutionName already exists.");
            if (orderExists)
                throw new Exception("DisplayOrder already exists.");

            entity.SalutionName = dto.SalutionName;
            entity.SalutionDescription = dto.SalutionDescription;
            entity.DisplayOrder = dto.DisplayOrder;
            entity.IsActive = dto.IsActive;
            _repo.Update(entity);
            _repo.Save();
            return true;
        }

        public bool Delete(int id)
        {

            var entity = _repo.GetById(id);
            if (entity == null) return false;
            _repo.Delete(entity);
            _repo.Save();
            return true;
        }
    }

