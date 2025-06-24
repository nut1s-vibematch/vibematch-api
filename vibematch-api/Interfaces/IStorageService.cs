using vibematch_api.Models;

namespace vibematch_api.Interfaces;

public interface IStorageService
{
    Task<List<UserImage>> UploadAsync(IFormFile file, Guid userId);
    Task DeleteAsync(string url);
}