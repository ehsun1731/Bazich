using BGame.Contracts;
using BGame.Services.Gamenets.GamenetProperties.DTOs;

namespace BGame.Services.Gamenets.GamenetProperties.Queries;

public interface GetGamenetDirectionQuery : IQuery
{
    Task<GetGamenetDirectionQueryDto?> Execute(long gamenetId);
}

