using GameStore.Application.Models.Identity;
using System.IdentityModel.Tokens.Jwt;

namespace GameStore.Application.Interfaces.Identity
{
    public interface IJwtSecurityService
    {
        Task<JwtSecurityToken> CreateTokenAsync(ApplicationUser applicationUser);
    }
}
