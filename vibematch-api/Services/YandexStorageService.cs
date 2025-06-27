using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Processing;
using vibematch_api.Interfaces;
using vibematch_api.Models;
using Image = SixLabors.ImageSharp.Image;

namespace vibematch_api.Services;

public class YandexStorageService : IStorageService
{
    private readonly string _bucket;
    private readonly string _cdnDomain;
    private readonly AmazonS3Client _s3;
    private static readonly (int Width, int Height)[] Sizes = [ (300, 300), (64, 64) ];

    public YandexStorageService(IConfiguration config)
    {
        _bucket = config["YandexStorage:Bucket"]!;
        _cdnDomain = config["YandexStorage:CDN"]!;

        var credentials = new BasicAWSCredentials(
            config["YandexStorage:AccessKey"]!,
            config["YandexStorage:SecretKey"]!
        );

        var s3Config = new AmazonS3Config
        {
            ServiceURL = "https://s3.yandexcloud.net",
            ForcePathStyle = true
        };

        _s3 = new AmazonS3Client(credentials, s3Config);
    }
    
    public async Task<List<UserImage>> UploadAsync(IFormFile file, Guid userId)
    {
        var extension = Path.GetExtension(file.FileName).ToLower();
        var fileId = Guid.NewGuid();
        var result = new List<UserImage>();

        await using var fileStream = file.OpenReadStream();
        
        await using var memoryStream = new MemoryStream();
        await fileStream.CopyToAsync(memoryStream);
        memoryStream.Position = 0;

        Image image;
        IImageFormat? format;
        try
        {
            image = await Image.LoadAsync(memoryStream);
            format = image.Metadata.DecodedImageFormat;
            if (format == null)
            {
                throw new InvalidOperationException("Image format is not recognized");
            }
        }
        catch (UnknownImageFormatException)
        {
            throw new InvalidOperationException("The image format is not supported. Acceptable formats: JPEG, PNG, GIF, WEBP, etc.");
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Image upload error: {ex.Message}", ex);
        }

        foreach (var (width, height) in Sizes)
        {
            using var clone = image.Clone(x => x.Resize(new ResizeOptions
            {
                Size = new Size(width, height),
                Mode = ResizeMode.Crop
            }));

            await using var resizedStream = new MemoryStream();
            await clone.SaveAsync(resizedStream, format);
            resizedStream.Position = 0;

            var key = $"users/{userId}/images/{fileId}_{width}x{height}{extension}";

            var putRequest = new PutObjectRequest
            {
                BucketName = _bucket,
                Key = key,
                InputStream = resizedStream,
                ContentType = file.ContentType,
                CannedACL = S3CannedACL.PublicRead
            };

            await _s3.PutObjectAsync(putRequest);

            result.Add(new UserImage
            {
                Url = $"{_cdnDomain}/{key}",
                Width = width,
                Height = height
            });
        }

        return result;
    }

    public async Task DeleteAsync(string url)
    {
        if (!url.StartsWith(_cdnDomain))
            return;

        var key = url.Replace($"{_cdnDomain}/", "");

        var filename = Path.GetFileNameWithoutExtension(key);
        var fileId = filename.Split('_').FirstOrDefault();
        if (string.IsNullOrEmpty(fileId))
            return;

        var prefix = Path.GetDirectoryName(key)!.Replace("\\", "/");
    
        foreach (var (width, height) in Sizes)
        {
            var versionKey = $"{prefix}/{fileId}_{width}x{height}{Path.GetExtension(key)}";

            var deleteRequest = new DeleteObjectRequest
            {
                BucketName = _bucket,
                Key = versionKey
            };

            await _s3.DeleteObjectAsync(deleteRequest);
        }
    }
}