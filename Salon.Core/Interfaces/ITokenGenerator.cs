using Salon.Core.Entities;

namespace Salon.Core.Interfaces
{
    public interface ITokenGenerator
    {
        string GenerateToken(User user);
    }
}