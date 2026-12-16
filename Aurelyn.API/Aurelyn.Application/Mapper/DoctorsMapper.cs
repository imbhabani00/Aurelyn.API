using Aurelyn.Application.Dtos.Response.Doctors;
using Aurelyn.Domain.Models.Doctors;
using AutoMapper;

namespace Aurelyn.Application.Mapper
{
    public class DoctorsMapper : Profile
    {
        public DoctorsMapper()
        {
            CreateMap<Doctors, DoctorsResponse>();
            CreateMap<DoctorsList, DoctorsResponseList>();
        }
    }
}