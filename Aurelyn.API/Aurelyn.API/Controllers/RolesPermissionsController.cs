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

        //#region GetRoleById
        //[HttpGet]
        //[Route("roles/{roleId:int}")]
        //[Authorize]
        //public async Task<IActionResult> GetRoleById(int roleId)
        //{
        //    var apiResponse = new ApiResponse();
        //    try
        //    {
        //        var tenantId = CurrentTenantId ?? 0;
        //        if ((CurrentUserId ?? 0) <= 0 || tenantId <= 0)
        //            return new ObjectResult(CreateFailedApiResponse("", HttpStatusCode.Unauthorized, "Invalid access token"));

        //        var role = await _rolesPermissionsService.GetRoleByIdAsync(roleId, tenantId);
        //        apiResponse = role == null
        //            ? CreateFailedApiResponse("", HttpStatusCode.NotFound, "Role not found.")
        //            : CreateSuccessApiResponse(role);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "GetRoleById: Error occurred");
        //        apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
        //    }
        //    return new ObjectResult(apiResponse);
        //}
        //#endregion

        //#region SaveRole (create when RoleId is null, otherwise edit)
        //[HttpPost]
        //[Route("roles/save")]
        //[Authorize]
        //public async Task<IActionResult> SaveRole([FromBody] RoleSaveRequest model)
        //{
        //    var apiResponse = new ApiResponse();
        //    try
        //    {
        //        if (model == null || string.IsNullOrWhiteSpace(model.RoleName))
        //            return new ObjectResult(CreateFailedApiResponse("", HttpStatusCode.BadRequest, "Role name is required."));

        //        var userId = CurrentUserId ?? 0;
        //        var tenantId = CurrentTenantId ?? 0;
        //        if (userId <= 0 || tenantId <= 0)
        //            return new ObjectResult(CreateFailedApiResponse("", HttpStatusCode.Unauthorized, "Invalid access token"));

        //        var result = await _rolesPermissionsService.SaveRoleAsync(model, tenantId, userId, GetIpAddress());

        //        switch (result.ReturnValue)
        //        {
        //            case 0:
        //                _logger.LogInformation("SaveRole: Role {RoleId} saved by UserId {UserId}", result.RoleId, userId);
        //                apiResponse = CreateSuccessApiResponse(result, HttpStatusCode.OK,
        //                    model.RoleId == null ? "Role created successfully." : "Role updated successfully.");
        //                break;
        //            case 1:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Conflict, "A role with this code already exists.");
        //                break;
        //            case 2:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Conflict, "A role with this name already exists.");
        //                break;
        //            case 3:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Forbidden, "You can only manage roles below your own level.");
        //                break;
        //            case 4:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "Role code is invalid. Use letters, numbers and underscore only.");
        //                break;
        //            case 5:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.NotFound, "Role not found.");
        //                break;
        //            case 6:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "Role type is invalid.");
        //                break;
        //            default:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "Unable to save the role.");
        //                break;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "SaveRole: Error occurred");
        //        apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
        //    }
        //    return new ObjectResult(apiResponse);
        //}
        //#endregion

        //#region SetRoleStatus (Active / Inactive)
        //[HttpPost]
        //[Route("roles/{roleId:int}/status")]
        //[Authorize]
        //public async Task<IActionResult> SetRoleStatus(int roleId, [FromBody] RoleStatusRequest model)
        //{
        //    var apiResponse = new ApiResponse();
        //    try
        //    {
        //        var userId = CurrentUserId ?? 0;
        //        var tenantId = CurrentTenantId ?? 0;
        //        if (userId <= 0 || tenantId <= 0)
        //            return new ObjectResult(CreateFailedApiResponse("", HttpStatusCode.Unauthorized, "Invalid access token"));

        //        var result = await _rolesPermissionsService.SetRoleActiveAsync(roleId, model.IsActive, tenantId, userId, GetIpAddress());

        //        switch (result.ReturnValue)
        //        {
        //            case 0:
        //                apiResponse = CreateSuccessApiResponse(result, HttpStatusCode.OK, model.IsActive ? "Role activated." : "Role deactivated.");
        //                break;
        //            case 1:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.NotFound, "Role not found.");
        //                break;
        //            case 2:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Forbidden, "System roles cannot be deactivated.");
        //                break;
        //            case 3:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Forbidden, "You can only manage roles below your own level.");
        //                break;
        //            case 4:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Conflict, "This role still has users. Move them to another role first.");
        //                break;
        //            default:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "Unable to change the status.");
        //                break;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "SetRoleStatus: Error occurred");
        //        apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
        //    }
        //    return new ObjectResult(apiResponse);
        //}
        //#endregion

        //#region DeleteRole (soft delete)
        //[HttpPost]
        //[Route("roles/{roleId:int}/delete")]
        //[Authorize]
        //public async Task<IActionResult> DeleteRole(int roleId)
        //{
        //    var apiResponse = new ApiResponse();
        //    try
        //    {
        //        var userId = CurrentUserId ?? 0;
        //        var tenantId = CurrentTenantId ?? 0;
        //        if (userId <= 0 || tenantId <= 0)
        //            return new ObjectResult(CreateFailedApiResponse("", HttpStatusCode.Unauthorized, "Invalid access token"));

        //        var result = await _rolesPermissionsService.DeleteRoleAsync(roleId, tenantId, userId, GetIpAddress());

        //        switch (result.ReturnValue)
        //        {
        //            case 0:
        //                apiResponse = CreateSuccessApiResponse(result, HttpStatusCode.OK, "Role deleted successfully.");
        //                break;
        //            case 1:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.NotFound, "Role not found.");
        //                break;
        //            case 2:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Forbidden, "System roles cannot be deleted.");
        //                break;
        //            case 3:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Forbidden, "You can only manage roles below your own level.");
        //                break;
        //            case 4:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Conflict, "This role still has users. Move them to another role first.");
        //                break;
        //            default:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "Unable to delete the role.");
        //                break;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "DeleteRole: Error occurred");
        //        apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
        //    }
        //    return new ObjectResult(apiResponse);
        //}
        //#endregion

        //#region GetPermissionMatrix (shield = editable, eye = read-only)
        //[HttpGet]
        //[Route("roles/{roleId:int}/permissions")]
        //[Authorize]
        //public async Task<IActionResult> GetPermissionMatrix(int roleId)
        //{
        //    var apiResponse = new ApiResponse();
        //    try
        //    {
        //        var userId = CurrentUserId ?? 0;
        //        var tenantId = CurrentTenantId ?? 0;
        //        if (userId <= 0 || tenantId <= 0)
        //            return new ObjectResult(CreateFailedApiResponse("", HttpStatusCode.Unauthorized, "Invalid access token"));

        //        var matrix = await _rolesPermissionsService.GetPermissionMatrixAsync(roleId, tenantId, userId);
        //        apiResponse = matrix == null
        //            ? CreateFailedApiResponse("", HttpStatusCode.NotFound, "Role not found.")
        //            : CreateSuccessApiResponse(matrix);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "GetPermissionMatrix: Error occurred");
        //        apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
        //    }
        //    return new ObjectResult(apiResponse);
        //}
        //#endregion

        //#region SaveRolePermissions
        //[HttpPost]
        //[Route("roles/{roleId:int}/permissions")]
        //[Authorize]
        //public async Task<IActionResult> SaveRolePermissions(int roleId, [FromBody] RolePermissionsSaveRequest model)
        //{
        //    var apiResponse = new ApiResponse();
        //    try
        //    {
        //        var userId = CurrentUserId ?? 0;
        //        var tenantId = CurrentTenantId ?? 0;
        //        if (userId <= 0 || tenantId <= 0)
        //            return new ObjectResult(CreateFailedApiResponse("", HttpStatusCode.Unauthorized, "Invalid access token"));

        //        var result = await _rolesPermissionsService.SaveRolePermissionsAsync(
        //            roleId, model?.PermissionIds ?? new List<int>(), tenantId, userId, GetIpAddress());

        //        switch (result.ReturnValue)
        //        {
        //            case 0:
        //                _logger.LogInformation("SaveRolePermissions: Role {RoleId} permissions changed by UserId {UserId}", roleId, userId);
        //                apiResponse = CreateSuccessApiResponse(result, HttpStatusCode.OK, "Permissions saved successfully.");
        //                break;
        //            case 1:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.NotFound, "Role not found.");
        //                break;
        //            case 2:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Forbidden, "You cannot change permissions of your own role or a higher role.");
        //                break;
        //            case 3:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "Invalid permission list.");
        //                break;
        //            case 4:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "One or more permissions do not exist.");
        //                break;
        //            case 5:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.Forbidden, "You cannot grant a permission that your own role does not have.");
        //                break;
        //            default:
        //                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "Unable to save permissions.");
        //                break;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "SaveRolePermissions: Error occurred");
        //        apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
        //    }
        //    return new ObjectResult(apiResponse);
        //}
        //#endregion

        //#region GetMyPermissions (menu / buttons)
        //[HttpGet]
        //[Route("my-permissions")]
        //[Authorize]
        //public async Task<IActionResult> GetMyPermissions()
        //{
        //    var apiResponse = new ApiResponse();
        //    try
        //    {
        //        var userId = CurrentUserId ?? 0;
        //        var tenantId = CurrentTenantId ?? 0;
        //        if (userId <= 0 || tenantId <= 0)
        //            return new ObjectResult(CreateFailedApiResponse("", HttpStatusCode.Unauthorized, "Invalid access token"));

        //        apiResponse = CreateSuccessApiResponse(await _rolesPermissionsService.GetUserPermissionsAsync(userId, tenantId));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "GetMyPermissions: Error occurred");
        //        apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
        //    }
        //    return new ObjectResult(apiResponse);
        //}
        //#endregion
    }
}