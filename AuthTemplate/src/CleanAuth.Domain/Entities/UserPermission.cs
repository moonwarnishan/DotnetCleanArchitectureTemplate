namespace CleanAuth.Domain.Entities;

public class UserPermission
{
    public string UserId { get; set; } = string.Empty;
    public Guid PermissionId { get; set; }
    public DateTimeOffset AssignedAt { get; set; }
    public string? AssignedBy { get; set; }
    
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual Permission Permission { get; set; } = null!;
}