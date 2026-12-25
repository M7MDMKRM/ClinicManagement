using AutoMapper;
using ClincsystemApi.DTOs.Doctors;
using ClincsystemApi.Entities;
using ClincsystemApi.Repositories.Interface;
using ClincsystemApi.Services.Interfaces;

namespace ClincsystemApi.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepo;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepo, IMapper mapper)
        {
            _doctorRepo = doctorRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepo.GetAllWithClinicAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepo.GetByIdWithClinicAsync(id, ct);
            if (doctor is null)
                return null;

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto createDoctorDto, CancellationToken ct = default)
        {
            var doctor = _mapper.Map<Doctor>(createDoctorDto);
            await _doctorRepo.AddAsync(doctor, ct);
            var createdDoctor = await _doctorRepo.GetByIdWithClinicAsync(doctor.Id, ct);
            return _mapper.Map<DoctorDto>(createdDoctor ?? doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto updateDoctorDto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepo.GetByIdAsync(id, ct);
            if (doctor is null)
                return false;

            _mapper.Map(updateDoctorDto, doctor);
            var result = await _doctorRepo.UpdateAsync(doctor, ct);
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepo.GetByIdAsync(id, ct);
            if (doctor is null)
                return false;

            var result = await _doctorRepo.DeleteAsync(doctor, ct);
            return result > 0;
        }
    }
}
