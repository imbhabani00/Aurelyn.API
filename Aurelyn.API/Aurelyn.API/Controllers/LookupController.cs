using Asp.Versioning;
using Aurelyn.Application.Dtos.Response;
using Aurelyn.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Aurelyn.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]

    public class LookupController : BaseController
    {
        #region Properties
        private readonly ILogger<LookupController> _logger;
        private readonly ILookupService _lookupService;
        #endregion

        #region Constructor
        public LookupController(ILogger<LookupController> logger, ILookupService lookupService)
        {
            _logger = logger;
            _lookupService = lookupService;
        }
        #endregion

        #region GetRoles
        [HttpGet]
        [Route("roles")]
        [Authorize]
        public async Task<IActionResult> GetRoles([FromQuery] bool forUserCreate)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var response = await _lookupService.GetRolesAsync(tenantId, forUserCreate, userId);
                apiResponse = response != null && response.LookUps != null && response.LookUps.Count > 0 ?
                    CreateSuccessApiResponse(response, HttpStatusCode.OK, "Roles retrieved successfully.") :
                    CreateFailedApiResponse("", HttpStatusCode.NotFound, "No roles found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching roles.");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetRolesTypes
        [HttpGet]
        [Route("roles-types")]
        [Authorize]
        public async Task<IActionResult> GetRolesTypes()
        {
            var apiResponse = new ApiResponse();
            try
            {
                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;

                var response = await _lookupService.GetRolesTypesAsync(tenantId, userId);
                apiResponse = response != null && response.LookUps != null && response.LookUps.Count > 0 ?
                    CreateSuccessApiResponse(response, HttpStatusCode.OK, "Role types retrived successfully.") :
                    CreateFailedApiResponse("", HttpStatusCode.NotFound, "No role types found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching role types.");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetDepartments
        [HttpGet]
        [Route("departments")]
        [Authorize]
        public async Task<IActionResult> GetDepartments()
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var response = await _lookupService.GetDepartmentsAsync(tenantId, userId);
                apiResponse = response != null && response.LookUps != null && response.LookUps.Count > 0 ?
                    CreateSuccessApiResponse(response, HttpStatusCode.OK, "Departments retrieved successfully.") :
                    CreateFailedApiResponse("", HttpStatusCode.NotFound, "No departments found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching roles.");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetGenders
        [HttpGet]
        [Route("genders")]
        [Authorize]
        public async Task<IActionResult>     GetGenders()
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var response = await _lookupService.GetGendersAsync(tenantId, userId);
                apiResponse = response != null && response.LookUps != null && response.LookUps.Count > 0 ?
                    CreateSuccessApiResponse(response, HttpStatusCode.OK, "Genders retrieved successfully.") :
                    CreateFailedApiResponse("", HttpStatusCode.NotFound, "No genders found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching genders.");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetMaritalStatus
        [HttpGet]
        [Route("marital-status")]
        [Authorize]
        public async Task<IActionResult> GetMaritalStatus()
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var response = await _lookupService.GetMaritalStatusAsync(tenantId, userId);
                apiResponse = response != null && response.LookUps != null && response.LookUps.Count > 0 ?
                    CreateSuccessApiResponse(response, HttpStatusCode.OK, "Marital status retrieved successfully.") :
                    CreateFailedApiResponse("", HttpStatusCode.NotFound, "No marital status found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching marital status.");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetBloodGroups
        [HttpGet]
        [Route("blood-groups")]
        [Authorize]
        public async Task<IActionResult> GetBloodGroups()
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var response = await _lookupService.GetBloodGroupsAsync(tenantId, userId);
                apiResponse = response != null && response.LookUps != null && response.LookUps.Count > 0 ?
                    CreateSuccessApiResponse(response, HttpStatusCode.OK, "Blood groups retrieved successfully.") :
                    CreateFailedApiResponse("", HttpStatusCode.NotFound, "No blood groups found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching blood groups.");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetLocations

        [HttpGet]
        [Route("locations")]
        [Authorize]
        public async Task<IActionResult> GetLocations(int districtId)
        {
            var apiResponse = new ApiResponse();

            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;

                var response = await _lookupService.GetLocationsAsync(
                    tenantId, userId, districtId);

                apiResponse = response != null &&
                              response.LookUps != null &&
                              response.LookUps.Count > 0
                    ?
                    CreateSuccessApiResponse(
                        response,
                        HttpStatusCode.OK,
                        "Locations retrieved successfully.")
                    :
                    CreateFailedApiResponse(
                        "",
                        HttpStatusCode.NotFound,
                        "No locations found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching locations.");
            }

            return new ObjectResult(apiResponse);
        }

        #endregion
    }
}