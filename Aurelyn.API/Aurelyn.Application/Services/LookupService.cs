using Aurelyn.Application.Dtos.Response.LookUp;
using Aurelyn.Application.Repositories;
using Aurelyn.Domain.Models.LookUp;
using AutoMapper;
using Microsoft.Extensions.Caching.Memory;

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
        private readonly IMemoryCache _cache;
        #endregion

        #region Constructor
        public LookupService(IMapper mapper, ILookUpRepository lookupRepository , IMemoryCache cache)
        {
            _mapper = mapper;
            _lookupRepository = lookupRepository;
            _cache = cache;
        }
        #endregion

        #region GetRolesTypesAsync
        public async Task<LookUpResponseList> GetRolesTypesAsync(int tenantId, int userId)
        {
            var cacheKey = $"lookup:roles-types:{tenantId}";
            if (_cache.TryGetValue(cacheKey, out LookUpResponseList? cached) && cached != null)
            {
                return cached;
            }
            var request = await _lookupRepository.GetRolesTypes(tenantId, userId);
            var response = _mapper.Map<LookUpList, LookUpResponseList>(request);
            if (response != null)
            {
                _cache.Set(cacheKey, response, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });
            }
            return response ?? new LookUpResponseList();
        }
        #endregion
    }
}