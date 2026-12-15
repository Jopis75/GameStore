using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Consoles.Requests.Queries
{
    public class ReadConsoleAllRequest : IRequest<HttpResponseDto<PaginationResponseDto<ConsoleDto>>>
    {
        public int PageIndex { get; set; } = 0;

        public int PageSize { get; set; } = 10;
    }
}
