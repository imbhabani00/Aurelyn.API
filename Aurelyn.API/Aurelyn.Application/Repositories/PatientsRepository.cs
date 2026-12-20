using Aurelyn.Application.Dtos.Response.Patients;
using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models.Patients;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Aurelyn.Application.Repositories
{
    public interface IPatientsRepository
    {
        Task<PatientsList> List(PatientSortWithPageParameters parameters, int userId, int tenantId);
    }
    public class PatientsRepository : BaseRepository, IPatientsRepository
    {
        #region Constructor
        public PatientsRepository(IConfiguration configuration) : base(configuration)
        {
        }
        #endregion

        #region List
        public async Task<PatientsList> List(PatientSortWithPageParameters parameters, int userId, int tenantId)
        {
            var data = new PatientsList();
            using (var connection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("" ,userId);
                dynamicParameters.Add("" , tenantId);
                dynamicParameters.Add("");
                dynamicParameters.Add("");
                dynamicParameters.Add("");
                var res = await connection.QueryMultipleAsync("", dynamicParameters, commandType: System.Data.CommandType.StoredProcedure);
                if (res is not null)
                {
                    data.Patients = res.Read<Patients>().ToList();
                    data.TotalCount = res.ReadFirstOrDefault<int>();
                }
                return data;
            }
        }
        #endregion
    }
}