namespace Aurelyn.Application.Dtos.Response.Patients
{
    public class PatientsResponse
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
    public class PatientsResponseList
    {
        public List<PatientsResponse> Patients { get; set; }
        public int TotalCount { get; set; }
    }
}