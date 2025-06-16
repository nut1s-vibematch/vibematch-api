using vibematch_api.Models;

namespace vibematch_api.Interfaces;

public interface IJwtService
{
    string GenerateJwt(User user);
}