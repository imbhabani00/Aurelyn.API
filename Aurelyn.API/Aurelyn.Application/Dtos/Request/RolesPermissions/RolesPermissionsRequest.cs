namespace Aurelyn.Application.Dtos.Request.RolesPermissions
{
    public class RolesPermissionsRequest
    {
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? Description { get; set; }
        public int? RoleTypeId { get; set; }
        public string? PermissionIds { get; set; }
    }
    public class PermissionsRequest {
        public int RoleId { get; set; }
        public string? PermissionIds { get; set; }
    }
}