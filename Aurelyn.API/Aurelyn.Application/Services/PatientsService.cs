using Aurelyn.Application.Dtos.Response.Patients;
using Aurelyn.Application.Dtos.Response.User;
using Aurelyn.Application.Repositories;
using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models.Patients;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Aurelyn.Application.Services
{
    public interface IPatientsService
    {
        Task<PatientsResponseList> ListAsync(PatientSortWithPageParameters parameters, int userId, int tenantId);

    }

    public class PatientsService : IPatientsService
    {
        #region Properties
        private readonly IMapper _mapper;
        private readonly IPatientsRepository _patientsRepository;
        private readonly IConfiguration _config;
        #endregion

        #region Constructor
        public PatientsService(IMapper mapper,
            IPatientsRepository patientsRepository,
            IConfiguration config,
            ILogger<PatientsService> logger,
            IR2StorageService r2StorageService)
        {
            _mapper = mapper;
            _patientsRepository = patientsRepository;
            _config = config;
        }
        #endregion

        #region ListAsync
        public async Task<PatientsResponseList> ListAsync(PatientSortWithPageParameters parameters, int userId, int tenantId)
        {
            var request = await _patientsRepository.List(parameters, userId, tenantId);
            var response = _mapper.Map<PatientsList, PatientsResponseList>(request);
            return response;
        }
        #endregion
    }
}
