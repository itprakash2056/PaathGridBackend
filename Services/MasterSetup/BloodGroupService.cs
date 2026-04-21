using Microsoft.AspNetCore.Mvc;
using PaathGridSelfBackend.DTOs.MasterSetup;
using PaathGridSelfBackend.Entities.MasterSetup;
using PaathGridSelfBackend.Interfaces.MasterSetup;

namespace PaathGridSelfBackend.Services.MasterSetup
{
    public class BloodGroupService : IBloodGroupService
    {
        private readonly IBloodGroupRepository _repo;

        public BloodGroupService(IBloodGroupRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<BloodGroup> GetAll() => _repo.GetAll();

        public BloodGroup? GetById(int id) => _repo.GetById(id);

        public void Create(BloodGroupDto dto)
        {
            var all = _repo.GetAll();

            bool nameExists = all.Any(x => x.BloodGroupName.ToLower() == dto.BloodGroupName.ToLower());
            bool codeExists = all.Any(x => x.BloodGroupCode.ToLower() == dto.BloodGroupCode.ToLower());
            bool orderExists = all.Any(x => x.DisplayOrder.ToString().ToLower() == dto.DisplayOrder.ToString().ToLower());

            if (nameExists)
                throw new Exception("BloodGroupName already exists.");

            if (codeExists)
                throw new Exception("BloodGroupCode already exists.");

            if (orderExists)
                throw new Exception("DisplayOrder already exists.");
            var entity = new BloodGroup
            {
                BloodGroupName = dto.BloodGroupName,
                BloodGroupCode = dto.BloodGroupCode,
                BloodGroupDescription = dto.BloodGroupDescription,
                DisplayOrder = dto.DisplayOrder,
                IsActive = dto.IsActive
            };

            _repo.Add(entity);
            _repo.Save();
        }

        public bool Update(int id, BloodGroupDto dto)
        {
            var entity = _repo.GetById(id);
            if (entity == null) return false;


            var all = _repo.GetAll();

            bool nameExists = all.Any(x => x.BloodGroupName.ToLower() == dto.BloodGroupName.ToLower() && x.Id != id);
            bool codeExists = all.Any(x => x.BloodGroupCode.ToLower() == dto.BloodGroupCode.ToLower() && x.Id != id);
            bool orderExists = all.Any(x => x.DisplayOrder.ToString().ToLower() == dto.DisplayOrder.ToString().ToLower());

            if (nameExists)
                throw new Exception("BloodGroupName already exists.");

            if (codeExists)
                throw new Exception("BloodGroupCode already exists.");

            if (orderExists)
                throw new Exception("DisplayOrder already exists.");


            entity.BloodGroupName = dto.BloodGroupName;
            entity.BloodGroupCode = dto.BloodGroupCode;
            entity.BloodGroupDescription = dto.BloodGroupDescription;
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
}
