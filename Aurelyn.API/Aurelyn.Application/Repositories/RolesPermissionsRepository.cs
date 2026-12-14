using Aurelyn.Application.Dtos.Request.RolesPermissions;
using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models;
using Aurelyn.Domain.Models.RolesPermissions;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Aurelyn.Application.Repositories
{
    #region Interface
    public interface IRolesPermissionsRepository
    {
        Task<RolesList> GetRoles(RoleSortWithPageParameters parameters, int tenantId, int userId);
        Task<SaveResponse> RolesSave(RolesPermissionsRequest rolesPermissionsRequest, int tenantId, int userId, string ipAddress);
        Task<Roles> RoleById(int roleId, int tenantId);
        Task<SaveResponse> RoleDelete(int roleId, int tenantId, int userId, string ipAddress);
        Task<SaveResponse> ActiveInactive(int roleId, int tenantId, bool isActive, int userId, string ipAddress);
        Task<RoleMatrix> PermissionMatrix(int roleId, int tenantId, int userId);
        Task<SaveResponse> RolePermissionsSave(PermissionsRequest permissionsRequest, int tenantId, int userId, string ipAddress);
    }
    #endregion

    public class RolesPermissionsRepository : BaseRepository, IRolesPermissionsRepository
    {
        #region Properties
        private readonly string _connectionString;
        #endregion 

        #region Constructor
        public RolesPermissionsRepository(IConfiguration configuration) : base(configuration)
        {
        }
        #endregion

        #region GetRoles
        public async Task<RolesList> GetRoles(RoleSortWithPageParameters parameters, int tenantId, int userId)
        {
            var data = new RolesList();
            using (var dbConnection = CreateConnection())
            {
                dbConnection.Open();
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@ActingUserId", userId);
                dynamicParameters.Add("@PageNumber", parameters.PageNumber);
                dynamicParameters.Add("@PageSize", parameters.PageSize);
                dynamicParameters.Add("@Search", parameters.SearchString);
                dynamicParameters.Add("@IsActive", parameters.IsActive);
                dynamicParameters.Add("@SortParameter", parameters.SortParameter);
                dynamicParameters.Add("@SortDirection", parameters.SortDirection);
                dbConnection.Close();
                var result = await dbConnection.QueryMultipleAsync("[dbo].[Roles_GetList]",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure
                    );
                if (result is not null)
                {
                    data.Roles = result.Read<Roles>().ToList();
                    data.TotalCount = result.Read<int>().FirstOrDefault();
                }
            }
            return data;
        }
        #endregion

        #region RolesSave
        public async Task<SaveResponse> RolesSave(RolesPermissionsRequest rolesPermissionsRequest, int tenantId, int userId, string ipAddress)
        {
            var response = new SaveResponse();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@RoleId", rolesPermissionsRequest.RoleId);
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@RoleName", rolesPermissionsRequest.RoleName);
                dynamicParameters.Add("@Description", rolesPermissionsRequest.Description);
                dynamicParameters.Add("@RoleTypeId", rolesPermissionsRequest.RoleTypeId);
                dynamicParameters.Add("@ActingUserId", userId);
                dynamicParameters.Add("@IPAddress", ipAddress);
                dynamicParameters.Add(name: "@NewRoleId", DbType.Int32, direction: ParameterDirection.Output);
                dynamicParameters.Add(name: "@Returnvalue", DbType.Int32, direction: ParameterDirection.ReturnValue);

                dbConnection.Open();
                await dbConnection.ExecuteAsync("[dbo].[Roles_Save]", dynamicParameters, commandType: CommandType.StoredProcedure);

                response.ReturnValue = dynamicParameters.Get<int?>("@Returnvalue");
                if (response.ReturnValue == 0)
                    response.NewId = dynamicParameters.Get<int?>("@NewRoleId");

                dbConnection.Close();
            }
            return response;
        }
        #endregion

        #region RoleById
        public async Task<Roles> RoleById(int roleId, int tenantId)
        {
            var data = new Roles();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@RoleId", roleId);
                dynamicParameters.Add("@TenantId", tenantId);
                dbConnection.Open();

                var result = await dbConnection.QueryFirstOrDefaultAsync<Roles>(
                    "[dbo].[Roles_GetById]",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure
                    );

                if (result is not null)
                {
                    data = result;
                }

                dbConnection.Close();
            }
            return data;
        }
        #endregion

        #region RoleDelete
        public async Task<SaveResponse> RoleDelete(int roleId, int tenantId, int userId, string ipAddress)
        {
            var data = new SaveResponse();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@RoleId", roleId);
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@ActingUserId", userId);
                dynamicParameters.Add("@IPAddress", ipAddress);
                dbConnection.Open();
                await dbConnection.ExecuteAsync(
                    "[dbo].[Roles_Delete]",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure
                    );
                dbConnection.Close();
            }
            return data;
        }
        #endregion

        #region ActiveInactive
        public async Task<SaveResponse> ActiveInactive(int roleId, int tenantId, bool isActive, int userId, string ipAddress)
        {
            var data = new SaveResponse();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@RoleId", roleId);
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@IsActive", isActive);
                dynamicParameters.Add("@ActingUserId", userId);
                dynamicParameters.Add("@IPAddress", ipAddress);
                dynamicParameters.Add(name: "@ReturnValue", DbType.Int32, direction: ParameterDirection.ReturnValue);
                dbConnection.Open();
                var result = await dbConnection.ExecuteAsync(
                    "[dbo].[Roles_ActiveInactive]",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure
                    );
                data.ReturnValue = dynamicParameters.Get<int>("@ReturnValue");
                dbConnection.Close();
            }
            return data;
        }
        #endregion

        #region PermissionMatrix
        public async Task<RoleMatrix> PermissionMatrix(int roleId, int tenantId, int userId)
        {
            var data = new RoleMatrix();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@RoleId", roleId);
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@ActingUserId", userId);
                dbConnection.Open();
                var result = await dbConnection.QueryMultipleAsync(
                    "[dbo].[RolePermissions_GetMatrix]",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure
                    );
                if (result is not null)
                {
                    data.Role = result.Read<RoleMatrixHeader>().FirstOrDefault() ?? new RoleMatrixHeader();
                    data.Permissions = result.Read<PermissionRow>().ToList();
                }
                dbConnection.Close();
            }
            return data;
        }
        #endregion

        #region RolePermissionsSave
        public async Task<SaveResponse> RolePermissionsSave(PermissionsRequest permissionsRequest, int tenantId, int userId, string ipAddress)
        {
            var response = new SaveResponse();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@RoleId", permissionsRequest.RoleId);
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@PermissionIds", permissionsRequest.PermissionIds);
                dynamicParameters.Add("@ActingUserId", userId);
                dynamicParameters.Add("@IPAddress", ipAddress);
                dynamicParameters.Add(name: "@Returnvalue", DbType.Int32, direction: ParameterDirection.ReturnValue);
                dbConnection.Open();
                await dbConnection.ExecuteAsync("[dbo].[RolePermissions_Save]", dynamicParameters, commandType: CommandType.StoredProcedure);
                response.ReturnValue = dynamicParameters.Get<int?>("@Returnvalue");
                dbConnection.Close();
            }
            return response;
        }
        #endregion
    }
}