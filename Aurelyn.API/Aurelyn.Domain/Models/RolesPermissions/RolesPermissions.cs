namespace Aurelyn.Domain.Models.RolesPermissions
{
    #region Roles
    public class Roles
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string RoleCode { get; set; }
        public string Description { get; set; }
        public int RoleLevel { get; set; }
        public int? RoleTypeId { get; set; }
        public bool IsSystemRole { get; set; }
        public bool IsActive { get; set; }
        public int PermissionCount { get; set; }
        public int UserCount { get; set; }
        public bool CanEdit { get; set; }
    }

    public class RolesList
    {
        public List<Roles> Roles { get; set; }
        public int TotalCount { get; set; }
    }
    #endregion

    #region RoleMatrix
    public class RoleMatrixHeader
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = "";
        public string RoleCode { get; set; } = "";
        public string? Description { get; set; }
        public int RoleLevel { get; set; }
        public bool IsSystemRole { get; set; }
        public bool CanEdit { get; set; }          
    }

    public class PermissionRow
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; } = "";
        public string ModuleCode { get; set; } = "";
        public int DisplayOrder { get; set; }
        public int PermissionId { get; set; }
        public string PermissionName { get; set; } = "";
        public string PermissionCode { get; set; } = "";
        public string? ActionCode { get; set; }    
        public bool IsStandard { get; set; }      
        public bool IsAllowed { get; set; }      
        public bool CanGrant { get; set; }     
    }

    public class RoleMatrix
    {
        public RoleMatrixHeader Role { get; set; } = new();
        public List<PermissionRow> Permissions { get; set; } = new();
    }
    #endregion
}