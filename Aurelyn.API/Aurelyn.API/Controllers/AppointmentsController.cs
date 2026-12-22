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
    public class AppointmentsController : BaseController
    {
        #region Properties
        private readonly IAppointmentsService _appointmentsService;
        private readonly ILogger<AppointmentsController> _logger;
        #endregion

        #region Constructor
        public AppointmentsController(
            IAppointmentsService appointmentsService,
            ILogger<AppointmentsController> logger)
        {
            _appointmentsService = appointmentsService;
            _logger = logger;
        }
        #endregion

        #region List
        [HttpGet]
        [Route("list")]
        [Authorize]
        public async Task<IActionResult> List([FromQuery] AppointmentSortWithPageParameters parameters)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var userId = CurrentUserId ?? 0; 
                var tenantId = CurrentTenantId ?? 0;
                var appointments = await _appointmentsService.ListAsync(parameters, userId, tenantId);
                apiResponse = CreateSuccessApiResponse(appointments);

            }
            catch (Exception ex)
            {
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
                _logger.LogError(ex, "List: Error occurred while fetching appointment list");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion
    }
}