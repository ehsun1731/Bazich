namespace BGame.Services.Common.Interfaces.Storages.DTOs;

public class FileUploadDto
{
    public required string FileName { get; set; }
    public required string ContentType { get; set; }
    public required Stream Content { get; set; }
}
