namespace BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

public class AddGamenetCommand
{
    public required string Name { get; set; }
    public required string Licence { get; set; }

    public required string LandLinePhone { get; set; }
}