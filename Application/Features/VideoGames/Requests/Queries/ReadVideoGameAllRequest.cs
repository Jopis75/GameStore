using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.VideoGames.Requests.Queries
{
    public class ReadVideoGameAllRequest : IRequest<HttpResponseDto<PaginationResponseDto<VideoGameDto>>>
    {
        public int PageIndex { get; set; }

        public int PageSize { get; set; }
    }
}
