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
        public async Task<IActionResult> GetRoles()
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var response = await _lookupService.GetRolesAsync(tenantId);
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

                var response  = await _lookupService.GetRolesTypesAsync(tenantId, userId);
                apiResponse = response !=null && response.LookUps != null  && response.LookUps.Count > 0 ?
                    CreateSuccessApiResponse(response , HttpStatusCode.OK , "Role types retrived successfully.") : 
                    CreateFailedApiResponse("",HttpStatusCode.NotFound , "No role types found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching role types.");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion
    }
}