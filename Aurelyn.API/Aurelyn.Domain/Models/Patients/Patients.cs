namespace Aurelyn.Domain.Models.Patients
{
    public class Patients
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
    public class PatientsList
    {
        public List<Patients> Patients { get; set; }
        public int TotalCount { get; set; }
    }
}