using CleanAuth.Domain.Common;

namespace CleanAuth.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public string Token { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public string? RevokedBy { get; set; }
    public string? ReplacedByToken { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    
    public virtual ApplicationUser User { get; set; } = null!;
    
    public bool IsActive => !IsRevoked && DateTimeOffset.UtcNow < ExpiresAt;
}