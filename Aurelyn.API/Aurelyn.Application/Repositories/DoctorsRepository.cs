using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models.Doctors;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Aurelyn.Application.Repositories
{
    public interface IDoctorsRepository
    {
        Task<DoctorsList> List(DoctorSortWithPageParameters doctorSortWithPageParameters, int userId, int tenantId);
    }
    public class DoctorsRepository : BaseRepository , IDoctorsRepository
    {
        #region Constructor
        public DoctorsRepository(IConfiguration configuration) : base(configuration)
        {
        }
        #endregion

        #region List
        public async Task<DoctorsList> List(DoctorSortWithPageParameters doctorSortWithPageParameters, int userId, int tenantId)
        {
            var data = new DoctorsList();
            using (var connection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("", userId);
                dynamicParameters.Add("", tenantId);
                dynamicParameters.Add("");
                dynamicParameters.Add("");
                dynamicParameters.Add("");
                var res = await connection.QueryMultipleAsync("", dynamicParameters, commandType: System.Data.CommandType.StoredProcedure);
                if (res is not null)
                {
                    data.Doctors = res.Read<Doctors>().ToList();
                    data.TotalCount = res.ReadFirstOrDefault<int>();
                }
                return data;
            }
        }
        #endregion
    }
}