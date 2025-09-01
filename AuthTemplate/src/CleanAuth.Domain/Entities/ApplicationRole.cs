using Microsoft.AspNetCore.Identity;

namespace CleanAuth.Domain.Entities;

public class ApplicationRole : IdentityRole
{
    public string? Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}