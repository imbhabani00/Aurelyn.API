namespace Aurelyn.Application.Dtos.Response.Appointments
{
    public class AppointmnetsResponse
    {

    }
    public class AppointmnetsResponseList
    {
        public List<AppointmnetsResponse> Appointments { get; set; }
        public int TotalCount { get; set; }
    }
}