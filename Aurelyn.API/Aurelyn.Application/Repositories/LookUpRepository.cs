using Aurelyn.Domain.Models.LookUp;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;
using static Dapper.SqlMapper;

namespace Aurelyn.Application.Repositories
{
    #region Interface
    public interface ILookUpRepository
    {
        Task<LookUpList> GetRolesTypes(int tenantId, int userId);
        Task<LookUpList> GetRoles(int tenantId, bool forUserCreate, int userId);
        Task<LookUpList> GetDepartments(int tenantId, int userId);
        Task<LookUpList> GetGenders(int tenantId, int userId);
        Task<LookUpList> GetMaritalStatus(int tenantId, int userId);
        Task<LookUpList> GetBloodGroups(int tenantId, int userId);
        Task<LookUpList> GetStates(int userId, int tenantId, int stateId);
        Task<LookUpList> GetDistricts(int userId, int tenantId);
        Task<LookUpList> GetCities(int tenantId, int userId, int districtId);
    }
    #endregion

    public class LookUpRepository : BaseRepository, ILookUpRepository
    {
        #region Properties
        private readonly IConfiguration _configuration;
        #endregion

        #region Constructor
        public LookUpRepository(IConfiguration configuration) : base(configuration)
        {
            _configuration = configuration;
        }
        #endregion

        #region GetRoles
        public async Task<LookUpList> GetRoles(int tenantId, bool forUserCreate, int userId)
        {
            var data = new LookUpList();
            using (var connection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@ForUserCreate", forUserCreate);
                dynamicParameters.Add("@ActingUserId", userId);
                dynamicParameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                var result = await connection.QueryMultipleAsync("[dbo].[Lookup_GetRoles]", dynamicParameters, commandType: CommandType.StoredProcedure);
                if (result is not null)
                {
                    data.LookUps = result.Read<LookUp>().ToList();
                    data.ReturnValue = dynamicParameters.Get<int>("@ReturnValue");
                }
            }
            return data;
        }
        #endregion

        #region GetRolesTypes
        public async Task<LookUpList> GetRolesTypes(int tenantId, int userId)
        {
            var data = new LookUpList();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@ActingUserId", userId);
                dynamicParameters.Add(name: "@ReturnValue", DbType.Int32, direction: ParameterDirection.ReturnValue);

                var result = await dbConnection.QueryMultipleAsync("[dbo].[Lookup_GetRoles_Types]",
                    dynamicParameters,
                    commandType: System.Data.CommandType.StoredProcedure);
                if (result is not null)
                {
                    data.LookUps = result.Read<LookUp>().ToList();
                    data.ReturnValue = dynamicParameters.Get<int>("@ReturnValue");
                }
            }
            return data;
        }
        #endregion

        #region GetDepartments
        public async Task<LookUpList> GetDepartments(int tenantId, int userId)
        {
            var data = new LookUpList();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@userId", userId);
                dynamicParameters.Add(name: "@ReturnValue", DbType.Int32, direction: ParameterDirection.ReturnValue);

                var result = await dbConnection.QueryMultipleAsync("[dbo].[Lookup_Departments]",
                    dynamicParameters,
                    commandType: System.Data.CommandType.StoredProcedure);
                if (result is not null)
                {
                    data.LookUps = result.Read<LookUp>().ToList();
                    data.ReturnValue = dynamicParameters.Get<int>("@ReturnValue");
                }
            }
            return data;
        }
        #endregion

        #region GetGenders
        public async Task<LookUpList> GetGenders(int tenantId, int userId)
        {
            var data = new LookUpList();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@ActingUserId", userId);
                dynamicParameters.Add(name: "@ReturnValue", DbType.Int32, direction: ParameterDirection.ReturnValue);

                var result = await dbConnection.QueryMultipleAsync("[dbo].[Lookup_GetGender]",
                    dynamicParameters,
                    commandType: System.Data.CommandType.StoredProcedure);
                if (result is not null)
                {
                    data.LookUps = result.Read<LookUp>().ToList();
                    data.ReturnValue = dynamicParameters.Get<int>("@ReturnValue");
                }
            }
            return data;
        }
        #endregion

        #region GetMaritalStatus
        public async Task<LookUpList> GetMaritalStatus(int tenantId, int userId)
        {
            var data = new LookUpList();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@userId", userId);
                dynamicParameters.Add(name: "@ReturnValue", DbType.Int32, direction: ParameterDirection.ReturnValue);

                var result = await dbConnection.QueryMultipleAsync("[dbo].[Lookup_MaritalStatus]",
                    dynamicParameters,
                    commandType: System.Data.CommandType.StoredProcedure);
                if (result is not null)
                {
                    data.LookUps = result.Read<LookUp>().ToList();
                    data.ReturnValue = dynamicParameters.Get<int>("@ReturnValue");
                }
            }
            return data;
        }
        #endregion

        #region GetBloodGroups
        public async Task<LookUpList> GetBloodGroups(int tenantId, int userId)
        {
            var data = new LookUpList();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@userId", userId);
                dynamicParameters.Add(name: "@ReturnValue", DbType.Int32, direction: ParameterDirection.ReturnValue);

                var result = await dbConnection.QueryMultipleAsync("[dbo].[Lookup_BloodGroups]",
                    dynamicParameters,
                    commandType: System.Data.CommandType.StoredProcedure);
                if (result is not null)
                {
                    data.LookUps = result.Read<LookUp>().ToList();
                    data.ReturnValue = dynamicParameters.Get<int>("@ReturnValue");
                }
            }
            return data;
        }
        #endregion

        #region GetStates
        public async Task<LookUpList> GetStates(int userId, int tenantId , int stateId)
        {
            var data = new LookUpList();
            using (var dbConnection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@TenantId", tenantId);
                parameters.Add("@StateId", stateId);
                var result = await dbConnection.QueryMultipleAsync
                    (
                    "[dbo].[Lookup_States]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                    );
                if(result is not null)
                {
                    data.LookUps = result.Read<LookUp>().ToList();
                    data.ReturnValue = parameters.Get<int>("@ReturnValue");
                }
            }
            return data;
        }
        #endregion

        #region GetDistricts
        public async Task<LookUpList> GetDistricts(int userId, int tenantId)
        {
            var data = new LookUpList();
            using (var dbConnection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@TenantId", tenantId);
                var result = await dbConnection.QueryMultipleAsync
                    (
                    "[dbo].[Lookup_Districts]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                    );
                if (result is not null)
                {
                    data.LookUps = result.Read<LookUp>().ToList();
                    data.ReturnValue = parameters.Get<int>("@ReturnValue");
                }
            }
            return data;
            
        }
        #endregion

        #region GetCities
        public async Task<LookUpList> GetCities(int userId, int tenantId, int districtId)
        {
            var data = new LookUpList();
            using (var dbConnection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@TenantId", tenantId);
                parameters.Add("@DistrictId", districtId);
                var result = await dbConnection.QueryMultipleAsync
                    (
                    "[dbo].[Lookup_Cities]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                    );
                if (result is not null)
                {
                    data.LookUps = result.Read<LookUp>().ToList();
                    data.ReturnValue = parameters.Get<int>("@ReturnValue");
                }
            }
            return data;
            
        }
        #endregion
    }
}