using Aurelyn.Application.Dtos.Response.LookUp;
using Aurelyn.Application.Repositories;
using Aurelyn.Domain.Models.LookUp;
using AutoMapper;
using Microsoft.Extensions.Caching.Memory;

namespace Aurelyn.Application.Services
{
    #region Interface
    public interface ILookupService
    {
        Task<LookUpResponseList> GetRolesTypesAsync(int tenantId, int userId);
        Task<LookUpResponseList> GetRolesAsync(int tenantId, bool forUserCreate, int userId);
        Task<LookUpResponseList> GetDepartmentsAsync(int tenantId, int userId);
        Task<LookUpResponseList> GetGendersAsync(int tenantId, int userId);
        Task<LookUpResponseList> GetMaritalStatusAsync(int tenantId, int userId);
        Task<LookUpResponseList> GetBloodGroupsAsync(int tenantId, int userId);
        Task<LookUpResponseList> GetLocationsAsync(int tenantId, int userId, int districtId);
    }
    #endregion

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

        #region GetRolesAsync
        public async Task<LookUpResponseList> GetRolesAsync(int tenantId, bool forUserCreate, int userId)
        {
            var cacheKey = $"lookup:roles:{tenantId}";
            if (_cache.TryGetValue(cacheKey, out LookUpResponseList? cached) && cached != null)
            {
                return cached;
            }
            var request = await _lookupRepository.GetRoles(tenantId , forUserCreate , userId);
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

        #region GetDepartmentsAsync
        public async Task<LookUpResponseList> GetDepartmentsAsync(int tenantId, int userId)
        {
            var cacheKey = $"lookup:departments:{tenantId}";
            if (_cache.TryGetValue(cacheKey, out LookUpResponseList? cached) && cached != null)
            {
                return cached;
            }
            var request = await _lookupRepository.GetDepartments(tenantId, userId);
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

        #region GetGendersAsync
        public async Task<LookUpResponseList> GetGendersAsync(int tenantId, int userId)
        {
            var cacheKey = $"lookup:genders:{tenantId}";
            if (_cache.TryGetValue(cacheKey, out LookUpResponseList? cached) && cached != null)
            {
                return cached;
            }
            var request = await _lookupRepository.GetGenders(tenantId, userId);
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

        #region GetMaritalStatusAsync
        public async Task<LookUpResponseList> GetMaritalStatusAsync(int tenantId, int userId)
        {
            var cacheKey = $"lookup:maritalstatus:{tenantId}";
            if (_cache.TryGetValue(cacheKey, out LookUpResponseList? cached) && cached != null)
            {
                return cached;
            }
            var request = await _lookupRepository.GetMaritalStatus(tenantId, userId);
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

        #region GetBloodGroupsAsync
        public async Task<LookUpResponseList> GetBloodGroupsAsync(int tenantId, int userId)
        {
            var cacheKey = $"lookup:bloodgroups:{tenantId}";
            if (_cache.TryGetValue(cacheKey, out LookUpResponseList? cached) && cached != null)
            {
                return cached;
            }
            var request = await _lookupRepository.GetBloodGroups(tenantId, userId);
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

        #region GetLocationsAsync

        public async Task<LookUpResponseList> GetLocationsAsync(
            int tenantId, int userId , int districtId)
        {
            var cacheKey = $"lookup:locations:{tenantId}";

            if (_cache.TryGetValue(
                cacheKey, out LookUpResponseList? cached)
                && cached != null)
            {
                return cached;
            }

            // Get States
            var states = await _lookupRepository.GetStates(
                userId, tenantId, 0);

            // Get Districts
            var districts = await _lookupRepository.GetDistricts(
                userId, tenantId);

            // Get Cities
            var cities = await _lookupRepository.GetCities(
                tenantId, userId , districtId);

            // Combine all lookups into one collection
            var response = new LookUpResponseList
            {
                LookUps = new List<LookUpResponse>(),

                ReturnValue = 1
            };

            // Attach States
            response.LookUps.AddRange(
                states.LookUps.Select(x => new LookUpResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Code = "STATE",
                    StateId = x.Id
                }));

            // Attach Districts
            response.LookUps.AddRange(
                districts.LookUps.Select(x => new LookUpResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Code = "DISTRICT",
                    StateId = x.StateId
                }));

            // Attach Cities
            response.LookUps.AddRange(
                cities.LookUps.Select(x => new LookUpResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Code = "CITY",
                    DistrictId = x.DistrictId
                }));

            // Cache response
            _cache.Set(cacheKey, response,
                new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow =
                        TimeSpan.FromMinutes(5)
                });

            return response;
        }

        #endregion
    }
}