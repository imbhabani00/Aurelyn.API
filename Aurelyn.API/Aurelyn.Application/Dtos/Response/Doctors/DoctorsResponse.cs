namespace Aurelyn.Application.Dtos.Response.Doctors
{
    public class DoctorsResponse
    {
       
    }
    public class DoctorsResponseList
    {
        public List<DoctorsResponse> Doctors { get; set; }
        public int TotalCount { get; set; }
    }
}