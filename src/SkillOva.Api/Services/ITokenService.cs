using SkillOva.Core.Entities;

namespace SkillOva.Api.Services
{
    public interface ITokenService
    {
        string GenerateToken(ApplicationUser user);
    }
}
