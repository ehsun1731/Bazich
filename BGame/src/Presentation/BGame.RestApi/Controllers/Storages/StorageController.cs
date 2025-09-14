using BGame.RestApi.Config.BaseAPI;
using BGame.RestApi.Config.BaseAPI.Attributes;
using BGame.RestApi.Config.Versioning;
using BGame.Services.Common.Interfaces.Storages;
using BGame.Services.Common.Interfaces.Storages.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Storages;

[AddRouteSuffix(false)]
public class StorageController(
    IStorageService storageService) : BaseApiController
{
    [HttpPost]
    public async Task<string> UploadFile(IFormFile file)
    {
        return await storageService.UploadFile(new FileUploadDto
        {
            FileName = file.FileName,
            ContentType = file.ContentType,
            Content = file.OpenReadStream()
        });
    }

    [HttpGet]
    public async Task<IActionResult> DownloadFile(string id)
    {
        var (content, contentType, fileName) = 
            await storageService.DownloadFileWithMetadata(id);

        if (content is null)
            return NotFound(); 

        return File(
            content,
            contentType ?? "application/octet-stream",
            fileName ?? "downloaded-file"
        );
    }

}