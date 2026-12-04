using Aurelyn.Application.Dtos.Response.LookUp;
using Aurelyn.Application.Repositories;
using Aurelyn.Domain.Models.LookUp;
using AutoMapper;

namespace Aurelyn.Application.Services
{
    public interface ILookupService
    {
        Task<LookUpResponseList> GetRolesTypesAsync(int tenantId, int userId);
    }
    public class LookupService : ILookupService
    {
        #region Properties
        public readonly IMapper _mapper;
        public readonly ILookUpRepository _lookupRepository;
        #endregion

        #region Constructor
        public LookupService(IMapper mapper, ILookUpRepository lookupRepository)
        {
            _mapper = mapper;
            _lookupRepository = lookupRepository;
        }
        #endregion

        #region GetRolesTypesAsync
        public async Task<LookUpResponseList> GetRolesTypesAsync(int tenantId, int userId)
        {
            var request = await _lookupRepository.GetRolesTypes(tenantId, userId);
            var response = _mapper.Map<LookUpList, LookUpResponseList>(request);
            return response;
        }
        #endregion
    }
}