using BGame.Contracts;
using BGame.Services.Common.Interfaces.Storages.DTOs;

namespace BGame.Services.Common.Interfaces.Storages;

public interface IStorageService
{
    Task<string> UploadFile(FileUploadDto file);

    Task<(byte[]? Content, string? ContentType, string? FileName)> DownloadFileWithMetadata(
        string objectName);
}