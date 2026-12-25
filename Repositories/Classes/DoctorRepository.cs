using ClincsystemApi.Contexts;
using ClincsystemApi.Entities;
using ClincsystemApi.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace ClincsystemApi.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
        {
            return await _set.AsNoTracking().Include(d => d.Clinic).ToListAsync(ct);
        }

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await _set.Include(d => d.Clinic).FirstOrDefaultAsync(d => d.Id == id, ct);
        }
    }
}
