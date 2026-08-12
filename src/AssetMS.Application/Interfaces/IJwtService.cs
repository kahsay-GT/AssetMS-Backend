using AssetMS.Domain.Entities;

namespace AssetMS.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(ApplicationUser user, IList<string> roles);
}
