using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Aurelyn.Application.Repositories
{
    #region Interface
    public interface IBaseRepository
    {
        IDbConnection CreateConnection();
    }
    #endregion

    public class BaseRepository : IBaseRepository
    {
        #region Properties  
        private readonly string _connectionString;
        #endregion

        #region Constructor
        protected BaseRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AurelynConnection");
        }
        #endregion

        #region CreateConnection
        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
        #endregion
    }
}