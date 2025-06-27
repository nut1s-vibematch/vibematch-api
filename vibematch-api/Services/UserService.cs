using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using vibematch_api.Database;
using vibematch_api.DTOs;
using vibematch_api.Interfaces;
using vibematch_api.Models;
using vibematch_api.Serializers;
using vibematch_api.Utils;

namespace vibematch_api.Services;

public class UserService(
    ApplicationDbContext db,
    IStorageService storage,
    IHttpClientFactory httpClientFactory,
    IOptions<YandexOptions> options) : IUserService
{
    private readonly YandexOptions _options = options.Value;
    
    public async Task<User> CreateOrUpdateSpotifyUserAsync(SpotifyUser spotifyUser, string encryptedRefreshToken)
    {
        var user = await db.Users
            .Include(u => u.Images)
            .Include(u => u.Bio)
            .FirstOrDefaultAsync(u => u.SpotifyId == spotifyUser.Id);

        var spotifyImages = spotifyUser.Images?.Select(img => new UserImage
        {
            Url = img.Url,
            Height = img.Height,
            Width = img.Width
        }).ToList() ?? [];

        if (user == null)
        {
            user = new User
            {
                SpotifyId = spotifyUser.Id,
                DisplayName = spotifyUser.DisplayName,
                Email = spotifyUser.Email,
                Images = spotifyImages,
                EncryptedRefreshToken = encryptedRefreshToken
            };
            db.Users.Add(user);
        }
        else
        {
            user.SpotifyId = spotifyUser.Id;
            user.Email = spotifyUser.Email;
            user.EncryptedRefreshToken = encryptedRefreshToken;
        }

        await db.SaveChangesAsync();
        return user;
    }
    
    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await db.Users
            .Include(u => u.Bio)
            .Include(u => u.Images)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
    
    public async Task<bool> UpdateProfileAsync(Guid userId, UpdateUserProfileDto dto)
    {
        var user = await db.Users
            .Include(u => u.Bio)
            .Include(u => u.Images)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return false;
        
        if (!string.IsNullOrWhiteSpace(dto.DisplayName))
            user.DisplayName = dto.DisplayName;
        if (dto.Age is not null)
            user.Age = dto.Age;
        if (dto.Gender is not null)
            user.Gender = dto.Gender.Value;
        if (dto.Status is not null)
            user.Status = dto.Status.Value;
        if (dto.MatchIntent is not null)
            user.MatchIntent = dto.MatchIntent.Value;
        
        if (dto.Bio is not null)
        {
            var newFacts = dto.Bio
                .Where(f => !string.IsNullOrWhiteSpace(f))
                .Select(f => f.Trim())
                .Distinct()
                .Take(5)
                .ToList();

            var existingFacts = user.Bio.Select(b => b.Fact).ToList();
            
            var factsToRemove = user.Bio
                .Where(f => !newFacts.Contains(f.Fact))
                .ToList();
            foreach (var fact in factsToRemove)
            {
                db.UserBioFacts.Remove(fact);
            }
            
            var factsToAdd = newFacts
                .Where(f => !existingFacts.Contains(f))
                .Select(f => new UserBioFact
                {
                    Fact = f,
                    User = user
                })
                .ToList();

            user.Bio.AddRange(factsToAdd);
        }
        
        if (dto.ImagesToDelete is { Count: > 0 })
        {
            foreach (var url in dto.ImagesToDelete)
            {
                var filename = Path.GetFileNameWithoutExtension(url);
                var fileIdPart = filename.Split('_').FirstOrDefault();
                if (string.IsNullOrEmpty(fileIdPart))
                    continue;

                var imagesToRemove = user.Images
                    .Where(i => i.Url.Contains(fileIdPart))
                    .ToList();

                foreach (var image in imagesToRemove)
                {
                    await storage.DeleteAsync(image.Url);
                    db.Remove(image);
                }
            }
        }

        if (dto.ImagesToUpload is { Count: > 0 })
        {
            foreach (var formFile in dto.ImagesToUpload)
            {
                var uploadedImages = await storage.UploadAsync(formFile, userId);
                user.Images.AddRange(uploadedImages);
            }
        }

        await db.SaveChangesAsync();
        
        return true;
    }
    
    public async Task<bool> UpdateLocationAsync(Guid userId, float latitude, float longitude)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return false;

        user.Latitude = latitude;
        user.Longitude = longitude;
        
        try
        {
            var httpClient = httpClientFactory.CreateClient();
            var requestUrl = $"https://geocode-maps.yandex.ru/1.x/?format=json&apikey={_options.GeocoderApiKey}&geocode={longitude},{latitude}&lang=en_US&kind=locality&results=1";

            var response = await httpClient.GetAsync(requestUrl);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var locality = root
                .GetProperty("response")
                .GetProperty("GeoObjectCollection")
                .GetProperty("featureMember")
                .EnumerateArray()
                .FirstOrDefault()
                .GetProperty("GeoObject")
                .GetProperty("metaDataProperty")
                .GetProperty("GeocoderMetaData")
                .GetProperty("Address")
                .GetProperty("Components")
                .EnumerateArray()
                .FirstOrDefault(c =>
                    c.GetProperty("kind").GetString() == "locality")
                .GetProperty("name")
                .GetString();

            if (!string.IsNullOrWhiteSpace(locality))
                user.City = locality;
        }
        catch
        {
            // Глушим ошибки геокодирования
        }

        await db.SaveChangesAsync();
        return true;
    }
}