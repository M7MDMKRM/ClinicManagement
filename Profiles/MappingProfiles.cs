using AutoMapper;
using ClincsystemApi.DTOs.Clinics;
using ClincsystemApi.DTOs.Doctors;
using ClincsystemApi.Entities;

namespace ClincsystemApi.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            MapClinic();
            MapDoctor();
        }

        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }

        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title.ToString()))
                .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic != null ? src.Clinic.Name : string.Empty));
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}
