
using Aurelyn.Application.Dtos.Response.Appointments;
using Aurelyn.Domain.Models.Appointments;
using AutoMapper;

namespace Aurelyn.Application.Mapper
{
    public class AppointmentsMapper : Profile
    {
        public AppointmentsMapper()
        {
            CreateMap<Appointments, AppointmnetsResponse>();
            CreateMap<AppointmentsList, AppointmnetsResponseList>();
        }
    }
}
