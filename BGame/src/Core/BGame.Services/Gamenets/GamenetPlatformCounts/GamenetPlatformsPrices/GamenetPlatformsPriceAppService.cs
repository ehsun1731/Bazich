using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Entities.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using BGame.Entities.Gamers;
using BGame.Services.Common.Tools.UpdateExtentions;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Responses;
using BGame.Services.Gamenets.GamenetPlatformCounts.Exceptions;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Request;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Exceptions;
using BGame.Services.Games.Platforms.Contracts;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.Services.UnitOfWorks;
using GamenetPlatformCountNotFoundException = BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Exceptions.GamenetPlatformCountNotFoundException;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

    public class GamenetPlatformsPriceAppService(
        UnitOfWork unitOfWork,
        GamenetPlatformsPriceRepository repository,
        GamenetPlatformCountRepository platformCountRepository,
        GamenetRepository gamenetRepository,
        PlatformRepository platformRepository
    ) : GamenetPlatformsPriceService
    {
        public async Task Add(AddGamenetPlatformsPriceDto dto, long gamenetId)
        {
            await StopIfGamenetIdNotExists(gamenetId);
            await StopIfPlatformIdNotExists(dto.PlatformId);
            await StopIfGamenetPlatformPriceTitleAlreadyExists(
                dto.Title, gamenetId);
            var platformCount = await platformCountRepository
                .GetIdAndRemainingCountByGamenetIdAndPlatformId(
                    dto.PlatformId, gamenetId);
            StopIfPlatformCountNotFound(platformCount);
            StopIfPriceCountIsMoreThanMaxLimit(
                dto.Count, platformCount!.RemainingCount);

            var gamenetPlatformsPrice = new GamenetPlatformsPrice()
            {
                Title = dto.Title,
                Count = dto.Count,
                PricePerHour = dto.PricePerHour,
                IsVip = dto.IsVip,
                GamenetPlatformCountId = platformCount.PlatformCountId,
            };

            repository.Add(gamenetPlatformsPrice);
            await unitOfWork.Save();


        }

        public async Task Delete(long id)
        {
            var platformPrice = await repository.FindById(id);
            StopIfGamenetPlatformPriceNotFound(platformPrice);

            repository.Delete(platformPrice!);
            await unitOfWork.Save();
        }

        public async Task Update(
            UpdateGamenetPlatformPriceDto dto,
            long gamenetId,
            long id)
        {
            var platformPrice = await repository.FindById(id);
            StopIfGamenetPlatformPriceNotFound(platformPrice);
            var platformSlotCount = await platformCountRepository
                .GetRemainingCountById(platformPrice!.GamenetPlatformCountId);
            StopIfPriceCountIsMoreThanMaxLimit(
                dto.Count, platformSlotCount + platformPrice.Count);
            if(platformPrice.Title!=dto.Title)
               await StopIfGamenetPlatformPriceTitleAlreadyExists(dto.Title, gamenetId);

            var isUpdated = false;
            isUpdated |= UpdateExtensions.SetIfChanged(platformPrice.Title,
                dto.Title, v => platformPrice.Title = v);
            isUpdated |= UpdateExtensions.SetIfChanged(
                platformPrice.PricePerHour, dto.PricePerHour,
                v => platformPrice.PricePerHour = v);
            isUpdated |= UpdateExtensions.SetIfChanged(platformPrice.Count,
                dto.Count,
                v => platformPrice.Count = v);
            isUpdated |= UpdateExtensions.SetIfChanged(platformPrice.IsVip,
                dto.IsVip,
                v => platformPrice.IsVip = v);

            if (isUpdated)
                await unitOfWork.Save();

        }

        private void StopIfGamenetPlatformPriceNotFound(
            GamenetPlatformsPrice? platformsPrice)
            => _ = platformsPrice is null
                ? throw new GamenetPlatformPriceNotFoundException()
                : true;



        private void StopIfPriceCountIsMoreThanMaxLimit(int dtoCount,
            int platformRemainingCount)
            => _ = dtoCount > platformRemainingCount
                ? throw new PlatformPriceCountIsMoreThanRemainingException()
                : true;

        private async Task StopIfGamenetPlatformPriceTitleAlreadyExists(
            string title, long gamenetId)
            => _ = await repository.TitleExists(title, gamenetId)
                ? throw new GamenetPlatformPriceTitleAlreadyExistsException()
                : true;

        private void StopIfPlatformCountNotFound(
            GetIdAndRemainingCountDto? platformCount)
            => _ = platformCount is null
                ? throw new GamenetPlatformCountNotFoundException()
                : true;


        private async Task StopIfPlatformIdNotExists(int platformId)
            => _ = !await platformRepository.IdExists(platformId)
                ? throw new PlatformNotFoundException()
                : true;

        private async Task StopIfGamenetIdNotExists(long gamenetId)
            => _ = !await gamenetRepository.IdExists(gamenetId)
                ? throw new GamenetNotFoundException()
                : true;
    }
