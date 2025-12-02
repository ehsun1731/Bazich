using BGame.Entities.Gamenets;
using BGame.Services.Gamenets.Contracts.DTOs.Request;

namespace BGame.TestTools.Gamenets;

public class AddGamenetDtoBuilder
{
    private readonly AddGamenetDto _dto;

    public  AddGamenetDtoBuilder()
    {
        _dto = new AddGamenetDto()
        {
            UserId = Guid.NewGuid().ToString(),
            Licence = "71899",
            LandLinePhone = "09177393126",
            Name = "base"
        };
    }
        public AddGamenetDtoBuilder WithUserId(string userId)
        {
            _dto.UserId = userId;
            return this;
        }

        public AddGamenetDtoBuilder WithLicence(string licence)
        {
            _dto.Licence = licence;
            return this;
        }

        public AddGamenetDtoBuilder WithLandLinePhone(string landLinePhone)
        {
            _dto.LandLinePhone = landLinePhone;
            return this;
        }

        public AddGamenetDto Build()
        {
            return _dto;
        }
        
}