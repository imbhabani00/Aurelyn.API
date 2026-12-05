using Asp.Versioning;
using Aurelyn.Application.Dtos.Request.RolesPermissions;
using Aurelyn.Application.Dtos.Response;
using Aurelyn.Application.Services;
using Aurelyn.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Aurelyn.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class RolesPermissionsController : BaseController
    {
        #region Properties
        private readonly IRolesPermissionsService _rolesPermissionsService;
        private readonly ILogger<RolesPermissionsController> _logger;
        #endregion

        #region Constructor
        public RolesPermissionsController(
            IRolesPermissionsService rolesPermissionsService,
            ILogger<RolesPermissionsController> logger)
        {
            _rolesPermissionsService = rolesPermissionsService;
            _logger = logger;
        }
        #endregion

        #region GetRoles
        [HttpGet]
        [Route("roles")]
        [Authorize]
        public async Task<IActionResult> GetRoles([FromQuery] RoleSortWithPageParameters parameters)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;
                var response = await _rolesPermissionsService.GetRolesAsync(parameters, tenantId, userId);
                apiResponse = response is not null ? CreateSuccessApiResponse(response, HttpStatusCode.OK, "Roles list retrived successfully.") :
                    CreateFailedApiResponse("", HttpStatusCode.NotFound, "No roles found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetRolesPermissions: Error occurred while fetching roles");
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region RolesSave
        [HttpPost]
        [Route("save")]
        [Authorize]
        public async Task<IActionResult> RolesSave(RolesPermissionsRequest rolesPermissionsRequest)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var ipAddress = GetIpAddress();
                var response = await _rolesPermissionsService.RolesSaveAsync(rolesPermissionsRequest, tenantId, userId, ipAddress);
                switch (response.ReturnValue)
                {
                    case 0:
                        apiResponse = CreateSuccessApiResponse(
                            response.NewId,
                            HttpStatusCode.OK,
                            "Role saved successfully.");
                        break;

                    case 1:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.Conflict, "Role code already exists.");
                        break;

                    case 2:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.Conflict, "Role name already exists.");
                        break;

                    case 3:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.Forbidden, "You are not allowed to perform this operation.");
                        break;

                    case 4:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "Invalid role code.");
                        break;

                    case 5:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.NotFound, "Role not found.");
                        break;

                    case 6:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "Invalid role type.");
                        break;

                    default:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "Something went wrong.");
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RolesSave: Error occurred while saving roles");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region RoleById
        [HttpGet]
        [Route("role/{roleId}")]
        [Authorize]
        public async Task<IActionResult> RoleById(int roleId)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var response = await _rolesPermissionsService.RoleByIdAsync(roleId, tenantId);
                apiResponse = response is not null ? CreateSuccessApiResponse(response, HttpStatusCode.OK, "Role retrived successfully.") :
                    CreateFailedApiResponse("", HttpStatusCode.NotFound, "Role not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RoleById: Error occurred while fetching role by id");
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region RoleDelete
        [HttpDelete]
        [Route("delete/{roleId}")]
        [Authorize]
        public async Task<IActionResult> RoleDelete(int roleId)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var ipAddress = GetIpAddress();
                var response = await _rolesPermissionsService.RoleDeleteAsync(roleId, tenantId, userId, ipAddress);
                switch (response.ReturnValue)
                {
                    case 0:
                        apiResponse = CreateSuccessApiResponse(
                            response.NewId,
                            HttpStatusCode.OK,
                            "Role deleted successfully.");
                        break;
                    case 1:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.Forbidden, "You are not allowed to perform this operation.");
                        break;
                    case 2:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.NotFound, "Role not found.");
                        break;
                    default:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "Something went wrong.");
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RoleDelete: Error occurred while deleting role");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region ActiveInactive
        [HttpPost]
        [Route("active-inactive/{roleId}")]
        [Authorize]
        public async Task<IActionResult> ActiveInactive([FromRoute] int roleId, [FromBody] bool isActive)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var ipAddress = GetIpAddress();
                var response = await _rolesPermissionsService.ActiveInactiveAsync(roleId, tenantId, isActive, userId, ipAddress);

                switch (response.ReturnValue)
                {
                    case 0:
                        apiResponse = CreateSuccessApiResponse(
                            response.NewId,
                            HttpStatusCode.OK,
                            "Role status updated successfully.");
                        break;

                    case 1:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.NotFound,
                            "Role not found.");
                        break;

                    case 2:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.Forbidden,
                            "System roles cannot be modified.");
                        break;

                    case 3:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.Forbidden,
                            "You are not allowed to perform this operation.");
                        break;

                    case 4:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.Conflict,
                            "This role cannot be deactivated because users are assigned to it.");
                        break;

                    default:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.InternalServerError,
                            "Something went wrong.");
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ActiveInactive: Error occurred while updating role status");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region PermissionMatrix
        [HttpGet]
        [Route("permission-matrix/{roleId}")]
        [Authorize]
        public async Task<IActionResult> PermissionMatrix(int roleId)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var response = await _rolesPermissionsService.PermissionMatrixAsync(roleId, tenantId, userId);
                apiResponse = response is not null ? CreateSuccessApiResponse(response, HttpStatusCode.OK, "Permission matrix retrived successfully.") :
                    CreateFailedApiResponse("", HttpStatusCode.NotFound, "Permission matrix not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PermissionMatrix: Error occurred while fetching permission matrix");
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region PermissionsSave
        [HttpPost]
        [Route("permission-matrix-save")]
        [Authorize]
        public async Task<IActionResult> PermissionsSave(PermissionsRequest permissionsRequest)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var ipAddress = GetIpAddress();
                var response = await _rolesPermissionsService.PermissionsSaveAsync(permissionsRequest, tenantId, userId, ipAddress);
                switch (response.ReturnValue)
                {
                    case 0:
                        apiResponse = CreateSuccessApiResponse(
                            response.NewId,
                            HttpStatusCode.OK,
                            "Role permissions saved successfully.");
                        break;

                    case 1:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.NotFound,
                            "Role not found.");
                        break;

                    case 2:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.Forbidden,
                            "You are not allowed to perform this operation.");
                        break;

                    case 3:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.BadRequest,
                            "Invalid permission IDs.");
                        break;

                    case 4:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.BadRequest,
                            "One or more permissions are invalid or inactive.");
                        break;

                    case 5:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.Forbidden,
                            "You cannot assign permissions that your role does not have.");
                        break;

                    default:
                        apiResponse = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.InternalServerError,
                            "Something went wrong.");
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PermissionsSave: Error occurred while saving role permissions");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion
    }
}