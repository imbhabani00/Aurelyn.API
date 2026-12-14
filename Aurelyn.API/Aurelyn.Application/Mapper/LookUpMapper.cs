using Aurelyn.Application.Dtos.Response.LookUp;
using Aurelyn.Domain.Models.LookUp;
using AutoMapper;

namespace Aurelyn.Application.Mapper
{
    public class LookUpMapper :Profile
    {
        public LookUpMapper()
        {
            CreateMap<LookUp, LookUpResponse>();
            CreateMap<LookUpList, LookUpResponseList>();
        }
    }
}