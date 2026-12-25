using ClincsystemApi.Entities;

namespace ClincsystemApi.Repositories.Interface
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);
        Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);
    }
}
