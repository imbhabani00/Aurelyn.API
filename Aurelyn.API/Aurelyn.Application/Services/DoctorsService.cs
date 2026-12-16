using Aurelyn.Application.Dtos.Response.Doctors;
using Aurelyn.Application.Repositories;
using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models.Doctors;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Aurelyn.Application.Services
{
    public interface IDoctorsService
    {
        Task<DoctorsResponseList> ListAsync(DoctorSortWithPageParameters parameters, int userId, int tenantId);
    }
    public class DoctorsService : IDoctorsService
    {
        #region Properties
        private readonly IMapper _mapper;
        private readonly IDoctorsRepository _doctorsRepository;
        private readonly IConfiguration _config;
        #endregion

        #region Constructor
        public DoctorsService(IMapper mapper,
            IDoctorsRepository doctorsRepository,
            IConfiguration config,
            ILogger<DoctorsService> logger,
            IR2StorageService r2StorageService)
        {
            _mapper = mapper;
            _doctorsRepository = doctorsRepository;
            _config = config;
        }
        #endregion

        #region ListAsync
        public async Task<DoctorsResponseList> ListAsync(DoctorSortWithPageParameters parameters, int userId, int tenantId)
        {
            var request = await _doctorsRepository.List(parameters, userId, tenantId);
            var response = _mapper.Map<DoctorsList, DoctorsResponseList>(request);
            return response;
        }
        #endregion
    }
}
