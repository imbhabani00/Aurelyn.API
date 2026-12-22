using Asp.Versioning;
using Aurelyn.Application.Dtos.Request.User;
using Aurelyn.Application.Dtos.Response;
using Aurelyn.Application.Services;
using Aurelyn.Domain.Common;
using Aurelyn.Domain.Models.AuditLog;
using Aurelyn.Domain.Models.Authuntication;
using Aurelyn.Domain.Models.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Aurelyn.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class UserController : BaseController
    {
        #region Properties
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;
        #endregion

        #region Constructor
        public UserController(
            IUserService userService,
            ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }
        #endregion

        #region GetProfile
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var apiResponse = new ApiResponse();
            try
            {
                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;
                if (userId <= 0 || tenantId <= 0)
                {
                    apiResponse = CreateFailedApiResponse("", HttpStatusCode.Unauthorized, "Invalid access token");
                    return new ObjectResult(apiResponse);
                }

                var user = await _userService.GetByIdAsync(userId, tenantId);
                if (user == null)
                {
                    apiResponse = CreateFailedApiResponse("", HttpStatusCode.NotFound, "User not found or inactive.");
                    return new ObjectResult(apiResponse);
                }

                apiResponse = CreateSuccessApiResponse(user);
                return new ObjectResult(apiResponse);
            }
            catch (Exception ex)
            {
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
                _logger.LogError(ex, "GetProfile: Error occurred while fetching user profile");
                return new ObjectResult(apiResponse);
            }
        }
        #endregion

        #region ChangePassword
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model)
        {
            var apiResponse = new ApiResponse();
            try
            {
                if (model == null
                    || string.IsNullOrWhiteSpace(model.CurrentPassword)
                    || string.IsNullOrWhiteSpace(model.NewPassword))
                {
                    apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "Current password and new password are required.");
                    return new ObjectResult(apiResponse);
                }

                if (model.NewPassword != model.ConfirmPassword)
                {
                    apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "New password and confirm password do not match.");
                    return new ObjectResult(apiResponse);
                }

                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;
                if (userId <= 0 || tenantId <= 0)
                {
                    apiResponse = CreateFailedApiResponse("", HttpStatusCode.Unauthorized, "Invalid access token");
                    return new ObjectResult(apiResponse);
                }

                // the current session stays signed in, every other session is revoked
                long? currentSessionId = CurrentSessionId;

                var resetPasswordDetails = new ResetPassword()
                {
                    UserId = userId,
                    TenantId = tenantId,
                    CurrentPassword = model.CurrentPassword,
                    NewPassword = model.NewPassword,
                    CurrentSessionId = model.CurrentSessionId
                };
                var result = await _userService.ChangePasswordAsync(resetPasswordDetails);

                switch (result.ReturnValue)
                {
                    case 0:
                        await WriteAuditAsync(tenantId, userId, "UPDATE", "tbl_Users", userId.ToString(), "Password changed, other sessions revoked");
                        _logger.LogInformation("ChangePassword: Password changed - UserId: {UserId}", userId);
                        apiResponse = CreateSuccessApiResponse(new { Message = "Password changed successfully." });
                        break;
                    case 1:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.NotFound, "User not found.");
                        break;
                    case 2:
                        await WriteAuditAsync(tenantId, userId, "UPDATE", "tbl_Users", userId.ToString(), "Password change failed: wrong current password");
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "Current password is incorrect.");
                        break;
                    case 3:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "New password must be 8-72 characters and include upper case, lower case, a number and a special character.");
                        break;
                    case 4:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, "New password must be different from the current password.");
                        break;
                    default:
                        apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "Unable to change password.");
                        break;
                }
                return new ObjectResult(apiResponse);
            }
            catch (Exception ex)
            {
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
                _logger.LogError(ex, "ChangePassword: Error occurred while changing password");
                return new ObjectResult(apiResponse);
            }
        }
        #endregion

        #region Helpers
        private async Task WriteAuditAsync(int tenantId, int? userId, string actionType, string tableName, string recordId, string newValues)
        {
            try
            {
                await _userService.InsertAuditLogAsync(new AuditLog
                {
                    TenantId = tenantId,
                    UserId = userId,
                    ActionType = actionType,
                    TableName = tableName,
                    RecordId = recordId,
                    NewValues = newValues,
                    IPAddress = GetIpAddress(),
                    UserAgent = GetUserAgent()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Audit: Failed to write audit log - {ActionType} {TableName}", actionType, tableName);
            }
        }
        #endregion

        #region UpdateProfile
        [HttpPost]
        [Route("profile-update")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(UserProfileUpdateRequest model)
        {
            var response = new ApiResponse();
            try
            {
                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;

                if (userId <= 0 || tenantId <= 0)
                {
                    return new ObjectResult(
                        CreateFailedApiResponse(
                            "",
                            HttpStatusCode.Unauthorized,
                            "Invalid or missing user authentication."
                        )
                    );
                }
                var data = await _userService.UpdateProfileAsync(model, userId, tenantId);

                switch (data.ReturnValue)
                {
                    case 0:
                        response = CreateSuccessApiResponse(
                            data,
                            HttpStatusCode.OK,
                            "Profile updated successfully."
                        );
                        break;

                    case 1:
                        response = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.NotFound,
                            "User not found."
                        );
                        break;

                    case 2:
                        response = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.Forbidden,
                            "Your account or role is inactive."
                        );
                        break;

                    default:
                        response = CreateFailedApiResponse(
                            "",
                            HttpStatusCode.BadRequest,
                            "Failed to update profile."
                        );
                        break;
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateProfile: Error occurred while updating profile");
                response = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
            }
            return new ObjectResult(response);
        }
        #endregion

        #region UpdateProfilePicture
        [HttpPost("profile-picture-update")]
        [Authorize]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateProfilePicture([FromForm] ProfilePictureUploadRequest profilePictureUploadRequest)
        {
            ApiResponse apiResponse;
            try
            {
                var result = await _userService.UpdateProfilePictureAsync(
                    CurrentUserId ?? 0, CurrentTenantId ?? 0, GetIpAddress(), profilePictureUploadRequest.File);

                apiResponse = result.ReturnValue == 0
                    ? CreateSuccessApiResponse(new { key = result.Key, url = result.Url },
                                               HttpStatusCode.OK, "Profile picture updated successfully.")
                    : CreateFailedApiResponse("", HttpStatusCode.NotFound, "User not found.");
            }
            catch (InvalidOperationException ex)
            {
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateProfilePicture error");
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError,
                                                      "An error occurred while processing your request");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetUserPermissions
        [HttpGet("users-permissions")]
        [Authorize]
        public async Task<IActionResult> GetUserPermissions()
        {
            var apiResponse = new ApiResponse();
            try
            {
                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;

                var permissions = await _userService.PermissionsGetByUserAsync(userId, tenantId);
                apiResponse = CreateSuccessApiResponse(permissions);
                return new ObjectResult(apiResponse);
            }
            catch (Exception ex)
            {
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
                _logger.LogError(ex, "GetUserPermissions: Error occurred while fetching user permissions");
                return new ObjectResult(apiResponse);
            }
        }
        #endregion

        #region InviteUser
        [HttpPost]
        [Route("invite")]
        [Authorize]
        public async Task<IActionResult> InviteUser([FromBody] InviteRequest inviteRequest)
        {
            var apiResponse = new ApiResponse();

            try
            {
                if (inviteRequest == null)
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Invalid invitation request.");

                    return new ObjectResult(apiResponse);
                }

                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;

                if (userId <= 0 || tenantId <= 0)
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.Unauthorized,
                        "Invalid access token.");

                    return new ObjectResult(apiResponse);
                }

                var result = await _userService.InviteAsync(
                    inviteRequest,
                    userId,
                    tenantId);

                if (result.ReturnValue == 0)
                {
                    apiResponse = CreateSuccessApiResponse(
                        result,
                        HttpStatusCode.OK,
                        "User invited successfully.");
                }
                else
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Failed to invite user. Please check the invitation details.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "InviteUser error");

                apiResponse = CreateFailedApiResponse(
                    "",
                    HttpStatusCode.InternalServerError,
                    "An error occurred while processing your request.");
            }

            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetInvitationDetails
        [HttpGet]
        [Route("invitation-details")]
        [AllowAnonymous]
        public async Task<IActionResult> GetInvitationDetails(
            [FromQuery] string token,
            [FromQuery] int tenantId)
        {
            var apiResponse = new ApiResponse();

            try
            {
                if (string.IsNullOrWhiteSpace(token) || tenantId <= 0)
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Invalid invitation link.");

                    return new ObjectResult(apiResponse);
                }

                var result = await _userService.GetInvitationDetails(
                    token,
                    tenantId);

                apiResponse = result.ReturnValue == 0
                    ? CreateSuccessApiResponse(
                        result,
                        HttpStatusCode.OK,
                        "Invitation details retrieved successfully.")
                    : CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Invitation is invalid or expired.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetInvitationDetails error");

                apiResponse = CreateFailedApiResponse(
                    "",
                    HttpStatusCode.InternalServerError,
                    "An error occurred while processing your request.");
            }

            return new ObjectResult(apiResponse);
        }
        #endregion

        #region CompleteInvitation
        [HttpPost]
        [Route("complete-invitation")]
        [AllowAnonymous]
        public async Task<IActionResult> CompleteInvitation(
            [FromBody] CompleteInvitationRequest request)
        {
            var apiResponse = new ApiResponse();

            try
            {
                if (string.IsNullOrWhiteSpace(request.Token) ||
                    request.TenantId <= 0 ||
                    string.IsNullOrWhiteSpace(request.Password))
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Invalid invitation details.");

                    return new ObjectResult(apiResponse);
                }

                var result = await _userService.CompleteInvitation(request);

                apiResponse = result.ReturnValue == 0
                    ? CreateSuccessApiResponse(
                        result,
                        HttpStatusCode.OK,
                        "Invitation accepted successfully. Your account is now active.")
                    : CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Unable to complete invitation. The link may be invalid or expired.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CompleteInvitation error");

                apiResponse = CreateFailedApiResponse(
                    "",
                    HttpStatusCode.InternalServerError,
                    "An error occurred while processing your request.");
            }

            return new ObjectResult(apiResponse);
        }
        #endregion

        #region GetProfileCompletion
        [HttpGet]
        [Route("profile-completion")]
        [Authorize]
        public async Task<IActionResult> GetProfileCompletion()
        {
            var apiResponse = new ApiResponse();

            try
            {
                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;

                if (userId <= 0 || tenantId <= 0)
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.Unauthorized,
                        "Invalid access token.");

                    return new ObjectResult(apiResponse);
                }

                var result = await _userService.GetProfileCompletion(
                    userId,
                    tenantId);

                apiResponse = result.ReturnValue == 0
                    ? CreateSuccessApiResponse(
                        result,
                        HttpStatusCode.OK,
                        "Profile completion retrieved successfully.")
                    : CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Unable to retrieve profile completion.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetProfileCompletion error");

                apiResponse = CreateFailedApiResponse(
                    "",
                    HttpStatusCode.InternalServerError,
                    "An error occurred while processing your request.");
            }

            return new ObjectResult(apiResponse);
        }
        #endregion

        #region PreviewProfile
        [HttpGet]
        [Route("preview-profile")]
        [Authorize]
        public async Task<IActionResult> PreviewProfile([FromQuery] int userId)
        {
            var apiResponse = new ApiResponse();

            try
            {
                var actingUserId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;

                if (actingUserId <= 0 || tenantId <= 0)
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.Unauthorized,
                        "Invalid access token.");

                    return new ObjectResult(apiResponse);
                }

                if (userId <= 0)
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Invalid user ID.");

                    return new ObjectResult(apiResponse);
                }

                var result = await _userService.GetUserProfilePreviewAsync(userId,tenantId);

                if (result == null)
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.NotFound,
                        "User profile not found.");

                    return new ObjectResult(apiResponse);
                }

                apiResponse = CreateSuccessApiResponse(
                    result,
                    HttpStatusCode.OK,
                    "User profile retrieved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PreviewProfile error");

                apiResponse = CreateFailedApiResponse(
                    "",
                    HttpStatusCode.InternalServerError,
                    "An error occurred while retrieving the user profile.");
            }

            return new ObjectResult(apiResponse);
        }

        #endregion

        #region ApproveProfile
        [HttpPost]
        [Route("approve-profile")]
        [Authorize]
        public async Task<IActionResult> ApproveProfile(
            [FromBody] ProfileApprovalRequest request)
        {
            var apiResponse = new ApiResponse();

            try
            {
                if (request == null || request.UserId <= 0)
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Invalid user details.");

                    return new ObjectResult(apiResponse);
                }

                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;

                if (userId <= 0 || tenantId <= 0)
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.Unauthorized,
                        "Invalid access token.");

                    return new ObjectResult(apiResponse);
                }

                var result = await _userService.ApproveProfileAsync(
                    request.UserId,
                    userId,
                    tenantId);

                apiResponse = result.ReturnValue == 0
                    ? CreateSuccessApiResponse(
                        result,
                        HttpStatusCode.OK,
                        "Profile approved successfully.")
                    : CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Unable to approve profile.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "ApproveProfile error. UserId: {UserId}",
                    request?.UserId);

                apiResponse = CreateFailedApiResponse(
                    "",
                    HttpStatusCode.InternalServerError,
                    "An error occurred while processing your request.");
            }

            return new ObjectResult(apiResponse);
        }
        #endregion

        #region RejectProfile
        [HttpPost]
        [Route("reject-profile")]
        [Authorize]
        public async Task<IActionResult> RejectProfile(
            [FromBody] ProfileRejectionRequest request)
        {
            var apiResponse = new ApiResponse();

            try
            {
                if (request == null ||
                    request.UserId <= 0 ||
                    string.IsNullOrWhiteSpace(request.Reason))
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "User ID and rejection reason are required.");

                    return new ObjectResult(apiResponse);
                }

                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;

                if (userId <= 0 || tenantId <= 0)
                {
                    apiResponse = CreateFailedApiResponse(
                        "",
                        HttpStatusCode.Unauthorized,
                        "Invalid access token.");

                    return new ObjectResult(apiResponse);
                }

                var result = await _userService.RejectProfileAsync(
                    request.UserId,
                    request.Reason,
                    userId,
                    tenantId);

                apiResponse = result.ReturnValue == 0
                    ? CreateSuccessApiResponse(
                        result,
                        HttpStatusCode.OK,
                        "Profile rejected successfully.")
                    : CreateFailedApiResponse(
                        "",
                        HttpStatusCode.BadRequest,
                        "Unable to reject profile.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "RejectProfile error. UserId: {UserId}",
                    request?.UserId);

                apiResponse = CreateFailedApiResponse(
                    "",
                    HttpStatusCode.InternalServerError,
                    "An error occurred while processing your request.");
            }

            return new ObjectResult(apiResponse);
        }
        #endregion

        #region List
        [HttpGet]
        [Route("list")]
        [Authorize]
        public async Task<IActionResult> List([FromQuery] UserSortWithPageParameters parameters)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;
                var users = await _userService.ListAsync(parameters, userId, tenantId);
                apiResponse = CreateSuccessApiResponse(users);
            }
            catch (Exception ex)
            {
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
                _logger.LogError(ex, "List: Error occurred while fetching user list");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region Delete
        [HttpDelete]
        [Route("delete")]
        [Authorize]
        public async Task<IActionResult> Delete()
        {
            var apiResponse = new ApiResponse();
            try
            {
                var userId = CurrentUserId ?? 0;
                var tenantId = CurrentTenantId ?? 0;
                var response = await _userService.DeleteAsync(userId, tenantId);
                apiResponse = response is not null ? CreateSuccessApiResponse(response, HttpStatusCode.OK, "") : CreateFailedApiResponse("", HttpStatusCode.NotFound, "");
            }
            catch (Exception ex)
            {
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
                _logger.LogError(ex, "Delete: Error occurred while deleting user");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion

        #region ActiveInactive
        [HttpPost]
        [Route("active-inactive")]
        [Authorize]
        public async Task<IActionResult> ActiveInactive(bool isActive)
        {
            var apiResponse = new ApiResponse();
            try
            {
                var tenantId = CurrentTenantId ?? 0;
                var userId = CurrentUserId ?? 0;
                var ipAddress = GetIpAddress();
                var response = await _userService.ActiveInactiveAsync(isActive);
                apiResponse = response is not null ? CreateSuccessApiResponse(response, HttpStatusCode.OK, "") : CreateFailedApiResponse("", HttpStatusCode.NotFound, "");
            }
            catch (Exception ex)
            {
                apiResponse = CreateFailedApiResponse("", HttpStatusCode.InternalServerError, "An error occurred while processing your request");
                _logger.LogError(ex, "ActiveInactive: Error occurred while updating user status");
            }
            return new ObjectResult(apiResponse);
        }
        #endregion
    }
}