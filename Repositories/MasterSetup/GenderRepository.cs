using PaathGridSelfBackend.Entities.MasterSetup;
using PaathGridSelfBackend.Interfaces.MasterSetup;

public class GenderRepository : IGenderRepository
{
    private readonly TenantDbContext _context;

    public GenderRepository(TenantDbContext context)
    {
        _context = context;
    }

    public List<Gender> GetAll() => _context.Genders.ToList();

    public Gender? GetById(int id) => _context.Genders.Find(id);

    public void Add(Gender gender) => _context.Genders.Add(gender);

    public void Update(Gender gender) => _context.Genders.Update(gender);

    public void Delete(Gender gender) => _context.Genders.Remove(gender);

    public void Save() => _context.SaveChanges();
}