using AutoMapper;
using ClincsystemApi.DTOs.Clinics;
using ClincsystemApi.Entities;
using ClincsystemApi.Repositories.Interface;
using ClincsystemApi.Services.Interfaces;

namespace ClincsystemApi.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepo;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepo, IMapper mapper)
        {
            _clinicRepo = clinicRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return null;

            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto createClinicDto, CancellationToken ct = default)
        {
            var clinic = _mapper.Map<Clinic>(createClinicDto);
            await _clinicRepo.AddAsync(clinic, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            _mapper.Map(updateClinicDto, clinic);
            var result = await _clinicRepo.UpdateAsync(clinic, ct);
            return result > 0;
        }

        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto updateClinicStatusDto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            clinic.IsActive = updateClinicStatusDto.IsActive;
            var result = await _clinicRepo.UpdateAsync(clinic, ct);
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            var result = await _clinicRepo.DeleteAsync(clinic, ct);
            return result > 0;
        }
    }
}
