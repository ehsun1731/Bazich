using BGame.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs.Queries;

namespace BGame.Services.Gamenets.Contracts.Queries;

public interface GetGamenetDirectionQuery : IQuery
{
    Task<GetGamenetDirectionQueryDto?> Execute(long gamenetId);
}

