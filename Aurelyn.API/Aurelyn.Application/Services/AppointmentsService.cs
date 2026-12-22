using Aurelyn.Application.Dtos.Response.Appointments;
using Aurelyn.Application.Repositories;
using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models.Appointments;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Aurelyn.Application.Services
{
    public interface IAppointmentsService
    {
        Task<AppointmnetsResponseList> ListAsync(AppointmentSortWithPageParameters parameters, int userId, int tenantId);
    }

    public class AppointmentsService : IAppointmentsService
    {
        #region Properties
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IConfiguration _config;
        #endregion

        #region Constructor
        public AppointmentsService(IMapper mapper,
            IAppointmentRepository appointmentRepository,
            IConfiguration config,
            ILogger<AppointmentsService> logger)
        {
            _mapper = mapper;
            _appointmentRepository = appointmentRepository;
            _config = config;
        }
        #endregion

        #region ListAsync
        public async Task<AppointmnetsResponseList> ListAsync(AppointmentSortWithPageParameters parameters, int userId, int tenantId)
        {
            var request = await _appointmentRepository.List(parameters, userId, tenantId);
            var response = _mapper.Map<AppointmentsList, AppointmnetsResponseList>(request);
            return response;
        }
        #endregion
    }
}