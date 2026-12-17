using GameStore.Application.Features.Common.Requests.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Features.ConsoleVideoGames.Requests.Queries
{
    public class ReadConsoleVideoGameAllRequest : PaginationRequest<ConsoleVideoGameDto>
    {
    }
}
