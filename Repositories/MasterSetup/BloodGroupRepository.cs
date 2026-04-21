using PaathGridSelfBackend.Entities.MasterSetup;
using PaathGridSelfBackend.Interfaces.MasterSetup;


    public class BloodGroupRepository : IBloodGroupRepository
    {
    private readonly TenantDbContext _context;
    public BloodGroupRepository(TenantDbContext context)
    {
        _context = context;
    }
    public List<BloodGroup> GetAll() => _context.BloodGroups.ToList();

    public BloodGroup? GetById(int id) => _context.BloodGroups.Find(id);

    public void Add(BloodGroup bloodGroup) => _context.BloodGroups.Add(bloodGroup);

    public void Update(BloodGroup bloodGroup) => _context.BloodGroups.Update(bloodGroup);

    public void Delete(BloodGroup bloodGroup) => _context.BloodGroups.Remove(bloodGroup);

    public void Save() => _context.SaveChanges();
}
