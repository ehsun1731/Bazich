using BGame.Application.Gamenet.AddGamenet.Contracts.Commands;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs.Request;


namespace BGame.Application.Gamenet.AddGamenet;

public class AddGamenetCommandHandler(
    UserService userService,
    GamenetService gamenetService,
    ITokenService tokenService,
    UnitOfWork unitOfWork,
    IIdentityService identityService) : AddGamenetHandler
{
    public async Task<string> Handle(AddGamenetHandlerCommand cmd)
    {
        await unitOfWork.Begin();

        try
        {
            var hashedPassword = identityService.HashString(cmd.User.Password);
            var userDto = new AddGamenetUserDto()
            {
                Username = cmd.User.Username,
                Password = hashedPassword,
                PhoneNumber = cmd.User.PhoneNumber,
                NationalCode = cmd.User.NationalCode,
                Email = cmd.User.Email,
                FirstName = cmd.User.FirstName,
                LastName = cmd.User.LastName,
            };
            var userId = await userService.AddGamenetUser(userDto);

            var gamenetDto = new AddGamenetDto
            {
                UserId = userId,
                Name = cmd.Gamenet.Name,
                Licence = cmd.Gamenet.Licence,
                LandLinePhone = cmd.Gamenet.LandLinePhone,
            };
            var gamenetId = await gamenetService.Add(gamenetDto);

            var response = await userService.AddGamenetRole(userId,gamenetId);
            var jwt = tokenService.OldGenerateToken(response);

            await unitOfWork.Commit();
            return jwt;
        }
        catch (Exception e)
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}