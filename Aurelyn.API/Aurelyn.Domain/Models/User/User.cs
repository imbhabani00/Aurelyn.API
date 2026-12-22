namespace Aurelyn.Domain.Models.User
{
    #region User
    public class User
    {
        public int UserId { get; set; }
        public int TenantId { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleCode { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string AccountStatus { get; set; }
        public bool EmailVerified { get; set; }
        public bool PhoneVerified { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastLoginDate { get; set; }
        public int FailedLoginAttempts { get; set; }
        public DateTime LockedUntil { get; set; }
        public DateTime CreatedDate { get; set; }
        public string PasswordHash { get; set; }
        public string Initials { get; set; }
        public string FullName { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string? AddressLine2 { get; set; }
        public string AddressLine1 { get; set; }
        public string ProfilePictureKey { get; set; }
        public string ProfileVerificationStatus { get; set; }
        public string? ProfileRejectionReason { get; set; }

    }
    #endregion

    #region AuthenticateResult
    public class AuthenticateResult
    {
        public int ReturnValue { get; set; }
        public User? AuthunticateUser { get; set; }
    }
    #endregion

    #region ProfileCompletionResult
    public class ProfileCompletionResult
    {
        public int ReturnValue { get; set; }
        public int UserId { get; set; }
        public int TenantId { get; set; }
        public string RoleCode { get; set; }
        public bool IsProfileComplete { get; set; }
        public int CompletionPercentage { get; set; }
    }
    #endregion

    #region UserDetails
    public class UserDetails
    {
        public int UserId { get; set; }
        public int TenantId { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleCode { get; set; }
        public string Initials { get; set; }
        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string AccountStatus { get; set; }
        public bool EmailVerified { get; set; }
        public bool PhoneVerified { get; set; }
        public bool IsActive { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string AddressLine2 { get; set; }
        public string AddressLine1 { get; set; }
    }
    #endregion

    #region UserDetailsList
    public class UserDetailsList
    {
        public List<UserDetails> Users { get; set; }
        public int TotalCount { get; set; }
    }
    #endregion

    #region UserProfileUpdateRequest
    public class UserProfileUpdateRequest
    {
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
    }
    #endregion

    #region UpdateProfilePictureRequest
    public class UpdateProfilePictureRequest
    {
        public string? ProfilePictureKey { get; set; }
        public int ModifiedBy { get; set; }
    }
    #endregion

    #region UserPermisisons
    public class UserPermisisons
    {
        public string PermissionCode { get; set; }
        public string ModuleCode { get; set; }

    }
    public class UserPermisisonsList
    {
        public List<UserPermisisons> UserPermisisons { get; set; }
        public int TotalCount { get; set; }
    }
    #endregion

    #region UserView
    public class UserView
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
        public string Address { get; set; }
        public DateTime? LockedUntil { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string Initials { get; set; }
        public string ProfileVerificationStatus { get; set; }
    }

    public class UserViewList
    {
        public List<UserView> Users { get; set; }
        public int TotalCount { get; set; }
    }
    #endregion

    #region InvitationDetailsResult
    public class InvitationDetailsResult
    {
        public int ReturnValue { get; set; }
        public bool IsValid { get; set; }
        public long InvitationId { get; set; }
        public int UserId { get; set; }
        public int TenantId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public int RoleId { get; set; }
        public string RoleCode { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string Message { get; set; }
    #endregion
    }
}