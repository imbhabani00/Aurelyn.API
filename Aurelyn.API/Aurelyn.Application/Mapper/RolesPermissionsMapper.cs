using Aurelyn.Application.Dtos.Response.RolesPermissions;
using Aurelyn.Domain.Models.RolesPermissions;
using AutoMapper;

namespace Aurelyn.Application.Mapper
{
    public class RolesPermissionsMapper : Profile
    {
        public RolesPermissionsMapper() 
        {
            CreateMap<RolesPermissions, RolesPermissionsResponse>();
            CreateMap<RolesPermissionsList, RolesPermissionsResponseList>();
        }
    }
}