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
            .WithEndpoint(endpoint: _settings.Endpoint)
            .WithCredentials(accessKey: _settings.AccessKey, secretKey: _settings.SecretKey)
            .Build();
    }

    public async Task<string> UploadFile(FileUploadDto file)
    {
        var objectName = Guid.NewGuid().ToString();

        bool found = await _client.BucketExistsAsync(
            args: new BucketExistsArgs().WithBucket(bucket: _settings.Bucket));

        if (!found)
        {
            await _client.MakeBucketAsync(
                args: new MakeBucketArgs().WithBucket(bucket: _settings.Bucket));
        }
        
        var metaData = new Dictionary<string, string>
        {
            { "VipFacilityAssignment-Amz-Meta-Filename", file.FileName }
        };

        await _client.PutObjectAsync(args: new PutObjectArgs()
            .WithBucket(bucket: _settings.Bucket)
            .WithObject(obj: objectName)
            .WithStreamData(data: file.Content)
            .WithObjectSize(size: file.Content.Length)
            .WithContentType(type: file.ContentType)
            .WithHeaders(headers: metaData));

        return objectName;
    }
    
    public async Task<(byte[]? Content, string? ContentType, string? FileName)> DownloadFileWithMetadata(string objectName)
    {
        try
        {
            var stat = await _client.StatObjectAsync(args: new StatObjectArgs()
                .WithBucket(bucket: _settings.Bucket)
                .WithObject(obj: objectName));

            using var ms = new MemoryStream();

            await _client.GetObjectAsync(args: new GetObjectArgs()
                .WithBucket(bucket: _settings.Bucket)
                .WithObject(obj: objectName)
                .WithCallbackStream(cb: stream => stream.CopyTo(destination: ms)));

            stat.MetaData.TryGetValue(key: "filename", value: out var fileName);

            return (ms.ToArray(), stat.ContentType, fileName);
        }
        catch (Minio.Exceptions.ObjectNotFoundException)
        {
            return (null, null, null);
        }
    }




}
