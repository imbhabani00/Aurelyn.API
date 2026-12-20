namespace Aurelyn.Application.Dtos.Request.User
{
    public class InviteRequest
    {
        public string FirstName { get; set; }

        public string? MiddleName { get; set; }

        public string? LastName { get; set; }

        public string Email { get; set; }

        public int RoleId { get; set; }
    }
    public class CompleteInvitationRequest
    {
        public string Token { get; set; }
        public int TenantId { get; set; }
        public string Password { get; set; }
    }

    public class ProfileApprovalRequest
    {
        public int UserId { get; set; }
    }

    public class ProfileRejectionRequest
    {
        public int UserId { get; set; }
        public string Reason { get; set; }
    }
}