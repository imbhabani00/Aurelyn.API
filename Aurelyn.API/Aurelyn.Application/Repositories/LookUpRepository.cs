using Aurelyn.Domain.Models.LookUp;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Aurelyn.Application.Repositories
{
    #region Interface
    public interface ILookUpRepository
    {
        Task<LookUpList> GetRolesTypes(int tenantId, int userId);
    }
    #endregion

    public class LookUpRepository : BaseRepository, ILookUpRepository
    {
        #region Properties
        private readonly IConfiguration _configuration;
        #endregion

        #region Constructor
        public LookUpRepository(IConfiguration configuration) :base(configuration)
        {
            _configuration = configuration;
        }
        #endregion

        #region GetRolesTypes
        public async Task<LookUpList> GetRolesTypes(int tenantId , int userId)
        {
            var data = new LookUpList();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@TenantId" , tenantId);
                dynamicParameters.Add("@ActingUserId" , userId);
                dynamicParameters.Add(name:"@ReturnValue" , DbType.Int32 , direction:ParameterDirection.ReturnValue);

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
    }
}