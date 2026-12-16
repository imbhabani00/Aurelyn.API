using Asp.Versioning;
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

    public class PatientsController : BaseController
    {
        #region Properties
        private readonly IPatientsService _patientsService;
        private readonly ILogger<PatientsController> _logger;
        #endregion

        #region Constructor
        public PatientsController(
            IPatientsService patientsService,
            ILogger<PatientsController> logger)
        {
            _patientsService = patientsService;
            _logger = logger;
        }
        #endregion

        #region List
        [HttpGet]
        [Route("list")]
        [Authorize]
        public async Task<IActionResult> List([FromQuery] PatientSortWithPageParameters parameters)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;
                var patients = await _patientsService.ListAsync(parameters, userId, tenantId);
                apiResponse = CreateSuccessApiResponse(patients);

            }
            catch (Exception ex)
            {
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
                _logger.LogError(ex, "List: Error occurred while fetching patient list");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion
    }
} 