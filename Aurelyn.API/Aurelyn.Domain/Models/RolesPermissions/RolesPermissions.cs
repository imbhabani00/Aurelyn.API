namespace Aurelyn.Domain.Models.RolesPermissions
{
    public class RolesPermissions
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleCode { get; set; }
        public string Description { get; set; }
        public int RoleLevel { get; set; }
        public bool IsSystemRole { get; set; }
        public bool IsActive { get; set; }
        public int PermissionCount { get; set; }
        public int UserCount { get; set; }
        public bool CanEdit { get; set; }
    }

    public class RolesPermissionsList
    {
        public List<RolesPermissions> RolesPermissions { get; set; }
        public int TotalCount { get; set; }
    }
}