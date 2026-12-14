namespace Aurelyn.Domain.Models.Doctors
{
    public class Doctors
    {
        public int PatientProfileId { get; set; }
        public int UserId { get; set; }
        public string PatientCode { get; set; }
        public string FullName { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
    }
    public class DoctorsList
    {
        public List<Doctors> Doctors { get; set; }
        public int TotalCount { get; set; }
    }
}
