using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models.Appointments;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Aurelyn.Application.Repositories
{
    public interface IAppointmentRepository
    {
        Task<AppointmentsList> List(AppointmentSortWithPageParameters appointmentSortWithPageParameters, int userId, int tenantId);
    }
    public class AppointmentRepository :BaseRepository , IAppointmentRepository
    {
        #region Constructor
        public AppointmentRepository(IConfiguration configuration) : base(configuration)
        {
        }
        #endregion

        #region List
        public async Task<AppointmentsList> List(AppointmentSortWithPageParameters appointmentSortWithPageParameters, int userId, int tenantId)
        {
            var data = new AppointmentsList();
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
                    data.Appointments = res.Read<Appointments>().ToList();
                    data.TotalCount = res.ReadFirstOrDefault<int>();
                }
                return data;
            }
        }
        #endregion
    }
}
