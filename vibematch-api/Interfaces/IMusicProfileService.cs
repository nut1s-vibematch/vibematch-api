using vibematch_api.Enums;
using vibematch_api.Models;

namespace vibematch_api.Interfaces;

public interface IMusicProfileService
{
    Task<MusicProfile?> GetByUserIdAsync(Guid userId);
    Task<RefreshResult> RefreshProfileAsync(Guid userId);
}