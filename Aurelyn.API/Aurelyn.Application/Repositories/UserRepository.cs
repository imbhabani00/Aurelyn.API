using Aurelyn.Application.Dtos.Request.User;
using Aurelyn.Application.Dtos.Response;
using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models;
using Aurelyn.Domain.Models.AuditLog;
using Aurelyn.Domain.Models.Authuntication;
using Aurelyn.Domain.Models.User;
using Aurelyn.Domain.Otp;
using Aurelyn.Domain.Session;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Net;
using System.Runtime.InteropServices;

namespace Aurelyn.Application.Repositories
{
    #region Interface
    public interface IUserRepository
    {
        Task<AuthenticateResult> Authenticate(string email, string tenantCode);
        Task<LoginFailureResult> UpdateLoginFailure(int userId);
        Task<bool> UpdateLoginSuccess(int userId, bool markEmailVerified);
        Task<User> GetById(int userId, int tenantId);
        Task<string> GetPasswordHash(int userId, int tenantId);
        Task<SaveResponse> ChangePassword(ResetPassword resetPassword);
        Task<OtpCode> CreateOtp(OtpCode otpCode);
        Task<OtpCode> GetOtpById(long otpId);
        Task<OtpCode> GetLatestOtp(int userId, string purpose);
        Task<int> CountOtpSince(int userId, string purpose, DateTime since);
        Task<int> IncrementOtpAttempts(long otpId);
        Task<bool> MarkOtpUsed(long otpId);
        Task<UserSession> CreateSession(UserSession userSession);
        Task<UserSession> GetSessionByHash(string refreshTokenHash);
        Task<RotateSession> RotateSession(RotateSession rotateSession);
        Task<bool> RevokeSession(int userId, string refreshTokenHash);
        Task<int> RevokeAllSessions(int userId, long? exceptSessionId);
        Task InsertAuditLog(AuditLog auditLog);
        Task<SaveResponse> Register(Register register);
        Task<UserLookup> GetByEmail(string email, string? tenantCode);
        Task<SaveResponse> UpdateProfile(UserProfileUpdateRequest model, int userId, int tenantId);
        Task<ProfilePicDbResult> UpdateProfilePicture(int userId, int tenantId, string ipAddress, string? newKey);
        Task<UserPermisisonsList> GetPermissionsByUser(int userId, int tenantId);
        Task<SaveResponse> Invite(InviteRequest inviteRequest, int invitedBy, int tenantId, string invitationTokenHash, DateTime expiresAt);
        Task<InvitationDetailsResult> GetInvitationDetails(string invitationTokenHash, int tenantId);
        Task<SaveResponse> CompleteInvitation(int tenantId, string invitationTokenHash, string passwordHash);
        Task<ProfileCompletionResult> GetProfileCompletion(int userId, int tenantId);
        Task<SaveResponse> ApproveProfile(int userId, int approvedBy, int tenantId);
        Task<SaveResponse> RejectProfile(int userId, string reason, int rejectedBy, int tenantId);
        Task<UserViewList> List(UserSortWithPageParameters userSortWithPageParameters, int userId, int tenantId);
        Task<SaveResponse> Delete(int userId, int tenantId);
        Task<SaveResponse> ActiveInactive(bool isActive);
        Task<UserVerification> GetUserProfilePreview(int userId, int tenantId);
    }
    #endregion

    public class UserRepository : BaseRepository, IUserRepository
    {
        #region Constructor
        public UserRepository(IConfiguration configuration) : base(configuration)
        {
        }
        #endregion

        #region Authenticate
        public async Task<AuthenticateResult> Authenticate(string email, string tenantCode)
        {
            var data = new AuthenticateResult();
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Email", email);
                parameters.Add("@TenantCode", tenantCode);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<User>("[dbo].[User_Authenticate]", parameters, commandType: CommandType.StoredProcedure);

                data.ReturnValue = parameters.Get<int>("@ReturnValue");
                data.AuthunticateUser = result;
            }
            return data;
        }
        #endregion

        #region UpdateLoginFailure
        public async Task<LoginFailureResult> UpdateLoginFailure(int userId)
        {
            var data = new LoginFailureResult();
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<LoginFailureResult>("[dbo].[Users_UpdateLoginFailure]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                if (result != null)
                {
                    data = result;
                }
                data.ReturnValue = parameters.Get<int>("@ReturnValue");
            }
            return data;
        }
        #endregion

        #region UpdateLoginSuccess
        public async Task<bool> UpdateLoginSuccess(int userId, bool markEmailVerified)
        {
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@MarkEmailVerified", markEmailVerified);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                await connection.ExecuteAsync("[dbo].[Users_UpdateLoginSuccess]", parameters, commandType: CommandType.StoredProcedure);

                return parameters.Get<int>("@ReturnValue") == 0;
            }
        }
        #endregion

        #region GetById
        public async Task<User> GetById(int userId, int tenantId)
        {
            User data = null;
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@TenantId", tenantId);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<User>("[dbo].[Users_GetById]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                if (parameters.Get<int>("@ReturnValue") == 0)
                {
                    data = result;
                }
            }
            return data;
        }
        #endregion

        #region GetPasswordHash
        public async Task<string> GetPasswordHash(int userId, int tenantId)
        {
            string data = null;
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@TenantId", tenantId);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<string>("[dbo].[Users_GetPasswordHash]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                if (parameters.Get<int>("@ReturnValue") == 0)
                {
                    data = result;
                }
            }
            return data;
        }
        #endregion

        #region ChangePassword
        public async Task<SaveResponse> ChangePassword(ResetPassword resetPassword)
        {
            var data = new SaveResponse();
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", resetPassword.UserId);
                parameters.Add("@TenantId", resetPassword.TenantId);
                parameters.Add("@PasswordHash", resetPassword.NewPasswordHash);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                connection.Open();
                await connection.ExecuteAsync("[dbo].[Users_ChangePassword]", parameters, commandType: CommandType.StoredProcedure);
                data.ReturnValue = parameters.Get<int>("@ReturnValue");
            }
            return data;
        }
        #endregion

        #region CreateOtp
        public async Task<OtpCode> CreateOtp(OtpCode otpCode)
        {
            var data = new OtpCode();
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TenantId", otpCode.TenantId);
                parameters.Add("@UserId", otpCode.UserId);
                parameters.Add("@Purpose", otpCode.Purpose);
                parameters.Add("@ClientApp", otpCode.ClientApp);
                parameters.Add("@CodeHash", otpCode.CodeHash);
                parameters.Add("@ExpiresAt", otpCode.ExpiresAt, DbType.DateTime2);
                parameters.Add("@IPAddress", otpCode.IPAddress);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var otpId = await connection.QueryFirstOrDefaultAsync<long>(
                    "[dbo].[OtpCodes_Create]", parameters, commandType: CommandType.StoredProcedure);

                data.ReturnValue = parameters.Get<int>("@ReturnValue");
                if (data.ReturnValue == 0)
                    data.OtpId = otpId;
            }
            return data;
        }
        #endregion

        #region GetOtpById
        public async Task<OtpCode> GetOtpById(long otpId)
        {
            OtpCode data = null;
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@OtpId", otpId);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<OtpCode>("[dbo].[OtpCodes_GetById]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                if (parameters.Get<int>("@ReturnValue") == 0)
                {
                    data = result;
                }
            }
            return data;
        }
        #endregion

        #region GetLatestOtp
        public async Task<OtpCode> GetLatestOtp(int userId, string purpose)
        {
            OtpCode data = null;
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@Purpose", purpose);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<OtpCode>("[dbo].[OtpCodes_GetLatest]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                if (parameters.Get<int>("@ReturnValue") == 0)
                {
                    data = result;
                }
            }
            return data;
        }
        #endregion

        #region CountOtpSince
        public async Task<int> CountOtpSince(int userId, string purpose, DateTime since)
        {
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@Purpose", purpose);
                parameters.Add("@Since", since, DbType.DateTime2);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<int>("[dbo].[OtpCodes_CountSince]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result;
            }
        }
        #endregion

        #region IncrementOtpAttempts
        public async Task<int> IncrementOtpAttempts(long otpId)
        {
            int data = 0;
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@OtpId", otpId);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<int>("[dbo].[OtpCodes_IncrementAttempts]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                if (parameters.Get<int>("@ReturnValue") == 0)
                {
                    data = result;
                }
            }
            return data;
        }
        #endregion

        #region MarkOtpUsed
        public async Task<bool> MarkOtpUsed(long otpId)
        {
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@OtpId", otpId);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                await connection.ExecuteAsync("[dbo].[OtpCodes_MarkUsed]", parameters, commandType: CommandType.StoredProcedure);

                return parameters.Get<int>("@ReturnValue") == 0;
            }
        }
        #endregion

        #region CreateSession
        public async Task<UserSession> CreateSession(UserSession userSession)
        {
            var data = new UserSession();
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userSession.UserId);
                parameters.Add("@RefreshTokenHash", userSession.RefreshTokenHash);
                parameters.Add("@ExpiresAt", userSession.ExpiresAt, DbType.DateTime2);
                parameters.Add("@DeviceInfo", userSession.DeviceInfo);
                parameters.Add("@IPAddress", userSession.IPAddress);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<UserSession>("[dbo].[UserSessions_Create]",
                    parameters,
                    commandType: CommandType.StoredProcedure);
                data.ReturnValue = parameters.Get<int>("@ReturnValue");
                if (data.ReturnValue == 0)
                {
                    data = result;
                }
            }
            return data;
        }
        #endregion

        #region GetSessionByHash
        public async Task<UserSession> GetSessionByHash(string refreshTokenHash)
        {
            var data = new UserSession();
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@RefreshTokenHash", refreshTokenHash);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<UserSession>("[dbo].[UserSessions_GetByHash]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                if (result != null)
                {
                    data = result;
                }
                data.ReturnValue = parameters.Get<int>("@ReturnValue");
            }
            return data;
        }
        #endregion

        #region RotateSession
        public async Task<RotateSession> RotateSession(RotateSession rotateSession)
        {
            var data = new RotateSession();
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SessionId", rotateSession.SessionId);
                parameters.Add("@NewRefreshTokenHash", rotateSession.NewRefreshTokenHash);
                parameters.Add("@NewExpiresAt", rotateSession.NewExpiresAt, DbType.DateTime2);
                parameters.Add("@DeviceInfo", rotateSession.DeviceInfo);
                parameters.Add("@IPAddress", rotateSession.IpAddress);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<RotateSession>("[dbo].[UserSessions_Rotate]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                data.ReturnValue = parameters.Get<int>("@ReturnValue");

                if (data.ReturnValue == 0)
                {
                    data = result;
                }
            }
            return data;
        }
        #endregion

        #region RevokeSession
        public async Task<bool> RevokeSession(int userId, string refreshTokenHash)
        {
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@RefreshTokenHash", refreshTokenHash);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                await connection.ExecuteAsync("[dbo].[UserSessions_Revoke]", parameters, commandType: CommandType.StoredProcedure);

                return parameters.Get<int>("@ReturnValue") == 0;
            }
        }
        #endregion

        #region RevokeAllSessions
        public async Task<int> RevokeAllSessions(int userId, long? exceptSessionId)
        {
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserId", userId);
                parameters.Add("@ExceptSessionId", exceptSessionId, DbType.Int64);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<int>("[dbo].[UserSessions_RevokeAll]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result;
            }
        }
        #endregion

        #region InsertAuditLog
        public async Task InsertAuditLog(AuditLog auditLog)
        {
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TenantId", auditLog.TenantId);
                parameters.Add("@UserId", auditLog.UserId, DbType.Int32);
                parameters.Add("@ModuleId", auditLog.ModuleId, DbType.Int32);
                parameters.Add("@ActionType", auditLog.ActionType);
                parameters.Add("@TableName", auditLog.TableName);
                parameters.Add("@RecordId", auditLog.RecordId);
                parameters.Add("@OldValues", auditLog.OldValues);
                parameters.Add("@NewValues", auditLog.NewValues);
                parameters.Add("@IPAddress", auditLog.IPAddress);
                parameters.Add("@UserAgent", auditLog.UserAgent);

                connection.Open();
                await connection.ExecuteAsync("[dbo].[AuditLogs_Insert]", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        #endregion

        #region Register
        public async Task<SaveResponse> Register(Register register)
        {
            var data = new SaveResponse();
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TenantCode", register.TenantCode);
                parameters.Add("@FirstName", register.FirstName);
                parameters.Add("@LastName", register.LastName);
                parameters.Add("@Email", register.Email);
                parameters.Add("@PasswordHash", register.PasswordHash);
                parameters.Add("@RoleCode", register.RoleCode);

                parameters.Add("@NewUserId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@NewTenantId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                await connection.ExecuteAsync("[dbo].[Users_Register]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                data.ReturnValue = parameters.Get<int>("@ReturnValue");

                if (data.ReturnValue == 0 || data.ReturnValue == 4)
                {
                    data.UserId = parameters.Get<int>("@NewUserId");
                    data.TenantId = parameters.Get<int>("@NewTenantId");
                }
            }
            return data;
        }
        #endregion

        #region GetByEmail
        public async Task<UserLookup> GetByEmail(string email, string? tenantCode)
        {
            var data = new UserLookup();
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Email", email);
                parameters.Add("@TenantCode", tenantCode);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                connection.Open();
                var result = await connection.QueryFirstOrDefaultAsync<UserLookup>("[dbo].[Users_GetByEmail]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                if (result != null)
                {
                    data = result;
                }
                data.ReturnValue = parameters.Get<int>("@ReturnValue");
            }
            return data;
        }
        #endregion

        #region UpdateProfile
        public async Task<SaveResponse> UpdateProfile(UserProfileUpdateRequest model, int userId, int tenantId)
        {
            var data = new SaveResponse();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameter = new DynamicParameters();
                dynamicParameter.Add("@UserId", userId);
                dynamicParameter.Add("@TenantId", tenantId);
                dynamicParameter.Add("@FirstName", model.FirstName);
                dynamicParameter.Add("@MiddleName", model.MiddleName);
                dynamicParameter.Add("@LastName", model.LastName);
                dynamicParameter.Add("@Email", model.Email);
                dynamicParameter.Add("@PhoneNumber", model.PhoneNumber);
                dynamicParameter.Add("@AddressLine1", model.AddressLine1);
                dynamicParameter.Add("@AddressLine2", model.AddressLine2);
                dynamicParameter.Add("@City", model.City);
                dynamicParameter.Add("@State", model.State);
                dynamicParameter.Add("@ZipCode", model.ZipCode);
                dynamicParameter.Add("@Country", model.Country);
                dynamicParameter.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                await dbConnection.ExecuteAsync("[dbo].[Users_UpdateProfile]", dynamicParameter, commandType: CommandType.StoredProcedure);
                data.ReturnValue = dynamicParameter.Get<int>("@ReturnValue");
            }
            return data;
        }
        #endregion

        #region UpdateProfilePicture
        public async Task<ProfilePicDbResult> UpdateProfilePicture(int userId, int tenantId, string ipAddress, string? newKey)
        {
            using var connection = CreateConnection();
            var parameter = new DynamicParameters();

            parameter.Add("@UserId", userId);
            parameter.Add("@TenantId", tenantId);
            parameter.Add("@ProfilePictureKey", newKey);
            parameter.Add("@ModifiedBy", userId);
            parameter.Add("@IPAddress", ipAddress);
            parameter.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            var rows = await connection.QueryAsync<string?>(
                "[dbo].[Users_ProfilePicUpdate]", parameter, commandType: CommandType.StoredProcedure);

            var oldKey = rows.FirstOrDefault();
            return new ProfilePicDbResult
            {
                ReturnValue = parameter.Get<int>("@ReturnValue"),
                OldKey = oldKey
            };
        }
        #endregion

        #region GetPermissionsByUser
        public async Task<UserPermisisonsList> GetPermissionsByUser(int userId, int tenantId)
        {
            var data = new UserPermisisonsList();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@UserId", userId);
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                dbConnection.Open();
                var result = await dbConnection.QueryMultipleAsync(
                    "[dbo].[Permissions_GetByUser]", dynamicParameters, commandType: CommandType.StoredProcedure);
                data.UserPermisisons = result.Read<UserPermisisons>().ToList();
                data.TotalCount = dynamicParameters.Get<int>("@ReturnValue");
            }
            return data;
        }
        #endregion

        #region Invite
        public async Task<SaveResponse> Invite(InviteRequest inviteRequest, int invitedBy, int tenantId, string invitationTokenHash, DateTime expiresAt)
        {
            var data = new SaveResponse();

            using (var dbConnection = CreateConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@FirstName", inviteRequest.FirstName);
                parameters.Add("@MiddleName", inviteRequest.MiddleName);
                parameters.Add("@LastName", inviteRequest.LastName);
                parameters.Add("@Email", inviteRequest.Email);
                parameters.Add("@RoleId", inviteRequest.RoleId);
                parameters.Add("@TenantId", tenantId);
                parameters.Add("@InvitedBy", invitedBy);
                parameters.Add("@InvitationTokenHash", invitationTokenHash);
                parameters.Add("@ExpiresAt", expiresAt, DbType.DateTime2);

                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                parameters.Add("@NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                dbConnection.Open();

                await dbConnection.ExecuteAsync("[dbo].[Users_Invite]", parameters, commandType: CommandType.StoredProcedure);

                data.ReturnValue = parameters.Get<int>("@ReturnValue");

                if (data.ReturnValue == 0)
                {
                    data.NewId = parameters.Get<int>("@NewId");
                }
            }

            return data;
        }
        #endregion

        #region GetInvitationDetails
        public async Task<InvitationDetailsResult> GetInvitationDetails(string invitationTokenHash, int tenantId)
        {
            var data = new InvitationDetailsResult();

            using (var dbConnection = CreateConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@TenantId", tenantId);
                parameters.Add("@InvitationTokenHash", invitationTokenHash);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                dbConnection.Open();

                var result = await dbConnection.QueryFirstOrDefaultAsync<InvitationDetailsResult>(
                    "[dbo].[Users_GetInvitationDetails]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                data.ReturnValue = parameters.Get<int>("@ReturnValue");

                if (result != null)
                {
                    data = result;
                    data.ReturnValue = parameters.Get<int>("@ReturnValue");
                }
            }

            return data;
        }
        #endregion

        #region CompleteInvitation
        public async Task<SaveResponse> CompleteInvitation(int tenantId, string invitationTokenHash, string passwordHash)
        {
            var data = new SaveResponse();

            using (var dbConnection = CreateConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@TenantId", tenantId);
                parameters.Add("@InvitationTokenHash", invitationTokenHash);
                parameters.Add("@PasswordHash", passwordHash);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                dbConnection.Open();

                await dbConnection.ExecuteAsync(
                    "[dbo].[Users_CompleteInvitation]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                data.ReturnValue = parameters.Get<int>("@ReturnValue");
            }

            return data;
        }
        #endregion

        #region GetProfileCompletion
        public async Task<ProfileCompletionResult> GetProfileCompletion(int userId, int tenantId)
        {
            var data = new ProfileCompletionResult();

            using (var dbConnection = CreateConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@UserId", userId);
                parameters.Add("@TenantId", tenantId);
                parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                dbConnection.Open();

                var result = await dbConnection.QueryFirstOrDefaultAsync<ProfileCompletionResult>(
                    "[dbo].[Users_GetProfileCompletion]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                data.ReturnValue = parameters.Get<int>("@ReturnValue");

                if (result != null)
                {
                    data = result;
                    data.ReturnValue = parameters.Get<int>("@ReturnValue");
                }
            }

            return data;
        }
        #endregion

        #region GetUserProfilePreview
        public async Task<UserVerification> GetUserProfilePreview(int userId, int tenantId)
        {
            using (var connection = CreateConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@UserId", userId);
                parameters.Add("@TenantId", tenantId);

                var result = await connection.QueryFirstOrDefaultAsync<UserVerification>(
                    "[dbo].[Users_GetProfilePreview]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }

        #endregion

        #region ApproveProfile
        public async Task<SaveResponse> ApproveProfile(int userId, int approvedBy, int tenantId)
        {
            var data = new SaveResponse();

            using (var dbConnection = CreateConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@UserId", userId);
                parameters.Add("@ApprovedBy", approvedBy);
                parameters.Add("@TenantId", tenantId);

                parameters.Add(
                    "@ReturnValue",
                    dbType: DbType.Int32,
                    direction: ParameterDirection.ReturnValue);

                dbConnection.Open();

                await dbConnection.ExecuteAsync(
                    "[dbo].[Users_ApproveProfile]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                data.ReturnValue = parameters.Get<int>("@ReturnValue");
            }

            return data;
        }
        #endregion

        #region RejectProfile
        public async Task<SaveResponse> RejectProfile(int userId, string reason, int rejectedBy, int tenantId)
        {
            var data = new SaveResponse();

            using (var dbConnection = CreateConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@UserId", userId);
                parameters.Add("@Reason", reason);
                parameters.Add("@RejectedBy", rejectedBy);
                parameters.Add("@TenantId", tenantId);

                parameters.Add(
                    "@ReturnValue",
                    dbType: DbType.Int32,
                    direction: ParameterDirection.ReturnValue);

                dbConnection.Open();

                await dbConnection.ExecuteAsync(
                    "[dbo].[Users_RejectProfile]",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                data.ReturnValue = parameters.Get<int>("@ReturnValue");
            }

            return data;
        }
        #endregion

        #region List
        public async Task<UserViewList> List(UserSortWithPageParameters userSortWithPageParameters, int userId, int tenantId)
        {
            var data = new UserViewList();
            using (var dbConnection = CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@ActingUserId", userId);
                parameters.Add("@TenantId", tenantId);
                parameters.Add("@IsActive", userSortWithPageParameters.IsActive);
                parameters.Add("@RoleId", userSortWithPageParameters.RoleId);
                parameters.Add("@Search", userSortWithPageParameters.SearchString);
                parameters.Add("@PageNumber", userSortWithPageParameters.PageNumber);
                parameters.Add("@PageSize", userSortWithPageParameters.PageSize);
                parameters.Add("@SortParameter", userSortWithPageParameters.SortParameter);
                parameters.Add("@SortDirection", userSortWithPageParameters.SortDirection);

                dbConnection.Open();
                var result = await dbConnection.QueryMultipleAsync("[dbo].[Users_GetList]", parameters, commandType: CommandType.StoredProcedure);

                if (result is not null)
                {
                    data.Users = result.Read<UserView>().ToList();
                    data.TotalCount = result.Read<int>().FirstOrDefault();
                }
                dbConnection.Close();
            }
            return data;
        }
        #endregion

        #region Delete
        public async Task<SaveResponse> Delete(int userId, int tenantId)
        {
            var data = new SaveResponse();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("");
                dynamicParameters.Add("@TenantId", tenantId);
                dynamicParameters.Add("@ActingUserId", userId);
                dynamicParameters.Add("");
                dbConnection.Open();
                await dbConnection.ExecuteAsync(
                    "",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure
                    );
                dbConnection.Close();
            }
            return data;
        }
        #endregion

        #region ActiveInactive
        public async Task<SaveResponse> ActiveInactive(bool isActive)
        {
            var data = new SaveResponse();
            using (var dbConnection = CreateConnection())
            {
                var dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("");
                dynamicParameters.Add("");
                dynamicParameters.Add("", isActive);
                dynamicParameters.Add("");
                dynamicParameters.Add("");
                dynamicParameters.Add(name: "@ReturnValue", DbType.Int32, direction: ParameterDirection.ReturnValue);
                dbConnection.Open();
                var result = await dbConnection.ExecuteAsync(
                    "",
                    dynamicParameters,
                    commandType: CommandType.StoredProcedure
                    );
                data.ReturnValue = dynamicParameters.Get<int>("@ReturnValue");
                dbConnection.Close();
            }
            return data;
        }
        #endregion
    }
}