using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs.Request;

namespace BGame.Application.Gamenet.GamenetPlatformsPrices.XXs.Contracts;

public class XXCommand
{
    public AddGamenetPlatformsPriceDto AddGamenetPlatformsPriceDto { get; set; }=default!;
    public XDto XDto { get; set; }=default!;
}