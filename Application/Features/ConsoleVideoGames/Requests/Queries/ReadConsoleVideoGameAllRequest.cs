using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.ConsoleVideoGames.Requests.Queries
{
    public class ReadConsoleVideoGameAllRequest : IRequest<HttpResponseDto<PaginationResponseDto<ConsoleVideoGameDto>>>
    {
        public int PageIndex { get; set; }

        public int PageSize { get; set; }
    }
}
