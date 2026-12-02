using Aurelyn.Application.Dtos.Request.RolesPermissions;
using Aurelyn.Application.Dtos.Response;
using Aurelyn.Application.Dtos.Response.RolesPermissions;
using Aurelyn.Application.Repositories;
using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models;
using Aurelyn.Domain.Models.RolesPermissions;
using AutoMapper;

namespace Aurelyn.Application.Services
{
    #region Interface
    public interface IRolesPermissionsService
    {
        Task<RolesResponseList> GetRolesAsync(RoleSortWithPageParameters parameters, int tenantId, int userId);
        Task<GenericSaveResponse> RolesSaveAsync(RolesPermissionsRequest rolesPermissionsRequest, int tenantId, int userId, string ipAddress);
    }
    #endregion

    public class RolesPermissionsService : IRolesPermissionsService
    {
        #region Properties
        public IRolesPermissionsRepository _rolesPermissionsRepository;
        public IMapper _mapper;
        #endregion

        #region Constructor
        public RolesPermissionsService(IRolesPermissionsRepository rolesPermissionsRepository, IMapper mapper)
        {
            _rolesPermissionsRepository = rolesPermissionsRepository;
            _mapper = mapper;
        }
        #endregion

        #region GetRolesPermissionsAsync
        public async Task<RolesResponseList> GetRolesAsync(RoleSortWithPageParameters parameters, int tenantId, int userId)
        {
           var request = await _rolesPermissionsRepository.GetRoles(parameters, tenantId, userId);
            var response = _mapper.Map<RolesList, RolesResponseList>(request);
            return response;
        }
        #endregion

        #region RolesSave
        public async Task<GenericSaveResponse> RolesSaveAsync(RolesPermissionsRequest rolesPermissionsRequest, int tenantId, int userId, string ipAddress)
        {
            var request = await _rolesPermissionsRepository.RolesSave(rolesPermissionsRequest,tenantId , userId , ipAddress);
            var response = _mapper.Map<SaveResponse , GenericSaveResponse>(request);
            return response;
        }
        #endregion

        //#region GetRoleByIdAsync
        //public async Task<RoleDetail?> GetRoleByIdAsync(int roleId, int tenantId)
        //{
        //    return await _rolesPermissionsRepository.GetRoleById(roleId, tenantId);
        //}
        //#endregion

        //#region SaveRoleAsync
        //public async Task<RoleActionResult> SaveRoleAsync(RoleSaveRequest request, int tenantId, int actingUserId, string? ip)
        //{
        //    var model = _mapper.Map<RoleSave>(request);
        //    model.TenantId = tenantId;
        //    model.ActingUserId = actingUserId;
        //    model.IPAddress = ip;
        //    return await _rolesPermissionsRepository.SaveRole(model);
        //}
        //#endregion

        //#region SetRoleActiveAsync
        //public async Task<RoleActionResult> SetRoleActiveAsync(int roleId, bool isActive, int tenantId, int actingUserId, string? ip)
        //{
        //    return await _rolesPermissionsRepository.SetRoleActive(roleId, tenantId, isActive, actingUserId, ip);
        //}
        //#endregion

        //#region DeleteRoleAsync
        //public async Task<RoleActionResult> DeleteRoleAsync(int roleId, int tenantId, int actingUserId, string? ip)
        //{
        //    return await _rolesPermissionsRepository.DeleteRole(roleId, tenantId, actingUserId, ip);
        //}
        //#endregion

        //#region GetPermissionMatrixAsync
        //public async Task<RoleMatrix?> GetPermissionMatrixAsync(int roleId, int tenantId, int actingUserId)
        //{
        //    return await _rolesPermissionsRepository.GetPermissionMatrix(roleId, tenantId, actingUserId);
        //}
        //#endregion

        //#region SaveRolePermissionsAsync
        //public async Task<RoleActionResult> SaveRolePermissionsAsync(int roleId, List<int> permissionIds, int tenantId, int actingUserId, string? ip)
        //{
        //    var json = JsonSerializer.Serialize(permissionIds.Distinct());
        //    return await _rolesPermissionsRepository.SaveRolePermissions(roleId, tenantId, json, actingUserId, ip);
        //}
        //#endregion

        //#region GetUserPermissionsAsync
        //public async Task<List<UserPermission>> GetUserPermissionsAsync(int userId, int tenantId)
        //{
        //    return await _rolesPermissionsRepository.GetUserPermissions(userId, tenantId);
        //}
        //#endregion
    }
}