using BGame.Application.Gamers.AddGamer.Contracts;
using BGame.Application.Gamers.AddGamer.Contracts.Commands;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;

namespace BGame.Application.Gamers.AddGamer;

public class AddGamerCommandHandler(
    UnitOfWork unitOfWork,
    UserService userService,
    GamerService gamerService,
    ITokenService tokenService,
    IIdentityService identityService) : AddGamerHandler
{
    public async Task<string> Handle(AddGamerHandlerCommand cmd)
    {
        await unitOfWork.Begin();
        try
        {
            var hashedPassword = identityService.HashPassword(cmd.User.Password);
            var addUserDto = new AddGamerUserDto
            {
                Username = cmd.User.Username,
                Password = hashedPassword,
                PhoneNumber = cmd.User.PhoneNumber,
                FirstName = cmd.User.FirstName,
                LastName = cmd.User.LastName,
                Email = cmd.User.Email
            };
            var userId = await userService.AddGamerUser(addUserDto);
            var addGamerDto = new AddGamerDto
            {
                UserId = userId,
                NickName = cmd.Gamer.NickName,
                BirthDate = cmd.Gamer.BirthDate,
                Gender = cmd.Gamer.Gender,
            };
            await gamerService.Add(addGamerDto);
            
            var baseUserInformation = await userService.AddGamerRole(userId);
            var jwt = tokenService.OldGenerateToken(baseUserInformation);
            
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