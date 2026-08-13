using Microsoft.AspNetCore.Identity;

namespace HoldingSaas.Core.Entities;

public class AppUser : IdentityUser<Guid>
{
    public string Nome { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
