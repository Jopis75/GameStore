using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Trophies.Requests.Queries
{
    public class ReadTrophyAllRequest : IRequest<HttpResponseDto<PaginationResponseDto<TrophyDto>>>
    {
        public int PageIndex { get; set; } = 0;

        public int PageSize { get; set; } = 10;
    }
}
