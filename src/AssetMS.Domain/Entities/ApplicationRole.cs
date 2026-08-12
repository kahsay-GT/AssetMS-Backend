using Microsoft.AspNetCore.Identity;

namespace AssetMS.Domain.Entities;

public class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
    
    public ApplicationRole() { }
    public ApplicationRole(string name) : base(name) { }
}
