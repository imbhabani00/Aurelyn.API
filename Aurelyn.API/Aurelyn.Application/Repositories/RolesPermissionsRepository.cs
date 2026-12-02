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
    }
    #endregion

    public class RolesPermissionsRepository : BaseRepository, IRolesPermissionsRepository
    {
        private readonly string _connectionString;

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
        public async Task<SaveResponse> RolesSave(RolesPermissionsRequest rolesPermissionsRequest, int tenantId , int userId ,string ipAddress)
        {
            var response = new SaveResponse();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@RoleId" , rolesPermissionsRequest.RoleId);
                dynamicParameters.Add("@TenantId" , tenantId);
                dynamicParameters.Add("@RoleName" , rolesPermissionsRequest.RoleName);
                dynamicParameters.Add("@Description" , rolesPermissionsRequest.Description);
                dynamicParameters.Add("@RoleTypeId", rolesPermissionsRequest.RoleTypeId);
                dynamicParameters.Add("@ActingUserId" , userId);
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

        //#region GetRoleById (Roles_GetById)
        //public async Task<RoleDetail?> GetRoleById(int roleId, int tenantId)
        //{
        //    using var con = NewConnection();
        //    return await con.QueryFirstOrDefaultAsync<RoleDetail>("Roles_GetById",
        //        new { RoleId = roleId, TenantId = tenantId }, commandType: CommandType.StoredProcedure);
        //}
        //#endregion

        //#region SaveRole (Roles_Save)
        //public async Task<RoleActionResult> SaveRole(RoleSave m)
        //{
        //    using var con = NewConnection();
        //    var p = WithReturn(new
        //    {
        //        m.RoleId,
        //        m.TenantId,
        //        m.RoleName,
        //        m.Description,
        //        m.RoleCode,
        //        m.RoleType,
        //        m.RoleLevel,
        //        m.ActingUserId,
        //        m.IPAddress
        //    });
        //    var newId = await con.ExecuteScalarAsync<int?>("Roles_Save", p, commandType: CommandType.StoredProcedure);
        //    return new RoleActionResult { ReturnValue = p.Get<int>("@ReturnVal"), RoleId = newId };
        //}
        //#endregion

        //#region SetRoleActive (Roles_ActiveInactive)
        //public async Task<RoleActionResult> SetRoleActive(int roleId, int tenantId, bool isActive, int actingUserId, string? ip)
        //{
        //    using var con = NewConnection();
        //    var p = WithReturn(new { RoleId = roleId, TenantId = tenantId, IsActive = isActive, ActingUserId = actingUserId, IPAddress = ip });
        //    await con.ExecuteAsync("Roles_ActiveInactive", p, commandType: CommandType.StoredProcedure);
        //    return new RoleActionResult { ReturnValue = p.Get<int>("@ReturnVal"), RoleId = roleId };
        //}
        //#endregion

        //#region DeleteRole (Roles_Delete)
        //public async Task<RoleActionResult> DeleteRole(int roleId, int tenantId, int actingUserId, string? ip)
        //{
        //    using var con = NewConnection();
        //    var p = WithReturn(new { RoleId = roleId, TenantId = tenantId, ActingUserId = actingUserId, IPAddress = ip });
        //    await con.ExecuteAsync("Roles_Delete", p, commandType: CommandType.StoredProcedure);
        //    return new RoleActionResult { ReturnValue = p.Get<int>("@ReturnVal"), RoleId = roleId };
        //}
        //#endregion

        //#region GetPermissionMatrix (RolePermissions_GetMatrix) -> null when role not found
        //public async Task<RoleMatrix?> GetPermissionMatrix(int roleId, int tenantId, int actingUserId)
        //{
        //    // the procedure returns no result sets for a missing role, so check first
        //    if (await GetRoleById(roleId, tenantId) == null) return null;

        //    using var con = NewConnection();
        //    using var grid = await con.QueryMultipleAsync("RolePermissions_GetMatrix",
        //        new { RoleId = roleId, TenantId = tenantId, ActingUserId = actingUserId },
        //        commandType: CommandType.StoredProcedure);

        //    var header = await grid.ReadFirstOrDefaultAsync<RoleMatrixHeader>();
        //    var perms = (await grid.ReadAsync<PermissionRow>()).ToList();
        //    return header == null ? null : new RoleMatrix { Role = header, Permissions = perms };
        //}
        //#endregion

        //#region SaveRolePermissions (RolePermissions_Save)
        //public async Task<RoleActionResult> SaveRolePermissions(int roleId, int tenantId, string permissionIdsJson, int actingUserId, string? ip)
        //{
        //    using var con = NewConnection();
        //    var p = WithReturn(new { RoleId = roleId, TenantId = tenantId, PermissionIdsJson = permissionIdsJson, ActingUserId = actingUserId, IPAddress = ip });
        //    var count = await con.ExecuteScalarAsync<int?>("RolePermissions_Save", p, commandType: CommandType.StoredProcedure);
        //    return new RoleActionResult { ReturnValue = p.Get<int>("@ReturnVal"), RoleId = roleId, AllowedCount = count };
        //}
        //#endregion

        //#region GetUserPermissions (Permissions_GetByUser)
        //public async Task<List<UserPermission>> GetUserPermissions(int userId, int tenantId)
        //{
        //    using var con = NewConnection();
        //    return (await con.QueryAsync<UserPermission>("Permissions_GetByUser",
        //        new { UserId = userId, TenantId = tenantId }, commandType: CommandType.StoredProcedure)).ToList();
        //}
        //#endregion
    }
}