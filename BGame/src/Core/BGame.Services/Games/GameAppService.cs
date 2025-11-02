using BGame.Entities.Games;
using BGame.Entities.Games.Categories;
using BGame.Entities.Games.Platforms;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Contracts.DTOs.Request;
using BGame.Services.Games.Exceptions;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Games;

public class GameAppService(
    UnitOfWork unitOfWork,
    GameRepository repository) : GameService
{
    public async Task<int> Add(AddGameDto dto)
    {
        await StopIfGameTitleIsDuplicated(dto.Title);
        StopIfTitleTooLongException(dto.Title);
        StopIfDescriptionTooLongException(dto.Description);
        StopIfGameMediaTooLong(dto.Media);
        StopIfGamePlatformNotSpecified(dto.PlatformIds);
        StopIfGameCategoryNotSpecified(dto.CategoryIds);
        
        var game = new Game
        {
            Title = dto.Title,
            Description = dto.Description,
            Media = dto.Media,
            Platforms = dto.PlatformIds
                .Select(id => new GamePlatform
                {
                    PlatformId = id
                }).ToList(),
            Categories = dto.CategoryIds
                .Select(id => new GameCategory
                {
                    CategoryId = id
                }).ToList()
        };
        
        repository.Add(game);
        await unitOfWork.Save();
        return game.Id;
    }

    private void StopIfDescriptionTooLongException(string? description)
        => _ = description != null && description.Length > 250
            ? throw new GameDescriptionTooLongException()
            : true;

    private void StopIfTitleTooLongException(string title)
        => _ = title.Length > 100
            ? throw new GameTitleTooLongException()
            : true;

    private void StopIfGameMediaTooLong(string media)
        => _ = media.Length > 36
            ? throw new GameMediaTooLongException()
            : true;
    
    
    private async Task StopIfGameTitleIsDuplicated(string title)
        => _ = await repository.ExistsByTitle(title)
        ? throw new GameTitleIsDuplicatedException()
        : true;
    
    
    private void StopIfGamePlatformNotSpecified(List<int> platformIds)
    => _ =  platformIds.Count == 0
    ? throw new StopIfGamePlatformNotSpecifiedException()
    : true;
    
    
    private void StopIfGameCategoryNotSpecified(List<int> categoryIds)
        => _ =  categoryIds.Count == 0
            ? throw new StopIfGameCategoryNotSpecifiedException()
            : true;
}