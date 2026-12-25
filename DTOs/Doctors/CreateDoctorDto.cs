using ClincsystemApi.Entities;

namespace ClincsystemApi.DTOs.Doctors
{
    public class CreateDoctorDto
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DoctorTitle Title { get; set; }
        public int YearsOfExperience { get; set; }
        public int ClinicId { get; set; }
    }
}
