using BGame.Entities.Games.Platforms;
using BGame.Services.Games.Platforms.Contracts;
using BGame.Services.Games.Platforms.Contracts.DTOs.Request;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Games.Platforms;

public class PlatformAppService(
    UnitOfWork unitOfWorks,
    PlatformRepository repository)
    : PlatformService
{
    public async Task Add(AddPlatformDto dto)
    {
        StopIfPlatformTitleTooLong(dto.Title);
        StopIfPlatformDescriptionTooLong(dto.Description);
        StopIfPlatformMediaTooLong(dto.Media);
        StopIfBothForGamerAndForGamenetAreFalse(dto.ForGamer, dto.ForGamenet);
        await StopIfPlatformTitleIsDuplicated(dto.Title);
        
        var platform = new Platform()
        {
            Title = dto.Title,
            Description = dto.Description,
            Media = dto.Media,
            ForGamenet = dto.ForGamenet,
            ForGamer = dto.ForGamer
        };

        repository.Add(platform);
        await unitOfWorks.Save();
    }

    private void StopIfPlatformTitleTooLong(string title)
        => _ = title.Length > 100
            ? throw new PlatformTitleTooLongException()
            : true;

    private void StopIfPlatformDescriptionTooLong(string? description)
        => _ = description != null && description.Length > 250
            ? throw new PlatformDescriptionTooLongException()
            : true;

    private void StopIfPlatformMediaTooLong(string media)
        => _ = media.Length > 36
            ? throw new PlatformMediaTooLongException()
            : true;

    private void StopIfBothForGamerAndForGamenetAreFalse(bool forGamer,bool forGamenet)
        => _ = !forGamer && !forGamenet
            ? throw new PlatformAudienceNotSpecifiedException()
            : true;

    private async Task StopIfPlatformTitleIsDuplicated(string title)
        => _ = await repository.ExistsByTitle(title)
            ? throw new PlatformTitleIsDuplicatedException()
            : true;
}