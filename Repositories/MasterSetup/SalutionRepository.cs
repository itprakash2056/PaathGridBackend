using PaathGridSelfBackend.Entities.MasterSetup;
using PaathGridSelfBackend.Interfaces.MasterSetup;
namespace PaathGridSelfBackend.Repositories.MasterSetup;

    public class SalutionRepository:ISalutionRepository
    {
    private readonly TenantDbContext _context;
    public SalutionRepository(TenantDbContext context)
    {
        _context = context;
    }

    public List<Salution> GetAll() => _context.Salutions.ToList();
    public Salution? GetById(int id) => _context.Salutions.Find(id);
    public void Add(Salution salution) => _context.Salutions.Add(salution);
    public void Update(Salution salution) => _context.Salutions.Update(salution);
    public void Delete(Salution salution) => _context.Salutions.Remove(salution);
    public void Save() => _context.SaveChanges();
}

