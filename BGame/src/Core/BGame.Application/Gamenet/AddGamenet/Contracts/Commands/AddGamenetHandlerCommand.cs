namespace BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

public class AddGamenetHandlerCommand
{
    public required AddGamenetUserCommand User { get; set; }
    public required AddGamenetCommand Gamenete { get; set; }
}