using PaathGridSelfBackend.DTOs.MasterSetup;
using PaathGridSelfBackend.Entities.MasterSetup;
using PaathGridSelfBackend.Interfaces.MasterSetup;

public class GenderService : IGenderService
{
    private readonly IGenderRepository _repo;

    public GenderService(IGenderRepository repo)
    {
        _repo = repo;
    }

    public IEnumerable<Gender> GetAll() => _repo.GetAll();

    public Gender? GetById(int id) => _repo.GetById(id);

    public void Create(GenderDto dto)
    {
        var all = _repo.GetAll();

        bool nameExists = all.Any(x => x.GenderName.ToLower() == dto.GenderName.ToLower());
        bool codeExists = all.Any(x => x.GenderCode.ToLower() == dto.GenderCode.ToLower());
        bool orderExists = all.Any(x => x.DisplayOrder.ToString().ToLower() == dto.DisplayOrder.ToString().ToLower());

        if (nameExists)
            throw new Exception("GenderName already exists.");

        if (codeExists)
            throw new Exception("GenderCode already exists.");

        if (orderExists)
            throw new Exception("DisplayOrder already exists.");

        var entity = new Gender
        {
            GenderName = dto.GenderName,
            GenderCode = dto.GenderCode,
            GenderDescription = dto.GenderDescription,
            DisplayOrder = dto.DisplayOrder,
            IsActive = dto.IsActive
        };

        _repo.Add(entity);
        _repo.Save();
    }

    public bool Update(int id, GenderDto dto)
    {
        var entity = _repo.GetById(id);
        if (entity == null) return false;

        var all = _repo.GetAll();

        bool nameExists = all.Any(x => x.GenderName.ToLower() == dto.GenderName.ToLower() && x.Id != id);
        bool codeExists = all.Any(x => x.GenderCode.ToLower() == dto.GenderCode.ToLower() && x.Id != id);
        bool orderExists = all.Any(x => x.DisplayOrder.ToString().ToLower() == dto.DisplayOrder.ToString().ToLower());

        if (nameExists)
            throw new Exception("GenderName already exists.");

        if (codeExists)
            throw new Exception("GenderCode already exists.");

        if (orderExists)
            throw new Exception("DisplayOrder already exists.");

        entity.GenderName = dto.GenderName;
        entity.GenderCode = dto.GenderCode;
        entity.GenderDescription = dto.GenderDescription;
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