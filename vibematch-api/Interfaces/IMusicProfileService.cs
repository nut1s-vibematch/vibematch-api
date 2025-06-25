using vibematch_api.Models;

namespace vibematch_api.Interfaces;

public interface IMusicProfileService
{
    Task<MusicProfile?> GetByUserIdAsync(Guid userId);
}