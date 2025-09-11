using BGame.Services.Common.Interfaces.Storages;
using BGame.Services.Common.Interfaces.Storages.DTOs;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;

namespace BGame.Infrastructure.Storage;

public class StorageService : IStorageService
{
    private readonly IMinioClient _client;
    private readonly MinioSettings _settings;

    public StorageService(IOptions<MinioSettings> options)
    {
        _settings = options.Value;

        _client = new MinioClient()
            .WithEndpoint(_settings.Endpoint)
            .WithCredentials(_settings.AccessKey, _settings.SecretKey)
            .Build();
    }

    public async Task<string> UploadFile(FileUploadDto file)
    {
        var objectName = Guid.NewGuid().ToString();

        bool found = await _client.BucketExistsAsync(
            new BucketExistsArgs().WithBucket(_settings.Bucket));

        if (!found)
        {
            await _client.MakeBucketAsync(
                new MakeBucketArgs().WithBucket(_settings.Bucket));
        }
        
        var metaData = new Dictionary<string, string>
        {
            { "X-Amz-Meta-Filename", file.FileName }
        };

        await _client.PutObjectAsync(new PutObjectArgs()
            .WithBucket(_settings.Bucket)
            .WithObject(objectName)
            .WithStreamData(file.Content)
            .WithObjectSize(file.Content.Length)
            .WithContentType(file.ContentType)
            .WithHeaders(metaData));

        return objectName;
    }
    
    public async Task<(byte[]? Content, string? ContentType, string? FileName)> DownloadFileWithMetadata(string objectName)
    {
        try
        {
            var stat = await _client.StatObjectAsync(new StatObjectArgs()
                .WithBucket(_settings.Bucket)
                .WithObject(objectName));

            using var ms = new MemoryStream();

            await _client.GetObjectAsync(new GetObjectArgs()
                .WithBucket(_settings.Bucket)
                .WithObject(objectName)
                .WithCallbackStream(stream => stream.CopyTo(ms)));

            stat.MetaData.TryGetValue("filename", out var fileName);

            return (ms.ToArray(), stat.ContentType, fileName);
        }
        catch (Minio.Exceptions.ObjectNotFoundException)
        {
            return (null, null, null);
        }
    }




}
