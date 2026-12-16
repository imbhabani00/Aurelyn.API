using Aurelyn.Application.Dtos.Response.Appointments;
using Aurelyn.Application.Dtos.Response.Patients;
using Aurelyn.Application.Repositories;
using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models.Appointments;
using Aurelyn.Domain.Models.Patients;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Aurelyn.Application.Services
{
    public class IAppointmentsService
    {

    }
    public class AppointmentsService : IAppointmentsService
    {
        #region Properties
        private readonly IMapper _mapper;
        private readonly IPatientsRepository _patientsRepository;
        private readonly IConfiguration _config;
        #endregion

        #region Constructor
        public AppointmentsService(IMapper mapper,
            IPatientsRepository patientsRepository,
            IConfiguration config,
            ILogger<AppointmentsService> logger)
        {
            _mapper = mapper;
            _patientsRepository = patientsRepository;
            _config = config;
        }
        #endregion

        #region ListAsync
        public async Task<AppointmnetsResponseList> ListAsync(AppointmentSortWithPageParameters parameters, int userId, int tenantId)
        {
            var request = await _patientsRepository.List(parameters, userId, tenantId);
            var response = _mapper.Map<AppointmentsList, AppointmnetsResponseList>(request);
            return response;
        }
        #endregion
    }
}