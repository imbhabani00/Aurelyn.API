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
        Task<RolesResponse> RoleByIdAsync(int roleId, int tenantId);
        Task<GenericSaveResponse> RoleDeleteAsync(int roleId, int tenantId, int userId, string ipAddress);
        Task<GenericSaveResponse> ActiveInactiveAsync(int roleId, int tenantId, bool isActive, int userId, string ipAddress);
        Task<RoleMatrixResponse> PermissionMatrixAsync(int roleId, int tenantId, int userId);
        Task<GenericSaveResponse> PermissionsSaveAsync(PermissionsRequest permissionsRequest, int tenantId, int userId, string ipAddress);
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

        #region RolesSaveAsync
        public async Task<GenericSaveResponse> RolesSaveAsync(RolesPermissionsRequest rolesPermissionsRequest, int tenantId, int userId, string ipAddress)
        {
            var request = await _rolesPermissionsRepository.RolesSave(rolesPermissionsRequest, tenantId, userId, ipAddress);
            var response = _mapper.Map<SaveResponse, GenericSaveResponse>(request);
            return response;
        }
        #endregion

        #region RoleByIdAsync
        public async Task<RolesResponse> RoleByIdAsync(int roleId, int tenantId)
        {
            var request = await _rolesPermissionsRepository.RoleById(roleId, tenantId);
            var response = _mapper.Map<Roles, RolesResponse>(request);
            return response;
        }
        #endregion

        #region RoleDeleteAsync
        public async Task<GenericSaveResponse> RoleDeleteAsync(int roleId, int tenantId, int userId, string ipAddress)
        {
            var request = await _rolesPermissionsRepository.RoleDelete(roleId, tenantId, userId, ipAddress);
            var response = _mapper.Map<SaveResponse, GenericSaveResponse>(request);
            return response;
        }
        #endregion

        #region ActiveInactiveAsync
        public async Task<GenericSaveResponse> ActiveInactiveAsync(int roleId, int tenantId, bool isActive, int userId, string ipAddress)
        {
            var request = await _rolesPermissionsRepository.ActiveInactive(roleId, tenantId, isActive, userId, ipAddress);
            var response = _mapper.Map<SaveResponse, GenericSaveResponse>(request);
            return response;
        }
        #endregion

        #region PermissionMatrixAsync
        public async Task<RoleMatrixResponse> PermissionMatrixAsync(int roleId, int tenantId, int userId)
        {
            var request = await _rolesPermissionsRepository.PermissionMatrix(roleId, tenantId, userId);
            var response = _mapper.Map<RoleMatrix, RoleMatrixResponse>(request);
            return response;
        }
        #endregion

        #region PermissionsSaveAsync
        public async Task<GenericSaveResponse> PermissionsSaveAsync(PermissionsRequest permissionsRequest, int tenantId, int userId, string ipAddress)
        {
            var request = await _rolesPermissionsRepository.RolePermissionsSave(permissionsRequest, tenantId, userId, ipAddress);
            var response = _mapper.Map<SaveResponse, GenericSaveResponse>(request);
            return response;
        }
        #endregion
    }
}