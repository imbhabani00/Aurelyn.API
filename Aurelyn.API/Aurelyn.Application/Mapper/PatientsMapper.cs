using Aurelyn.Application.Dtos.Response.Patients;
using Aurelyn.Domain.Models.Patients;
using AutoMapper;

namespace Aurelyn.Application.Mapper
{
    public class PatientsMapper : Profile
    {
        public PatientsMapper()
        {
            CreateMap<Patients, PatientsResponse>();
            CreateMap<PatientsList, PatientsResponseList>();
        }
    }
}